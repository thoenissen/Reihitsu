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
    /// Creates a token that starts a line: a token that a line break already separates from the previous token
    /// (SHARED-BLANK-008) is returned unchanged; otherwise a line break is inserted in front of its leading trivia, so the
    /// token starts the new line together with every comment glued to it, while every comment that trailed the previous token
    /// stays on that token's line. Only the token changes, which lets a caller place several tokens in one rewrite
    /// </summary>
    /// <param name="previousToken">The token in front of the gap</param>
    /// <param name="token">The token that should start its own line</param>
    /// <returns>The placed token, or <paramref name="token"/> when a line break already stands in the gap</returns>
    public SyntaxToken StartLineOfToken(SyntaxToken previousToken, SyntaxToken token)
    {
        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
                   ? token
                   : token.WithLeadingTrivia(token.LeadingTrivia.Insert(0, SyntaxFactory.EndOfLine(_endOfLine)));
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

        var newToken = StartLineOfToken(previousToken, token);

        return newToken == token
                   ? node
                   : withToken(node, newToken);
    }

    #endregion // Methods
}