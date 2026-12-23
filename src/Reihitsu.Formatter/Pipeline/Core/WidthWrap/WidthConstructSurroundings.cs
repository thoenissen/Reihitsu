using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// What the wrap by width knows about the code around a node. The walk over the document hands it down from node to node, so no
/// construct has to search the nodes around it
/// </summary>
internal readonly struct WidthConstructSurroundings
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="isInTuple">Whether the node lies inside a tuple, with no braces between</param>
    /// <param name="isInIndexOrSize">Whether the node stands directly in an index or an array size</param>
    /// <param name="forStatement">The <c>for</c> statement in whose header the node stands, with no braces between, or <see langword="null"/></param>
    /// <param name="guardedLabel">The <c>case</c> label in whose <c>when</c> guard the node stands, or <see langword="null"/></param>
    /// <param name="elementSpan">The code between the delimiters of the list around the node, or <see langword="null"/></param>
    private WidthConstructSurroundings(bool isInTuple,
                                       bool isInIndexOrSize,
                                       ForStatementSyntax forStatement,
                                       CasePatternSwitchLabelSyntax guardedLabel,
                                       TextSpan? elementSpan)
    {
        IsInTuple = isInTuple;
        IsInIndexOrSize = isInIndexOrSize;
        ForStatement = forStatement;
        GuardedLabel = guardedLabel;
        ElementSpan = elementSpan;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Whether the node lies inside a tuple, with no braces between, where nothing is wrapped (FMT-BREAK-100)
    /// </summary>
    public bool IsInTuple { get; }

    /// <summary>
    /// Whether the node stands directly in an index or an array size, where no operator is a break point (FMT-BREAK-101)
    /// </summary>
    public bool IsInIndexOrSize { get; }

    /// <summary>
    /// The <c>for</c> statement in whose header the node stands, with no braces between, or <see langword="null"/>
    /// </summary>
    public ForStatementSyntax ForStatement { get; }

    /// <summary>
    /// The <c>case</c> label in whose <c>when</c> guard the node stands, or <see langword="null"/>
    /// </summary>
    public CasePatternSwitchLabelSyntax GuardedLabel { get; }

    /// <summary>
    /// The code between the delimiters of the innermost list around the node that gets one element per line as soon as it spans
    /// several lines (FMT-BREAK-022, FMT-BREAK-046), or <see langword="null"/>
    /// </summary>
    public TextSpan? ElementSpan { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets what surrounds the children of a node
    /// </summary>
    /// <param name="node">The node, which stands in these surroundings</param>
    /// <returns>The surroundings of a child for which neither braces nor the body of a statement stand between; <see cref="Enter"/> adapts them to one child</returns>
    public WidthConstructSurroundings Inside(SyntaxNode node)
    {
        return new WidthConstructSurroundings(IsInTuple || JoinedConstructUtilities.IsTuple(node),
                                              IsDirectlyInIndexOrSize(node),
                                              node as ForStatementSyntax ?? ForStatement,
                                              node is WhenClauseSyntax { Parent: CasePatternSwitchLabelSyntax label } ? label : GuardedLabel,
                                              GetElementSpan(node) ?? ElementSpan);
    }

    /// <summary>
    /// Adapts the surroundings of a node's children to one child: a header, a tuple, an index, or an array size ends at braces, and a header at a statement
    /// </summary>
    /// <param name="child">The child</param>
    /// <returns>The surroundings of the child</returns>
    public WidthConstructSurroundings Enter(SyntaxNode child)
    {
        var isBetweenBraces = JoinedConstructUtilities.IsBetweenBraces(child);

        return new WidthConstructSurroundings(IsInTuple && isBetweenBraces == false,
                                              IsInIndexOrSize && isBetweenBraces == false,
                                              isBetweenBraces || child is StatementSyntax or MemberDeclarationSyntax ? null : ForStatement,
                                              GuardedLabel,
                                              ElementSpan);
    }

    /// <summary>
    /// Gets the code between the delimiters of a list that gets one element per line as soon as it spans several lines
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The code, or <see langword="null"/> when the node is no such list</returns>
    private static TextSpan? GetElementSpan(SyntaxNode node)
    {
        var openToken = node is InitializerExpressionSyntax initializer && initializer.IsKind(SyntaxKind.ArrayInitializerExpression)
                            ? initializer.OpenBraceToken
                            : JoinedConstructUtilities.GetCountingToken(node);

        // The closing delimiter is the last token of every such list and has one character
        return openToken.RawKind == 0 || node.Span.End <= openToken.Span.End
                   ? null
                   : TextSpan.FromBounds(openToken.Span.End, node.Span.End - 1);
    }

    /// <summary>
    /// Determines whether the children of a node stand directly in an index or an array size: the innermost delimiters around them,
    /// apart from parentheses around nothing but an expression or a pattern, are the brackets of the index or the size, that of
    /// a <c>stackalloc</c> or a fixed-size buffer included (FMT-BREAK-101). <see cref="Enter"/> ends both at the braces that
    /// hold code laid out as anywhere else
    /// </summary>
    /// <param name="node">The node, which stands in these surroundings</param>
    /// <returns><see langword="true"/> if the children stand directly in one of them</returns>
    private bool IsDirectlyInIndexOrSize(SyntaxNode node)
    {
        return node switch
               {
                   BracketedArgumentListSyntax or ArrayRankSpecifierSyntax => true,
                   ArgumentListSyntax
                   or ParameterListSyntax
                   or InitializerExpressionSyntax
                   or CollectionExpressionSyntax
                   or ListPatternSyntax
                   or PositionalPatternClauseSyntax
                   or PropertyPatternClauseSyntax => false,
                   _ => IsInIndexOrSize
               };
    }

    #endregion // Methods
}