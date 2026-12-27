using System;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// Shared helpers describing which XML elements are documentation elements and the canonical order of the
/// top-level ones. The helpers are reused by the XML documentation analyzers and their code fixes so that both
/// rely on the same definitions without one assembly reaching into the other's internals
/// </summary>
public static class XmlDocumentationElementOrderingUtilities
{
    #region Fields

    /// <summary>
    /// Rank used for XML documentation elements that are not part of the canonical order
    /// </summary>
    public const int UnknownElementRank = int.MaxValue;

    /// <summary>
    /// Canonical order of the top-level XML documentation elements
    /// </summary>
    public static readonly ImmutableArray<string> CanonicalElementOrder = [
                                                                              "inheritdoc",
                                                                              "include",
                                                                              "summary",
                                                                              "typeparam",
                                                                              "param",
                                                                              "returns",
                                                                              "value",
                                                                              "exception",
                                                                              "permission",
                                                                              "example",
                                                                              "remarks",
                                                                              "seealso"
                                                                          ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Gets the canonical order rank of a tag name, compared exactly (SHARED-DOC-024)
    /// </summary>
    /// <param name="tagName">Tag name</param>
    /// <returns>The zero-based rank, or <see cref="UnknownElementRank"/> when the element is not part of the canonical order</returns>
    public static int GetCanonicalElementRank(string tagName)
    {
        for (var index = 0; index < CanonicalElementOrder.Length; index++)
        {
            if (string.Equals(CanonicalElementOrder[index], tagName, StringComparison.Ordinal))
            {
                return index;
            }
        }

        return UnknownElementRank;
    }

    /// <summary>
    /// Gets the canonical order rank of a top-level XML node
    /// </summary>
    /// <param name="node">XML node at the top level of a documentation comment</param>
    /// <returns>The zero-based rank, or <see cref="UnknownElementRank"/> when the node is no element of the canonical order</returns>
    public static int GetCanonicalElementRank(XmlNodeSyntax node)
    {
        return GetCanonicalElementRank(GetDocumentationTagName(node, false));
    }

    /// <summary>
    /// Gets the tag name of an XML node without its namespace prefix. Only a caller that accepts a tag in any letter case
    /// or namespace compares this name; every other one uses <see cref="GetDocumentationTagName"/>
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The tag name</returns>
    public static string GetTagName(XmlNodeSyntax node)
    {
        return DocumentationCommentUtilities.GetElementName(node)?.LocalName.ValueText ?? string.Empty;
    }

    /// <summary>
    /// Gets the name by which an element is a documentation element (SHARED-DOC-024): the element is in no XML namespace, and
    /// a caller compares the name case-sensitively
    /// </summary>
    /// <param name="node">XML node</param>
    /// <param name="isParentInNamespace">Whether the element around the node lies in a default XML namespace; <see langword="false"/> at the top level</param>
    /// <returns>The tag name as written, or <see langword="null"/> if the node is no element or belongs to an XML namespace</returns>
    public static string GetDocumentationTagName(XmlNodeSyntax node, bool isParentInNamespace)
    {
        var isInDefaultNamespace = DocumentationCommentUtilities.IsInDefaultNamespace(node, isParentInNamespace);

        return DocumentationCommentUtilities.IsInXmlNamespace(node, isInDefaultNamespace)
                   ? null
                   : DocumentationCommentUtilities.GetElementName(node)?.LocalName.ValueText;
    }

    #endregion // Methods
}