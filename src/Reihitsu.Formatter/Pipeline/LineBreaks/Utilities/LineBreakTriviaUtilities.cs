using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Trivia helpers used by line-break normalization without coupling them to the full rewriter
/// </summary>
internal static class LineBreakTriviaUtilities
{
    #region Methods

    /// <summary>
    /// Prepends an end-of-line trivia to a token's leading trivia
    /// </summary>
    /// <param name="token">The token to modify</param>
    /// <param name="endOfLine">The end-of-line sequence to prepend</param>
    /// <returns>The token with an end-of-line trivia prepended to its leading trivia</returns>
    public static SyntaxToken PrependEndOfLine(SyntaxToken token,
                                               string endOfLine)
    {
        var newLeading = token.LeadingTrivia.Insert(0, SyntaxFactory.EndOfLine(endOfLine));

        return token.WithLeadingTrivia(newLeading);
    }

    /// <summary>
    /// Appends an end-of-line trivia to a trivia list
    /// </summary>
    /// <param name="triviaList">The trivia list to extend</param>
    /// <param name="endOfLine">The end-of-line sequence to append</param>
    /// <returns>The trivia list with an end-of-line trivia appended</returns>
    public static SyntaxTriviaList AppendEndOfLine(SyntaxTriviaList triviaList,
                                                   string endOfLine)
    {
        return triviaList.Add(SyntaxFactory.EndOfLine(endOfLine));
    }

    /// <summary>
    /// Creates the trailing trivia of the token in front of a token that moves to the start of a line: its trailing trivia
    /// with a line break appended, unless a line break already separates the two tokens — behind an end-of-line comment, or
    /// in front of a comment line above the moved token. That line break then stays the gap's only one, so the move writes
    /// no blank line into the gap (FMT-BREAK-030)
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token that moves to the start of a line</param>
    /// <param name="endOfLine">The end-of-line sequence to append</param>
    /// <returns>The trailing trivia of <paramref name="previousToken"/> that ends its line exactly once</returns>
    public static SyntaxTriviaList EndLineInFrontOf(SyntaxToken previousToken,
                                                    SyntaxToken token,
                                                    string endOfLine)
    {
        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
                   ? previousToken.TrailingTrivia
                   : AppendEndOfLine(previousToken.TrailingTrivia, endOfLine);
    }

    /// <summary>
    /// Inserts a line break at the end of a gap that holds none, behind every comment in it, so the comment stays on the line in
    /// front of the break (FMT-BREAK-077). The edits of a gap are applied on top of those of the gaps next to it
    /// </summary>
    /// <param name="left">The token in front of the gap</param>
    /// <param name="right">The token behind the gap</param>
    /// <param name="endOfLine">The end-of-line sequence</param>
    /// <param name="startsWithSpace">
    /// Whether the code behind the break starts with a space, for which the indentation phase writes the column. The wrap by width
    /// needs it: several nested constructs can break in one run, and a rewriter that has laid out the inner one only finds out from
    /// this space that the outer one's line starts there
    /// </param>
    /// <param name="edits">The edited tokens, by original token; receives the edits of the gap</param>
    public static void EndLineInGap(SyntaxToken left,
                                    SyntaxToken right,
                                    string endOfLine,
                                    bool startsWithSpace,
                                    Dictionary<SyntaxToken, SyntaxToken> edits)
    {
        var editedRight = edits.TryGetValue(right, out var earlierRight) ? earlierRight : right;
        var lineStart = startsWithSpace ? SyntaxFactory.TriviaList(SyntaxFactory.Space) : default;

        if (right.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia))
        {
            edits[right] = editedRight.WithLeadingTrivia(AppendEndOfLine(right.LeadingTrivia, endOfLine).AddRange(lineStart));
        }
        else
        {
            var editedLeft = edits.TryGetValue(left, out var earlierLeft) ? earlierLeft : left;

            edits[left] = editedLeft.WithTrailingTrivia(AppendEndOfLine(left.TrailingTrivia, endOfLine));
            edits[right] = editedRight.WithLeadingTrivia(right.LeadingTrivia.InsertRange(0, lineStart));
        }
    }

    /// <summary>
    /// Moves a token to a new line by prepending an end-of-line trivia to its leading trivia. The trailing trivia of the
    /// previous token stays as it is, whitespace at its end included; the cleanup phase removes whitespace in front of every
    /// line break (FMT-BREAK-029)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The node containing the token</param>
    /// <param name="token">The token to move to a new line</param>
    /// <param name="endOfLine">The end-of-line sequence to insert</param>
    /// <returns>The node with the token moved to a new line</returns>
    public static TNode MoveTokenToNewLine<TNode>(TNode node,
                                                  SyntaxToken token,
                                                  string endOfLine)
        where TNode : SyntaxNode
    {
        return node.ReplaceToken(token, PrependEndOfLine(token, endOfLine));
    }

    /// <summary>
    /// Collapses a token to the same line as the previous token by removing any end-of-line trivia and the whitespace
    /// around it from both the token's leading trivia and the previous token's trailing trivia. Where the previous
    /// token's line break is removed, the gap holds the minimal separator (<see cref="CreateJoinSeparator"/>). The collapse is refused when a comment, preprocessor directive, or disabled text sits in the gap,
    /// because each must keep its own line, and the original node is returned unchanged. When the tokens directly in
    /// front of the token have no text, such as omitted type arguments, the gap joined reaches back to the token with
    /// text in front of them: that token's trailing trivia and the token's leading trivia, wherever the line breaks
    /// stand in it
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The node containing the token</param>
    /// <param name="token">The token to collapse to the previous line</param>
    /// <returns>The node with the token collapsed to the same line, or the original node when the collapse is refused</returns>
    public static TNode CollapseTokenToSameLine<TNode>(TNode node,
                                                       SyntaxToken token)
        where TNode : SyntaxNode
    {
        var hasPreviousToken = TokenLocator.TryGetPreviousToken(node, token, out var previousToken);

        if (hasPreviousToken
            && previousToken.Span.IsEmpty)
        {
            // Tokens without text, such as omitted type arguments, carry no trivia, so the gap in front of the token
            // reaches back to the token with text in front of them: its trailing trivia and the token's leading trivia
            // hold the line breaks to join, wherever they stand
            previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

            if (previousToken.IsKind(SyntaxKind.None)
                || TokenContainmentUtilities.ContainsToken(node, previousToken) == false
                || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token) == false)
            {
                return node;
            }
        }

        if (hasPreviousToken
                ? WouldJoinAcrossUnjoinableTrivia(previousToken, token)
                : SyntaxTriviaUtilities.ContainsUnjoinableTrivia(token.LeadingTrivia))
        {
            return node;
        }

        var newToken = RemoveLeadingEndOfLineAndWhitespace(token);

        if (hasPreviousToken == false
            || HasTrailingEndOfLine(previousToken) == false
            || TokenContainmentUtilities.ContainsToken(node, previousToken) == false)
        {
            return node.ReplaceToken(token, newToken);
        }

        var newPreviousToken = previousToken.WithTrailingTrivia(CreateJoinedTrailingTrivia(previousToken, token));

        return node.ReplaceTokens([previousToken, token],
                                  (original, _) =>
                                  {
                                      if (original == previousToken)
                                      {
                                          return newPreviousToken;
                                      }

                                      return newToken;
                                  });
    }

    /// <summary>
    /// Moves every comma of a separated list that starts a line behind the token in front of it, a trailing comma behind
    /// the last element included: in a parameter list — parenthesized, or an indexer's bracketed one — an argument list,
    /// and an attribute argument list (FMT-BREAK-011, FMT-BREAK-012), and in initializers, collection expressions,
    /// patterns, the arms of a switch expression, base lists, and the members of an enum (FMT-BREAK-038). The gap in front of such a comma holds only whitespace and line breaks, because the
    /// precheck refuses a comment, a directive, or disabled text there (FMT-UNSUP-009). When no line break separates the
    /// moved comma from the token behind it, a line break is appended to the comma's trailing trivia
    /// (<see cref="EndLineInFrontOf"/>), so a comment behind the comma moves with it and stays in front of the line break;
    /// the comma's trailing trivia is otherwise kept as written, whitespace at its end included, which the cleanup phase
    /// removes (FMT-CLEAN-001). Every comma is moved in one rewrite of the list, so the cost grows in proportion to the
    /// length of the list
    /// </summary>
    /// <typeparam name="TNode">The list node type</typeparam>
    /// <typeparam name="TElement">The type of the elements in the list</typeparam>
    /// <param name="node">The list node</param>
    /// <param name="getElements">Reads the elements of the list node</param>
    /// <param name="endOfLine">The end-of-line sequence to keep after a moved separator</param>
    /// <returns>The updated list</returns>
    public static TNode CollapseSeparatorsToPreviousElementLine<TNode, TElement>(TNode node,
                                                                                 Func<TNode, SeparatedSyntaxList<TElement>> getElements,
                                                                                 string endOfLine)
        where TNode : SyntaxNode
        where TElement : SyntaxNode
    {
        var elements = getElements(node);
        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        // Each comma's edit touches only the comma and the last token of the element in front of it, and reads only the
        // trivia of those two tokens and the leading trivia of the token behind the comma, which no edit writes, so every
        // edit is computed from the original tokens and the list is rewritten once
        for (var separatorIndex = 0; separatorIndex < elements.SeparatorCount; separatorIndex++)
        {
            var previousToken = elements[separatorIndex].GetLastToken();
            var separator = elements.GetSeparator(separatorIndex);
            var nextToken = separatorIndex + 1 < elements.Count
                                ? elements[separatorIndex + 1].GetFirstToken()
                                : SyntaxTokenNavigationUtilities.GetNextToken(separator);

            if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, separator) == false)
            {
                continue;
            }

            var newSeparator = RemoveLeadingEndOfLineAndWhitespace(separator);

            replacements[previousToken] = previousToken.WithTrailingTrivia(CreateJoinedTrailingTrivia(previousToken, separator));
            replacements[separator] = newSeparator.WithTrailingTrivia(EndLineInFrontOf(newSeparator, nextToken, endOfLine));
        }

        if (replacements.Count == 0)
        {
            return node;
        }

        // One walk with a lookup per token: the replacer behind ReplaceTokens tests every visited node against the span of
        // every replaced token, which would make the rewrite quadratic in the length of the list again
        return (TNode)TokenRewriter.RewriteTokens(node, token => replacements.TryGetValue(token, out var replacement) ? replacement : token);
    }

    /// <summary>
    /// Creates the separator a join writes between two tokens it places on one line (FMT-BREAK-031): no whitespace,
    /// unless the two tokens written without whitespace would not read back as the same two tokens — one token, another
    /// pair of tokens, the start of a comment, or dots the parser would compose across the gap, as
    /// <see cref="TokenSeparationUtilities.WouldMergeIntoOneToken(SyntaxToken, SyntaxToken)"/> decides — where it is one
    /// space. Every other space of a gap on one line is the horizontal-spacing phase's
    /// </summary>
    /// <param name="previousToken">The token in front of the joined gap</param>
    /// <param name="token">The token behind the joined gap</param>
    /// <returns>The separator</returns>
    public static SyntaxTriviaList CreateJoinSeparator(SyntaxToken previousToken,
                                                       SyntaxToken token)
    {
        return TokenSeparationUtilities.WouldMergeIntoOneToken(previousToken, token)
                   ? SyntaxFactory.TriviaList(SyntaxFactory.Space)
                   : SyntaxFactory.TriviaList();
    }

    /// <summary>
    /// Creates the trailing trivia of the token in front of a joined gap: its trailing trivia without the line break and
    /// the whitespace at its end, followed by the minimal separator (<see cref="CreateJoinSeparator"/>). The token behind
    /// the gap is expected to lose its leading line break and whitespace
    /// (<see cref="RemoveLeadingEndOfLineAndWhitespace"/>)
    /// </summary>
    /// <param name="previousToken">The token in front of the joined gap, as currently rewritten</param>
    /// <param name="token">The token behind the joined gap</param>
    /// <returns>The trailing trivia of the token in front of the gap</returns>
    public static SyntaxTriviaList CreateJoinedTrailingTrivia(SyntaxToken previousToken,
                                                              SyntaxToken token)
    {
        return RemoveTrailingWhitespace(RemoveTrailingEndOfLineTrivia(previousToken.TrailingTrivia)).AddRange(CreateJoinSeparator(previousToken,
                                                                                                                                  token));
    }

    /// <summary>
    /// Joins every given gap of a node onto one line in one rewrite: the token in front of each gap gets its joined
    /// trailing trivia (<see cref="CreateJoinedTrailingTrivia"/>), and the token behind it loses its leading line break and
    /// whitespace (<see cref="RemoveLeadingEndOfLineAndWhitespace"/>). A token that stands at both ends of two gaps carries
    /// both edits. The caller selects the gaps and has already refused every gap that must keep its line break; this
    /// method joins each one it is given. A caller that also writes edits of another kind passes them along, so they apply
    /// in the same rewrite and no token has to be found again in a rewritten tree; each join is applied on top of the edit
    /// given for the same token
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the gaps</typeparam>
    /// <param name="node">The node containing the tokens of every gap and every edit</param>
    /// <param name="gaps">
    /// The gaps to join, each given by the token in front of it and the token behind it. Each gap closes two adjacent
    /// tokens, and each token stands in front of at most one gap and behind at most one, so the order of the gaps is free
    /// </param>
    /// <param name="edits">
    /// The caller's other edits, or <see langword="null"/> for none: the replacement of each original token they change,
    /// computed from the original token. An edit writes only a trivia side no given gap writes: the trailing trivia of a
    /// token in front of no gap, or the leading trivia of a token behind no gap
    /// </param>
    /// <returns>The node with every gap joined and every edit applied, or the original node when there are neither</returns>
    public static TNode JoinGaps<TNode>(TNode node,
                                        IEnumerable<(SyntaxToken PreviousToken, SyntaxToken Token)> gaps,
                                        IReadOnlyDictionary<SyntaxToken, SyntaxToken> edits = null)
        where TNode : SyntaxNode
    {
        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        if (edits != null)
        {
            foreach (var edit in edits)
            {
                replacements[edit.Key] = edit.Value;
            }
        }

        foreach (var (previousToken, token) in gaps)
        {
            var currentPrevious = replacements.TryGetValue(previousToken, out var replacedPrevious) ? replacedPrevious : previousToken;
            var currentToken = replacements.TryGetValue(token, out var replacedToken) ? replacedToken : token;

            replacements[previousToken] = currentPrevious.WithTrailingTrivia(CreateJoinedTrailingTrivia(currentPrevious, token));
            replacements[token] = RemoveLeadingEndOfLineAndWhitespace(currentToken);
        }

        if (replacements.Count == 0)
        {
            return node;
        }

        // One walk with a lookup per token, as in CollapseSeparatorsToPreviousElementLine, so the cost of the rewrite grows in
        // proportion to the node, however many gaps it joins
        return (TNode)TokenRewriter.RewriteTokens(node, token => replacements.TryGetValue(token, out var replacement) ? replacement : token);
    }

    /// <summary>
    /// Determines whether a line break separates a token from the token with text in front of it, so that the token stands
    /// first on its line. The decision is the shared line-start fact (<see cref="SyntaxTokenPositionUtilities.IsFirstOnLine"/>):
    /// the line break may be an end-of-line trivia or the one that ends a <c>///</c> comment or a directive, and a token
    /// without text never starts a line. A token whose tree holds no token in front of it stands in a standalone subtree
    /// after rewriting; its leading line break or whitespace is then taken as the start of a new line
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if a line break separates the token from the token in front of it; otherwise, <see langword="false"/></returns>
    public static bool HasLeadingEndOfLine(SyntaxToken token)
    {
        if (SyntaxTokenNavigationUtilities.GetPreviousToken(token).IsKind(SyntaxKind.None))
        {
            return token.Span.IsEmpty == false
                   && token.LeadingTrivia.Any(static trivia => SyntaxTriviaUtilities.EndsLine(trivia) || trivia.IsKind(SyntaxKind.WhitespaceTrivia));
        }

        return SyntaxTokenPositionUtilities.IsFirstOnLine(token);
    }

    /// <summary>
    /// Determines whether a token's trailing trivia ends its line (<see cref="SyntaxTriviaUtilities.EndsLine"/>)
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token's trailing trivia ends its line; otherwise, <see langword="false"/></returns>
    public static bool HasTrailingEndOfLine(SyntaxToken token)
    {
        return token.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine);
    }

    /// <summary>
    /// Determines whether two tokens sit on different lines. The search ends at the first line break behind the opening token,
    /// so constructs nested over several lines are not read once per level
    /// </summary>
    /// <param name="openToken">The opening token</param>
    /// <param name="closeToken">The closing token, which belongs to the same node as the opening one</param>
    /// <returns><see langword="true"/> if the tokens span multiple lines; otherwise, <see langword="false"/></returns>
    public static bool SpansMultipleLines(SyntaxToken openToken,
                                          SyntaxToken closeToken)
    {
        foreach (var token in openToken.Parent.DescendantTokens())
        {
            if (token.SpanStart > openToken.SpanStart
                && HoldsLineTerminator(token.LeadingTrivia))
            {
                return true;
            }

            if (token == closeToken)
            {
                return false;
            }

            if (token.SpanStart >= openToken.SpanStart
                && (LineEndingUtilities.ContainsLineTerminator(token.Text) || HoldsLineTerminator(token.TrailingTrivia)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Removes all leading end-of-line and whitespace trivia from a token.
    /// Preserves other trivia such as comments and preprocessor directives
    /// </summary>
    /// <param name="token">The token to modify</param>
    /// <returns>The token with leading end-of-line and whitespace trivia removed</returns>
    public static SyntaxToken RemoveLeadingEndOfLineAndWhitespace(SyntaxToken token)
    {
        var newLeading = new List<SyntaxTrivia>();
        var skipping = true;

        foreach (var trivia in token.LeadingTrivia)
        {
            if (skipping
                && (trivia.IsKind(SyntaxKind.EndOfLineTrivia) || trivia.IsKind(SyntaxKind.WhitespaceTrivia)))
            {
                continue;
            }

            skipping = false;
            newLeading.Add(trivia);
        }

        return token.WithLeadingTrivia(SyntaxFactory.TriviaList(newLeading));
    }

    /// <summary>
    /// Removes trailing end-of-line trivia (and any whitespace immediately before it) from a trivia list
    /// </summary>
    /// <param name="triviaList">The trivia list to modify</param>
    /// <returns>The trivia list with trailing end-of-line trivia removed</returns>
    public static SyntaxTriviaList RemoveTrailingEndOfLineTrivia(SyntaxTriviaList triviaList)
    {
        var result = new List<SyntaxTrivia>();

        foreach (var trivia in triviaList)
        {
            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                while (result.Count > 0 && result[result.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia))
                {
                    result.RemoveAt(result.Count - 1);
                }

                continue;
            }

            result.Add(trivia);
        }

        return SyntaxFactory.TriviaList(result);
    }

    /// <summary>
    /// Removes trailing whitespace trivia from a trivia list
    /// </summary>
    /// <param name="triviaList">The trivia list to modify</param>
    /// <returns>The trivia list with trailing whitespace removed</returns>
    public static SyntaxTriviaList RemoveTrailingWhitespace(SyntaxTriviaList triviaList)
    {
        return TriviaListUtilities.RemoveTrailingWhitespace(triviaList);
    }

    /// <summary>
    /// Determines whether collapsing <paramref name="movedToken"/> onto the line that ends with
    /// <paramref name="anchorToken"/> would cross trivia that must keep its own line. Besides a comment
    /// (which would absorb the joined token), a preprocessor directive or disabled text also blocks the
    /// join: removing the end-of-line that terminates the directive's line would move the directive off the
    /// start of a line and invalidate it (CS1040) or discard the conditional-compilation boundary it marks,
    /// and the collapse would make no real progress toward joining the two tokens
    /// </summary>
    /// <param name="anchorToken">The token whose trailing end-of-line would be removed by the join</param>
    /// <param name="movedToken">The token that would be pulled onto the anchor token's line</param>
    /// <returns><see langword="true"/> if the join would cross a comment, directive, or disabled text; otherwise, <see langword="false"/></returns>
    public static bool WouldJoinAcrossUnjoinableTrivia(SyntaxToken anchorToken,
                                                       SyntaxToken movedToken)
    {
        return SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(anchorToken, movedToken);
    }

    /// <summary>
    /// Determines whether a trivia list holds a line terminator, one inside a comment, a directive, or disabled text included
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <returns><see langword="true"/> if the list holds a line terminator; otherwise, <see langword="false"/></returns>
    private static bool HoldsLineTerminator(SyntaxTriviaList triviaList)
    {
        return triviaList.Any(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                               && LineEndingUtilities.ContainsLineTerminator(trivia.ToFullString()));
    }

    #endregion // Methods
}