using System.Collections.Generic;
using System.Globalization;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Rewriter;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// Marks the constructs whose line breaks the wrap by width wrote and the line-break phase joins when an author wrote them:
/// an <c>orderby</c> clause (FMT-BREAK-088) and a <c>for</c> statement, for the line breaks in its header (FMT-BREAK-099). The
/// phase keeps the line breaks of a marked construct when the phases run again. The mark is an annotation, which every phase
/// keeps (FMT-PIPE-022), with the number of line breaks the construct had to keep in any case; it never leaves the formatter
/// </summary>
internal static class WidthWrapMarks
{
    #region Constants

    /// <summary>
    /// Annotation kind that marks a construct
    /// </summary>
    private const string AnnotationKind = "Reihitsu.WidthWrap";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Determines whether a node is a construct that carries a mark once the wrap by width broke it
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node is one</returns>
    public static bool IsMarkable(SyntaxNode node)
    {
        return node is OrderByClauseSyntax or ForStatementSyntax;
    }

    /// <summary>
    /// Marks a construct
    /// </summary>
    /// <param name="node">The construct</param>
    /// <param name="keptLineBreaks">The number of line breaks in the construct that the phases do not join, before the wrap by width breaks it</param>
    /// <returns>The marked construct; one that is marked already keeps its mark</returns>
    public static SyntaxNode Mark(SyntaxNode node, int keptLineBreaks)
    {
        return IsMarked(node)
                   ? node
                   : node.WithAdditionalAnnotations(new SyntaxAnnotation(AnnotationKind, keptLineBreaks.ToString(CultureInfo.InvariantCulture)));
    }

    /// <summary>
    /// Removes the mark of a construct
    /// </summary>
    /// <param name="node">The construct</param>
    /// <returns>The construct without a mark</returns>
    public static SyntaxNode Unmark(SyntaxNode node)
    {
        return node.WithoutAnnotations(AnnotationKind);
    }

    /// <summary>
    /// Gets the number of line breaks a marked construct held that the phases do not join, when the wrap by width broke it
    /// </summary>
    /// <param name="node">The marked construct</param>
    /// <returns>The number</returns>
    public static int GetKeptLineBreaks(SyntaxNode node)
    {
        return int.Parse(node.GetAnnotations(AnnotationKind).First().Data, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Determines whether a construct is marked
    /// </summary>
    /// <param name="node">The construct</param>
    /// <returns><see langword="true"/> if the construct is marked</returns>
    public static bool IsMarked(SyntaxNode node)
    {
        return node.HasAnnotations(AnnotationKind);
    }

    /// <summary>
    /// Gets the marked constructs of a tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>The marked constructs</returns>
    public static IEnumerable<SyntaxNode> GetMarked(SyntaxNode root)
    {
        return root.GetAnnotatedNodes(AnnotationKind);
    }

    /// <summary>
    /// Removes the marks of every construct of a tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>The root without marks</returns>
    public static SyntaxNode UnmarkAll(SyntaxNode root)
    {
        return GetMarked(root).Any()
                   ? TokenRewriter.RewriteTokensAndNodes(root,
                                                         static token => token,
                                                         static (_, rewritten) => IsMarkable(rewritten) ? Unmark(rewritten) : rewritten)
                   : root;
    }

    #endregion // Methods
}