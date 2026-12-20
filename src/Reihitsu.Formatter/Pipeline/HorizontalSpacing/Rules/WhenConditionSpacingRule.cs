using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space behind the <c>when</c> of a <c>case</c> guard, a switch-expression arm, and a <c>catch</c> filter,
/// whatever token begins the condition behind it (FMT-SPACE-041). The space in front of <c>when</c> is decided by
/// <see cref="WhenSpacingRule"/>
/// </summary>
internal sealed class WhenConditionSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.WhenKeyword)
            && left.Parent is WhenClauseSyntax or CatchFilterClauseSyntax)
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}