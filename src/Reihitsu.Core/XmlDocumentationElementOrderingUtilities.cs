using System;
using System.Collections.Immutable;
using System.Linq;

using Microsoft.CodeAnalysis;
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
    /// Gets the canonical order rank of a tag name, compared exactly (SHARED-DOC-023)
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
    /// Gets the name in the start tag of an element, or the name of an empty element
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The name, or <see langword="null"/> if the node is no element</returns>
    public static XmlNameSyntax GetName(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlElementSyntax element => element.StartTag.Name,
                   XmlEmptyElementSyntax element => element.Name,
                   _ => null
               };
    }

    /// <summary>
    /// Gets the tag name of an XML node without its namespace prefix. Only a caller that accepts a tag in any letter case
    /// or namespace compares this name; every other one uses <see cref="GetDocumentationTagName"/>
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The tag name</returns>
    public static string GetTagName(XmlNodeSyntax node)
    {
        return GetName(node)?.LocalName.ValueText ?? string.Empty;
    }

    /// <summary>
    /// Gets the name by which an element is a documentation element. This is the one owner of which elements are: a
    /// documentation element has no namespace prefix and lies in no XML namespace, and its name is compared
    /// case-sensitively (SHARED-DOC-023)
    /// </summary>
    /// <param name="node">XML node</param>
    /// <param name="isParentInNamespace">Whether the element around the node lies in a default XML namespace; <see langword="false"/> at the top level</param>
    /// <returns>The tag name as written, or <see langword="null"/> if the node is no element or belongs to an XML namespace</returns>
    public static string GetDocumentationTagName(XmlNodeSyntax node, bool isParentInNamespace)
    {
        return GetName(node) is { Prefix: null } name
               && IsInDefaultNamespace(node, isParentInNamespace) == false
                   ? name.LocalName.ValueText
                   : null;
    }

    /// <summary>
    /// Determines whether an element lies in a default XML namespace
    /// </summary>
    /// <param name="node">Element</param>
    /// <param name="isParentInNamespace">Whether the element around it lies in a default XML namespace</param>
    /// <returns><see langword="true"/> if the innermost default namespace declaration is not empty</returns>
    public static bool IsInDefaultNamespace(XmlNodeSyntax node, bool isParentInNamespace)
    {
        var attributes = node switch
                         {
                             XmlElementSyntax element => element.StartTag.Attributes,
                             XmlEmptyElementSyntax element => element.Attributes,
                             _ => default
                         };

        foreach (var attribute in attributes)
        {
            if (attribute is XmlTextAttributeSyntax { Name: { Prefix: null, LocalName.Text: "xmlns" } } declaration)
            {
                return declaration.TextTokens.Any(static token => token.Span.IsEmpty == false);
            }
        }

        return isParentInNamespace;
    }

    #endregion // Methods
}