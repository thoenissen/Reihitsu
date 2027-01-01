using Microsoft.CodeAnalysis;

using Reihitsu.Core;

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
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if ((TightTokenUtilities.IsRangeOperator(left)
             || TightTokenUtilities.IsRangeOperator(right))
            && TightTokenUtilities.TouchesRangeOperatorWithDot(left, right) == false)
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}