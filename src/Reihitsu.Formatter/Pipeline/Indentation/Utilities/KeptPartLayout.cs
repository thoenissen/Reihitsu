using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Places the later lines of the parts that keep their code in the layout-only mode (FMT-PIPE-035). A part's first token
/// stands where the layout puts it, and each later line of the part moves by as many columns as the line it hangs from: the
/// nearest earlier line of the part, as written, that starts at or left of the line's column, or else the part's first line.
/// A line that hangs from the part's first line moves by the part's shift, the number of columns the part's first token
/// moves. A line that hangs from a line a join removed follows the token that started that line, which the join moved
/// onto an earlier line, and keeps its offset to it; so does every line that hangs from such a line. A line of a comment
/// moves with the token in front of which it stands; a comment line in column 0, the line of a directive other than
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
        var deltas = new int[partTokens.Length];
        var lineStack = new Stack<int>();
        var partEnd = partTokens[partTokens.Length - 1].Span.End;

        deltas[0] = LayoutComputer.GetAdjustedColumn(partTokens[0], model) - keptParts.GetOriginalColumn(partIndex, 0);

        for (var tokenIndex = 1; tokenIndex < partTokens.Length; tokenIndex++)
        {
            var token = partTokens[tokenIndex];

            if (keptParts.StartsLine(partIndex, tokenIndex) == false)
            {
                continue;
            }

            var originalColumn = keptParts.GetOriginalColumn(partIndex, tokenIndex);

            while (lineStack.Count > 0
                   && keptParts.GetOriginalColumn(partIndex, lineStack.Peek()) > originalColumn)
            {
                lineStack.Pop();
            }

            var anchorIndex = lineStack.Count > 0 ? lineStack.Peek() : 0;

            lineStack.Push(tokenIndex);

            if (LayoutComputer.IsFirstOnLine(token) == false)
            {
                // A join removed the line break in front of the token, which now follows the line in front of it
                deltas[tokenIndex] = LayoutComputer.GetAdjustedColumn(token, model) - originalColumn;

                continue;
            }

            deltas[tokenIndex] = deltas[anchorIndex];

            PlaceCommentLines(root, text, lineStarts, model, context, keptParts, partIndex, token, deltas[tokenIndex], partEnd, recordsFailures);

            var lineNumber = LayoutComputer.GetLine(token);

            if (lineStarts.TryGetLineStartColumn(lineNumber, out var writtenColumn))
            {
                PlaceLine(model, context, keptParts, partIndex, lineNumber, writtenColumn + deltas[tokenIndex], recordsFailures);
            }
        }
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
                model.Set(lineNumber, new TokenLayout(writtenColumn, Source));
            }
            else
            {
                PlaceLine(model, context, keptParts, partIndex, lineNumber, writtenColumn + delta, recordsFailures);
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
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    private static void PlaceLine(LayoutModel model, FormattingContext context, KeptParts keptParts, int partIndex, int lineNumber, int column, bool recordsFailures)
    {
        model.Set(lineNumber, new TokenLayout(column, Source));

        if (recordsFailures
            && context.RootLineStartColumn is { } rootLineStartColumn
            && column < rootLineStartColumn)
        {
            keptParts.MarkFailed(partIndex);
        }
    }

    #endregion // Methods
}