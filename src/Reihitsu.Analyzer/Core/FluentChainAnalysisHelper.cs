using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The chain model of the rules that report comments (SHARED-COMMENT-009): every member access and member binding of a chain
/// is a link, a call or not. It deliberately differs from <see cref="FluentChain"/>, whose prefix ends at the
/// first call and which knows no <c>-&gt;</c>
/// </summary>
internal static class FluentChainAnalysisHelper
{
    #region Methods

    /// <summary>
    /// Determines whether the token is the first token of the operator of a chain link - the <c>.</c>, the <c>?</c> of
    /// <c>?.</c>, the <c>!</c> of <c>!.</c> and <c>!?.</c>, or the <c>-&gt;</c> - and another link of the same chain stands in
    /// front of it. The dots of a dotted name in a pattern are no link operators
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token starts a link that an earlier link anchors</returns>
    internal static bool IsAnchoredLink(SyntaxToken token)
    {
        return HoldsLink(GetReceiver(token))
               && token.Parent.FirstAncestorOrSelf<PatternSyntax>() == null;
    }

    /// <summary>
    /// Gets the expression in front of the link operator that starts with the token
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The expression, or <see langword="null"/> if no link operator starts with the token</returns>
    private static ExpressionSyntax GetReceiver(SyntaxToken token)
    {
        switch (token.Parent)
        {
            case MemberAccessExpressionSyntax memberAccess when FluentChainUtilities.GetInvokedLinkOperator(memberAccess) == token:
                {
                    return memberAccess.Expression;
                }

            case ConditionalAccessExpressionSyntax conditionalAccess when IsNullForgiving(conditionalAccess.Expression) == false
                                                                          && IsMemberLink(conditionalAccess):
                {
                    return conditionalAccess.Expression;
                }

            case PostfixUnaryExpressionSyntax postfixUnary when IsNullForgiving(postfixUnary)
                                                                && IsOperatorStart(postfixUnary):
                {
                    return postfixUnary.Operand;
                }

            default:
                {
                    return null;
                }
        }
    }

    /// <summary>
    /// Determines whether an expression is, or continues behind, a chain link. Argument lists, element accesses, and postfix
    /// operators are passed over; the chain starts at any other expression, so a link inside parentheses, an argument, or an
    /// index does not count
    /// </summary>
    /// <param name="expression">The expression, or <see langword="null"/></param>
    /// <returns><see langword="true"/> if a link of the chain stands in the expression or in front of it</returns>
    private static bool HoldsLink(ExpressionSyntax expression)
    {
        var current = expression;

        while (current != null)
        {
            if (current is MemberAccessExpressionSyntax or MemberBindingExpressionSyntax)
            {
                return true;
            }

            current = current switch
                      {
                          InvocationExpressionSyntax invocation => invocation.Expression,
                          ElementAccessExpressionSyntax elementAccess => elementAccess.Expression,
                          PostfixUnaryExpressionSyntax postfixUnary => postfixUnary.Operand,
                          ConditionalAccessExpressionSyntax conditionalAccess => conditionalAccess.WhenNotNull,
                          ElementBindingExpressionSyntax elementBinding => GetConditionalAccess(elementBinding)?.Expression,
                          _ => null
                      };
        }

        return false;
    }

    /// <summary>
    /// Gets the conditional access whose <c>?</c> stands in front of an element binding
    /// </summary>
    /// <param name="elementBinding">The element binding</param>
    /// <returns>The conditional access, or <see langword="null"/> if there is none</returns>
    private static ConditionalAccessExpressionSyntax GetConditionalAccess(ElementBindingExpressionSyntax elementBinding)
    {
        for (SyntaxNode node = elementBinding; node != null; node = node.Parent)
        {
            if (node.Parent is ConditionalAccessExpressionSyntax conditionalAccess
                && conditionalAccess.WhenNotNull == node)
            {
                return conditionalAccess;
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether a null-forgiving operator is the first token of a link operator: of <c>!.</c> or of <c>!?.</c>
    /// </summary>
    /// <param name="nullForgiving">The null-forgiving expression</param>
    /// <returns><see langword="true"/> if a link operator starts with the <c>!</c></returns>
    private static bool IsOperatorStart(PostfixUnaryExpressionSyntax nullForgiving)
    {
        return nullForgiving.Parent switch
               {
                   MemberAccessExpressionSyntax => true,
                   ConditionalAccessExpressionSyntax conditionalAccess => conditionalAccess.Expression == nullForgiving
                                                                          && IsMemberLink(conditionalAccess),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a conditional access is written <c>?.</c> and not <c>?[</c>
    /// </summary>
    /// <param name="conditionalAccess">The conditional access</param>
    /// <returns><see langword="true"/> if a member follows the <c>?</c></returns>
    private static bool IsMemberLink(ConditionalAccessExpressionSyntax conditionalAccess)
    {
        return conditionalAccess.OperatorToken.GetNextToken().IsKind(SyntaxKind.DotToken);
    }

    /// <summary>
    /// Determines whether an expression ends with a null-forgiving operator
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> if the expression is a null-forgiving one</returns>
    private static bool IsNullForgiving(ExpressionSyntax expression)
    {
        return expression.IsKind(SyntaxKind.SuppressNullableWarningExpression);
    }

    #endregion // Methods
}