using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space behind the <c>{</c> of an initializer — of an array, an implicitly typed array, or a <c>stackalloc</c>
/// creation, an array variable's value written as braces alone, an element of a collection initializer, an object or a
/// collection initializer, or a <c>with</c> expression — and behind the <c>{</c> of a property pattern (FMT-SPACE-037).
/// The space in front of the <c>}</c> is decided by <see cref="SingleSpaceSpacingRule"/>, which also decides the gap of an
/// empty pair first
/// </summary>
internal sealed class InitializerBraceSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.OpenBraceToken)
            && left.Parent is InitializerExpressionSyntax or PropertyPatternClauseSyntax)
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}