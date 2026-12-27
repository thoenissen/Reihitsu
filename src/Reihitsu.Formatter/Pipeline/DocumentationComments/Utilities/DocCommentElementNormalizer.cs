using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;

/// <summary>
/// The element-building half of the documentation-comment phase. It decides whether a single XML
/// element needs normalizing and rebuilds it in collapsed or expanded form, preserving the inline
/// content. Locating candidates inside the comment and fixing the <c>///</c> line prefixes belongs to
/// <see cref="DocumentationCommentFormattingPhase"/>
/// </summary>
internal static class DocCommentElementNormalizer
{
    #region Methods

    /// <summary>
    /// Gets the elements of a documentation comment whose lines the formatter decides, in document order: the elements with an
    /// end tag and those that consist of one tag, but neither the inline elements nor the elements inside a
    /// <c>&lt;code&gt;</c> element. The elements are visited from the outside to the inside, and whether they lie in a default XML
    /// namespace is handed down, so that no element reads its ancestors. The pending elements are kept in a stack instead of
    /// the call stack, because their nesting depth is not limited
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <returns>The elements whose lines the formatter decides</returns>
    public static IEnumerable<XmlNodeSyntax> GetLaidOutElements(DocumentationCommentTriviaSyntax documentationComment)
    {
        var pendingElements = new Stack<(XmlNodeSyntax Element, bool IsParentInDefaultNamespace)>();

        PushElements(pendingElements, documentationComment.Content, false);

        while (pendingElements.Count > 0)
        {
            var (node, isParentInDefaultNamespace) = pendingElements.Pop();
            var isInDefaultNamespace = DocumentationCommentUtilities.IsInDefaultNamespace(node, isParentInDefaultNamespace);
            var isInXmlNamespace = DocumentationCommentUtilities.IsInXmlNamespace(node, isInDefaultNamespace);

            if (DocumentationCommentUtilities.IsInlineElement(node, isInXmlNamespace) == false)
            {
                yield return node;
            }

            if (node is XmlElementSyntax element
                && (isInXmlNamespace || HasCodeName(element) == false))
            {
                PushElements(pendingElements, element.Content, isInDefaultNamespace);
            }
        }
    }

    /// <summary>
    /// Determines whether the specified element requires normalization: a summary whose end tag starts less than two lines
    /// below the end of its start tag, or an element that is not on one line and whose content shares a line with one of its
    /// tags
    /// </summary>
    /// <param name="element">Element whose lines the formatter decides (see <see cref="GetLaidOutElements"/>)</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if the element requires normalization</returns>
    public static bool RequiresNormalization(XmlElementSyntax element, SourceText sourceText)
    {
        return (DocumentationCommentUtilities.IsSummaryElement(element) && SpansAtLeastThreeLines(element, sourceText) == false)
               || NeedsLineAlignmentNormalization(element, sourceText);
    }

    /// <summary>
    /// Determines whether the start tag or the end tag of an element spans lines
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if one of the two tags ends on a later line than it begins</returns>
    public static bool HasTagSpanningLines(XmlElementSyntax element, SourceText sourceText)
    {
        return GetLineNumber(sourceText, element.StartTag.Span.Start) != GetLineNumber(sourceText, element.StartTag.Span.End)
               || GetLineNumber(sourceText, element.EndTag.Span.Start) != GetLineNumber(sourceText, element.EndTag.Span.End);
    }

    /// <summary>
    /// Builds the normalized text for the specified element: on one line when its only content line starts beside the start
    /// tag and the element is no summary, otherwise with the content and the end tag on lines of their own. No line of the
    /// text ends in whitespace, a line of the start tag or of a nested element included (FMT-DOC-011)
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="endOfLine">The detected line ending, written between the lines of an expanded element</param>
    /// <param name="indentation">Indentation of the line on which the start tag begins, as that line is laid out; empty by default</param>
    /// <returns>The normalized element text</returns>
    public static string BuildReplacement(XmlElementSyntax element, SourceText sourceText, string endOfLine, string indentation = "")
    {
        var documentationPrefix = DocumentationCommentUtilities.GetContinuationPrefix(sourceText,
                                                                                      sourceText.Lines.GetLineFromPosition(element.StartTag.Span.Start));
        var contentLines = GetElementContentLines(element, sourceText, documentationPrefix);
        var startsBesideStartTag = DocumentationCommentUtilities.GetContentSpan(element) is { } contentSpan
                                   && GetLineNumber(sourceText, contentSpan.Start) == GetLineNumber(sourceText, element.StartTag.Span.End);

        if (startsBesideStartTag
            && contentLines.Count == 1
            && DocumentationCommentUtilities.IsSummaryElement(element) == false)
        {
            return LineEndingUtilities.TrimLineEnds($"{sourceText.ToString(element.StartTag.Span)}{contentLines[0]}{sourceText.ToString(element.EndTag.Span)}");
        }

        if (startsBesideStartTag)
        {
            contentLines[0] = $"{indentation}{contentLines[0]}";
        }

        return LineEndingUtilities.TrimLineEnds(BuildExpandedElement(element, sourceText, endOfLine, contentLines, documentationPrefix, indentation));
    }

    /// <summary>
    /// Gets the indentation, as written, of the line on which the specified element begins: the white space between the
    /// separator behind the line's <c>///</c> and the first other character. The exterior is looked up inside the comment, so
    /// slashes in code in front of the comment are not mistaken for it
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The indentation, or an empty string when the line has no documentation exterior</returns>
    public static string GetLineIndentation(XmlNodeSyntax element, SourceText sourceText)
    {
        var line = sourceText.Lines.GetLineFromPosition(element.SpanStart);
        var commentStart = element.FirstAncestorOrSelf<DocumentationCommentTriviaSyntax>()?.FullSpan.Start ?? line.Start;
        var lineText = sourceText.ToString(TextSpan.FromBounds(Math.Max(line.Start, commentStart), line.End));
        var exteriorIndex = lineText.IndexOf(DocumentationCommentUtilities.DocumentationExterior, StringComparison.Ordinal);

        if (exteriorIndex < 0)
        {
            return string.Empty;
        }

        var suffix = lineText.Substring(exteriorIndex + DocumentationCommentUtilities.DocumentationExterior.Length);
        var content = DocumentationCommentUtilities.NormalizeExteriorSuffix(suffix).Substring(1);

        return content.Substring(0, content.Length - content.TrimStart().Length);
    }

    /// <summary>
    /// Builds a multi-line form of the XML documentation element
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="lineBreak">The detected line ending, written between the lines of the element</param>
    /// <param name="contentLines">Content lines, each with its indentation</param>
    /// <param name="documentationPrefix">Documentation prefix for continuation lines</param>
    /// <param name="endTagIndentation">Indentation of the end tag behind the documentation prefix</param>
    /// <returns>The multi-line element text, in which a line may still end in whitespace</returns>
    private static string BuildExpandedElement(XmlElementSyntax element,
                                               SourceText sourceText,
                                               string lineBreak,
                                               List<string> contentLines,
                                               string documentationPrefix,
                                               string endTagIndentation)
    {
        var formattedContentLines = contentLines.Select(obj => $"{documentationPrefix}{obj}");

        return $"{sourceText.ToString(element.StartTag.Span)}{lineBreak}{string.Join(lineBreak, formattedContentLines)}{lineBreak}{documentationPrefix}{endTagIndentation}{sourceText.ToString(element.EndTag.Span)}";
    }

    /// <summary>
    /// Extracts normalized element content lines while preserving inline XML content and the
    /// significant indentation found inside elements such as <c>&lt;code&gt;</c>. The first line starts behind the start tag,
    /// so it has no documentation exterior and slashes at its start are content
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="documentationPrefix">Documentation prefix for continuation lines</param>
    /// <returns>The normalized content lines</returns>
    private static List<string> GetElementContentLines(XmlElementSyntax element, SourceText sourceText, string documentationPrefix)
    {
        var contentSpan = TextSpan.FromBounds(element.StartTag.Span.End, element.EndTag.Span.Start);
        var rawContent = LineEndingUtilities.TrimLineEnds(sourceText.ToString(contentSpan));
        var rawLines = LineEndingUtilities.SplitLines(rawContent);
        var contentLines = rawLines.Select((rawLine, index) => index == 0
                                                                   ? rawLine.TrimStart()
                                                                   : StripDocumentationPrefix(rawLine, documentationPrefix))
                                   .ToList();

        var firstContentLineIndex = contentLines.FindIndex(obj => string.IsNullOrWhiteSpace(obj) == false);

        if (firstContentLineIndex < 0)
        {
            return [string.Empty];
        }

        var lastContentLineIndex = contentLines.FindLastIndex(obj => string.IsNullOrWhiteSpace(obj) == false);

        return contentLines.GetRange(firstContentLineIndex, lastContentLineIndex - firstContentLineIndex + 1);
    }

    /// <summary>
    /// Removes the documentation exterior from a raw content line while preserving any indentation that
    /// follows it, so significant whitespace inside elements such as <c>&lt;code&gt;</c> survives
    /// </summary>
    /// <param name="rawLine">Raw content line, without whitespace at its end</param>
    /// <param name="documentationPrefix">Documentation prefix for continuation lines</param>
    /// <returns>The content of the line with the exterior removed</returns>
    private static string StripDocumentationPrefix(string rawLine, string documentationPrefix)
    {
        if (rawLine.StartsWith(documentationPrefix, StringComparison.Ordinal))
        {
            return rawLine.Substring(documentationPrefix.Length);
        }

        var trimmedStart = rawLine.TrimStart(' ', '\t');

        if (trimmedStart.StartsWith(DocumentationCommentUtilities.DocumentationExterior, StringComparison.Ordinal))
        {
            var afterExterior = trimmedStart.Substring(DocumentationCommentUtilities.DocumentationExterior.Length);
            var normalizedSuffix = DocumentationCommentUtilities.NormalizeExteriorSuffix(afterExterior);

            return normalizedSuffix.StartsWith(" ", StringComparison.Ordinal) ? normalizedSuffix.Substring(1) : normalizedSuffix;
        }

        return rawLine.TrimStart();
    }

    /// <summary>
    /// Adds the elements of an XML content to the pending elements, the first one on top. Text and other nodes that are no
    /// element are left out
    /// </summary>
    /// <param name="pendingElements">Pending elements</param>
    /// <param name="content">Content of the documentation comment or of an element</param>
    /// <param name="isInDefaultNamespace">Whether the content lies in a default XML namespace</param>
    private static void PushElements(Stack<(XmlNodeSyntax Element, bool IsParentInDefaultNamespace)> pendingElements,
                                     SyntaxList<XmlNodeSyntax> content,
                                     bool isInDefaultNamespace)
    {
        foreach (var node in content.Reverse().Where(static node => node is XmlElementSyntax or XmlEmptyElementSyntax))
        {
            pendingElements.Push((node, isInDefaultNamespace));
        }
    }

    /// <summary>
    /// Determines whether the name of the specified element is <c>code</c> in any casing, so that its content is a sample when
    /// the element is in no XML namespace (FMT-DOC-018)
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if the local name of the element is <c>code</c></returns>
    private static bool HasCodeName(XmlElementSyntax element)
    {
        return string.Equals(element.StartTag.Name.LocalName.ValueText, "code", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines whether the specified element requires line-alignment normalization: its end tag starts below the line on
    /// which its start tag ends, and its content starts on that line or ends on the line of the end tag
    /// </summary>
    /// <param name="element">Element</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if the element requires normalization</returns>
    private static bool NeedsLineAlignmentNormalization(XmlElementSyntax element, SourceText sourceText)
    {
        var startTagLine = GetLineNumber(sourceText, element.StartTag.Span.End);
        var endTagLine = GetLineNumber(sourceText, element.EndTag.Span.Start);

        return startTagLine != endTagLine
               && DocumentationCommentUtilities.GetContentSpan(element) is { } contentSpan
               && (GetLineNumber(sourceText, contentSpan.Start) == startTagLine
                   || GetLineNumber(sourceText, contentSpan.End) == endTagLine);
    }

    /// <summary>
    /// Determines whether the end tag of the specified summary element starts at least two lines below the line on which its
    /// start tag ends
    /// </summary>
    /// <param name="summaryElement">Summary element</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if the summary spans at least three lines</returns>
    private static bool SpansAtLeastThreeLines(XmlElementSyntax summaryElement, SourceText sourceText)
    {
        return GetLineNumber(sourceText, summaryElement.EndTag.Span.Start) - GetLineNumber(sourceText, summaryElement.StartTag.Span.End) >= 2;
    }

    /// <summary>
    /// Gets the number of the line that holds the specified position
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="position">Position</param>
    /// <returns>The line number</returns>
    private static int GetLineNumber(SourceText sourceText, int position)
    {
        return sourceText.Lines.GetLineFromPosition(position).LineNumber;
    }

    #endregion // Methods
}