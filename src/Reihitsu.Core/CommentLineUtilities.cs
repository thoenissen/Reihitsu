using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of which comments behind code belong to that code's line (SHARED-COMMENT-013). A comment that documents
/// nothing does, whatever its delimiters are: the parser gives a <c>///</c> or <c>/** */</c> comment to the token behind it, so
/// where documentation comments are parsed, the leading trivia of that token starts with what still stands on the line of the
/// code in front of it. The analyzers, the code fixes, and the formatter (FMT-DOC-014) read that part of the gap from here
/// </summary>
public static class CommentLineUtilities
{
    #region Methods

    /// <summary>
    /// Counts the leading trivia of a token that belong to the line of the token in front of it: the comments behind that
    /// token that document nothing, the whitespace around them, and the line break that ends the line. The later lines of a
    /// <c>///</c> comment that starts behind the token in front belong to that line as well, whether or not documentation
    /// comments are parsed; a blank line, or a comment of another kind, ends such a comment. A comment that documents a
    /// declaration belongs to that declaration
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="countsDocumentingComments">
    /// Whether a comment that starts behind the token in front and documents a declaration counts as well, for a caller that
    /// asks where a comment starts and not which code it belongs to
    /// </param>
    /// <returns>
    /// The number of trivia; <c>0</c> when the trailing trivia of the token in front already ends its line and no <c>///</c>
    /// comment continues below it, or when no token stands in front
    /// </returns>
    public static int CountLeadingTriviaOnPreviousLine(SyntaxToken token, bool countsDocumentingComments = false)
    {
        var leadingTrivia = token.LeadingTrivia;
        var previousToken = leadingTrivia.Count == 0
                                ? default
                                : SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        if (previousToken.IsKind(SyntaxKind.None))
        {
            return 0;
        }

        var triviaCount = 0;

        if (previousToken.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine) == false)
        {
            triviaCount = CountTriviaOnFirstLine(leadingTrivia);
        }
        else if (EndsWithDocumentationLine(previousToken.TrailingTrivia))
        {
            triviaCount = CountContinuationLines(leadingTrivia);
        }

        return triviaCount == 0
               || countsDocumentingComments
               || DocumentingCommentUtilities.GetDocumentingCommentsStart(token,
                                                                          DocumentingCommentUtilities.IsDocumentationComment) is not int documentingStart
                   ? triviaCount
                   : leadingTrivia.Take(triviaCount)
                                  .TakeWhile(trivia => trivia.FullSpan.Start < documentingStart)
                                  .Count();
    }

    /// <summary>
    /// Gets the position behind the line break that ends the line of the token in front of a token, with every comment that
    /// belongs to that line (<see cref="CountLeadingTriviaOnPreviousLine"/>)
    /// </summary>
    /// <param name="previousToken">The token in front</param>
    /// <param name="token">The token</param>
    /// <returns>The position, or <see langword="null"/> when no line break outside a delimited comment separates the tokens</returns>
    public static int? GetPreviousLineEnd(SyntaxToken previousToken, SyntaxToken token)
    {
        var triviaCount = CountLeadingTriviaOnPreviousLine(token);
        var triviaOnLine = triviaCount > 0
                               ? token.LeadingTrivia
                               : previousToken.TrailingTrivia;
        var lastIndex = triviaCount > 0
                            ? triviaCount - 1
                            : triviaOnLine.Count - 1;

        return lastIndex >= 0
               && SyntaxTriviaUtilities.EndsLine(triviaOnLine[lastIndex])
                   ? triviaOnLine[lastIndex].FullSpan.End
                   : null;
    }

    /// <summary>
    /// Determines whether the parser gave a comment that belongs to the line of the token in front of a token to that token
    /// (<see cref="CountLeadingTriviaOnPreviousLine"/>). It does so for a <c>///</c> or <c>/** */</c> comment, and only where
    /// documentation comments are parsed
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token holds such a comment</returns>
    public static bool HoldsDocumentationCommentOfPreviousLine(SyntaxToken token)
    {
        return token.LeadingTrivia.Take(CountLeadingTriviaOnPreviousLine(token))
                                  .Any(SyntaxTriviaUtilities.IsDocumentationCommentTrivia);
    }

    /// <summary>
    /// Counts the trivia up to and including the first line break, or all of them when none holds one. A directive or
    /// disabled text starts a line of its own
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia of a token whose previous token does not end its line</param>
    /// <returns>The number of trivia</returns>
    private static int CountTriviaOnFirstLine(SyntaxTriviaList leadingTrivia)
    {
        for (var triviaIndex = 0; triviaIndex < leadingTrivia.Count; triviaIndex++)
        {
            if (SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(leadingTrivia[triviaIndex]))
            {
                return triviaIndex;
            }

            if (SyntaxTriviaUtilities.EndsLine(leadingTrivia[triviaIndex]))
            {
                return triviaIndex + 1;
            }
        }

        return leadingTrivia.Count;
    }

    /// <summary>
    /// Counts the trivia of the lines that continue a <c>///</c> comment of the line above where documentation comments are not
    /// parsed, so that every line is a comment of its own
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia of a token, which starts below the line above</param>
    /// <returns>The number of trivia</returns>
    private static int CountContinuationLines(SyntaxTriviaList leadingTrivia)
    {
        var triviaCount = 0;
        var isBehindComment = false;

        for (var triviaIndex = 0; triviaIndex < leadingTrivia.Count; triviaIndex++)
        {
            var trivia = leadingTrivia[triviaIndex];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                continue;
            }

            // A line break that ends no comment is a blank line
            if (IsDocumentationLine(trivia) == false
                && (isBehindComment && trivia.IsKind(SyntaxKind.EndOfLineTrivia)) == false)
            {
                break;
            }

            isBehindComment = isBehindComment == false;
            triviaCount = triviaIndex + 1;
        }

        return triviaCount;
    }

    /// <summary>
    /// Determines whether the last comment of trailing trivia is a <c>///</c> comment that is not parsed
    /// </summary>
    /// <param name="trailingTrivia">Trailing trivia that end their line</param>
    /// <returns><see langword="true"/> if the line ends with a <c>///</c> comment</returns>
    private static bool EndsWithDocumentationLine(SyntaxTriviaList trailingTrivia)
    {
        var lastCommentIndex = SyntaxTriviaUtilities.FindLastSignificantTriviaIndex(trailingTrivia);

        return lastCommentIndex >= 0
               && IsDocumentationLine(trailingTrivia[lastCommentIndex]);
    }

    /// <summary>
    /// Determines whether a trivia is a <c>///</c> comment on one line that the compiler lexed as an ordinary comment
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is such a comment</returns>
    private static bool IsDocumentationLine(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
               && DocumentingCommentUtilities.IsDocumentationComment(trivia);
    }

    #endregion // Methods
}