using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Extensions;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// The one statement of FMT-BREAK-022's case-label condition and of the pattern tokens FMT-BREAK-022 starts on a line of their
/// own, which no join behind <c>is</c>, <c>not</c>, or a pattern combinator undoes (FMT-BREAK-017, FMT-BREAK-041): the opening
/// brace of a property pattern without a type and the opening parenthesis of a parenthesized pattern, each spanning several
/// lines, not introduced by a <c>case</c> label, and not the first token of a slice pattern's pattern
/// </summary>
internal static class PatternLineStartUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a pattern is introduced by a <c>case</c> label (FMT-BREAK-022): the label's own pattern, or a pattern
    /// reached from it through the operands of <c>and</c>, <c>or</c>, and <c>not</c>. When the walk reaches a node without a
    /// parent, the formatting root, the facts the entry point captured from the document answer instead (FMT-PIPE-024)
    /// </summary>
    /// <param name="node">The pattern</param>
    /// <param name="rootConstruct">The facts about the construct the node without a parent stands in</param>
    /// <returns><see langword="true"/> if the pattern is introduced by a case label; otherwise, <see langword="false"/></returns>
    public static bool IsIntroducedByCaseLabel(SyntaxNode node, RootConstructs rootConstruct)
    {
        var current = node;

        while (current.Parent is BinaryPatternSyntax or UnaryPatternSyntax)
        {
            current = current.Parent;
        }

        return current.Parent is CasePatternSwitchLabelSyntax
               || rootConstruct.IsRootIn(current, RootConstructs.CaseLabelPattern);
    }

    /// <summary>
    /// Determines whether a pattern's first token is the first token of a slice pattern's pattern, which joins the slice's
    /// <c>..</c> (FMT-BREAK-022, FMT-BREAK-072): the slice's pattern itself, or a pattern reached from it through the left
    /// operands of <c>and</c> and <c>or</c> only. A <c>not</c>, the right operand of <c>and</c> or <c>or</c>, a parenthesized
    /// pattern, or a subpattern between the pattern and the slice puts its first token out of reach
    /// </summary>
    /// <param name="node">The pattern</param>
    /// <returns><see langword="true"/> if the pattern starts the slice's pattern; otherwise, <see langword="false"/></returns>
    public static bool StartsSlicePattern(SyntaxNode node)
    {
        var current = node;

        while (current.Parent is BinaryPatternSyntax binaryPattern
               && binaryPattern.Left == current)
        {
            current = binaryPattern;
        }

        return current.Parent is SlicePatternSyntax;
    }

    /// <summary>
    /// Determines whether a pattern keeps the opening brace or parenthesis it would start on a line of its own on the line it
    /// is written on (FMT-BREAK-022): a pattern a <c>case</c> label introduces (<see cref="IsIntroducedByCaseLabel"/>), and a
    /// pattern whose first token is the first token of a slice's pattern, which joins the slice's <c>..</c>
    /// (<see cref="StartsSlicePattern"/>, FMT-BREAK-072)
    /// </summary>
    /// <param name="node">The pattern</param>
    /// <param name="rootConstruct">The facts about the construct the node without a parent stands in</param>
    /// <returns><see langword="true"/> if the pattern keeps its opening delimiter on its line; otherwise, <see langword="false"/></returns>
    public static bool KeepsOpeningDelimiterOnItsLine(SyntaxNode node, RootConstructs rootConstruct)
    {
        return StartsSlicePattern(node)
               || IsIntroducedByCaseLabel(node, rootConstruct);
    }

    /// <summary>
    /// Determines whether a token is the first token of a pattern that keeps its own line below the token in front of it
    /// (FMT-BREAK-022): the opening brace of a multi-line property pattern without a type or the opening parenthesis of a
    /// multi-line parenthesized pattern, unless the pattern keeps it on its line (<see cref="KeepsOpeningDelimiterOnItsLine"/>)
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <param name="rootConstruct">The facts about the construct the node without a parent, reached from the token, stands in</param>
    /// <returns><see langword="true"/> if the token keeps its own line; otherwise, <see langword="false"/></returns>
    public static bool StartsOwnLine(SyntaxToken token, RootConstructs rootConstruct)
    {
        return token.Kind() switch
               {
                   SyntaxKind.OpenBraceToken => token.Parent is PropertyPatternClauseSyntax
                                                             {
                                                                 Parent: RecursivePatternSyntax
                                                                 {
                                                                     Type: null,
                                                                     PositionalPatternClause: null
                                                                 } pattern
                                                             } clause
                                                && LineBreakTriviaUtilities.SpansMultipleLines(clause.OpenBraceToken, clause.CloseBraceToken)
                                                && KeepsOpeningDelimiterOnItsLine(pattern, rootConstruct) == false,
                   SyntaxKind.OpenParenToken => token.Parent is ParenthesizedPatternSyntax parenthesized
                                                && LineBreakTriviaUtilities.SpansMultipleLines(parenthesized.OpenParenToken,
                                                                                               parenthesized.CloseParenToken)
                                                && KeepsOpeningDelimiterOnItsLine(parenthesized, rootConstruct) == false,
                   _ => false
               };
    }

    #endregion // Methods
}