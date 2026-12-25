using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Places braces, contained blocks, and accessors on their own lines during line-break formatting
/// </summary>
internal sealed class BracePlacer
{
    #region Fields

    /// <summary>
    /// The gap normalizer used to adjust line breaks before brace tokens
    /// </summary>
    private readonly TokenGapNormalizer _gapNormalizer;

    /// <summary>
    /// The end-of-line sequence to emit when inserting line breaks
    /// </summary>
    private readonly string _endOfLine;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="gapNormalizer">The gap normalizer used to adjust line breaks before brace tokens</param>
    /// <param name="endOfLine">The end-of-line sequence to emit when inserting line breaks</param>
    public BracePlacer(TokenGapNormalizer gapNormalizer,
                       string endOfLine)
    {
        _gapNormalizer = gapNormalizer;
        _endOfLine = endOfLine;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Ensures an opening brace is on its own line by prepending an end-of-line trivia if missing.
    /// Also ensures the closing brace is on its own line
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the braces</typeparam>
    /// <param name="node">The node containing the braces</param>
    /// <param name="getOpenBrace">Selects the open brace token from the current node</param>
    /// <param name="withOpenBrace">Function to replace the open brace on the node</param>
    /// <param name="getCloseBrace">Selects the close brace token from the current node</param>
    /// <param name="withCloseBrace">Function to replace the close brace on the node</param>
    /// <returns>The node with braces placed on their own lines</returns>
    public TNode EnsureBraceOnOwnLine<TNode>(TNode node,
                                             Func<TNode, SyntaxToken> getOpenBrace,
                                             Func<TNode, SyntaxToken, TNode> withOpenBrace,
                                             Func<TNode, SyntaxToken> getCloseBrace,
                                             Func<TNode, SyntaxToken, TNode> withCloseBrace)
        where TNode : SyntaxNode
    {
        // The open brace is normalized first, while the node is still attached and its preceding
        // token (which may live outside this node, such as a parameter list's close parenthesis)
        // is reachable. The close brace is then re-selected from the updated node so its edit uses
        // the current token positions instead of a stale SpanStart captured before the open-brace
        // edit reflowed the tree. Re-selecting avoids matching the wrong brace (for example an inner
        // accessor brace) when a leading using directive pushes the absolute offsets across a line.
        var openBrace = getOpenBrace(node);

        if (openBrace.IsMissing == false)
        {
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, openBrace, withOpenBrace);
        }

        var closeBrace = getCloseBrace(node);

        if (closeBrace.IsMissing == false)
        {
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, closeBrace, withCloseBrace);
        }

        return node;
    }

    /// <summary>
    /// Ensures the first token after an opening brace is on a new line. The open brace's trailing whitespace stays; the
    /// cleanup phase removes it (FMT-BREAK-029)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type</typeparam>
    /// <param name="node">The node containing the opening brace</param>
    /// <param name="openBrace">The opening brace token</param>
    /// <returns>The node with the first content token on a new line</returns>
    public TNode EnsureFirstContentOnNewLine<TNode>(TNode node,
                                                    SyntaxToken openBrace)
        where TNode : SyntaxNode
    {
        if (openBrace.IsMissing)
        {
            return node;
        }

        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(openBrace);

        if (nextToken == default || nextToken.IsMissing)
        {
            return node;
        }

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(nextToken))
        {
            return node;
        }

        if (LineBreakTriviaUtilities.HasTrailingEndOfLine(openBrace))
        {
            return node;
        }

        return LineBreakTriviaUtilities.MoveTokenToNewLine(node, nextToken, _endOfLine);
    }

    /// <summary>
    /// Ensures a token starts its own line, without disturbing how many blank lines precede it.
    /// Used for a statement keyword that chains directly from a preceding block's closing brace
    /// (<c>else</c>, <c>catch</c>, <c>finally</c>, or a <c>do</c> statement's <c>while</c>), where the
    /// token is owned by a different node than the block whose brace precedes it, so the gap
    /// normalizer — scoped to the block itself — cannot reach it
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The node containing the token</param>
    /// <param name="token">The token to ensure starts its own line</param>
    /// <returns>The node with the token moved to its own line, or unchanged if it already starts one</returns>
    public TNode EnsureTokenStartsOwnLine<TNode>(TNode node,
                                                 SyntaxToken token)
        where TNode : SyntaxNode
    {
        if (token.IsMissing || LineBreakTriviaUtilities.HasLeadingEndOfLine(token))
        {
            return node;
        }

        return LineBreakTriviaUtilities.MoveTokenToNewLine(node, token, _endOfLine);
    }

    /// <summary>
    /// Normalizes a brace pair owned by a declaration (open brace on its own line, first content on
    /// a new line, and close brace on its own line)
    /// </summary>
    /// <typeparam name="TNode">The owning syntax node type</typeparam>
    /// <param name="node">The node owning the braces</param>
    /// <param name="getOpenBrace">Selects the open brace token from the current node</param>
    /// <param name="getCloseBrace">Selects the close brace token from the current node</param>
    /// <returns>The node with normalized braces</returns>
    /// <remarks>
    /// The normalization runs on the owning declaration rather than on the braced node itself,
    /// because the token preceding the open brace lives outside that node. A rewriter that visits
    /// the braced node alone receives a detached node whenever one of its descendants changed
    /// during the same pass, so the anchor cannot be resolved and the brace stays put. Each token is
    /// re-selected from the current node between steps, because every step returns a new node. The whitespace that ends
    /// the line in front of either brace stays; the cleanup phase removes it (FMT-BREAK-029).
    /// </remarks>
    public TNode NormalizeOwnedBraces<TNode>(TNode node,
                                             Func<TNode, SyntaxToken> getOpenBrace,
                                             Func<TNode, SyntaxToken> getCloseBrace)
        where TNode : SyntaxNode
    {
        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node,
                                                           getOpenBrace(node),
                                                           (owner, openBrace) => owner.ReplaceToken(getOpenBrace(owner), openBrace));
        node = EnsureFirstContentOnNewLine(node, getOpenBrace(node));
        node = _gapNormalizer.NormalizeGapBeforeToken(node, getCloseBrace(node));

        return node;
    }

    /// <summary>
    /// Ensures every accessor after the first starts its own line
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the accessor list</typeparam>
    /// <param name="node">The node containing the accessor list</param>
    /// <param name="getAccessorList">Selects the accessor list from the current node</param>
    /// <returns>The node with every accessor starting its own line</returns>
    /// <remarks>
    /// The line break is placed before the accessor's first token, so attribute lists and modifiers move
    /// together with their accessor. Only a gap without any line break is changed: a comment on the same line
    /// stays trailing the previous accessor, and a gap that already contains a line break — including its
    /// blank lines — is left alone. The first accessor is placed by <see cref="EnsureFirstContentOnNewLine"/>
    /// </remarks>
    public TNode EnsureAccessorsStartOnSeparateLines<TNode>(TNode node,
                                                            Func<TNode, AccessorListSyntax> getAccessorList)
        where TNode : SyntaxNode
    {
        for (var accessorIndex = 1; accessorIndex < getAccessorList(node).Accessors.Count; accessorIndex++)
        {
            var accessors = getAccessorList(node).Accessors;
            var previousToken = accessors[accessorIndex - 1].GetLastToken();
            var currentToken = accessors[accessorIndex].GetFirstToken();

            if (TokenGapUtilities.HasLineBreakBetween(previousToken, currentToken) == false)
            {
                node = _gapNormalizer.NormalizeGapBeforeToken(node, currentToken);
            }
        }

        return node;
    }

    /// <summary>
    /// Normalizes brace placement for a block contained by a parent syntax node
    /// </summary>
    /// <typeparam name="TNode">The parent syntax node type</typeparam>
    /// <param name="node">The parent node that contains the block</param>
    /// <param name="block">The contained block</param>
    /// <returns>The updated parent node</returns>
    public TNode NormalizeContainedBlock<TNode>(TNode node,
                                                BlockSyntax block)
        where TNode : SyntaxNode
    {
        return NormalizeContainedBlock(node, block, _gapNormalizer.NormalizeGapBeforeToken);
    }

    /// <summary>
    /// Normalizes brace placement for a block contained by a parent syntax node that decides itself where the opening brace goes
    /// </summary>
    /// <typeparam name="TNode">The parent syntax node type</typeparam>
    /// <param name="node">The parent node that contains the block</param>
    /// <param name="block">The contained block</param>
    /// <param name="placeOpenBrace">Places the block's opening brace in the current parent node</param>
    /// <returns>The updated parent node</returns>
    public TNode NormalizeContainedBlock<TNode>(TNode node,
                                                BlockSyntax block,
                                                Func<TNode, SyntaxToken, TNode> placeOpenBrace)
        where TNode : SyntaxNode
    {
        // Each edit shifts the positions of later tokens, so the block (and its brace tokens) are
        // re-resolved through an annotation before every step to keep operating on the current tree.
        var blockAnnotation = new SyntaxAnnotation();

        node = node.ReplaceNode(block, block.WithAdditionalAnnotations(blockAnnotation));

        block = TokenLocator.GetAnnotatedNode<BlockSyntax>(node, blockAnnotation);
        node = placeOpenBrace(node, block.OpenBraceToken);

        block = TokenLocator.GetAnnotatedNode<BlockSyntax>(node, blockAnnotation);
        node = EnsureFirstContentOnNewLine(node, block.OpenBraceToken);

        block = TokenLocator.GetAnnotatedNode<BlockSyntax>(node, blockAnnotation);
        node = _gapNormalizer.NormalizeGapBeforeToken(node, block.CloseBraceToken);

        block = TokenLocator.GetAnnotatedNode<BlockSyntax>(node, blockAnnotation);

        return node.ReplaceNode(block, block.WithoutAnnotations(blockAnnotation));
    }

    #endregion // Methods
}