using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for property layout and member arrows: the arrow placement of every expression-bodied member —
/// a property, an indexer, an accessor, a method, a local function, a constructor, a finalizer, an operator, and a
/// conversion operator (FMT-BREAK-026) — and the property accessor-list layout shared with indexers
/// (<see cref="AccessorListLayout"/>)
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

    /// <summary>
    /// The end-of-line sequence written in front of an arrow that starts a line
    /// </summary>
    private readonly string _endOfLine;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="accessorListLayout">The accessor-list layout</param>
    /// <param name="endOfLine">The end-of-line sequence written in front of an arrow that starts a line</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public PropertyLayoutLineBreakRewriter(AccessorListLayout accessorListLayout,
                                           string endOfLine,
                                           CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
        _accessorListLayout = accessorListLayout;
        _endOfLine = endOfLine;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Moves the arrow of a member's expression body and the first token of its expression onto the line of the token that
    /// precedes the arrow — a property's name, an indexer's closing bracket, an accessor's keyword, or the closing
    /// parenthesis of a parameter list, also one that spans lines (FMT-BREAK-026). The member is decided by the arrow it
    /// holds, not by the reason its expression body was kept. Each join writes the minimal separator (FMT-BREAK-031), and a
    /// gap that is already on one line keeps its whitespace: the spaces around the arrow are the horizontal-spacing phase's
    /// (FMT-SPACE-017). Neither gap around the arrow holds a comment, a directive, or disabled text, because the precheck
    /// refuses an input that holds one there (FMT-UNSUP-012, FMT-UNSUP-013)
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The member declaration</param>
    /// <param name="getExpressionBody">Gets the declaration's expression body</param>
    /// <returns>The declaration with the arrow on the line of the token in front of it, or unchanged when it has no expression body</returns>
    private static TNode CollapseExpressionBody<TNode>(TNode node, Func<TNode, ArrowExpressionClauseSyntax> getExpressionBody)
        where TNode : SyntaxNode
    {
        var expressionBody = getExpressionBody(node);

        if (expressionBody == null)
        {
            return node;
        }

        var updatedNode = node;
        var arrowToken = expressionBody.ArrowToken;

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(arrowToken)
            || LineBreakTriviaUtilities.HasTrailingEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(arrowToken)))
        {
            updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, arrowToken);
        }

        return JoinExpressionToArrowLine(updatedNode, getExpressionBody);
    }

    /// <summary>
    /// Moves the first token of the expression of a member's expression body onto the line of its arrow (FMT-BREAK-026),
    /// with the minimal separator (FMT-BREAK-031); a gap that is already on one line keeps its whitespace. The gap holds no
    /// comment, directive, or disabled text, because the precheck refuses an input that holds one there (FMT-UNSUP-012)
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The member declaration, which has an expression body</param>
    /// <param name="getExpressionBody">Gets the declaration's expression body</param>
    /// <returns>The declaration with the expression's first token on the arrow's line</returns>
    private static TNode JoinExpressionToArrowLine<TNode>(TNode node, Func<TNode, ArrowExpressionClauseSyntax> getExpressionBody)
        where TNode : SyntaxNode
    {
        var firstExpressionToken = getExpressionBody(node).Expression.GetFirstToken();

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(firstExpressionToken)
            || LineBreakTriviaUtilities.HasTrailingEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(firstExpressionToken)))
        {
            node = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, firstExpressionToken);
        }

        return node;
    }

    /// <summary>
    /// Lays out the two gaps at the arrow of a member's expression body whose head may end in a constraint clause or a
    /// constructor initializer (FMT-BREAK-026): behind such a clause or initializer the arrow starts a line of its own
    /// (<see cref="StartArrowOnOwnLine"/>) and the first token of the expression joins the arrow's line; behind every other
    /// token both gaps are joined (<see cref="CollapseExpressionBody"/>)
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The member declaration, which has an expression body</param>
    /// <param name="getExpressionBody">Gets the declaration's expression body</param>
    /// <param name="startsOwnLine">Whether the token in front of the arrow ends a constraint clause or a constructor initializer</param>
    /// <returns>The declaration with both gaps at the arrow laid out</returns>
    private TNode LayOutExpressionBodyArrow<TNode>(TNode node, Func<TNode, ArrowExpressionClauseSyntax> getExpressionBody, bool startsOwnLine)
        where TNode : SyntaxNode
    {
        return startsOwnLine
                   ? JoinExpressionToArrowLine(StartArrowOnOwnLine(node, getExpressionBody), getExpressionBody)
                   : CollapseExpressionBody(node, getExpressionBody);
    }

    /// <summary>
    /// Starts a line with the arrow of an expression body behind a constraint clause or a constructor initializer
    /// (FMT-BREAK-026): the gap in front of the arrow holds exactly one line break and no blank line. A gap that already
    /// holds exactly one line break is left as it is; a gap that holds several is joined first
    /// (<see cref="LineBreakTriviaUtilities.CollapseTokenToSameLine"/>), and a line break is then written in front of the
    /// arrow. The gap holds only whitespace and line breaks, because the precheck refuses a comment, a directive, or
    /// disabled text in front of the arrow (FMT-UNSUP-013); the indentation phase places the arrow (FMT-INDENT-034)
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The member declaration, which has an expression body</param>
    /// <param name="getExpressionBody">Gets the declaration's expression body</param>
    /// <returns>The declaration with the arrow at the start of a line</returns>
    private TNode StartArrowOnOwnLine<TNode>(TNode node, Func<TNode, ArrowExpressionClauseSyntax> getExpressionBody)
        where TNode : SyntaxNode
    {
        var arrowToken = getExpressionBody(node).ArrowToken;
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(arrowToken);
        var lineBreakCount = previousToken.TrailingTrivia.Count(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia))
                             + arrowToken.LeadingTrivia.Count(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));

        if (lineBreakCount == 1)
        {
            return node;
        }

        if (lineBreakCount > 1)
        {
            node = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, arrowToken);
            arrowToken = getExpressionBody(node).ArrowToken;
        }

        return LineBreakTriviaUtilities.MoveTokenToNewLine(node, arrowToken, _endOfLine);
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

    /// <inheritdoc/>
    /// <remarks>
    /// Lays out the arrow of a method's expression body (FMT-BREAK-026); behind a constraint clause the arrow starts a line
    /// </remarks>
    public override SyntaxNode VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (MethodDeclarationSyntax)base.VisitMethodDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return LayOutExpressionBodyArrow(node, static declaration => declaration.ExpressionBody, node.ConstraintClauses.Count > 0);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Lays out the arrow of a local function's expression body (FMT-BREAK-026); behind a constraint clause the arrow starts
    /// a line
    /// </remarks>
    public override SyntaxNode VisitLocalFunctionStatement(LocalFunctionStatementSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (LocalFunctionStatementSyntax)base.VisitLocalFunctionStatement(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return LayOutExpressionBodyArrow(node, static declaration => declaration.ExpressionBody, node.ConstraintClauses.Count > 0);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Lays out the arrow of a constructor's expression body (FMT-BREAK-026); behind a constructor initializer the arrow
    /// starts a line
    /// </remarks>
    public override SyntaxNode VisitConstructorDeclaration(ConstructorDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ConstructorDeclarationSyntax)base.VisitConstructorDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return LayOutExpressionBodyArrow(node, static declaration => declaration.ExpressionBody, node.Initializer != null);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Lays out the arrow of a finalizer's expression body (FMT-BREAK-026)
    /// </remarks>
    public override SyntaxNode VisitDestructorDeclaration(DestructorDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (DestructorDeclarationSyntax)base.VisitDestructorDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return CollapseExpressionBody(node, static declaration => declaration.ExpressionBody);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Lays out the arrow of an operator's expression body (FMT-BREAK-026)
    /// </remarks>
    public override SyntaxNode VisitOperatorDeclaration(OperatorDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (OperatorDeclarationSyntax)base.VisitOperatorDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return CollapseExpressionBody(node, static declaration => declaration.ExpressionBody);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Lays out the arrow of a conversion operator's expression body (FMT-BREAK-026)
    /// </remarks>
    public override SyntaxNode VisitConversionOperatorDeclaration(ConversionOperatorDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ConversionOperatorDeclarationSyntax)base.VisitConversionOperatorDeclaration(node);

        if (node?.ExpressionBody == null)
        {
            return node;
        }

        return CollapseExpressionBody(node, static declaration => declaration.ExpressionBody);
    }

    #endregion // CSharpSyntaxVisitor
}