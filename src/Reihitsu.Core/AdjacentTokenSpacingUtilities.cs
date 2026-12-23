using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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
        var start = token.SpanStart;

        while (start > 0
               && SyntaxFacts.IsWhitespace(sourceText[start - 1]))
        {
            start--;
        }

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
        var end = token.Span.End;

        while (end < sourceText.Length
               && SyntaxFacts.IsWhitespace(sourceText[end]))
        {
            end++;
        }

        // Every comment starts with a slash, which spares ordinary code the lookup
        return end < sourceText.Length
               && sourceText[end] == '/'
               && IsCommentAt(token, end);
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
    /// Determines whether the leading and trailing sides of <paramref name="token"/> are spaced, treating a
    /// line break on either side as satisfying the requirement. A line break is the shared fact of
    /// <see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>, so the line break that ends a <c>///</c> comment counts
    /// (SHARED-BLANK-008). A side that touches a comment satisfies the requirement too (SHARED-SPACING-001). Use this for rules that require a token to be
    /// spaced (for example a base-list or constructor-initializer colon), where a side that starts a
    /// continuation line is left to indentation handling and must never be reported or rewritten
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>A tuple indicating whether the leading and trailing side are spaced</returns>
    public static (bool HasLeadingSpace, bool HasTrailingSpace) DetermineLineBreakTolerantSpacing(SyntaxToken token, SourceText sourceText)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(token);

        var hasLeadingLineBreak = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token);
        var hasTrailingLineBreak = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token, nextToken);

        var hasLeadingSpace = hasLeadingLineBreak
                              || (token.SpanStart > 0 && sourceText[token.SpanStart - 1] == ' ')
                              || TouchesCommentInFront(token, sourceText);
        var hasTrailingSpace = hasTrailingLineBreak
                               || (token.Span.End < sourceText.Length && sourceText[token.Span.End] == ' ')
                               || TouchesCommentBehind(token, sourceText);

        return (hasLeadingSpace, hasTrailingSpace);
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