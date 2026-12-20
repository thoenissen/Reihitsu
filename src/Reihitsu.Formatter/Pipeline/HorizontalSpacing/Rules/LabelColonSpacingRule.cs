using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space between the colon of a label — a switch label or the label of a labeled statement — and the first token
/// of the statement behind it on the same line (FMT-SPACE-042). It decides before the no-space rule, so the <c>;</c> of an
/// empty statement behind a label's colon gets the space as well: <c>case 1: ;</c>, <c>L: ;</c>. It is the one decision of
/// that space count; the rewriter applies the count to every run of whitespace in the gap, also around comments
/// </summary>
internal sealed class LabelColonSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (LabelColonSpacingUtilities.IsGapBehindLabelColon(left, right))
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}