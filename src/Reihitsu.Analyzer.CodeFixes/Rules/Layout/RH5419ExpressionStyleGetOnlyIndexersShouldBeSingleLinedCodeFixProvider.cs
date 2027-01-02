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
/// Code fix provider for <see cref="RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider))]
public class RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix (RH5419-003). The fix removes no line break by an edit of its own: a declaration that shares its
    /// line with another member is separated from it, so that both stand on lines of their own (SHARED-FIX-007), and the
    /// formatter formats the declaration, joining its parameter list where FMT-BREAK-058 joins it
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="indexerDeclaration">Indexer declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document,
                                                    IndexerDeclarationSyntax indexerDeclaration,
                                                    CancellationToken cancellationToken)
    {
        return BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document, indexerDeclaration, cancellationToken);
    }

    /// <summary>
    /// Determines whether formatting the indexer completes the fix (RH5419-003, RH5419-004): the formatter puts the indexer's
    /// code from the first token behind its attribute lists through its <c>;</c> on one line, and it neither inserts nor
    /// removes a blank line in the gap behind each attribute list as written. Whatever keeps a line break there therefore
    /// withholds the fix — a parameter list the formatter keeps on several lines, a wrapped expression, or a comment, a
    /// directive, or disabled text in front of the <c>[</c>; the leading trivia of that first token and the attribute lists
    /// are not measured (<see cref="AttributeListCodeFixUtilities.StandsOnOneLineKeepingBlankLines"/>)
    /// </summary>
    /// <param name="indexerDeclaration">Indexer declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when formatting puts that code on one line and keeps the blank lines behind the attribute lists; otherwise, <see langword="false"/></returns>
    private static bool FormatsOnOneLineKeepingBlankLines(IndexerDeclarationSyntax indexerDeclaration, CancellationToken cancellationToken)
    {
        return ReihitsuFormatter.FormatNode(indexerDeclaration,
                                            cancellationToken: cancellationToken,
                                            maximumLineLength: CodeFixLineLength.NoLimit).Output is IndexerDeclarationSyntax formatted
               && AttributeListCodeFixUtilities.StandsOnOneLineKeepingBlankLines(indexerDeclaration, formatted);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer());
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
            // Only offer the action when the formatter accepts the indexer, no multi-line comment joins it to another member
            // (SHARED-FIX-020), no attribute list holds a blank line, a directive, disabled text, or an own-line comment
            // between its brackets, and formatting the indexer puts it on one line and keeps the blank lines behind its
            // attribute lists (RH5419-004); otherwise the fix would leave the other member on the indexer's line, move user
            // trivia, leave the diagnostic unresolved, or change blank lines it does not own
            if (root.FindNode(diagnostic.Location.SourceSpan) is IndexerDeclarationSyntax { ExpressionBody: not null } indexerDeclaration
                && ReihitsuFormatter.FindUnsupportedSyntax(indexerDeclaration) == null
                && BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment(indexerDeclaration) == false
                && AttributeListCodeFixUtilities.AnyHoldsBlankLineDirectiveDisabledTextOrOwnLineCommentBetweenBrackets(indexerDeclaration) == false
                && FormatsOnOneLineKeepingBlankLines(indexerDeclaration, context.CancellationToken))
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5419Title,
                                                          token => ApplyCodeFixAsync(context.Document, indexerDeclaration, token),
                                                          nameof(RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider)),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}