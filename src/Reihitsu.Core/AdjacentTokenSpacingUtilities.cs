using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Shared helpers for reasoning about the whitespace directly surrounding a token, so an analyzer and its
/// matching code fix always agree on which side of the token is considered spaced
/// </summary>
public static class AdjacentTokenSpacingUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the whitespace directly in front of <paramref name="token"/> on its line ends at a comment, also
    /// when that whitespace is empty. A spacing rule leaves such a side alone (SHARED-SPACING-001). A comment on an earlier
    /// line does not count, because a line break ends the whitespace first
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns><see langword="true"/> if a comment touches the side in front of the token; otherwise, <see langword="false"/></returns>
    public static bool TouchesCommentInFront(SyntaxToken token, SourceText sourceText)
    {
        var start = GetWhitespaceRunInFront(token, sourceText).Start;

        // Only a delimited comment can end in front of a token on the token's line, so the last character of its closing
        // delimiter spares ordinary code the lookup
        return start > 0
               && sourceText[start - 1] == '/'
               && IsCommentAt(token, start - 1);
    }

    /// <summary>
    /// Determines whether the whitespace directly behind <paramref name="token"/> on its line ends at a comment, also when
    /// that whitespace is empty. A spacing rule leaves such a side alone (SHARED-SPACING-001). A comment on a later line does
    /// not count, because a line break ends the whitespace first
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns><see langword="true"/> if a comment touches the side behind the token; otherwise, <see langword="false"/></returns>
    public static bool TouchesCommentBehind(SyntaxToken token, SourceText sourceText)
    {
        var end = GetWhitespaceRunBehind(token, sourceText).End;

        // Every comment starts with a slash, which spares ordinary code the lookup
        return end < sourceText.Length
               && sourceText[end] == '/'
               && IsCommentAt(token, end);
    }

    /// <summary>
    /// Gets the run of whitespace directly in front of <paramref name="token"/> on its line. Every character the compiler reads
    /// as whitespace belongs to the run, such as a form feed or a no-break space
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>The span of the run, which is empty when no whitespace touches the token</returns>
    public static TextSpan GetWhitespaceRunInFront(SyntaxToken token, SourceText sourceText)
    {
        var start = token.SpanStart;

        while (start > 0
               && SyntaxFacts.IsWhitespace(sourceText[start - 1]))
        {
            start--;
        }

        return TextSpan.FromBounds(start, token.SpanStart);
    }

    /// <summary>
    /// Gets the run of whitespace directly behind <paramref name="token"/> on its line, read as
    /// <see cref="GetWhitespaceRunInFront"/> reads it
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>The span of the run, which is empty when no whitespace touches the token</returns>
    public static TextSpan GetWhitespaceRunBehind(SyntaxToken token, SourceText sourceText)
    {
        var end = token.Span.End;

        while (end < sourceText.Length
               && SyntaxFacts.IsWhitespace(sourceText[end]))
        {
            end++;
        }

        return TextSpan.FromBounds(token.Span.End, end);
    }

    /// <summary>
    /// Gets the run of spaces and tabs directly behind <paramref name="token"/>. Use this for rules that forbid whitespace
    /// behind a token. A run that touches a comment is not returned (SHARED-SPACING-001)
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>The whitespace span, or <see langword="null"/> when there is no run or the run touches a comment</returns>
    public static TextSpan? GetWhitespaceBehind(SyntaxToken token, SourceText sourceText)
    {
        var start = token.Span.End;
        var end = start;

        while (end < sourceText.Length
               && (sourceText[end] == ' ' || sourceText[end] == '\t'))
        {
            end++;
        }

        return end > start
               && TouchesCommentBehind(token, sourceText) == false
                   ? TextSpan.FromBounds(start, end)
                   : null;
    }

    /// <summary>
    /// Determines whether the leading and trailing sides of <paramref name="token"/> are spaced, each decided on its own: the
    /// whitespace on the side is exactly one space character, the side has a line break, or it touches a comment, as
    /// <see cref="IsSpacedInFront"/> and <see cref="IsSpacedBehind"/> state. The trailing side counts as spaced as well when no code follows the
    /// token in the file, because a space there would be trailing whitespace. Use this for rules that require one space on both
    /// sides of a token (for example a base-list or constructor-initializer colon), where a side that starts a continuation
    /// line is left to indentation handling and must never be reported or rewritten
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>A tuple indicating whether the leading and trailing side are spaced</returns>
    public static (bool IsLeadingSideSpaced, bool IsTrailingSideSpaced) DetermineLineBreakTolerantSpacing(SyntaxToken token, SourceText sourceText)
    {
        var isTrailingSideSpaced = SyntaxTokenNavigationUtilities.GetNextToken(token) == default
                                   || IsSpacedBehind(token, sourceText);

        return (IsSpacedInFront(token, sourceText), isTrailingSideSpaced);
    }

    /// <summary>
    /// Determines whether the leading side of <paramref name="token"/> is spaced: the whitespace in front of it is exactly one
    /// space character, a line break separates it from the token in front of it (SHARED-BLANK-008), or the side touches a
    /// comment (SHARED-SPACING-001). Use this for rules that require one space in front of a token (for example the
    /// <c>switch</c> of a switch expression)
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns><see langword="true"/> if the leading side is spaced; otherwise, <see langword="false"/></returns>
    public static bool IsSpacedInFront(SyntaxToken token, SourceText sourceText)
    {
        return IsOneSpace(GetWhitespaceRunInFront(token, sourceText), sourceText)
               || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(token), token)
               || TouchesCommentInFront(token, sourceText);
    }

    /// <summary>
    /// Determines whether the trailing side of <paramref name="token"/> is spaced: the whitespace behind it is exactly one space
    /// character. A line break satisfies the requirement as well; it is the shared fact of
    /// <see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>, so the line break that ends a <c>///</c> comment counts
    /// (SHARED-BLANK-008). A side that touches a comment satisfies it too (SHARED-SPACING-001). Use this for rules that require
    /// one space behind a token (for example the <c>operator</c> keyword)
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns><see langword="true"/> if the trailing side is spaced; otherwise, <see langword="false"/></returns>
    public static bool IsSpacedBehind(SyntaxToken token, SourceText sourceText)
    {
        return IsOneSpace(GetWhitespaceRunBehind(token, sourceText), sourceText)
               || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token, SyntaxTokenNavigationUtilities.GetNextToken(token))
               || TouchesCommentBehind(token, sourceText);
    }

    /// <summary>
    /// Determines whether the leading and trailing sides of <paramref name="token"/> carry an adjacent space or
    /// tab on the same line, without any tolerance for line breaks. Use this for rules that forbid a token from
    /// being spaced (for example a member-access dot), where a side that spans a line break can never be the
    /// offending whitespace and must never be reported or rewritten. The same holds for a side that touches a comment
    /// (SHARED-SPACING-001), so it counts as carrying no space
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>A tuple indicating whether the leading and trailing side carry a same-line space or tab that touches no comment</returns>
    public static (bool HasLeadingSpace, bool HasTrailingSpace) DetermineSameLineAdjacentSpacing(SyntaxToken token, SourceText sourceText)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(token);

        var hasLeadingSpace = previousToken != default
                              && previousToken.GetLocation().GetLineSpan().EndLinePosition.Line
                                 == token.GetLocation().GetLineSpan().StartLinePosition.Line
                              && token.SpanStart > 0
                              && (sourceText[token.SpanStart - 1] == ' ' || sourceText[token.SpanStart - 1] == '\t')
                              && TouchesCommentInFront(token, sourceText) == false;
        var hasTrailingSpace = nextToken != default
                               && nextToken.GetLocation().GetLineSpan().StartLinePosition.Line
                                  == token.GetLocation().GetLineSpan().StartLinePosition.Line
                               && token.Span.End < sourceText.Length
                               && (sourceText[token.Span.End] == ' ' || sourceText[token.Span.End] == '\t')
                               && TouchesCommentBehind(token, sourceText) == false;

        return (hasLeadingSpace, hasTrailingSpace);
    }

    /// <summary>
    /// Determines on which sides the <c>..</c> of a range carries a same-line space or tab between itself and a bound, as
    /// <see cref="DetermineSameLineAdjacentSpacing"/> states for each side. A side without a bound counts as carrying none,
    /// because the whitespace there belongs to the token next to the operator, and so does a side on which the other token
    /// touches the operator with a dot (<see cref="TightTokenUtilities.TouchesRangeOperatorWithDot"/>)
    /// </summary>
    /// <param name="range">Range expression to inspect</param>
    /// <param name="sourceText">Source text backing the range</param>
    /// <returns>A tuple indicating whether the side of the left and of the right bound carries such whitespace</returns>
    public static (bool HasLeadingSpace, bool HasTrailingSpace) DetermineRangeBoundSpacing(RangeExpressionSyntax range, SourceText sourceText)
    {
        var operatorToken = range.OperatorToken;
        var (hasLeadingSpace, hasTrailingSpace) = DetermineSameLineAdjacentSpacing(operatorToken, sourceText);
        var isLeadingSideChecked = range.LeftOperand != null
                                   && TightTokenUtilities.TouchesRangeOperatorWithDot(SyntaxTokenNavigationUtilities.GetPreviousToken(operatorToken),
                                                                                      operatorToken) == false;
        var isTrailingSideChecked = range.RightOperand != null
                                    && TightTokenUtilities.TouchesRangeOperatorWithDot(operatorToken,
                                                                                       SyntaxTokenNavigationUtilities.GetNextToken(operatorToken)) == false;

        return (hasLeadingSpace && isLeadingSideChecked, hasTrailingSpace && isTrailingSideChecked);
    }

    /// <summary>
    /// Determines on which sides an opening brace lacks a space: in front of it when it directly follows another character
    /// than whitespace, and behind it when the next token directly follows it. A closing brace and a semicolon need no space
    /// behind the brace, because their own rules decide that gap. A side that touches a comment lacks none
    /// (SHARED-SPACING-001)
    /// </summary>
    /// <param name="openBrace">Opening brace to inspect</param>
    /// <param name="sourceText">Source text backing the brace</param>
    /// <returns>A tuple indicating whether a space is missing in front of and behind the brace</returns>
    public static (bool IsMissingInFront, bool IsMissingBehind) DetermineMissingOpeningBraceSpaces(SyntaxToken openBrace, SourceText sourceText)
    {
        var isMissingInFront = openBrace.SpanStart > 0
                               && char.IsWhiteSpace(sourceText[openBrace.SpanStart - 1]) == false
                               && TouchesCommentInFront(openBrace, sourceText) == false;
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(openBrace);
        var isMissingBehind = nextToken.SpanStart == openBrace.Span.End
                              && nextToken.IsKind(SyntaxKind.CloseBraceToken) == false
                              && nextToken.IsKind(SyntaxKind.SemicolonToken) == false;

        return (isMissingInFront, isMissingBehind);
    }

    /// <summary>
    /// Determines whether a run of whitespace is exactly one space character
    /// </summary>
    /// <param name="run">Span of the run</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if the run is one space character; otherwise, <see langword="false"/></returns>
    private static bool IsOneSpace(TextSpan run, SourceText sourceText)
    {
        return run.Length == 1
               && sourceText[run.Start] == ' ';
    }

    /// <summary>
    /// Determines whether the character at a position of the token's tree belongs to a comment
    /// </summary>
    /// <param name="token">Token of the tree to search</param>
    /// <param name="position">Position of the character</param>
    /// <returns><see langword="true"/> if the character belongs to a comment; otherwise, <see langword="false"/></returns>
    private static bool IsCommentAt(SyntaxToken token, int position)
    {
        return token.SyntaxTree is { } syntaxTree
               && SyntaxTriviaUtilities.IsCommentTrivia(SyntaxTriviaUtilities.FindTrivia(syntaxTree.GetRoot(), position));
    }

    #endregion // Methods
}