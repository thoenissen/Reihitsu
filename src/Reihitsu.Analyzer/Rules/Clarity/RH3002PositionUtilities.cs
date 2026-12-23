using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// Positions in which parentheses can be unnecessary, decided by the node around them: a whole expression, which the code
/// around it delimits on both sides, and a receiver or an operand, where only a primary expression keeps its meaning
/// without them
/// </summary>
internal static class RH3002PositionUtilities
{
    #region Methods

    /// <summary>
    /// Determine whether the parentheses surround a whole expression, which the code around them delimits on both sides:
    /// a pair directly inside another pair, the expression of a <see langword="return"/> or <see langword="throw"/>
    /// statement, the safe operand of a throw expression, an initializer value, an expression body, an argument, either
    /// side of an assignment, the condition of an <see langword="if"/>, <see langword="while"/>, <see langword="do"/>, or
    /// <see langword="for"/> statement, the expression of a <see langword="switch"/>, <see langword="lock"/>, or
    /// <see langword="yield return"/> statement, the collection of a <see langword="foreach"/> statement, the body of a
    /// lambda, the expression of a switch-expression arm, the condition of a <see langword="when"/> clause or a catch
    /// filter, the resource of a <see langword="using"/> statement, the content of <see langword="checked"/> or
    /// <see langword="unchecked"/>, the expression of a query clause other than a simple name in <see langword="select"/>
    /// or in front of the <see langword="by"/> of <see langword="group"/>, an element of a collection expression and the
    /// operand of a spread in it, a size of an array creation or a <see langword="stackalloc"/>, the expression of a
    /// <c>goto case</c> statement, and the value of a named member of an anonymous object creation. A pair that
    /// keeps an element from starting with <c>..</c> or <c>with (</c>, or a query from taking in an <see langword="into"/>,
    /// is kept by <see cref="RH3002ReadingChangeUtilities"/> before this position is asked
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses surround a whole expression</returns>
    internal static bool IsWholeExpressionPosition(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        return parenthesizedExpression.Parent switch
               {
                   ParenthesizedExpressionSyntax => true,
                   ReturnStatementSyntax => true,
                   ThrowStatementSyntax => true,
                   ThrowExpressionSyntax => IsSafeThrowExpressionOperand(parenthesizedExpression.Expression),
                   EqualsValueClauseSyntax => true,
                   ArrowExpressionClauseSyntax => true,
                   ArgumentSyntax => true,
                   AttributeArgumentSyntax => true,
                   AssignmentExpressionSyntax => true,
                   IfStatementSyntax ifStatement => ifStatement.Condition == parenthesizedExpression,
                   WhileStatementSyntax whileStatement => whileStatement.Condition == parenthesizedExpression,
                   DoStatementSyntax doStatement => doStatement.Condition == parenthesizedExpression,
                   ForStatementSyntax forStatement => forStatement.Condition == parenthesizedExpression,
                   SwitchStatementSyntax switchStatement => switchStatement.Expression == parenthesizedExpression,
                   LockStatementSyntax lockStatement => lockStatement.Expression == parenthesizedExpression,
                   YieldStatementSyntax yieldStatement => yieldStatement.IsKind(SyntaxKind.YieldReturnStatement)
                                                          && yieldStatement.Expression == parenthesizedExpression,
                   CommonForEachStatementSyntax forEachStatement => forEachStatement.Expression == parenthesizedExpression,
                   LambdaExpressionSyntax lambdaExpression => lambdaExpression.ExpressionBody == parenthesizedExpression,
                   SwitchExpressionArmSyntax switchExpressionArm => switchExpressionArm.Expression == parenthesizedExpression,
                   WhenClauseSyntax => true,
                   CatchFilterClauseSyntax => true,
                   UsingStatementSyntax usingStatement => usingStatement.Expression == parenthesizedExpression,
                   CheckedExpressionSyntax => true,
                   FromClauseSyntax => true,
                   JoinClauseSyntax => true,
                   LetClauseSyntax => true,
                   WhereClauseSyntax => true,
                   OrderingSyntax => true,
                   SelectClauseSyntax => IsSimpleNameContent(parenthesizedExpression.Expression) == false,
                   GroupClauseSyntax groupClause => groupClause.ByExpression == parenthesizedExpression
                                                    || IsSimpleNameContent(parenthesizedExpression.Expression) == false,
                   ExpressionElementSyntax => true,
                   SpreadElementSyntax => true,
                   ArrayRankSpecifierSyntax => true,
                   GotoStatementSyntax gotoStatement => gotoStatement.IsKind(SyntaxKind.GotoCaseStatement),
                   AnonymousObjectMemberDeclaratorSyntax anonymousObjectMemberDeclarator => anonymousObjectMemberDeclarator.NameEquals != null,
                   _ => false
               };
    }

    /// <summary>
    /// Determine whether the parentheses are a receiver or an operand, where only a primary expression keeps its meaning
    /// without them: the receiver of a member access, an invocation, an element access, or a conditional access, the
    /// operand of <see langword="await"/>, either operand of a binary operator, the left operand of
    /// <see langword="is"/> or <see langword="as"/>, the operand of a prefix <c>!</c>, <c>-</c>, <c>+</c>, <c>~</c>,
    /// <c>++</c>, <c>--</c>, <c>&amp;</c>, <c>*</c>, or <c>^</c>, the operand of a postfix <c>++</c>, <c>--</c>, or
    /// <c>!</c>, either operand of a range, the condition of a conditional expression, and the expression in front of
    /// <see langword="switch"/> or <see langword="with"/>. The operands of a preprocessor directive's condition are such
    /// operands as well.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses are a receiver or an operand</returns>
    internal static bool IsOperandOrReceiverPosition(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        return parenthesizedExpression.Parent switch
               {
                   MemberAccessExpressionSyntax memberAccessExpression => memberAccessExpression.Expression == parenthesizedExpression,
                   InvocationExpressionSyntax invocationExpression => invocationExpression.Expression == parenthesizedExpression,
                   ElementAccessExpressionSyntax elementAccessExpression => elementAccessExpression.Expression == parenthesizedExpression,
                   ConditionalAccessExpressionSyntax conditionalAccessExpression => conditionalAccessExpression.Expression == parenthesizedExpression,
                   AwaitExpressionSyntax => true,
                   BinaryExpressionSyntax binaryExpression when binaryExpression.IsKind(SyntaxKind.IsExpression)
                                                                || binaryExpression.IsKind(SyntaxKind.AsExpression) => binaryExpression.Left
                                                                                                                       == parenthesizedExpression,
                   BinaryExpressionSyntax => true,
                   IsPatternExpressionSyntax isPatternExpression => isPatternExpression.Expression == parenthesizedExpression,
                   PrefixUnaryExpressionSyntax prefixUnaryExpression => prefixUnaryExpression.Kind() is SyntaxKind.LogicalNotExpression
                                                                                                     or SyntaxKind.UnaryMinusExpression
                                                                                                     or SyntaxKind.UnaryPlusExpression
                                                                                                     or SyntaxKind.BitwiseNotExpression
                                                                                                     or SyntaxKind.PreIncrementExpression
                                                                                                     or SyntaxKind.PreDecrementExpression
                                                                                                     or SyntaxKind.AddressOfExpression
                                                                                                     or SyntaxKind.PointerIndirectionExpression
                                                                                                     or SyntaxKind.IndexExpression,
                   PostfixUnaryExpressionSyntax => true,
                   RangeExpressionSyntax => true,
                   ConditionalExpressionSyntax conditionalExpression => conditionalExpression.Condition == parenthesizedExpression,
                   SwitchExpressionSyntax switchExpression => switchExpression.GoverningExpression == parenthesizedExpression,
                   WithExpressionSyntax withExpression => withExpression.Expression == parenthesizedExpression,
                   _ => false
               };
    }

    /// <summary>
    /// Determine whether the inner expression keeps its meaning as the operand of a throw expression. The operand of a
    /// throw expression is only parsed down to the null-coalescing level, so a conditional or an assignment would bind
    /// the throw expression into itself once the parentheses are gone, and a query expression would only be accepted
    /// with a compiler warning.
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <returns><see langword="true"/> if the expression is safe</returns>
    private static bool IsSafeThrowExpressionOperand(ExpressionSyntax expressionSyntax)
    {
        // Nested parentheses are looked through, so that an operand needing one pair keeps its outer pair unreported
        // and only the redundant inner pairs are reported. Fix All therefore never removes the last pair
        return RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetUnparenthesizedExpression(expressionSyntax) is not
                                                                                                                      (
                                                                                                                          ConditionalExpressionSyntax
                                                                                                                          or AssignmentExpressionSyntax
                                                                                                                          or QueryExpressionSyntax
                                                                                                                      );
    }

    /// <summary>
    /// Determine whether the content of parentheses, through the pairs inside it, is a simple name: an identifier without
    /// type arguments. As the expression of a <see langword="select"/> clause or the grouped element of a
    /// <see langword="group"/> clause, such a pair keeps the query method call that the compiler drops or replaces once the
    /// pair is gone, a <c>Select</c> behind another clause or <c>GroupBy(k, x => x)</c>
    /// </summary>
    /// <param name="expressionSyntax">Content of the parentheses</param>
    /// <returns><see langword="true"/> if the content is a simple name</returns>
    private static bool IsSimpleNameContent(ExpressionSyntax expressionSyntax)
    {
        return RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetUnparenthesizedExpression(expressionSyntax) is IdentifierNameSyntax;
    }

    #endregion // Methods
}