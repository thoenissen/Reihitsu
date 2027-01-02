using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space behind every <c>{</c> but that of an interpolation, whose spacing is the author's, whatever construct the
/// brace opens (FMT-SPACE-037). Earlier rules decide three gaps first: <see cref="NoSpaceSpacingRule"/> the one in front of a
/// <c>;</c>, <see cref="SingleSpaceSpacingRule"/> the one of an empty pair, and <see cref="AccessorListSpacingRule"/> the one
/// behind the <c>{</c> of an accessor list. The space in front of the <c>}</c> is <see cref="SingleSpaceSpacingRule"/>'s
/// </summary>
internal sealed class OpeningBraceSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.OpenBraceToken)
            && FormattingTextAnalysisUtilities.IsInterpolationBrace(left) == false)
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}