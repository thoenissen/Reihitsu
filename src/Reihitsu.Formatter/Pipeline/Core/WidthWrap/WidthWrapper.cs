using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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
/// runs behind a complete run of the phases, whose final spaces and columns it reads, and only starts new lines; the phases
/// then lay the document out again, and <see cref="FormattingPipeline.ExecuteDocument"/> repeats both until no line has a
/// break point left (FMT-PIPE-042)
/// </summary>
internal static class WidthWrapper
{
    #region Methods

    /// <summary>
    /// Breaks the first break point of every line that is longer than the maximum line length and that no other of these breaks
    /// can move, and every break point that breaks later in any case, so the number of runs of the phases does not grow with the
    /// nesting of the code, apart from that of queries with a wrapped <c>orderby</c> clause nested in each other, whose clause
    /// the phases join again when a break in front of it moves it (FMT-BREAK-088). Any other line that a break can move is
    /// measured again once the phases have run (FMT-BREAK-077). A <c>for</c> header in which a line now ends next to a comment is
    /// laid out again before anything else breaks (<see cref="UnmarkChangedHeaders"/>)
    /// </summary>
    /// <param name="root">The root of the document as the last phase leaves it</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The document with the line breaks inserted or the headers to lay out again unmarked, or <see langword="null"/> when there is neither</returns>
    public static SyntaxNode Wrap(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (UnmarkChangedHeaders(root) is { } unmarkedRoot)
        {
            return unmarkedRoot;
        }

        var lines = root.GetText().Lines;
        var overlongLines = FindOverlongLines(root, lines, context.MaximumLineLength);

        if (overlongLines.Count == 0)
        {
            return null;
        }

        var outermost = CollectBreakPoints(root, overlongLines, cancellationToken);

        overlongLines.RemoveAll(static line => line.BreakPoints.Count == 0);

        return overlongLines.Count == 0
                   ? null
                   : Break(root, overlongLines, outermost, lines, context);
    }

    /// <summary>
    /// Removes the mark of every <c>for</c> statement in whose header the wrap by width, or a phase because of it, broke a line next
    /// to a comment. That line break stays also when the header is joined, so the phases join the other ones and lay the header out
    /// from it, as the next run of the formatter does (FMT-BREAK-099). A header loses its mark at most once for each of its comments
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <returns>The document without these marks, or <see langword="null"/> when there is no such header</returns>
    private static SyntaxNode UnmarkChangedHeaders(SyntaxNode root)
    {
        var changedHeaders = new HashSet<SyntaxNode>(WidthWrapMarks.GetMarked(root)
                                                                   .Where(static node => CountKeptLineBreaks(node)
                                                                                         > WidthWrapMarks.GetKeptLineBreaks(node)));

        return changedHeaders.Count == 0
                   ? null
                   : TokenRewriter.RewriteTokensAndNodes(root,
                                                         static token => token,
                                                         (node, rewritten) => changedHeaders.Contains(node)
                                                                                  ? WidthWrapMarks.Unmark(rewritten)
                                                                                  : rewritten);
    }

    /// <summary>
    /// Counts the line breaks next to a comment in the header of a <c>for</c> statement, which the phases do not join
    /// (FMT-BREAK-001). The code between braces in the header is not part of it
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The number of line breaks, or 0 for another node</returns>
    private static int CountKeptLineBreaks(SyntaxNode node)
    {
        if (node is not ForStatementSyntax)
        {
            return 0;
        }

        var count = 0;
        var pending = new Stack<SyntaxNode>([node]);

        while (pending.Count > 0)
        {
            foreach (var child in pending.Pop().ChildNodesAndTokens())
            {
                if (child.AsNode() is { } childNode)
                {
                    if (childNode is not StatementSyntax
                        && JoinedConstructUtilities.IsBetweenBraces(childNode) == false)
                    {
                        pending.Push(childNode);
                    }
                }
                else if (HoldsKeptLineBreak(child.AsToken(), node))
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// Determines whether the gap in front of a token in the header of a <c>for</c> statement holds a line break the phases do not
    /// join
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="forStatement">The statement</param>
    /// <returns><see langword="true"/> if it holds one; the gap in front of the statement and of a closing brace do not belong to the header</returns>
    private static bool HoldsKeptLineBreak(SyntaxToken token, SyntaxNode forStatement)
    {
        if (token.Span.IsEmpty
            || token.SpanStart == forStatement.SpanStart
            || (token.IsKind(SyntaxKind.CloseBraceToken) && JoinedConstructUtilities.HoldsCodeBetweenBraces(token.Parent)))
        {
            return false;
        }

        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
               && SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token);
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
        var overlongLines = new List<OverlongLine>();

        foreach (var line in lines.Where(line => line.Span.Length > maximumLineLength))
        {
            var codeEnd = GetCodeEnd(root, line);

            if (codeEnd - line.Start > maximumLineLength)
            {
                var token = root.FindToken(line.Start);

                if (token.Span.End <= line.Start)
                {
                    token = SyntaxTokenNavigationUtilities.GetNextToken(token);
                }

                var startsInsideToken = token.SpanStart < line.Start;
                var codeStart = startsInsideToken
                                    ? line.Start + line.ToString().TakeWhile(char.IsWhiteSpace).Count()
                                    : token.SpanStart;

                overlongLines.Add(new OverlongLine(line.Span, codeStart, codeEnd, startsInsideToken));
            }
        }

        return overlongLines;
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
    /// (FMT-BREAK-077), and to the break point around it. Nothing inside an attribute (FMT-BREAK-084), an interpolated string
    /// (FMT-BREAK-085), or a tuple, apart from the code between braces in it (FMT-BREAK-100), is wrapped by length. The walk
    /// reaches every construct before the constructs inside it
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The break points that lie inside no other one, in text order</returns>
    private static List<WidthConstruct> CollectBreakPoints(SyntaxNode root, List<OverlongLine> overlongLines, CancellationToken cancellationToken)
    {
        var outermost = new List<WidthConstruct>();
        var around = new Stack<WidthConstruct>();
        var pending = new Stack<(SyntaxNode Node, WidthConstructSurroundings Surroundings)>();
        var braceDepthChanges = new int[overlongLines.Count + 1];
        var coveredEnd = 0;

        pending.Push((root, default));

        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var (node, surroundings) = pending.Pop();

            if (HoldsLine(overlongLines, node.FullSpan) == false)
            {
                continue;
            }

            if (surroundings.IsInTuple == false
                && WidthConstruct.Create(node, surroundings) is { } construct)
            {
                AddToBreakPointAround(construct, around, outermost);
                coveredEnd = AddToLines(construct, overlongLines, coveredEnd);
            }

            if (node is AttributeListSyntax or InterpolatedStringExpressionSyntax)
            {
                continue;
            }

            AddBraces(node, braceDepthChanges, overlongLines);

            var inside = surroundings.Inside(node);

            foreach (var child in node.ChildNodes().Reverse())
            {
                pending.Push((child, inside.Enter(child)));
            }
        }

        var braceDepth = 0;

        for (var index = 0; index < overlongLines.Count; index++)
        {
            braceDepth += braceDepthChanges[index];
            overlongLines[index].BraceDepth = braceDepth;
        }

        return outermost;
    }

    /// <summary>
    /// Adds a break point the walk reached to the break point around it
    /// </summary>
    /// <param name="construct">The break point</param>
    /// <param name="around">The break points around the code the walk reached last, the innermost one on top; receives the break point</param>
    /// <param name="outermost">Receives a break point that lies inside no other one</param>
    private static void AddToBreakPointAround(WidthConstruct construct, Stack<WidthConstruct> around, List<WidthConstruct> outermost)
    {
        while (around.Count > 0
               && around.Peek().Span.End <= construct.Span.Start)
        {
            around.Pop();
        }

        (around.Count > 0 ? around.Peek().InnerBreakPoints : outermost).Add(construct);
        around.Push(construct);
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
    /// Records the braces of a node for the lines over the maximum between them, when the layout puts each brace and the code
    /// between them on lines of their own and indents that code by one level
    /// </summary>
    /// <param name="node">The node</param>
    /// <param name="braceDepthChanges">Receives, by the index of a line, how much deeper in braces it lies than the line in front of it</param>
    /// <param name="overlongLines">The lines over the maximum, in text order</param>
    private static void AddBraces(SyntaxNode node, int[] braceDepthChanges, List<OverlongLine> overlongLines)
    {
        if (JoinedConstructUtilities.HoldsCodeBetweenBraces(node) == false)
        {
            return;
        }

        var openBrace = node.ChildTokens().FirstOrDefault(static token => token.IsKind(SyntaxKind.OpenBraceToken));
        var closeBrace = node.GetLastToken();

        if (openBrace.Span.IsEmpty
            || closeBrace.IsKind(SyntaxKind.CloseBraceToken) == false)
        {
            return;
        }

        var first = FindLine(overlongLines, openBrace.SpanStart);
        var end = FindLine(overlongLines, closeBrace.SpanStart);

        if (first < end
            && overlongLines[first].Span.Start <= openBrace.SpanStart)
        {
            first++;
        }

        if (first < end)
        {
            braceDepthChanges[first]++;
            braceDepthChanges[end]--;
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
    /// Breaks the break points the lines select fully, each once. The first break point of a line breaks when no line in front of
    /// it can move it, be it through a break of this run or one the line in front still has left: that line may stay too long and
    /// break there in a later run. An <c>orderby</c> clause and a <c>for</c> header it breaks, or breaks something in, are marked,
    /// so the phases keep their line breaks, and one that a break can move loses its mark, so the phases join it and it is
    /// measured on one line again (FMT-BREAK-088, FMT-BREAK-099). A break takes marks only behind itself, so the repetition ends
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="overlongLines">The lines over the maximum that have a break point, in text order; at least one</param>
    /// <param name="outermost">The break points that lie inside no other one, in text order</param>
    /// <param name="lines">The lines of the document</param>
    /// <param name="context">The formatting context</param>
    /// <returns>The document with the line breaks inserted</returns>
    private static SyntaxNode Break(SyntaxNode root,
                                    List<OverlongLine> overlongLines,
                                    List<WidthConstruct> outermost,
                                    TextLineCollection lines,
                                    FormattingContext context)
    {
        var edits = new Dictionary<SyntaxToken, SyntaxToken>();
        var brokenNodes = new HashSet<SyntaxNode>();
        var movedNodes = new HashSet<SyntaxNode>();
        var brokenConstructs = new HashSet<WidthConstruct>();
        var markedNodes = WidthWrapMarks.GetMarked(root).ToList();
        var measured = new HashSet<WidthConstruct>();
        var waitingEnd = -1;

        // A break point in front of a construct that carries a mark can take the mark, and with it the line breaks
        var keepsBreakPointsInFront = markedNodes.Count > 0 || HoldsMarkable(outermost);

        foreach (var line in overlongLines)
        {
            var waits = line.Span.Start <= waitingEnd;

            // Any break point of the line may still break before the line is laid out for good, so a line that one of them moves
            // is not measured yet
            waitingEnd = Math.Max(waitingEnd,
                                  MovedLines.GetEnd(line.BreakPoints
                                                        .Where(measured.Add)
                                                        .SelectMany(static measuredBreakPoint => measuredBreakPoint.UnbrokenGaps)
                                                        .OrderBy(static gap => gap.Right.SpanStart),
                                                    root,
                                                    lines));

            var breakPoints = line.SelectBreakPoints(outermost, brokenConstructs, waits, keepsBreakPointsInFront, context.MaximumLineLength);

            foreach (var breakPoint in breakPoints)
            {
                brokenNodes.Add(breakPoint.Node);

                if (breakPoint.Surroundings.ForStatement is { } forStatement)
                {
                    brokenNodes.Add(forStatement);
                }
            }

            foreach (var gap in breakPoints.SelectMany(static breakPoint => breakPoint.UnbrokenGaps))
            {
                LineBreakTriviaUtilities.EndLineInGap(gap.Left, gap.Right, context.EndOfLine, true, edits);
            }

            movedNodes.UnionWith(GetMovedNodes(markedNodes, breakPoints, root, lines));
        }

        return TokenRewriter.RewriteTokensAndNodes(root,
                                                   token => edits.TryGetValue(token, out var edit) ? edit : token,
                                                   (node, rewritten) => UpdateMark(node, rewritten, brokenNodes, movedNodes));
    }

    /// <summary>
    /// Determines whether one of the given break points, or one inside them, belongs to a construct that carries a mark once the
    /// wrap by width broke it
    /// </summary>
    /// <param name="breakPoints">The break points</param>
    /// <returns><see langword="true"/> if one does</returns>
    private static bool HoldsMarkable(List<WidthConstruct> breakPoints)
    {
        var pending = new Stack<WidthConstruct>(breakPoints);

        while (pending.Count > 0)
        {
            var breakPoint = pending.Pop();

            if (breakPoint.Surroundings.ForStatement != null
                || WidthWrapMarks.IsMarkable(breakPoint.Node))
            {
                return true;
            }

            breakPoint.InnerBreakPoints.ForEach(pending.Push);
        }

        return false;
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
            return WidthWrapMarks.Mark(rewritten, CountKeptLineBreaks(node));
        }

        return movedNodes.Contains(node)
                   ? WidthWrapMarks.Unmark(rewritten)
                   : rewritten;
    }

    /// <summary>
    /// Gets the marked constructs that breaking the given break points can move
    /// </summary>
    /// <param name="markedNodes">The marked constructs of the document</param>
    /// <param name="breakPoints">The break points</param>
    /// <param name="root">The root of the document</param>
    /// <param name="lines">The lines of the document</param>
    /// <returns>The constructs</returns>
    private static IEnumerable<SyntaxNode> GetMovedNodes(List<SyntaxNode> markedNodes,
                                                         List<WidthConstruct> breakPoints,
                                                         SyntaxNode root,
                                                         TextLineCollection lines)
    {
        if (markedNodes.Count == 0)
        {
            return [];
        }

        var movedNodes = new List<SyntaxNode>();
        var movedEnd = 0;

        foreach (var gaps in breakPoints.Select(static breakPoint => breakPoint.UnbrokenGaps).OrderBy(static gaps => gaps[0].Left.Span.End))
        {
            var firstPosition = gaps[0].Left.Span.End;

            // What a gap moves that a break in front moves already is part of what that one moves
            if (gaps[gaps.Count - 1].Right.SpanStart < movedEnd)
            {
                continue;
            }

            movedEnd = Math.Max(movedEnd, MovedLines.GetEnd(gaps, root, lines));
            movedNodes.AddRange(markedNodes.Where(node => node.SpanStart >= firstPosition
                                                          && node.SpanStart < movedEnd));
        }

        return movedNodes;
    }

    #endregion // Methods
}