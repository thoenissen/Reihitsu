using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// A construct with a multi-line form, as the wrap by width sees it: the gaps that form breaks, and whether the wrap breaks
/// them. A construct the wrap breaks is a break point (FMT-BREAK-082, FMT-BREAK-083, FMT-BREAK-088); one it does not break yet
/// holds back the break points inside and in front of it (FMT-BREAK-086). <see cref="Create"/> is the one statement of which
/// constructs these are and of their gaps
/// </summary>
internal sealed class WidthConstruct
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="node">The node of the construct</param>
    /// <param name="span">The text the construct covers, the trivia at its ends included</param>
    /// <param name="gaps">The gaps the multi-line form breaks, in text order</param>
    /// <param name="isBreakPoint">Whether the wrap breaks the construct</param>
    private WidthConstruct(SyntaxNode node,
                           TextSpan span,
                           IEnumerable<(SyntaxToken Left, SyntaxToken Right)> gaps,
                           bool isBreakPoint)
    {
        Node = node;
        Span = span;
        UnbrokenGaps = gaps.Where(static gap => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(gap.Left, gap.Right) == false)
                           .ToList();
        IsBreakPoint = isBreakPoint;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The node of the construct
    /// </summary>
    public SyntaxNode Node { get; }

    /// <summary>
    /// The text the construct covers, the trivia at its ends included. That of a chain a null-conditional assignment ends does
    /// not cover the assigned value
    /// </summary>
    public TextSpan Span { get; }

    /// <summary>
    /// The gaps the multi-line form of the construct breaks and that hold no line break, in text order
    /// </summary>
    public IReadOnlyList<(SyntaxToken Left, SyntaxToken Right)> UnbrokenGaps { get; }

    /// <summary>
    /// Whether the wrap breaks the construct; otherwise, the construct holds back break points
    /// </summary>
    public bool IsBreakPoint { get; }

    /// <summary>
    /// Whether the construct is the parameter list of a primary constructor, which breaks before every other break point of its
    /// line and is never held back (FMT-BREAK-081, FMT-BREAK-086). A union's case types are no such list
    /// </summary>
    public bool BreaksFirst => Node is ParameterListSyntax { Parent: ClassDeclarationSyntax or StructDeclarationSyntax or RecordDeclarationSyntax };

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates the construct a node forms
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The construct, or <see langword="null"/> when the node forms none, or one whose multi-line form breaks no gap</returns>
    public static WidthConstruct Create(SyntaxNode node)
    {
        switch (node)
        {
            case ArgumentListSyntax { Arguments.Count: > 1 } argumentList:
                {
                    return new WidthConstruct(node, node.FullSpan, GetGapsBehind(argumentList.Arguments.GetSeparators()), true);
                }

            case ParameterListSyntax { Parameters.Count: > 1 } parameterList:
                {
                    return new WidthConstruct(node, node.FullSpan, GetGapsBehind(parameterList.Parameters.GetSeparators()), true);
                }

            case OrderByClauseSyntax { Orderings.Count: > 1 } orderByClause:
                {
                    return new WidthConstruct(node, node.FullSpan, GetGapsBehind(orderByClause.Orderings.GetSeparators()), true);
                }

            case ExpressionSyntax expression when FluentChain.IsOutermostChainNode(expression):
                {
                    return CreateChain(expression);
                }

            default:
                {
                    var gaps = GetGapsOfHoldingConstruct(node);

                    return gaps == null
                               ? null
                               : new WidthConstruct(node, node.FullSpan, gaps, false);
                }
        }
    }

    /// <summary>
    /// Creates the construct a member-access chain forms: with two or more invoked links, it breaks in front of every link
    /// behind the first invoked one (FMT-BREAK-082)
    /// </summary>
    /// <param name="node">The outermost node of the chain</param>
    /// <returns>The construct, or <see langword="null"/> when the chain has fewer than two invoked links</returns>
    private static WidthConstruct CreateChain(ExpressionSyntax node)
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
                                  TextSpan.FromBounds(node.FullSpan.Start, lastNode.FullSpan.End),
                                  chain.Links
                                       .Skip(chain.FirstInvokedLinkIndex + 1)
                                       .Select(static link => GetGapInFrontOf(link.OperatorToken)),
                                  true);
    }

    /// <summary>
    /// Gets the gaps of a construct that has a multi-line form but is not wrapped by length (FMT-BREAK-086)
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The gaps, or <see langword="null"/> when the node is no such construct</returns>
    private static IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfHoldingConstruct(SyntaxNode node)
    {
        return node switch
               {
                   BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.IsExpression) == false
                                                      && binary.IsKind(SyntaxKind.AsExpression) == false => [GetGapInFrontOf(binary.OperatorToken)],
                   BinaryPatternSyntax binaryPattern => [GetGapInFrontOf(binaryPattern.OperatorToken)],
                   ConditionalExpressionSyntax conditional => [GetGapInFrontOf(conditional.QuestionToken), GetGapInFrontOf(conditional.ColonToken)],
                   InitializerExpressionSyntax { Expressions.Count: > 0 } initializer when initializer.IsKind(SyntaxKind.ArrayInitializerExpression)
                                                                                           || initializer.IsKind(SyntaxKind.ComplexElementInitializerExpression) => GetGapsOfDelimitedList(initializer.OpenBraceToken, initializer.Expressions.GetSeparators(), initializer.CloseBraceToken),
                   CollectionExpressionSyntax { Elements.Count: > 0 } collection => GetGapsOfDelimitedList(collection.OpenBracketToken, collection.Elements.GetSeparators(), collection.CloseBracketToken),
                   PropertyPatternClauseSyntax { Subpatterns.Count: > 1 } propertyPattern => GetGapsOfDelimitedList(propertyPattern.OpenBraceToken, propertyPattern.Subpatterns.GetSeparators(), propertyPattern.CloseBraceToken),
                   TupleExpressionSyntax tuple => GetGapsBehind(tuple.Arguments.GetSeparators()),
                   BaseListSyntax { Types.Count: > 1 } baseList => GetGapsBehind(baseList.Types.GetSeparators()),
                   _ => null
               };
    }

    /// <summary>
    /// Gets the gaps of a list whose multi-line form also breaks behind the opening and in front of the closing delimiter
    /// </summary>
    /// <param name="openToken">The opening delimiter</param>
    /// <param name="separators">The separators</param>
    /// <param name="closeToken">The closing delimiter</param>
    /// <returns>The gaps in text order</returns>
    private static IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfDelimitedList(SyntaxToken openToken, IEnumerable<SyntaxToken> separators, SyntaxToken closeToken)
    {
        return GetGapsBehind(separators.Prepend(openToken)).Append(GetGapInFrontOf(closeToken));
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