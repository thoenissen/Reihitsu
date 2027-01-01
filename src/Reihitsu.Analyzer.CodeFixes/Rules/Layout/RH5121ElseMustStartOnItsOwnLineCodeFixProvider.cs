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
/// Code fix provider for <see cref="RH5121ElseMustStartOnItsOwnLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5121ElseMustStartOnItsOwnLineCodeFixProvider))]
public class RH5121ElseMustStartOnItsOwnLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the gap in front of the <c>else</c> becomes one line break and the indentation, and nothing else
    /// changes (RH5121-003)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="gap">Gap between the closing brace and the <c>else</c></param>
    /// <param name="column">Column of the <c>else</c></param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, TextSpan gap, int column, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return document.WithText(sourceText.Replace(gap, $"{LineEndingUtilities.DetectEndOfLine(root)}{new string(' ', column)}"));
    }

    /// <summary>
    /// Gets the <c>if</c> that starts the chain of an <c>if</c> statement
    /// </summary>
    /// <param name="ifStatement">The <c>if</c> statement, which may be the <c>if</c> of an <c>else if</c></param>
    /// <returns>The first <c>if</c> statement of the chain</returns>
    private static IfStatementSyntax GetChainStart(IfStatementSyntax ifStatement)
    {
        while (ifStatement.Parent is ElseClauseSyntax { Parent: IfStatementSyntax owner })
        {
            ifStatement = owner;
        }

        return ifStatement;
    }

    /// <summary>
    /// Gets the column of the <c>else</c> of an <c>if</c> statement (RH5121-004): that of the closing brace in front of it when
    /// the brace starts its line, otherwise that of the <c>else</c> or closing brace of the chain that starts the line of the
    /// <c>if</c>, and otherwise that of the first label on the line of the chain's first <c>if</c>, or of that <c>if</c> itself
    /// </summary>
    /// <param name="ifStatement">The <c>if</c> statement that owns the <c>else</c></param>
    /// <param name="closeBrace">The closing brace in front of the <c>else</c></param>
    /// <param name="chainStart">The <c>if</c> that starts the chain</param>
    /// <returns>The column, or <see langword="null"/> when a comment stands in front of the label anchor (RH5121-005)</returns>
    private static int? GetColumn(IfStatementSyntax ifStatement, SyntaxToken closeBrace, IfStatementSyntax chainStart)
    {
        if (SyntaxTokenPositionUtilities.StartsLine(closeBrace))
        {
            return SyntaxTokenPositionUtilities.GetColumn(closeBrace);
        }

        if (GetChainTokenThatStartsLine(ifStatement) is { } chainToken)
        {
            return SyntaxTokenPositionUtilities.GetColumn(chainToken);
        }

        return SyntaxTokenPositionUtilities.HasCommentInFrontOfLabelAnchor(chainStart)
                   ? null
                   : SyntaxTokenPositionUtilities.GetColumn(SyntaxTokenPositionUtilities.GetFirstLabelOnLine(chainStart)?.Identifier
                                                                ?? chainStart.IfKeyword);
    }

    /// <summary>
    /// Gets the <c>else</c> of a chain, or the closing brace in front of such an <c>else</c>, that starts the line on which an
    /// <c>if</c> of the chain starts. One behind other code on its line does not count
    /// </summary>
    /// <param name="ifStatement">The <c>if</c> statement</param>
    /// <returns>The token, or <see langword="null"/> when no such token starts the line</returns>
    private static SyntaxToken? GetChainTokenThatStartsLine(IfStatementSyntax ifStatement)
    {
        var line = SyntaxTokenPositionUtilities.GetLine(ifStatement.IfKeyword);

        while (ifStatement.Parent is ElseClauseSyntax { Parent: IfStatementSyntax owner } elseClause
               && SyntaxTokenPositionUtilities.GetLine(elseClause.ElseKeyword) == line)
        {
            if (SyntaxTokenPositionUtilities.StartsLine(elseClause.ElseKeyword))
            {
                return elseClause.ElseKeyword;
            }

            if (owner.Statement is BlockSyntax { CloseBraceToken: var closeBrace }
                && SyntaxTokenPositionUtilities.GetLine(closeBrace) == line
                && SyntaxTokenPositionUtilities.StartsLine(closeBrace))
            {
                return closeBrace;
            }

            ifStatement = owner;
        }

        return null;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5121ElseMustStartOnItsOwnLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // A fix can move code that holds another reported construct, so the fixes run one after another
        return DocumentOrderFixAllProvider.Create(new RH5121ElseMustStartOnItsOwnLineAnalyzer());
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
            if (root.FindToken(diagnostic.Location.SourceSpan.Start) is not { Parent: ElseClauseSyntax { Parent: IfStatementSyntax { Statement: BlockSyntax block } ifStatement } } elseKeyword)
            {
                continue;
            }

            var gap = TextSpan.FromBounds(block.CloseBraceToken.Span.End, elseKeyword.SpanStart);
            var chainStart = GetChainStart(ifStatement);

            if (FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, gap) == false
                || RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider.IsInsideCodeReportedForOneLine(chainStart)
                || GetColumn(ifStatement, block.CloseBraceToken, chainStart) is not { } column)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5121Title,
                                                      token => ApplyCodeFixAsync(context.Document, gap, column, token),
                                                      nameof(RH5121ElseMustStartOnItsOwnLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}