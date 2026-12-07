using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space between the <c>checked</c> keyword of an operator declaration or a conversion operator declaration and
/// the token behind it, whatever that token is: an operator token, or the first token of a conversion's type, the <c>(</c>
/// of a tuple type included (FMT-SPACE-032). The <c>checked</c> of a checked expression or a checked statement belongs to
/// no operator head and is left to the other rules
/// </summary>
internal sealed class CheckedOperatorSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.CheckedKeyword)
            && left.Parent switch
               {
                   OperatorDeclarationSyntax operatorDeclaration => left == operatorDeclaration.CheckedKeyword,
                   ConversionOperatorDeclarationSyntax conversionOperatorDeclaration => left == conversionOperatorDeclaration.CheckedKeyword,
                   _ => false
               })
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}