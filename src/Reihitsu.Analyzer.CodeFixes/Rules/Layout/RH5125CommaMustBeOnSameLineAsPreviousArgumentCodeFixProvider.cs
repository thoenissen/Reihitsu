using System.Collections.Immutable;
using System.Composition;
using System.Runtime.CompilerServices;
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
/// Code fix provider for <see cref="RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer"/>. The fix lays out the
/// whole argument list or attribute argument list that holds the reported comma through the shared formatter (RH5125-004),
/// and is withheld when a comment or a preprocessor directive stands between the arguments (RH5125-005)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixProvider))]
public class RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Whether the fix may be offered for a list, decided once per list: every reported comma of a list shares the
    /// list's verdict, and Fix All registers the fix once per reported comma
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxNode, StrongBox<bool>> _offerVerdicts = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the list to the shared formatter, with its arguments as
    /// the parts that keep their own code (RH5125-004, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="argumentList">Argument list or attribute argument list that holds the reported comma</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          SyntaxNode argumentList,
                                                          CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                           argumentList,
                                                                           ConstructPartsCodeFixUtilities.GetArgumentParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the fix may be offered for a list, as
    /// <see cref="ConstructPartsCodeFixUtilities.MayLayOutAroundArguments"/> decides it for every fix that lays out a list
    /// around its arguments (RH5125-005, SHARED-FIX-010), once per list
    /// </summary>
    /// <param name="argumentList">Argument list or attribute argument list that holds the reported comma</param>
    /// <returns><see langword="true"/> if the fix may be offered; otherwise, <see langword="false"/></returns>
    private static bool MayOfferFix(SyntaxNode argumentList)
    {
        return _offerVerdicts.GetValue(argumentList,
                                       static list => new StrongBox<bool>(ConstructPartsCodeFixUtilities.MayLayOutAroundArguments(list)))
                             .Value;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer());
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
            var argumentList = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;

            if (argumentList is not (ArgumentListSyntax or AttributeArgumentListSyntax)
                || MayOfferFix(argumentList) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5125Title,
                                                      token => ApplyCodeFixAsync(context.Document, argumentList, token),
                                                      nameof(RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}