using Microsoft.CodeAnalysis;

using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The shape of the precheck for a gap the line-break phase joins (FMT-UNSUP-017)
/// </summary>
internal sealed partial class PrecheckPhase
{
    #region Methods

    /// <summary>
    /// Finds the first comment, directive, or disabled text in a gap the line-break phase joins (FMT-UNSUP-017,
    /// <see cref="JoinedGapUtilities.GetGap"/>): in the trailing trivia of the token in front of the gap or in the leading
    /// trivia of the token behind it. In the gaps in front of a statement's <c>;</c>, of the <c>;</c> of an expression body, and of the
    /// <c>;</c> that ends a declaration or a directive only a comment counts: a directive or disabled text there is supported.
    /// The gap behind the <c>is</c> of a type test is FMT-UNSUP-011's and is not looked at here. Neither are the other gaps
    /// without a reason of FMT-UNSUP-017: those inside a <c>ref</c> or <c>scoped</c> type, those of a function-pointer type,
    /// those between the brackets of an array rank specifier that holds no size (FMT-BREAK-102), and those in front of the
    /// <c>into</c> of a query continuation (FMT-BREAK-105). The gap lies between two
    /// tokens, so a gap whose token in front lies outside the node is not looked at (FMT-UNSUP-003). The node's tokens are
    /// walked once in text order
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <returns>The first such trivia and its gap, or <see langword="null"/></returns>
    private static (SyntaxTrivia? Trivia, JoinedGap Gap) FindTriviaInJoinedGap(SyntaxNode node)
    {
        SyntaxToken previousToken = default;

        foreach (var token in node.DescendantTokens())
        {
            if (token.Span.IsEmpty)
            {
                continue;
            }

            if (previousToken != default)
            {
                var gap = JoinedGapUtilities.GetGap(previousToken, token);

                if (GetJoinedGapReason(gap) != null)
                {
                    var trivia = FindTriviaInJoinedGap(gap, previousToken, token);

                    if (trivia != null)
                    {
                        return (trivia, gap);
                    }
                }
            }

            previousToken = token;
        }

        return (null, JoinedGap.None);
    }

    /// <summary>
    /// Finds the first trivia that refuses a joined gap (FMT-UNSUP-017): in the trailing trivia of the token in front of the gap,
    /// or in the leading trivia of the token behind it, a comment, a directive, or disabled text, and in front of a statement's
    /// <c>;</c>, of the <c>;</c> of an expression body, or of the <c>;</c> that ends a declaration or a directive a comment only
    /// </summary>
    /// <param name="gap">The gap</param>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token behind the gap</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInJoinedGap(JoinedGap gap, SyntaxToken previousToken, SyntaxToken token)
    {
        return gap is JoinedGap.StatementSemicolon or JoinedGap.ExpressionBodySemicolon or JoinedGap.DeclarationSemicolon
                   ? FindFirstComment(previousToken.TrailingTrivia) ?? FindFirstComment(token.LeadingTrivia)
                   : FindFirstUnsupportedOperatorTrivia(previousToken.TrailingTrivia) ?? FindFirstUnsupportedOperatorTrivia(token.LeadingTrivia);
    }

    /// <summary>
    /// Gets the reason the precheck gives for a trivia in a joined gap that may also be one inside a declaration's type: in
    /// front of a nullable type's <c>?</c>, a pointer type's <c>*</c>, or a type argument list's <c>&lt;</c>, the reason of the
    /// declaration's type goes first (FMT-UNSUP-024); in every other gap, the reason of the gap does (FMT-UNSUP-017)
    /// </summary>
    /// <param name="gap">The gap</param>
    /// <param name="isInsideDeclarationType">Whether FMT-UNSUP-024 refuses the same trivia</param>
    /// <returns>The reason, or <see langword="null"/> for a gap FMT-UNSUP-017 does not refuse</returns>
    private static string GetJoinedGapReason(JoinedGap gap, bool isInsideDeclarationType)
    {
        return isInsideDeclarationType
               && gap is JoinedGap.NullableType or JoinedGap.PointerType or JoinedGap.TypeArgumentList
                   ? DeclarationTypeCommentReason
                   : GetJoinedGapReason(gap);
    }

    /// <summary>
    /// Gets the reason the precheck gives for a joined gap (FMT-UNSUP-017). The gaps inside a <c>ref</c> or <c>scoped</c> type
    /// have none: they are refused as the inside of a declaration's type (FMT-UNSUP-024). Neither have the gaps of a
    /// function-pointer type and between the brackets of an array rank specifier that holds no size (FMT-BREAK-102): they are
    /// refused only by a requirement about the code around them, as inside a declaration's type (FMT-UNSUP-024) or a variable
    /// declaration (FMT-UNSUP-004). Neither has the gap in front of the <c>into</c> of a query continuation (FMT-BREAK-105), which is
    /// supported with such a trivia
    /// </summary>
    /// <param name="gap">The gap</param>
    /// <returns>The reason, or <see langword="null"/> for a gap FMT-UNSUP-017 does not refuse</returns>
    private static string GetJoinedGapReason(JoinedGap gap)
    {
        return gap switch
               {
                   JoinedGap.KeywordOperand => KeywordOperandCommentReason,
                   JoinedGap.IsPattern => IsPatternCommentReason,
                   JoinedGap.PatternCombinator => PatternCombinatorCommentReason,
                   JoinedGap.SwitchArmWhen => SwitchArmWhenCommentReason,
                   JoinedGap.SwitchArmArrow => SwitchArmArrowCommentReason,
                   JoinedGap.BaseList => BaseListCommentReason,
                   JoinedGap.Modifier or JoinedGap.ParameterModifier => ModifierCommentReason,
                   JoinedGap.CatchFilter => CatchFilterCommentReason,
                   JoinedGap.ForHeader => ForHeaderCommentReason,
                   JoinedGap.ForEachExpression => ForEachExpressionCommentReason,
                   JoinedGap.Cast => CastCommentReason,
                   JoinedGap.LambdaArrow => LambdaArrowCommentReason,
                   JoinedGap.LambdaParameterList => LambdaParameterListCommentReason,
                   JoinedGap.With => WithCommentReason,
                   JoinedGap.AnonymousMemberEquals => AnonymousMemberEqualsCommentReason,
                   JoinedGap.LetClauseEquals => LetClauseEqualsCommentReason,
                   JoinedGap.ForEachIn => ForEachInCommentReason,
                   JoinedGap.StackallocOperand => StackallocCommentReason,
                   JoinedGap.QueryKeyword => QueryKeywordCommentReason,
                   JoinedGap.RelationalPattern => RelationalPatternCommentReason,
                   JoinedGap.PrefixOperator => PrefixOperatorCommentReason,
                   JoinedGap.PostfixOperator => PostfixOperatorCommentReason,
                   JoinedGap.StatementSemicolon => StatementSemicolonCommentReason,
                   JoinedGap.ExpressionBodySemicolon => ExpressionBodySemicolonCommentReason,
                   JoinedGap.DeclarationSemicolon => DeclarationSemicolonCommentReason,
                   JoinedGap.StatementHeadKeyword => StatementHeadKeywordCommentReason,
                   JoinedGap.GotoTarget => GotoTargetCommentReason,
                   JoinedGap.DirectiveHeadKeyword => DirectiveHeadKeywordCommentReason,
                   JoinedGap.DirectiveName => DirectiveNameCommentReason,
                   JoinedGap.RangeOperator => RangeOperatorCommentReason,
                   JoinedGap.SpreadOrSlice => SpreadOrSliceCommentReason,
                   JoinedGap.NameSeparator => NameSeparatorCommentReason,
                   JoinedGap.ArrayRankSpecifier => ArrayRankSpecifierCommentReason,
                   JoinedGap.NullableType => NullableTypeCommentReason,
                   JoinedGap.PointerType => PointerTypeCommentReason,
                   JoinedGap.TypeArgumentList => TypeArgumentListCommentReason,
                   JoinedGap.DeclarationTypeName => DeclarationTypeNameCommentReason,
                   JoinedGap.DeclarationHeadKeyword => DeclarationHeadKeywordCommentReason,
                   JoinedGap.TypeDeclarationKeyword => TypeDeclarationKeywordCommentReason,
                   JoinedGap.NamespaceKeyword => NamespaceKeywordCommentReason,
                   JoinedGap.UsingDeclarationKeyword => UsingDeclarationKeywordCommentReason,
                   JoinedGap.PatternDesignation => PatternDesignationCommentReason,
                   JoinedGap.IndexerParameterList => IndexerParameterListCommentReason,
                   JoinedGap.ParameterListOpenParen => ParameterListOpenParenCommentReason,
                   _ => null
               };
    }

    #endregion // Methods
}