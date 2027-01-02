using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The owner of the transparency that every rule judging the value of an expression uses (SHARED-DIAG-005): parentheses
/// and the null-forgiving operator <c>!</c> change neither the value nor its type, and a <see langword="throw"/> branch
/// or arm produces no value
/// </summary>
internal static class ValueTransparencyUtilities
{
    #region Methods

    /// <summary>
    /// Gets the expression an expression stands for once its transparent wrappers are removed: parentheses and the
    /// null-forgiving operator <c>!</c> change neither the value nor its type (SHARED-DIAG-005)
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The innermost expression that is not a transparent wrapper</returns>
    internal static ExpressionSyntax SkipTransparentWrappers(ExpressionSyntax expression)
    {
        while (GetTransparentOperand(expression) is { } operand)
        {
            expression = operand;
        }

        return expression;
    }

    /// <summary>
    /// Gets the outermost transparent wrapper around an expression, as <see cref="SkipTransparentWrappers"/> defines
    /// transparency, so that a walk upward from the expression continues at the node that holds its value
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The outermost parentheses or <c>!</c> around the expression, or the expression itself</returns>
    internal static ExpressionSyntax GetOutermostTransparentWrapper(ExpressionSyntax expression)
    {
        while (expression.Parent is ExpressionSyntax parent
               && GetTransparentOperand(parent) == expression)
        {
            expression = parent;
        }

        return expression;
    }

    /// <summary>
    /// Determines whether every branch of a conditional expression or arm of a <see langword="switch"/> expression that
    /// produces a value satisfies a predicate. A <see langword="throw"/> branch or arm produces no value, so the other
    /// branches alone decide; without any branch that produces a value, the predicate is not satisfied (SHARED-DIAG-005)
    /// </summary>
    /// <typeparam name="TBranch">Type of the branch representation</typeparam>
    /// <param name="branches">Branches or arms that can be taken</param>
    /// <param name="getSyntax">Gets the syntax of a branch</param>
    /// <param name="predicate">Predicate each branch that produces a value must satisfy</param>
    /// <returns><see langword="true"/> if at least one branch produces a value and every such branch satisfies the predicate</returns>
    internal static bool DoValueBranchesSatisfy<TBranch>(IEnumerable<TBranch> branches,
                                                         Func<TBranch, SyntaxNode> getSyntax,
                                                         Func<TBranch, bool> predicate)
    {
        var hasValueBranch = false;

        foreach (var branch in branches)
        {
            if (getSyntax(branch) is ExpressionSyntax expression
                && SkipTransparentWrappers(expression) is ThrowExpressionSyntax)
            {
                continue;
            }

            if (predicate(branch) == false)
            {
                return false;
            }

            hasValueBranch = true;
        }

        return hasValueBranch;
    }

    /// <summary>
    /// Gets the operand of a transparent wrapper: the expression inside parentheses or behind the null-forgiving
    /// operator <c>!</c>
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The wrapped operand, or <see langword="null"/> if the expression is no transparent wrapper</returns>
    private static ExpressionSyntax GetTransparentOperand(ExpressionSyntax expression)
    {
        return expression switch
               {
                   ParenthesizedExpressionSyntax parenthesized => parenthesized.Expression,
                   PostfixUnaryExpressionSyntax postfixUnary when postfixUnary.IsKind(SyntaxKind.SuppressNullableWarningExpression) => postfixUnary.Operand,
                   _ => null
               };
    }

    #endregion // Methods
}