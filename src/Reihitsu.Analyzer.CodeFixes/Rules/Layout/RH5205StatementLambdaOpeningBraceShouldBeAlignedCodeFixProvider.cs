using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider))]
public class RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="lambdaExpression">Lambda expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          LambdaExpressionSyntax lambdaExpression,
                                                          CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                  lambdaExpression,
                                                                  CodeFixLineLength.NoLimit,
                                                                  cancellationToken: cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The fix lays the lambda out from the column its anchor has, and moves a lambda that starts behind its closing brace,
        // so the lambdas are fixed one after another, each from the column the fixes in front of it left (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(new RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var lambdaExpression = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<LambdaExpressionSyntax>();

                // A lambda with an attribute list is left to manual correction (RH5205-004)
                if (lambdaExpression?.Body is BlockSyntax
                    && lambdaExpression.AttributeLists.Count == 0
                    && ReihitsuFormatter.FindUnsupportedSyntax(lambdaExpression) == null)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5205Title,
                                                              token => ApplyCodeFixAsync(context.Document, lambdaExpression, token),
                                                              nameof(RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}