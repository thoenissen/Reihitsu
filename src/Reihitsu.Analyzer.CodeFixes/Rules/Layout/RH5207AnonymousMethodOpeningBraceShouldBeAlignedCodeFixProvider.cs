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
/// Code fix provider for <see cref="RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider))]
public class RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="anonymousMethod">Anonymous method</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          AnonymousMethodExpressionSyntax anonymousMethod,
                                                          CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                  anonymousMethod,
                                                                  CodeFixLineLength.NoLimit,
                                                                  cancellationToken: cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The fix lays the anonymous method out from the column its anchor has, and moves one that starts behind its closing
        // brace, so they are fixed one after another, each from the column the fixes in front of it left (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(new RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer());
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
                var anonymousMethod = root.FindToken(diagnostic.Location.SourceSpan.Start)
                                          .Parent
                                          ?.FirstAncestorOrSelf<AnonymousMethodExpressionSyntax>();

                if (anonymousMethod != null
                    && ReihitsuFormatter.FindUnsupportedSyntax(anonymousMethod) == null)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5207Title,
                                                              token => ApplyCodeFixAsync(context.Document, anonymousMethod, token),
                                                              nameof(RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}