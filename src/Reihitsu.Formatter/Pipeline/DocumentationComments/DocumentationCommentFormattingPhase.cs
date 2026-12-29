using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.BlankLines.Rewriter;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;

namespace Reihitsu.Formatter.Pipeline.DocumentationComments;

/// <summary>
/// Starts a new line in front of a documentation comment written behind other source text when the comment documents a
/// declaration (FMT-DOC-001). One that documents nothing stays there (FMT-DOC-003), and so does a comment inside a hole of a
/// non-verbatim interpolated string below C# 11 (FMT-BREAK-044). It also
/// normalizes XML documentation comments to repository-specific layout rules. Element-level layout
/// decisions live in <see cref="DocCommentElementNormalizer"/>; this phase locates the candidate
/// elements, splices in their normalized text and a new line between adjacent elements of which one spans
/// lines (FMT-DOC-020) — repeating until no change is left, because only
/// the outermost candidates can be rebuilt per round — and fixes the <c>///</c> line prefixes. A comment that documents nothing,
/// on a line of its own as behind code, or that holds an element without an end tag of its own, keeps its text as written. <see cref="LayOutElement"/>
/// applies the same element layout to one element alone, for <see cref="ReihitsuFormatter.FormatDocumentationElementInDocumentAsync"/>
/// </summary>
internal sealed class DocumentationCommentFormattingPhase : IFormattingPhase
{
    #region Constants

    /// <summary>
    /// Upper bound on the rebuild rounds a single comment may take. Each round resolves one nesting
    /// level, separating adjacent elements may take one more, and so may every rebuilt element whose tag spans lines and
    /// which others on its last line wait for. Real documentation finishes in two or three; the bound only guards against a
    /// rebuild that would otherwise keep reporting the same element as a candidate
    /// </summary>
    private const int MaximumNormalizationRounds = 64;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Lays out one element of a single-line documentation comment where it stands in its syntax tree, as this phase lays
    /// out that element when it formats the comment, and changes nothing outside the element (FMT-PIPE-032). The element's
    /// nested candidates are rebuilt in further rounds, as the phase rebuilds them, while the element and the one behind it
    /// stay on their lines and the element's own line is read as it is written; every line the element gains starts
    /// with the indentation in front of the <c>///</c> on the line of the element's start tag. The element's lines lose the
    /// whitespace at their end first, because the cleanup phase, which removes it from an element that is not rebuilt, does not
    /// run here
    /// </summary>
    /// <param name="syntaxTree">Syntax tree holding the element</param>
    /// <param name="element">The element, closed by an end tag of its own</param>
    /// <param name="endOfLine">The document's line ending, written in front of every line the element gains</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree with the element laid out, or the unchanged tree when the element is already canonical and none of its lines ends in whitespace</returns>
    internal static SyntaxTree LayOutElement(SyntaxTree syntaxTree, XmlElementSyntax element, string endOfLine, CancellationToken cancellationToken)
    {
        var elementStart = element.SpanStart;
        var writtenText = syntaxTree.GetText(cancellationToken);
        var writtenElement = writtenText.ToString(element.Span);
        var trimmedElement = LineEndingUtilities.TrimLineEnds(writtenElement);

        if (trimmedElement != writtenElement)
        {
            syntaxTree = syntaxTree.WithChangedText(writtenText.Replace(element.Span, trimmedElement));
            element = GetElementStartingAt(syntaxTree.GetRoot(cancellationToken), elementStart);
        }

        for (var round = 0; round < MaximumNormalizationRounds && element != null; round++)
        {
            var sourceText = syntaxTree.GetText(cancellationToken);
            var elementSpan = element.Span;
            var laidOutElements = DocumentationCommentUtilities.GetLaidOutElements(element.FirstAncestorOrSelf<DocumentationCommentTriviaSyntax>())
                                                               .Where(laidOutElement => elementSpan.Contains(laidOutElement.Span));
            var changes = BuildChanges(laidOutElements, sourceText, endOfLine, cancellationToken);

            if (changes.Count == 0)
            {
                break;
            }

            syntaxTree = syntaxTree.WithChangedText(sourceText.WithChanges(changes));
            element = GetElementStartingAt(syntaxTree.GetRoot(cancellationToken), elementStart);
        }

        return syntaxTree;
    }

    /// <summary>
    /// Normalizes the text of every single-line documentation comment of a root that documents a declaration: its elements and
    /// the separators behind its <c>///</c> exteriors
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The root with the comments normalized</returns>
    private static SyntaxNode NormalizeDocumentationText(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        var sourceText = root.SyntaxTree?.GetText(cancellationToken) ?? SourceText.From(root.ToFullString());
        var replacements = new Dictionary<SyntaxTrivia, SyntaxTrivia>();

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false
                || trivia.GetStructure() is not DocumentationCommentTriviaSyntax documentationComment)
            {
                continue;
            }

            // A comment that documents nothing is an ordinary comment to its reader, wherever it stands, and one that holds
            // an element without an end tag of its own is incomplete documentation whose intended element end is unknown:
            // rebuilding it would guess that end or pull the code that follows into the comment. Both keep their text as
            // written, every line of it, including their complete elements and their separators
            if (DocumentationCommentUtilities.IsLeftAsWritten(trivia))
            {
                continue;
            }

            var updatedCommentText = NormalizeDocumentationComment(trivia, documentationComment, sourceText, context.EndOfLine, cancellationToken);

            if (updatedCommentText == null)
            {
                continue;
            }

            var leadingTrivia = SyntaxFactory.ParseLeadingTrivia(updatedCommentText);

            if (leadingTrivia.Count > 0)
            {
                replacements[trivia] = leadingTrivia[0];
            }
        }

        return replacements.Count == 0 ? root : root.ReplaceTrivia(replacements.Keys, (oldTrivia, _) => replacements[oldTrivia]);
    }

    /// <summary>
    /// Starts a new line in front of every documentation comment that is written behind other source text and documents a
    /// declaration (FMT-DOC-001, FMT-DOC-002). Whitespace in front of an inserted line break stays there; the cleanup phase
    /// removes it (FMT-CLEAN-010). The blank lines directly below an opening brace go with a comment that moves off the brace's
    /// line, because the comment's new line hides from the blank-line phase that they stood there (FMT-BLANK-007). Runs behind
    /// the structural transforms, whose rewrites decide what a comment documents
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The root with the comments moved, or the root itself when it holds none</returns>
    private static SyntaxNode MoveDocumentationToItsOwnLine(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        foreach (var token in root.DescendantTokens(static node => node.HasStructuredTrivia))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var documentingIndex = DocumentingCommentUtilities.GetDeclarationStartingWith(token) == null
                                       ? -1
                                       : DocumentingCommentUtilities.GetFirstDocumentingIndex(token.LeadingTrivia,
                                                                                              SyntaxTriviaUtilities.IsDocumentationCommentTrivia);

            if (documentingIndex < 0
                || StringInterpolationUtilities.IsInsideSingleLineInterpolation(token.Parent, context.LanguageVersion))
            {
                continue;
            }

            var leadingTrivia = StartLinesOfDocumentation(token, documentingIndex, context.EndOfLine);

            if (leadingTrivia != token.LeadingTrivia)
            {
                replacements[token] = token.WithLeadingTrivia(leadingTrivia);
            }
        }

        return replacements.Count == 0
                   ? root
                   : root.ReplaceTokens(replacements.Keys, (original, _) => replacements[original]);
    }

    /// <summary>
    /// Starts a new line in front of every documentation comment in front of a declaration that documents it and does not start
    /// its line. When the first one moves off the line of an opening brace, the blank lines directly below that line go
    /// (FMT-BLANK-007)
    /// </summary>
    /// <param name="token">The first token of the declaration</param>
    /// <param name="documentingIndex">The index of the first comment that documents the declaration</param>
    /// <param name="endOfLine">The detected line ending</param>
    /// <returns>The leading trivia of the token with the comments moved, or the token's own when none moves</returns>
    private static SyntaxTriviaList StartLinesOfDocumentation(SyntaxToken token, int documentingIndex, string endOfLine)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        var hasPreviousToken = previousToken.IsKind(SyntaxKind.None) == false;

        if (previousToken.IsKind(SyntaxKind.OpenBraceToken)
            && TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, documentingIndex) == false)
        {
            // The removed lines stand behind the comment, so its index stays the same
            token = BlankLineTokenCleanupRewriter.RemoveBlankLinesBelowOpeningBrace(token, previousToken.TrailingTrivia);
        }

        var leadingTrivia = token.LeadingTrivia;

        for (var triviaIndex = leadingTrivia.Count - 1; triviaIndex >= documentingIndex; triviaIndex--)
        {
            if (SyntaxTriviaUtilities.IsDocumentationCommentTrivia(token.LeadingTrivia[triviaIndex])
                && TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, triviaIndex, hasPreviousToken, previousToken.TrailingTrivia) == false)
            {
                leadingTrivia = leadingTrivia.Insert(triviaIndex, SyntaxFactory.EndOfLine(endOfLine));
            }
        }

        return leadingTrivia;
    }

    /// <summary>
    /// Builds the changes of one round: the replacements of the outermost normalization candidates among the specified elements,
    /// and a new line in front of an element that starts directly behind another one when one of the two spans lines
    /// (FMT-DOC-020). Everything inside a candidate waits for the next round, because rebuilding the candidate already
    /// replaces its text. An element that is a candidate itself does not count as spanning lines yet, because the rebuild may
    /// collapse it onto one line; one that is no candidate and spans lines keeps doing so. The line on which a change ends
    /// starts with the indentation of the changed element's own line afterwards, so the elements behind the change on that
    /// line take this indentation (FMT-DOC-019). Behind a rebuilt element with a tag that spans lines, that line may start with a
    /// later line of the tag instead, so the elements that start on it wait for the next round, which reads the line again.
    /// So do the elements that start on the line on which a waiting element ends, because its rebuild may move that line
    /// </summary>
    /// <param name="elements">Elements whose lines the formatter decides, in document order</param>
    /// <param name="sourceText">Source text the elements belong to</param>
    /// <param name="endOfLine">The detected line ending, written in front of every line a change adds</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The changes in document order, or an empty list if no element required one</returns>
    private static List<TextChange> BuildChanges(IEnumerable<XmlNodeSyntax> elements,
                                                 SourceText sourceText,
                                                 string endOfLine,
                                                 CancellationToken cancellationToken)
    {
        var changes = new List<TextChange>();
        var lineIndentations = new Dictionary<int, string>();
        var elementsByEnd = new Dictionary<int, (string Indentation, bool SpansLines)>();
        var handledEnd = 0;
        var waitingLine = -1;

        foreach (var element in elements)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (element.SpanStart < handledEnd)
            {
                continue;
            }

            var startLine = sourceText.Lines.GetLineFromPosition(element.SpanStart);
            var endLine = sourceText.Lines.GetLineFromPosition(element.Span.End);

            if (startLine.LineNumber == waitingLine)
            {
                waitingLine = endLine.LineNumber;
                handledEnd = element.Span.End;

                continue;
            }

            var candidate = GetCandidate(element, sourceText);
            var spansLines = candidate == null && startLine != endLine;
            var gapStart = GetGapStart(sourceText, startLine, element.SpanStart);

            if (elementsByEnd.TryGetValue(gapStart, out var previousElement)
                && (previousElement.SpansLines || spansLines))
            {
                var documentationPrefix = DocumentationCommentUtilities.GetContinuationPrefix(sourceText, startLine);

                changes.Add(new TextChange(TextSpan.FromBounds(gapStart, element.SpanStart),
                                           $"{endOfLine}{documentationPrefix}{previousElement.Indentation}"));
                lineIndentations[startLine.LineNumber] = previousElement.Indentation;
            }

            var indentation = GetLaidOutIndentation(element, sourceText, startLine.LineNumber, lineIndentations);

            if (candidate != null)
            {
                changes.Add(new TextChange(element.Span,
                                           DocCommentElementNormalizer.BuildReplacement(candidate, sourceText, endOfLine, indentation)));
                lineIndentations[endLine.LineNumber] = indentation;
                handledEnd = element.Span.End;

                if (DocCommentElementNormalizer.HasTagSpanningLines(candidate, sourceText))
                {
                    waitingLine = endLine.LineNumber;
                }
            }

            elementsByEnd[element.Span.End] = (indentation, spansLines);
        }

        return changes;
    }

    /// <summary>
    /// Gets a laid-out element as a normalization candidate
    /// </summary>
    /// <param name="element">The element</param>
    /// <param name="sourceText">Source text the element belongs to</param>
    /// <returns>The element, or <see langword="null"/> if it has no end tag of its own or needs no rebuild</returns>
    private static XmlElementSyntax GetCandidate(XmlNodeSyntax element, SourceText sourceText)
    {
        return element is XmlElementSyntax elementWithEndTag
               && DocCommentElementNormalizer.RequiresNormalization(elementWithEndTag, sourceText)
                   ? elementWithEndTag
                   : null;
    }

    /// <summary>
    /// Gets the indentation of the line on which an element starts, as the round lays that line out
    /// </summary>
    /// <param name="element">The element</param>
    /// <param name="sourceText">Source text the element belongs to</param>
    /// <param name="lineNumber">Number of the line on which the element starts</param>
    /// <param name="lineIndentations">Indentations by line number; a line that is missing is read as written and added</param>
    /// <returns>The indentation</returns>
    private static string GetLaidOutIndentation(XmlNodeSyntax element,
                                                SourceText sourceText,
                                                int lineNumber,
                                                Dictionary<int, string> lineIndentations)
    {
        if (lineIndentations.TryGetValue(lineNumber, out var indentation) == false)
        {
            indentation = DocCommentElementNormalizer.GetLineIndentation(element, sourceText);
            lineIndentations[lineNumber] = indentation;
        }

        return indentation;
    }

    /// <summary>
    /// Gets the start of the white space directly in front of a position, without leaving the line of that position
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="line">Line holding the position</param>
    /// <param name="position">Position behind the white space</param>
    /// <returns>The start of the white space, or the position itself when no white space precedes it</returns>
    private static int GetGapStart(SourceText sourceText, TextLine line, int position)
    {
        while (position > line.Start
               && char.IsWhiteSpace(sourceText[position - 1]))
        {
            position--;
        }

        return position;
    }

    /// <summary>
    /// Gets the XML element whose start tag begins at the specified position
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="position">Position of the element's start tag</param>
    /// <returns>The element, or <see langword="null"/> if no element starts there</returns>
    private static XmlElementSyntax GetElementStartingAt(SyntaxNode root, int position)
    {
        return root.FindToken(position, findInsideTrivia: true).Parent is XmlElementStartTagSyntax { Parent: XmlElementSyntax element } startTag
               && startTag.SpanStart == position
                   ? element
                   : null;
    }

    /// <summary>
    /// Attempts to read the rebuilt comment text back into a structured documentation comment, so the
    /// next round measures the elements against the text that was just written rather than the original
    /// </summary>
    /// <param name="commentText">Rebuilt comment text</param>
    /// <param name="commentTrivia">Parsed documentation comment trivia</param>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <returns><see langword="true"/> when the text parses back into a single documentation comment covering all of it</returns>
    private static bool TryReadBackDocumentationComment(string commentText,
                                                        out SyntaxTrivia commentTrivia,
                                                        out DocumentationCommentTriviaSyntax documentationComment)
    {
        var parsedTrivia = SyntaxFactory.ParseLeadingTrivia(commentText);

        if (parsedTrivia.Count > 0
            && parsedTrivia[0].IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
            && parsedTrivia[0].GetStructure() is DocumentationCommentTriviaSyntax structure
            && parsedTrivia[0].FullSpan == new TextSpan(0, commentText.Length))
        {
            commentTrivia = parsedTrivia[0];
            documentationComment = structure;

            return true;
        }

        commentTrivia = default;
        documentationComment = null;

        return false;
    }

    /// <summary>
    /// Rebuilds normalization candidates and separates adjacent elements until no change is left. Only the outermost candidates can be
    /// rebuilt in one round, so a <c>&lt;code&gt;</c> that needs alignment inside a <c>&lt;remarks&gt;</c>
    /// that needs alignment used to be reached by the next pipeline run instead, which broke the
    /// two-run convergence invariant. A round that changes nothing ends the loop, so the
    /// cost is one extra parse per nesting level and per rebuilt element whose tag spans lines and which others wait for
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="endOfLine">The detected line ending, written in front of every line a change adds</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The changed comment text, or <see langword="null"/> if no element required rebuilding or a line of its own</returns>
    private static string NormalizeElementsUntilStable(SyntaxTrivia documentationCommentTrivia,
                                                       DocumentationCommentTriviaSyntax documentationComment,
                                                       SourceText sourceText,
                                                       string endOfLine,
                                                       CancellationToken cancellationToken)
    {
        var currentComment = documentationComment;
        var currentSourceText = sourceText;
        var currentSpan = documentationCommentTrivia.FullSpan;
        string normalizedCommentText = null;

        for (var round = 0; round < MaximumNormalizationRounds; round++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var changes = BuildChanges(DocumentationCommentUtilities.GetLaidOutElements(currentComment),
                                       currentSourceText,
                                       endOfLine,
                                       cancellationToken);

            if (changes.Count == 0)
            {
                break;
            }

            var changedText = currentSourceText.WithChanges(changes);
            var roundText = changedText.ToString(new TextSpan(currentSpan.Start, currentSpan.Length + changedText.Length - currentSourceText.Length));

            normalizedCommentText = roundText;

            if (TryReadBackDocumentationComment(roundText, out var roundTrivia, out currentComment) == false)
            {
                break;
            }

            currentSourceText = SourceText.From(roundText);
            currentSpan = roundTrivia.FullSpan;
        }

        return normalizedCommentText;
    }

    /// <summary>
    /// Normalizes a documentation comment if an XML element has to be rebuilt or needs a line of its own (FMT-DOC-020), or if a
    /// line prefix is not canonical
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="endOfLine">The detected line ending, written in front of every line a change adds</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The normalized comment text, or <see langword="null"/> if no change is required</returns>
    private static string NormalizeDocumentationComment(SyntaxTrivia documentationCommentTrivia,
                                                        DocumentationCommentTriviaSyntax documentationComment,
                                                        SourceText sourceText,
                                                        string endOfLine,
                                                        CancellationToken cancellationToken)
    {
        var rebuiltCommentText = NormalizeElementsUntilStable(documentationCommentTrivia,
                                                              documentationComment,
                                                              sourceText,
                                                              endOfLine,
                                                              cancellationToken);
        var normalizedCommentText = rebuiltCommentText ?? sourceText.ToString(documentationCommentTrivia.FullSpan);
        var changed = rebuiltCommentText != null;

        // A deterministic single-pass scan, so how long this takes depends only on the length of the comment.
        // The pattern it replaced was linear too, but it carried a wall-clock match timeout, which made success
        // depend on process scheduling rather than on the input: ordinary CI jitter under coverage and parallel
        // test execution could abort a normalization that had no real work left to do
        var normalizedLinePrefixes = DocumentationCommentUtilities.NormalizeDocumentationLinePrefixes(normalizedCommentText, cancellationToken);

        if (normalizedLinePrefixes != normalizedCommentText)
        {
            normalizedCommentText = normalizedLinePrefixes;
            changed = true;
        }

        return changed ? normalizedCommentText : null;
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        var movedRoot = MoveDocumentationToItsOwnLine(root, context, cancellationToken);

        return NormalizeDocumentationText(movedRoot, context, cancellationToken);
    }

    #endregion // IFormattingPhase
}