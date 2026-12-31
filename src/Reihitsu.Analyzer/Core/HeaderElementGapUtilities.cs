using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Decides whether a blank line is missing behind a header element (SHARED-HEADER) and where its code fix inserts it. The
/// places of the blank lines are those of <see cref="GapSeparationPoints"/>, which the formatter uses as well
/// </summary>
internal static class HeaderElementGapUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a blank line is missing behind a header element. Code on the element's line is a question of the line
    /// break and misses none (SHARED-HEADER-002), and neither does a gap with text the parser skips (SHARED-HEADER-006)
    /// </summary>
    /// <param name="lastToken">Last token of the element</param>
    /// <param name="nextToken">First token with text of the element behind it</param>
    /// <param name="insertPositions">
    /// The positions at which the missing empty lines go, each the start of a line. Empty when the blank line is missing but the
    /// fix is withheld: documentation of the next element starts on the element's line (SHARED-HEADER-005), or the next element
    /// starts on the last line of a comment that starts there (SHARED-HEADER-007)
    /// </param>
    /// <returns><see langword="true"/> if a blank line is missing; otherwise, <see langword="false"/></returns>
    internal static bool IsBlankLineMissing(SyntaxToken lastToken, SyntaxToken nextToken, out ImmutableArray<int> insertPositions)
    {
        insertPositions = [];

        // Text between the two tokens belongs to a token without text that the parser fills in for a missing part, and only text
        // the parser skips is held by such a token
        if (lastToken.FullSpan.End != nextToken.FullSpan.Start)
        {
            return false;
        }

        var gapAnalysis = TokenGapAnalysis.Between(lastToken, nextToken);

        if (gapAnalysis.HasLineBreak == false
            || HoldsSkippedText(lastToken.TrailingTrivia, nextToken.LeadingTrivia))
        {
            return false;
        }

        if (StartsDocumentationOnElementLine(lastToken, nextToken))
        {
            return gapAnalysis.BlankLineCount == 0;
        }

        var leadingTrivia = nextToken.LeadingTrivia;
        var triviaCountOnElementLine = CommentLineUtilities.CountLeadingTriviaOnPreviousLine(nextToken);
        var startsLine = triviaCountOnElementLine > 0
                             ? SyntaxTriviaUtilities.EndsLine(leadingTrivia[triviaCountOnElementLine - 1])
                             : lastToken.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine);
        var gap = new GapSeparationPoints(leadingTrivia, triviaCountOnElementLine, startsLine);

        if (gap.HasLineBreak == false)
        {
            return true;
        }

        insertPositions = [
                              .. gap.FindMissingBlankLinesBehindHeaderElement(lastToken.Parent is FileScopedNamespaceDeclarationSyntax)
                                    .Select(index => index < leadingTrivia.Count ? leadingTrivia[index].FullSpan.Start : nextToken.SpanStart)
                          ];

        return insertPositions.IsEmpty == false;
    }

    /// <summary>
    /// Determines whether a comment that documents the next element (SHARED-COMMENT-001) starts on the element's line. Both sides
    /// of the gap are read as one, because the comment is trivia of the element where documentation comments are not parsed
    /// </summary>
    /// <param name="lastToken">Last token of the element</param>
    /// <param name="nextToken">First token of the element behind it</param>
    /// <returns><see langword="true"/> if such a comment starts on the element's line</returns>
    private static bool StartsDocumentationOnElementLine(SyntaxToken lastToken, SyntaxToken nextToken)
    {
        if (DocumentingCommentUtilities.GetDeclarationStartingWith(nextToken) == null)
        {
            return false;
        }

        var gapTrivia = SyntaxFactory.TriviaList(lastToken.TrailingTrivia.Concat(nextToken.LeadingTrivia));
        var documentingIndex = DocumentingCommentUtilities.GetFirstDocumentingIndex(gapTrivia, DocumentingCommentUtilities.IsDocumentationComment);

        return documentingIndex >= 0
               && gapTrivia.Take(documentingIndex).Any(SyntaxTriviaUtilities.EndsLine) == false;
    }

    /// <summary>
    /// Determines whether a gap holds text the parser skips, on either of its sides (SHARED-HEADER-006). The words behind a
    /// directive and a malformed reference inside a documentation comment belong to the directive or the comment, and do not
    /// count
    /// </summary>
    /// <param name="trailingTrivia">The trailing trivia of the last token of the code in front of the gap</param>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <returns><see langword="true"/> if the gap holds such text</returns>
    private static bool HoldsSkippedText(SyntaxTriviaList trailingTrivia, SyntaxTriviaList leadingTrivia)
    {
        return trailingTrivia.Any(SyntaxKind.SkippedTokensTrivia)
               || leadingTrivia.Any(SyntaxKind.SkippedTokensTrivia);
    }

    #endregion // Methods
}