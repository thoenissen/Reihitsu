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

        CollectBreakPoints(root, overlongLines, cancellationToken);
        overlongLines.RemoveAll(static line => line.SelectBreakPoint() == null);

        return overlongLines.Count == 0
                   ? null
                   : Break(root, overlongLines, lines, context.EndOfLine);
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
    /// Adds every break point to the lines over the maximum that are lines of it, whichever of its lines hold its unbroken gaps
    /// (FMT-BREAK-077). Nothing inside an attribute (FMT-BREAK-084), an interpolated string (FMT-BREAK-085), or a tuple, apart
    /// from the code between braces in it (FMT-BREAK-100), is wrapped by length. The walk reaches every construct before the
    /// constructs inside it
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    /// <param name="cancellationToken">Cancellation token</param>
    private static void CollectBreakPoints(SyntaxNode root, List<OverlongLine> overlongLines, CancellationToken cancellationToken)
    {
        var pending = new Stack<(SyntaxNode Node, bool IsInTuple)>();
        var coveredEnd = 0;

        pending.Push((root, false));

        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var (node, isInTuple) = pending.Pop();

            if (HoldsLine(overlongLines, node.FullSpan) == false)
            {
                continue;
            }

            if (node is WhenClauseSyntax { Parent: CasePatternSwitchLabelSyntax label })
            {
                ReachGuard(label, overlongLines);
            }

            if (isInTuple == false
                && WidthConstruct.Create(node) is { } construct)
            {
                coveredEnd = AddToLines(construct, overlongLines, coveredEnd);
            }

            if (node is AttributeListSyntax or InterpolatedStringExpressionSyntax)
            {
                continue;
            }

            isInTuple |= JoinedConstructUtilities.IsTuple(node);

            foreach (var child in node.ChildNodes().Reverse())
            {
                pending.Push((child, isInTuple && JoinedConstructUtilities.IsBetweenBraces(child) == false));
            }
        }
    }

    /// <summary>
    /// Determines whether a line over the maximum lies in a span at least in part
    /// </summary>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    /// <param name="span">The span</param>
    /// <returns><see langword="true"/> if one does</returns>
    private static bool HoldsLine(List<OverlongLine> overlongLines, TextSpan span)
    {
        var index = FindLine(overlongLines, span.Start);

        return index < overlongLines.Count
               && overlongLines[index].Span.Start < span.End;
    }

    /// <summary>
    /// Tells the line on which the guard of a <c>case</c> label starts that the walk reaches the guard
    /// </summary>
    /// <param name="label">The label, which has a guard</param>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    private static void ReachGuard(CasePatternSwitchLabelSyntax label, List<OverlongLine> overlongLines)
    {
        var position = label.WhenClause.SpanStart;
        var index = FindLine(overlongLines, position);

        if (index < overlongLines.Count
            && overlongLines[index].Span.Contains(position))
        {
            overlongLines[index].ReachGuard(label);
        }
    }

    /// <summary>
    /// Adds a break point to its lines over the maximum. A line that lies as a whole inside a break point the walk reached before
    /// is skipped, so a line inside many constructs is visited once
    /// </summary>
    /// <param name="construct">The break point</param>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    /// <param name="coveredEnd">The index behind the last line that lies as a whole inside a break point</param>
    /// <returns>The new index behind the last such line</returns>
    private static int AddToLines(WidthConstruct construct, List<OverlongLine> overlongLines, int coveredEnd)
    {
        var index = FindLine(overlongLines, construct.Span.Start);

        while (index < overlongLines.Count
               && overlongLines[index].Span.Start < construct.Span.End)
        {
            if (overlongLines[index].IsCovered)
            {
                index = coveredEnd;

                continue;
            }

            overlongLines[index].Add(construct);

            if (overlongLines[index].IsCovered)
            {
                coveredEnd = index + 1;
            }

            index++;
        }

        return coveredEnd;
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
    /// Breaks the break points fully, each once, for every line that no line in front of it can move, be it through a break of
    /// this run or one the line in front still has left: that line may stay too long and break there in a later run. An
    /// <c>orderby</c> clause and a <c>for</c> header it breaks, or breaks something in, are marked, so the phases keep their line
    /// breaks, and one that a break can move loses its mark, so the phases join it and it is measured on one line again
    /// (FMT-BREAK-088, FMT-BREAK-099). A break takes marks only behind itself, so the repetition ends
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="overlongLines">The lines over the maximum that have a break point, in text order; at least one</param>
    /// <param name="lines">The lines of the document</param>
    /// <param name="endOfLine">The end-of-line sequence</param>
    /// <returns>The document with the line breaks inserted</returns>
    private static SyntaxNode Break(SyntaxNode root, List<OverlongLine> overlongLines, TextLineCollection lines, string endOfLine)
    {
        var edits = new Dictionary<SyntaxToken, SyntaxToken>();
        var brokenNodes = new HashSet<SyntaxNode>();
        var movedNodes = new HashSet<SyntaxNode>();
        var markedNodes = WidthWrapMarks.GetMarked(root).ToList();
        var measured = new HashSet<WidthConstruct>();
        var waitingEnd = -1;

        foreach (var line in overlongLines)
        {
            var waits = line.Span.Start <= waitingEnd;
            var breakPoint = line.SelectBreakPoint();

            // Any break point of the line may still break before the line is laid out for good, so a line that one of them moves
            // is not measured yet
            waitingEnd = Math.Max(waitingEnd,
                                  MovedLines.GetEnd(line.BreakPoints
                                                        .Where(measured.Add)
                                                        .SelectMany(static measuredBreakPoint => measuredBreakPoint.UnbrokenGaps)
                                                        .OrderBy(static gap => gap.Right.SpanStart),
                                                    root,
                                                    lines));

            if (waits
                || brokenNodes.Add(breakPoint.Node) == false)
            {
                continue;
            }

            foreach (var gap in breakPoint.UnbrokenGaps)
            {
                EndLineInGap(gap.Left, gap.Right, endOfLine, edits);
            }

            if (JoinedConstructUtilities.FindForStatementOfHeader(breakPoint.Node) is { } forStatement)
            {
                brokenNodes.Add(forStatement);
            }

            movedNodes.UnionWith(GetMovedNodes(markedNodes, breakPoint, root, lines));
        }

        return TokenRewriter.RewriteTokensAndNodes(root,
                                                   token => edits.TryGetValue(token, out var edit) ? edit : token,
                                                   (node, rewritten) => UpdateMark(node, rewritten, brokenNodes, movedNodes));
    }

    /// <summary>
    /// Marks a construct the wrap broke or broke something in, and removes the mark of one it moves
    /// </summary>
    /// <param name="node">The original node</param>
    /// <param name="rewritten">The rewritten node</param>
    /// <param name="brokenNodes">The original nodes the wrap broke or broke something in</param>
    /// <param name="movedNodes">The original marked nodes that a break can move</param>
    /// <returns>The rewritten node with its new mark; a node that never carries one is returned as it is</returns>
    private static SyntaxNode UpdateMark(SyntaxNode node, SyntaxNode rewritten, HashSet<SyntaxNode> brokenNodes, HashSet<SyntaxNode> movedNodes)
    {
        if (WidthWrapMarks.IsMarkable(node) == false)
        {
            return rewritten;
        }

        if (brokenNodes.Contains(node))
        {
            return WidthWrapMarks.Mark(rewritten);
        }

        return movedNodes.Contains(node)
                   ? WidthWrapMarks.Unmark(rewritten)
                   : rewritten;
    }

    /// <summary>
    /// Gets the marked constructs that breaking a break point can move
    /// </summary>
    /// <param name="markedNodes">The marked constructs of the document</param>
    /// <param name="breakPoint">The break point</param>
    /// <param name="root">The root of the document</param>
    /// <param name="lines">The lines of the document</param>
    /// <returns>The constructs</returns>
    private static IEnumerable<SyntaxNode> GetMovedNodes(List<SyntaxNode> markedNodes,
                                                         WidthConstruct breakPoint,
                                                         SyntaxNode root,
                                                         TextLineCollection lines)
    {
        if (markedNodes.Count == 0)
        {
            return [];
        }

        var firstPosition = breakPoint.UnbrokenGaps[0].Left.Span.End;
        var movedEnd = MovedLines.GetEnd(breakPoint.UnbrokenGaps, root, lines);

        return markedNodes.Where(node => node.SpanStart >= firstPosition
                                         && node.SpanStart < movedEnd);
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