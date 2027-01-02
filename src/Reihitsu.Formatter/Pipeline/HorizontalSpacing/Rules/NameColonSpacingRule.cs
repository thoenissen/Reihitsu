using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Spaces the colon of a name colon or an expression colon - a named argument, a named attribute argument, a named tuple
/// element, and the name of a property or positional subpattern: no space in front of it and one space behind it
/// (FMT-SPACE-019)
/// </summary>
internal sealed class NameColonSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (TightTokenUtilities.IsNameColon(right))
        {
            return 0;
        }

        if (TightTokenUtilities.IsNameColon(left))
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}