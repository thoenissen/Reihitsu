using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// The wrap by width: breaks the lines of a laid-out document that are longer than the maximum line length (FMT-BREAK-077). It
/// runs behind a complete run of the phases, whose final spaces and columns it reads, and only inserts line breaks; the phases
/// then lay the document out again, and <see cref="FormattingPipeline.ExecuteDocument"/> repeats both until no line has a
/// break point left (FMT-PIPE-042)
/// </summary>
internal static class WidthWrapper
{
    #region Methods

    /// <summary>
    /// Breaks one break point of every line that is longer than the maximum line length and that no other of these breaks can
    /// move. A line that a break can move is measured again once the phases have run (FMT-BREAK-077)
    /// </summary>
    /// <param name="root">The root of the document as the last phase leaves it</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The document with the line breaks inserted, or <see langword="null"/> when no line has a break point</returns>
    public static SyntaxNode Wrap(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var lines = root.GetText().Lines;
        var overlongLines = FindOverlongLines(root, lines, context.MaximumLineLength);

        if (overlongLines.Count == 0)
        {
            return null;
        }

        CollectConstructs(root, overlongLines, cancellationToken);

        var breakPoints = overlongLines.Select(static line => (Line: line, BreakPoint: line.SelectBreakPoint()))
                                       .Where(static selection => selection.BreakPoint != null)
                                       .OrderBy(static selection => selection.BreakPoint.UnbrokenGaps[0].Left.SpanStart)
                                       .ToList();

        return breakPoints.Count == 0
                   ? null
                   : Break(root, breakPoints, lines, context.EndOfLine);
    }

    /// <summary>
    /// Finds the lines whose code is longer than the maximum: from the first column through the end of the last token on the
    /// line, in UTF-16 code units, so comments and whitespace behind that token do not count (FMT-BREAK-078)
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="lines">The lines of the document</param>
    /// <param name="maximumLineLength">The maximum line length</param>
    /// <returns>The lines, in text order</returns>
    private static List<OverlongLine> FindOverlongLines(SyntaxNode root, TextLineCollection lines, int maximumLineLength)
    {
        return lines.Where(line => line.Span.Length > maximumLineLength
                                   && GetCodeEnd(root, line) - line.Start > maximumLineLength)
                    .Select(static line => new OverlongLine(line.Span))
                    .ToList();
    }

    /// <summary>
    /// Gets the position at which the last token on a line ends, or the end of the line when that token goes on behind it
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="line">The line, which is not empty</param>
    /// <returns>The position, or the start of the line when no token stands on it</returns>
    private static int GetCodeEnd(SyntaxNode root, TextLine line)
    {
        var token = root.FindToken(line.End - 1);

        if (token.SpanStart >= line.End
            || token.Span.IsEmpty)
        {
            token = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        }

        return Math.Max(line.Start, Math.Min(line.End, token.Span.End));
    }

    /// <summary>
    /// Adds every construct with a multi-line form to the lines on which it has an unbroken gap. Nothing inside an attribute
    /// (FMT-BREAK-084) or an interpolated string (FMT-BREAK-085) is wrapped by length or holds another construct back
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    /// <param name="cancellationToken">Cancellation token</param>
    private static void CollectConstructs(SyntaxNode root, List<OverlongLine> overlongLines, CancellationToken cancellationToken)
    {
        var nodes = root.DescendantNodesAndSelf(node => node is not (AttributeListSyntax or InterpolatedStringExpressionSyntax)
                                                        && FindLine(overlongLines, node.FullSpan.Start) is var index
                                                        && index < overlongLines.Count
                                                        && overlongLines[index].Span.Start < node.FullSpan.End);

        foreach (var node in nodes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var construct = WidthConstruct.Create(node);

            if (construct == null)
            {
                continue;
            }

            OverlongLine lastLine = null;

            foreach (var gap in construct.UnbrokenGaps)
            {
                var position = gap.Left.Span.End;

                if (position <= lastLine?.Span.End)
                {
                    continue;
                }

                var index = FindLine(overlongLines, position);

                if (index < overlongLines.Count
                    && overlongLines[index].Span.Start < position)
                {
                    lastLine = overlongLines[index];
                    lastLine.Add(construct);
                }
            }
        }
    }

    /// <summary>
    /// Finds the first line over the maximum that ends at or behind a position
    /// </summary>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    /// <param name="position">The position</param>
    /// <returns>The index of the line, or the number of lines when every line ends in front of the position</returns>
    private static int FindLine(List<OverlongLine> overlongLines, int position)
    {
        var low = 0;
        var high = overlongLines.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (overlongLines[middle].Span.End < position)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>
    /// Breaks the break points fully, apart from those that stand on a line a break in front of them can move, be it one of
    /// this run or one the line in front still has left: that line may stay too long and break there in a later run. An
    /// <c>orderby</c> clause it breaks is marked, so the phases keep its line breaks, and one that a break can move loses its
    /// mark, so the phases join it and it is measured on one line again (FMT-BREAK-088). A break takes marks only behind itself,
    /// so the repetition ends
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="breakPoints">The lines over the maximum with the break point each breaks at, in the order of the first unbroken gap of the break point; at least one</param>
    /// <param name="lines">The lines of the document</param>
    /// <param name="endOfLine">The end-of-line sequence</param>
    /// <returns>The document with the line breaks inserted</returns>
    private static SyntaxNode Break(SyntaxNode root,
                                    List<(OverlongLine Line, WidthConstruct BreakPoint)> breakPoints,
                                    TextLineCollection lines,
                                    string endOfLine)
    {
        var edits = new Dictionary<SyntaxToken, SyntaxToken>();
        var brokenNodes = new HashSet<SyntaxNode>();
        var movedNodes = new HashSet<SyntaxNode>();
        var markedClauses = WrappedOrderByClauses.GetMarked(root).ToList();
        var waitingEnd = 0;

        foreach (var (line, breakPoint) in breakPoints)
        {
            var firstPosition = breakPoint.UnbrokenGaps[0].Left.Span.End;

            var waits = firstPosition <= waitingEnd;

            waitingEnd = Math.Max(waitingEnd, MovedLines.GetEnd(line.GetGapsOfBreakPoints(), root, lines));

            if (waits)
            {
                continue;
            }

            foreach (var gap in breakPoint.UnbrokenGaps)
            {
                EndLineInGap(gap.Left, gap.Right, endOfLine, edits);
            }

            brokenNodes.Add(breakPoint.Node);

            movedNodes.UnionWith(GetMovedClauses(markedClauses, breakPoint, root, lines));
        }

        return TokenRewriter.RewriteTokensAndNodes(root,
                                                   token => edits.TryGetValue(token, out var edit) ? edit : token,
                                                   (node, rewritten) =>
                                                   {
                                                       if (node is not OrderByClauseSyntax)
                                                       {
                                                           return rewritten;
                                                       }

                                                       if (brokenNodes.Contains(node))
                                                       {
                                                           return WrappedOrderByClauses.Mark(rewritten);
                                                       }

                                                       return movedNodes.Contains(node)
                                                                  ? WrappedOrderByClauses.Unmark(rewritten)
                                                                  : rewritten;
                                                   });
    }

    /// <summary>
    /// Gets the marked <c>orderby</c> clauses that breaking a break point can move
    /// </summary>
    /// <param name="markedClauses">The marked clauses of the document</param>
    /// <param name="breakPoint">The break point</param>
    /// <param name="root">The root of the document</param>
    /// <param name="lines">The lines of the document</param>
    /// <returns>The clauses</returns>
    private static IEnumerable<SyntaxNode> GetMovedClauses(List<SyntaxNode> markedClauses,
                                                           WidthConstruct breakPoint,
                                                           SyntaxNode root,
                                                           TextLineCollection lines)
    {
        if (markedClauses.Count == 0)
        {
            return [];
        }

        var firstPosition = breakPoint.UnbrokenGaps[0].Left.Span.End;
        var movedEnd = MovedLines.GetEnd(breakPoint.UnbrokenGaps, root, lines);

        return markedClauses.Where(clause => clause.SpanStart >= firstPosition
                                             && clause.SpanStart < movedEnd);
    }

    /// <summary>
    /// Inserts a line break at the end of a gap, behind every comment in it, so the comment stays on the line in front of the
    /// break (FMT-BREAK-077)
    /// </summary>
    /// <param name="left">The token in front of the gap</param>
    /// <param name="right">The token behind the gap</param>
    /// <param name="endOfLine">The end-of-line sequence</param>
    /// <param name="edits">The edited tokens, by original token</param>
    private static void EndLineInGap(SyntaxToken left, SyntaxToken right, string endOfLine, Dictionary<SyntaxToken, SyntaxToken> edits)
    {
        if (right.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia))
        {
            edits[right] = right.WithLeadingTrivia(LineBreakTriviaUtilities.AppendEndOfLine(right.LeadingTrivia, endOfLine));
        }
        else
        {
            edits[left] = left.WithTrailingTrivia(LineBreakTriviaUtilities.AppendEndOfLine(left.TrailingTrivia, endOfLine));
        }
    }

    #endregion // Methods
}