using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Utilities;

/// <summary>
/// Owns the policy that removes the whitespace a token's trailing trivia ends with when a line break in the following token's leading trivia ends the line right after it
/// </summary>
internal static class EndOfLineWhitespace
{
    #region Methods

    /// <summary>
    /// Removes every <see cref="SyntaxKind.WhitespaceTrivia"/> that ends a token's trailing trivia when the line break that
    /// ends the line lives in the following token's leading trivia rather than in the trailing trivia itself. That line is the
    /// token's own or, when the trailing trivia holds a line break in front of the whitespace, one that holds nothing else
    /// </summary>
    /// <param name="trailingTrivia">The trailing trivia of the token</param>
    /// <param name="followingLeadingTrivia">The leading trivia of the token that follows it</param>
    /// <returns>The trailing trivia without the whitespace that would end the line, or the unchanged list</returns>
    /// <remarks>
    /// The cleanup phase applies this to every token inside the formatted root, in every run of the pipeline. Every earlier
    /// phase leaves this whitespace to it, except the using-directive phase, which removes it in the trailing trivia of the
    /// directives it rebuilds, and the structural requirements that remove it together with a token they remove
    /// (FMT-CLEAN-010)
    /// </remarks>
    internal static SyntaxTriviaList StripBeforeFollowingLineBreak(SyntaxTriviaList trailingTrivia, SyntaxTriviaList followingLeadingTrivia)
    {
        if (trailingTrivia.Count == 0
            || trailingTrivia[trailingTrivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia) == false
            || followingLeadingTrivia.Count == 0
            || followingLeadingTrivia[0].IsKind(SyntaxKind.EndOfLineTrivia) == false)
        {
            return trailingTrivia;
        }

        return TriviaListUtilities.RemoveTrailingWhitespace(trailingTrivia);
    }

    #endregion // Methods
}