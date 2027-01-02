using System;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of which token takes no space next to code, and on which side. The formatter's spacing rules read the
/// single facts and combine them with the token on the other side of the gap; <see cref="CommentTouchUtilities"/> reads the
/// two summaries, <see cref="TakesNoSpaceInFront"/> and <see cref="TakesNoSpaceBehind"/>, which look at the token alone
/// (SHARED-TOUCH-002)
/// </summary>
public static class TightTokenUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the token itself takes no space in front of it next to code
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if the token takes no space in front of it; otherwise, <see langword="false"/></returns>
    public static bool TakesNoSpaceInFront(SyntaxToken token)
    {
        return (JoinsTokenInFront(token)
                && LabelColonSpacingUtilities.IsEmptyStatementBehindLabelColon(token) == false)
               || IsAttributeTargetColon(token)
               || IsNameColon(token)
               || IsAliasQualifier(token)
               || OpensTightList(token)
               || (IsRangeOperator(token)
                   && token.Parent is RangeExpressionSyntax { LeftOperand: not null });
    }

    /// <summary>
    /// Determines whether the token itself takes no space behind it next to code. A comma never counts, also where it is
    /// written without a space, because a comment behind it breaks that compact form up (SHARED-TOUCH-004)
    /// </summary>
    /// <param name="token">The token in front of the gap</param>
    /// <returns><see langword="true"/> if the token takes no space behind it; otherwise, <see langword="false"/></returns>
    public static bool TakesNoSpaceBehind(SyntaxToken token)
    {
        return IsOpeningBracket(token)
               || IsMemberAccessToken(token)
               || IsPrefixUnaryOperator(token)
               || IsAliasQualifier(token)
               || (IsRangeOperator(token)
                   && token.Parent is RangeExpressionSyntax { RightOperand: not null });
    }

    /// <summary>
    /// Determines whether the token closes or continues what stands in front of it and so takes no space there (FMT-SPACE-004 to
    /// FMT-SPACE-007): a closing bracket, a separator, a symbol of a name or a type, or a postfix operator. The <c>;</c> of
    /// an empty statement behind a label's colon counts as well; the label's colon decides that gap (FMT-SPACE-042)
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if no space is allowed in front of the token; otherwise, <see langword="false"/></returns>
    public static bool JoinsTokenInFront(SyntaxToken token)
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
    /// Determines whether the token is an opening bracket: a <c>(</c> or a <c>[</c>, whatever it opens (FMT-SPACE-004), or a
    /// generic opening angle bracket (FMT-SPACE-005)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is an opening bracket; otherwise, <see langword="false"/></returns>
    public static bool IsOpeningBracket(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.OpenParenToken)
               || token.IsKind(SyntaxKind.OpenBracketToken)
               || IsGenericOpeningAngleBracket(token);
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
    public static bool IsMemberAccessToken(SyntaxToken token)
    {
        return IsMemberAccessDotToken(token)
               || IsConditionalAccessToken(token)
               || IsPointerMemberAccessToken(token);
    }

    /// <summary>
    /// Determines whether the token is the arrow of a pointer member access
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a pointer member access arrow; otherwise, <see langword="false"/></returns>
    public static bool IsPointerMemberAccessToken(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.MinusGreaterThanToken)
               && token.Parent is MemberAccessExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is a prefix unary operator, which stays adjacent to its operand (FMT-SPACE-007)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a prefix unary operator; otherwise, <see langword="false"/></returns>
    public static bool IsPrefixUnaryOperator(SyntaxToken token)
    {
        return token.Parent is PrefixUnaryExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is the colon of an attribute target specifier
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token ends an attribute target; otherwise, <see langword="false"/></returns>
    public static bool IsAttributeTargetColon(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.ColonToken)
               && token.Parent is AttributeTargetSpecifierSyntax;
    }

    /// <summary>
    /// Determines whether the token is the colon of a name colon or an expression colon
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is such a colon; otherwise, <see langword="false"/></returns>
    public static bool IsNameColon(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.ColonToken)
               && token.Parent is NameColonSyntax or ExpressionColonSyntax;
    }

    /// <summary>
    /// Determines whether the token is the <c>::</c> of an alias-qualified name
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is an alias qualifier; otherwise, <see langword="false"/></returns>
    public static bool IsAliasQualifier(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.ColonColonToken)
               && token.Parent is AliasQualifiedNameSyntax;
    }

    /// <summary>
    /// Determines whether the token is the <c>..</c> of a range expression
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a range operator; otherwise, <see langword="false"/></returns>
    public static bool IsRangeOperator(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.DotDotToken)
               && token.Parent is RangeExpressionSyntax;
    }

    /// <summary>
    /// Determines whether a range's <c>..</c> and the token on the other side of a gap touch with a dot, so that removing the
    /// gap would put three dots in a row, which the lexer reads as one token: the token in front of the range's <c>..</c>
    /// ends with a dot, such as another range's <c>..</c>, or the token behind it starts with one, such as the literal
    /// <c>.5</c> (FMT-SPACE-040)
    /// </summary>
    /// <param name="left">The token in front of the gap</param>
    /// <param name="right">The token behind the gap</param>
    /// <returns><see langword="true"/> if the other token touches the range's <c>..</c> with a dot; otherwise, <see langword="false"/></returns>
    public static bool TouchesRangeOperatorWithDot(SyntaxToken left, SyntaxToken right)
    {
        return (IsRangeOperator(left)
                && right.Text.StartsWith(".", StringComparison.Ordinal))
               || (IsRangeOperator(right)
                   && left.Text.EndsWith(".", StringComparison.Ordinal));
    }

    /// <summary>
    /// Determines whether the token is the <c>(</c> behind the keyword of an expression that holds both (FMT-SPACE-035): the
    /// <c>typeof</c>, <c>default</c>, <c>sizeof</c>, <c>checked</c>, <c>unchecked</c>, <c>__makeref</c>, <c>__reftype</c>, and
    /// <c>__refvalue</c> expressions
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is such a parenthesis; otherwise, <see langword="false"/></returns>
    public static bool OpensKeywordParenthesis(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.OpenParenToken)
               && token.Parent is TypeOfExpressionSyntax
                               or DefaultExpressionSyntax
                               or SizeOfExpressionSyntax
                               or CheckedExpressionSyntax
                               or MakeRefExpressionSyntax
                               or RefTypeExpressionSyntax
                               or RefValueExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is the <c>(</c> or the <c>[</c> that stands directly behind a <c>new</c> (FMT-SPACE-012):
    /// that of a target-typed <c>new()</c>, of the constructor constraint <c>new()</c>, or of <c>new[]</c>
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is such a bracket; otherwise, <see langword="false"/></returns>
    public static bool OpensDelimiterOfNew(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.OpenParenToken => token.Parent is ConstructorConstraintSyntax
                                                             or ArgumentListSyntax { Parent: ImplicitObjectCreationExpressionSyntax },
                   SyntaxKind.OpenBracketToken => token.Parent is ImplicitArrayCreationExpressionSyntax,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the token is the <c>(</c> or the <c>[</c> that opens a list of a type, a declaration, or an
    /// attribute (FMT-SPACE-043): an array rank specifier, a function pointer's calling-convention list, an indexer
    /// declaration's parameter list, the size of a fixed-size buffer, an attribute's argument list, and a parameter list other
    /// than a lambda's (<see cref="OpensParameterList"/>)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token opens such a list; otherwise, <see langword="false"/></returns>
    public static bool OpensListOfTypeOrDeclaration(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.OpenParenToken => token.Parent is AttributeArgumentListSyntax
                                                || OpensParameterList(token),
                   SyntaxKind.OpenBracketToken => token.Parent is ArrayRankSpecifierSyntax
                                                               or FunctionPointerUnmanagedCallingConventionListSyntax
                                                               or BracketedParameterListSyntax { Parent: IndexerDeclarationSyntax }
                                                               or BracketedArgumentListSyntax { Parent: VariableDeclaratorSyntax },
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the token is the <c>(</c> of a parameter list that follows the head of its owner directly: a method,
    /// a constructor, a finalizer, an operator, a delegate, a local function, an anonymous method, a type with a primary
    /// constructor, or an extension block. The parameter list of a lambda is none of them
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token opens such a parameter list; otherwise, <see langword="false"/></returns>
    public static bool OpensParameterList(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.OpenParenToken)
               && token.Parent is ParameterListSyntax
                               {
                                   Parent: BaseMethodDeclarationSyntax
                                           or DelegateDeclarationSyntax
                                           or LocalFunctionStatementSyntax
                                           or AnonymousMethodExpressionSyntax
                                           or TypeDeclarationSyntax
                               };
    }

    /// <summary>
    /// Determines whether the token is a <c>(</c> or a <c>[</c> in front of which no space stands because of what it opens
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is such a bracket; otherwise, <see langword="false"/></returns>
    private static bool OpensTightList(SyntaxToken token)
    {
        return (token.IsKind(SyntaxKind.OpenParenToken)
                || token.IsKind(SyntaxKind.OpenBracketToken))
               && (AttachedPartGapUtilities.IsAttachedPartGap(token)
                   || OpensKeywordParenthesis(token)
                   || OpensDelimiterOfNew(token)
                   || OpensListOfTypeOrDeclaration(token));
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
    /// Determines whether the token is a postfix unary operator that must stay adjacent to its operand
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token belongs to a postfix tight unary operator; otherwise, <see langword="false"/></returns>
    private static bool IsPostfixTightUnaryOperatorToken(SyntaxToken token)
    {
        return token.Parent is PostfixUnaryExpressionSyntax;
    }

    #endregion // Methods
}