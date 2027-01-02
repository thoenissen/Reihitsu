using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Clarity;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider))]
public class RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Determine the parenthesized expression a diagnostic reports, when its parentheses can be removed without
    /// discarding a comment or a directive
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses can be removed</returns>
    private static bool TryGetFixableExpression(SyntaxNode root, Diagnostic diagnostic, out ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        parenthesizedExpression = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true) as ParenthesizedExpressionSyntax;

        return parenthesizedExpression != null
               && RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.IsFixable(parenthesizedExpression);
    }

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          ParenthesizedExpressionSyntax parenthesizedExpression,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var updatedRoot = root.ReplaceNode(parenthesizedExpression,
                                           RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement(parenthesizedExpression,
                                                                                                                     parenthesizedExpression.Expression));

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Applying the code fix to every fixable diagnostic of one document in a single rewrite. Each replacement is built
    /// from its already rewritten inner expression, so nested parentheses are removed together instead of merging
    /// independent text changes that overlap at adjacent parentheses.
    /// </summary>
    /// <param name="context">Fix All context</param>
    /// <param name="document">Document</param>
    /// <param name="diagnostics">Diagnostics of the document</param>
    /// <returns>The updated <see cref="Document"/> with every code fix applied</returns>
    private static async Task<Document> ApplyFixAllAsync(FixAllContext context, Document document, ImmutableArray<Diagnostic> diagnostics)
    {
        var root = await document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var parenthesizedExpressions = new List<ParenthesizedExpressionSyntax>();

        foreach (var diagnostic in diagnostics)
        {
            if (TryGetFixableExpression(root, diagnostic, out var parenthesizedExpression))
            {
                parenthesizedExpressions.Add(parenthesizedExpression);
            }
        }

        if (parenthesizedExpressions.Count == 0)
        {
            return document;
        }

        var updatedRoot = root.ReplaceNodes(parenthesizedExpressions,
                                            static (original,
                                                    rewritten) => RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement(original,
                                                                                                                                            rewritten.Expression));

        return document.WithSyntaxRoot(updatedRoot);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return CreateFixAllProvider(ApplyFixAllAsync);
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
                if (TryGetFixableExpression(root, diagnostic, out var parenthesizedExpression))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3002Title,
                                                              token => ApplyCodeFixAsync(context.Document, parenthesizedExpression, token),
                                                              nameof(RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}