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
    /// positions are kept for the others, so the cost is linear in the size of the tree rather than in the number of pairs
    /// times the size of their spans.
    /// </summary>
    /// <param name="parenthesizedExpressions">Parenthesized expressions of one syntax tree</param>
    /// <returns>The parenthesized expressions that stand between such operators</returns>
    internal static IEnumerable<ParenthesizedExpressionSyntax> GetPairsBetweenJoiningOperators(IEnumerable<ParenthesizedExpressionSyntax> parenthesizedExpressions)
    {
        var spans = new Dictionary<(SyntaxNode BracketOwner, SyntaxToken Opener), (List<int> LessThanPositions, int LatestJoiningGreaterThan)>();
        var brackets = new Dictionary<SyntaxNode, List<SyntaxToken>>();

        return parenthesizedExpressions.Where(parenthesizedExpression => StandsBetweenJoiningOperators(parenthesizedExpression, spans, brackets));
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
    /// usings, attribute lists, and holders.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="spans">Operator positions of the spans already scanned, by the node that owns the span and its opening bracket</param>
    /// <param name="brackets">Own bracket tokens of the nodes already looked at</param>
    /// <returns><see langword="true"/> if the parentheses stand between such operators</returns>
    private static bool StandsBetweenJoiningOperators(ParenthesizedExpressionSyntax parenthesizedExpression, Dictionary<(SyntaxNode BracketOwner, SyntaxToken Opener), (List<int> LessThanPositions, int LatestJoiningGreaterThan)> spans, Dictionary<SyntaxNode, List<SyntaxToken>> brackets)
    {
        if (parenthesizedExpression.IsPartOfStructuredTrivia())
        {
            return false;
        }

        var position = parenthesizedExpression.OpenParenToken.SpanStart;

        // The innermost enclosing pair has the latest opening parenthesis of all enclosing pairs, so only a < behind it
        // stands between operators that no enclosing pair stands between as well
        var enclosingOpener = parenthesizedExpression.Parent?.FirstAncestorOrSelf<ParenthesizedExpressionSyntax>(ascendOutOfTrivia: false)?.OpenParenToken.SpanStart ?? -1;

        foreach (var node in parenthesizedExpression.Ancestors(ascendOutOfTrivia: false))
        {
            if (node is ParenthesizedExpressionSyntax)
            {
                continue;
            }

            var opener = GetEnclosingOpeningBracket(GetOwnBrackets(node, brackets), position);

            if ((opener != default || IsSpanHolder(node))
                && HasJoiningOperatorsAround(GetOperatorPositionsOfSpan(node, opener, spans), enclosingOpener, position))
            {
                return true;
            }
        }

        return false;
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
            else if (child.Kind() is SyntaxKind.OpenParenToken or SyntaxKind.OpenBracketToken or SyntaxKind.OpenBraceToken)
            {
                opener = child.AsToken();
            }
            else if (child.Kind() is SyntaxKind.CloseParenToken or SyntaxKind.CloseBracketToken or SyntaxKind.CloseBraceToken)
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

            if (token.Kind() is SyntaxKind.OpenParenToken or SyntaxKind.OpenBracketToken or SyntaxKind.OpenBraceToken)
            {
                opener = token;
            }
            else if (token.Kind() is SyntaxKind.CloseParenToken or SyntaxKind.CloseBracketToken or SyntaxKind.CloseBraceToken)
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
                              .Where(static token => token.Kind() is SyntaxKind.OpenParenToken
                                                                  or SyntaxKind.OpenBracketToken
                                                                  or SyntaxKind.OpenBraceToken
                                                                  or SyntaxKind.CloseParenToken
                                                                  or SyntaxKind.CloseBracketToken
                                                                  or SyntaxKind.CloseBraceToken)
                              .ToList();
            brackets[node] = ownBrackets;
        }

        return ownBrackets;
    }

    #endregion // Methods
}