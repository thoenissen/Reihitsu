using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// Marks the <c>orderby</c> clauses the wrap by width broke, so that the line-break phase keeps the line breaks between their
/// orderings when the phases run again, although it joins the same line breaks when an author wrote them (FMT-BREAK-088). The
/// mark is an annotation, which every phase keeps (FMT-PIPE-022); it never leaves the formatter
/// </summary>
internal static class WrappedOrderByClauses
{
    #region Constants

    /// <summary>
    /// Annotation kind that marks a clause
    /// </summary>
    private const string AnnotationKind = "Reihitsu.WrappedOrderByClause";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Marks a clause
    /// </summary>
    /// <param name="clause">The clause</param>
    /// <returns>The marked clause</returns>
    public static SyntaxNode Mark(SyntaxNode clause)
    {
        return clause.WithAdditionalAnnotations(new SyntaxAnnotation(AnnotationKind));
    }

    /// <summary>
    /// Removes the mark of a clause
    /// </summary>
    /// <param name="clause">The clause</param>
    /// <returns>The clause without a mark</returns>
    public static SyntaxNode Unmark(SyntaxNode clause)
    {
        return clause.WithoutAnnotations(AnnotationKind);
    }

    /// <summary>
    /// Determines whether a clause is marked
    /// </summary>
    /// <param name="clause">The clause</param>
    /// <returns><see langword="true"/> if the clause is marked</returns>
    public static bool IsMarked(OrderByClauseSyntax clause)
    {
        return clause.HasAnnotations(AnnotationKind);
    }

    /// <summary>
    /// Gets the marked clauses of a tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>The marked clauses</returns>
    public static IEnumerable<SyntaxNode> GetMarked(SyntaxNode root)
    {
        return root.GetAnnotatedNodes(AnnotationKind);
    }

    /// <summary>
    /// Removes the marks of every clause of a tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>The root without marks</returns>
    public static SyntaxNode UnmarkAll(SyntaxNode root)
    {
        return root.ReplaceNodes(GetMarked(root), static (_, clause) => Unmark(clause));
    }

    #endregion // Methods
}