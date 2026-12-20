using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace on both sides of the <c>..</c> of a range expression, whichever of its operands are written
/// (FMT-SPACE-040). The <c>..</c> of a spread element and of a slice pattern is no range operator and is not decided by this
/// rule. The gap between a spread element's <c>..</c> and a range's <c>..</c> behind it is the spread's and is left
/// undecided, so it keeps the author's spacing, collapsed. The gap between a range's <c>..</c> and a switch expression's
/// <c>switch</c> is decided first by <see cref="SwitchExpressionKeywordSpacingRule"/>
/// </summary>
internal sealed class RangeOperatorSpacingRule : ISpacingRule
{
    #region Methods

    /// <summary>
    /// Determines whether the token is the <c>..</c> of a range expression
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a range operator; otherwise, <see langword="false"/></returns>
    private static bool IsRangeOperator(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.DotDotToken)
               && token.Parent is RangeExpressionSyntax;
    }

    /// <summary>
    /// Determines whether the token is the <c>..</c> of a spread element
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is a spread operator; otherwise, <see langword="false"/></returns>
    private static bool IsSpreadOperator(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.DotDotToken)
               && token.Parent is SpreadElementSyntax;
    }

    #endregion // Methods

    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (IsRangeOperator(left)
            || (IsRangeOperator(right)
                && IsSpreadOperator(left) == false))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}