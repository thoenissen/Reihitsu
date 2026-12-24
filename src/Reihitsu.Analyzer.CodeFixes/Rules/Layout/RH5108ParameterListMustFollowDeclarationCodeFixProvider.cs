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

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5108ParameterListMustFollowDeclarationAnalyzer"/>. The fix lays out the
/// whole parameter list that holds the reported parameter through the shared formatter (RH5108-003), and is withheld
/// when a comment or a preprocessor directive sits anywhere in that list (RH5108-004)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5108ParameterListMustFollowDeclarationCodeFixProvider))]
public class RH5108ParameterListMustFollowDeclarationCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the parameter list to the shared formatter, with its parameters as
    /// the parts that keep their own code (RH5108-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="parameterList">Parameter list that holds the reported parameter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          BaseParameterListSyntax parameterList,
                                                          CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                           parameterList,
                                                                           ConstructPartsCodeFixUtilities.GetParameterParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5108ParameterListMustFollowDeclarationAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            var token = root.FindToken(diagnostic.Location.SourceSpan.Start);
            var parameterList = token.Parent?.FirstAncestorOrSelf<BaseParameterListSyntax>();

            if (parameterList == null
                || ConstructPartsCodeFixUtilities.MayLayOutParameterList(parameterList) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5108Title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document, parameterList, cancellationToken),
                                                      nameof(RH5108ParameterListMustFollowDeclarationCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}