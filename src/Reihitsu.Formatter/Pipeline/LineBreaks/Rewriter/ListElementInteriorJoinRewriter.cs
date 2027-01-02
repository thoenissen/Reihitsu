using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Extensions;
using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Joins a line that starts inside an element of an argument-, parameter-, attribute-, tuple-, or type-argument-like
/// list at a token other than the element's first token onto the previous line, so a wrap the author placed inside an
/// element - <c>out⏎var value</c>, <c>message:⏎"x"</c>, <c>f:⏎(x) =&gt; x</c> - does not survive formatting
/// </summary>
/// <remarks>
/// <para>
/// The rewriter runs before <see cref="LineBreakListRewriter"/>, so a list that was multi-line only because of such an
/// interior wrap is decided as the single-line list it becomes. A join is refused when a comment, a directive, or
/// disabled text sits in the gap, because each must keep its own line; the indentation phase then aligns the line that
/// stays with the element's first token. A join writes the minimal separator
/// (<see cref="LineBreakTriviaUtilities.CreateJoinSeparator"/>); every other space of the joined gap is the
/// horizontal-spacing phase's.
/// </para>
/// <para>
/// A gap that another owner already lays out is never joined: list boundaries (separators, element starts, closers),
/// the opening parenthesis of every parameter list except that of a parenthesized lambda without a return type (the gap
/// behind a return type is <see cref="LineBreakListRewriter"/>'s), the gaps of an attached part - in front of an
/// argument list, an attribute's included, an element access, a conditional element access, or a null-forgiving operator, and between the
/// <c>?</c> and the <c>[</c> of a conditional element access (<see cref="AttachedPartLineStartRewriter"/>) -, operator wraps of binary, conditional, member-access, postfix,
/// is-pattern, and assignment expressions, the gap behind the <c>=</c> of an equals-value clause such as a parameter's default
/// value (<see cref="LineBreakAssignmentRewriter"/>), every gap <see cref="JoinedGapUtilities.GetGap"/> states except the one
/// behind a parameter's modifier - among them the gaps behind a lambda's modifier, in front of a lambda's <c>=&gt;</c>, and behind it,
/// behind a relational pattern's or a prefix operator, next to a name's separator, in front of a postfix <c>++</c> or <c>--</c>
/// and of an array rank specifier, in front of a nullable type's <c>?</c>, a pointer type's <c>*</c>, and a type argument list's
/// <c>&lt;</c>, inside a function-pointer type through its <c>&lt;</c>, between the brackets of an array rank specifier that holds no
/// size, and between the type of a declaration expression or a declaration pattern and its designation, which
/// <see cref="ContinuationJoinRewriter"/> joins (FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-057,
/// FMT-BREAK-076, FMT-BREAK-102) -, the gap in front of a multi-line string, attribute-list placement, and every line that starts between
/// the delimiters of a construct that lays out its own lines (<see cref="ListElementInteriorUtilities.StandsInsideConstruct"/>).
/// In front of such a construct's opening delimiter, as in front of <c>switch</c>, a wrap is joined; the opening brace itself is
/// joined only where <see cref="IsBraceOfAnotherOwner"/> says so. When a new rewriter takes ownership of a gap inside a list element, that gap has to be excluded here as
/// well, or this rewriter and the new owner would disagree about the same line break.
/// </para>
/// <para>
/// The join is a formatter-only layout decision: no analyzer rule reports such an interior wrap.
/// </para>
/// </remarks>
internal sealed class ListElementInteriorJoinRewriter : CSharpSyntaxRewriter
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
    public ListElementInteriorJoinRewriter(FormattingContext context, CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a token starts a line inside a list element at a position this rewriter may join onto the
    /// previous token's line
    /// </summary>
    /// <param name="root">The root being formatted</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <param name="token">The token that would be pulled onto the previous line</param>
    /// <param name="previousToken">The previous token, whose line the token would join</param>
    /// <returns><see langword="true"/> if the token may be joined; otherwise, <see langword="false"/></returns>
    private static bool CanJoin(SyntaxNode root, RootConstructs rootConstruct, SyntaxToken token, out SyntaxToken previousToken)
    {
        previousToken = default;

        if (token.Span.IsEmpty || token.IsMissing)
        {
            return false;
        }

        previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        if (previousToken.IsKind(SyntaxKind.None)
            || previousToken.Span.IsEmpty
            || root.FullSpan.Contains(previousToken.Span) == false)
        {
            return false;
        }

        if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token) == false)
        {
            return false;
        }

        var element = FindInnermostListElement(root, rootConstruct, token);

        if (element == null || element.GetFirstToken() == token)
        {
            return false;
        }

        return IsOwnedGap(previousToken, token, element) == false
               && LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false;
    }

    /// <summary>
    /// Finds the innermost ancestor of a token that is an element of an argument-, parameter-, attribute-, tuple-, or
    /// type-argument-like list. The formatting root has no parent, so when no element lies inside the root, the facts the
    /// entry point captured from the document say whether the root is, or lies inside, such an element and does not
    /// stand inside a construct of it (<see cref="ListElementInteriorUtilities.LiesInListElement"/>); the root then stands for that
    /// element, and only the root and the constructs inside it are left to decide whether a gap is owned
    /// </summary>
    /// <param name="root">The root being formatted</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <param name="token">The token</param>
    /// <returns>The innermost list element containing the token, or <see langword="null"/> if there is none</returns>
    private static SyntaxNode FindInnermostListElement(SyntaxNode root, RootConstructs rootConstruct, SyntaxToken token)
    {
        for (var node = token.Parent; node != null; node = node.Parent)
        {
            if (ListElementInteriorUtilities.IsListElement(node))
            {
                return node;
            }
        }

        return rootConstruct.IsRootIn(root, RootConstructs.ListElement)
                   ? root
                   : null;
    }

    /// <summary>
    /// Determines whether the gap between two tokens of a list element is laid out by another owner and therefore
    /// must not be joined here
    /// </summary>
    /// <param name="previousToken">The token before the gap</param>
    /// <param name="token">The token after the gap</param>
    /// <param name="element">The innermost list element containing both tokens</param>
    /// <returns><see langword="true"/> if another owner decides this gap; otherwise, <see langword="false"/></returns>
    private static bool IsOwnedGap(SyntaxToken previousToken, SyntaxToken token, SyntaxNode element)
    {
        // List boundaries belong to the list rewriters and the alignment contributors
        if (token.IsKind(SyntaxKind.CommaToken)
            || previousToken.IsKind(SyntaxKind.CommaToken)
            || IsClosingToken(token))
        {
            return true;
        }

        // The gaps JoinedGapUtilities states have their own owners: ContinuationJoinRewriter joins those of FMT-BREAK-041,
        // FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-076, FMT-BREAK-102, and FMT-BREAK-105, inside a list element as anywhere else, among them the gaps behind a
        // lambda's modifier, in front of a lambda's =>, and behind it, behind a relational pattern's or a prefix operator, next
        // to a name's separator, in front of a postfix increment or decrement and of an array rank specifier, in front of a
        // nullable type's ?, a pointer type's *, and a type argument list's <, and between the
        // type of a declaration expression and its designation; the type and the name of a parameter are no
        // such gap and are joined here; LineBreakListRewriter collapses the opening parenthesis of every parameter-list owner
        // onto the line of the owner's token in front of it (FMT-BREAK-011, FMT-BREAK-045), among them an anonymous method's
        // delegate keyword and a parenthesized lambda's explicit return type, and only the opening gap of a parenthesized lambda
        // without a return type has no other owner, unless a modifier stands in front of it, and is joined here;
        // the pattern behind is or not that FMT-BREAK-022 starts on its own line keeps it; the gaps of a pattern combinator
        // are FMT-BREAK-017's, and those around the = of an anonymous-object member or a let clause FMT-BREAK-016's. Only the
        // gap behind a parameter's modifier is joined here
        if (JoinedGapUtilities.GetGap(previousToken, token) is not (JoinedGap.None or JoinedGap.ParameterModifier))
        {
            return true;
        }

        // LineBreakAssignmentRewriter places the value behind the = of every equals-value clause, a parameter's default value
        // included, whatever value stands there (FMT-BREAK-016); the gap in front of a parameter's default = is joined here
        if (previousToken.IsKind(SyntaxKind.EqualsToken)
            && previousToken.Parent is EqualsValueClauseSyntax)
        {
            return true;
        }

        // The gaps of an attached part belong to AttachedPartLineStartRewriter
        if (AttachedPartGapUtilities.IsAttachedPartGap(token))
        {
            return true;
        }

        // A string over several lines starts where the author wrote it; what follows such a string joins the line it ends on
        if (SpansLines(token))
        {
            return true;
        }

        if (IsOperatorWrap(previousToken) || IsOperatorWrap(token))
        {
            return true;
        }

        // Attribute-list placement belongs to the attribute target formatting
        if ((previousToken.IsKind(SyntaxKind.CloseBracketToken) && previousToken.Parent is AttributeListSyntax)
            || (token.IsKind(SyntaxKind.OpenBracketToken) && token.Parent is AttributeListSyntax))
        {
            return true;
        }

        // The tokens inside an interpolated string, and the start of one that spans lines, keep their lines; the start of a
        // single-line one is decided like any other token, so a construct that lays out its own lines keeps it on its line
        if (token.Parent is InterpolatedStringExpressionSyntax interpolatedString
            && (token != interpolatedString.StringStartToken || SpansLines(interpolatedString)))
        {
            return true;
        }

        return IsBraceOfAnotherOwner(token)
               || ListElementInteriorUtilities.StandsInsideConstruct(token, element);
    }

    /// <summary>
    /// Determines whether a token is an opening brace that another rewriter places on a line of its own. The brace of a property
    /// pattern clause is one only when the clause spans several lines, as <see cref="LineBreakInitializerRewriter"/> has laid
    /// it out by now (FMT-BREAK-022). The brace of an array initializer is one only when a line break stands directly behind it,
    /// which no rewriter joins. Every other one is joined here without judging the initializer:
    /// <see cref="ArrayInitializerBraceLineBreakRewriter"/> judges it on the lines the other rewriters leave, and starts a new
    /// line with the brace when the initializer spans several (FMT-BREAK-046)
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if another rewriter decides the brace's line; otherwise, <see langword="false"/></returns>
    private static bool IsBraceOfAnotherOwner(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.OpenBraceToken) == false)
        {
            return false;
        }

        return token.Parent switch
               {
                   PropertyPatternClauseSyntax clause => LineBreakDetection.IsMultiLine(clause),
                   InitializerExpressionSyntax initializer when initializer.IsKind(SyntaxKind.ArrayInitializerExpression) => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token,
                                                                                                                                                                           token.GetNextToken()),
                   _ => true
               };
    }

    /// <summary>
    /// Determines whether a token closes a parenthesized, bracketed, braced, or angle-bracket list
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is a closing delimiter; otherwise, <see langword="false"/></returns>
    private static bool IsClosingToken(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.CloseParenToken or SyntaxKind.CloseBracketToken or SyntaxKind.CloseBraceToken => true,
                   SyntaxKind.GreaterThanToken => token.Parent is TypeArgumentListSyntax
                                                               or TypeParameterListSyntax
                                                               or FunctionPointerParameterListSyntax,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a token is the operator of an expression whose operator wraps another rewriter lays out
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is such an operator; otherwise, <see langword="false"/></returns>
    private static bool IsOperatorWrap(SyntaxToken token)
    {
        return token.Parent switch
               {
                   BinaryExpressionSyntax binary => token == binary.OperatorToken,
                   BinaryPatternSyntax binaryPattern => token == binaryPattern.OperatorToken,
                   ConditionalExpressionSyntax conditional => token == conditional.QuestionToken || token == conditional.ColonToken,
                   MemberAccessExpressionSyntax memberAccess => token == memberAccess.OperatorToken,
                   ConditionalAccessExpressionSyntax conditionalAccess => token == conditionalAccess.OperatorToken,
                   MemberBindingExpressionSyntax memberBinding => token == memberBinding.OperatorToken,
                   PostfixUnaryExpressionSyntax postfixUnary => token == postfixUnary.OperatorToken,
                   IsPatternExpressionSyntax isPattern => token == isPattern.IsKeyword,
                   AssignmentExpressionSyntax assignment => token == assignment.OperatorToken,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the text of a token or node spans more than one line
    /// </summary>
    /// <param name="nodeOrToken">The token or node</param>
    /// <returns><see langword="true"/> if its text contains a line break; otherwise, <see langword="false"/></returns>
    private static bool SpansLines(SyntaxNodeOrToken nodeOrToken)
    {
        var text = nodeOrToken.IsToken
                       ? nodeOrToken.AsToken().Text
                       : nodeOrToken.AsNode().ToString();

        return LineEndingUtilities.ContainsLineTerminator(text);
    }

    /// <summary>
    /// Selects the gaps of the node in which a list element's interior wrap may be joined (<see cref="CanJoin"/>), in text
    /// order
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The gaps to join, each given by the token in front of it and the token behind it</returns>
    private IEnumerable<(SyntaxToken PreviousToken, SyntaxToken Token)> SelectJoinableGaps(SyntaxNode root)
    {
        foreach (var token in root.DescendantTokens())
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (CanJoin(root, _context.RootConstruct, token, out var previousToken))
            {
                yield return (previousToken, token);
            }
        }
    }

    /// <summary>
    /// Joins every interior wrap of a list element inside the node onto the previous line through the shared batch join
    /// (<see cref="LineBreakTriviaUtilities.JoinGaps"/>)
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The rewritten node, or the original node when nothing was joined</returns>
    private SyntaxNode JoinInteriorWraps(SyntaxNode root)
    {
        return LineBreakTriviaUtilities.JoinGaps(root, SelectJoinableGaps(root));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return node == null
                   ? null
                   : JoinInteriorWraps(node);
    }

    #endregion // CSharpSyntaxVisitor
}