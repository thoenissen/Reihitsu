using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space in front of the <c>switch</c> keyword of a switch expression, whatever token ends the governing
/// expression in front of it (FMT-SPACE-039). It decides before <see cref="RangeOperatorSpacingRule"/>, so the <c>..</c> of
/// a range without a right operand keeps the space in front of the <c>switch</c> that switches on the range. The keyword of
/// a <c>switch</c> statement is <see cref="KeywordSpacingRule"/>'s
/// </summary>
internal sealed class SwitchExpressionKeywordSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (right.IsKind(SyntaxKind.SwitchKeyword)
            && right.Parent is SwitchExpressionSyntax)
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}