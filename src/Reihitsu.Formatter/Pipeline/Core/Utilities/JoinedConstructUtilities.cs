using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Extensions;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// Shared decisions about the line breaks the join of a <c>for</c> header (FMT-BREAK-099) or a tuple (FMT-BREAK-100) removes.
/// Which code belongs to such a construct is stated by <see cref="JoinedConstructScopeUtilities"/>
/// </summary>
internal static class JoinedConstructUtilities
{
    #region Methods

    /// <summary>
    /// Gets the opening delimiter of a construct that gets one element per line as soon as it spans several lines, also because
    /// of a line break the formatter removes inside it (FMT-BREAK-022, FMT-BREAK-063)
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The opening delimiter, or <see langword="default"/> when the node is no such construct</returns>
    public static SyntaxToken GetCountingToken(SyntaxNode node)
    {
        return node switch
               {
                   CollectionExpressionSyntax collection => collection.OpenBracketToken,
                   ListPatternSyntax listPattern => listPattern.OpenBracketToken,
                   PropertyPatternClauseSyntax propertyPattern => propertyPattern.OpenBraceToken,
                   PositionalPatternClauseSyntax positionalPattern => positionalPattern.OpenParenToken,
                   ParenthesizedPatternSyntax parenthesizedPattern => parenthesizedPattern.OpenParenToken,
                   InitializerExpressionSyntax initializer when initializer.IsKind(SyntaxKind.ComplexElementInitializerExpression) => initializer.OpenBraceToken,
                   _ => default
               };
    }

    /// <summary>
    /// Selects the gaps between two tokens that hold a line break the join of a <c>for</c> header or a tuple removes, in text
    /// order. A gap that holds a comment, a directive, or disabled text keeps its line break (FMT-BREAK-001), and so does the one
    /// in front of an opening brace that always starts its line. A header the wrap by width broke is not joined, apart from the
    /// tuples in it
    /// </summary>
    /// <param name="root">The formatting root</param>
    /// <param name="rootConstruct">The facts about the construct the root stands in</param>
    /// <returns>The gaps, each with the opening delimiter of the innermost construct around the header or the tuple that gets one element per line because of the removed line break (FMT-BREAK-063), or <see langword="default"/></returns>
    public static IEnumerable<(SyntaxToken PreviousToken, SyntaxToken Token, SyntaxToken CountingToken)> GetJoinedGaps(SyntaxNode root,
                                                                                                                       RootConstructs rootConstruct)
    {
        var previousToken = default(SyntaxToken);
        var pending = new List<(SyntaxNodeOrToken Item, bool IsJoined, bool IsGapJoined, SyntaxToken CountingToken)>
                      {
                          (root, rootConstruct.IsRootIn(root, RootConstructs.JoinedConstruct), false, default)
                      };

        while (pending.Count > 0)
        {
            var (item, isJoined, isGapJoined, countingToken) = pending[pending.Count - 1];

            pending.RemoveAt(pending.Count - 1);

            if (item.AsNode() is { } node)
            {
                PushChildren(node, isJoined, isGapJoined, countingToken, pending);

                continue;
            }

            var token = item.AsToken();

            if (token.Span.IsEmpty)
            {
                continue;
            }

            if (isGapJoined
                && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
                && SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false
                && (token.IsKind(SyntaxKind.OpenBraceToken) && JoinedConstructScopeUtilities.HoldsCodeBetweenBraces(token.Parent)) == false)
            {
                yield return (previousToken, token, countingToken);
            }

            previousToken = token;
        }
    }

    /// <summary>
    /// Determines whether a child of a node that holds code between braces is one of the braces or stands between them
    /// </summary>
    /// <param name="child">The child</param>
    /// <returns><see langword="true"/> if the child is a brace or stands between the braces</returns>
    private static bool IsBraceOrBetweenBraces(SyntaxNodeOrToken child)
    {
        return child.AsNode() is { } node
                   ? JoinedConstructScopeUtilities.IsBetweenBraces(node)
                   : child.Kind() is SyntaxKind.OpenBraceToken or SyntaxKind.CloseBraceToken;
    }

    /// <summary>
    /// Determines whether a child of a <c>for</c> statement stands in its header, behind the <c>for</c> keyword, and the header is
    /// joined
    /// </summary>
    /// <param name="child">The child</param>
    /// <param name="forStatement">The statement</param>
    /// <returns><see langword="true"/> if the line breaks inside the child and in front of it are joined</returns>
    private static bool IsInJoinedHeader(SyntaxNodeOrToken child, ForStatementSyntax forStatement)
    {
        return child.SpanStart > forStatement.ForKeyword.SpanStart
               && child.SpanStart <= forStatement.CloseParenToken.SpanStart
               && WidthWrapMarks.IsMarked(forStatement) == false;
    }

    /// <summary>
    /// Pushes the children of a node in reverse order, each with whether the line breaks inside it and in front of it are joined
    /// </summary>
    /// <param name="node">The node</param>
    /// <param name="isJoined">Whether the line breaks inside the node are those of a header or a tuple around it</param>
    /// <param name="isGapJoined">Whether the line break in front of the node is</param>
    /// <param name="countingToken">The opening delimiter for which a line break removed inside the node counts</param>
    /// <param name="pending">The stack, whose last entry is the next one</param>
    private static void PushChildren(SyntaxNode node,
                                     bool isJoined,
                                     bool isGapJoined,
                                     SyntaxToken countingToken,
                                     List<(SyntaxNodeOrToken Item, bool IsJoined, bool IsGapJoined, SyntaxToken CountingToken)> pending)
    {
        isJoined |= JoinedConstructScopeUtilities.IsTuple(node);

        if (isJoined == false
            && GetCountingToken(node) is { RawKind: not 0 } delimiter)
        {
            countingToken = delimiter;
        }

        var isBehindBraces = false;
        var first = pending.Count;

        foreach (var child in node.ChildNodesAndTokens())
        {
            var isBetweenBraces = JoinedConstructScopeUtilities.HoldsCodeBetweenBraces(node) && IsBraceOrBetweenBraces(child);
            var isChildJoined = node is ForStatementSyntax forStatement
                                    ? IsInJoinedHeader(child, forStatement)
                                    : isJoined && isBetweenBraces == false;
            var isChildGapJoined = pending.Count == first
                                       ? isGapJoined
                                       : isChildJoined && isBehindBraces == false;

            pending.Add((child, isChildJoined, isChildGapJoined, isBetweenBraces ? default : countingToken));
            isBehindBraces = isBetweenBraces;
        }

        pending.Reverse(first, pending.Count - first);
    }

    #endregion // Methods
}