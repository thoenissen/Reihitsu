using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space between a declaration's modifier and the <c>(</c> of a tuple type directly behind it (FMT-SPACE-038).
/// The modifiers precede the declaration's type, so a tuple type's <c>(</c> directly behind one is the first token of that
/// type, whether the type is the tuple type itself or an array, a nullable, or a pointer type built on it. The modifiers of
/// a member and of a local function are this rule's; those of a lambda and a parameter get the same space from
/// <see cref="PrefixKeywordSpacingRule"/> first. The <c>ref</c> of a ref type is no modifier of the declaration
/// </summary>
internal sealed class ModifierTupleTypeSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (right.IsKind(SyntaxKind.OpenParenToken)
            && right.Parent is TupleTypeSyntax
            && JoinedGapUtilities.IsModifier(left))
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}