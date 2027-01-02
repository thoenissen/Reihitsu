using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of the gaps of an attached part that the line-break phase joins (FMT-BREAK-039, FMT-BREAK-040,
/// FMT-BREAK-107) and that the precheck refuses when they hold a comment, a directive, or disabled text (FMT-UNSUP-014):
/// the gap in front of the first token of an argument list, an attribute's included, an element access, a conditional
/// element access, or a null-forgiving operator, and the gap between the <c>?</c> and the <c>[</c> of a conditional
/// element access. Each gap is named by the token behind it and decided by the syntax tree alone. The analyzers that
/// report a line break in such a gap (RH5115 for an element access and a conditional element access, RH5116 for a
/// null-forgiving operator, RH5124 for an argument list) and their code fixes decide by this statement as well
/// </summary>
public static class AttachedPartGapUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the gap in front of a token is a gap of an attached part: the token is the first token of an
    /// attached part (<see cref="StartsAttachedPart"/>), the <c>(</c> of an attribute's argument list, or the <c>[</c>
    /// behind the <c>?</c> of a conditional element access
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if the gap in front of the token is a gap of an attached part; otherwise, <see langword="false"/></returns>
    public static bool IsAttachedPartGap(SyntaxToken token)
    {
        return StartsAttachedPart(token)
               || OpensArgumentList(token)
               || IsElementBindingOpenBracket(token);
    }

    /// <summary>
    /// Determines whether a token is the <c>(</c> of an argument list: that of an invocation, an object creation, an
    /// implicit object creation, a constructor initializer, a primary-constructor base type, or a collection expression's
    /// <c>with(…)</c> element (FMT-BREAK-039), or that of an attribute (FMT-BREAK-107)
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token opens such an argument list; otherwise, <see langword="false"/></returns>
    public static bool OpensArgumentList(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.OpenParenToken)
               && token.Parent is AttributeArgumentListSyntax
                               or ArgumentListSyntax
                               {
                                   Parent: InvocationExpressionSyntax
                                           or ObjectCreationExpressionSyntax
                                           or ImplicitObjectCreationExpressionSyntax
                                           or ConstructorInitializerSyntax
                                           or PrimaryConstructorBaseTypeSyntax
                                           or WithElementSyntax
                               };
    }

    /// <summary>
    /// Determines whether a token is the first token of an attached part whose gap in front FMT-BREAK-039 or
    /// FMT-BREAK-040 joins: the <c>(</c> of the argument list of an invocation, an object creation, an implicit object
    /// creation, a constructor initializer, a primary-constructor base type, or a collection expression's <c>with(…)</c>
    /// element; the <c>[</c> of an element access; the <c>?</c> of a conditional element access; or the <c>!</c> of a
    /// null-forgiving operator that is not the first token of a link operator (<c>!.</c>, <c>!?.</c>). The <c>(</c> of an
    /// attribute's argument list is not among them; <see cref="OpensArgumentList"/> names it, and its spaces on one line are
    /// those of <see cref="TightTokenUtilities.OpensListOfTypeOrDeclaration"/>
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token starts such a part; otherwise, <see langword="false"/></returns>
    public static bool StartsAttachedPart(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.OpenParenToken => OpensArgumentList(token)
                                                && token.Parent is ArgumentListSyntax,
                   SyntaxKind.OpenBracketToken => token.Parent is BracketedArgumentListSyntax { Parent: ElementAccessExpressionSyntax },
                   SyntaxKind.QuestionToken => IsConditionalAccessOperator(token)
                                               && IsElementBindingOpenBracket(SyntaxTokenNavigationUtilities.GetNextToken(token)),
                   SyntaxKind.ExclamationToken => token.Parent.IsKind(SyntaxKind.SuppressNullableWarningExpression)
                                                  && StartsLinkOperator(token) == false,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a token is the opening bracket of an element binding, which stands behind the <c>?</c> of a
    /// conditional element access
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token opens an element binding's argument list; otherwise, <see langword="false"/></returns>
    public static bool IsElementBindingOpenBracket(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.OpenBracketToken)
               && token.Parent is BracketedArgumentListSyntax { Parent: ElementBindingExpressionSyntax };
    }

    /// <summary>
    /// Determines whether a token is the <c>?</c> of a conditional access
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is a conditional access's operator; otherwise, <see langword="false"/></returns>
    private static bool IsConditionalAccessOperator(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.QuestionToken)
               && token.Parent is ConditionalAccessExpressionSyntax conditionalAccess
               && conditionalAccess.OperatorToken == token;
    }

    /// <summary>
    /// Determines whether the <c>!</c> of a null-forgiving operator is the first token of a link operator (<c>!.</c>,
    /// <c>!?.</c>; SHARED-CHAIN-001). The link is the member access or member binding whose <c>.</c> follows the <c>!</c>,
    /// directly or behind the <c>?</c> of a conditional access, and <see cref="FluentChain.GetLinkOperatorTokens"/>
    /// states which tokens form its operator
    /// </summary>
    /// <param name="token">The <c>!</c></param>
    /// <returns><see langword="true"/> if the <c>!</c> starts a link operator; otherwise, <see langword="false"/></returns>
    private static bool StartsLinkOperator(SyntaxToken token)
    {
        var dotToken = SyntaxTokenNavigationUtilities.GetNextToken(token);

        if (IsConditionalAccessOperator(dotToken))
        {
            dotToken = SyntaxTokenNavigationUtilities.GetNextToken(dotToken);
        }

        if (dotToken.IsKind(SyntaxKind.DotToken) == false
            || dotToken.Parent is not ExpressionSyntax link)
        {
            return false;
        }

        var operatorTokens = FluentChain.GetLinkOperatorTokens(link);

        return operatorTokens.Count > 0
               && operatorTokens[0] == token;
    }

    #endregion // Methods
}