using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Utilities;

/// <summary>
/// Inserts the one space a comment lacks next to code (FMT-SPACE-046). It carries no policy: which token needs the space and
/// which comment counts are the decisions of <see cref="CommentTouchUtilities"/>. It never removes or widens whitespace, and
/// it runs behind the edits <see cref="SpacingPolicy"/> asks for, on the trivia they leave, also in a gap with a line break
/// </summary>
internal static class CommentSpaceWriter
{
    #region Fields

    /// <summary>
    /// The inserted space
    /// </summary>
    private static readonly SyntaxTrivia _space = SyntaxFactory.Whitespace(" ");

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Inserts the missing space between a token and the comment that ends the token's leading trivia
    /// </summary>
    /// <param name="token">The token with its spacing decided</param>
    /// <param name="originalToken">The same token as it stands in the tree</param>
    /// <returns>The token with the missing space</returns>
    public static SyntaxToken InsertMissingSpaceInFront(SyntaxToken token, SyntaxToken originalToken)
    {
        var leadingTrivia = token.LeadingTrivia;

        if (leadingTrivia.Count == 0
            || SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia.Last()) == false
            || SyntaxTriviaUtilities.EndsWithLineBreak(leadingTrivia.Last())
            || CommentTouchUtilities.NeedsSpaceInFront(originalToken) == false
            || CommentTouchUtilities.IsCountedComment(originalToken.LeadingTrivia.Last(SyntaxTriviaUtilities.IsCommentTrivia)) == false)
        {
            return token;
        }

        return token.WithLeadingTrivia(leadingTrivia.Add(_space));
    }

    /// <summary>
    /// Inserts the missing spaces between a token and the comment directly behind it, and between a comment that ends the
    /// token's trailing trivia and the token behind it. The space between the token and a comment the next token carries is
    /// written into the token's trailing trivia, where parsing the text puts it as well
    /// </summary>
    /// <param name="token">The token with its spacing decided</param>
    /// <param name="originalToken">The same token as it stands in the tree</param>
    /// <param name="nextToken">The token behind it in the tree, or the end of the file</param>
    /// <returns>The token with the missing spaces</returns>
    public static SyntaxToken InsertMissingSpacesBehind(SyntaxToken token, SyntaxToken originalToken, SyntaxToken nextToken)
    {
        var trailingTrivia = token.TrailingTrivia;
        var newTrailingTrivia = trailingTrivia;

        if (trailingTrivia.Count > 0
            && SyntaxTriviaUtilities.IsCommentTrivia(trailingTrivia.Last())
            && nextToken.LeadingTrivia.Count == 0
            && CommentTouchUtilities.NeedsSpaceInFront(nextToken))
        {
            newTrailingTrivia = newTrailingTrivia.Add(_space);
        }

        if (IsFollowedByComment(trailingTrivia, nextToken)
            && CommentTouchUtilities.NeedsSpaceBehind(originalToken))
        {
            newTrailingTrivia = newTrailingTrivia.Insert(0, _space);
        }

        return newTrailingTrivia.Count == trailingTrivia.Count
                   ? token
                   : token.WithTrailingTrivia(newTrailingTrivia);
    }

    /// <summary>
    /// Determines whether a comment that counts stands directly behind a token
    /// </summary>
    /// <param name="trailingTrivia">The token's trailing trivia. A comment in it documents nothing</param>
    /// <param name="nextToken">The token behind it in the tree, or the end of the file</param>
    /// <returns><see langword="true"/> if such a comment touches the token; otherwise, <see langword="false"/></returns>
    private static bool IsFollowedByComment(SyntaxTriviaList trailingTrivia, SyntaxToken nextToken)
    {
        return trailingTrivia.Count > 0
                   ? SyntaxTriviaUtilities.IsCommentTrivia(trailingTrivia[0])
                   : nextToken.LeadingTrivia.Count > 0
                     && CommentTouchUtilities.IsCountedComment(nextToken.LeadingTrivia[0]);
    }

    #endregion // Methods
}