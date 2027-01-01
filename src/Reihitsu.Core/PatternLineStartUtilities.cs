using System;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of FMT-BREAK-022's case-label condition and of the pattern tokens FMT-BREAK-022 starts on a line of their
/// own, which no join behind <c>is</c>, <c>not</c>, or a pattern combinator undoes (FMT-BREAK-017, FMT-BREAK-041): the opening
/// brace of a property pattern without a type and the opening parenthesis of a parenthesized pattern, each spanning several
/// lines, not introduced by a <c>case</c> label, and not the first token of a slice pattern's pattern. The formatter's line-break
/// phase lays patterns out by it, and the RH5309 analyzer reads from it which combinator stands alone on its line rightly
/// (RH5309-003). Whether two tokens stand on different lines is the caller's to answer: the formatter reads it from the trivia
/// of a tree it is rewriting, the analyzer from the lines of the document
/// </summary>
public static class PatternLineStartUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a pattern is introduced by a <c>case</c> label (FMT-BREAK-022): the label's own pattern, or a pattern
    /// reached from it through the operands of <c>and</c>, <c>or</c>, and <c>not</c>. When the walk reaches a node without a
    /// parent, the formatting root, the fact the entry point captured from the document answers instead (FMT-PIPE-024)
    /// </summary>
    /// <param name="node">The pattern</param>
    /// <param name="isRootIntroducedByCaseLabel">Whether a <c>case</c> label introduces the node without a parent in its document</param>
    /// <returns><see langword="true"/> if the pattern is introduced by a case label; otherwise, <see langword="false"/></returns>
    public static bool IsIntroducedByCaseLabel(SyntaxNode node, bool isRootIntroducedByCaseLabel)
    {
        var current = node;

        while (current.Parent is BinaryPatternSyntax or UnaryPatternSyntax)
        {
            current = current.Parent;
        }

        return current.Parent is CasePatternSwitchLabelSyntax
               || (current.Parent == null && isRootIntroducedByCaseLabel);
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
    /// <param name="isRootIntroducedByCaseLabel">Whether a <c>case</c> label introduces the node without a parent in its document</param>
    /// <returns><see langword="true"/> if the pattern keeps its opening delimiter on its line; otherwise, <see langword="false"/></returns>
    public static bool KeepsOpeningDelimiterOnItsLine(SyntaxNode node, bool isRootIntroducedByCaseLabel)
    {
        return StartsSlicePattern(node)
               || IsIntroducedByCaseLabel(node, isRootIntroducedByCaseLabel);
    }

    /// <summary>
    /// Determines whether a token is the first token of a pattern that keeps its own line below the token in front of it
    /// (FMT-BREAK-022): the opening delimiter of a multi-line pattern (<see cref="GetPatternOfOwnLineDelimiter"/>), unless the
    /// pattern keeps it on its line (<see cref="KeepsOpeningDelimiterOnItsLine"/>)
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <param name="isRootIntroducedByCaseLabel">Whether a <c>case</c> label introduces, in its document, the node without a parent reached from the token</param>
    /// <param name="spansMultipleLines">Determines whether an opening and its closing delimiter stand on different lines</param>
    /// <returns><see langword="true"/> if the token keeps its own line; otherwise, <see langword="false"/></returns>
    public static bool StartsOwnLine(SyntaxToken token, bool isRootIntroducedByCaseLabel, Func<SyntaxToken, SyntaxToken, bool> spansMultipleLines)
    {
        return GetPatternOfOwnLineDelimiter(token, spansMultipleLines) is { } pattern
               && KeepsOpeningDelimiterOnItsLine(pattern, isRootIntroducedByCaseLabel) == false;
    }

    /// <summary>
    /// Determines whether the first token of a combinator's right pattern keeps its own line below the combinator: the answer of
    /// <see cref="StartsOwnLine"/> for that token, from the one fact about its chain on which it depends there, so a caller that
    /// looks at every combinator of a chain finds that fact once. A <c>case</c> label introduces such a pattern exactly when it
    /// introduces the chain, and a pattern behind a combinator never starts a slice's pattern
    /// </summary>
    /// <param name="token">The first token of the right pattern</param>
    /// <param name="isChainIntroducedByCaseLabel">Whether a <c>case</c> label introduces the chain (<see cref="IsIntroducedByCaseLabel"/>)</param>
    /// <param name="spansMultipleLines">Determines whether an opening and its closing delimiter stand on different lines</param>
    /// <returns><see langword="true"/> if the token keeps its own line; otherwise, <see langword="false"/></returns>
    public static bool StartsOwnLineBehindCombinator(SyntaxToken token,
                                                     bool isChainIntroducedByCaseLabel,
                                                     Func<SyntaxToken, SyntaxToken, bool> spansMultipleLines)
    {
        return isChainIntroducedByCaseLabel == false
               && GetPatternOfOwnLineDelimiter(token, spansMultipleLines) != null;
    }

    /// <summary>
    /// Gets the pattern a token opens when it is the opening brace of a multi-line property pattern without a type or the opening
    /// parenthesis of a multi-line parenthesized pattern
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="spansMultipleLines">Determines whether an opening and its closing delimiter stand on different lines</param>
    /// <returns>The pattern, or <see langword="null"/> when the token opens no such pattern</returns>
    private static PatternSyntax GetPatternOfOwnLineDelimiter(SyntaxToken token, Func<SyntaxToken, SyntaxToken, bool> spansMultipleLines)
    {
        return token.Parent switch
               {
                   PropertyPatternClauseSyntax
                   {
                       Parent: RecursivePatternSyntax
                       {
                           Type: null,
                           PositionalPatternClause: null
                       } pattern
                   } clause when token == clause.OpenBraceToken
                                 && spansMultipleLines(clause.OpenBraceToken, clause.CloseBraceToken) => pattern,
                   ParenthesizedPatternSyntax parenthesized when token == parenthesized.OpenParenToken
                                                                 && spansMultipleLines(parenthesized.OpenParenToken,
                                                                                       parenthesized.CloseParenToken) => parenthesized,
                   _ => null
               };
    }

    #endregion // Methods
}