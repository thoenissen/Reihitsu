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
/// Code fix provider for <see cref="RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider))]
public class RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the gap between the section's last label and the statement becomes one line break and the
    /// indentation SHARED-STMT-007 states, and nothing else changes (RH5123-004)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="statement">Statement to move</param>
    /// <param name="gap">Gap in front of the statement</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          StatementSyntax statement,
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
                                                    $"{LineEndingUtilities.DetectEndOfLine(root)}{BlankLineCodeFixUtilities.GetMovedStatementIndentation(sourceText, statement)}"));
    }

    /// <summary>
    /// Finds the statement of a switch section that starts at a position
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="position">Start of the statement</param>
    /// <returns>The statement, or <see langword="null"/> when no statement of a section starts there</returns>
    private static StatementSyntax FindSectionStatement(SyntaxNode root, int position)
    {
        return root.FindToken(position)
                   .Parent
                   ?.AncestorsAndSelf()
                   .OfType<StatementSyntax>()
                   .FirstOrDefault(static statement => statement.Parent is SwitchSectionSyntax);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // A moved statement is indented from the line on which its section's first label starts, which an earlier fix can move,
        // so the fixes run one after another (SHARED-FIX-002, SHARED-STMT-007)
        return DocumentOrderFixAllProvider.Create(new RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer());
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
            if (FindSectionStatement(root,
                                     diagnostic.Location.SourceSpan.Start) is not { Parent: SwitchSectionSyntax { Labels.Count: > 0 } section } statement)
            {
                continue;
            }

            // A stray semicolon in the gap is no whitespace, so it withholds the fix as a comment does (RH5123-005)
            var gap = TextSpan.FromBounds(section.Labels.Last().Span.End, statement.SpanStart);

            if (FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, gap) == false
                || RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.StandsBehindOtherCode(section.Labels[0]))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5123Title,
                                                      token => ApplyCodeFixAsync(context.Document, statement, gap, token),
                                                      nameof(RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}