using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Threading;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Decides whether an element of a documentation comment has text (SHARED-DOC-010). This is the one owner of what counts as
/// text, for an element as it is written and for one as the compiler writes it
/// </summary>
internal static class DocumentationText
{
    #region Constants

    /// <summary>
    /// Name of the attribute that refers to a code element
    /// </summary>
    private const string CrefAttributeName = "cref";

    /// <summary>
    /// Tag name of the element that brings in the content of a file
    /// </summary>
    private const string IncludeTagName = "include";

    /// <summary>
    /// Tag name for XML documentation summaries
    /// </summary>
    private const string SummaryTagName = "summary";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Gets the top-level elements with the specified tag name that have no text, in all documentation comments of the declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-024)</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The elements without text in source order</returns>
    /// <remarks>
    /// The written content is judged first. Only for the elements without written text are the <c>&lt;include&gt;</c> elements in
    /// them expanded, all of them together
    /// </remarks>
    internal static ImmutableArray<XmlNodeSyntax> GetElementsWithoutText(MemberDeclarationSyntax declaration,
                                                                         string tagName,
                                                                         SemanticModel semanticModel,
                                                                         CancellationToken cancellationToken)
    {
        var candidates = new List<(XmlNodeSyntax Element, ImmutableArray<XmlNodeSyntax> Includes)>();

        foreach (var element in DirectDocumentationSyntaxChecker.GetDirectTags(declaration, tagName))
        {
            if (HasWrittenText(element, out var includes) == false)
            {
                candidates.Add((element, includes));
            }
        }

        var includedContents = XmlDocumentationExpander.GetIncludedContents(candidates.SelectMany(static candidate => candidate.Includes)
                                                                                      .ToImmutableArray(),
                                                                            semanticModel,
                                                                            cancellationToken);

        return candidates.Where(candidate => candidate.Includes.Any(include => HasText(includedContents[include])) == false)
                         .Select(static candidate => candidate.Element)
                         .ToImmutableArray();
    }

    /// <summary>
    /// Gets the elements a summary without text is reported on: each top-level <c>&lt;summary&gt;</c> element without text, and
    /// each top-level <c>&lt;include&gt;</c> element that brings one in, whatever other summaries the declaration has
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The <c>&lt;summary&gt;</c> elements, followed by the <c>&lt;include&gt;</c> elements</returns>
    internal static ImmutableArray<XmlNodeSyntax> GetSummariesWithoutText(MemberDeclarationSyntax declaration,
                                                                          SemanticModel semanticModel,
                                                                          CancellationToken cancellationToken)
    {
        return GetElementsWithoutText(declaration,
                                      SummaryTagName,
                                      semanticModel,
                                      cancellationToken).AddRange(GetIncludesOfSummaryWithoutText(declaration,
                                                                                                  semanticModel,
                                                                                                  cancellationToken));
    }

    /// <summary>
    /// Gets the top-level <c>&lt;include&gt;</c> elements that bring in a <c>&lt;summary&gt;</c> element without text at the top level
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The <c>&lt;include&gt;</c> elements in source order</returns>
    internal static ImmutableArray<XmlNodeSyntax> GetIncludesOfSummaryWithoutText(MemberDeclarationSyntax declaration,
                                                                                  SemanticModel semanticModel,
                                                                                  CancellationToken cancellationToken)
    {
        var includes = DirectDocumentationSyntaxChecker.GetDirectTags(declaration, IncludeTagName);
        var includedContents = XmlDocumentationExpander.GetIncludedContents(includes, semanticModel, cancellationToken);

        return includes.Where(include => includedContents[include]?.Elements(SummaryTagName)
                                                                  .Any(static summary => HasText(summary) == false) == true)
                       .ToImmutableArray();
    }

    /// <summary>
    /// Determines whether the content of an element has text, as the compiler writes it
    /// </summary>
    /// <param name="element">
    /// Element read with its white space, or <see langword="null"/> for an <c>&lt;include&gt;</c> element whose own XML is
    /// malformed, which counts as text
    /// </param>
    /// <returns><see langword="true"/> if anything in the content counts as text, at any depth</returns>
    internal static bool HasText(XElement element)
    {
        return element == null
               || element.DescendantNodes()
                         .Any(static node => node switch
                                             {
                                                 XText text => HasTextCharacter(text.Value),
                                                 XElement nested => StandsForText(nested.Name.Namespace == XNamespace.None
                                                                                      ? nested.Name.LocalName
                                                                                      : null,
                                                                                  nested.Attributes()
                                                                                        .Any(HasTextValue),
                                                                                  nested.Nodes().Any()),
                                                 _ => false
                                             });
    }

    /// <summary>
    /// Determines whether the content of an element has text, as it is written, apart from what its <c>&lt;include&gt;</c>
    /// elements bring in
    /// </summary>
    /// <param name="element">Element</param>
    /// <param name="includes">The <c>&lt;include&gt;</c> elements in the element, at any depth, when it has no written text</param>
    /// <returns><see langword="true"/> if anything outside the <c>&lt;include&gt;</c> elements counts as text</returns>
    private static bool HasWrittenText(XmlNodeSyntax element, out ImmutableArray<XmlNodeSyntax> includes)
    {
        includes = [];

        if (element is not XmlElementSyntax { Content: var content })
        {
            return false;
        }

        var foundIncludes = ImmutableArray.CreateBuilder<XmlNodeSyntax>();

        foreach (var (node, tagName) in DirectDocumentationSyntaxChecker.GetNestedNodes(content, static (_, tagName) => tagName == IncludeTagName))
        {
            if (tagName == IncludeTagName)
            {
                foundIncludes.Add(node);
            }
            else if (CountsAsText(node, tagName))
            {
                return true;
            }
        }

        includes = foundIncludes.ToImmutable();

        return false;
    }

    /// <summary>
    /// Determines whether a written node counts as text, apart from the nodes nested in it
    /// </summary>
    /// <param name="node">XML node</param>
    /// <param name="tagName">Name by which the node is a documentation element, or <see langword="null"/></param>
    /// <returns><see langword="true"/> if the node counts as text</returns>
    private static bool CountsAsText(XmlNodeSyntax node, string tagName)
    {
        return node switch
               {
                   XmlTextSyntax text => text.TextTokens.Any(static token => HasTextCharacter(token.ValueText)),
                   XmlCDataSectionSyntax section => section.TextTokens.Any(static token => HasTextCharacter(token.ValueText)),
                   XmlElementSyntax element => StandsForText(tagName, element.StartTag.Attributes.Any(HasTextValue), element.Content.Count > 0),
                   XmlEmptyElementSyntax element => StandsForText(tagName, element.Attributes.Any(HasTextValue), false),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether an element stands for text that is not written in it. The editor shows an attribute of a
    /// <c>&lt;see&gt;</c>, <c>&lt;seealso&gt;</c>, or <c>&lt;a&gt;</c> element only when nothing stands between its tags
    /// </summary>
    /// <param name="tagName">Name by which the element is a documentation element, or <see langword="null"/></param>
    /// <param name="hasTextValue">Whether the value of an attribute has a character that counts as text</param>
    /// <param name="hasContent">Whether anything stands between the tags of the element, white space included</param>
    /// <returns><see langword="true"/> if the element stands for text</returns>
    private static bool StandsForText(string tagName, bool hasTextValue, bool hasContent)
    {
        return tagName switch
               {
                   "inheritdoc" => true,
                   "paramref" or "typeparamref" => hasTextValue,
                   "see" or "seealso" or "a" => hasTextValue && hasContent == false,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the value of a written attribute has a character that counts as text. The parser keeps the part of a
    /// <c>cref</c> or <c>name</c> value that is no C# name as skipped tokens, which belong to the value as well.
    /// It reads a <c>cref</c> value as text exactly when the value is written with a prefix, such as <c>T:</c>; in front of every
    /// other one, such as <c>::</c>, the compiler writes the prefix itself
    /// </summary>
    /// <param name="attribute">Attribute</param>
    /// <returns><see langword="true"/> if the value has text</returns>
    private static bool HasTextValue(XmlAttributeSyntax attribute)
    {
        if (attribute is XmlTextAttributeSyntax { Name: { Prefix: null, LocalName.ValueText: CrefAttributeName } } prefixedCref)
        {
            return HasTextCharacter(GetCrefWithoutPrefix(string.Concat(prefixedCref.TextTokens.Select(static token => token.ValueText))));
        }

        return attribute.DescendantTokens(descendIntoTrivia: true)
                        .Any(token => token.SpanStart >= attribute.StartQuoteToken.Span.End
                                      && token.Span.End <= attribute.EndQuoteToken.SpanStart
                                      && HasTextCharacter(token.ValueText));
    }

    /// <summary>
    /// Determines whether the value of an attribute has a character that counts as text, as the compiler writes it
    /// </summary>
    /// <param name="attribute">Attribute</param>
    /// <returns><see langword="true"/> if the value has text</returns>
    private static bool HasTextValue(XAttribute attribute)
    {
        return HasTextCharacter(attribute.Name == CrefAttributeName
                                    ? GetCrefWithoutPrefix(attribute.Value)
                                    : attribute.Value);
    }

    /// <summary>
    /// Gets the part of a <c>cref</c> value behind its prefix, the first character and a colon. The editor does not show the prefix
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>The part behind the prefix, or the whole value when it has none; a colon is no first character of a prefix</returns>
    private static string GetCrefWithoutPrefix(string value)
    {
        var colonIndex = value.Length > 1 && char.IsSurrogatePair(value, 0) ? 2 : 1;

        return value.Length > colonIndex && value[0] != ':' && value[colonIndex] == ':'
                   ? value.Substring(colonIndex + 1)
                   : value;
    }

    /// <summary>
    /// Determines whether a text has a character that counts as text: a code point that is neither white space nor a format or
    /// control character
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns><see langword="true"/> if a character counts as text</returns>
    private static bool HasTextCharacter(string text)
    {
        // The category at the first unit of a surrogate pair is that of the code point, so the second unit is passed over
        for (var index = 0; index < text.Length; index += char.IsSurrogatePair(text, index) ? 2 : 1)
        {
            if (char.IsWhiteSpace(text, index) == false
                && CharUnicodeInfo.GetUnicodeCategory(text, index) is not (UnicodeCategory.Format or UnicodeCategory.Control))
            {
                return true;
            }
        }

        return false;
    }

    #endregion // Methods
}