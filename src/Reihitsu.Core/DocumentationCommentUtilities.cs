using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Provides shared helpers for working with XML documentation comments: which of them keep their text as written,
/// the text of their lines, which of their elements are in an XML namespace, a summary, inline, or laid out by the
/// formatter, and where the content of an element stands.
/// Which of the comments document a declaration is <see cref="DocumentingCommentUtilities"/>'s decision
/// </summary>
public static class DocumentationCommentUtilities
{
    #region Constants

    /// <summary>
    /// The exterior marker that introduces a single-line documentation comment
    /// </summary>
    public const string DocumentationExterior = "///";

    /// <summary>
    /// The exterior marker that introduces an ordinary single-line comment
    /// </summary>
    public const string SingleLineCommentExterior = "//";

    /// <summary>
    /// The byte order mark, which the parser reads as white space at the start of the text
    /// </summary>
    private const char ByteOrderMark = '\uFEFF';

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The names of the elements that mark words of a sentence
    /// </summary>
    private static readonly HashSet<string> _inlineElementNames = [
                                                                      "a",
                                                                      "b",
                                                                      "c",
                                                                      "em",
                                                                      "i",
                                                                      "paramref",
                                                                      "see",
                                                                      "strong",
                                                                      "tt",
                                                                      "typeparamref",
                                                                      "u"
                                                                  ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Gets the exterior marker of each line of a <c>///</c> comment, in order. The marker of a later line carries the whitespace
    /// in front of its <c>///</c>, which is whitespace of the code and no text of the comment; that of the first line is a
    /// trivia of its own in front of the comment. The parser files a marker in front of or behind a token of the comment
    /// </summary>
    /// <param name="trivia">Trivia to inspect</param>
    /// <returns>The exterior markers; none when the trivia is no <c>///</c> documentation comment</returns>
    public static IEnumerable<SyntaxTrivia> GetExteriorMarkers(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
               && trivia.GetStructure() is { } structure
                   ? structure.DescendantTrivia()
                              .Where(static descendant => descendant.IsKind(SyntaxKind.DocumentationCommentExteriorTrivia))
                   : [];
    }

    /// <summary>
    /// Determines whether every continuation <c>///</c> marker uses the requested indentation column
    /// </summary>
    /// <param name="documentationTrivia">Single-line documentation comment trivia</param>
    /// <param name="column">Required continuation-marker column</param>
    /// <returns><see langword="true"/> when every continuation marker is aligned</returns>
    public static bool AreContinuationExteriorMarkersAligned(SyntaxTrivia documentationTrivia, int column)
    {
        foreach (var exteriorTrivia in GetContinuationExteriorMarkers(documentationTrivia.GetStructure()))
        {
            var text = exteriorTrivia.ToFullString();
            var marker = text.TrimStart(' ', '\t');

            if (text != new string(' ', column) + marker)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Aligns every continuation <c>///</c> marker to an absolute column
    /// </summary>
    /// <param name="documentationTrivia">Single-line documentation comment trivia</param>
    /// <param name="column">Target continuation-marker column</param>
    /// <returns>The documentation trivia with aligned continuation markers</returns>
    public static SyntaxTrivia AlignContinuationExteriorMarkers(SyntaxTrivia documentationTrivia, int column)
    {
        return RewriteContinuationExteriorMarkers(documentationTrivia,
                                                  exteriorTrivia => CreateExteriorTrivia(exteriorTrivia, Math.Max(0, column)));
    }

    /// <summary>
    /// Normalizes the separator after every <c>///</c> exterior in documentation comment text and removes the whitespace of a
    /// line that holds nothing else behind the exterior
    /// </summary>
    /// <param name="commentText">Full text of a single-line documentation comment trivia</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The comment text with a canonical separator after every exterior</returns>
    /// <exception cref="ArgumentNullException"><paramref name="commentText"/> is <see langword="null"/></exception>
    /// <remarks>
    /// The separator policy itself belongs to <see cref="NormalizeExteriorSuffix"/>; this method only decides
    /// which span of each line is the suffix, and that a line without content has no separator at all
    /// </remarks>
    public static string NormalizeDocumentationLinePrefixes(string commentText, CancellationToken cancellationToken = default)
    {
        return RewriteDocumentationLines(commentText,
                                         (builder, exterior, suffix) =>
                                         {
                                             builder.Append(exterior);

                                             // A line without content has nothing to separate, so it is a bare exterior (FMT-DOC-006)
                                             if (string.IsNullOrWhiteSpace(suffix) == false)
                                             {
                                                 builder.Append(NormalizeExteriorSuffix(suffix));
                                             }
                                         },
                                         cancellationToken);
    }

    /// <summary>
    /// Replaces every <c>///</c> exterior in documentation comment text with an ordinary <c>//</c> comment marker
    /// </summary>
    /// <param name="commentText">Full text of a single-line documentation comment trivia</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The comment text with every exterior reduced to two slashes</returns>
    /// <exception cref="ArgumentNullException"><paramref name="commentText"/> is <see langword="null"/></exception>
    /// <remarks>
    /// Everything after the exterior is content and is preserved verbatim, so a second <c>///</c> further along
    /// the same line is left alone
    /// </remarks>
    public static string ConvertDocumentationExteriorsToComments(string commentText, CancellationToken cancellationToken = default)
    {
        return RewriteDocumentationLines(commentText,
                                         (builder, _, suffix) =>
                                         {
                                             builder.Append(SingleLineCommentExterior);
                                             builder.Append(suffix);
                                         },
                                         cancellationToken);
    }

    /// <summary>
    /// Determines whether the text consists of whitespace and documentation comment exterior markers only.
    /// Both the <c>///</c> exterior of a single-line comment and the <c>*</c> continuation exterior of a
    /// <c>/** … */</c> comment are recognized. The <c>/**</c> opener is deliberately not an exterior, so
    /// callers never treat the line that starts the comment as content-free
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns><see langword="true"/> if the text carries no documentation content</returns>
    /// <remarks>
    /// This is intentionally wider than <see cref="GetContinuationPrefix"/>, which recognizes <c>///</c> only. The
    /// two differ because they answer different questions: this one classifies existing text and must accept every
    /// exterior form, while the other emits new text and must not invent a <c>*</c> continuation
    /// </remarks>
    public static bool IsExteriorOnly(string text)
    {
        var trimmed = text.Trim();

        if (trimmed.Length == 0)
        {
            return true;
        }

        var isSlashOnly = true;
        var isAsteriskOnly = true;

        foreach (var character in trimmed)
        {
            isSlashOnly &= character == '/';
            isAsteriskOnly &= character == '*';
        }

        return isSlashOnly || isAsteriskOnly;
    }

    /// <summary>
    /// Determines whether a line begins with an XML documentation comment marker: after its leading whitespace, it starts
    /// with exactly three slashes, so a <c>////</c> comment is no documentation line
    /// </summary>
    /// <param name="lineText">Line text</param>
    /// <returns><see langword="true"/> if the line begins with exactly three slashes</returns>
    public static bool IsDocumentationLine(string lineText)
    {
        var trimmed = lineText.TrimStart();

        return trimmed.StartsWith(DocumentationExterior, StringComparison.Ordinal)
               && trimmed.StartsWith(DocumentationExterior + "/", StringComparison.Ordinal) == false;
    }

    /// <summary>
    /// Normalizes the suffix after a single-line documentation exterior without removing content indentation
    /// </summary>
    /// <param name="suffix">Text after the <c>///</c> exterior</param>
    /// <returns>The suffix with a canonical separator</returns>
    /// <exception cref="ArgumentNullException"><paramref name="suffix"/> is <see langword="null"/></exception>
    /// <remarks>
    /// The first character is the separator. An ordinary space is preserved, another whitespace character is
    /// replaced, and a missing separator is inserted. Whitespace after that first character belongs to the
    /// documentation content. A whitespace-only suffix is reduced to either one canonical space or no suffix
    /// </remarks>
    public static string NormalizeExteriorSuffix(string suffix)
    {
        if (suffix == null)
        {
            throw new ArgumentNullException(nameof(suffix));
        }

        if (suffix.Length == 0)
        {
            return suffix;
        }

        if (string.IsNullOrWhiteSpace(suffix))
        {
            return suffix.Length == 1 && suffix[0] == ' ' ? suffix : string.Empty;
        }

        if (suffix[0] == ' ')
        {
            return suffix;
        }

        var contentStartIndex = char.IsWhiteSpace(suffix[0]) ? 1 : 0;

        return string.Concat(" ", suffix.Substring(contentStartIndex));
    }

    /// <summary>
    /// Gets the continuation prefix for the specified documentation comment line. The prefix consists of
    /// the spaces and tabs that indent the line, the <c>///</c> exterior marker and a single trailing space.
    /// Anything else in front of the exterior — code the comment is written behind, a delimited comment, or the
    /// byte order mark at the start of the text — is excluded, because a continuation line that repeated it would
    /// declare the code a second time, duplicate the comment, or repeat the encoding signature. Any sentence
    /// text that follows the exterior on the line is excluded as well so that rebuilt continuation lines never
    /// duplicate it
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="line">Line</param>
    /// <returns>The continuation prefix, or an empty string when the line has no documentation exterior</returns>
    /// <remarks>
    /// This recognizes the <c>///</c> exterior only, so a <c>/** … */</c> comment yields an empty prefix and the
    /// caller keeps the line as it is. That is intentionally narrower than <see cref="IsExteriorOnly"/>: emitting a
    /// <c>*</c> continuation would rewrite delimited comments, which no caller is prepared for today
    /// </remarks>
    public static string GetContinuationPrefix(SourceText sourceText, TextLine line)
    {
        var lineText = sourceText.ToString(line.Span);
        var exteriorIndex = lineText.IndexOf(DocumentationExterior, StringComparison.Ordinal);

        if (exteriorIndex < 0)
        {
            return string.Empty;
        }

        var indentationStart = lineText.Length > 0 && lineText[0] == ByteOrderMark ? 1 : 0;
        var indentationEnd = indentationStart;

        while (indentationEnd < exteriorIndex
               && lineText[indentationEnd] is ' ' or '\t')
        {
            indentationEnd++;
        }

        return string.Concat(lineText.Substring(indentationStart, indentationEnd - indentationStart), DocumentationExterior, " ");
    }

    /// <summary>
    /// Determines whether an XML element of a documentation comment is closed by an end tag of its own. The parser
    /// closes an element with the first end tag that follows its content, whatever that tag's name, and lets an element
    /// without an end tag run to the end of the comment; only an end tag that carries the name of the start tag ends the
    /// element where the author wrote it. The names are compared as the compiler reads XML: exactly, prefix and local
    /// name, ordinal
    /// </summary>
    /// <param name="element">XML element</param>
    /// <returns><see langword="true"/> when the element is closed by an end tag that carries the name of its start tag</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/></exception>
    public static bool HasOwnEndTag(XmlElementSyntax element)
    {
        if (element == null)
        {
            throw new ArgumentNullException(nameof(element));
        }

        var endTag = element.EndTag;

        return endTag != null
               && endTag.IsMissing == false
               && string.Equals(element.StartTag.Name.ToString(), endTag.Name.ToString(), StringComparison.Ordinal);
    }

    /// <summary>
    /// Gets the name in the start tag of an XML element, or the name of an element that consists of one tag
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The name, or <see langword="null"/> when the node is no element</returns>
    public static XmlNameSyntax GetElementName(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlElementSyntax element => element.StartTag.Name,
                   XmlEmptyElementSyntax emptyElement => emptyElement.Name,
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether an XML element lies in a default XML namespace, from what is known about the element around it. A
    /// caller that visits elements from the outside to the inside hands the result down, so that no element reads its ancestors
    /// </summary>
    /// <param name="element">XML element, with an end tag or without one</param>
    /// <param name="isParentInDefaultNamespace">Whether the element around it lies in a default XML namespace</param>
    /// <returns><see langword="true"/> when the innermost default namespace declaration is not empty</returns>
    public static bool IsInDefaultNamespace(XmlNodeSyntax element, bool isParentInDefaultNamespace)
    {
        return DeclaresDefaultNamespace(element) ?? isParentInDefaultNamespace;
    }

    /// <summary>
    /// Determines whether an XML element is in an XML namespace and therefore no documentation element (SHARED-DOC-023): its
    /// name has a prefix, or it lies in a default XML namespace
    /// </summary>
    /// <param name="element">XML element, with an end tag or without one</param>
    /// <param name="isInDefaultNamespace">Whether the element lies in a default XML namespace (see <see cref="IsInDefaultNamespace(XmlNodeSyntax, bool)"/>)</param>
    /// <returns><see langword="true"/> when the element is in an XML namespace</returns>
    public static bool IsInXmlNamespace(XmlNodeSyntax element, bool isInDefaultNamespace)
    {
        return isInDefaultNamespace || GetElementName(element)?.Prefix != null;
    }

    /// <summary>
    /// Determines whether an XML element is a summary (FMT-DOC-008): its name is exactly <c>summary</c>, and it is in no XML
    /// namespace. RH8305 and the formatter share this decision
    /// </summary>
    /// <param name="element">XML element, with an end tag or without one</param>
    /// <returns><see langword="true"/> when the element is a summary</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/></exception>
    public static bool IsSummaryElement(XmlNodeSyntax element)
    {
        if (element == null)
        {
            throw new ArgumentNullException(nameof(element));
        }

        // The name comes first, so that only an element of this name reads its ancestors
        return GetElementName(element)?.LocalName.ValueText == "summary"
               && IsInXmlNamespace(element, IsInDefaultNamespace(element)) == false;
    }

    /// <summary>
    /// Determines whether an XML element is an inline element, which marks words of a sentence and therefore keeps its line
    /// breaks (FMT-DOC-017). The name, compared exactly, and the XML namespace decide, not the position of the element
    /// </summary>
    /// <param name="element">XML element, with an end tag or without one</param>
    /// <returns><see langword="true"/> when the node is an inline element</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/></exception>
    public static bool IsInlineElement(XmlNodeSyntax element)
    {
        if (element == null)
        {
            throw new ArgumentNullException(nameof(element));
        }

        return IsInlineElement(element, IsInXmlNamespace(element, IsInDefaultNamespace(element)));
    }

    /// <summary>
    /// Determines whether an XML element is an inline element, as <see cref="IsInlineElement(XmlNodeSyntax)"/> does, for a
    /// caller that already knows whether the element is in an XML namespace
    /// </summary>
    /// <param name="element">XML element, with an end tag or without one</param>
    /// <param name="isInXmlNamespace">Whether the element is in an XML namespace (see <see cref="IsInXmlNamespace"/>)</param>
    /// <returns><see langword="true"/> when the node is an inline element</returns>
    public static bool IsInlineElement(XmlNodeSyntax element, bool isInXmlNamespace)
    {
        return isInXmlNamespace == false
               && GetElementName(element) is { } name
               && _inlineElementNames.Contains(name.LocalName.ValueText);
    }

    /// <summary>
    /// Gets the span from the first to the last content of an XML element. Its content is every character of its text that is
    /// not white space and every other XML node, such as a nested element, an XML comment, or a CDATA section
    /// </summary>
    /// <param name="element">XML element</param>
    /// <returns>The span of the content, or <see langword="null"/> when the element holds only white space</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is <see langword="null"/></exception>
    public static TextSpan? GetContentSpan(XmlElementSyntax element)
    {
        if (element == null)
        {
            throw new ArgumentNullException(nameof(element));
        }

        var contentSpans = element.Content
                                  .SelectMany(node => node is XmlTextSyntax text
                                                          ? text.TextTokens.Select(GetSpanWithoutWhiteSpace)
                                                          : [node.Span])
                                  .Where(span => span.IsEmpty == false)
                                  .ToList();

        return contentSpans.Count == 0
                   ? null
                   : TextSpan.FromBounds(contentSpans[0].Start, contentSpans[contentSpans.Count - 1].End);
    }

    /// <summary>
    /// Gets the elements of a documentation comment whose lines the formatter decides, in document order: the elements with an
    /// end tag and those that consist of one tag, but neither the inline elements nor the elements inside a
    /// <c>&lt;code&gt;</c> element. The elements are visited from the outside to the inside, and whether they lie in a default XML
    /// namespace is handed down, so that no element reads its ancestors. The pending elements are kept in a stack instead of
    /// the call stack, because their nesting depth is not limited. Layout rules and the formatter share this
    /// decision; whether the formatter leaves the comment as a whole as written is decided by <see cref="IsLeftAsWritten"/>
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
            var isInDefaultNamespace = IsInDefaultNamespace(node, isParentInDefaultNamespace);
            var isInXmlNamespace = IsInXmlNamespace(node, isInDefaultNamespace);

            if (IsInlineElement(node, isInXmlNamespace) == false)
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
    /// Determines whether a documentation comment holds an XML element, at the top level or nested inside another
    /// element, that has no end tag of its own (see <see cref="HasOwnEndTag"/>)
    /// </summary>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <returns><see langword="true"/> when at least one element of the comment has no end tag of its own</returns>
    /// <exception cref="ArgumentNullException"><paramref name="documentationComment"/> is <see langword="null"/></exception>
    public static bool ContainsElementWithoutOwnEndTag(DocumentationCommentTriviaSyntax documentationComment)
    {
        if (documentationComment == null)
        {
            throw new ArgumentNullException(nameof(documentationComment));
        }

        return documentationComment.DescendantNodes()
                                   .OfType<XmlElementSyntax>()
                                   .Any(element => HasOwnEndTag(element) == false);
    }

    /// <summary>
    /// Determines whether a documentation comment starts behind other source text on its line. White space and the
    /// byte order mark at the start of the text are not source text
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="sourceText">Source text the trivia belongs to</param>
    /// <returns><see langword="true"/> when the documentation comment starts after other source text on its line</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sourceText"/> is <see langword="null"/></exception>
    public static bool IsWrittenBehindSource(SyntaxTrivia documentationCommentTrivia, SourceText sourceText)
    {
        if (sourceText == null)
        {
            throw new ArgumentNullException(nameof(sourceText));
        }

        var line = sourceText.Lines.GetLineFromPosition(documentationCommentTrivia.FullSpan.Start);
        var prefix = sourceText.ToString(TextSpan.FromBounds(line.Start, documentationCommentTrivia.FullSpan.Start));

        return prefix.Any(character => char.IsWhiteSpace(character) == false && character != ByteOrderMark);
    }

    /// <summary>
    /// Determines whether the formatter leaves the text of a single-line documentation comment as written: the comment
    /// documents nothing (<see cref="DocumentingCommentUtilities.IsDocumentationOfNothing"/>), so it is an ordinary comment, on a
    /// line of its own as behind code (FMT-DOC-003), or it holds an element without an end tag of its own (FMT-DOC-013).
    /// Layout rules and the formatter share this decision, so a rule does not ask for a layout the formatter has decided against
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia of a tree whose documentation comments are parsed</param>
    /// <returns><see langword="true"/> when the trivia is a single-line documentation comment whose text is left as written</returns>
    public static bool IsLeftAsWritten(SyntaxTrivia documentationCommentTrivia)
    {
        if (documentationCommentTrivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            return false;
        }

        return DocumentingCommentUtilities.IsDocumentationOfNothing(documentationCommentTrivia)
               || (documentationCommentTrivia.GetStructure() is DocumentationCommentTriviaSyntax documentationComment
                   && ContainsElementWithoutOwnEndTag(documentationComment));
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
    /// Determines whether an XML element lies in a default XML namespace, from the declarations on it and on the elements around it
    /// </summary>
    /// <param name="element">XML element</param>
    /// <returns><see langword="true"/> when the innermost default namespace declaration is not empty</returns>
    private static bool IsInDefaultNamespace(XmlNodeSyntax element)
    {
        return element.AncestorsAndSelf(ascendOutOfTrivia: false)
                      .OfType<XmlNodeSyntax>()
                      .Select(DeclaresDefaultNamespace)
                      .FirstOrDefault(static declaration => declaration != null) ?? false;
    }

    /// <summary>
    /// Reads the default namespace declaration in the start tag of an XML element, or in the tag of an element that consists of
    /// one tag
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>Whether the declared namespace is not empty, or <see langword="null"/> when the node declares none</returns>
    private static bool? DeclaresDefaultNamespace(XmlNodeSyntax node)
    {
        var attributes = node switch
                         {
                             XmlElementSyntax element => element.StartTag.Attributes,
                             XmlEmptyElementSyntax emptyElement => emptyElement.Attributes,
                             _ => default
                         };

        foreach (var attribute in attributes)
        {
            if (attribute is XmlTextAttributeSyntax { Name: { Prefix: null, LocalName.Text: "xmlns" } } declaration)
            {
                return declaration.TextTokens.Any(static token => token.Span.IsEmpty == false);
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the span of a text token without the white space at its start and end
    /// </summary>
    /// <param name="token">XML text token</param>
    /// <returns>The span, empty when the token holds only white space</returns>
    private static TextSpan GetSpanWithoutWhiteSpace(SyntaxToken token)
    {
        var text = token.Text.TrimStart();

        return new TextSpan(token.Span.End - text.Length, text.TrimEnd().Length);
    }

    /// <summary>
    /// Rewrites the exterior and its suffix on every documentation line of the given comment text
    /// </summary>
    /// <param name="commentText">Full text of a single-line documentation comment trivia</param>
    /// <param name="rewriteExterior">Appends the replacement for an exterior and its suffix</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The rewritten comment text</returns>
    /// <exception cref="ArgumentNullException"><paramref name="commentText"/> is <see langword="null"/></exception>
    /// <remarks>
    /// The scan is deterministic and single-pass, so how long it takes depends only on the length of the input.
    /// Line-leading indentation, content after the exterior, the line terminators themselves and every line that
    /// carries no exterior are copied verbatim, which keeps the rewrite confined to the exteriors
    /// </remarks>
    private static string RewriteDocumentationLines(string commentText,
                                                    Action<StringBuilder, string, string> rewriteExterior,
                                                    CancellationToken cancellationToken)
    {
        if (commentText == null)
        {
            throw new ArgumentNullException(nameof(commentText));
        }

        var builder = new StringBuilder(commentText.Length);
        var index = 0;

        while (index < commentText.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            index = RewriteDocumentationLine(commentText, index, builder, rewriteExterior);
            index = AppendLineTerminator(commentText, index, builder);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Rewrites one documentation line and returns the index of its terminator
    /// </summary>
    /// <param name="commentText">Complete documentation comment text</param>
    /// <param name="lineStart">Index at which the line starts</param>
    /// <param name="builder">Destination builder</param>
    /// <param name="rewriteExterior">Exterior rewrite callback</param>
    /// <returns>The index of the line terminator, or the text length for the final line</returns>
    private static int RewriteDocumentationLine(string commentText,
                                                int lineStart,
                                                StringBuilder builder,
                                                Action<StringBuilder, string, string> rewriteExterior)
    {
        var contentStart = lineStart;

        while (contentStart < commentText.Length
               && char.IsWhiteSpace(commentText[contentStart])
               && LineEndingUtilities.IsLineTerminator(commentText[contentStart]) == false)
        {
            contentStart++;
        }

        var lineEnd = FindLineEnd(commentText, contentStart);

        if (string.CompareOrdinal(commentText, contentStart, DocumentationExterior, 0, DocumentationExterior.Length) != 0)
        {
            builder.Append(commentText, lineStart, lineEnd - lineStart);

            return lineEnd;
        }

        var suffixStart = contentStart + DocumentationExterior.Length;

        builder.Append(commentText, lineStart, contentStart - lineStart);
        rewriteExterior(builder, DocumentationExterior, commentText.Substring(suffixStart, lineEnd - suffixStart));

        return lineEnd;
    }

    /// <summary>
    /// Finds the end of the current physical line
    /// </summary>
    /// <param name="text">Text to inspect</param>
    /// <param name="startIndex">Index from which to scan</param>
    /// <returns>The index of the line terminator, or the text length when none remains</returns>
    private static int FindLineEnd(string text, int startIndex)
    {
        while (startIndex < text.Length && LineEndingUtilities.IsLineTerminator(text[startIndex]) == false)
        {
            startIndex++;
        }

        return startIndex;
    }

    /// <summary>
    /// Copies the current line terminator and returns the next line's start index
    /// </summary>
    /// <param name="text">Text containing the terminator</param>
    /// <param name="terminatorIndex">Index of the terminator</param>
    /// <param name="builder">Destination builder</param>
    /// <returns>The index immediately after the terminator</returns>
    private static int AppendLineTerminator(string text, int terminatorIndex, StringBuilder builder)
    {
        if (terminatorIndex >= text.Length)
        {
            return terminatorIndex;
        }

        var terminatorLength = LineEndingUtilities.GetLineTerminatorLength(text, terminatorIndex);

        builder.Append(text, terminatorIndex, terminatorLength);

        return terminatorIndex + terminatorLength;
    }

    /// <summary>
    /// Creates an exterior marker with the requested indentation
    /// </summary>
    /// <param name="exteriorTrivia">Original exterior trivia</param>
    /// <param name="column">Target marker column</param>
    /// <returns>The aligned exterior trivia</returns>
    private static SyntaxTrivia CreateExteriorTrivia(SyntaxTrivia exteriorTrivia, int column)
    {
        var marker = exteriorTrivia.ToFullString().TrimStart(' ', '\t');

        return SyntaxFactory.DocumentationCommentExterior(new string(' ', column) + marker);
    }

    /// <summary>
    /// Gets every continuation exterior marker after the first documentation line
    /// </summary>
    /// <param name="structure">Structure of a documentation comment</param>
    /// <returns>The continuation exterior markers of the given structure</returns>
    private static SyntaxTrivia[] GetContinuationExteriorMarkers(SyntaxNode structure)
    {
        if (structure.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            return [];
        }

        return structure.DescendantTokens()
                        .SelectMany(token => token.LeadingTrivia)
                        .Where(trivia => trivia.IsKind(SyntaxKind.DocumentationCommentExteriorTrivia))
                        .Skip(1)
                        .ToArray();
    }

    /// <summary>
    /// Rewrites every continuation exterior marker inside a documentation comment
    /// </summary>
    /// <param name="documentationTrivia">Documentation comment trivia</param>
    /// <param name="rewrite">Exterior-trivia rewrite</param>
    /// <returns>The documentation trivia with rewritten continuation markers</returns>
    private static SyntaxTrivia RewriteContinuationExteriorMarkers(SyntaxTrivia documentationTrivia, Func<SyntaxTrivia, SyntaxTrivia> rewrite)
    {
        if (documentationTrivia.GetStructure() is not DocumentationCommentTriviaSyntax structure)
        {
            return documentationTrivia;
        }

        // A trivia without a token gives a new structure on every call, so the markers come from the one that is rewritten
        var continuationExteriorMarkers = GetContinuationExteriorMarkers(structure);

        if (continuationExteriorMarkers.Length == 0)
        {
            return documentationTrivia;
        }

        var updatedStructure = structure.ReplaceTrivia(continuationExteriorMarkers, (original, _) => rewrite(original));

        return SyntaxFactory.Trivia(updatedStructure);
    }

    #endregion // Methods
}