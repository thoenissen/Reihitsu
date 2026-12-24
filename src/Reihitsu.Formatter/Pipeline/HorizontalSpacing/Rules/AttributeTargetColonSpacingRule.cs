using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Spaces the colon that ends an attribute target: no space in front of it and one space behind it, whatever the target
/// - a keyword such as <c>return</c> or <c>assembly</c>, or an identifier such as <c>field</c> (FMT-SPACE-016)
/// </summary>
internal sealed class AttributeTargetColonSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (TightTokenUtilities.IsAttributeTargetColon(right))
        {
            return 0;
        }

        if (TightTokenUtilities.IsAttributeTargetColon(left))
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}