using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Places the later lines of the parts that keep their code in the layout-only mode (FMT-PIPE-035), and is the only owner
/// of their columns: no rule of the indentation phase that places a kind of line applies inside a part. A part's first
/// token stands where the layout puts it, and each later line of the part moves by as many columns as the token it hangs
/// from: its anchor, the token the alignment contributors laid the line out from, as the layout model records it
/// (<see cref="TokenLayout.Anchor"/>). An anchor inside the part, in front of the line, moves where the layout and the joins
/// put it, so a line that hangs from a token a join moved, or from a token on a line placed that way, keeps its offset to
/// that token. A line without an anchor in front of it inside the part, such as a line placed by its depth alone, moves by
/// the part's shift, the number of columns the part's first token moves. A raw string literal decides for every line inside
/// it: a line of its interpolation holes, at any depth and also in a hole of another interpolated string nested in one of
/// them, moves with the literal's opening quotes (the raw string's own alignment is replaced by that move,
/// <see cref="GetKeptColumnReader"/>); outside every raw string literal, a line that starts in a hole of another
/// interpolated string keeps its column. A line of a comment moves with the token in front of which it stands; a comment
/// line in column 0, the line of a directive other than <c>#region</c> and <c>#endregion</c>, and a line of disabled text
/// keep their column, as moved code keeps them (<see cref="SyntaxIndentationUtilities.KeepsItsColumn"/>), also inside a raw
/// string literal. A line that keeps its column keeps the whitespace in front of it as written and does not move with a raw
/// string literal around it (<see cref="LayoutModel.SetKeepingWhitespace"/>), and a line inside another string literal or a
/// comment that spans lines starts no line the phase places, so it keeps its column as well. The lines above a part that
/// keeps them (FMT-PIPE-037) are placed by the same rules as the comment lines in front of a later token of the part, and
/// move by the part's shift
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
    /// Places the later lines of every part, and the lines above every part that keeps them. When
    /// <paramref name="recordsFailures"/> is set, a part one of whose moving lines, by the part's shift or with a token a join
    /// moved, would start left of the column of the line on which the target starts is recorded as a part that cannot keep its
    /// code (FMT-PIPE-035), and a part one of whose moving lines above it would start there is recorded as a part whose lines
    /// above cannot stay with it (FMT-PIPE-037)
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
            if (tokens[partIndex] is { Length: > 0 } partTokens)
            {
                PlacePart(root, text, lineStarts, model, context, keptParts, partIndex, partTokens, recordsFailures);
            }
        }
    }

    /// <summary>
    /// Gets the reader of the column a token of a part is written in, which the moves of the lines of multi-line raw string
    /// literals use, so a raw string literal inside a part moves all its lines with its opening quotes instead of aligning
    /// them under them (FMT-PIPE-035)
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <returns>The reader, which gives <see langword="null"/> for a token of no part; <see langword="null"/> when the run keeps no part</returns>
    public static Func<SyntaxToken, int?> GetKeptColumnReader(FormattingContext context)
    {
        if (context.KeptParts is not { } keptParts)
        {
            return null;
        }

        return token => keptParts.TryGetOriginalColumn(token, out var column) ? column : null;
    }

    /// <summary>
    /// Places the later lines of one part, and the lines above it where it keeps them, which move by the part's shift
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
                                  SourceText text,
                                  LineStartIndex lineStarts,
                                  LayoutModel model,
                                  FormattingContext context,
                                  KeptParts keptParts,
                                  int partIndex,
                                  SyntaxToken[] partTokens,
                                  bool recordsFailures)
    {
        if (keptParts.KeepsLinesAbove(partIndex))
        {
            PlaceCommentLines(root,
                              text,
                              lineStarts,
                              model,
                              context,
                              keptParts,
                              partIndex,
                              partTokens[0],
                              GetDelta(model, keptParts, partIndex, partTokens, 0),
                              false,
                              partTokens[partTokens.Length - 1].Span.End,
                              recordsFailures,
                              true);
        }

        for (var tokenIndex = 1; tokenIndex < partTokens.Length; tokenIndex++)
        {
            // A token whose line break a join removed follows the line in front of it, which places it
            if (keptParts.StartsLine(partIndex, tokenIndex) == false
                || LayoutComputer.IsFirstOnLine(partTokens[tokenIndex]) == false)
            {
                continue;
            }

            PlacePartLine(root, text, lineStarts, model, context, keptParts, partIndex, partTokens, tokenIndex, recordsFailures);
        }

        if (recordsFailures)
        {
            RecordRawStringLinesLeftOfTarget(root, text, model, context, keptParts, partIndex, partTokens);
        }
    }

    /// <summary>
    /// Places the line a later token of a part starts, and the lines the trivia in front of the token starts. A line in a hole
    /// of an interpolated string that is no raw string literal keeps its column; every other line moves with its anchor
    /// </summary>
    /// <param name="root">The root of the indentation phase</param>
    /// <param name="text">The text of the root</param>
    /// <param name="lineStarts">The line starts of the root</param>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="partTokens">The tokens of the part</param>
    /// <param name="tokenIndex">The index of the token that starts the line</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    private static void PlacePartLine(SyntaxNode root,
                                      SourceText text,
                                      LineStartIndex lineStarts,
                                      LayoutModel model,
                                      FormattingContext context,
                                      KeptParts keptParts,
                                      int partIndex,
                                      SyntaxToken[] partTokens,
                                      int tokenIndex,
                                      bool recordsFailures)
    {
        var token = partTokens[tokenIndex];
        var partEnd = partTokens[partTokens.Length - 1].Span.End;
        var lineNumber = LayoutComputer.GetLine(token);
        var interpolatedString = GetEnclosingInterpolatedString(token, TextSpan.FromBounds(partTokens[0].SpanStart, partEnd));
        var keepsColumn = interpolatedString != null
                          && IsRawString(interpolatedString) == false;
        var anchor = GetLineAnchor(model, lineNumber, interpolatedString);
        var delta = GetDelta(model, keptParts, partIndex, partTokens, GetAnchorIndex(partTokens, tokenIndex, anchor));

        PlaceCommentLines(root,
                          text,
                          lineStarts,
                          model,
                          context,
                          keptParts,
                          partIndex,
                          token,
                          delta,
                          keepsColumn,
                          partEnd,
                          recordsFailures,
                          false);

        if (lineStarts.TryGetLineStartColumn(lineNumber, out var writtenColumn))
        {
            if (keepsColumn)
            {
                model.SetKeepingWhitespace(lineNumber, new TokenLayout(writtenColumn, Source, anchor));
            }
            else
            {
                PlaceLine(model, context, keptParts, partIndex, lineNumber, writtenColumn + delta, anchor, recordsFailures, false);
            }
        }
    }

    /// <summary>
    /// Gets the token a later line of a part moves with: for a line in a hole of a raw string literal, the literal's first
    /// token, so the line moves with its opening quotes; otherwise the anchor the layout model records for the line
    /// </summary>
    /// <param name="model">The layout model</param>
    /// <param name="lineNumber">The line</param>
    /// <param name="interpolatedString">The interpolated string that decides for the line (<see cref="GetEnclosingInterpolatedString"/>), or <see langword="null"/></param>
    /// <returns>The token, or <see langword="default"/> when the line has no anchor</returns>
    private static SyntaxToken GetLineAnchor(LayoutModel model, int lineNumber, InterpolatedStringExpressionSyntax interpolatedString)
    {
        if (interpolatedString != null
            && IsRawString(interpolatedString))
        {
            return interpolatedString.GetFirstToken();
        }

        return model.TryGetLayout(lineNumber, out var layout)
                   ? layout.Anchor
                   : default;
    }

    /// <summary>
    /// Gets the interpolated string inside a part that decides for a token standing in one of its holes: the innermost raw
    /// string literal around the token, because a raw string literal decides for every line inside it at any depth of holes,
    /// also for a line in a hole of another interpolated string nested in one of its holes; otherwise the innermost
    /// interpolated string around the token
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="partSpan">The span of the part, from its first token through its last</param>
    /// <returns>The interpolated string, or <see langword="null"/> when the token stands in no hole inside the part</returns>
    private static InterpolatedStringExpressionSyntax GetEnclosingInterpolatedString(SyntaxToken token, TextSpan partSpan)
    {
        InterpolatedStringExpressionSyntax innermost = null;

        for (var node = token.Parent; node != null && partSpan.Contains(node.Span); node = node.Parent)
        {
            if (node is InterpolatedStringExpressionSyntax interpolatedString)
            {
                if (IsRawString(interpolatedString))
                {
                    return interpolatedString;
                }

                innermost ??= interpolatedString;
            }
        }

        return innermost;
    }

    /// <summary>
    /// Determines whether an interpolated string is a raw string literal, whose lines move with its opening quotes
    /// </summary>
    /// <param name="interpolatedString">The interpolated string</param>
    /// <returns><see langword="true"/> if the string is a raw string literal</returns>
    private static bool IsRawString(InterpolatedStringExpressionSyntax interpolatedString)
    {
        return interpolatedString.StringStartToken.IsKind(SyntaxKind.InterpolatedMultiLineRawStringStartToken)
               || interpolatedString.StringStartToken.IsKind(SyntaxKind.InterpolatedSingleLineRawStringStartToken);
    }

    /// <summary>
    /// Records a part as one that cannot keep its code when a line of a multi-line raw string literal inside it, which moves
    /// with the literal's opening quotes, would start left of the column of the line on which the target starts
    /// (FMT-PIPE-035). The column is read without the floor at 0 the written line gets, so a line the move would cut off at
    /// column 0 counts as well where the target's line starts there. A line the move does not write, an empty one or one inside nested text, does not count
    /// (<see cref="RawStringLineUtilities.MovesLine"/>); a line a token starts is counted where it is placed
    /// </summary>
    /// <param name="root">The root of the indentation phase</param>
    /// <param name="text">The text of the root</param>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="partTokens">The tokens of the part</param>
    private static void RecordRawStringLinesLeftOfTarget(SyntaxNode root,
                                                         SourceText text,
                                                         LayoutModel model,
                                                         FormattingContext context,
                                                         KeptParts keptParts,
                                                         int partIndex,
                                                         SyntaxToken[] partTokens)
    {
        if (context.RootLineStartColumn is not { } rootLineStartColumn)
        {
            return;
        }

        foreach (var token in partTokens)
        {
            if (token.Parent is not { } literal
                || literal.GetFirstToken() != token
                || RawStringLiteralUtilities.IsMultiLineRawStringLiteral(literal) == false)
            {
                continue;
            }

            var closingLineNumber = text.Lines.GetLineFromPosition(literal.Span.End).LineNumber;

            for (var lineNumber = text.Lines.GetLineFromPosition(literal.SpanStart).LineNumber + 1; lineNumber <= closingLineNumber; lineNumber++)
            {
                var line = text.Lines[lineNumber];

                if (RawStringLineUtilities.MovesLine(root, line)
                    && model.TryGetLayout(lineNumber, out _) == false
                    && RawStringLiteralUtilities.GetLeadingWhitespaceLength(line.ToString()) + model.GetRawStringShift(lineNumber)
                       < rootLineStartColumn)
                {
                    keptParts.MarkFailed(partIndex);

                    return;
                }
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
    /// Places the lines that a comment, a directive, or disabled text in front of a later token of a part starts, or in front
    /// of the part's first token, above the part's first line, where the part keeps the lines above it (FMT-PIPE-037). A line
    /// that keeps its column keeps the whitespace in front of it as written, also in front of a directive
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
    /// <param name="keepsColumn">Whether the token's line keeps its column, as a line that starts in a hole of an interpolated string outside every raw string literal of the part does, and so does every line in front of the token</param>
    /// <param name="partEnd">The end of the part</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    /// <param name="isAbovePart">Whether the lines stand above the part, in front of its first token</param>
    private static void PlaceCommentLines(SyntaxNode root,
                                          SourceText text,
                                          LineStartIndex lineStarts,
                                          LayoutModel model,
                                          FormattingContext context,
                                          KeptParts keptParts,
                                          int partIndex,
                                          SyntaxToken token,
                                          int delta,
                                          bool keepsColumn,
                                          int partEnd,
                                          bool recordsFailures,
                                          bool isAbovePart)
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

            if (keepsColumn
                || trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                || SyntaxIndentationUtilities.KeepsItsColumn(root, text, text.Lines[lineNumber], partEnd))
            {
                model.SetKeepingWhitespace(lineNumber, new TokenLayout(writtenColumn, Source, token));
            }
            else
            {
                PlaceLine(model, context, keptParts, partIndex, lineNumber, writtenColumn + delta, token, recordsFailures, isAbovePart);
            }
        }
    }

    /// <summary>
    /// Places one moving line of a part or above it. A line that would start left of the column of the line on which the
    /// target starts is recorded, when <paramref name="recordsFailures"/> is set, as a part that cannot keep its code, or, for
    /// a line above the part, as a part whose lines above cannot stay with it
    /// </summary>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context</param>
    /// <param name="keptParts">The parts</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="lineNumber">The line</param>
    /// <param name="column">The column of the line</param>
    /// <param name="anchor">The anchor of the line, which the layout keeps for the next sweep</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    /// <param name="isAbovePart">Whether the line stands above the part</param>
    private static void PlaceLine(LayoutModel model,
                                  FormattingContext context,
                                  KeptParts keptParts,
                                  int partIndex,
                                  int lineNumber,
                                  int column,
                                  SyntaxToken anchor,
                                  bool recordsFailures,
                                  bool isAbovePart)
    {
        model.Set(lineNumber, new TokenLayout(column, Source, anchor));

        if (recordsFailures
            && context.RootLineStartColumn is { } rootLineStartColumn
            && column < rootLineStartColumn)
        {
            if (isAbovePart)
            {
                keptParts.MarkLinesAboveFailed(partIndex);
            }
            else
            {
                keptParts.MarkFailed(partIndex);
            }
        }
    }

    #endregion // Methods
}