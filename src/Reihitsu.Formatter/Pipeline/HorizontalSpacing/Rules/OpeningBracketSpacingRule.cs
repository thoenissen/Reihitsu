using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace in front of the <c>(</c> or the <c>[</c> that opens a list of a type, a declaration, or an
/// attribute (FMT-SPACE-043). The list the bracket opens decides, not the token in front of it, and
/// <see cref="TightTokenUtilities.OpensListOfTypeOrDeclaration"/> states which lists these are
/// </summary>
internal sealed class OpeningBracketSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (TightTokenUtilities.OpensListOfTypeOrDeclaration(right))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}