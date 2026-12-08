using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Enumerations;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Utilities;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Converts expression-bodied local functions to block body.
/// Value-returning functions wrap the expression in a <see cref="ReturnStatementSyntax"/>.
/// Void and non-generic async task functions wrap it in an <see cref="ExpressionStatementSyntax"/>.
/// An async function whose return type is not written as a task type keeps its expression body
/// </summary>
internal sealed class ExpressionBodiedLocalFunctionTransform : KeptPartSkippingRewriter
{
    #region Fields

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public ExpressionBodiedLocalFunctionTransform(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitLocalFunctionStatement(LocalFunctionStatementSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (LocalFunctionStatementSyntax)base.VisitLocalFunctionStatement(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        if (ExpressionBodiedTransformUtilities.RequiresExpressionBodyPreservation(node, node.ExpressionBody, node.SemicolonToken)
            || ExpressionBodiedTransformUtilities.RequiresAsyncExpressionBodyPreservation(node))
        {
            return node;
        }

        var expression = node.ExpressionBody.Expression;
        var statementForm = ExpressionBodiedTransformUtilities.UsesExpressionStatement(node.ReturnType, node.Modifiers)
                                ? ExpressionBodyStatementForm.ExpressionStatement
                                : ExpressionBodyStatementForm.ReturnStatement;

        var block = ExpressionBodyToBlockConverter.CreateBlock(expression,
                                                               statementForm,
                                                               node.ExpressionBody.ArrowToken,
                                                               node.SemicolonToken);

        return node.WithBody(block)
                   .WithExpressionBody(null)
                   .WithSemicolonToken(default);
    }

    #endregion // CSharpSyntaxVisitor
}