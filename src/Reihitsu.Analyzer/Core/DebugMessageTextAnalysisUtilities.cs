using System.Threading;

using Microsoft.CodeAnalysis;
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
    /// every branch or arm that produces a value. Parentheses, the null-forgiving operator, and <see langword="throw"/>
    /// branches or arms are judged as <see cref="ValueTransparencyUtilities"/> defines their transparency (SHARED-DIAG-005).
    /// A conditional or <see langword="switch"/> expression none of whose branches or arms produces a value counts as having
    /// text, at the top level and as a branch or arm of another one
    /// </summary>
    /// <param name="messageExpression">Message expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when the message has no text on any path</returns>
    internal static bool IsMessageWithoutText(ExpressionSyntax messageExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var expression = ValueTransparencyUtilities.SkipTransparentWrappers(messageExpression);
        var constantValue = semanticModel.GetConstantValue(expression, cancellationToken);

        if (constantValue.HasValue)
        {
            return constantValue.Value is null
                   || (constantValue.Value is string text && string.IsNullOrWhiteSpace(text));
        }

        return expression switch
               {
                   ConditionalExpressionSyntax conditionalExpression => ValueTransparencyUtilities.DoValueBranchesSatisfy([
                                                                                                                              conditionalExpression.WhenTrue,
                                                                                                                              conditionalExpression.WhenFalse
                                                                                                                          ],
                                                                                                                          static branch => branch,
                                                                                                                          branch => IsMessageWithoutText(branch,
                                                                                                                                                         semanticModel,
                                                                                                                                                         cancellationToken)),
                   SwitchExpressionSyntax switchExpression => ValueTransparencyUtilities.DoValueBranchesSatisfy(switchExpression.Arms,
                                                                                                                static arm => arm.Expression,
                                                                                                                arm => IsMessageWithoutText(arm.Expression,
                                                                                                                                            semanticModel,
                                                                                                                                            cancellationToken)),
                   _ => IsStringEmptyField(expression, semanticModel, cancellationToken)
               };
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