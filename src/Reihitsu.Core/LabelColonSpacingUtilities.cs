using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// Shared label-colon spacing policy used by the analyzer and the formatter: which gap behind the colon of a label stands
/// in front of the statement the label belongs to, so the formatter puts one space there and the semicolon analyzer does
/// not report that space in front of an empty statement
/// </summary>
public static class LabelColonSpacingUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the gap between <paramref name="left"/> and <paramref name="right"/> lies between the colon of a
    /// label and the first token of the statement behind it: the statement a labeled statement labels, or the first statement
    /// of a switch section behind the section's last label — a <c>case</c> label, a pattern <c>case</c> label, or a
    /// <c>default</c> label. A colon that ends no label, and the colon of a switch label followed by the next label, are not
    /// such a colon
    /// </summary>
    /// <param name="left">The token in front of the gap</param>
    /// <param name="right">The token behind the gap</param>
    /// <returns><see langword="true"/> if the gap lies behind a label's colon in front of its statement; otherwise, <see langword="false"/></returns>
    public static bool IsGapBehindLabelColon(SyntaxToken left, SyntaxToken right)
    {
        if (left.IsKind(SyntaxKind.ColonToken) == false)
        {
            return false;
        }

        switch (left.Parent)
        {
            case LabeledStatementSyntax labeledStatement:
                {
                    return left == labeledStatement.ColonToken
                           && right == labeledStatement.Statement.GetFirstToken();
                }

            case SwitchLabelSyntax switchLabel:
                {
                    return left == switchLabel.ColonToken
                           && switchLabel.Parent is SwitchSectionSyntax { Statements.Count: > 0 } switchSection
                           && right == switchSection.Statements[0].GetFirstToken();
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Determines whether the semicolon ends an empty statement that stands directly behind a label's colon
    /// (<see cref="IsGapBehindLabelColon"/>), as in <c>case 1: ;</c> or <c>L: ;</c>
    /// </summary>
    /// <param name="semicolonToken">The semicolon token to inspect</param>
    /// <returns><see langword="true"/> if the semicolon ends an empty statement behind a label's colon; otherwise, <see langword="false"/></returns>
    public static bool IsEmptyStatementBehindLabelColon(SyntaxToken semicolonToken)
    {
        return semicolonToken.IsKind(SyntaxKind.SemicolonToken)
               && semicolonToken.Parent is EmptyStatementSyntax
               && IsGapBehindLabelColon(SyntaxTokenNavigationUtilities.GetPreviousToken(semicolonToken), semicolonToken);
    }

    #endregion // Methods
}