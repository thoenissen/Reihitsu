using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes spacing between tokens that must stay adjacent, such as inside parentheses and brackets,
/// before commas and semicolons, around generic angle brackets and a function pointer's parameter-list angle brackets,
/// member-access symbols (the dot, including that of an explicit interface specifier, the conditional-access question mark
/// and the pointer arrow), nullable question marks, and tight unary operators. A comment behind an opening bracket or a
/// pointer arrow separates it from the next token already, so one space follows that comment unless the next token itself
/// takes no space in front of it (FMT-SPACE-045)
/// </summary>
internal sealed class NoSpaceSpacingRule : ISpacingRule
{
    #region Methods

    /// <summary>
    /// Determines whether the token takes no space in front of it, whatever stands there
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if no space is allowed in front of the token; otherwise, <see langword="false"/></returns>
    private static bool TakesNoSpaceInFront(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.CloseParenToken)
               || token.IsKind(SyntaxKind.CloseBracketToken)
               || token.IsKind(SyntaxKind.CommaToken)
               || token.IsKind(SyntaxKind.SemicolonToken)
               || IsGenericOpeningAngleBracket(token)
               || IsGenericClosingAngleBracket(token)
               || IsNullableTypeQuestionToken(token)
               || IsMemberAccessToken(token)
               || IsPostfixTightUnaryOperatorToken(token);
    }

    /// <summary>
    /// Determines whether the token takes no space behind it, but one space behind a comment that follows it: an opening
    /// parenthesis or bracket, a generic opening angle bracket, or the arrow of a pointer member access (FMT-SPACE-045)
    /// </summary>
    /// <param name="token">The token in front of the gap</param>
    /// <returns><see langword="true"/> if the token is an opening bracket or a pointer arrow; otherwise, <see langword="false"/></returns>
    private static bool IsOpeningBracketOrPointerArrow(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.OpenParenToken)
               || token.IsKind(SyntaxKind.OpenBracketToken)
               || IsGenericOpeningAngleBracket(token)
               || IsPointerMemberAccessToken(token);
    }

    /// <summary>
    /// Determines whether the token is a generic opening angle bracket: the <c>&lt;</c> of a type argument list, a type
    /// parameter list, or a function pointer's parameter list (FMT-SPACE-005)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token opens a generic argument or parameter list or a function pointer's parameter list; otherwise, <see langword="false"/></returns>
    private static bool IsGenericOpeningAngleBracket(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.LessThanToken)
               && token.Parent is TypeArgumentListSyntax or TypeParameterListSyntax or FunctionPointerParameterListSyntax;
    }

    /// <summary>
    /// Determines whether the token is a generic closing angle bracket: the <c>&gt;</c> of a type argument list, a type
    /// parameter list, or a function pointer's parameter list (FMT-SPACE-005)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token closes a generic argument or parameter list or a function pointer's parameter list; otherwise, <see langword="false"/></returns>
    private static bool IsGenericClosingAngleBracket(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.GreaterThanToken)
               && token.Parent is TypeArgumentListSyntax or TypeParameterListSyntax or FunctionPointerParameterListSyntax;
    }

    /// <summary>
    /// Determines whether the token is the nullable type question mark
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is part of a nullable type; otherwise, <see langword="false"/></returns>
    private static bool IsNullableTypeQuestionToken(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.QuestionToken) && token.Parent is NullableTypeSyntax;
    }

    /// <summary>
    /// Determines whether the token is a member-access symbol: the dot of a plain, bound or qualified
    /// access, the question mark that opens a conditional access, or the arrow of a pointer access.
    /// A member access is one name path, so both sides of each symbol are tight (FMT-SPACE-006):
    /// tightening one side only would leave <c>x ?.Foo</c> or <c>p -&gt;V</c>, which no analyzer rule
    /// accepts.
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a member-access symbol; otherwise, <see langword="false"/></returns>
    private static bool IsMemberAccessToken(SyntaxToken token)
    {
        return IsMemberAccessDotToken(token)
               || IsConditionalAccessToken(token)
               || IsPointerMemberAccessToken(token);
    }

    /// <summary>
    /// Determines whether the token is a member-access dot token: the dot of a member access, a member binding, a qualified
    /// name, or an explicit interface specifier, which stands between the interface's name and the name of the member it
    /// implements (FMT-SPACE-006)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a member-access dot; otherwise, <see langword="false"/></returns>
    private static bool IsMemberAccessDotToken(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.DotToken)
               && (token.Parent is MemberAccessExpressionSyntax
                   || token.Parent is MemberBindingExpressionSyntax
                   || token.Parent is QualifiedNameSyntax
                   || token.Parent is AliasQualifiedNameSyntax
                   || token.Parent is ExplicitInterfaceSpecifierSyntax);
    }

    /// <summary>
    /// Determines whether the token is the question mark that opens a conditional access. The parent
    /// check is what separates it from the question mark of a conditional expression and of a nullable
    /// type, both of which keep their spacing
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token opens a conditional access; otherwise, <see langword="false"/></returns>
    private static bool IsConditionalAccessToken(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.QuestionToken)
               && token.Parent is ConditionalAccessExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is the arrow of a pointer member access
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a pointer member access arrow; otherwise, <see langword="false"/></returns>
    private static bool IsPointerMemberAccessToken(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.MinusGreaterThanToken)
               && token.Parent is MemberAccessExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is a unary plus or minus sign
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a unary sign; otherwise, <see langword="false"/></returns>
    private static bool IsUnarySignToken(SyntaxToken token)
    {
        return (token.IsKind(SyntaxKind.PlusToken) || token.IsKind(SyntaxKind.MinusToken))
               && token.Parent is PrefixUnaryExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is a prefix unary operator that must stay adjacent to its operand
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token belongs to a prefix tight unary operator; otherwise, <see langword="false"/></returns>
    private static bool IsPrefixTightUnaryOperatorToken(SyntaxToken token)
    {
        return token.Parent is PrefixUnaryExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is a postfix unary operator that must stay adjacent to its operand
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token belongs to a postfix tight unary operator; otherwise, <see langword="false"/></returns>
    private static bool IsPostfixTightUnaryOperatorToken(SyntaxToken token)
    {
        return token.Parent is PostfixUnaryExpressionSyntax;
    }

    #endregion // Methods

    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (UnaryOperatorSpacingUtilities.WouldGlueIntoDifferentOperator(left, right))
        {
            return null;
        }

        if (TakesNoSpaceInFront(right))
        {
            return 0;
        }

        if (IsOpeningBracketOrPointerArrow(left))
        {
            return left.TrailingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia) ? 1 : 0;
        }

        if (IsMemberAccessToken(left)
            || IsUnarySignToken(left)
            || IsPrefixTightUnaryOperatorToken(left))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}