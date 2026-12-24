using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes spacing between tokens that must stay adjacent, such as inside parentheses and brackets,
/// before commas and semicolons, around generic angle brackets and a function pointer's parameter-list angle brackets,
/// member-access symbols (the dot, including that of an explicit interface specifier, the conditional-access question mark
/// and the pointer arrow), nullable question marks, and tight unary operators. A comment behind an opening bracket or a
/// pointer arrow separates it from the next token already, so one space follows that comment unless the next token itself
/// takes no space in front of it (FMT-SPACE-045)
/// </summary>
internal sealed class NoSpaceSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (UnaryOperatorSpacingUtilities.WouldGlueIntoDifferentOperator(left, right))
        {
            return null;
        }

        if (TightTokenUtilities.JoinsTokenInFront(right))
        {
            return 0;
        }

        if (TightTokenUtilities.IsOpeningBracket(left)
            || TightTokenUtilities.IsPointerMemberAccessToken(left))
        {
            return left.TrailingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia) ? 1 : 0;
        }

        if (TightTokenUtilities.IsMemberAccessToken(left)
            || TightTokenUtilities.IsPrefixUnaryOperator(left))
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}