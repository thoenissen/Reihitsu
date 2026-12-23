using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace between the <c>(</c> of an argument list and the token in front of it — the argument list of an
/// invocation, of an object creation, of a constructor initializer, or of a primary-constructor base type — and between the
/// <c>[</c> of an element access's bracketed argument list and the token in front of it (FMT-SPACE-034). The token in front
/// is the last token of the invoked expression, the created type, the accessed expression, or the <c>this</c> or
/// <c>base</c> of a constructor initializer, whichever token that is. An attribute's argument list is
/// <see cref="OpeningBracketSpacingRule"/>'s. The decision is the one of <see cref="AttachedPartGapUtilities.StartsAttachedPart"/>, which the line-break
/// phase uses for the same gap when it joins it, so a gap written on one line and a joined gap give the same output; the
/// <c>(</c> of an implicit object creation and of a <c>with(…)</c> element, which that statement names as well, are
/// decided first by <see cref="KeywordSpacingRule"/> and <see cref="WithSpacingRule"/> with the same result
/// </summary>
internal sealed class ArgumentListSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if ((right.IsKind(SyntaxKind.OpenParenToken)
             || right.IsKind(SyntaxKind.OpenBracketToken))
            && AttachedPartGapUtilities.StartsAttachedPart(right))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}