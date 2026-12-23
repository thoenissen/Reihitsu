using System.Collections.Immutable;
using System.Composition;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer"/>. The fix lays out the
/// whole parameter list that holds the reported comma through the shared formatter (RH5107-003), and is withheld when
/// a comment or a preprocessor directive sits anywhere in that list (RH5107-004)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider))]
public class RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Whether the fix may be offered for a parameter list, decided once per list: every reported comma of a list shares the
    /// list's verdict, and Fix All registers the fix once per reported comma
    /// </summary>
    private static readonly ConditionalWeakTable<ParameterListSyntax, StrongBox<bool>> _offerVerdicts = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the parameter list to the shared formatter, with its parameters as
    /// the parts that keep their own code (RH5107-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="parameterList">Parameter list that holds the reported comma</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, ParameterListSyntax parameterList, CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                           parameterList,
                                                                           ConstructPartsCodeFixUtilities.GetParameterParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the fix may be offered for a parameter list, as
    /// <see cref="ConstructPartsCodeFixUtilities.MayLayOutParameterList"/> decides it for every fix that lays out a parameter
    /// list (RH5107-004, SHARED-FIX-010, SHARED-FIX-013), once per list
    /// </summary>
    /// <param name="root">Syntax root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="parameterList">Parameter list that holds the reported comma</param>
    /// <returns><see langword="true"/> if the fix may be offered; otherwise, <see langword="false"/></returns>
    private static bool MayOfferFix(SyntaxNode root, SourceText text, ParameterListSyntax parameterList)
    {
        return _offerVerdicts.GetValue(parameterList,
                                       list => new StrongBox<bool>(ConstructPartsCodeFixUtilities.MayLayOutParameterList(root, text, list)))
                             .Value;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            var parameterList = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<ParameterListSyntax>();

            if (parameterList == null
                || MayOfferFix(root, text, parameterList) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5107Title,
                                                      token => ApplyCodeFixAsync(context.Document, parameterList, token),
                                                      nameof(RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}