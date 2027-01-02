using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space between the <c>..</c> of a spread element and its expression, and between the <c>..</c> of a slice
/// pattern and its pattern, whatever token follows (FMT-SPACE-044). A slice pattern without a pattern has no such gap, and
/// the <c>..</c> of a range expression is <see cref="RangeOperatorSpacingRule"/>'s. The decision which <c>..</c> it is, is
/// the one of <see cref="JoinedGapUtilities.GetGap"/>, which the line-break phase uses to join the same gap
/// </summary>
internal sealed class SpreadAndSliceSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.DotDotToken)
            && JoinedGapUtilities.GetGap(left, right) == JoinedGap.SpreadOrSlice)
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}