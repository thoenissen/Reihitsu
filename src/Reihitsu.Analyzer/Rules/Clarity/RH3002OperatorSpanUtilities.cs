using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// Span of a <c>&lt;</c> or <c>&gt;</c> operator for <see cref="RH3002TypeArgumentListUtilities"/>: the operators that
/// stand under the same statement, member or accessor declaration, or attribute, and inside the same innermost pair of
/// brackets, and so could become the two brackets of one type argument list once parentheses between them are removed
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
        var pending = new Stack<SyntaxNode>();

        PushNodesOfSpan(pending, bracketOwner, opener);

        while (pending.Count > 0)
        {
            var node = pending.Pop();

            if (node is StatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax or AttributeSyntax)
            {
                continue;
            }

            if (node is BinaryExpressionSyntax binaryExpression)
            {
                var position = binaryExpression.OperatorToken.SpanStart;

                if (binaryExpression.IsKind(SyntaxKind.LessThanExpression))
                {
                    earliestLessThan = Math.Min(earliestLessThan, position);
                }
                else if (binaryExpression.IsKind(SyntaxKind.GreaterThanExpression)
                         && IsFollowedByJoiningToken(binaryExpression))
                {
                    latestJoiningGreaterThan = Math.Max(latestJoiningGreaterThan, position);
                }
            }

            // The parentheses of a parenthesized expression are not a bracket pair of their own
            PushNodesOfSpan(pending, node, node is ParenthesizedExpressionSyntax ? null : default(SyntaxToken));
        }

        return (latestJoiningGreaterThan, earliestLessThan);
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

            if (node is StatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax or AttributeSyntax)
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
                var opener = GetEnclosingOpeningBracket(node, operatorToken.SpanStart);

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
    /// <param name="node">Node</param>
    /// <param name="position">Position</param>
    /// <returns>The opening token, or <see langword="default"/> when no own pair of the node is open at the position</returns>
    private static SyntaxToken GetEnclosingOpeningBracket(SyntaxNode node, int position)
    {
        var opener = default(SyntaxToken);

        foreach (var token in node.ChildTokens())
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

    #endregion // Methods
}