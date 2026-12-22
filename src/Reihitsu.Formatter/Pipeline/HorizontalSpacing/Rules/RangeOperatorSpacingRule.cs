using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace on both sides of the <c>..</c> of a range expression, whichever of its operands are written
/// (FMT-SPACE-040). The <c>..</c> of a spread element and of a slice pattern is no range operator; the gap behind
/// it is <see cref="SpreadAndSliceSpacingRule"/>'s. A gap whose other token touches the range's <c>..</c> with a dot — the token in front ends with <c>.</c>, such as
/// a spread's or another range's <c>..</c>, or the token behind starts with <c>.</c>, such as another range's <c>..</c> or
/// a literal like <c>.5</c> — is left undecided by this rule: removing it would put three dots in a row, which the lexer
/// reads as one token. Behind a spread's <c>..</c>, <see cref="SpreadAndSliceSpacingRule"/> then writes one space; every
/// other such gap keeps the author's spacing, collapsed. The gap between a range's <c>..</c> and a switch expression's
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
    /// Determines whether the token on the other side of a range's <c>..</c> touches it with a dot, so that removing the
    /// gap would put three dots in a row: the token in front of the range's <c>..</c> ends with a dot, or the token behind
    /// it starts with one
    /// </summary>
    /// <param name="left">The token in front of the gap</param>
    /// <param name="right">The token behind the gap</param>
    /// <returns><see langword="true"/> if the other token touches the range's <c>..</c> with a dot; otherwise, <see langword="false"/></returns>
    private static bool TouchesWithADot(SyntaxToken left, SyntaxToken right)
    {
        return (IsRangeOperator(left)
                && right.Text.StartsWith(".", StringComparison.Ordinal))
               || (IsRangeOperator(right)
                   && left.Text.EndsWith(".", StringComparison.Ordinal));
    }

    #endregion // Methods

    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if ((IsRangeOperator(left)
             || IsRangeOperator(right))
            && TouchesWithADot(left, right) == false)
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}