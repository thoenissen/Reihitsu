using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// Shared helpers for analyzing token gaps and blank-line counts across formatter phases
/// </summary>
internal static class TokenGapUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the gap between two neighboring tokens holds a line break anywhere in its text. A line break inside
    /// the text of a multi-line comment counts, so <see langword="true"/> does not mean that the token starts its line: a
    /// token behind such a comment's <c>*/</c> does not (SHARED-COMMENT-012), and a caller that breaks the line only when the
    /// result is <see langword="false"/> leaves it there. Whether a line break separates the two tokens, where one inside the
    /// text of a multi-line comment does not count, is decided by <see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>
    /// (SHARED-BLANK-008)
    /// </summary>
    /// <param name="previousToken">The token that precedes the gap</param>
    /// <param name="token">The token that follows the gap</param>
    /// <returns><see langword="true"/> if the token gap contains a line break, also one inside a comment</returns>
    public static bool HasLineBreakBetween(SyntaxToken previousToken, SyntaxToken token)
    {
        return TokenGapAnalysis.Between(previousToken, token).HasLineBreak;
    }

    /// <summary>
    /// Counts blank lines between two neighboring tokens while ignoring comment-content lines
    /// </summary>
    /// <param name="previousToken">The token that precedes the gap</param>
    /// <param name="token">The token that follows the gap</param>
    /// <returns>The number of blank lines between the tokens</returns>
    public static int CountBlankLinesBetween(SyntaxToken previousToken, SyntaxToken token)
    {
        return TokenGapAnalysis.Between(previousToken, token).BlankLineCount;
    }

    #endregion // Methods
}