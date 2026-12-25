using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Providing fixes for <see cref="RH5203MultiLineArgumentsShouldBeAlignedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5203MultiLineArgumentsShouldBeAlignedCodeFixProvider))]
public class RH5203MultiLineArgumentsShouldBeAlignedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="argument">Argument with diagnostics</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, ArgumentSyntax argument, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken)
                                 .ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var argumentList = argument.FirstAncestorOrSelf<ArgumentListSyntax>();

        if (argumentList == null)
        {
            return document;
        }

        var openParenColumn = argumentList.OpenParenToken.GetLocation().GetLineSpan().StartLinePosition.Character;
        var alignColumn = openParenColumn + 1;
        var alignWhitespace = new string(' ', alignColumn);

        var firstToken = argument.GetFirstToken();
        var previousToken = firstToken.GetPreviousToken();
        var previousLineCount = CommentLineUtilities.CountLeadingTriviaOnPreviousLine(firstToken);
        var newLeadingTrivia = SyntaxFactory.TriviaList(firstToken.LeadingTrivia.Take(previousLineCount));
        var startsLine = CommentLineUtilities.GetPreviousLineEnd(previousToken, firstToken) != null;
        var pendingWhitespace = default(SyntaxTrivia?);

        // A comment that starts its own line in front of the argument moves into the alignment column with it, a ///
        // comment with each of its lines; the comments on the line of the token in front and the whitespace of every other
        // line, blank lines and directives included, stay as written (RH5203-003)
        foreach (var trivia in firstToken.LeadingTrivia.Skip(previousLineCount))
        {
            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                && startsLine)
            {
                pendingWhitespace = trivia;

                continue;
            }

            if (startsLine
                && SyntaxTriviaUtilities.IsCommentTrivia(trivia))
            {
                newLeadingTrivia = newLeadingTrivia.Add(SyntaxFactory.Whitespace(alignWhitespace));
            }
            else if (pendingWhitespace is { } whitespace)
            {
                newLeadingTrivia = newLeadingTrivia.Add(whitespace);
            }

            pendingWhitespace = null;
            newLeadingTrivia = newLeadingTrivia.Add(startsLine && trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                                                        ? DocumentationCommentUtilities.AlignContinuationExteriorMarkers(trivia, alignColumn)
                                                        : trivia);
            startsLine = trivia.IsKind(SyntaxKind.EndOfLineTrivia)
                         || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                         || trivia.IsDirective;
        }

        newLeadingTrivia = newLeadingTrivia.Add(SyntaxFactory.Whitespace(alignWhitespace));

        root = root.ReplaceToken(firstToken, firstToken.WithLeadingTrivia(newLeadingTrivia));

        return document.WithSyntaxRoot(root);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5203MultiLineArgumentsShouldBeAlignedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var node = root.FindNode(diagnostic.Location.SourceSpan);
                var argument = node as ArgumentSyntax ?? node.FirstAncestorOrSelf<ArgumentSyntax>();

                // The fix aligns an argument only when nothing but whitespace stands in front of it on its line; behind a
                // comment on that line, it is withheld (RH5203-003)
                if (argument != null
                    && SyntaxTokenPositionUtilities.StartsLine(argument.GetFirstToken()))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5203Title,
                                                              cancellationToken => ApplyCodeFixAsync(context.Document, argument, cancellationToken),
                                                              nameof(RH5203MultiLineArgumentsShouldBeAlignedCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}