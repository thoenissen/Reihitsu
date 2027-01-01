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
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider))]
public class RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the gap in front of the label becomes one line break and the indentation RH5122-004 states, and
    /// nothing else changes (RH5122-003)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="label">Label to move</param>
    /// <param name="gap">Gap in front of the label</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          SwitchLabelSyntax label,
                                                          TextSpan gap,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return document.WithText(sourceText.Replace(gap,
                                                    $"{LineEndingUtilities.DetectEndOfLine(root)}{BlankLineCodeFixUtilities.GetMovedLabelIndentation(sourceText, label)}"));
    }

    /// <summary>
    /// Determines whether the token in front of a label is a stray <c>;</c>, an empty statement of the section in front, for
    /// which the fix is withheld (RH5122-005). A <c>;</c> that ends another statement is none
    /// </summary>
    /// <param name="previousToken">Token in front of the label</param>
    /// <returns><see langword="true"/> if the token is an empty statement of a section; otherwise, <see langword="false"/></returns>
    private static bool IsStraySemicolon(SyntaxToken previousToken)
    {
        return previousToken.Parent is EmptyStatementSyntax { Parent: SwitchSectionSyntax };
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // A moved label is indented from the line of another label or of the brace of its switch statement, which an earlier
        // fix can move, so the fixes run one after another (SHARED-FIX-002, RH5122-004)
        return DocumentOrderFixAllProvider.Create(new RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (root.FindToken(diagnostic.Location.SourceSpan.Start).Parent is not SwitchLabelSyntax { Parent.Parent: SwitchStatementSyntax switchStatement } label)
            {
                continue;
            }

            var previousToken = label.Keyword.GetPreviousToken();
            var gap = TextSpan.FromBounds(previousToken.Span.End, label.SpanStart);

            if (IsStraySemicolon(previousToken)
                || FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, gap) == false
                || ReportedSingleLineCodeUtilities.IsInsideCodeReportedForOneLine(switchStatement))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5122Title,
                                                      token => ApplyCodeFixAsync(context.Document, label, gap, token),
                                                      nameof(RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}