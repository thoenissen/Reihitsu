using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;

namespace Reihitsu.Formatter.Pipeline.DocumentationComments;

/// <summary>
/// Starts a new line in front of a documentation comment written behind the code in front of it when the comment documents
/// the code following it (FMT-DOC-001): a single-line comment in every position, a delimited comment only as the first
/// comment of its token's leading trivia and not behind an opening brace or the colon of a switch label; a comment inside
/// a hole of a non-verbatim interpolated string below C# 11 stays where it is written (FMT-BREAK-044). It also
/// normalizes XML documentation comments to repository-specific layout rules. Element-level layout
/// decisions live in <see cref="DocCommentElementNormalizer"/>; this phase locates the candidate
/// elements, splices in their normalized text — repeating until no candidate is left, because only
/// the outermost ones can be rebuilt per round — and fixes the <c>///</c> line prefixes. A comment stranded behind
/// code, or one that holds an element without an end tag of its own, keeps its text as written. <see cref="LayOutElement"/>
/// applies the same element layout to one element alone, for <see cref="ReihitsuFormatter.FormatDocumentationElementInDocumentAsync"/>
/// </summary>
internal sealed class DocumentationCommentFormattingPhase : IFormattingPhase
{
    #region Constants

    /// <summary>
    /// Upper bound on the rebuild rounds a single comment may take. Each round resolves one nesting
    /// level, so real documentation finishes in one or two; the bound only guards against a rebuild
    /// that would otherwise keep reporting the same element as a candidate
    /// </summary>
    private const int MaximumNormalizationRounds = 16;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Lays out one element of a single-line documentation comment where it stands in its syntax tree, as this phase lays
    /// out that element when it formats the comment, and changes nothing outside the element (FMT-PIPE-032). The element's
    /// nested candidates are rebuilt in further rounds, as the phase rebuilds them; every line the element gains starts
    /// with the indentation in front of the <c>///</c> on the line of the element's start tag
    /// </summary>
    /// <param name="syntaxTree">Syntax tree holding the element</param>
    /// <param name="element">The element, closed by an end tag of its own</param>
    /// <param name="endOfLine">The document's line ending, written between the lines of an expanded element</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree with the element laid out, or the unchanged tree when the element is already canonical</returns>
    internal static SyntaxTree LayOutElement(SyntaxTree syntaxTree, XmlElementSyntax element, string endOfLine, CancellationToken cancellationToken)
    {
        var elementStart = element.SpanStart;

        for (var round = 0; round < MaximumNormalizationRounds && element != null; round++)
        {
            var sourceText = syntaxTree.GetText(cancellationToken);
            var replacements = BuildOutermostReplacements(element.DescendantNodesAndSelf().OfType<XmlElementSyntax>(),
                                                          sourceText,
                                                          endOfLine,
                                                          cancellationToken);

            if (replacements.Count == 0)
            {
                break;
            }

            syntaxTree = syntaxTree.WithChangedText(sourceText.WithChanges(replacements));
            element = GetElementStartingAt(syntaxTree.GetRoot(cancellationToken), elementStart);
        }

        return syntaxTree;
    }

    /// <summary>
    /// Determines whether significant trivia owned by the following token precedes documentation on its physical line
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> when the owning token carries same-line source before the documentation comment</returns>
    private static bool HasOwningLeadingSourceOnSameLine(SyntaxTrivia documentationCommentTrivia, SourceText sourceText)
    {
        var line = sourceText.Lines.GetLineFromPosition(documentationCommentTrivia.FullSpan.Start);

        foreach (var leadingSpan in documentationCommentTrivia.Token.LeadingTrivia.Select(static leadingTrivia => leadingTrivia.FullSpan))
        {
            var overlapStart = Math.Max(line.Start, leadingSpan.Start);
            var overlapEnd = Math.Min(documentationCommentTrivia.FullSpan.Start, leadingSpan.End);

            if (overlapStart >= overlapEnd)
            {
                continue;
            }

            var overlap = sourceText.ToString(TextSpan.FromBounds(overlapStart, overlapEnd));

            if (overlap.Any(character => char.IsWhiteSpace(character) == false && character != '\uFEFF'))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Inserts line breaks before documentation trivia in their owning token's leading trivia. Whitespace in front of a
    /// comment stays in front of the inserted line break; the cleanup phase removes it (FMT-CLEAN-010)
    /// </summary>
    /// <param name="token">Owning token</param>
    /// <param name="documentationCommentTrivia">Documentation comment trivia owned by the token</param>
    /// <param name="endOfLine">Line-ending sequence</param>
    /// <returns>The token with each documentation comment moved onto a new line</returns>
    private static SyntaxToken MoveBeforeOwningToken(SyntaxToken token,
                                                     IReadOnlyCollection<SyntaxTrivia> documentationCommentTrivia,
                                                     string endOfLine)
    {
        var leadingTrivia = token.LeadingTrivia;
        var documentationIndices = documentationCommentTrivia.Select(trivia => leadingTrivia.IndexOf(trivia))
                                                             .Where(index => index >= 0)
                                                             .OrderByDescending(index => index)
                                                             .ToList();

        foreach (var documentationIndex in documentationIndices)
        {
            leadingTrivia = leadingTrivia.Insert(documentationIndex, SyntaxFactory.EndOfLine(endOfLine));
        }

        return token.WithLeadingTrivia(leadingTrivia);
    }

    /// <summary>
    /// Starts a new line in front of every documentation comment written behind code that documents the code following
    /// it: single-line comments in every position, delimited comments in the positions
    /// <see cref="IsMovableDelimitedDocumentation"/> admits; a comment inside a hole of a non-verbatim interpolated string
    /// below C# 11 stays where it is written (FMT-BREAK-044)
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The root with documentation comments written behind code moved onto a new line before their Roslyn owner</returns>
    private static SyntaxNode RelocateOffPositionDocumentationComments(SyntaxNode root,
                                                                       SourceText sourceText,
                                                                       FormattingContext context,
                                                                       CancellationToken cancellationToken)
    {
        var owningRelocations = new Dictionary<SyntaxToken, List<SyntaxTrivia>>();
        var previousTokenRelocationCounts = new Dictionary<SyntaxToken, int>();

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            cancellationToken.ThrowIfCancellationRequested();
            RegisterRelocation(root, trivia, sourceText, context.LanguageVersion, owningRelocations, previousTokenRelocationCounts);
        }

        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        foreach (var owningRelocation in owningRelocations)
        {
            replacements[owningRelocation.Key] = MoveBeforeOwningToken(owningRelocation.Key, owningRelocation.Value, context.EndOfLine);
        }

        foreach (var previousTokenRelocation in previousTokenRelocationCounts)
        {
            var currentPreviousToken = replacements.TryGetValue(previousTokenRelocation.Key, out var replacement)
                                           ? replacement
                                           : previousTokenRelocation.Key;
            var trailingTrivia = currentPreviousToken.TrailingTrivia;

            for (var relocationIndex = 0; relocationIndex < previousTokenRelocation.Value; relocationIndex++)
            {
                trailingTrivia = trailingTrivia.Add(SyntaxFactory.EndOfLine(context.EndOfLine));
            }

            replacements[previousTokenRelocation.Key] = currentPreviousToken.WithTrailingTrivia(trailingTrivia);
        }

        return replacements.Count == 0
                   ? root
                   : root.ReplaceTokens(replacements.Keys, (original, _) => replacements[original]);
    }

    /// <summary>
    /// Classifies and registers one off-position documentation comment relocation
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="trivia">Trivia candidate</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="languageVersion">The language version the source targets</param>
    /// <param name="owningRelocations">Relocations that split the owning token's leading trivia</param>
    /// <param name="previousTokenRelocationCounts">
    /// Line breaks to append to previous tokens, behind the whitespace that ends their trailing trivia, which the cleanup
    /// phase removes (FMT-CLEAN-010)
    /// </param>
    private static void RegisterRelocation(SyntaxNode root,
                                           SyntaxTrivia trivia,
                                           SourceText sourceText,
                                           LanguageVersion languageVersion,
                                           IDictionary<SyntaxToken, List<SyntaxTrivia>> owningRelocations,
                                           Dictionary<SyntaxToken, int> previousTokenRelocationCounts)
    {
        if (SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia) == false
            || DocumentationCommentUtilities.IsWrittenBehindSource(trivia, sourceText) == false)
        {
            return;
        }

        // An interpolation that cannot hold a line break in the target language version keeps the comment where it was
        // written (FMT-BREAK-044)
        if (StringInterpolationUtilities.IsInsideSingleLineInterpolation(trivia.Token.Parent, languageVersion))
        {
            return;
        }

        if (trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
            && IsMovableDelimitedDocumentation(trivia) == false)
        {
            return;
        }

        // Relocating the comment above its owning token is what makes it document that token. When the owner
        // does not open a node there is nothing to document - the comment is stranded before a ';' or a closing
        // '}' - so moving it changes the author's layout without making the comment mean anything, and the
        // compiler reports CS1587 either way. Leave it where it was written.
        if (DocumentationCommentUtilities.DocumentsFollowingCode(trivia.Token) == false)
        {
            return;
        }

        var owningToken = trivia.Token;

        // A delimited comment is the first comment of its owning token's leading trivia here, so its line break goes
        // in front of it in that leading trivia, and the token in front keeps its trailing trivia. That token then does
        // not end its line in the trivia, so a later phase that reads whether it does - the line placement of a
        // conditional operator reads it - sees the same trivia as before the move.
        if (trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
        {
            AddOwningRelocation(owningRelocations, owningToken, trivia);

            return;
        }

        var previousToken = GetPreviousPresentToken(owningToken);
        var isPreviousTokenInRoot = previousToken.RawKind != 0
                                    && TokenContainmentUtilities.ContainsToken(root, previousToken);

        if (HasOwningLeadingSourceOnSameLine(trivia, sourceText)
            || isPreviousTokenInRoot == false)
        {
            AddOwningRelocation(owningRelocations, owningToken, trivia);

            return;
        }

        previousTokenRelocationCounts.TryGetValue(previousToken, out var relocationCount);
        previousTokenRelocationCounts[previousToken] = relocationCount + 1;
    }

    /// <summary>
    /// Determines whether a delimited documentation comment written behind code is one this phase starts a new line in
    /// front of. FMT-DOC-001 leaves a delimited comment undecided when it stands behind an earlier comment of the same
    /// leading trivia, behind an opening brace, or behind the colon of a switch label, so only the first comment of its
    /// token's leading trivia is moved, and only when the token in front of it neither opens a block nor ends a switch
    /// label (<see cref="TriviaListUtilities.IndexOfFirstComment"/>, <see cref="BlockStartUtilities.IsFirstInBlock(PrecedingTokenFacts)"/>).
    /// A comment written behind an opening parenthesis, bracket, or <c>&lt;</c> is moved, although the blank-line boundary
    /// in front of it then inserts no blank line (<see cref="BlockStartUtilities.IsFirstBehindOpeningToken(PrecedingTokenFacts)"/>)
    /// </summary>
    /// <param name="trivia">Delimited documentation trivia written behind code</param>
    /// <returns><see langword="true"/> if the comment starts a new line; otherwise, <see langword="false"/></returns>
    private static bool IsMovableDelimitedDocumentation(SyntaxTrivia trivia)
    {
        var owningToken = trivia.Token;

        var commentIndex = TriviaListUtilities.IndexOfFirstComment(owningToken.LeadingTrivia);

        if (commentIndex < 0
            || owningToken.LeadingTrivia[commentIndex] != trivia)
        {
            return false;
        }

        var previousTokenFacts = PrecedingTokenFacts.From(SyntaxTokenNavigationUtilities.GetPreviousToken(owningToken));

        return BlockStartUtilities.IsFirstInBlock(previousTokenFacts) == false;
    }

    /// <summary>
    /// Locates the previous non-missing token
    /// </summary>
    /// <param name="owningToken">Token that owns the documentation trivia</param>
    /// <returns>The previous non-missing token, or the default token when none exists</returns>
    private static SyntaxToken GetPreviousPresentToken(SyntaxToken owningToken)
    {
        var previousToken = owningToken.GetPreviousToken(includeZeroWidth: true);

        while (previousToken.RawKind != 0 && previousToken.IsMissing)
        {
            previousToken = previousToken.GetPreviousToken(includeZeroWidth: true);
        }

        return previousToken;
    }

    /// <summary>
    /// Adds a documentation trivia item to the relocations for its owning token
    /// </summary>
    /// <param name="owningRelocations">Relocations grouped by owning token</param>
    /// <param name="owningToken">Owning token</param>
    /// <param name="trivia">Documentation trivia</param>
    private static void AddOwningRelocation(IDictionary<SyntaxToken, List<SyntaxTrivia>> owningRelocations,
                                            SyntaxToken owningToken,
                                            SyntaxTrivia trivia)
    {
        if (owningRelocations.TryGetValue(owningToken, out var documentationTrivia) == false)
        {
            documentationTrivia = [];
            owningRelocations[owningToken] = documentationTrivia;
        }

        documentationTrivia.Add(trivia);
    }

    /// <summary>
    /// Builds the replacements of the outermost normalization candidates among the specified elements. A candidate nested
    /// inside another candidate is skipped, because rebuilding the outer element already replaces the text the inner one
    /// occupies and both replacements would overwrite each other
    /// </summary>
    /// <param name="elements">Elements to inspect</param>
    /// <param name="sourceText">Source text the elements belong to</param>
    /// <param name="endOfLine">The detected line ending, written between the lines of an expanded element</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The replacements, ordered from the last element to the first, or an empty list if no element required rebuilding</returns>
    private static List<TextChange> BuildOutermostReplacements(IEnumerable<XmlElementSyntax> elements,
                                                               SourceText sourceText,
                                                               string endOfLine,
                                                               CancellationToken cancellationToken)
    {
        var candidates = elements.Where(obj => DocCommentElementNormalizer.RequiresNormalization(obj, sourceText))
                                 .ToList();
        var candidateSet = new HashSet<XmlElementSyntax>(candidates);
        var replacements = new List<TextChange>();

        foreach (var element in candidates.Where(obj => obj.Ancestors().OfType<XmlElementSyntax>().Any(candidateSet.Contains) == false)
                                          .OrderByDescending(obj => obj.Span.Start))
        {
            cancellationToken.ThrowIfCancellationRequested();

            replacements.Add(new TextChange(element.Span, DocCommentElementNormalizer.BuildReplacement(element, sourceText, endOfLine)));
        }

        return replacements;
    }

    /// <summary>
    /// Rebuilds the outermost normalization candidates of a documentation comment
    /// </summary>
    /// <param name="commentText">Text of the documentation comment</param>
    /// <param name="commentSpan">Span the comment text occupies in <paramref name="sourceText"/></param>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="endOfLine">The detected line ending, written between the lines of an expanded element</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The rebuilt comment text, or <see langword="null"/> if no element required rebuilding</returns>
    private static string NormalizeOutermostElements(string commentText,
                                                     TextSpan commentSpan,
                                                     DocumentationCommentTriviaSyntax documentationComment,
                                                     SourceText sourceText,
                                                     string endOfLine,
                                                     CancellationToken cancellationToken)
    {
        var replacements = BuildOutermostReplacements(documentationComment.DescendantNodes().OfType<XmlElementSyntax>(),
                                                      sourceText,
                                                      endOfLine,
                                                      cancellationToken);

        if (replacements.Count == 0)
        {
            return null;
        }

        var normalizedCommentText = commentText;

        foreach (var replacement in replacements)
        {
            var relativeStart = replacement.Span.Start - commentSpan.Start;
            var relativeEnd = replacement.Span.End - commentSpan.Start;

            normalizedCommentText = $"{normalizedCommentText.Substring(0, relativeStart)}{replacement.NewText}{normalizedCommentText.Substring(relativeEnd)}";
        }

        return normalizedCommentText;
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
    /// Rebuilds normalization candidates until none is left. Only the outermost candidates can be
    /// rebuilt in one round, so a <c>&lt;code&gt;</c> that needs alignment inside a <c>&lt;remarks&gt;</c>
    /// that needs alignment used to be reached by the next pipeline run instead, which broke the
    /// two-run convergence invariant. A round that changes nothing ends the loop, so the
    /// cost is one extra parse per nesting level and none at all for the common single-candidate comment
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="endOfLine">The detected line ending, written between the lines of an expanded element</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The rebuilt comment text, or <see langword="null"/> if no element required rebuilding</returns>
    private static string NormalizeElementsUntilStable(SyntaxTrivia documentationCommentTrivia,
                                                       DocumentationCommentTriviaSyntax documentationComment,
                                                       SourceText sourceText,
                                                       string endOfLine,
                                                       CancellationToken cancellationToken)
    {
        var currentComment = documentationComment;
        var currentSourceText = sourceText;
        var currentSpan = documentationCommentTrivia.FullSpan;
        var currentText = sourceText.ToString(currentSpan);
        string normalizedCommentText = null;

        for (var round = 0; round < MaximumNormalizationRounds; round++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var roundText = NormalizeOutermostElements(currentText, currentSpan, currentComment, currentSourceText, endOfLine, cancellationToken);

            if (roundText == null)
            {
                break;
            }

            normalizedCommentText = roundText;

            if (TryReadBackDocumentationComment(roundText, out var roundTrivia, out currentComment) == false)
            {
                break;
            }

            currentSourceText = SourceText.From(roundText);
            currentSpan = roundTrivia.FullSpan;
            currentText = roundText;
        }

        return normalizedCommentText;
    }

    /// <summary>
    /// Normalizes a documentation comment if any supported XML element requires it
    /// </summary>
    /// <param name="documentationCommentTrivia">Documentation comment trivia</param>
    /// <param name="documentationComment">Structured documentation comment</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="endOfLine">The detected line ending, written between the lines of an expanded element</param>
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
        var sourceText = root.SyntaxTree?.GetText(cancellationToken) ?? SourceText.From(root.ToFullString());
        var relocatedRoot = RelocateOffPositionDocumentationComments(root, sourceText, context, cancellationToken);

        if (ReferenceEquals(relocatedRoot, root) == false)
        {
            root = relocatedRoot;
            sourceText = SourceText.From(root.ToFullString());
        }

        var replacements = new Dictionary<SyntaxTrivia, SyntaxTrivia>();

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false
                || trivia.GetStructure() is not DocumentationCommentTriviaSyntax documentationComment)
            {
                continue;
            }

            // A comment stranded behind code is an ordinary comment to the compiler, and one that holds an element
            // without an end tag of its own is incomplete documentation whose intended element end is unknown:
            // rebuilding it would guess that end or pull the code that follows into the comment. Both keep their
            // text as written, every line of it, including their complete elements and their separators
            if (DocumentationCommentUtilities.IsLeftAsWritten(trivia, sourceText))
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

    #endregion // IFormattingPhase
}