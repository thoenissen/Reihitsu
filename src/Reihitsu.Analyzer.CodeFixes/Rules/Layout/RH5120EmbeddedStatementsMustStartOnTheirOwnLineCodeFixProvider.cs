using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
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
/// Code fix provider for <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider))]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Gets the parts of the owner of an embedded statement (RH5120-004, SHARED-FIX-013): its header, the embedded statement,
    /// and, for a <c>do</c> statement, the code from its <c>while</c> through its <c>;</c>
    /// </summary>
    /// <param name="owner">The owner</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode owner)
    {
        var statement = SyntaxNodeUtilities.GetEmbeddedStatement(owner);

        return [
                   .. ConstructPartsCodeFixUtilities.GetTokenRunPart(owner, default, statement.GetFirstToken()),
                   statement.Span,
                   .. owner is DoStatementSyntax
                          ? ConstructPartsCodeFixUtilities.GetTokenRunPart(owner, statement.GetLastToken(), default)
                          : []
               ];
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // A fix can move code that holds another reported construct, so the fixes run one after another
        return DocumentOrderFixAllProvider.Create(new RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer());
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
            if (root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<StatementSyntax>()?.Parent is not StatementSyntax owner
                || SyntaxNodeUtilities.GetEmbeddedStatement(owner) == null
                || ReihitsuFormatter.FindUnsupportedSyntax(owner) != null
                || SyntaxTokenPositionUtilities.HasCommentInFrontOfLabelAnchor(owner)
                || ReportedSingleLineCodeUtilities.IsInsideCodeReportedForOneLine(owner))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5120Title,
                                                      token => ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(context.Document,
                                                                                                                     owner,
                                                                                                                     GetParts,
                                                                                                                     keepsLinesAboveParts: true,
                                                                                                                     token),
                                                      nameof(RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}