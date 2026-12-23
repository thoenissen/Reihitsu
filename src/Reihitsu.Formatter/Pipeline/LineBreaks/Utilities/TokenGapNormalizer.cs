using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Moves a token onto its own line during line-break formatting. It writes line breaks only and keeps the blank lines of
/// every gap it does not join, which the blank-line phase decides (FMT-BREAK-030)
/// </summary>
internal sealed class TokenGapNormalizer
{
    #region Fields

    /// <summary>
    /// The end-of-line sequence to emit when inserting line breaks
    /// </summary>
    private readonly string _endOfLine;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="endOfLine">The end-of-line sequence to emit when inserting line breaks</param>
    public TokenGapNormalizer(string endOfLine)
    {
        _endOfLine = endOfLine;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Moves a token owned directly by a syntax node onto its own line behind the previous token, even when the previous
    /// token lies outside that node, keeping every blank line of its gap (FMT-BREAK-030)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The containing node</param>
    /// <param name="token">The token that should start its own line</param>
    /// <param name="withToken">Function that updates the token on the owning node</param>
    /// <returns>The updated node</returns>
    /// <remarks>
    /// The previous token's trailing whitespace stays; the cleanup phase removes it (FMT-BREAK-029)
    /// </remarks>
    public TNode NormalizeGapBeforeOwnedToken<TNode>(TNode node,
                                                     SyntaxToken token,
                                                     Func<TNode, SyntaxToken, TNode> withToken)
        where TNode : SyntaxNode
    {
        return PlaceTokenOnOwnLine(node, token, withToken);
    }

    /// <summary>
    /// Moves a token onto its own line behind the previous token, keeping every blank line of its gap (FMT-BREAK-030)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The containing node</param>
    /// <param name="token">The token that should start its own line</param>
    /// <returns>The updated node</returns>
    /// <remarks>
    /// The previous token's trailing whitespace stays; the cleanup phase removes it (FMT-BREAK-029)
    /// </remarks>
    public TNode NormalizeGapBeforeToken<TNode>(TNode node,
                                                SyntaxToken token)
        where TNode : SyntaxNode
    {
        token = TokenLocator.GetCurrentToken(node, token);

        return PlaceTokenOnOwnLine(node, token, (owner, newToken) => owner.ReplaceToken(token, newToken));
    }

    /// <summary>
    /// Moves a token onto a line of its own when its line starts behind other content (SHARED-BLANK-008). The token's line
    /// begins with the first content in front of it on that line: the token itself, or a comment glued to it, such as a
    /// delimited documentation comment (<c>/** */</c>) or a comment that starts its line above the token; a multi-line
    /// comment belongs to the line it starts on. That line starts behind a <c>//</c> comment, a <c>///</c> comment, a
    /// directive, or an end-of-line trivia, but not behind the last line of a multi-line comment or the previous token. A
    /// token whose line starts that way stays where it is. Otherwise the line break goes in front of that first content, so
    /// the token and every comment glued to it start the new line together, while every comment that trailed the previous
    /// token stays on that token's line
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The containing node</param>
    /// <param name="token">The token that should start its own line</param>
    /// <returns>The updated node</returns>
    /// <remarks>
    /// The previous token's trailing whitespace stays; the cleanup phase removes it (FMT-BREAK-029)
    /// </remarks>
    public TNode EnsureTokenStartsLine<TNode>(TNode node,
                                              SyntaxToken token)
        where TNode : SyntaxNode
    {
        token = TokenLocator.GetCurrentToken(node, token);

        if (token.IsMissing
            || TokenContainmentUtilities.ContainsToken(node, token) == false
            || TokenLocator.TryGetPreviousToken(node, token, out _) == false)
        {
            return node;
        }

        var newToken = StartLineOfToken(token);

        return newToken == token
                   ? node
                   : node.ReplaceToken(token, newToken);
    }

    /// <summary>
    /// Creates a token whose line starts with it, or with the comments glued to it, as
    /// <see cref="EnsureTokenStartsLine{TNode}(TNode, SyntaxToken)"/> places it: a token whose line already starts behind
    /// a line break outside the text of a comment (SHARED-BLANK-008) is returned unchanged; otherwise a line break is
    /// inserted in front of the first content of the token's line in its leading trivia. The token is read with its
    /// previous token in the tree it belongs to, so the caller passes a token of the tree it rewrites and replaces it
    /// there, which lets a caller place several tokens in one rewrite
    /// </summary>
    /// <param name="token">The token that should start its own line; it must have a previous token</param>
    /// <returns>The placed token, or <paramref name="token"/> when its line already starts with it</returns>
    public SyntaxToken StartLineOfToken(SyntaxToken token)
    {
        var leadingTrivia = token.LeadingTrivia;
        var lineStartIndex = TriviaListUtilities.FindFirstContentIndexOnLine(leadingTrivia, leadingTrivia.Count);

        if (lineStartIndex < 0)
        {
            lineStartIndex = leadingTrivia.Count;
        }

        if (TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, lineStartIndex))
        {
            return token;
        }

        while (lineStartIndex > 0
               && leadingTrivia[lineStartIndex - 1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            lineStartIndex--;
        }

        return token.WithLeadingTrivia(leadingTrivia.Insert(lineStartIndex, SyntaxFactory.EndOfLine(_endOfLine)));
    }

    /// <summary>
    /// Moves a token onto its own line when no line break separates it from the previous token. A gap that already holds
    /// a line break is left as it is, together with its blank lines, which the blank-line phase decides after this phase (FMT-BREAK-030).
    /// The previous token's trailing trivia is never rewritten: the whitespace that ends it stays in front of the new line
    /// break, and the cleanup phase removes it (FMT-BREAK-029)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The containing node</param>
    /// <param name="token">The token that should start its own line</param>
    /// <param name="withToken">Function that updates the token on the owning node</param>
    /// <returns>The updated node</returns>
    private TNode PlaceTokenOnOwnLine<TNode>(TNode node,
                                             SyntaxToken token,
                                             Func<TNode, SyntaxToken, TNode> withToken)
        where TNode : SyntaxNode
    {
        token = TokenLocator.GetCurrentToken(node, token);

        if (token.IsMissing || TokenContainmentUtilities.ContainsToken(node, token) == false)
        {
            return node;
        }

        // A token with no predecessor (the first token of the formatted root) has no gap to place it in
        if (TokenLocator.TryGetPreviousToken(node, token, out var previousToken) == false)
        {
            return node;
        }

        if (TokenContainmentUtilities.ContainsToken(node, previousToken))
        {
            previousToken = TokenLocator.GetCurrentToken(node, previousToken);
        }

        if (TokenGapUtilities.HasLineBreakBetween(previousToken, token))
        {
            return node;
        }

        // Without a line break in the gap, the gap holds no blank line either; one line break in front of its trivia
        // moves the token, and every comment glued to it, onto a new line
        return withToken(node, token.WithLeadingTrivia(token.LeadingTrivia.Insert(0, SyntaxFactory.EndOfLine(_endOfLine))));
    }

    #endregion // Methods
}