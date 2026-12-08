using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Core.Rewriter;

/// <summary>
/// A rewriter that changes the tokens of the tree, a structural transform or the switch-case braces, and leaves every part
/// that keeps its code in the layout-only mode as it is (FMT-PIPE-035): it neither visits nor changes a node of such a part,
/// so it neither adds, removes, nor moves a token, a node, or a trivia inside the part
/// </summary>
internal abstract class KeptPartSkippingRewriter : CSharpSyntaxRewriter
{
    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        return node != null && KeptParts.IsKeptNode(node)
                   ? node
                   : base.Visit(node);
    }

    #endregion // CSharpSyntaxVisitor
}