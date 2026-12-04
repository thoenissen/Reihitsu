using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// Span of a <c>&lt;</c> or <c>&gt;</c> operator: the operators that stand under the same statement, member or accessor
/// declaration, or attribute, and inside the same innermost pair of brackets, and so could become the two brackets of one
/// type argument list once parentheses between them are removed. <see cref="RH3002TypeArgumentListUtilities"/> reads the
/// operators of an operator's span, and the analyzer reads which parenthesized expressions stand between a <c>&lt;</c> and
/// a later joining <c>&gt;</c> of one span.
/// </summary>
internal static class RH3002OperatorSpanUtilities
{
    #region Methods

    /// <summary>
    /// Get the positions of the operators in the span of an operator that could form a bracket of a type argument list:
    /// the latest <c>&gt;</c> followed by a joining token, which closes one behind an earlier <c>&lt;</c>, and the earliest
    /// <c>&lt;</c>, which opens one in front of a later <c>&gt;</c>. Two operators are of the same span when the same
    /// statement, member or accessor declaration, or attribute is the innermost one that holds them, and the same pair of
    /// brackets is the innermost one around them. The tokens between the operators are not read. The nodes inside the
    /// node that owns the bracket pair, or inside the holder, are visited once; a subtree that holds another holder, or
    /// that stands inside another pair of brackets, is skipped, because its operators are of another span.
    /// </summary>
    /// <param name="operatorToken">Operator token</param>
    /// <returns>
    /// The position of the latest joining <c>&gt;</c>, or -1 when none stands in the span, and the position of the earliest
    /// <c>&lt;</c>, or <see cref="int.MaxValue"/> when none stands in the span
    /// </returns>
    internal static (int LatestJoiningGreaterThan, int EarliestLessThan) GetJoiningOperatorPositions(SyntaxToken operatorToken)
    {
        var holder = GetSpanHolder(operatorToken);
        var opener = GetInnermostOpeningBracket(operatorToken, holder, out var bracketOwner);
        var latestJoiningGreaterThan = -1;
        var earliestLessThan = int.MaxValue;

        foreach (var binaryExpression in GetRelationalOperatorsOfSpan(bracketOwner, opener))
        {
            var position = binaryExpression.OperatorToken.SpanStart;

            if (binaryExpression.IsKind(SyntaxKind.LessThanExpression))
            {
                earliestLessThan = Math.Min(earliestLessThan, position);
            }
            else if (IsFollowedByJoiningToken(binaryExpression))
            {
                latestJoiningGreaterThan = Math.Max(latestJoiningGreaterThan, position);
            }
        }

        return (latestJoiningGreaterThan, earliestLessThan);
    }

    /// <summary>
    /// Get the parenthesized expressions whose opening parenthesis stands between a <c>&lt;</c> and a later <c>&gt;</c> of
    /// one span that is followed by a joining token, wherever the parentheses stand there: at the operators' level, or
    /// inside another construct between them, such as a tuple, an argument list, or a block-bodied lambda. Every span
    /// whose bracket pair or holder stands around the parentheses is looked at. A <c>&lt;</c> in front of the opening
    /// parenthesis of an enclosing parenthesized expression does not count, because that outer pair then stands between
    /// the same operators and shields the inner one from them. A pair in the condition of a preprocessor directive does
    /// not stand between operators of code. Each span is scanned once for all the given expressions, and its operator
    /// positions are kept for the others. Each node's link to its nearest ancestor that owns a bracket around it or holds
    /// a span is kept as well, so the walk of a pair visits only those ancestors. The cost grows with the size of the tree
    /// and with the number of brackets and holders around each pair, not with the depth of the expression above it.
    /// </summary>
    /// <param name="parenthesizedExpressions">Parenthesized expressions of one syntax tree</param>
    /// <returns>The parenthesized expressions that stand between such operators</returns>
    internal static IEnumerable<ParenthesizedExpressionSyntax> GetPairsBetweenJoiningOperators(IEnumerable<ParenthesizedExpressionSyntax> parenthesizedExpressions)
    {
        var spans = new Dictionary<(SyntaxNode BracketOwner, SyntaxToken Opener), (List<int> LessThanPositions, int LatestJoiningGreaterThan)>();
        var brackets = new Dictionary<SyntaxNode, List<SyntaxToken>>();
        var ancestries = new Dictionary<SyntaxNode, (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia)>();

        return parenthesizedExpressions.Where(parenthesizedExpression => StandsBetweenJoiningOperators(parenthesizedExpression, spans, brackets, ancestries));
    }

    /// <summary>
    /// Determine whether the token directly behind a <c>&gt;</c> keeps a type argument list in front of it and starts the
    /// right operand: <c>(</c>, <c>[</c>, <c>&amp;</c>, or <c>^</c>. These are the tokens <c>RH3002TypeArgumentListUtilities.IsTypeArgumentListFollower</c>
    /// accepts that can begin an operand.
    /// </summary>
    /// <param name="binaryExpression">Binary <c>&gt;</c> expression</param>
    /// <returns><see langword="true"/> if the token behind the <c>&gt;</c> could follow a type argument list</returns>
    internal static bool IsFollowedByJoiningToken(BinaryExpressionSyntax binaryExpression)
    {
        return binaryExpression.OperatorToken.GetNextToken().Kind() is SyntaxKind.OpenParenToken
                                                                    or SyntaxKind.OpenBracketToken
                                                                    or SyntaxKind.AmpersandToken
                                                                    or SyntaxKind.CaretToken;
    }

    /// <summary>
    /// Determine whether the opening parenthesis of a parenthesized expression stands between a <c>&lt;</c> and a later
    /// <c>&gt;</c> of one span that is followed by a joining token, as <see cref="GetPairsBetweenJoiningOperators"/>
    /// describes. The spans checked are those of every non-parenthesized ancestor that owns a bracket open at the opening
    /// parenthesis or that is a span holder; the root's own span never holds such operators, because it holds only
    /// usings, attribute lists, and holders. While the full span of the node reached starts at the opening parenthesis,
    /// its parent is read at the parenthesis' position; from the first node whose full span starts in front of it, the
    /// walk follows the kept links of <see cref="GetAncestry"/>.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="spans">Operator positions of the spans already scanned, by the node that owns the span and its opening bracket</param>
    /// <param name="brackets">Own bracket tokens of the nodes already looked at</param>
    /// <param name="ancestries">Links of the nodes already looked at, as <see cref="GetAncestry"/> describes</param>
    /// <returns><see langword="true"/> if the parentheses stand between such operators</returns>
    private static bool StandsBetweenJoiningOperators(ParenthesizedExpressionSyntax parenthesizedExpression, Dictionary<(SyntaxNode BracketOwner, SyntaxToken Opener), (List<int> LessThanPositions, int LatestJoiningGreaterThan)> spans, Dictionary<SyntaxNode, List<SyntaxToken>> brackets, Dictionary<SyntaxNode, (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia)> ancestries)
    {
        var ancestry = GetAncestry(parenthesizedExpression, ancestries, brackets);

        if (ancestry.IsInStructuredTrivia)
        {
            return false;
        }

        var position = parenthesizedExpression.OpenParenToken.SpanStart;
        SyntaxNode node = parenthesizedExpression;

        // Only here can a zero-width bracket of the parent stand at the position itself, where it does not count. The
        // full span of a node starts at the opening parenthesis of at most one pair, so these steps are linear over all
        // pairs. The full start is read in constant time, unlike the span start, which descends to the first token.
        while (node.FullSpan.Start == position
               && node.Parent is { } parent)
        {
            if (parent is not ParenthesizedExpressionSyntax)
            {
                var opener = GetEnclosingOpeningBracket(GetOwnBrackets(parent, brackets), position);

                if ((opener != default || IsSpanHolder(parent))
                    && HasJoiningOperatorsAround(GetOperatorPositionsOfSpan(parent, opener, spans), ancestry.EnclosingOpener, position))
                {
                    return true;
                }
            }

            node = parent;
        }

        for (var link = GetAncestry(node, ancestries, brackets); link.SpanOwner != null; link = GetAncestry(link.SpanOwner, ancestries, brackets))
        {
            if (HasJoiningOperatorsAround(GetOperatorPositionsOfSpan(link.SpanOwner, link.Opener, spans), ancestry.EnclosingOpener, position))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Get the links of a node, computing them for the node and every ancestor not looked at yet: the nearest
    /// non-parenthesized ancestor that owns a bracket open around the node or that is a span holder, with that bracket;
    /// the opening parenthesis of the nearest enclosing parenthesized expression; and whether the node stands in
    /// structured trivia. The bracket is read at the position just behind the start of the node's full span: the parent's
    /// own tokens in front of the node start at or before that position, and those behind the node start at or after it, so it
    /// reads as any position inside the node that lies behind the start of its full span.
    /// </summary>
    /// <param name="node">Node</param>
    /// <param name="ancestries">Links of the nodes already looked at</param>
    /// <param name="brackets">Own bracket tokens of the nodes already looked at</param>
    /// <returns>
    /// The nearest such ancestor, or <see langword="null"/> when none stands above the node, and its opening bracket, or
    /// <see langword="default"/> when the ancestor is a holder with no own bracket open around the node; the position of
    /// the nearest enclosing opening parenthesis, or -1; and whether the node stands in structured trivia
    /// </returns>
    private static (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia) GetAncestry(SyntaxNode node, Dictionary<SyntaxNode, (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia)> ancestries, Dictionary<SyntaxNode, List<SyntaxToken>> brackets)
    {
        if (ancestries.TryGetValue(node, out var ancestry))
        {
            return ancestry;
        }

        var pending = new Stack<SyntaxNode>();

        for (var current = node; current != null && ancestries.ContainsKey(current) == false; current = current.Parent)
        {
            pending.Push(current);
        }

        // The outermost node comes first, so the links of every parent are known before its child's
        while (pending.Count > 0)
        {
            var child = pending.Pop();

            ancestry = GetAncestryFromParent(child, ancestries, brackets);
            ancestries[child] = ancestry;
        }

        return ancestry;
    }

    /// <summary>
    /// Get the links of a node, as <see cref="GetAncestry"/> describes, from the links of its parent
    /// </summary>
    /// <param name="node">Node</param>
    /// <param name="ancestries">Links of the nodes already looked at, which hold the parent's</param>
    /// <param name="brackets">Own bracket tokens of the nodes already looked at</param>
    /// <returns>The links of the node</returns>
    private static (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia) GetAncestryFromParent(SyntaxNode node, Dictionary<SyntaxNode, (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia)> ancestries, Dictionary<SyntaxNode, List<SyntaxToken>> brackets)
    {
        if (node.Parent is not { } parent)
        {
            return (null, default, -1, node.IsStructuredTrivia);
        }

        var parentAncestry = ancestries[parent];

        if (parent is ParenthesizedExpressionSyntax parentExpression)
        {
            return (parentAncestry.SpanOwner, parentAncestry.Opener, parentExpression.OpenParenToken.SpanStart, parentAncestry.IsInStructuredTrivia);
        }

        var opener = GetEnclosingOpeningBracket(GetOwnBrackets(parent, brackets), node.FullSpan.Start + 1);

        return opener != default || IsSpanHolder(parent)
                   ? (parent, opener, parentAncestry.EnclosingOpener, parentAncestry.IsInStructuredTrivia)
                   : parentAncestry;
    }

    /// <summary>
    /// Determine whether a span holds a <c>&lt;</c> in front of a position, behind the opening parenthesis of the innermost
    /// parenthesized expression around it, and a <c>&gt;</c> behind the position that is followed by a joining token
    /// </summary>
    /// <param name="operatorPositions">The ascending positions of the span's <c>&lt;</c> operators, and the position of its latest joining <c>&gt;</c></param>
    /// <param name="enclosingOpener">Position of the opening parenthesis of the innermost enclosing parenthesized expression, or -1</param>
    /// <param name="position">Position</param>
    /// <returns><see langword="true"/> if such operators stand around the position</returns>
    private static bool HasJoiningOperatorsAround((List<int> LessThanPositions, int LatestJoiningGreaterThan) operatorPositions, int enclosingOpener, int position)
    {
        if (operatorPositions.LatestJoiningGreaterThan <= position)
        {
            return false;
        }

        // The earliest < behind the enclosing opening parenthesis decides: when it does not stand in front of the position,
        // no later one does
        var index = operatorPositions.LessThanPositions.BinarySearch(enclosingOpener + 1);

        if (index < 0)
        {
            index = ~index;
        }

        return index < operatorPositions.LessThanPositions.Count
               && operatorPositions.LessThanPositions[index] < position;
    }

    /// <summary>
    /// Get the positions of the <c>&lt;</c> operators of a span, in ascending order, and the position of its latest
    /// <c>&gt;</c> that is followed by a joining token, scanning the span only the first time it is asked for
    /// </summary>
    /// <param name="bracketOwner">The node that owns the bracket pair of the span, or its holder</param>
    /// <param name="opener">The opening token of the pair, or <see langword="default"/> when the span is the holder's own</param>
    /// <param name="spans">Operator positions of the spans already scanned, by the node that owns the span and its opening bracket</param>
    /// <returns>The ascending positions of the <c>&lt;</c> operators, and the position of the latest joining <c>&gt;</c>, or -1 when none stands in the span</returns>
    private static (List<int> LessThanPositions, int LatestJoiningGreaterThan) GetOperatorPositionsOfSpan(SyntaxNode bracketOwner, SyntaxToken opener, Dictionary<(SyntaxNode BracketOwner, SyntaxToken Opener), (List<int> LessThanPositions, int LatestJoiningGreaterThan)> spans)
    {
        if (spans.TryGetValue((bracketOwner, opener), out var operatorPositions) == false)
        {
            var lessThanPositions = new List<int>();
            var latestJoiningGreaterThan = -1;

            foreach (var binaryExpression in GetRelationalOperatorsOfSpan(bracketOwner, opener))
            {
                var operatorPosition = binaryExpression.OperatorToken.SpanStart;

                if (binaryExpression.IsKind(SyntaxKind.LessThanExpression))
                {
                    lessThanPositions.Add(operatorPosition);
                }
                else if (IsFollowedByJoiningToken(binaryExpression))
                {
                    latestJoiningGreaterThan = Math.Max(latestJoiningGreaterThan, operatorPosition);
                }
            }

            lessThanPositions.Sort();

            operatorPositions = (lessThanPositions, latestJoiningGreaterThan);
            spans[(bracketOwner, opener)] = operatorPositions;
        }

        return operatorPositions;
    }

    /// <summary>
    /// Determine whether a node holds a span of its own: a statement, member or accessor declaration, or attribute
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is a span holder</returns>
    private static bool IsSpanHolder(SyntaxNode node)
    {
        return node is StatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax or AttributeSyntax;
    }

    /// <summary>
    /// Get the <c>&lt;</c> and <c>&gt;</c> binary expressions of one span: the nodes inside the node that owns the bracket
    /// pair, or inside the holder, are visited once; a subtree that holds another holder, or that stands inside another
    /// pair of brackets, is skipped, because its operators are of another span
    /// </summary>
    /// <param name="bracketOwner">The node that owns the bracket pair, or the holder when no pair within it stands around the span</param>
    /// <param name="opener">The opening token of the pair, or <see langword="default"/> when no pair within the holder stands around the span</param>
    /// <returns>The binary expressions</returns>
    private static IEnumerable<BinaryExpressionSyntax> GetRelationalOperatorsOfSpan(SyntaxNode bracketOwner, SyntaxToken opener)
    {
        var pending = new Stack<SyntaxNode>();

        PushNodesOfSpan(pending, bracketOwner, opener);

        while (pending.Count > 0)
        {
            var node = pending.Pop();

            if (IsSpanHolder(node))
            {
                continue;
            }

            if (node is BinaryExpressionSyntax binaryExpression
                && binaryExpression.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.GreaterThanExpression)
            {
                yield return binaryExpression;
            }

            // The parentheses of a parenthesized expression are not a bracket pair of their own
            PushNodesOfSpan(pending, node, node is ParenthesizedExpressionSyntax ? null : default(SyntaxToken));
        }
    }

    /// <summary>
    /// Push the child nodes of a node that stand where the innermost of the node's own open brackets is the expected one
    /// </summary>
    /// <param name="pending">Nodes still to visit</param>
    /// <param name="node">Node</param>
    /// <param name="expectedOpener">
    /// The own opening token of the node that must be open around a child, <see langword="default"/> when none may be open,
    /// or <see langword="null"/> when the node's own tokens are not read
    /// </param>
    private static void PushNodesOfSpan(Stack<SyntaxNode> pending, SyntaxNode node, SyntaxToken? expectedOpener)
    {
        var opener = default(SyntaxToken);

        foreach (var child in node.ChildNodesAndTokens())
        {
            if (child.IsNode)
            {
                if (expectedOpener == null || opener == expectedOpener.Value)
                {
                    pending.Push(child.AsNode());
                }
            }
            else if (IsOpeningBracket(child.Kind()))
            {
                opener = child.AsToken();
            }
            else if (IsClosingBracket(child.Kind()))
            {
                opener = default;
            }
        }
    }

    /// <summary>
    /// Get the holder of an operator's span: the innermost statement, member or accessor declaration, or attribute that
    /// holds the operator, or the root of the tree when none does
    /// </summary>
    /// <param name="operatorToken">Operator token</param>
    /// <returns>The holding node</returns>
    private static SyntaxNode GetSpanHolder(SyntaxToken operatorToken)
    {
        SyntaxNode holder = null;

        foreach (var node in operatorToken.Parent.AncestorsAndSelf())
        {
            holder = node;

            if (IsSpanHolder(node))
            {
                break;
            }
        }

        return holder;
    }

    /// <summary>
    /// Get the opening token of the innermost pair of <c>(</c> and <c>)</c>, <c>[</c> and <c>]</c>, or <c>{</c> and
    /// <c>}</c> around an operator, within its span holder. The parentheses of a parenthesized expression are not such a
    /// pair, because the fixes may remove them.
    /// </summary>
    /// <param name="operatorToken">Operator token</param>
    /// <param name="holder">Span holder of the operator</param>
    /// <param name="bracketOwner">The node that owns the pair, or the holder when no pair within it stands around the operator</param>
    /// <returns>The opening token, or <see langword="default"/> when no pair within the holder stands around the operator</returns>
    private static SyntaxToken GetInnermostOpeningBracket(SyntaxToken operatorToken, SyntaxNode holder, out SyntaxNode bracketOwner)
    {
        foreach (var node in operatorToken.Parent.AncestorsAndSelf())
        {
            if (node is not ParenthesizedExpressionSyntax)
            {
                var opener = GetEnclosingOpeningBracket(node.ChildTokens(), operatorToken.SpanStart);

                if (opener != default)
                {
                    bracketOwner = node;

                    return opener;
                }
            }

            if (node == holder)
            {
                break;
            }
        }

        bracketOwner = holder;

        return default;
    }

    /// <summary>
    /// Get the opening bracket among a node's own tokens that is still open at a position
    /// </summary>
    /// <param name="ownTokens">The node's own tokens in document order, or only its own brackets</param>
    /// <param name="position">Position</param>
    /// <returns>The opening token, or <see langword="default"/> when no own pair of the node is open at the position</returns>
    private static SyntaxToken GetEnclosingOpeningBracket(IEnumerable<SyntaxToken> ownTokens, int position)
    {
        var opener = default(SyntaxToken);

        foreach (var token in ownTokens)
        {
            if (token.SpanStart >= position)
            {
                break;
            }

            if (IsOpeningBracket(token.Kind()))
            {
                opener = token;
            }
            else if (IsClosingBracket(token.Kind()))
            {
                opener = default;
            }
        }

        return opener;
    }

    /// <summary>
    /// Get a node's own bracket tokens in document order, reading its own tokens only the first time it is asked for. A
    /// node such as a long initializer or argument list has many own tokens but only one pair of brackets.
    /// </summary>
    /// <param name="node">Node</param>
    /// <param name="brackets">Own bracket tokens of the nodes already looked at</param>
    /// <returns>The opening and closing brackets among the node's own tokens</returns>
    private static List<SyntaxToken> GetOwnBrackets(SyntaxNode node, Dictionary<SyntaxNode, List<SyntaxToken>> brackets)
    {
        if (brackets.TryGetValue(node, out var ownBrackets) == false)
        {
            ownBrackets = node.ChildTokens()
                              .Where(static token => IsOpeningBracket(token.Kind()) || IsClosingBracket(token.Kind()))
                              .ToList();
            brackets[node] = ownBrackets;
        }

        return ownBrackets;
    }

    /// <summary>
    /// Determine whether a token opens a pair of brackets that delimits a span: <c>(</c>, <c>[</c>, or <c>{</c>
    /// </summary>
    /// <param name="kind">Kind of the token</param>
    /// <returns><see langword="true"/> if the token is such an opening bracket</returns>
    private static bool IsOpeningBracket(SyntaxKind kind)
    {
        return kind is SyntaxKind.OpenParenToken or SyntaxKind.OpenBracketToken or SyntaxKind.OpenBraceToken;
    }

    /// <summary>
    /// Determine whether a token closes a pair of brackets that delimits a span: <c>)</c>, <c>]</c>, or <c>}</c>
    /// </summary>
    /// <param name="kind">Kind of the token</param>
    /// <returns><see langword="true"/> if the token is such a closing bracket</returns>
    private static bool IsClosingBracket(SyntaxKind kind)
    {
        return kind is SyntaxKind.CloseParenToken or SyntaxKind.CloseBracketToken or SyntaxKind.CloseBraceToken;
    }

    #endregion // Methods
}