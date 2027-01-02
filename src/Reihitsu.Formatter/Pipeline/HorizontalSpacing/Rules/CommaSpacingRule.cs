using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Requires exactly one space after a comma, except inside a rank-only array specifier such as
/// <c>int[,]</c>, an unbound generic type such as <c>Dictionary&lt;,&gt;</c>, or an interpolated-string
/// alignment component such as <c>$"{value,-10}"</c>, where the commas stay compact. A comment behind such a comma breaks
/// the compact form up, so the comma is spaced like any other (FMT-SPACE-008)
/// </summary>
internal sealed class CommaSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.CommaToken))
        {
            return left.TrailingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia)
                   || right.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia)
                       ? 1
                       : CommaSpacingUtilities.GetDesiredSpacesAfter(left);
        }

        return null;
    }

    #endregion // ISpacingRule
}