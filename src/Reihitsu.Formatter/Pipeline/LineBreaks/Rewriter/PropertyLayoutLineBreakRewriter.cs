using System;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for property layout: the arrow placement of expression-bodied properties, indexers, and
/// accessors, and the property accessor-list layout shared with indexers (<see cref="AccessorListLayout"/>)
/// </summary>
internal sealed class PropertyLayoutLineBreakRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The accessor-list layout
    /// </summary>
    private readonly AccessorListLayout _accessorListLayout;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="accessorListLayout">The accessor-list layout</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public PropertyLayoutLineBreakRewriter(AccessorListLayout accessorListLayout,
                                           CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
        _accessorListLayout = accessorListLayout;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Moves the arrow of an expression-bodied property, indexer, or accessor and the first token of its expression onto the
    /// line of the token that precedes the arrow — the property name, the indexer's closing bracket, or the accessor's
    /// keyword (FMT-BREAK-026). Each join writes the minimal separator (FMT-BREAK-031), and a gap that is already on one line
    /// keeps its whitespace: the spaces around the arrow are the horizontal-spacing phase's (FMT-SPACE-017). Neither gap
    /// around the arrow holds a comment, a directive, or disabled text, because the precheck refuses an input that holds one
    /// there (FMT-UNSUP-012, FMT-UNSUP-013)
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The property, indexer, or accessor declaration</param>
    /// <param name="getExpressionBody">Gets the declaration's expression body</param>
    /// <returns>The declaration with the arrow on the signature line, or unchanged when it has no expression body</returns>
    private static TNode CollapseExpressionBody<TNode>(TNode node, Func<TNode, ArrowExpressionClauseSyntax> getExpressionBody)
        where TNode : SyntaxNode
    {
        var expressionBody = getExpressionBody(node);

        if (expressionBody == null)
        {
            return node;
        }

        var updatedNode = node;
        var arrowToken = getExpressionBody(updatedNode).ArrowToken;

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(arrowToken) || LineBreakTriviaUtilities.HasTrailingEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(arrowToken)))
        {
            updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, arrowToken);
        }

        var firstExpressionToken = getExpressionBody(updatedNode).Expression.GetFirstToken();

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(firstExpressionToken) || LineBreakTriviaUtilities.HasTrailingEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(firstExpressionToken)))
        {
            updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, firstExpressionToken);
        }

        return updatedNode;
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitPropertyDeclaration(PropertyDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node);

        if (node == null)
        {
            return null;
        }

        if (node.ExpressionBody != null)
        {
            node = CollapseExpressionBody(node, static declaration => declaration.ExpressionBody);
        }

        if (node.AccessorList != null)
        {
            node = _accessorListLayout.Apply(node);
        }

        return node;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Only the expression-bodied form is handled here; the accessor list of an indexer is laid out by
    /// <see cref="DeclarationBraceLineBreakRewriter"/>
    /// </remarks>
    public override SyntaxNode VisitIndexerDeclaration(IndexerDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (IndexerDeclarationSyntax)base.VisitIndexerDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return CollapseExpressionBody(node, static declaration => declaration.ExpressionBody);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Joins the arrow of an expression-bodied accessor of a property, an indexer, or an event onto the accessor's keyword
    /// line (FMT-BREAK-026); the declaration that holds the accessor visits it before it lays out its accessor list
    /// </remarks>
    public override SyntaxNode VisitAccessorDeclaration(AccessorDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (AccessorDeclarationSyntax)base.VisitAccessorDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return CollapseExpressionBody(node, static accessor => accessor.ExpressionBody);
    }

    #endregion // CSharpSyntaxVisitor
}