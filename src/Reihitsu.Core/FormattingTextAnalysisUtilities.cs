using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Provides helpers for line-oriented formatting analysis
/// </summary>
public static class FormattingTextAnalysisUtilities
{
    #region Methods

    /// <summary>
    /// Finds the first non-blank line in the source text
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <returns>The zero-based line index or -1 if all lines are blank</returns>
    public static int FindFirstNonBlankLineIndex(SourceText sourceText)
    {
        for (var lineIndex = 0; lineIndex < sourceText.Lines.Count; lineIndex++)
        {
            if (IsBlankLine(sourceText, lineIndex) == false)
            {
                return lineIndex;
            }
        }

        return -1;
    }

    /// <summary>
    /// Finds the previous non-blank line before the specified line index
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="startLineIndex">Line index to start from</param>
    /// <returns>The zero-based line index or -1 if no previous non-blank line exists</returns>
    public static int FindPreviousNonBlankLineIndex(SourceText sourceText, int startLineIndex)
    {
        for (var lineIndex = startLineIndex - 1; lineIndex >= 0; lineIndex--)
        {
            if (IsBlankLine(sourceText, lineIndex) == false)
            {
                return lineIndex;
            }
        }

        return -1;
    }

    /// <summary>
    /// Gets the line indices that the trivia-based blank-line formatting never rewrites
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The line indices occupied by tracked strings, multi-line comments, and preprocessor-disabled text</returns>
    public static HashSet<int> GetNonFormattableLineIndices(SyntaxNode root, SourceText sourceText)
    {
        var lineIndices = GetStringLineIndices(root, sourceText);

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true)
                                   .Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                                    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
                                                    || trivia.IsKind(SyntaxKind.DisabledTextTrivia)))
        {
            AddIntersectingLineIndices(lineIndices, sourceText, trivia.FullSpan);
        }

        return lineIndices;
    }

    /// <summary>
    /// Gets the line indices whose first non-whitespace token matches the specified predicate
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="predicate">Predicate evaluated for each token</param>
    /// <returns>The matching line indices</returns>
    public static HashSet<int> GetLineIndicesBeginningWithToken(SyntaxNode root, SourceText sourceText, Func<SyntaxToken, bool> predicate)
    {
        var lineIndices = new HashSet<int>();

        foreach (var token in root.DescendantTokens())
        {
            if (predicate(token) == false)
            {
                continue;
            }

            var line = sourceText.Lines.GetLineFromPosition(token.SpanStart);

            if (string.IsNullOrWhiteSpace(sourceText.ToString(TextSpan.FromBounds(line.Start, token.SpanStart))))
            {
                lineIndices.Add(line.LineNumber);
            }
        }

        return lineIndices;
    }

    /// <summary>
    /// Gets the indices of the lines whose line break ends the line of an opening brace, so that the line behind each of them
    /// is the line directly below a brace (<see cref="TokenGapAnalysis.TryFindOpeningBraceLineEnd"/>). Behind a delimited
    /// comment that spans lines, it is the comment's last line, not the line on which the brace stands. A brace that the
    /// parser inserted, because incomplete code lacks it, ends no line
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The line indices</returns>
    public static HashSet<int> GetOpeningBraceLineEndIndices(SyntaxNode root, SourceText sourceText)
    {
        var lineIndices = new HashSet<int>();
        var openBrace = default(SyntaxToken);

        foreach (var token in root.DescendantTokens())
        {
            // A token without text and trivia, such as one the parser inserted, separates nothing. The end of the file always
            // decides a last brace
            if (token.FullSpan.IsEmpty
                && token.IsKind(SyntaxKind.EndOfFileToken) == false)
            {
                continue;
            }

            // Each brace is decided at the token behind it, which the walk reaches anyway: a search for that token from the root
            // would take time that grows with the depth of every brace
            if (openBrace.IsKind(SyntaxKind.OpenBraceToken)
                && TokenGapAnalysis.TryFindOpeningBraceLineEnd(openBrace.TrailingTrivia, token.LeadingTrivia, out var lineEnd, out _))
            {
                lineIndices.Add(sourceText.Lines.GetLineFromPosition(lineEnd.FullSpan.Start).LineNumber);
            }

            openBrace = token.IsKind(SyntaxKind.OpenBraceToken) && token.IsMissing == false
                            ? token
                            : default;
        }

        return lineIndices;
    }

    /// <summary>
    /// Determines whether a run of blank lines has to keep a blank line, because a directive below it may not compile
    /// otherwise, applying <see cref="TokenGapAnalysis.IsBlankLineRequiredForDirective"/> to positions in the text
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="runStart">The position at which the first line of the run starts</param>
    /// <param name="contentSearchStart">
    /// The position from which the content behind the run is searched. It lies behind <paramref name="runStart"/> when the
    /// caller removes lines in between
    /// </param>
    /// <returns><see langword="true"/> if a blank line has to stay; otherwise, <see langword="false"/></returns>
    public static bool IsBlankLineRequiredForDirective(SyntaxNode root, int runStart, int contentSearchStart)
    {
        var leadingTrivia = root.FindToken(runStart).LeadingTrivia;

        return TokenGapAnalysis.IsBlankLineRequiredForDirective(leadingTrivia,
                                                                leadingTrivia.Count(trivia => trivia.FullSpan.Start < runStart),
                                                                leadingTrivia.Count(trivia => trivia.FullSpan.Start < contentSearchStart));
    }

    /// <summary>
    /// Enumerates blank lines that immediately precede one of the specified target lines
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="targetLineIndices">Line indices that must be preceded by a blank line</param>
    /// <returns>The preceding blank lines</returns>
    public static IEnumerable<TextLine> EnumeratePrecedingBlankLines(SourceText sourceText, ISet<int> targetLineIndices)
    {
        for (var lineIndex = 1; lineIndex < sourceText.Lines.Count; lineIndex++)
        {
            if (targetLineIndices.Contains(lineIndex)
                && IsBlankLine(sourceText, lineIndex - 1))
            {
                yield return sourceText.Lines[lineIndex - 1];
            }
        }
    }

    /// <summary>
    /// Enumerates blank lines that immediately follow one of the specified target lines
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="targetLineIndices">Line indices that must be followed by a blank line</param>
    /// <returns>The following blank lines</returns>
    public static IEnumerable<TextLine> EnumerateFollowingBlankLines(SourceText sourceText, ISet<int> targetLineIndices)
    {
        for (var lineIndex = 0; lineIndex < sourceText.Lines.Count - 1; lineIndex++)
        {
            if (targetLineIndices.Contains(lineIndex)
                && IsBlankLine(sourceText, lineIndex + 1))
            {
                yield return sourceText.Lines[lineIndex + 1];
            }
        }
    }

    /// <summary>
    /// Enumerates blank lines that end with a line break and are immediately preceded by another blank line. The last line
    /// of a text, which ends with no line break, is not a blank line of a run even when it holds nothing or only whitespace:
    /// the end of the file is not a line (RH5023-001)
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="excludedLineIndices">Line indices that should be ignored</param>
    /// <returns>The blank lines that follow another blank line</returns>
    public static IEnumerable<TextLine> EnumerateConsecutiveBlankLines(SourceText sourceText, ISet<int> excludedLineIndices)
    {
        for (var lineIndex = 1; lineIndex < sourceText.Lines.Count; lineIndex++)
        {
            if (excludedLineIndices.Contains(lineIndex)
                || excludedLineIndices.Contains(lineIndex - 1))
            {
                continue;
            }

            var line = sourceText.Lines[lineIndex];

            if (line.EndIncludingLineBreak > line.End
                && IsBlankLine(sourceText, lineIndex)
                && IsBlankLine(sourceText, lineIndex - 1))
            {
                yield return line;
            }
        }
    }

    /// <summary>
    /// Gets the text of a line without the line break characters
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="line">Line</param>
    /// <returns>Line text</returns>
    public static string GetLineText(SourceText sourceText, TextLine line)
    {
        return sourceText.ToString(TextSpan.FromBounds(line.Start, line.End));
    }

    /// <summary>
    /// Gets the start index of the contiguous run of spaces and tabs that ends at the given position
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="position">Exclusive end position of the run</param>
    /// <param name="lowerBound">Lowest index the scan may reach</param>
    /// <returns>The start index of the whitespace run; equals <paramref name="position"/> when no run is present</returns>
    public static int GetLeadingWhitespaceRunStart(SourceText sourceText, int position, int lowerBound)
    {
        var start = position;

        while (start > lowerBound
               && (sourceText[start - 1] == ' ' || sourceText[start - 1] == '\t'))
        {
            start--;
        }

        return start;
    }

    /// <summary>
    /// Gets the leading whitespace of a line
    /// </summary>
    /// <param name="lineText">Line text</param>
    /// <returns>The leading whitespace</returns>
    public static string GetLeadingWhitespace(string lineText)
    {
        var length = 0;

        while (length < lineText.Length
               && char.IsWhiteSpace(lineText[length]))
        {
            length++;
        }

        return lineText.Substring(0, length);
    }

    /// <summary>
    /// Gets the index where trailing whitespace starts
    /// </summary>
    /// <param name="lineText">Line text</param>
    /// <returns>The zero-based index of trailing whitespace</returns>
    public static int GetTrailingWhitespaceStart(string lineText)
    {
        var lastNonWhitespaceIndex = lineText.Length - 1;

        while (lastNonWhitespaceIndex >= 0
               && char.IsWhiteSpace(lineText[lastNonWhitespaceIndex]))
        {
            lastNonWhitespaceIndex--;
        }

        return lastNonWhitespaceIndex + 1;
    }

    /// <summary>
    /// Determines whether the specified span contains only whitespace; a code fix that deletes a span must
    /// withhold when this does not hold, so a future analyzer defect degrades to no fix being offered instead
    /// of deleting non-whitespace text
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="span">Span to inspect</param>
    /// <returns><see langword="true"/> when the span is empty or contains only whitespace characters</returns>
    public static bool IsWhitespaceOnly(SourceText sourceText, TextSpan span)
    {
        return string.IsNullOrWhiteSpace(sourceText.GetSubText(span).ToString());
    }

    /// <summary>
    /// Determines whether the gap between two adjacent tokens violates single-space operator spacing: it holds nothing
    /// but spaces and tabs, and it is not exactly one space. A gap with a line break or a comment is no violation
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="start">Inclusive start of the gap</param>
    /// <param name="end">Exclusive end of the gap</param>
    /// <returns><see langword="true"/> if the gap is a spacing violation</returns>
    public static bool IsOperatorGapViolation(SourceText sourceText, int start, int end)
    {
        if (end <= start)
        {
            return true;
        }

        for (var index = start; index < end; index++)
        {
            var character = sourceText[index];

            if (character == '\n'
                || character == '\r'
                || (character != ' ' && character != '\t'))
            {
                return false;
            }
        }

        return end - start != 1
               || sourceText[start] != ' ';
    }

    /// <summary>
    /// Determines whether the specified token is the opening or closing brace of an interpolation, such as the braces of
    /// <c>{x}</c> in <c>$"a{x}b"</c> or of <c>{{x}}</c> in a <c>$$</c> raw string. The braces of code inside an
    /// interpolation hole, such as those of an array initializer, are not braces of the interpolation
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <returns><see langword="true"/> if the token is a brace of an interpolation</returns>
    public static bool IsInterpolationBrace(SyntaxToken token)
    {
        return token.Parent is InterpolationSyntax interpolation
               && (interpolation.OpenBraceToken == token
                   || interpolation.CloseBraceToken == token);
    }

    /// <summary>
    /// Determines whether the position lies in the text of a string or character literal, whose whitespace is part of the
    /// literal's value and must not be altered. Only the text of a string or character literal token, of an interpolated string's text, and of the start and end
    /// tokens of an interpolated multi-line raw string is content: the whitespace after the opening quotes and the
    /// indentation of the closing line spell the literal's value. The trivia in front of and behind any of these tokens,
    /// also inside an interpolation hole, is code (SHARED-DIAG-003)
    /// </summary>
    /// <param name="token">Token whose full span contains <paramref name="position"/></param>
    /// <param name="position">Position to classify: the position of a tab, or the start of a whitespace run</param>
    /// <returns><see langword="true"/> if the position lies in the text of a literal; otherwise, <see langword="false"/></returns>
    public static bool IsInsideLiteralText(SyntaxToken token, int position)
    {
        var isContentToken = token.IsKind(SyntaxKind.StringLiteralToken)
                             || token.IsKind(SyntaxKind.CharacterLiteralToken)
                             || token.IsKind(SyntaxKind.InterpolatedStringTextToken)
                             || token.IsKind(SyntaxKind.SingleLineRawStringLiteralToken)
                             || token.IsKind(SyntaxKind.MultiLineRawStringLiteralToken)
                             || token.IsKind(SyntaxKind.Utf8StringLiteralToken)
                             || token.IsKind(SyntaxKind.Utf8SingleLineRawStringLiteralToken)
                             || token.IsKind(SyntaxKind.Utf8MultiLineRawStringLiteralToken)
                             || token.IsKind(SyntaxKind.InterpolatedMultiLineRawStringStartToken)
                             || token.IsKind(SyntaxKind.InterpolatedRawStringEndToken);

        return isContentToken
               && token.Span.Contains(position);
    }

    /// <summary>
    /// Gets the tabs in a span that RH5601 reports (RH5601-001, RH5601-002, RH5601-005): every tab outside the text of a string or
    /// character literal (<see cref="IsInsideLiteralText"/>), a comment, disabled text, and the text of a directive other than
    /// <c>#region</c> and <c>#endregion</c> (<see cref="SyntaxTriviaUtilities.GetDirectiveLayoutTrivia"/>), and none on the line of an inactive directive the formatter
    /// keeps as written (<see cref="LineEndingUtilities.KeepsDisabledText"/>). The whitespace in front of the
    /// <c>///</c> of a line, a later line of a documentation comment as well as the first, is outside the comment. This is the
    /// one statement of which tab the rule reports, for its analyzer, its code fix, and the condition that withholds every
    /// other code fix (SHARED-FIX-015). The trivia of a token is walked once, however many tabs it holds, so the cost is in proportion to the
    /// length of the text; the tabs are found one after another, so a caller that needs only the first stops there
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="sourceText">Text of the document</param>
    /// <param name="span">Span to search</param>
    /// <param name="keepsInactiveDirectives">Whether the document keeps the lines of its inactive directives as written (<see cref="LineEndingUtilities.KeepsDisabledText"/> for the whole document), asked when the first such line is met, so that a caller that asks for many spans finds it once</param>
    /// <returns>The positions of the tabs, in the order of the text</returns>
    public static IEnumerable<int> GetReportedTabs(SyntaxNode root, SourceText sourceText, TextSpan span, Lazy<bool> keepsInactiveDirectives)
    {
        var position = span.Start;

        while (position < span.End)
        {
            if (sourceText[position] != '\t')
            {
                position++;

                continue;
            }

            var token = root.FindToken(position);

            foreach (var codeSpan in GetCodeSpans(token, keepsInactiveDirectives))
            {
                for (var index = System.Math.Max(position, codeSpan.Start); index < System.Math.Min(span.End, codeSpan.End); index++)
                {
                    if (sourceText[index] == '\t')
                    {
                        yield return index;
                    }
                }
            }

            position = token.FullSpan.End;
        }
    }

    /// <summary>
    /// Determines whether the specified line is blank
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="lineIndex">Line index</param>
    /// <returns><see langword="true"/> if the line is blank</returns>
    public static bool IsBlankLine(SourceText sourceText, int lineIndex)
    {
        return string.IsNullOrWhiteSpace(GetLineText(sourceText, sourceText.Lines[lineIndex]));
    }

    /// <summary>
    /// Determines whether an operator token is incorrectly spaced. An operator is spaced correctly
    /// when it is separated from the token before and the token after by exactly one space each.
    /// Gaps that span a line break or that contain a comment are left untouched, matching the
    /// formatter which only normalizes operator spacing between two tokens on the same line
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="operatorToken">Operator token to inspect</param>
    /// <returns><see langword="true"/> if the operator has a spacing violation</returns>
    public static bool HasOperatorSpacingViolation(SourceText sourceText, SyntaxToken operatorToken)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(operatorToken);
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(operatorToken);

        if (previousToken.RawKind == 0
            || nextToken.RawKind == 0)
        {
            return false;
        }

        return IsOperatorGapViolation(sourceText, previousToken.Span.End, operatorToken.SpanStart)
               || IsOperatorGapViolation(sourceText, operatorToken.Span.End, nextToken.SpanStart);
    }

    /// <summary>
    /// Gets the line indices occupied by string literals and interpolated strings
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The occupied line indices</returns>
    private static HashSet<int> GetStringLineIndices(SyntaxNode root, SourceText sourceText)
    {
        var stringLineIndices = new HashSet<int>();

        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case LiteralExpressionSyntax literalExpression when IsTrackedStringLiteral(literalExpression):
                    AddIntersectingLineIndices(stringLineIndices, sourceText, literalExpression.Span);
                    break;

                case InterpolatedStringExpressionSyntax interpolatedString:
                    AddIntersectingLineIndices(stringLineIndices, sourceText, interpolatedString.Span);
                    break;
            }
        }

        return stringLineIndices;
    }

    /// <summary>
    /// Gets the spans of a token and its trivia that are code: the token, unless it is the text of a literal
    /// (<see cref="IsInsideLiteralText"/>), and the code in its trivia
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="keepsInactiveDirectives">Whether the document keeps the lines of its inactive directives as written, found when the first such line is met</param>
    /// <returns>The spans, in the order of the text</returns>
    private static IEnumerable<TextSpan> GetCodeSpans(SyntaxToken token, Lazy<bool> keepsInactiveDirectives)
    {
        IEnumerable<TextSpan> tokenSpans = IsInsideLiteralText(token, token.SpanStart) ? [] : [token.Span];

        return GetCodeSpans(token.LeadingTrivia, keepsInactiveDirectives).Concat(tokenSpans)
                                                                         .Concat(GetCodeSpans(token.TrailingTrivia, keepsInactiveDirectives));
    }

    /// <summary>
    /// Gets the spans of the trivia in a list that are code: each trivia that is neither a comment, nor disabled text, nor a
    /// directive, the marker of each line of a <c>///</c> comment with the whitespace in front of it
    /// (<see cref="DocumentationCommentUtilities.GetExteriorMarkers"/>), and the layout of a directive
    /// (<see cref="SyntaxTriviaUtilities.GetDirectiveLayoutTrivia"/>). The line of an inactive directive the formatter keeps as
    /// written (FMT-PIPE-044) holds none
    /// </summary>
    /// <param name="triviaList">Trivia list to inspect</param>
    /// <param name="keepsInactiveDirectives">Whether the document keeps the lines of its inactive directives as written, found when the first such line is met</param>
    /// <returns>The spans, in the order of the text</returns>
    private static IEnumerable<TextSpan> GetCodeSpans(SyntaxTriviaList triviaList, Lazy<bool> keepsInactiveDirectives)
    {
        return triviaList.Where((_, index) => SyntaxTriviaUtilities.StandsOnInactiveDirectiveLine(triviaList, index) == false
                                              || keepsInactiveDirectives.Value == false)
                         .SelectMany(GetCodeTrivia)
                         .Select(static trivia => trivia.FullSpan);
    }

    /// <summary>
    /// Gets the parts of a trivia that are code (<see cref="GetCodeSpans(SyntaxTriviaList, Lazy{bool})"/>)
    /// </summary>
    /// <param name="trivia">Trivia to inspect</param>
    /// <returns>The trivia itself, or the trivia inside it that are code, in the order of the text</returns>
    private static IEnumerable<SyntaxTrivia> GetCodeTrivia(SyntaxTrivia trivia)
    {
        if (SyntaxTriviaUtilities.IsCommentOrDisabledTextTrivia(trivia))
        {
            return DocumentationCommentUtilities.GetExteriorMarkers(trivia);
        }

        return trivia.GetStructure() is DirectiveTriviaSyntax directive
                   ? SyntaxTriviaUtilities.GetDirectiveLayoutTrivia(directive)
                   : [trivia];
    }

    /// <summary>
    /// Adds every line index touched by the specified span
    /// </summary>
    /// <param name="lineIndices">Target set</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="span">Span to map</param>
    private static void AddIntersectingLineIndices(HashSet<int> lineIndices, SourceText sourceText, TextSpan span)
    {
        var startLineIndex = sourceText.Lines.GetLineFromPosition(span.Start).LineNumber;
        var endPosition = span.Length == 0 ? span.End : span.End - 1;
        var endLineIndex = sourceText.Lines.GetLineFromPosition(endPosition).LineNumber;

        for (var lineIndex = startLineIndex; lineIndex <= endLineIndex; lineIndex++)
        {
            lineIndices.Add(lineIndex);
        }
    }

    /// <summary>
    /// Determines whether the specified literal expression represents a tracked string literal
    /// </summary>
    /// <param name="literalExpression">Literal expression</param>
    /// <returns><see langword="true"/> if the literal should be tracked</returns>
    private static bool IsTrackedStringLiteral(LiteralExpressionSyntax literalExpression)
    {
        if (literalExpression.IsKind(SyntaxKind.StringLiteralExpression) == false
            && literalExpression.IsKind(SyntaxKind.Utf8StringLiteralExpression) == false)
        {
            return false;
        }

        return true;
    }

    #endregion // Methods
}