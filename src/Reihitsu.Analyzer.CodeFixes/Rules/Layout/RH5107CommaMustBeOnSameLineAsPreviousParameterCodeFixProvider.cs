using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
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
using Reihitsu.Core;
using Reihitsu.Formatter;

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
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document, parameterList, GetParts, keepsLinesAboveParts: true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the fix may be offered for a parameter list: not when a comment or a preprocessor directive sits in
    /// the list (RH5107-004), when a parameter that spans lines has a tab in front of one of its moving lines (SHARED-FIX-013),
    /// or when the list holds syntax the formatter does not support. The trailing side of the closing parenthesis is not checked, because the shared
    /// formatter restores the last token's trailing trivia unconditionally, so a comment behind the closing parenthesis is never
    /// crossed. The leading side of the opening parenthesis is checked, because that same entry point restores the first
    /// token's leading trivia only when the token does not start a line (RH5107-004)
    /// </summary>
    /// <param name="root">Syntax root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="parameterList">Parameter list that holds the reported comma</param>
    /// <returns><see langword="true"/> if the fix may be offered; otherwise, <see langword="false"/></returns>
    private static bool MayOfferFix(SyntaxNode root, SourceText text, ParameterListSyntax parameterList)
    {
        return _offerVerdicts.GetValue(parameterList,
                                       list => new StrongBox<bool>(SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(list) == false
                                                                   && ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, GetParts(list), keepsLinesAboveParts: true) == false
                                                                   && ReihitsuFormatter.FindUnsupportedSyntax(list) == null))
                             .Value;
    }

    /// <summary>
    /// Gets the parts of the parameter list, its parameters (RH5107-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="parameterList">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode parameterList)
    {
        return ((ParameterListSyntax)parameterList).Parameters.Select(static parameter => parameter.Span);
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