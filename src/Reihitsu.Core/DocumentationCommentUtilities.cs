using System;
using System.Linq;
using System.Text;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Provides shared helpers for working with XML documentation comments: which of them document a declaration
/// (SHARED-COMMENT-001), and the text of their lines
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

    #region Methods

    /// <summary>
    /// Determines whether every continuation <c>///</c> marker uses the requested indentation column
    /// </summary>
    /// <param name="documentationTrivia">Single-line documentation comment trivia</param>
    /// <param name="column">Required continuation-marker column</param>
    /// <returns><see langword="true"/> when every continuation marker is aligned</returns>
    public static bool AreContinuationExteriorMarkersAligned(SyntaxTrivia documentationTrivia, int column)
    {
        foreach (var exteriorTrivia in GetContinuationExteriorMarkers(documentationTrivia))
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
    /// Normalizes the separator after every <c>///</c> exterior in documentation comment text
    /// </summary>
    /// <param name="commentText">Full text of a single-line documentation comment trivia</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The comment text with a canonical separator after every exterior</returns>
    /// <exception cref="ArgumentNullException"><paramref name="commentText"/> is <see langword="null"/></exception>
    /// <remarks>
    /// The separator policy itself belongs to <see cref="NormalizeExteriorSuffix"/>; this method only decides
    /// which span of each line is the suffix
    /// </remarks>
    public static string NormalizeDocumentationLinePrefixes(string commentText, CancellationToken cancellationToken = default)
    {
        return RewriteDocumentationLines(commentText,
                                         (builder, exterior, suffix) =>
                                         {
                                             builder.Append(exterior);
                                             builder.Append(NormalizeExteriorSuffix(suffix));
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
    /// Determines whether the trivia is a documentation comment, including one the compiler lexed as an ordinary
    /// comment because documentation comments are not parsed, whether or not it documents a declaration
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a documentation comment</returns>
    public static bool IsDocumentationComment(SyntaxTrivia trivia)
    {
        return trivia.Kind() switch
               {
                   SyntaxKind.SingleLineCommentTrivia => IsDocumentationLine(trivia.ToString()),
                   SyntaxKind.MultiLineCommentTrivia => IsMultiLineDocumentationText(trivia.ToString()),
                   _ => SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia)
               };
    }

    /// <summary>
    /// Determines whether the trivia is a documentation comment that documents a declaration, as the compiler reads it
    /// (SHARED-COMMENT-001): it is one of the comments that start at <see cref="GetDocumentingCommentsStart"/>. A caller
    /// that checks every comment in front of a token gets that position once instead
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia documents a declaration</returns>
    public static bool DocumentsDeclaration(SyntaxTrivia trivia)
    {
        return IsDocumentationComment(trivia)
               && trivia.FullSpan.Start < trivia.Token.SpanStart
               && GetDocumentingCommentsStart(trivia.Token, IsDocumentationComment) is int start
               && trivia.FullSpan.Start >= start;
    }

    /// <summary>
    /// Gets the position the documentation of a declaration starts at, as the compiler reads it (SHARED-COMMENT-001). Every
    /// documentation comment from this position up to the token documents the declaration: it stands in the leading trivia of
    /// the first token of a type, a delegate, a member, or an enum member, and no later documentation comment follows it there
    /// with an ordinary comment or a directive between the two
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="isDocumentationComment">
    /// Determines whether a trivia is a documentation comment: <see cref="IsDocumentationComment"/>, or a check of the trivia
    /// kind alone if the documentation comments of the tree are parsed
    /// </param>
    /// <returns>
    /// The start of the first documentation comment that documents the declaration, or <see langword="null"/> if the token
    /// does not start a documentable declaration or no documentation comment stands in front of it
    /// </returns>
    public static int? GetDocumentingCommentsStart(SyntaxToken token, Func<SyntaxTrivia, bool> isDocumentationComment)
    {
        // Checked first, so that a token that starts no declaration costs no scan of the comments in front of it
        if (GetDeclarationStartingWith(token) == null)
        {
            return null;
        }

        var documentingIndex = GetFirstDocumentingIndex(token.LeadingTrivia, isDocumentationComment);

        return documentingIndex < 0
                   ? null
                   : token.LeadingTrivia[documentingIndex].FullSpan.Start;
    }

    /// <summary>
    /// Gets the index of the first documentation comment that documents a declaration directly behind the given trivia: no
    /// later documentation comment follows it with an ordinary comment or a directive between the two (SHARED-COMMENT-001).
    /// The trivia may be the leading trivia of the declaration, or the trivia a rewrite would leave in front of it
    /// </summary>
    /// <param name="triviaInFrontOfDeclaration">The trivia in front of the declaration</param>
    /// <param name="isDocumentationComment">Determines whether a trivia is a documentation comment</param>
    /// <returns>The index, or <c>-1</c> if the trivia holds no documentation comment</returns>
    public static int GetFirstDocumentingIndex(SyntaxTriviaList triviaInFrontOfDeclaration, Func<SyntaxTrivia, bool> isDocumentationComment)
    {
        var firstDocumentingIndex = -1;

        for (var triviaIndex = triviaInFrontOfDeclaration.Count - 1; triviaIndex >= 0; triviaIndex--)
        {
            var trivia = triviaInFrontOfDeclaration[triviaIndex];

            if (isDocumentationComment(trivia))
            {
                firstDocumentingIndex = triviaIndex;
            }
            else if (firstDocumentingIndex >= 0
                     && (SyntaxTriviaUtilities.IsCommentTrivia(trivia) || trivia.IsDirective))
            {
                break;
            }
        }

        return firstDocumentingIndex;
    }

    /// <summary>
    /// Gets the documentable declaration that starts with the given token: a type, a delegate, a member, or an enum
    /// member, ahead of its attribute lists and modifiers. A token without text, such as a missing one, starts none
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The declaration, or <see langword="null"/> if the token does not start one</returns>
    public static MemberDeclarationSyntax GetDeclarationStartingWith(SyntaxToken token)
    {
        if (token.Span.IsEmpty)
        {
            return null;
        }

        // A node starts with the token exactly when both start at the same position. Looking up the first token of each
        // node instead would descend through the whole nesting again on every level
        for (var node = token.Parent; node != null; node = node.Parent)
        {
            if (node.FullSpan.Start != token.FullSpan.Start)
            {
                return null;
            }

            if (node is MemberDeclarationSyntax declaration)
            {
                return declaration is BaseNamespaceDeclarationSyntax or GlobalStatementSyntax or IncompleteMemberSyntax
                           ? null
                           : declaration;
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether a documentation comment stays where it was written (FMT-DOC-003): it starts behind other source
    /// text on its line and documents nothing (<see cref="DocumentsDeclaration"/>), so it is a remark on the code in front of
    /// it like an ordinary comment there
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="sourceText">Source text the trivia belongs to</param>
    /// <returns><see langword="true"/> when the documentation comment stays behind the source text in front of it</returns>
    public static bool IsKeptBehindSource(SyntaxTrivia documentationCommentTrivia, SourceText sourceText)
    {
        return IsWrittenBehindSource(documentationCommentTrivia, sourceText)
               && DocumentsDeclaration(documentationCommentTrivia) == false;
    }

    /// <summary>
    /// Determines whether the formatter leaves the text of a single-line documentation comment as written: the comment
    /// holds an element without an end tag of its own, or it stays behind code because it documents nothing (see
    /// <see cref="IsKeptBehindSource"/>). Layout rules and the formatter share this decision, so a rule does not ask
    /// for a layout the formatter has decided against
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="sourceText">Source text the trivia belongs to</param>
    /// <returns><see langword="true"/> when the trivia is a single-line documentation comment whose text is left as written</returns>
    public static bool IsLeftAsWritten(SyntaxTrivia documentationCommentTrivia, SourceText sourceText)
    {
        if (documentationCommentTrivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            return false;
        }

        return IsKeptBehindSource(documentationCommentTrivia, sourceText)
               || (documentationCommentTrivia.GetStructure() is DocumentationCommentTriviaSyntax documentationComment
                   && ContainsElementWithoutOwnEndTag(documentationComment));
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
    /// <param name="documentationTrivia">Documentation comment trivia</param>
    /// <returns>The continuation exterior markers</returns>
    private static SyntaxTrivia[] GetContinuationExteriorMarkers(SyntaxTrivia documentationTrivia)
    {
        if (documentationTrivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false
            || documentationTrivia.GetStructure() is not DocumentationCommentTriviaSyntax structure)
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

        var continuationExteriorMarkers = GetContinuationExteriorMarkers(documentationTrivia);

        if (continuationExteriorMarkers.Length == 0)
        {
            return documentationTrivia;
        }

        var updatedStructure = structure.ReplaceTrivia(continuationExteriorMarkers, (original, _) => rewrite(original));

        return SyntaxFactory.Trivia(updatedStructure);
    }

    /// <summary>
    /// Determines whether multi-line comment text opens a documentation comment
    /// </summary>
    /// <param name="text">Comment text</param>
    /// <returns><see langword="true"/> if the text starts with <c>/**</c> but is not the empty comment <c>/**/</c></returns>
    private static bool IsMultiLineDocumentationText(string text)
    {
        return text.StartsWith("/**", StringComparison.Ordinal)
               && text.StartsWith("/**/", StringComparison.Ordinal) == false;
    }

    #endregion // Methods
}