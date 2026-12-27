using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace on both sides of the <c>::</c> of an alias-qualified name, whichever alias stands in front of it
/// (FMT-SPACE-036)
/// </summary>
internal sealed class AliasQualifierSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (TightTokenUtilities.IsAliasQualifier(left)
            || TightTokenUtilities.IsAliasQualifier(right))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}