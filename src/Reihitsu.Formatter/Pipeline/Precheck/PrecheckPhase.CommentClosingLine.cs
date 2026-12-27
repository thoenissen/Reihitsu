using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The shape of the precheck for code behind the closing line of a comment that spans several lines (FMT-UNSUP-026)
/// </summary>
internal sealed partial class PrecheckPhase
{
    #region Methods

    /// <summary>
    /// Finds the first delimited comment that spans several lines and has a token with text behind its closing <c>*/</c>, on
    /// that line (FMT-UNSUP-026). The node's tokens and their trivia are walked once in text order, carrying the last such
    /// comment whose closing line has not ended, so a comment behind the last token with text finds none, and neither does a
    /// token whose comment lies outside the node (FMT-UNSUP-003)
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <returns>The first such comment, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindCommentWithCodeBehindClosingLine(SyntaxNode node)
    {
        SyntaxTrivia? openComment = null;

        foreach (var token in node.DescendantTokens())
        {
            openComment = FindCommentWithOpenClosingLine(token.LeadingTrivia, openComment);

            if (openComment != null
                && token.Span.IsEmpty == false)
            {
                return openComment;
            }

            openComment = FindCommentWithOpenClosingLine(token.TrailingTrivia, openComment);
        }

        return null;
    }

    /// <summary>
    /// Finds the delimited comment that spans several lines on whose closing line a trivia list ends
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="openComment">The comment on whose closing line the list starts, or <see langword="null"/></param>
    /// <returns>The comment on whose closing line the list ends, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindCommentWithOpenClosingLine(SyntaxTriviaList triviaList, SyntaxTrivia? openComment)
    {
        foreach (var trivia in triviaList)
        {
            if (SyntaxTriviaUtilities.EndsLine(trivia))
            {
                openComment = null;
            }
            else if (SyntaxTriviaUtilities.IsMultiLineDelimitedComment(trivia))
            {
                openComment = trivia;
            }
        }

        return openComment;
    }

    #endregion // Methods
}