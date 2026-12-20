using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace between the keyword of an expression and the <c>(</c> that the same expression holds behind it
/// (FMT-SPACE-035): the <c>typeof</c>, <c>default</c>, <c>sizeof</c>, <c>checked</c>, <c>unchecked</c>,
/// <c>__makeref</c>, <c>__reftype</c>, and <c>__refvalue</c> expressions. A <c>(</c> that belongs to another node, such as
/// the tuple type behind the <c>checked</c> of an operator head, is not decided by this rule
/// </summary>
internal sealed class KeywordParenthesisSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (right.IsKind(SyntaxKind.OpenParenToken)
            && left.Parent == right.Parent
            && left.Parent is TypeOfExpressionSyntax
                           or DefaultExpressionSyntax
                           or SizeOfExpressionSyntax
                           or CheckedExpressionSyntax
                           or MakeRefExpressionSyntax
                           or RefTypeExpressionSyntax
                           or RefValueExpressionSyntax)
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}