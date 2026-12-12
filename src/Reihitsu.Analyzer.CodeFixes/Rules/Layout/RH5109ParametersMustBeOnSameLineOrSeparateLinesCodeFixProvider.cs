using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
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
/// Code fix provider for <see cref="RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider))]
public class RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the parameter list to the shared formatter, with its parameters as
    /// the parts that keep their own code (RH5109-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="parameterList">Parameter list with the diagnostic</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, ParameterListSyntax parameterList, CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document, parameterList, GetParts, keepsLinesAboveParts: true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the parts of the parameter list, its parameters (RH5109-003, SHARED-FIX-013)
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
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer());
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

            // The trailing side is released because the shared formatter restores the last token's trailing trivia
            // unconditionally, so a comment behind the closing parenthesis is never crossed. The leading side stays
            // guarded because that same entry point restores the first token's leading trivia only when the token does
            // not start a line (RH5109-004).
            if (parameterList == null
                || SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(parameterList)
                || ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, GetParts(parameterList), keepsLinesAboveParts: true)
                || ReihitsuFormatter.FindUnsupportedSyntax(parameterList) != null)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5109Title,
                                                      token => ApplyCodeFixAsync(context.Document, parameterList, token),
                                                      nameof(RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}