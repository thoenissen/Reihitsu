using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Places the later lines of the parts that keep their code in the layout-only mode (FMT-PIPE-035). A part's first token
/// stands where the layout puts it, and each later line of the part moves by as many columns as the token it hangs from:
/// its anchor, the token the alignment contributors laid the line out from, as the layout model records it
/// (<see cref="TokenLayout.Anchor"/>). An anchor inside the part, in front of the line, moves where the layout and the joins
/// put it, so a line that hangs from a token a join moved, or from a token on a line placed that way, keeps its offset to
/// that token. A line without an anchor in front of it inside the part, such as a line placed by its depth alone, moves by
/// the part's shift, the number of columns the part's first token moves. A line of a comment moves with the token in front
/// of which it stands; a comment line in column 0, the line of a directive other than
/// <c>#region</c> and <c>#endregion</c>, and a line of disabled text keep their column, as moved code keeps them
/// (<see cref="SyntaxIndentationUtilities.KeepsItsColumn"/>). A line inside a string literal or a comment that spans lines
/// starts no line the phase places, so it keeps its column, and a raw string literal's lines move with its opening quotes
/// </summary>
internal static class KeptPartLayout
{
    #region Constants

    /// <summary>
    /// Debug label of the layouts this class sets
    /// </summary>
    private const string Source = "KeptPart";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Places the later lines of every part. When <paramref name="recordsFailures"/> is set, a part one of whose moving lines,
    /// by the part's shift or with a token a join moved, would start left of the column of the line on which the target starts
    /// is recorded as a part that cannot keep its code (FMT-PIPE-035)
    /// </summary>
    /// <param name="root">The root of the indentation phase</param>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    public static void Place(SyntaxNode root, LayoutModel model, FormattingContext context, bool recordsFailures)
    {
        var keptParts = context.KeptParts;

        if (keptParts == null)
        {
            return;
        }

        var tokens = keptParts.GetTokens(root);
        var lineStarts = LineStartIndex.For(root.SyntaxTree);
        var text = root.SyntaxTree.GetText();

        for (var partIndex = 0; partIndex < tokens.Length; partIndex++)
        {
            if (tokens[partIndex] is { Length: > 1 } partTokens)
            {
                PlacePart(root, text, lineStarts, model, context, keptParts, partIndex, partTokens, recordsFailures);
            }
        }
    }

    /// <summary>
    /// Places the later lines of one part
    /// </summary>
    /// <param name="root">The root of the indentation phase</param>
    /// <param name="text">The text of the root</param>
    /// <param name="lineStarts">The line starts of the root</param>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="partTokens">The tokens of the part</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    private static void PlacePart(SyntaxNode root,
                                  Microsoft.CodeAnalysis.Text.SourceText text,
                                  LineStartIndex lineStarts,
                                  LayoutModel model,
                                  FormattingContext context,
                                  KeptParts keptParts,
                                  int partIndex,
                                  SyntaxToken[] partTokens,
                                  bool recordsFailures)
    {
        var partEnd = partTokens[partTokens.Length - 1].Span.End;

        for (var tokenIndex = 1; tokenIndex < partTokens.Length; tokenIndex++)
        {
            var token = partTokens[tokenIndex];

            // A token whose line break a join removed follows the line in front of it, which places it
            if (keptParts.StartsLine(partIndex, tokenIndex) == false
                || LayoutComputer.IsFirstOnLine(token) == false)
            {
                continue;
            }

            var lineNumber = LayoutComputer.GetLine(token);
            var anchor = model.TryGetLayout(lineNumber, out var layout)
                             ? layout.Anchor
                             : default;
            var delta = GetDelta(model, keptParts, partIndex, partTokens, GetAnchorIndex(partTokens, tokenIndex, anchor));

            PlaceCommentLines(root, text, lineStarts, model, context, keptParts, partIndex, token, delta, partEnd, recordsFailures);

            if (lineStarts.TryGetLineStartColumn(lineNumber, out var writtenColumn))
            {
                PlaceLine(model, context, keptParts, partIndex, lineNumber, writtenColumn + delta, anchor, recordsFailures);
            }
        }
    }

    /// <summary>
    /// Gets the index of a line's anchor among the tokens of its part: the index of the anchor when it is a token of the part
    /// in front of the token that starts the line, and 0, the part's first token, otherwise, so the line moves by the part's
    /// shift
    /// </summary>
    /// <param name="partTokens">The tokens of the part</param>
    /// <param name="tokenIndex">The index of the token that starts the line</param>
    /// <param name="anchor">The anchor the layout model records for the line, or <see langword="default"/></param>
    /// <returns>The index of the token the line moves with</returns>
    private static int GetAnchorIndex(SyntaxToken[] partTokens, int tokenIndex, SyntaxToken anchor)
    {
        if (anchor.RawKind == 0)
        {
            return 0;
        }

        var low = 0;
        var high = tokenIndex - 1;

        while (low <= high)
        {
            var middle = low + ((high - low) / 2);
            var start = partTokens[middle].SpanStart;

            if (start == anchor.SpanStart)
            {
                return partTokens[middle] == anchor ? middle : 0;
            }

            if (start < anchor.SpanStart)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        return 0;
    }

    /// <summary>
    /// Gets the number of columns a token of a part moves: from the column it is written in to the column the layout puts it
    /// in, measured on its line as placed so far, with the joins in front of it on that line
    /// </summary>
    /// <param name="model">The layout model</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="partTokens">The tokens of the part</param>
    /// <param name="tokenIndex">The index of the token</param>
    /// <returns>The number of columns, negative for a move to the left</returns>
    private static int GetDelta(LayoutModel model, KeptParts keptParts, int partIndex, SyntaxToken[] partTokens, int tokenIndex)
    {
        return LayoutComputer.GetAdjustedColumn(partTokens[tokenIndex], model) - keptParts.GetOriginalColumn(partIndex, tokenIndex);
    }

    /// <summary>
    /// Places the lines that a comment, a directive, or disabled text in front of a later token of a part starts
    /// </summary>
    /// <param name="root">The root of the indentation phase</param>
    /// <param name="text">The text of the root</param>
    /// <param name="lineStarts">The line starts of the root</param>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="token">The token in front of which the trivia stands</param>
    /// <param name="delta">The number of columns the token's line moves by</param>
    /// <param name="partEnd">The end of the part</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    private static void PlaceCommentLines(SyntaxNode root,
                                          Microsoft.CodeAnalysis.Text.SourceText text,
                                          LineStartIndex lineStarts,
                                          LayoutModel model,
                                          FormattingContext context,
                                          KeptParts keptParts,
                                          int partIndex,
                                          SyntaxToken token,
                                          int delta,
                                          int partEnd,
                                          bool recordsFailures)
    {
        var tokenLine = LayoutComputer.GetLine(token);

        foreach (var trivia in token.LeadingTrivia)
        {
            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                || trivia.IsKind(SyntaxKind.EndOfLineTrivia)
                || lineStarts.IsLineStart(trivia.FullSpan.Start, out var lineNumber) == false
                || lineNumber == tokenLine
                || lineStarts.TryGetLineStartColumn(lineNumber, out var writtenColumn) == false)
            {
                continue;
            }

            if (trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                || SyntaxIndentationUtilities.KeepsItsColumn(root, text, text.Lines[lineNumber], partEnd))
            {
                model.Set(lineNumber, new TokenLayout(writtenColumn, Source, token));
            }
            else
            {
                PlaceLine(model, context, keptParts, partIndex, lineNumber, writtenColumn + delta, token, recordsFailures);
            }
        }
    }

    /// <summary>
    /// Places one moving line of a part
    /// </summary>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="lineNumber">The line</param>
    /// <param name="column">The column of the line</param>
    /// <param name="anchor">The anchor of the line, which the layout keeps for the next sweep</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    private static void PlaceLine(LayoutModel model, FormattingContext context, KeptParts keptParts, int partIndex, int lineNumber, int column, SyntaxToken anchor, bool recordsFailures)
    {
        model.Set(lineNumber, new TokenLayout(column, Source, anchor));

        if (recordsFailures
            && context.RootLineStartColumn is { } rootLineStartColumn
            && column < rootLineStartColumn)
        {
            keptParts.MarkFailed(partIndex);
        }
    }

    #endregion // Methods
}