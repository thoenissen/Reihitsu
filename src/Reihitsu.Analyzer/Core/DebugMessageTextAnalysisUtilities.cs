using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Utilities for determining whether a Debug message argument provides usable text
/// </summary>
internal static class DebugMessageTextAnalysisUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the message argument has no usable text: a constant that is <see langword="null"/>, empty, or white
    /// space; the field <see cref="string.Empty"/>; or a conditional or <see langword="switch"/> expression without text on
    /// every branch or arm. Parentheses and the null-forgiving operator are looked through, and a <see langword="throw"/>
    /// branch or arm produces no value, so the other branches or arms decide. An expression none of whose branches or arms
    /// produces a value counts as having text
    /// </summary>
    /// <param name="messageExpression">Message expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when the message has no text on any path</returns>
    internal static bool IsMessageWithoutText(ExpressionSyntax messageExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return Classify(messageExpression, semanticModel, cancellationToken) == true;
    }

    /// <summary>
    /// Classifies what the expression produces
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// <see langword="true"/> when every value the expression can produce has no text, <see langword="false"/> when
    /// it may produce text, and <see langword="null"/> when it produces no value, because it is a <see langword="throw"/>
    /// expression or every branch or arm of it is
    /// </returns>
    private static bool? Classify(ExpressionSyntax expression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        expression = SkipTransparentWrappers(expression);

        if (expression is ThrowExpressionSyntax)
        {
            return null;
        }

        var constantValue = semanticModel.GetConstantValue(expression, cancellationToken);

        if (constantValue.HasValue)
        {
            return constantValue.Value is null
                   || (constantValue.Value is string text && string.IsNullOrWhiteSpace(text));
        }

        switch (expression)
        {
            case ConditionalExpressionSyntax conditionalExpression:
                {
                    return Combine(Classify(conditionalExpression.WhenTrue, semanticModel, cancellationToken),
                                   Classify(conditionalExpression.WhenFalse, semanticModel, cancellationToken));
                }

            case SwitchExpressionSyntax switchExpression:
                {
                    return ClassifySwitchExpression(switchExpression, semanticModel, cancellationToken);
                }

            default:
                {
                    return IsStringEmptyField(expression, semanticModel, cancellationToken);
                }
        }
    }

    /// <summary>
    /// Classifies what a <see langword="switch"/> expression produces, by combining its arms
    /// </summary>
    /// <param name="switchExpression">Switch expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>What the expression produces, as <see cref="Classify"/> describes</returns>
    private static bool? ClassifySwitchExpression(SwitchExpressionSyntax switchExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        bool? result = null;

        foreach (var arm in switchExpression.Arms)
        {
            result = Combine(result, Classify(arm.Expression, semanticModel, cancellationToken));

            if (result == false)
            {
                break;
            }
        }

        return result;
    }

    /// <summary>
    /// Combines what two branches produce: a branch that may have text decides, and a branch without a value leaves the
    /// decision to the other one
    /// </summary>
    /// <param name="first">First branch, as <see cref="Classify"/> describes</param>
    /// <param name="second">Second branch, as <see cref="Classify"/> describes</param>
    /// <returns>What the combined expression produces</returns>
    private static bool? Combine(bool? first, bool? second)
    {
        if (first == false
            || second == false)
        {
            return false;
        }

        return first ?? second;
    }

    /// <summary>
    /// Looks through parentheses and the null-forgiving operator, which change neither the value nor its type
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The expression inside every parenthesis and null-forgiving operator around it</returns>
    private static ExpressionSyntax SkipTransparentWrappers(ExpressionSyntax expression)
    {
        while (true)
        {
            switch (expression)
            {
                case ParenthesizedExpressionSyntax parenthesizedExpression:
                    {
                        expression = parenthesizedExpression.Expression;
                    }
                    break;

                case PostfixUnaryExpressionSyntax postfixUnaryExpression when postfixUnaryExpression.IsKind(SyntaxKind.SuppressNullableWarningExpression):
                    {
                        expression = postfixUnaryExpression.Operand;
                    }
                    break;

                default:
                    {
                        return expression;
                    }
            }
        }
    }

    /// <summary>
    /// Determines whether the expression is the field <see cref="string.Empty"/>, however it is written
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when the expression is <see cref="string.Empty"/></returns>
    private static bool IsStringEmptyField(ExpressionSyntax expression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (expression is not (MemberAccessExpressionSyntax or IdentifierNameSyntax))
        {
            return false;
        }

        return semanticModel.GetSymbolInfo(expression, cancellationToken).Symbol is IFieldSymbol { Name: nameof(string.Empty) } fieldSymbol
               && fieldSymbol.ContainingType.SpecialType == SpecialType.System_String;
    }

    #endregion // Methods
}