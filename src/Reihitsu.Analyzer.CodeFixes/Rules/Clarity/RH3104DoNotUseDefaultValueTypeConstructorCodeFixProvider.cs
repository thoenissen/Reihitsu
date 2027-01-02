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
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3104DoNotUseDefaultValueTypeConstructorAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3104DoNotUseDefaultValueTypeConstructorCodeFixProvider))]
public class RH3104DoNotUseDefaultValueTypeConstructorCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, ExpressionSyntax expressionSyntax, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

        if (root == null
            || semanticModel?.GetTypeInfo(expressionSyntax, cancellationToken).Type is not { } typeSymbol)
        {
            return document;
        }

        var typeDisplayName = typeSymbol.ToMinimalDisplayString(semanticModel, expressionSyntax.SpanStart);
        var replacementExpression = SyntaxFactory.ParseExpression($"default({typeDisplayName})").WithTriviaFrom(expressionSyntax);
        var updatedRoot = root.ReplaceNode(expressionSyntax, replacementExpression);

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Try to get the expression syntax that should be replaced
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <returns>Expression syntax</returns>
    private static ExpressionSyntax TryGetExpressionSyntax(SyntaxNode root, Diagnostic diagnostic)
    {
        return root.FindToken(diagnostic.Location.SourceSpan.Start)
                   .Parent
                   ?.AncestorsAndSelf()
                   .OfType<ExpressionSyntax>()
                   .FirstOrDefault(node => node is ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3104DoNotUseDefaultValueTypeConstructorAnalyzer.DiagnosticId];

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
                var expressionSyntax = TryGetExpressionSyntax(root, diagnostic);

                // The replacement is written from the type alone, so a comment or a directive between the tokens of
                // the creation would be deleted
                if (expressionSyntax != null
                    && SyntaxNodeUtilities.InteriorContainsCommentOrDirective(expressionSyntax) == false)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3104Title,
                                                              token => ApplyCodeFixAsync(context.Document, expressionSyntax, token),
                                                              nameof(RH3104DoNotUseDefaultValueTypeConstructorCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}