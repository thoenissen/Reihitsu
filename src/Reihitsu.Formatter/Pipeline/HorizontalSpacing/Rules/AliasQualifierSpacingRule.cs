using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace on both sides of the <c>::</c> of an alias-qualified name, whichever alias stands in front of it
/// (FMT-SPACE-036)
/// </summary>
internal sealed class AliasQualifierSpacingRule : ISpacingRule
{
    #region Methods

    /// <summary>
    /// Determines whether the token is the <c>::</c> of an alias-qualified name
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token is an alias qualifier; otherwise, <see langword="false"/></returns>
    private static bool IsAliasQualifier(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.ColonColonToken)
               && token.Parent is AliasQualifiedNameSyntax;
    }

    #endregion // Methods

    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (IsAliasQualifier(left)
            || IsAliasQualifier(right))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}