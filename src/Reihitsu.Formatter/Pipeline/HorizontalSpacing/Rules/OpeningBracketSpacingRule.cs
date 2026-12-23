using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace in front of the <c>(</c> or the <c>[</c> that opens a list of a type, a declaration, or an
/// attribute (FMT-SPACE-043): an array rank specifier, a function pointer's calling-convention list, an indexer
/// declaration's parameter list, the size of a fixed-size buffer, an attribute's argument list, and a parameter list other
/// than a lambda's. The list the bracket opens decides, not the token in front of it. Which brackets open an array rank
/// specifier, an indexer's parameter list, or another parameter list is the decision of
/// <see cref="JoinedGapUtilities.GetGap"/>, which the line-break phase and the precheck read for the same gaps. That
/// statement also names the parameter list behind a lambda's explicit return type, whose gap
/// <see cref="LambdaReturnTypeSpacingRule"/> decides first
/// </summary>
internal sealed class OpeningBracketSpacingRule : ISpacingRule
{
    #region Methods

    /// <summary>
    /// Determines whether the token is a <c>(</c> or a <c>[</c> that opens one of the lists this rule decides
    /// </summary>
    /// <param name="left">The token in front of the gap</param>
    /// <param name="right">The token behind the gap</param>
    /// <returns><see langword="true"/> if the token behind the gap opens such a list; otherwise, <see langword="false"/></returns>
    private static bool OpensDecidedList(SyntaxToken left, SyntaxToken right)
    {
        if (right.IsKind(SyntaxKind.OpenParenToken) == false
            && right.IsKind(SyntaxKind.OpenBracketToken) == false)
        {
            return false;
        }

        return right.Parent is AttributeArgumentListSyntax
                            or FunctionPointerUnmanagedCallingConventionListSyntax
                            or BracketedArgumentListSyntax { Parent: VariableDeclaratorSyntax }
               || JoinedGapUtilities.GetGap(left, right) is JoinedGap.ArrayRankSpecifier
                                                         or JoinedGap.IndexerParameterList
                                                         or JoinedGap.ParameterListOpenParen;
    }

    #endregion // Methods

    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (OpensDecidedList(left, right))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}