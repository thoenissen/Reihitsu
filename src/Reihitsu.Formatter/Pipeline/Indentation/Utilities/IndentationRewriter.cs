using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Applies the computed layout model to a syntax tree by writing each line's column in front of the element its text
/// starts at, as <see cref="LineStartIndex"/> names it, then moving the lines of multi-line raw string literals by the
/// shifts the same model computed
/// </summary>
internal static class IndentationRewriter
{
    #region Methods

    /// <summary>
    /// Applies indentation from the layout model to the syntax tree. Every line is placed first, at the layout's column
    /// before the move; then the content lines, the hole lines, and the closing marker of each multi-line raw string
    /// literal move to the column <see cref="LayoutModel.GetColumnAfterRawStringShift"/> gives their line, which adds the
    /// shift every anchor on those lines was measured with, so the literal's closing marker ends up under its opening
    /// quotes (FMT-RAW-001). A placed line moves from the layout's column, not from the whitespace written for it, so a
    /// line whose column is below 0 before the move gets no whitespace here and its column from the move. The model
    /// numbers the lines of the root's tree, and placing lines changes no line break, so the rewritten tree has the same
    /// line numbers; the root is the root of its own tree, as <see cref="IndentationPhase"/> makes an attached input.
    /// Every token is placed in one walk of the tree (<see cref="TokenRewriter"/>), so the cost grows with the number of
    /// tokens
    /// </summary>
    /// <param name="root">The syntax tree root</param>
    /// <param name="model">The computed layout model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree with corrected indentation</returns>
    public static SyntaxNode Apply(SyntaxNode root, LayoutModel model, CancellationToken cancellationToken)
    {
        var lineStarts = LineStartIndex.For(root.SyntaxTree);
        var placedColumns = new Dictionary<int, int>();
        var indented = TokenRewriter.RewriteTokens(root, token => ApplyIndentation(token, lineStarts, model, placedColumns, cancellationToken));

        return RawStringLineShifts.MoveLines(indented,
                                             (lineNumber, writtenColumn) => model.GetColumnAfterRawStringShift(lineNumber,
                                                                                                               placedColumns.TryGetValue(lineNumber,
                                                                                                                                         out var placedColumn)
                                                                                                                   ? placedColumn
                                                                                                                   : writtenColumn),
                                             cancellationToken);
    }

    #endregion // Methods

    #region Private methods

    /// <summary>
    /// Applies indentation to a single token based on the layout model. The text of a line starts at one element, which
    /// <see cref="LineStartIndex"/> names: a comment, directive, documentation comment, or disabled text in the token's
    /// leading trivia, or the token itself. The line's column is written in front of that element, replacing the whitespace
    /// that stands there, and nowhere else on the line; every other trivia keeps its text. Each element's line is the one
    /// Roslyn's line table gives its position, which is the line the layout model numbers. A whitespace-only line at the
    /// end of the leading trivia of a token without text, such as the end of the file, takes the column its line has
    /// </summary>
    /// <param name="token">The token of the input tree, whose positions are those <paramref name="lineStarts"/> indexes</param>
    /// <param name="lineStarts">The line starts of the tree</param>
    /// <param name="model">The computed layout model</param>
    /// <param name="placedColumns">Receives the column before the move of every line placed, and of every later line of a placed <c>///</c> comment</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The token with corrected indentation</returns>
    private static SyntaxToken ApplyIndentation(SyntaxToken token,
                                                LineStartIndex lineStarts,
                                                LayoutModel model,
                                                Dictionary<int, int> placedColumns,
                                                CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (token.IsMissing)
        {
            return token;
        }

        var trivia = token.LeadingTrivia;
        var result = new List<SyntaxTrivia>(trivia.Count + 1);
        var pendingWhitespace = new List<SyntaxTrivia>();
        var placesLine = false;

        for (var triviaIndex = 0; triviaIndex < trivia.Count; triviaIndex++)
        {
            var triviaItem = trivia[triviaIndex];

            if (triviaItem.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                pendingWhitespace.Add(triviaItem);

                continue;
            }

            if (triviaItem.IsKind(SyntaxKind.EndOfLineTrivia) == false
                && lineStarts.IsLineStart(triviaItem.FullSpan.Start, out var lineNumber))
            {
                placesLine = true;
                triviaItem = WriteTriviaLineStart(result, pendingWhitespace, triviaItem, lineNumber, lineStarts, model, placedColumns);
            }
            else
            {
                result.AddRange(pendingWhitespace);
            }

            pendingWhitespace.Clear();
            result.Add(triviaItem);
        }

        if (token.Span.IsEmpty == false
            && lineStarts.IsLineStart(token.SpanStart, out var tokenLine))
        {
            placesLine = true;

            WriteLineStart(result, pendingWhitespace, tokenLine, model, placedColumns, false);
        }
        else if (token.Span.IsEmpty
                 && pendingWhitespace.Count > 0
                 && TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, trivia.Count - pendingWhitespace.Count)
                 && model.TryGetLayout(lineStarts.GetLine(token.SpanStart), out _))
        {
            placesLine = true;

            WriteLineStart(result, pendingWhitespace, lineStarts.GetLine(token.SpanStart), model, placedColumns, false);
        }
        else
        {
            result.AddRange(pendingWhitespace);
        }

        return placesLine
                   ? token.WithLeadingTrivia(SyntaxFactory.TriviaList(result))
                   : token;
    }

    /// <summary>
    /// Writes the start of a line whose text starts at a trivia element, as <see cref="WriteLineStart"/> describes. When the
    /// element is a <c>///</c> comment on a line with a layout, its later exterior markers are aligned under its first one,
    /// and its later lines take the column of its first line, before the move as after it
    /// </summary>
    /// <param name="result">The rebuilt trivia list</param>
    /// <param name="whitespace">The whitespace in front of the element</param>
    /// <param name="triviaItem">The trivia element the line starts at, as in the input tree</param>
    /// <param name="lineNumber">The 0-based line the element starts</param>
    /// <param name="lineStarts">The line starts of the tree</param>
    /// <param name="model">The layout model</param>
    /// <param name="placedColumns">Receives the column before the move of the line, and of every later line of a placed <c>///</c> comment</param>
    /// <returns>The trivia element to write at the start of the line</returns>
    private static SyntaxTrivia WriteTriviaLineStart(List<SyntaxTrivia> result,
                                                     List<SyntaxTrivia> whitespace,
                                                     SyntaxTrivia triviaItem,
                                                     int lineNumber,
                                                     LineStartIndex lineStarts,
                                                     LayoutModel model,
                                                     Dictionary<int, int> placedColumns)
    {
        if (WriteLineStart(result, whitespace, lineNumber, model, placedColumns, IsNonRegionDirectiveTrivia(triviaItem)) is not { } column
            || KeptDocumentationComments.IsSingleLineDocumentationComment(triviaItem) == false)
        {
            return triviaItem;
        }

        var lastLine = lineStarts.GetLine(triviaItem.Span.End - 1);

        if (lastLine == lineNumber)
        {
            return triviaItem;
        }

        for (var continuationLine = lineNumber + 1; continuationLine <= lastLine; continuationLine++)
        {
            placedColumns[continuationLine] = column;
        }

        return KeptDocumentationComments.AlignLaterLines(triviaItem, column);
    }

    /// <summary>
    /// Writes the start of a line in place of the whitespace in front of the element its text starts at. A line that keeps
    /// its whitespace (<see cref="LayoutModel.KeepsWhitespace"/>) keeps it as written, whatever starts the line. Otherwise
    /// the whitespace in front of an active non-region directive is removed, so the directive starts in column 0. A line with a layout gets
    /// its column before the lines of multi-line raw string literals move, and that column is recorded for the move; a
    /// column below 0, which only a line that moves has, gets no whitespace, and the move gives the line its column. A
    /// line without a layout keeps its whitespace. A byte order mark at the start of the whitespace is kept in front of
    /// whatever is written
    /// </summary>
    /// <param name="result">The rebuilt trivia list</param>
    /// <param name="whitespace">The whitespace in front of the element</param>
    /// <param name="lineNumber">The 0-based line the element starts</param>
    /// <param name="model">The layout model</param>
    /// <param name="placedColumns">Receives the column before the move of the line, when it has a layout</param>
    /// <param name="isNonRegionDirective">Whether the element is an active non-region directive</param>
    /// <returns>The layout's column before the move, or <see langword="null"/> when the line has no layout, keeps its whitespace, or starts with a directive</returns>
    private static int? WriteLineStart(List<SyntaxTrivia> result,
                                       List<SyntaxTrivia> whitespace,
                                       int lineNumber,
                                       LayoutModel model,
                                       Dictionary<int, int> placedColumns,
                                       bool isNonRegionDirective)
    {
        if (model.KeepsWhitespace(lineNumber))
        {
            result.AddRange(whitespace);

            return null;
        }

        var hasByteOrderMark = whitespace.Count > 0 && ByteOrderMarkUtilities.StartsWithByteOrderMark(whitespace[0]);

        if (isNonRegionDirective)
        {
            if (hasByteOrderMark)
            {
                result.Add(ByteOrderMarkUtilities.CreateByteOrderMarkTrivia());
            }

            return null;
        }

        if (model.TryGetLayout(lineNumber, out var layout) == false)
        {
            if (hasByteOrderMark)
            {
                result.Add(ByteOrderMarkUtilities.CreateByteOrderMarkTrivia());
            }
            else
            {
                result.AddRange(whitespace);
            }

            return null;
        }

        if (hasByteOrderMark)
        {
            result.Add(ByteOrderMarkUtilities.CreateByteOrderMarkTrivia());
        }

        placedColumns[lineNumber] = layout.Column;

        if (layout.Column > 0)
        {
            result.Add(SyntaxFactory.Whitespace(new string(' ', layout.Column)));
        }

        return layout.Column;
    }

    /// <summary>
    /// Determines whether the trivia entry represents an active non-region preprocessor directive
    /// </summary>
    /// <param name="trivia">The trivia entry to inspect</param>
    /// <returns><see langword="true"/> if the trivia is an active non-region directive; otherwise, <see langword="false"/></returns>
    private static bool IsNonRegionDirectiveTrivia(SyntaxTrivia trivia)
    {
        return trivia.HasStructure
               && trivia.GetStructure() is DirectiveTriviaSyntax { IsActive: true }
               && SyntaxTriviaUtilities.IsRegionDirective(trivia) == false;
    }

    #endregion // Private methods
}