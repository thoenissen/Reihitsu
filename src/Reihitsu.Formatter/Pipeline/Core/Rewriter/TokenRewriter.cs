using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Pipeline.Core.Rewriter;

/// <summary>
/// Rewrites every token of a node in one walk of its tree. A replacement call such as <c>ReplaceTokens</c> costs time
/// that grows with the square of its replacement set, so a phase that edits tokens anywhere in the file walks the tree
/// with this rewriter instead, at a cost that grows with the number of tokens. Like <c>ReplaceTokens</c> over
/// <c>DescendantTokens()</c>, it visits the tokens of the code in text order, never the tokens inside structured trivia
/// such as documentation comments and directives, and hands each rewrite the token of the input tree, so its position
/// and its neighbours are those of the input. A node rewrite, when given, receives every node of the input tree together
/// with the node its tokens' rewrites gave, in the same walk
/// </summary>
internal sealed class TokenRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The rewrite of one token
    /// </summary>
    private readonly Func<SyntaxToken, SyntaxToken> _rewrite;

    /// <summary>
    /// The rewrite of one node, or <see langword="null"/> when nodes are only rebuilt from their tokens
    /// </summary>
    private readonly Func<SyntaxNode, SyntaxNode, SyntaxNode> _rewriteNode;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="rewrite">The rewrite of one token</param>
    /// <param name="rewriteNode">The rewrite of one node, or <see langword="null"/></param>
    private TokenRewriter(Func<SyntaxToken, SyntaxToken> rewrite, Func<SyntaxNode, SyntaxNode, SyntaxNode> rewriteNode)
        : base(visitIntoStructuredTrivia: false)
    {
        _rewrite = rewrite;
        _rewriteNode = rewriteNode;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Rewrites every token of a node, each from the token of the input tree. A node in which no token changes is
    /// returned as it is
    /// </summary>
    /// <param name="root">The node whose tokens are rewritten</param>
    /// <param name="rewrite">The rewrite of one token; it receives the token of the input tree and returns its replacement</param>
    /// <returns>The node with every token replaced by its rewrite</returns>
    public static SyntaxNode RewriteTokens(SyntaxNode root, Func<SyntaxToken, SyntaxToken> rewrite)
    {
        return new TokenRewriter(rewrite, null).Visit(root);
    }

    /// <summary>
    /// Rewrites every token and every node of a node in one walk, each token from the token of the input tree and each
    /// node from the node of the input tree and the node rebuilt from its rewritten children
    /// </summary>
    /// <param name="root">The node whose tokens and nodes are rewritten</param>
    /// <param name="rewrite">The rewrite of one token; it receives the token of the input tree and returns its replacement</param>
    /// <param name="rewriteNode">The rewrite of one node; it receives the node of the input tree and the node rebuilt from its rewritten children, and returns the replacement</param>
    /// <returns>The node with every token and node replaced by its rewrite</returns>
    public static SyntaxNode RewriteTokensAndNodes(SyntaxNode root,
                                                   Func<SyntaxToken, SyntaxToken> rewrite,
                                                   Func<SyntaxNode, SyntaxNode, SyntaxNode> rewriteNode)
    {
        return new TokenRewriter(rewrite, rewriteNode).Visit(root);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        var rewritten = base.Visit(node);

        return _rewriteNode == null || node == null
                   ? rewritten
                   : _rewriteNode(node, rewritten);
    }

    #endregion // CSharpSyntaxVisitor

    #region CSharpSyntaxRewriter

    /// <inheritdoc/>
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        return _rewrite(token);
    }

    #endregion // CSharpSyntaxRewriter
}