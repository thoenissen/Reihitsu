using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Joins the token behind a gap onto the line of the token in front of it, removing the line breaks and blank lines of the
/// gap, for the gaps behind a keyword, <c>is</c>, <c>not</c>, a modifier, a cast, a loop header, or a lambda's <c>=&gt;</c>, and in
/// front of an arm's <c>when</c> or <c>=&gt;</c>, a base list, a filter, a lambda's <c>=&gt;</c>, a <c>foreach</c> statement's
/// <c>in</c>, or <c>with</c> (FMT-BREAK-041), next to a query clause's keyword (FMT-BREAK-048), behind a relational pattern's
/// operator (FMT-BREAK-049) or a prefix operator (FMT-BREAK-050), in front of a statement's <c>;</c> (FMT-BREAK-051), next to
/// a name's <c>.</c> or <c>::</c> (FMT-BREAK-052), in front of a postfix <c>++</c> or <c>--</c> (FMT-BREAK-053) and of an
/// array rank specifier (FMT-BREAK-054), between a declaration's type and the name it declares (FMT-BREAK-056), and behind the
/// <c>delegate</c>, <c>event</c>, <c>implicit</c>, <c>explicit</c>, <c>operator</c>, or <c>checked</c> keyword of a declaration
/// head (FMT-BREAK-057), wherever the gap stands
/// </summary>
/// <remarks>
/// <para>
/// <see cref="JoinedGapUtilities.GetGap"/> states the gaps; this rewriter joins those of FMT-BREAK-041, FMT-BREAK-048 to
/// FMT-BREAK-054, FMT-BREAK-056, and FMT-BREAK-057 and is their one owner, also inside a list element, where <see cref="ListElementInteriorJoinRewriter"/> leaves
/// them to it, and inside a constraint, where <see cref="GenericConstraintLineBreakRewriter"/> leaves a name's gaps to it. The
/// gap behind a pattern combinator <c>and</c> or <c>or</c> is the pattern chain's (FMT-BREAK-017), the gaps around the <c>=</c> of
/// an anonymous-object member and of a <c>let</c> clause are the assignment rewriter's (FMT-BREAK-016), and the gaps behind the
/// modifiers of a parameter are the list-element join's (FMT-BREAK-015). The gap in front of the <c>;</c> of an expression body
/// is refused by the precheck for a comment and joined by no requirement. The pattern behind <c>is</c> or <c>not</c> keeps its
/// own line where FMT-BREAK-022 starts its first token on a line of its own
/// (<see cref="PatternLineStartUtilities.StartsOwnLine"/>).
/// </para>
/// <para>
/// The phase runs it twice. The first run joins only the gaps of a declaration's head (FMT-BREAK-056, FMT-BREAK-057), before
/// every other rewriter of the phase, so the constructs around a joined head — a pattern chain that holds a declaration
/// pattern, a property's accessor list — are laid out as when the head is written on one line. A head's gap inside a construct
/// FMT-BREAK-022 judges on the lines it is written on — a collection expression, a list, property, positional, or
/// parenthesized pattern, a complex element initializer — is left to the second run, because a line break the join removes
/// there still counts for that construct (FMT-BREAK-022, FMT-BREAK-056). The second run joins every other gap; it
/// runs after the initializer rewriter, so a collection expression or an initializer that was written over several lines is
/// decided as written, and before the list, binary-operator, and chain rewriters and the conditional rewriter's second run, so they decide on the joined
/// lines. No gap it joins holds a comment, a directive, or disabled text, except the gap in front of a statement's <c>;</c>
/// and the gaps of a declaration's head: the precheck refuses an input that holds one in the other gaps (FMT-UNSUP-011,
/// FMT-UNSUP-017); in front of a statement's <c>;</c> it refuses only a comment, and in the gaps of a declaration's head
/// nothing but what FMT-UNSUP-004 and FMT-UNSUP-010 refuse inside a variable declaration, so these joins are refused across
/// whatever trivia stays (FMT-BREAK-001, FMT-BREAK-051, FMT-BREAK-056, FMT-BREAK-057), and the token behind the gap keeps
/// its line below it. A join writes the minimal separator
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
    /// Whether this run joins the gaps of a declaration's head (FMT-BREAK-056, FMT-BREAK-057) outside a construct
    /// FMT-BREAK-022 judges as written, instead of every other gap
    /// </summary>
    private readonly bool _joinsDeclarationHeads;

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
    /// <param name="joinsDeclarationHeads">Whether this run joins the gaps of a declaration's head (FMT-BREAK-056, FMT-BREAK-057) outside a construct FMT-BREAK-022 judges as written, instead of every other gap</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public ContinuationJoinRewriter(FormattingContext context,
                                    bool joinsDeclarationHeads,
                                    CancellationToken cancellationToken)
    {
        _context = context;
        _joinsDeclarationHeads = joinsDeclarationHeads;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a token stands inside a construct that FMT-BREAK-022 judges on the lines it is written on
    /// (<see cref="LineBreakInitializerRewriter.IsJudgedAsWritten"/>), within the statement it belongs to. A statement inside
    /// such a construct stands in the block of a lambda or an anonymous method, which already makes the construct span several
    /// lines, so the walk stops at the first statement
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token stands inside such a construct; otherwise, <see langword="false"/></returns>
    private static bool StandsInConstructJudgedAsWritten(SyntaxToken token)
    {
        for (var node = token.Parent; node != null && node is not StatementSyntax; node = node.Parent)
        {
            if (LineBreakInitializerRewriter.IsJudgedAsWritten(node))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a gap is one this rewriter joins (FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056,
    /// FMT-BREAK-057). The token behind the gap belongs to the node this rewriter visits, whose parents are intact, so
    /// FMT-BREAK-022's case-label condition is read from them and, at the formatting root, from the root's facts. The gap in
    /// front of a statement's <c>;</c> is not joined across a directive or disabled text, which the precheck leaves supported
    /// there (FMT-BREAK-051), and the gaps of a declaration's head are not joined across a comment, a directive, or disabled
    /// text, which the precheck leaves supported there (FMT-BREAK-056, FMT-BREAK-057). A run joins only the gaps of a
    /// declaration's head outside a construct FMT-BREAK-022 judges as written (<see cref="StandsInConstructJudgedAsWritten"/>),
    /// or only the other gaps, those of a declaration's head inside such a construct included (<see cref="_joinsDeclarationHeads"/>)
    /// </summary>
    /// <param name="gap">The gap</param>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token behind the gap</param>
    /// <returns><see langword="true"/> if the gap is joined; otherwise, <see langword="false"/></returns>
    private bool IsJoinedGap(JoinedGap gap, SyntaxToken previousToken, SyntaxToken token)
    {
        var isEarlyHeadGap = gap is JoinedGap.DeclarationTypeName or JoinedGap.DeclarationHeadKeyword
                             && StandsInConstructJudgedAsWritten(token) == false;

        if (isEarlyHeadGap != _joinsDeclarationHeads)
        {
            return false;
        }

        return gap switch
               {
                   JoinedGap.IsPattern => PatternLineStartUtilities.StartsOwnLine(token, _context.RootConstruct) == false,
                   JoinedGap.PatternCombinator => previousToken.IsKind(SyntaxKind.NotKeyword)
                                                  && PatternLineStartUtilities.StartsOwnLine(token, _context.RootConstruct) == false,
                   JoinedGap.KeywordOperand
                   or JoinedGap.TypeTest
                   or JoinedGap.SwitchArmWhen
                   or JoinedGap.SwitchArmArrow
                   or JoinedGap.BaseList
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
                   or JoinedGap.ArrayRankSpecifier => true,
                   JoinedGap.StatementSemicolon
                   or JoinedGap.DeclarationTypeName
                   or JoinedGap.DeclarationHeadKeyword => LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false,
                   _ => false
               };
    }

    /// <summary>
    /// Selects the gaps that are joined, in text order: a line break separates the two tokens, the token in front lies inside
    /// the root, and the gap is one of FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056, or FMT-BREAK-057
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
                && IsJoinedGap(JoinedGapUtilities.GetGap(previousToken, token), previousToken, token))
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