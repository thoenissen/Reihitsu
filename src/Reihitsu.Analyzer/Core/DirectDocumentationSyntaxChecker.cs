using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Performs direct XML documentation syntax inspection without semantic expansion
/// </summary>
internal static class DirectDocumentationSyntaxChecker
{
    #region Fields

    /// <summary>
    /// Tag names whose content illustrates usage instead of documenting the member
    /// </summary>
    private static readonly HashSet<string> _sampleTagNames = [
                                                                  with(StringComparer.OrdinalIgnoreCase),
                                                                  "code",
                                                                  "example"
                                                              ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Gets the first XML documentation comment that documents the declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>The documentation comment, when present</returns>
    internal static DocumentationCommentTriviaSyntax GetDocumentationComment(SyntaxNode declaration)
    {
        return GetDocumentationComments(declaration).FirstOrDefault();
    }

    /// <summary>
    /// Gets every XML documentation comment that documents the declaration, in source order
    /// (<see cref="DocumentingCommentUtilities.GetDocumentingComments"/>)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>The documentation comments; empty when the declaration has none</returns>
    internal static ImmutableArray<DocumentationCommentTriviaSyntax> GetDocumentationComments(SyntaxNode declaration)
    {
        return DocumentingCommentUtilities.GetDocumentingComments(declaration.GetFirstToken());
    }

    /// <summary>
    /// Determines whether the declaration has a documentation comment
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns><see langword="true"/> if at least one comment documents the declaration</returns>
    internal static bool HasDocumentationComment(SyntaxNode declaration)
    {
        return GetDocumentationComments(declaration).IsEmpty == false;
    }

    /// <summary>
    /// Gets the first top-level XML node with the specified tag name
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="tagName">Tag name</param>
    /// <returns>The matching node, when present</returns>
    internal static XmlNodeSyntax GetFirstDirectTag(DocumentationCommentTriviaSyntax documentationComment, string tagName)
    {
        return GetDirectTags(documentationComment, tagName).FirstOrDefault();
    }

    /// <summary>
    /// Gets every XML node with the specified tag name which documents the member itself, at the top level of the
    /// comment or nested in another element, in source order
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-024)</param>
    /// <returns>The matching nodes</returns>
    /// <remarks>
    /// This skips anything inside a <c>&lt;code&gt;</c> or <c>&lt;example&gt;</c> sample, where a tag illustrates
    /// usage instead of documenting the member. Rules whose fix removes the tags they find must use this method,
    /// otherwise the fix deletes sample text. Tags nested in prose such as <c>&lt;summary&gt;</c> or
    /// <c>&lt;remarks&gt;</c>, or in a tag of the same name, are returned — they document the member. Samples are not
    /// descended into, so no tag needs a walk over its ancestors and the time does not grow with the nesting depth
    /// of each tag
    /// </remarks>
    internal static IEnumerable<XmlNodeSyntax> GetDocumentingTags(DocumentationCommentTriviaSyntax documentationComment, string tagName)
    {
        return GetNestedTags(documentationComment, tagName, static (element, _) => IsSample(element));
    }

    /// <summary>
    /// Determines whether a documentation comment of the declaration holds the specified tag at any depth, samples included
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-024)</param>
    /// <returns><see langword="true"/> if the tag exists</returns>
    internal static bool HasNestedTag(SyntaxNode declaration, string tagName)
    {
        return GetDocumentationComments(declaration).Any(comment => GetNestedTags(comment, tagName, static (_, _) => false).Any());
    }

    /// <summary>
    /// Gets the XML nodes with the specified tag name in any letter case and with or without a namespace. Top-level nodes
    /// win; when the documentation comment has no top-level match the search falls back to nested nodes, including content
    /// inside samples
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="tagName">Tag name</param>
    /// <returns>Matching nodes</returns>
    internal static ImmutableArray<XmlNodeSyntax> GetTagsIncludingNested(DocumentationCommentTriviaSyntax documentationComment, string tagName)
    {
        bool HasLocalName(XmlNodeSyntax node)
        {
            return string.Equals(XmlDocumentationElementOrderingUtilities.GetTagName(node), tagName, StringComparison.OrdinalIgnoreCase);
        }

        var directNodes = documentationComment.Content
                                              .Where(HasLocalName)
                                              .ToImmutableArray();

        return directNodes.IsEmpty
                   ? documentationComment.DescendantNodes()
                                         .OfType<XmlNodeSyntax>()
                                         .Where(HasLocalName)
                                         .ToImmutableArray()
                   : directNodes;
    }

    /// <summary>
    /// Gets the top-level XML nodes with the specified tag name in source order
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-024)</param>
    /// <returns>Matching top-level nodes</returns>
    internal static IEnumerable<XmlNodeSyntax> GetDirectTags(DocumentationCommentTriviaSyntax documentationComment, string tagName)
    {
        return documentationComment.Content
                                   .Where(node => XmlDocumentationElementOrderingUtilities.GetDocumentationTagName(node, false) == tagName);
    }

    /// <summary>
    /// Gets the top-level XML nodes with the specified tag name in all documentation comments of the declaration, as if the
    /// comments were one (SHARED-DOC-027)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-024)</param>
    /// <returns>Matching top-level nodes in source order</returns>
    internal static ImmutableArray<XmlNodeSyntax> GetDirectTags(SyntaxNode declaration, string tagName)
    {
        return GetDocumentationComments(declaration).SelectMany(comment => GetDirectTags(comment, tagName))
                                                    .ToImmutableArray();
    }

    /// <summary>
    /// Gets the XML nodes at any depth, in source order, each with the name by which it is a documentation element. The nodes
    /// are visited from the outside to the inside, and the namespace an element puts its content in is handed down, so that no
    /// element reads its ancestors again. The pending nodes are kept in a stack instead of the call stack, because their
    /// nesting depth is not limited
    /// </summary>
    /// <param name="content">Content of a documentation comment, or of an element that lies in no default XML namespace</param>
    /// <param name="isSkipped">Determines from an element and its name whether its content is left out</param>
    /// <returns>The nodes; the name is <see langword="null"/> for a node that is no element or belongs to an XML namespace</returns>
    internal static IEnumerable<(XmlNodeSyntax Node, string TagName)> GetNestedNodes(SyntaxList<XmlNodeSyntax> content,
                                                                                     Func<XmlElementSyntax, string, bool> isSkipped)
    {
        var pendingNodes = new Stack<(XmlNodeSyntax Node, bool IsParentInNamespace)>();

        PushContent(pendingNodes, content, false);

        while (pendingNodes.Count > 0)
        {
            var (node, isParentInNamespace) = pendingNodes.Pop();
            var tagName = XmlDocumentationElementOrderingUtilities.GetDocumentationTagName(node, isParentInNamespace);

            yield return (node, tagName);

            if (node is XmlElementSyntax element
                && isSkipped(element, tagName) == false)
            {
                PushContent(pendingNodes,
                            element.Content,
                            DocumentationCommentUtilities.IsInDefaultNamespace(element, isParentInNamespace));
            }
        }
    }

    /// <summary>
    /// Gets the XML nodes with the specified tag name at any depth, in source order
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-024)</param>
    /// <param name="isSkipped">Determines from an element and its name whether its content is left out</param>
    /// <returns>Matching nodes</returns>
    private static IEnumerable<XmlNodeSyntax> GetNestedTags(DocumentationCommentTriviaSyntax documentationComment,
                                                            string tagName,
                                                            Func<XmlElementSyntax, string, bool> isSkipped)
    {
        return GetNestedNodes(documentationComment.Content, isSkipped).Where(nested => nested.TagName == tagName)
                                                                      .Select(static nested => nested.Node);
    }

    /// <summary>
    /// Adds the nodes of an XML content to the pending nodes, so that the first one is taken next
    /// </summary>
    /// <param name="pendingNodes">Pending nodes</param>
    /// <param name="content">Content of the documentation comment or of an element</param>
    /// <param name="isInNamespace">Whether the content lies in a default XML namespace</param>
    private static void PushContent(Stack<(XmlNodeSyntax Node, bool IsParentInNamespace)> pendingNodes,
                                    SyntaxList<XmlNodeSyntax> content,
                                    bool isInNamespace)
    {
        foreach (var node in Enumerable.Reverse(content))
        {
            pendingNodes.Push((node, isInNamespace));
        }
    }

    /// <summary>
    /// Determines whether the element is a code or example sample
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if the content of the element illustrates usage instead of documenting the member</returns>
    private static bool IsSample(XmlElementSyntax element)
    {
        return _sampleTagNames.Contains(XmlDocumentationElementOrderingUtilities.GetTagName(element));
    }

    #endregion // Methods
}