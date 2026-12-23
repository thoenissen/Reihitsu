using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// A break point of the wrap by width (FMT-BREAK-077): a construct with the gaps its multi-line form breaks.
/// <see cref="Create(SyntaxNode, WidthConstructSurroundings, bool)"/> is the one statement of which constructs these are and of their gaps
/// </summary>
internal sealed class WidthConstruct
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="node">The node of the construct</param>
    /// <param name="span">The code of the construct, from its first through its last token</param>
    /// <param name="gaps">The gaps the multi-line form breaks, in text order</param>
    /// <param name="surroundings">The code the construct stands in</param>
    private WidthConstruct(SyntaxNode node,
                           TextSpan span,
                           IEnumerable<(SyntaxToken Left, SyntaxToken Right)> gaps,
                           WidthConstructSurroundings surroundings)
    {
        Node = node;
        Span = span;
        Surroundings = surroundings;
        UnbrokenGaps = gaps.Where(static gap => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(gap.Left, gap.Right) == false)
                           .ToList();
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The node of the construct
    /// </summary>
    public SyntaxNode Node { get; }

    /// <summary>
    /// The code of the construct, from its first through its last token. That of a chain a null-conditional assignment ends does
    /// not cover the assigned value, and that of a <c>for</c> header does not cover the statement's body
    /// </summary>
    public TextSpan Span { get; }

    /// <summary>
    /// The gaps the multi-line form of the construct breaks and that hold no line break, in text order
    /// </summary>
    public IReadOnlyList<(SyntaxToken Left, SyntaxToken Right)> UnbrokenGaps { get; }

    /// <summary>
    /// The code the construct stands in
    /// </summary>
    public WidthConstructSurroundings Surroundings { get; }

    /// <summary>
    /// The break points that lie inside this one and inside no other one in it, in text order
    /// </summary>
    public List<WidthConstruct> InnerBreakPoints { get; } = [];

    /// <summary>
    /// Whether the first gap of the multi-line form stands behind an opening brace or bracket, which may start a line of its own
    /// once the construct is broken
    /// </summary>
    public bool BreaksBehindItsDelimiter => Node is InitializerExpressionSyntax
                                                 or CollectionExpressionSyntax
                                                 or ListPatternSyntax
                                                 or PositionalPatternClauseSyntax
                                                 or PropertyPatternClauseSyntax;

    /// <summary>
    /// Whether the construct is the parameter list of a primary constructor, which breaks before every other break point of its
    /// line (FMT-BREAK-081). A union's case types are no such list
    /// </summary>
    public bool BreaksFirst => Node is ParameterListSyntax { Parent: ClassDeclarationSyntax or StructDeclarationSyntax or RecordDeclarationSyntax };

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates the construct a node of a whole document forms, where the node's ancestors tell whether it ends a member-access chain
    /// </summary>
    /// <param name="node">The node</param>
    /// <param name="surroundings">The code the node stands in</param>
    /// <returns>The construct, or <see langword="null"/> when the node forms none, or one that is broken fully</returns>
    public static WidthConstruct Create(SyntaxNode node, WidthConstructSurroundings surroundings)
    {
        return Create(node, surroundings, FluentChain.IsOutermostChainNode(node));
    }

    /// <summary>
    /// Creates the construct a node forms. An operator directly in an index or an array size forms none (FMT-BREAK-101)
    /// </summary>
    /// <param name="node">The node</param>
    /// <param name="surroundings">The code the node stands in</param>
    /// <param name="isOutermostChainNode">Whether the node is the outermost node of a member-access chain</param>
    /// <returns>The construct, or <see langword="null"/> when the node forms none, or one that is broken fully</returns>
    public static WidthConstruct Create(SyntaxNode node, WidthConstructSurroundings surroundings, bool isOutermostChainNode)
    {
        var construct = node switch
                        {
                            BinaryExpressionSyntax or ConditionalExpressionSyntax or BinaryPatternSyntax when surroundings.IsInIndexOrSize => null,
                            ForStatementSyntax forStatement => new WidthConstruct(node,
                                                                                  TextSpan.FromBounds(forStatement.ForKeyword.SpanStart,
                                                                                                      forStatement.CloseParenToken.Span.End),
                                                                                  GetGapsBehind([
                                                                                                    forStatement.FirstSemicolonToken,
                                                                                                    forStatement.SecondSemicolonToken
                                                                                                ]),
                                                                                  surroundings),
                            ExpressionSyntax expression when isOutermostChainNode => CreateChain(expression, surroundings),
                            _ => GetGaps(node) is { } gaps
                                     ? new WidthConstruct(node, node.Span, gaps, surroundings)
                                     : null
                        };

        return construct?.UnbrokenGaps.Count > 0
                   ? construct
                   : null;
    }

    /// <summary>
    /// Creates the construct a member-access chain forms: with two or more invoked links, it breaks in front of every link
    /// behind the first invoked one (FMT-BREAK-082)
    /// </summary>
    /// <param name="node">The outermost node of the chain</param>
    /// <param name="surroundings">The code the chain stands in</param>
    /// <returns>The construct, or <see langword="null"/> when the chain has fewer than two invoked links</returns>
    private static WidthConstruct CreateChain(ExpressionSyntax node, WidthConstructSurroundings surroundings)
    {
        var chain = FluentChain.Create(node);

        if (chain == null
            || chain.Links.Count(static link => link.IsInvoked) < 2)
        {
            return null;
        }

        // The value a null-conditional assignment assigns lies inside the outermost node and is no part of the chain
        var lastNode = node;

        while (lastNode is ConditionalAccessExpressionSyntax conditionalAccess)
        {
            lastNode = conditionalAccess.WhenNotNull is AssignmentExpressionSyntax assignment
                           ? assignment.Left
                           : conditionalAccess.WhenNotNull;
        }

        return new WidthConstruct(node,
                                  TextSpan.FromBounds(node.SpanStart, lastNode.Span.End),
                                  chain.Links
                                       .Skip(chain.FirstInvokedLinkIndex + 1)
                                       .Select(static link => GetGapInFrontOf(link.OperatorToken)),
                                  surroundings);
    }

    /// <summary>
    /// Gets the gaps the multi-line form of a construct breaks. A list or a delimited pattern with a single element
    /// (FMT-BREAK-083, FMT-BREAK-094) and a tuple type (FMT-BREAK-097) are no such construct
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The gaps in text order, or <see langword="null"/> when the node is no such construct</returns>
    private static IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGaps(SyntaxNode node)
    {
        return node switch
               {
                   ArgumentListSyntax { Arguments.Count: > 1 } argumentList => GetGapsBehind(argumentList.Arguments.GetSeparators()),
                   ParameterListSyntax { Parameters.Count: > 1 } parameterList => GetGapsBehind(parameterList.Parameters.GetSeparators()),
                   OrderByClauseSyntax { Orderings.Count: > 1 } orderByClause => GetGapsBehind(orderByClause.Orderings.GetSeparators()),
                   BaseListSyntax { Types.Count: > 1 } baseList => GetGapsBehind(baseList.Types.GetSeparators()),
                   BinaryExpressionSyntax binary when IsOutermostOfOperatorChain(binary) => GetGapsOfChain(binary,
                                                                                                           GetOperandsOfChain,
                                                                                                           static operation => operation.OperatorToken),
                   BinaryPatternSyntax { Parent: not BinaryPatternSyntax } pattern => GetGapsOfChain(pattern,
                                                                                                     GetOperandsOfChain,
                                                                                                     static combinator => combinator.OperatorToken),
                   ConditionalExpressionSyntax conditional => [GetGapInFrontOf(conditional.QuestionToken), GetGapInFrontOf(conditional.ColonToken)],
                   InitializerExpressionSyntax
                   {
                       RawKind: (int)SyntaxKind.ArrayInitializerExpression
                                or (int)SyntaxKind.ComplexElementInitializerExpression
                   } initializer => GetGapsOfDelimitedList(initializer.OpenBraceToken,
                                                           initializer.Expressions,
                                                           initializer.CloseBraceToken),
                   CollectionExpressionSyntax collection => GetGapsOfDelimitedList(collection.OpenBracketToken,
                                                                                   collection.Elements,
                                                                                   collection.CloseBracketToken),
                   ListPatternSyntax listPattern => GetGapsOfDelimitedList(listPattern.OpenBracketToken,
                                                                           listPattern.Patterns,
                                                                           listPattern.CloseBracketToken),
                   PositionalPatternClauseSyntax positionalPattern => GetGapsOfDelimitedList(positionalPattern.OpenParenToken,
                                                                                             positionalPattern.Subpatterns,
                                                                                             positionalPattern.CloseParenToken),
                   PropertyPatternClauseSyntax propertyPattern => GetGapsOfDelimitedList(propertyPattern.OpenBraceToken,
                                                                                         propertyPattern.Subpatterns,
                                                                                         propertyPattern.CloseBraceToken),
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether a binary expression is the outermost one of an operator chain (FMT-BREAK-089)
    /// </summary>
    /// <param name="binary">The expression</param>
    /// <returns><see langword="true"/> if the expression belongs to a chain and is no operand of the same chain</returns>
    private static bool IsOutermostOfOperatorChain(BinaryExpressionSyntax binary)
    {
        return IsChainOperation(binary)
               && (binary.Parent is BinaryExpressionSyntax parent && IsOfOneChain(binary, parent)) == false;
    }

    /// <summary>
    /// Determines whether an operand belongs to the operator chain of the expression around it (FMT-BREAK-089)
    /// </summary>
    /// <param name="operand">The operand</param>
    /// <param name="operation">The expression around it</param>
    /// <returns><see langword="true"/> if both belong to one chain</returns>
    private static bool IsOfOneChain(BinaryExpressionSyntax operand, BinaryExpressionSyntax operation)
    {
        return GetRank(operand) == GetRank(operation)
               && IsChainOperation(operand)
               && IsChainOperation(operation);
    }

    /// <summary>
    /// Determines whether a binary expression belongs to an operator chain: it is no type test, no <c>as</c>, and no comparison
    /// with a literal (FMT-BREAK-089, FMT-BREAK-090)
    /// </summary>
    /// <param name="binary">The expression</param>
    /// <returns><see langword="true"/> if the expression belongs to a chain</returns>
    private static bool IsChainOperation(BinaryExpressionSyntax binary)
    {
        return GetRank(binary) switch
               {
                   SyntaxKind.IsExpression or SyntaxKind.AsExpression => false,
                   SyntaxKind.EqualsExpression or SyntaxKind.LessThanExpression => IsShortLiteral(binary.Right) == false,
                   _ => true
               };
    }

    /// <summary>
    /// Gets the rank of a binary expression's operator, as the kind of one expression of that rank (FMT-BREAK-089)
    /// </summary>
    /// <param name="binary">The expression</param>
    /// <returns>The kind that stands for the rank</returns>
    private static SyntaxKind GetRank(BinaryExpressionSyntax binary)
    {
        return binary.Kind() switch
               {
                   SyntaxKind.SubtractExpression => SyntaxKind.AddExpression,
                   SyntaxKind.DivideExpression or SyntaxKind.ModuloExpression => SyntaxKind.MultiplyExpression,
                   SyntaxKind.RightShiftExpression or SyntaxKind.UnsignedRightShiftExpression => SyntaxKind.LeftShiftExpression,
                   SyntaxKind.NotEqualsExpression => SyntaxKind.EqualsExpression,
                   SyntaxKind.LessThanOrEqualExpression
                   or SyntaxKind.GreaterThanExpression
                   or SyntaxKind.GreaterThanOrEqualExpression => SyntaxKind.LessThanExpression,
                   var kind => kind
               };
    }

    /// <summary>
    /// Determines whether an expression is <see langword="null"/>, <see langword="true"/>, <see langword="false"/>, or a number, with or without a sign (FMT-BREAK-090)
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> if the expression is one of them</returns>
    private static bool IsShortLiteral(ExpressionSyntax expression)
    {
        if (expression is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression } sign)
        {
            return sign.Operand.IsKind(SyntaxKind.NumericLiteralExpression);
        }

        return expression.Kind() is SyntaxKind.NullLiteralExpression
                                 or SyntaxKind.TrueLiteralExpression
                                 or SyntaxKind.FalseLiteralExpression
                                 or SyntaxKind.NumericLiteralExpression;
    }

    /// <summary>
    /// Gets the operands of a binary expression that belong to its operator chain (FMT-BREAK-089)
    /// </summary>
    /// <param name="operation">The expression</param>
    /// <returns>The operands</returns>
    private static IEnumerable<BinaryExpressionSyntax> GetOperandsOfChain(BinaryExpressionSyntax operation)
    {
        return new SyntaxNode[] { operation.Left, operation.Right }.OfType<BinaryExpressionSyntax>()
                                                                   .Where(operand => IsOfOneChain(operand, operation));
    }

    /// <summary>
    /// Gets the patterns next to a combinator that belong to its chain (FMT-BREAK-017)
    /// </summary>
    /// <param name="combinator">The binary pattern</param>
    /// <returns>The patterns</returns>
    private static IEnumerable<BinaryPatternSyntax> GetOperandsOfChain(BinaryPatternSyntax combinator)
    {
        return new SyntaxNode[] { combinator.Left, combinator.Right }.OfType<BinaryPatternSyntax>();
    }

    /// <summary>
    /// Gets the gaps in front of the operators of a chain. The chain is walked without recursion, as it can be thousands of
    /// operators long
    /// </summary>
    /// <typeparam name="TNode">The type of the nodes of the chain</typeparam>
    /// <param name="outermost">The outermost node of the chain</param>
    /// <param name="getOperandsOfChain">Gets the operands of a node that belong to the chain</param>
    /// <param name="getOperator">Gets the operator of a node</param>
    /// <returns>The gaps in text order</returns>
    private static IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfChain<TNode>(TNode outermost,
                                                                                            Func<TNode, IEnumerable<TNode>> getOperandsOfChain,
                                                                                            Func<TNode, SyntaxToken> getOperator)
    {
        var operators = new List<SyntaxToken>();
        var pending = new Stack<TNode>([outermost]);

        while (pending.Count > 0)
        {
            var node = pending.Pop();

            operators.Add(getOperator(node));

            foreach (var operand in getOperandsOfChain(node))
            {
                pending.Push(operand);
            }
        }

        return operators.OrderBy(static token => token.SpanStart).Select(GetGapInFrontOf);
    }

    /// <summary>
    /// Gets the gaps of a list whose multi-line form also breaks behind the opening and in front of the closing delimiter
    /// </summary>
    /// <typeparam name="TElement">The type of the elements</typeparam>
    /// <param name="openToken">The opening delimiter</param>
    /// <param name="elements">The elements</param>
    /// <param name="closeToken">The closing delimiter</param>
    /// <returns>The gaps in text order, or none for fewer than two elements (FMT-BREAK-094)</returns>
    private static IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfDelimitedList<TElement>(SyntaxToken openToken,
                                                                                                       SeparatedSyntaxList<TElement> elements,
                                                                                                       SyntaxToken closeToken)
        where TElement : SyntaxNode
    {
        return elements.Count > 1
                   ? GetGapsBehind(elements.GetSeparators().Prepend(openToken)).Append(GetGapInFrontOf(closeToken))
                   : [];
    }

    /// <summary>
    /// Gets the gaps behind the given tokens
    /// </summary>
    /// <param name="tokens">The tokens</param>
    /// <returns>The gaps in the order of the tokens</returns>
    private static IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGapsBehind(IEnumerable<SyntaxToken> tokens)
    {
        return tokens.Select(static token => (token, SyntaxTokenNavigationUtilities.GetNextToken(token)));
    }

    /// <summary>
    /// Gets the gap in front of a token
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns>The gap</returns>
    private static (SyntaxToken Left, SyntaxToken Right) GetGapInFrontOf(SyntaxToken token)
    {
        return (SyntaxTokenNavigationUtilities.GetPreviousToken(token), token);
    }

    #endregion // Methods
}