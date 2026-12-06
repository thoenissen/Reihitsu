using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space between a keyword token and an identifier written with the verbatim prefix <c>@</c> directly behind it
/// (FMT-SPACE-031). The pair is decided by the kinds of its two tokens, not by a list of keywords: the left token is a
/// reserved keyword or a contextual keyword the parser gives its keyword kind, such as the <c>where</c> of a constraint
/// clause or the <c>var</c> of a <c>var</c> pattern, and the right token is a verbatim identifier token. A word that is an
/// identifier token in the tree, such as the <c>var</c> of a declaration, is no keyword token and is left to the other rules
/// </summary>
internal sealed class VerbatimIdentifierKeywordSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (SyntaxFacts.IsKeywordKind(left.Kind())
            && right.IsKind(SyntaxKind.IdentifierToken)
            && right.IsVerbatimIdentifier())
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}