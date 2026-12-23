using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for contained statement bodies and chained
/// continuation keywords (<c>else</c>, <c>catch</c>, <c>finally</c>, a <c>do</c> statement's <c>while</c>)
/// that must start their own line after the block they chain from, and the line starts of the embedded statement of a
/// loop, a <c>using</c>, a <c>lock</c>, or a <c>fixed</c> statement that is not a block and of the <c>while</c> behind it
/// in a <c>do</c> statement
/// </summary>
internal sealed class LineBreakContainedBlockRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The brace placer
    /// </summary>
    private readonly BracePlacer _bracePlacer;

    /// <summary>
    /// The token gap normalizer
    /// </summary>
    private readonly TokenGapNormalizer _gapNormalizer;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="gapNormalizer">The token gap normalizer, which places the embedded statements and their <c>while</c> keywords</param>
    /// <param name="bracePlacer">The brace placer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public LineBreakContainedBlockRewriter(TokenGapNormalizer gapNormalizer,
                                           BracePlacer bracePlacer,
                                           CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
        _gapNormalizer = gapNormalizer;
        _bracePlacer = bracePlacer;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the embedded statement of a <c>while</c>, <c>for</c>, <c>foreach</c>, <c>using</c>, <c>lock</c>, <c>fixed</c>, or
    /// <c>do</c> statement, the owners FMT-BREAK-073 names
    /// </summary>
    /// <param name="node">The node to inspect</param>
    /// <returns>The embedded statement, or <see langword="null"/> when the node is none of these statements</returns>
    private static StatementSyntax GetEmbeddedStatement(SyntaxNode node)
    {
        return node switch
               {
                   ForStatementSyntax forStatement => forStatement.Statement,
                   CommonForEachStatementSyntax forEachStatement => forEachStatement.Statement,
                   WhileStatementSyntax whileStatement => whileStatement.Statement,
                   DoStatementSyntax doStatement => doStatement.Statement,
                   UsingStatementSyntax usingStatement => usingStatement.Statement,
                   LockStatementSyntax lockStatement => lockStatement.Statement,
                   FixedStatementSyntax fixedStatement => fixedStatement.Statement,
                   _ => null,
               };
    }

    /// <summary>
    /// Gets the block contained by a body-bearing statement, clause, accessor, or lambda
    /// </summary>
    /// <param name="node">The node to inspect</param>
    /// <param name="block">The contained block when present; otherwise, <see langword="null"/></param>
    /// <returns><see langword="true"/> if the node owns a contained block; otherwise, <see langword="false"/></returns>
    private static bool TryGetContainedBlock(SyntaxNode node,
                                             out BlockSyntax block)
    {
        block = node switch
                {
                    ForStatementSyntax
                    or CommonForEachStatementSyntax
                    or WhileStatementSyntax
                    or DoStatementSyntax
                    or UsingStatementSyntax
                    or LockStatementSyntax
                    or FixedStatementSyntax => GetEmbeddedStatement(node) as BlockSyntax,
                    UnsafeStatementSyntax unsafeStatement => unsafeStatement.Block,
                    LabeledStatementSyntax labeledStatement => labeledStatement.Statement as BlockSyntax,
                    CheckedStatementSyntax checkedStatement => checkedStatement.Block,
                    TryStatementSyntax tryStatement => tryStatement.Block,
                    CatchClauseSyntax catchClause => catchClause.Block,
                    FinallyClauseSyntax finallyClause => finallyClause.Block,
                    AccessorDeclarationSyntax accessor => accessor.Body,
                    SimpleLambdaExpressionSyntax simpleLambda => simpleLambda.Body as BlockSyntax,
                    ParenthesizedLambdaExpressionSyntax parenthesizedLambda => parenthesizedLambda.Body as BlockSyntax,
                    AnonymousMethodExpressionSyntax anonymousMethod => anonymousMethod.Block,
                    _ => null,
                };

        return block != null;
    }

    /// <summary>
    /// Normalizes an <c>if</c> statement's then/else block braces and ensures a following
    /// <c>else</c>/<c>else if</c> keyword starts its own line. A comment behind the condition stays
    /// behind the closing parenthesis (FMT-BREAK-036)
    /// </summary>
    /// <param name="node">The if statement</param>
    /// <returns>The updated if statement</returns>
    private IfStatementSyntax NormalizeIfStatement(IfStatementSyntax node)
    {
        if (node.Statement is BlockSyntax statementBlock)
        {
            node = _bracePlacer.NormalizeContainedBlock(node, statementBlock);
        }

        if (node.Else?.Statement is BlockSyntax elseBlock)
        {
            node = _bracePlacer.NormalizeContainedBlock(node, elseBlock);
        }

        if (node.Else != null)
        {
            node = _bracePlacer.EnsureTokenStartsOwnLine(node, node.Else.ElseKeyword);
        }

        return node;
    }

    /// <summary>
    /// Normalizes a <c>try</c> statement's block braces and ensures each <c>catch</c> keyword and a
    /// trailing <c>finally</c> keyword start their own line after the block they chain from
    /// </summary>
    /// <param name="node">The try statement</param>
    /// <returns>The updated try statement</returns>
    private TryStatementSyntax NormalizeTryStatement(TryStatementSyntax node)
    {
        node = _bracePlacer.NormalizeContainedBlock(node, node.Block);

        for (var catchIndex = 0; catchIndex < node.Catches.Count; catchIndex++)
        {
            node = _bracePlacer.EnsureTokenStartsOwnLine(node, node.Catches[catchIndex].CatchKeyword);
        }

        if (node.Finally != null)
        {
            node = _bracePlacer.EnsureTokenStartsOwnLine(node, node.Finally.FinallyKeyword);
        }

        return node;
    }

    /// <summary>
    /// Moves the embedded statement of a <c>while</c>, <c>for</c>, <c>foreach</c>, <c>using</c>, <c>lock</c>, <c>fixed</c>, or
    /// <c>do</c> statement that is not a block onto its own line when no line break, outside a comment or inside one, lies
    /// between it and the token that ends its owner's header (FMT-BREAK-073). The line break goes in front of the
    /// statement's first token, so a comment behind the header stays there
    /// </summary>
    /// <typeparam name="TNode">The owning statement type</typeparam>
    /// <param name="node">The owning statement</param>
    /// <param name="statement">The embedded statement, which is not a block</param>
    /// <returns>The owning statement with its embedded statement starting its own line</returns>
    private TNode EnsureEmbeddedStatementStartsLine<TNode>(TNode node, StatementSyntax statement)
        where TNode : SyntaxNode
    {
        return _gapNormalizer.NormalizeGapBeforeToken(node, statement.GetFirstToken());
    }

    /// <summary>
    /// Normalizes a <c>do</c> statement's block braces and ensures the trailing <c>while</c> keyword
    /// starts its own line after the block. When the body is not a block, the body starts its own line behind the
    /// <c>do</c> (FMT-BREAK-073), and the <c>while</c> keyword starts its own line when no line break, outside a comment
    /// or inside one, lies between it and the body's last token, so a comment behind the body stays on its line
    /// (FMT-BREAK-074)
    /// </summary>
    /// <param name="node">The do statement</param>
    /// <returns>The updated do statement</returns>
    private DoStatementSyntax NormalizeDoStatement(DoStatementSyntax node)
    {
        if (TryGetContainedBlock(node, out var block) == false)
        {
            node = EnsureEmbeddedStatementStartsLine(node, node.Statement);

            return _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.WhileKeyword, static (owner, token) => owner.WithWhileKeyword(token));
        }

        node = _bracePlacer.NormalizeContainedBlock(node, block);

        return _bracePlacer.EnsureTokenStartsOwnLine(node, node.WhileKeyword);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        if (node == null)
        {
            return null;
        }

        _cancellationToken.ThrowIfCancellationRequested();

        var visited = base.Visit(node);

        if (visited == null)
        {
            return null;
        }

        if (visited is IfStatementSyntax ifStatement)
        {
            return NormalizeIfStatement(ifStatement);
        }

        if (visited is TryStatementSyntax tryStatement)
        {
            return NormalizeTryStatement(tryStatement);
        }

        if (visited is DoStatementSyntax doStatement)
        {
            return NormalizeDoStatement(doStatement);
        }

        if (TryGetContainedBlock(visited, out var block))
        {
            return _bracePlacer.NormalizeContainedBlock(visited, block);
        }

        if (GetEmbeddedStatement(visited) is { } embeddedStatement)
        {
            return EnsureEmbeddedStatementStartsLine(visited, embeddedStatement);
        }

        return visited;
    }

    #endregion // CSharpSyntaxVisitor
}