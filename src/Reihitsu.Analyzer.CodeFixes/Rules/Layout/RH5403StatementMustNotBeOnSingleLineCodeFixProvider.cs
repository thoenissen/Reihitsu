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
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5403StatementMustNotBeOnSingleLineCodeFixProvider))]
public class RH5403StatementMustNotBeOnSingleLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="block">Single-line block</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, BlockSyntax block, CancellationToken cancellationToken)
    {
        var statement = block.Parent?.FirstAncestorOrSelf<StatementSyntax>();

        if (statement == null)
        {
            return document;
        }

        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document, statement, GetParts, keepsLinesAboveParts: true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the parts of the statement, the statements that stand directly in one of its own blocks (RH5403-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="statement">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode statement)
    {
        return ConstructPartsCodeFixUtilities.GetStatementParts(GetOwnBlocks((StatementSyntax)statement));
    }

    /// <summary>
    /// Gets the own blocks of a statement (RH5403-003): the statement itself when it is a block; otherwise its body, the
    /// body of its <c>else</c>, <c>catch</c>, or <c>finally</c> clause, a block in one of its switch sections, and the
    /// blocks of an <c>if</c> statement that is the body of its <c>else</c>, along an <c>else if</c> chain. A block in the
    /// header, such as the body of a lambda in a condition, is none of them
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <returns>The own blocks</returns>
    private static IEnumerable<BlockSyntax> GetOwnBlocks(StatementSyntax statement)
    {
        if (statement is BlockSyntax block)
        {
            return [block];
        }

        var blocks = new List<BlockSyntax>();

        foreach (var child in statement.ChildNodes())
        {
            switch (child)
            {
                case BlockSyntax childBlock:
                    blocks.Add(childBlock);
                    break;

                case ElseClauseSyntax { Statement: BlockSyntax elseBlock }:
                    blocks.Add(elseBlock);
                    break;

                case ElseClauseSyntax { Statement: IfStatementSyntax elseIf }:
                    blocks.AddRange(GetOwnBlocks(elseIf));
                    break;

                case CatchClauseSyntax catchClause:
                    blocks.Add(catchClause.Block);
                    break;

                case FinallyClauseSyntax finallyClause:
                    blocks.Add(finallyClause.Block);
                    break;

                case SwitchSectionSyntax section:
                    blocks.AddRange(section.Statements.OfType<BlockSyntax>());
                    break;
            }
        }

        return blocks;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5403StatementMustNotBeOnSingleLineAnalyzer());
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

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                if (root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<BlockSyntax>() is { } block
                    && (block.Parent?.FirstAncestorOrSelf<StatementSyntax>() is not { } statement
                        || (ReihitsuFormatter.FindUnsupportedSyntax(statement) == null
                            && ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, statement, GetParts, keepsLinesAboveParts: true) == false)))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5403Title,
                                                              token => ApplyCodeFixAsync(context.Document, block, token),
                                                              nameof(RH5403StatementMustNotBeOnSingleLineCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}