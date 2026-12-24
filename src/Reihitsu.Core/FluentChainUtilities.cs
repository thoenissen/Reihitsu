using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// Shared helpers for fluent-chain operator selection
/// </summary>
public static class FluentChainUtilities
{
    #region Methods

    /// <summary>
    /// Gets the first token of the operator of a member-access link. A null-forgiving operator and the following
    /// member-access dot form one <c>!.</c> link even when trivia separates them, so the <c>!</c> represents that link. A
    /// postfix <c>++</c> or <c>--</c> in front of the dot is no part of the link's operator
    /// </summary>
    /// <param name="memberAccess">The member access</param>
    /// <returns>The operator token that represents the link</returns>
    public static SyntaxToken GetInvokedLinkOperator(MemberAccessExpressionSyntax memberAccess)
    {
        if (memberAccess.Expression is PostfixUnaryExpressionSyntax postfixUnary
            && postfixUnary.IsKind(SyntaxKind.SuppressNullableWarningExpression))
        {
            return postfixUnary.OperatorToken;
        }

        return memberAccess.OperatorToken;
    }

    #endregion // Methods
}