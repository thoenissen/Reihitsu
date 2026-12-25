using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3201CommentsMustContainTextAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3201CommentsMustContainTextCodeFixProvider))]
public class RH3201CommentsMustContainTextCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Constants

    /// <summary>
    /// ID of the compiler error for a directive that is not the first thing on its line
    /// </summary>
    private const string MisplacedDirectiveDiagnosticId = "CS1040";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="commentSpan">Span of the comment, from its first to its last character</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, TextSpan commentSpan, CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return document.WithText(text.Replace(GetRemovalSpan(text, commentSpan), string.Empty));
    }

    /// <summary>
    /// Gets the span the code fix removes. A comment that stands alone on its lines, also one that spans several lines, is removed
    /// together with those lines, so no empty line stays behind (SHARED-FIX-007). A comment at the start of a line with
    /// code or another comment behind it is removed together with the spaces and tabs behind it, and the indentation in
    /// front of it stays (RH3201-008). The line break behind a <c>///</c> comment is no part of the comment, so it stays
    /// where the comment follows code
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="commentSpan">Span of the comment, from its first to its last character</param>
    /// <returns>The span to remove</returns>
    private static TextSpan GetRemovalSpan(SourceText text, TextSpan commentSpan)
    {
        var line = text.Lines.GetLineFromPosition(commentSpan.Start);
        var lastLine = text.Lines.GetLineFromPosition(commentSpan.End);
        var whitespaceRunStart = FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart(text, commentSpan.Start, line.Start);

        if (string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(line.Start, commentSpan.Start)))
            && string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(commentSpan.End, lastLine.End))))
        {
            return TextSpan.FromBounds(line.Start, lastLine.EndIncludingLineBreak);
        }

        if (whitespaceRunStart == line.Start)
        {
            // Only the comment and the spaces and tabs behind it go, so what follows it starts where the comment started
            return TextSpan.FromBounds(commentSpan.Start, SkipSpacesAndTabs(text, commentSpan.End, lastLine.End));
        }

        // Where code precedes the comment and the next token follows it directly, the whitespace in front of the
        // comment is what keeps the two tokens apart once the comment is gone, so the comment is removed alone
        var removalStart = IsFollowedDirectlyByCode(text, commentSpan.End)
                               ? commentSpan.Start
                               : whitespaceRunStart;

        return TextSpan.FromBounds(removalStart, commentSpan.End);
    }

    /// <summary>
    /// Skips the spaces and tabs that follow a position
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="position">Position to start at</param>
    /// <param name="end">Position the skipping stops at, at the latest</param>
    /// <returns>The first position behind the spaces and tabs, or <paramref name="end"/></returns>
    private static int SkipSpacesAndTabs(SourceText text, int position, int end)
    {
        while (position < end
               && text[position] is (' ' or '\t'))
        {
            position++;
        }

        return position;
    }

    /// <summary>
    /// Determines whether code follows the position directly, with no whitespace or line break in between
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="position">Position behind the comment</param>
    /// <returns><see langword="true"/> if a character other than whitespace or a line break stands at the position</returns>
    private static bool IsFollowedDirectlyByCode(SourceText text, int position)
    {
        return position < text.Length
               && text[position] is not (' ' or '\t' or '\r' or '\n');
    }

    /// <summary>
    /// Determines whether the comment can be removed without joining the token in front of it and the token after it
    /// into other tokens. Every comment between the two tokens is removed for the check, so a comment that stands
    /// next to other comments is withheld as well: removing them one after another, or together with Fix All, would
    /// join the tokens just the same. The same check covers a conditional directive between the two tokens: where
    /// the comments together decide which code the compiler reads, the fix can be withheld for each of them, although
    /// removing one of them alone leaves every directive valid
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="commentTrivia">Comment trivia</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the tokens around the comment read the same without the comments between them</returns>
    private static bool KeepsTheTokensApart(SyntaxNode root, SyntaxTrivia commentTrivia, CancellationToken cancellationToken)
    {
        var token = commentTrivia.Token;

        if (token.Parent == null
            || token.Parent.IsPartOfStructuredTrivia())
        {
            return true;
        }

        var (previousToken, nextToken) = token.LeadingTrivia.Contains(commentTrivia)
                                             ? (token.GetPreviousToken(), token)
                                             : (token, token.GetNextToken());

        // A comment in front of the first token or behind the last one has no token on its other side to join
        if (previousToken.IsKind(SyntaxKind.None)
            || nextToken.IsKind(SyntaxKind.None))
        {
            return true;
        }

        var rewrittenRoot = root.ReplaceTokens([previousToken, nextToken],
                                               (originalToken, _) =>
                                               {
                                                   var rewrittenToken = originalToken;

                                                   if (originalToken == previousToken)
                                                   {
                                                       rewrittenToken = rewrittenToken.WithTrailingTrivia(RemoveComments(rewrittenToken.TrailingTrivia));
                                                   }

                                                   if (originalToken == nextToken)
                                                   {
                                                       rewrittenToken = rewrittenToken.WithLeadingTrivia(RemoveComments(rewrittenToken.LeadingTrivia));
                                                   }

                                                   return rewrittenToken;
                                               });

        return RewriteParseUtilities.ParsesAsWritten(root, rewrittenRoot, cancellationToken);
    }

    /// <summary>
    /// Determines whether the comment stands between a documentation comment that documents nothing and the documentation of
    /// the declaration behind the two, and the first would document the declaration as well without the empty comments
    /// (RH3201-009). Every empty <c>//</c> and <c>/* */</c> comment in front of the declaration is left out for the check, so
    /// the result does not depend on the order in which several of them are fixed. An empty <c>///</c> or <c>/** */</c> comment
    /// stays in, because it separates no documentation comments and is one that would document the declaration itself
    /// </summary>
    /// <param name="commentTrivia">Trivia that holds the comment</param>
    /// <param name="commentStart">
    /// Start of the comment, which lies behind the start of the trivia for a later line of a <c>///</c> comment: the lines above
    /// it are comments in front of it (SHARED-COMMENT-003)
    /// </param>
    /// <returns><see langword="true"/> if the empty comments keep an older comment from documenting the declaration</returns>
    private static bool DetachesDocumentationComment(SyntaxTrivia commentTrivia, int commentStart)
    {
        var token = commentTrivia.Token;

        if (DocumentingCommentUtilities.GetDocumentingCommentsStart(token,
                                                                    DocumentingCommentUtilities.IsDocumentationComment) is not int documentationStart
            || commentStart >= documentationStart)
        {
            return false;
        }

        // The trivia keep their positions in the tree, those in a new trivia list do not
        var remainingTrivia = token.LeadingTrivia
                                   .Where(static trivia => DocumentingCommentUtilities.IsDocumentationComment(trivia)
                                                           || CommentBlockLines.GetEmptyComments(trivia).Any() == false)
                                   .ToList();
        var firstDocumentingIndex = DocumentingCommentUtilities.GetFirstDocumentingIndex(SyntaxFactory.TriviaList(remainingTrivia),
                                                                                         DocumentingCommentUtilities.IsDocumentationComment);

        return remainingTrivia[firstDocumentingIndex].FullSpan.Start < commentStart;
    }

    /// <summary>
    /// Determines whether the compiler accepts the directive behind the comment only because of the comment (RH3201-010). The
    /// parser decides, on the text the code fix would write. Only the first directive behind the comment in the leading trivia
    /// of the same token is read: after a directive it accepts, the compiler accepts the next one, so the comment can make a
    /// later directive invalid only together with the first. The parser accepts directives in leading trivia regardless of the
    /// trailing trivia in front of it
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="text">Text of the root</param>
    /// <param name="commentTrivia">Trivia that holds the comment</param>
    /// <param name="commentSpan">Span of the comment, from its first to its last character</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the directive is misplaced without the comment, but not with it</returns>
    private static bool KeepsDirectiveValid(SyntaxNode root,
                                            SourceText text,
                                            SyntaxTrivia commentTrivia,
                                            TextSpan commentSpan,
                                            CancellationToken cancellationToken)
    {
        var directive = commentTrivia.Token
                                     .LeadingTrivia
                                     .FirstOrDefault(trivia => trivia.IsDirective
                                                               && trivia.SpanStart > commentTrivia.SpanStart);

        if (directive.IsDirective == false
            || IsMisplacedDirective(directive))
        {
            return false;
        }

        var removalSpan = GetRemovalSpan(text, commentSpan);

        // The whole text is parsed, because an incremental parse takes time quadratic in the number of #pragma directives
        var changedRoot = SyntaxFactory.ParseSyntaxTree(text.Replace(removalSpan, string.Empty),
                                                        root.SyntaxTree.Options,
                                                        cancellationToken: cancellationToken)
                                       .GetRoot(cancellationToken);

        return IsMisplacedDirective(changedRoot.FindTrivia(directive.SpanStart - removalSpan.Length));
    }

    /// <summary>
    /// Determines whether the compiler rejects a directive because it is not the first thing on its line
    /// </summary>
    /// <param name="trivia">Trivia of the directive</param>
    /// <returns><see langword="true"/> if the directive is misplaced</returns>
    private static bool IsMisplacedDirective(SyntaxTrivia trivia)
    {
        return trivia.GetDiagnostics()
                     .Any(static diagnostic => diagnostic.Id == MisplacedDirectiveDiagnosticId);
    }

    /// <summary>
    /// Removes the comments from a trivia list. The line break that a parsed <c>///</c> comment carries inside its own text
    /// stays, because the fix keeps it
    /// </summary>
    /// <param name="triviaList">Trivia list</param>
    /// <returns>The trivia list without comments</returns>
    private static SyntaxTriviaList RemoveComments(SyntaxTriviaList triviaList)
    {
        return SyntaxFactory.TriviaList(triviaList.Where(static trivia => SyntaxTriviaUtilities.IsCommentTrivia(trivia) == false
                                                                          || SyntaxTriviaUtilities.EndsLine(trivia))
                                                  .Select(static trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                                                                               ? SyntaxFactory.LineFeed
                                                                               : trivia));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3201CommentsMustContainTextAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH3201CommentsMustContainTextAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool IsWithheldForCommentsOnChangedLines => false;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

            foreach (var diagnostic in context.Diagnostics)
            {
                var commentSpan = diagnostic.Location.SourceSpan;

                // A comment behind a directive lies inside the directive; the exterior of a documentation comment is no comment
                var commentTrivia = root.FindTrivia(commentSpan.Start, static trivia => SyntaxTriviaUtilities.IsCommentTrivia(trivia) == false);

                if (SyntaxTriviaUtilities.IsCommentTrivia(commentTrivia)
                    && DetachesDocumentationComment(commentTrivia, commentSpan.Start) == false
                    && KeepsDirectiveValid(root, text, commentTrivia, commentSpan, context.CancellationToken) == false
                    && KeepsTheTokensApart(root, commentTrivia, context.CancellationToken))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3201Title,
                                                              token => ApplyCodeFixAsync(context.Document, commentSpan, token),
                                                              nameof(RH3201CommentsMustContainTextCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}