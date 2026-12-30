using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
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
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer"/>. The fix lays out the
/// whole switch expression that holds the reported arm through the shared formatter (RH5117-004)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider))]
public class RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the switch expression to the shared formatter, with its governing
    /// expression and its arms as the parts that keep their own code (RH5117-004, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="switchExpression">Switch expression that holds the reported arm</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          SwitchExpressionSyntax switchExpression,
                                                          CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                           switchExpression,
                                                                           GetParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the parts of the switch expression: its governing expression and its arms (RH5117-004, SHARED-FIX-013)
    /// </summary>
    /// <param name="node">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode node)
    {
        var switchExpression = (SwitchExpressionSyntax)node;

        return switchExpression.Arms.Select(static arm => arm.Span).Prepend(switchExpression.GoverningExpression.Span);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The fix lays the switch expression out from the column its first token has, so two of them on one line are fixed
        // one after another, each from the column the fix in front of it left (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(new RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer());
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
            var arm = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<SwitchExpressionArmSyntax>();

            if (arm?.Parent is not SwitchExpressionSyntax switchExpression
                || ReihitsuFormatter.FindUnsupportedSyntax(switchExpression) != null)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5117Title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document, switchExpression, cancellationToken),
                                                      nameof(RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}