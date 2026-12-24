using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;

/// <summary>
/// Lets a phase lay out a documentation comment that is written behind other source text and documents nothing
/// (<see cref="DocumentationCommentUtilities.IsKeptBehindSource"/>) as an ordinary comment there (FMT-DOC-014). The parser gives
/// such a comment to the token behind it, unlike a <c>//</c> or <c>/* */</c> comment, which trails the token in front. While a
/// phase runs, the comment is the ordinary comment with the same text, at the place the parser gives an ordinary one, so no
/// phase holds a rule of its own for it. Behind the phase it is a documentation comment again, where the parser gives it, so the
/// text of the phase's tree parses back to the tree (FMT-PIPE-021). No step changes text
/// </summary>
internal static class KeptDocumentationComments
{
    #region Fields

    /// <summary>
    /// Marks an ordinary comment that stands for a documentation comment
    /// </summary>
    private static readonly SyntaxAnnotation _settledAnnotation = new("Reihitsu.KeptDocumentationComment");

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Runs a rewrite on the root with its kept comments settled (<see cref="Settle"/>) and restores the comments in the result
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="context">The formatting context</param>
    /// <param name="isUndecided">Determines whether the comments in front of a token stay as parsed</param>
    /// <param name="rewrite">The rewrite</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The rewritten root</returns>
    public static SyntaxNode Rewrite(SyntaxNode root,
                                     FormattingContext context,
                                     Func<SyntaxToken, bool> isUndecided,
                                     Func<SyntaxNode, SyntaxNode> rewrite,
                                     CancellationToken cancellationToken)
    {
        var settledRoot = Settle(root, context, isUndecided, cancellationToken);
        var rewrittenRoot = rewrite(settledRoot);

        if (ReferenceEquals(rewrittenRoot, settledRoot))
        {
            return root;
        }

        return ReferenceEquals(settledRoot, root)
                   ? rewrittenRoot
                   : Restore(rewrittenRoot);
    }

    /// <summary>
    /// Replaces every kept comment with the ordinary comment that has its text and gives what stands on the line of the token in
    /// front to that token's trailing trivia. A comment inside a hole of a non-verbatim interpolated string below C# 11 stays as
    /// it is, because the phases must not break a line there (FMT-BREAK-044)
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="context">The formatting context</param>
    /// <param name="isUndecided">Determines whether the comments in front of a token stay as parsed</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The root with the comments settled, or the root itself when it holds none</returns>
    public static SyntaxNode Settle(SyntaxNode root,
                                    FormattingContext context,
                                    Func<SyntaxToken, bool> isUndecided,
                                    CancellationToken cancellationToken)
    {
        var leadingTrivia = new Dictionary<SyntaxToken, SyntaxTriviaList>();
        var trailingTrivia = new Dictionary<SyntaxToken, SyntaxTriviaList>();

        foreach (var token in root.DescendantTokens(static node => node.HasStructuredTrivia))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (token.LeadingTrivia.Any(SyntaxTriviaUtilities.IsDocumentationCommentTrivia) == false
                || isUndecided(token)
                || StringInterpolationUtilities.IsInsideSingleLineInterpolation(token.Parent, context.LanguageVersion)
                || TrySettleLeadingTrivia(token, out var settledTrivia) == false)
            {
                continue;
            }

            var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
            var trailingCount = TokenContainmentUtilities.ContainsToken(root, previousToken)
                                && previousToken.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine) == false
                                    ? CountTriviaOnPreviousLine(settledTrivia)
                                    : 0;

            if (trailingCount > 0)
            {
                trailingTrivia[previousToken] = previousToken.TrailingTrivia.AddRange(settledTrivia.Take(trailingCount));
            }

            leadingTrivia[token] = SyntaxFactory.TriviaList(settledTrivia.Skip(trailingCount));
        }

        return ReplaceTrivia(root, leadingTrivia, trailingTrivia);
    }

    /// <summary>
    /// Turns every settled comment back into a documentation comment and gives it, with everything behind it on its line, to the
    /// token behind it, where the parser gives it. <c>///</c> lines that a rewrite brought directly below each other become one
    /// comment, as <see cref="JoinDocumentationLines"/> states
    /// </summary>
    /// <param name="root">Root node</param>
    /// <returns>The root with the comments restored</returns>
    public static SyntaxNode Restore(SyntaxNode root)
    {
        var leadingTrivia = new Dictionary<SyntaxToken, SyntaxTriviaList>();
        var trailingTrivia = new Dictionary<SyntaxToken, SyntaxTriviaList>();

        foreach (var token in root.GetAnnotatedTrivia(_settledAnnotation).Select(static trivia => trivia.Token).Distinct())
        {
            // The token in front may have restored this token's leading comments together with its own trailing ones already
            if (token.LeadingTrivia.Any(IsSettled)
                && leadingTrivia.ContainsKey(token) == false)
            {
                leadingTrivia[token] = SyntaxFactory.TriviaList(RestoreComments(token.LeadingTrivia));
            }

            if (token.TrailingTrivia.Any(IsSettled) == false)
            {
                continue;
            }

            var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(token);

            if (nextToken.IsKind(SyntaxKind.None))
            {
                nextToken = token.GetNextToken(includeZeroWidth: true);
            }

            var triviaInFrontOfComment = token.TrailingTrivia.TakeWhile(static trivia => IsSettled(trivia) == false).ToList();
            var triviaFromComment = token.TrailingTrivia.Skip(triviaInFrontOfComment.Count);

            if (TokenContainmentUtilities.ContainsToken(root, nextToken))
            {
                trailingTrivia[token] = SyntaxFactory.TriviaList(triviaInFrontOfComment);
                leadingTrivia[nextToken] = SyntaxFactory.TriviaList(RestoreComments(triviaFromComment.Concat(nextToken.LeadingTrivia)));
            }
            else
            {
                trailingTrivia[token] = SyntaxFactory.TriviaList(triviaInFrontOfComment.Concat(RestoreComments(triviaFromComment)));
            }
        }

        return ReplaceTrivia(root, leadingTrivia, trailingTrivia);
    }

    /// <summary>
    /// Determines whether a trivia is a documentation comment, settled or as parsed
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a documentation comment</returns>
    public static bool IsDocumentationComment(SyntaxTrivia trivia)
    {
        return IsSettled(trivia)
               || SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia);
    }

    /// <summary>
    /// Determines whether the blank lines below an opening brace have to keep one, because a directive below them may not
    /// compile otherwise. That depends on the trivia as the parser gives it, so the settled comments behind the brace are read
    /// as documentation comments of the next token (<see cref="TokenGapAnalysis.IsBlankLineRequiredForDirective"/>,
    /// SHARED-BLANK-011)
    /// </summary>
    /// <param name="braceTrailingTrivia">The trailing trivia of the brace</param>
    /// <param name="leadingTrivia">The leading trivia of the token behind the brace</param>
    /// <param name="runStartIndex">The index in <paramref name="leadingTrivia"/> at which the blank lines start</param>
    /// <param name="runEndIndex">The index in <paramref name="leadingTrivia"/> at which the first line behind the blank lines starts</param>
    /// <returns><see langword="true"/> if a blank line has to stay; otherwise, <see langword="false"/></returns>
    public static bool IsBlankLineBelowBraceRequiredForDirective(SyntaxTriviaList braceTrailingTrivia,
                                                                 SyntaxTriviaList leadingTrivia,
                                                                 int runStartIndex,
                                                                 int runEndIndex)
    {
        var triviaInFrontOfRun = RestoreComments(braceTrailingTrivia.SkipWhile(static trivia => IsSettled(trivia) == false)
                                                                    .Concat(leadingTrivia.Take(runStartIndex)));

        return TokenGapAnalysis.IsBlankLineRequiredForDirective(SyntaxFactory.TriviaList(triviaInFrontOfRun.Concat(leadingTrivia.Skip(runStartIndex))),
                                                                triviaInFrontOfRun.Count,
                                                                triviaInFrontOfRun.Count + runEndIndex - runStartIndex);
    }

    /// <summary>
    /// Restores the settled comments of a sequence of trivia. A <c>///</c> comment holds the line break behind it again and
    /// forms one comment with the <c>///</c> lines directly around it (<see cref="JoinDocumentationLines"/>)
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns>The trivia with the comments restored</returns>
    public static List<SyntaxTrivia> RestoreComments(IEnumerable<SyntaxTrivia> trivia)
    {
        var result = new List<SyntaxTrivia>();
        var pendingComment = default(SyntaxTrivia);

        foreach (var item in trivia)
        {
            if (pendingComment.IsKind(SyntaxKind.SingleLineCommentTrivia))
            {
                var isEndOfLine = item.IsKind(SyntaxKind.EndOfLineTrivia);

                result.AddRange(ParseDocumentation(pendingComment, isEndOfLine ? item.ToFullString() : string.Empty));
                pendingComment = default;

                if (isEndOfLine)
                {
                    continue;
                }
            }

            if (IsSettled(item) == false)
            {
                result.Add(item);
            }
            else if (item.IsKind(SyntaxKind.SingleLineCommentTrivia))
            {
                pendingComment = item;
            }
            else
            {
                result.AddRange(ParseDocumentation(item, string.Empty));
            }
        }

        if (pendingComment.IsKind(SyntaxKind.SingleLineCommentTrivia))
        {
            result.AddRange(ParseDocumentation(pendingComment, string.Empty));
        }

        return JoinDocumentationLines(result);
    }

    /// <summary>
    /// Makes one comment of <c>///</c> comments with nothing but whitespace between them. The parser reads such a run of lines
    /// as one comment, so where trivia is put together from several places, only the run parsed as a whole is what the text
    /// parses back to (FMT-PIPE-021)
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns>The trivia with one comment for each run of <c>///</c> lines</returns>
    private static List<SyntaxTrivia> JoinDocumentationLines(List<SyntaxTrivia> trivia)
    {
        var result = new List<SyntaxTrivia>(trivia.Count);

        foreach (var item in trivia)
        {
            var contentIndex = item.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                                   ? result.FindLastIndex(static previous => previous.IsKind(SyntaxKind.WhitespaceTrivia) == false)
                                   : -1;

            if (contentIndex < 0
                || result[contentIndex].IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
            {
                result.Add(item);

                continue;
            }

            var linesAbove = string.Concat(result.Skip(contentIndex).Select(static line => line.ToFullString()));

            result.RemoveRange(contentIndex, result.Count - contentIndex);
            result.AddRange(SyntaxFactory.ParseLeadingTrivia(linesAbove + item.ToFullString()));
        }

        return result;
    }

    /// <summary>
    /// Parses the text of a settled comment as documentation
    /// </summary>
    /// <param name="settledComment">The settled comment</param>
    /// <param name="lineBreak">The line break that ends the comment, or an empty string</param>
    /// <returns>The documentation comment</returns>
    private static IEnumerable<SyntaxTrivia> ParseDocumentation(SyntaxTrivia settledComment, string lineBreak)
    {
        return SyntaxFactory.ParseLeadingTrivia(settledComment.ToFullString() + lineBreak)
                            .Select(trivia => settledComment.CopyAnnotationsTo(trivia).WithoutAnnotations(_settledAnnotation));
    }

    /// <summary>
    /// Determines whether a trivia is a settled comment
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a settled comment</returns>
    private static bool IsSettled(SyntaxTrivia trivia)
    {
        return trivia.HasAnnotation(_settledAnnotation);
    }

    /// <summary>
    /// Settles the kept comments in the leading trivia of a token
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="settledTrivia">The leading trivia with the comments settled</param>
    /// <returns><see langword="true"/> if the token holds a kept comment; otherwise, <see langword="false"/></returns>
    private static bool TrySettleLeadingTrivia(SyntaxToken token, out List<SyntaxTrivia> settledTrivia)
    {
        var documentingStart = DocumentingCommentUtilities.GetDocumentingCommentsStart(token, SyntaxTriviaUtilities.IsDocumentationCommentTrivia);
        var holdsKeptComment = false;

        settledTrivia = [];

        for (var triviaIndex = 0; triviaIndex < token.LeadingTrivia.Count; triviaIndex++)
        {
            var trivia = token.LeadingTrivia[triviaIndex];

            if (SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia) == false
                || trivia.FullSpan.Start >= documentingStart
                || TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, triviaIndex))
            {
                settledTrivia.Add(trivia);
            }
            else
            {
                settledTrivia.AddRange(CreateOrdinaryComment(trivia));
                holdsKeptComment = true;
            }
        }

        return holdsKeptComment;
    }

    /// <summary>
    /// Creates the ordinary comment with the text of a documentation comment. A run of <c>///</c> lines stays one comment, so
    /// its later lines keep their columns (FMT-DOC-003), and the line break that ends it becomes trivia of its own
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <returns>The ordinary comment, followed by the line break that ended the documentation comment</returns>
    private static IEnumerable<SyntaxTrivia> CreateOrdinaryComment(SyntaxTrivia documentationComment)
    {
        var text = documentationComment.ToFullString();
        var textEnd = text.Length;

        while (textEnd > 0
               && LineEndingUtilities.IsLineTerminator(text[textEnd - 1]))
        {
            textEnd--;
        }

        yield return documentationComment.CopyAnnotationsTo(SyntaxFactory.Comment(text.Substring(0, textEnd)))
                                         .WithAdditionalAnnotations(_settledAnnotation);

        if (textEnd < text.Length)
        {
            yield return SyntaxFactory.EndOfLine(text.Substring(textEnd));
        }
    }

    /// <summary>
    /// Counts the trivia at the start of a gap that stands on the line of the token in front of it: up to and including the
    /// first line break, and in front of a documentation comment, a directive, or disabled text
    /// </summary>
    /// <param name="trivia">The trivia behind the token's own trailing trivia</param>
    /// <returns>The number of trivia on the token's line</returns>
    private static int CountTriviaOnPreviousLine(List<SyntaxTrivia> trivia)
    {
        var lineEndIndex = trivia.FindIndex(static item => item.IsKind(SyntaxKind.EndOfLineTrivia)
                                                           || SyntaxTriviaUtilities.IsDocumentationCommentTrivia(item)
                                                           || SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(item));

        if (lineEndIndex < 0)
        {
            return trivia.Count;
        }

        return trivia[lineEndIndex].IsKind(SyntaxKind.EndOfLineTrivia)
                   ? lineEndIndex + 1
                   : lineEndIndex;
    }

    /// <summary>
    /// Replaces the trivia of tokens in one walk of the tree (<see cref="TokenRewriter"/>), so the cost grows with the number of
    /// tokens, not with the square of the number of comments
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="leadingTrivia">The new leading trivia by token</param>
    /// <param name="trailingTrivia">The new trailing trivia by token</param>
    /// <returns>The root with the trivia replaced, or the root itself when no token changes</returns>
    private static SyntaxNode ReplaceTrivia(SyntaxNode root,
                                            Dictionary<SyntaxToken, SyntaxTriviaList> leadingTrivia,
                                            Dictionary<SyntaxToken, SyntaxTriviaList> trailingTrivia)
    {
        if (leadingTrivia.Count + trailingTrivia.Count == 0)
        {
            return root;
        }

        return TokenRewriter.RewriteTokens(root,
                                           token =>
                                           {
                                               var updatedToken = leadingTrivia.TryGetValue(token, out var leading)
                                                                      ? token.WithLeadingTrivia(leading)
                                                                      : token;

                                               return trailingTrivia.TryGetValue(token, out var trailing)
                                                          ? updatedToken.WithTrailingTrivia(trailing)
                                                          : updatedToken;
                                           });
    }

    #endregion // Methods
}