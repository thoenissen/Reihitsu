using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Joins the token behind a gap onto the line of the token in front of it, removing the line breaks and blank lines of the
/// gap, for the gaps behind a keyword, <c>is</c>, <c>not</c>, a modifier, a cast, a loop header, or a lambda's <c>=&gt;</c>, and in
/// front of an arm's <c>when</c> or <c>=&gt;</c>, a base list, a filter, a lambda's <c>=&gt;</c>, a <c>foreach</c> statement's
/// <c>in</c>, or <c>with</c> (FMT-BREAK-041), next to a query clause's keyword (FMT-BREAK-048), in front of the <c>into</c> of a
/// query continuation outside an interpolated string (FMT-BREAK-105, FMT-BREAK-106), behind a relational pattern's
/// operator (FMT-BREAK-049) or a prefix operator (FMT-BREAK-050), in front of a statement's <c>;</c> (FMT-BREAK-051), next to
/// a name's <c>.</c> or <c>::</c> (FMT-BREAK-052), in front of a postfix <c>++</c> or <c>--</c> (FMT-BREAK-053) and of an
/// array rank specifier (FMT-BREAK-054), between a declaration's type and the name it declares (FMT-BREAK-056), and behind the
/// <c>delegate</c>, <c>event</c>, <c>implicit</c>, <c>explicit</c>, <c>operator</c>, or <c>checked</c> keyword of a declaration
/// head (FMT-BREAK-057), behind the keyword of a type declaration, a namespace, a using declaration, or a <c>ref</c> or
/// <c>scoped</c> type (FMT-BREAK-066), in front of the designation of a recursive or list pattern (FMT-BREAK-067), inside
/// an attribute list behind its <c>[</c>, around its target's colon, and in front of its <c>]</c> (FMT-BREAK-068), between the
/// keywords of a <c>yield</c>'s, a <c>goto</c>'s, or a directive's head and behind such a head (FMT-BREAK-070), next to a range's
/// <c>..</c> (FMT-BREAK-071), behind a spread's or a slice's <c>..</c> (FMT-BREAK-072), and in front of a nullable type's
/// <c>?</c>, a pointer type's <c>*</c>, and a type argument list's <c>&lt;</c> (FMT-BREAK-076), and inside a function-pointer type
/// and between the brackets of an array rank specifier that holds no size (FMT-BREAK-102), wherever the gap stands
/// </summary>
/// <remarks>
/// <para>
/// <see cref="JoinedGapUtilities.GetGap"/> states the gaps; this rewriter joins those of FMT-BREAK-041, FMT-BREAK-048 to
/// FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-066, FMT-BREAK-067, FMT-BREAK-070 to FMT-BREAK-072,
/// FMT-BREAK-076, FMT-BREAK-102, and FMT-BREAK-105 and is their one owner, also inside a list element, where <see cref="ListElementInteriorJoinRewriter"/> leaves
/// them to it, and inside a constraint, where <see cref="GenericConstraintLineBreakRewriter"/> does. The gap behind a pattern
/// combinator <c>and</c> or <c>or</c> is the pattern chain's (FMT-BREAK-017), the gaps around the <c>=</c> of an anonymous-object
/// member and of a <c>let</c> clause are the assignment rewriter's (FMT-BREAK-016), the gap in front of the base list of a type
/// with a primary constructor is <see cref="PrimaryConstructorBaseListRewriter"/>'s (FMT-BREAK-087), and the gaps behind the modifiers of a
/// parameter are the list-element join's (FMT-BREAK-015). The gap in front of the <c>;</c> of an expression body and of a
/// declaration or a directive is joined by <see cref="DeclarationSemicolonLineBreakRewriter"/> (FMT-BREAK-009). The pattern
/// behind <c>is</c> or <c>not</c>, and the pattern behind a slice's <c>..</c>, keeps its own line where FMT-BREAK-022 starts
/// its first token on a line of its own (<see cref="PatternLineStartUtilities.StartsOwnLine"/>); the initializer rewriter reads
/// the same predicate, so a brace or parenthesis it keeps on the <c>..</c> line is the one joined here (FMT-BREAK-072).
/// </para>
/// <para>
/// It runs after the initializer rewriter, so a collection expression, a list, property, positional, or parenthesized
/// pattern, or an initializer that was written over several lines is decided as written, a line break in a gap this rewriter
/// joins included (FMT-BREAK-022, FMT-BREAK-056), and before the list, property-layout, binary-operator, and chain rewriters
/// and the conditional rewriter's second run, so they decide on the joined lines. No gap it joins holds a comment, a
/// directive, or disabled text, except the gap in front of a statement's <c>;</c> and the gaps of FMT-BREAK-102 and
/// FMT-BREAK-105: the precheck refuses an input that holds
/// one in the other gaps (FMT-UNSUP-011, FMT-UNSUP-017, FMT-UNSUP-024); in front of a statement's <c>;</c> it refuses only a
/// comment, so that join is refused across a directive or disabled text (FMT-BREAK-001, FMT-BREAK-051), and the <c>;</c>
/// keeps its line below it. <see cref="Precheck.PrecheckPhase.GetJoinedGapReason(JoinedGap)"/> states the refusal of such trivia
/// in the gaps of FMT-BREAK-102; a join there is refused across it, and the calling conventions of a function-pointer type that
/// hold it keep all their line breaks. In front of the <c>into</c> of a query continuation the precheck refuses none of it, and the
/// join is refused across it (FMT-BREAK-001, FMT-BREAK-105). The gaps inside an attribute list are no gaps of <see cref="JoinedGapUtilities.GetGap"/>, so the
/// precheck refuses no trivia there, and a join there is refused across a comment, a directive, or disabled text
/// (FMT-BREAK-001, FMT-BREAK-068). A gap is joined only when the root holds both of its tokens. A join writes the minimal separator
/// (<see cref="LineBreakTriviaUtilities.CreateJoinSeparator"/>). A gap whose token in front lies outside the root is not
/// joined.
/// </para>
/// </remarks>
internal sealed class ContinuationJoinRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public ContinuationJoinRewriter(FormattingContext context,
                                    CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a gap lies inside an attribute list in one of the gaps FMT-BREAK-068 joins: between the list's
    /// <c>[</c> and the token behind it, between the target name and its colon, between the colon and the first attribute,
    /// or in front of the list's <c>]</c>. A gap between two attributes or inside an attribute is none of them. The gap is
    /// joined only when no comment, directive, or disabled text lies in it (FMT-BREAK-001)
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if the gap is joined; otherwise, <see langword="false"/></returns>
    private static bool IsJoinedAttributeListGap(SyntaxToken previousToken, SyntaxToken token)
    {
        var isAttributeListGap = (previousToken.IsKind(SyntaxKind.OpenBracketToken) && previousToken.Parent is AttributeListSyntax)
                                 || (token.IsKind(SyntaxKind.CloseBracketToken) && token.Parent is AttributeListSyntax)
                                 || (token.IsKind(SyntaxKind.ColonToken) && token.Parent is AttributeTargetSpecifierSyntax)
                                 || (previousToken.IsKind(SyntaxKind.ColonToken) && previousToken.Parent is AttributeTargetSpecifierSyntax);

        return isAttributeListGap
               && LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false;
    }

    /// <summary>
    /// Determines whether a token stands between the brackets of a function-pointer type's calling conventions, or closes them,
    /// and these brackets hold a comment, a directive, or disabled text. Such a list is left as written (FMT-BREAK-102)
    /// </summary>
    /// <param name="token">The token behind the gap, which belongs to a function-pointer type</param>
    /// <returns><see langword="true"/> if the gap in front of the token belongs to such a list; otherwise, <see langword="false"/></returns>
    private static bool IsInCallingConventionsWithTrivia(SyntaxToken token)
    {
        var list = token.Parent as FunctionPointerUnmanagedCallingConventionListSyntax
                       ?? token.Parent?.Parent as FunctionPointerUnmanagedCallingConventionListSyntax;

        return list != null
               && token != list.OpenBracketToken
               && SyntaxNodeUtilities.InteriorContainsCommentOrDirective(list);
    }

    /// <summary>
    /// Determines whether the token behind a gap is a pattern's first token that keeps its own line (FMT-BREAK-022)
    /// </summary>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if the token keeps its own line; otherwise, <see langword="false"/></returns>
    private bool StartsOwnLine(SyntaxToken token)
    {
        return PatternLineStartUtilities.StartsOwnLine(token,
                                                       _context.RootConstruct.HasFlag(RootConstructs.CaseLabelPattern),
                                                       LineBreakTriviaUtilities.SpansMultipleLines);
    }

    /// <summary>
    /// Determines whether a gap is one this rewriter joins (FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056,
    /// FMT-BREAK-057, FMT-BREAK-066, FMT-BREAK-067, FMT-BREAK-070 to FMT-BREAK-072, FMT-BREAK-076, FMT-BREAK-102,
    /// FMT-BREAK-105). The token behind the gap belongs to the
    /// node this rewriter visits, whose parents are intact, so FMT-BREAK-022's case-label condition is read from them and, at
    /// the formatting root, from the root's facts; the same predicate decides whether the first token of a slice's pattern
    /// joins the slice's <c>..</c>, which it does wherever FMT-BREAK-022 reaches it (FMT-BREAK-072). The gap in front of a
    /// statement's <c>;</c> is not joined across a directive or disabled text, which the precheck leaves supported there
    /// (FMT-BREAK-051), and neither are the gaps of FMT-BREAK-102, nor any gap between the brackets of calling conventions that hold
    /// a comment, a directive, or disabled text. Neither is the gap in front of a query continuation's <c>into</c> joined across them,
    /// nor in an interpolated string (FMT-BREAK-106). The gap in front of a base list behind a primary constructor is not joined here: it is
    /// <see cref="PrimaryConstructorBaseListRewriter"/>'s (FMT-BREAK-087). The gaps in front of a parameter list's opening delimiter are joined by the parameter-list layout
    /// (FMT-BREAK-011, FMT-BREAK-045), not here
    /// </summary>
    /// <param name="gap">The gap</param>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if the gap is joined; otherwise, <see langword="false"/></returns>
    private bool IsJoinedGap(JoinedGap gap, SyntaxToken previousToken, SyntaxToken token)
    {
        return gap switch
               {
                   JoinedGap.IsPattern => StartsOwnLine(token) == false,
                   JoinedGap.PatternCombinator => previousToken.IsKind(SyntaxKind.NotKeyword)
                                                  && StartsOwnLine(token) == false,
                   JoinedGap.BaseList => PrimaryConstructorBaseListRewriter.PlacesBaseListOf(token.Parent?.Parent) == false,
                   JoinedGap.KeywordOperand
                   or JoinedGap.TypeTest
                   or JoinedGap.SwitchArmWhen
                   or JoinedGap.SwitchArmArrow
                   or JoinedGap.Modifier
                   or JoinedGap.CatchFilter
                   or JoinedGap.ForHeader
                   or JoinedGap.ForEachExpression
                   or JoinedGap.Cast
                   or JoinedGap.LambdaArrow
                   or JoinedGap.LambdaParameterList
                   or JoinedGap.With
                   or JoinedGap.StackallocOperand
                   or JoinedGap.ForEachIn
                   or JoinedGap.QueryKeyword
                   or JoinedGap.RelationalPattern
                   or JoinedGap.PrefixOperator
                   or JoinedGap.NameSeparator
                   or JoinedGap.PostfixOperator
                   or JoinedGap.ArrayRankSpecifier
                   or JoinedGap.NullableType
                   or JoinedGap.PointerType
                   or JoinedGap.TypeArgumentList
                   or JoinedGap.DeclarationTypeName
                   or JoinedGap.DeclarationHeadKeyword
                   or JoinedGap.TypeDeclarationKeyword
                   or JoinedGap.NamespaceKeyword
                   or JoinedGap.UsingDeclarationKeyword
                   or JoinedGap.RefTypeKeyword
                   or JoinedGap.PatternDesignation
                   or JoinedGap.StatementHeadKeyword
                   or JoinedGap.GotoTarget
                   or JoinedGap.DirectiveHeadKeyword
                   or JoinedGap.DirectiveName
                   or JoinedGap.RangeOperator => true,
                   JoinedGap.SpreadOrSlice => StartsOwnLine(token) == false,
                   JoinedGap.QueryContinuation => LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false
                                                  && QueryClauseLineBreakRewriter.LiesInInterpolatedString(token.Parent,
                                                                                                           _context.RootConstruct) == false,
                   JoinedGap.StatementSemicolon
                   or JoinedGap.ArrayBrackets => LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false,
                   JoinedGap.FunctionPointerType => LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false
                                                    && IsInCallingConventionsWithTrivia(token) == false,
                   _ => false
               };
    }

    /// <summary>
    /// Selects the gaps that are joined, in text order: a line break separates the two tokens, the token in front lies inside
    /// the root, and the gap is one of FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-066,
    /// FMT-BREAK-067, FMT-BREAK-068, FMT-BREAK-070 to FMT-BREAK-072, FMT-BREAK-076, FMT-BREAK-102, or
    /// FMT-BREAK-105
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The gaps to join, each given by the token in front of it and the token behind it</returns>
    private IEnumerable<(SyntaxToken PreviousToken, SyntaxToken Token)> SelectJoinableGaps(SyntaxNode root)
    {
        SyntaxToken previousToken = default;

        foreach (var token in root.DescendantTokens())
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (token.Span.IsEmpty)
            {
                continue;
            }

            if (previousToken != default
                && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
                && (IsJoinedGap(JoinedGapUtilities.GetGap(previousToken, token), previousToken, token)
                    || IsJoinedAttributeListGap(previousToken, token)))
            {
                yield return (previousToken, token);
            }

            previousToken = token;
        }
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return node == null
                   ? null
                   : LineBreakTriviaUtilities.JoinGaps(node, SelectJoinableGaps(node));
    }

    #endregion // CSharpSyntaxVisitor
}