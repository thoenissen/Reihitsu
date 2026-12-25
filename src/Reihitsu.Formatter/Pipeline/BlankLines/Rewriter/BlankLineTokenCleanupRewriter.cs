using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.BlankLines.Utilities;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;

namespace Reihitsu.Formatter.Pipeline.BlankLines.Rewriter;

/// <summary>
/// Subphase that cleans up token-adjacent blank-line trivia
/// </summary>
internal sealed class BlankLineTokenCleanupRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token of the current blank-line subphase
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The formatting context, which carries the facts about the token that precedes the formatting root in its document and
    /// whether node-scoped formatting keeps one line break before root documentation
    /// </summary>
    private readonly FormattingContext _context;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public BlankLineTokenCleanupRewriter(FormattingContext context, CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Collapses a leading run of blank-line trivia to zero or one line break. When the token starts the text, a byte
    /// order mark that starts the run is kept at the start of what remains, because the parser reads it as white space
    /// although it is the encoding signature of the text. It is joined with the indentation that follows it into one
    /// white-space trivia, the shape the parser gives the same text, so the indentation phase sees one line-start white
    /// space and the next run reads the same trivia
    /// </summary>
    /// <param name="token">The token to update</param>
    /// <param name="endOfLine">The detected line ending, written for the line break that is kept</param>
    /// <param name="keepSingleLineBreak">Whether one line break should be preserved</param>
    /// <param name="startsText">Whether the token starts the text, the only place where a byte order mark is kept</param>
    /// <returns>The updated token</returns>
    internal static SyntaxToken CollapseLeadingBlankLines(SyntaxToken token, string endOfLine, bool keepSingleLineBreak, bool startsText = false)
    {
        var trivia = token.LeadingTrivia;
        var indentationTrivia = new List<SyntaxTrivia>();
        var runEnd = FindLeadingBlankLineRunEnd(trivia, indentationTrivia, out var endOfLineCount);

        if (endOfLineCount == 0 || (keepSingleLineBreak && endOfLineCount == 1))
        {
            return token;
        }

        var newTrivia = new List<SyntaxTrivia>(trivia.Count - runEnd + indentationTrivia.Count + 2);
        var keepByteOrderMark = startsText && ByteOrderMarkUtilities.StartsWithByteOrderMark(trivia[0]);

        if (keepByteOrderMark && keepSingleLineBreak)
        {
            newTrivia.Add(ByteOrderMarkUtilities.CreateByteOrderMarkTrivia());
        }

        if (keepSingleLineBreak)
        {
            newTrivia.Add(SyntaxFactory.EndOfLine(endOfLine));
        }

        if (keepByteOrderMark && keepSingleLineBreak == false)
        {
            newTrivia.Add(ByteOrderMarkUtilities.CreateByteOrderMarkTrivia(indentationTrivia));
        }
        else
        {
            newTrivia.AddRange(indentationTrivia);
        }

        for (var triviaIndex = runEnd; triviaIndex < trivia.Count; triviaIndex++)
        {
            newTrivia.Add(trivia[triviaIndex]);
        }

        return token.WithLeadingTrivia(SyntaxFactory.TriviaList(newTrivia));
    }

    /// <summary>
    /// Removes the blank lines directly below the opening brace in front of a token (FMT-BLANK-007). The line directly below
    /// the brace is the one <see cref="TokenGapAnalysis.TryFindOpeningBraceLineEnd"/> finds, so the line break that ends the
    /// brace's line and every comment behind the brace stay. Blank lines of which a directive below may need one stay as well
    /// (SHARED-BLANK-011). The documentation-comment phase calls this before it moves a comment off the brace, because the
    /// line directly below the brace is read on the source
    /// </summary>
    /// <param name="token">The token behind the brace</param>
    /// <param name="braceTrailingTrivia">The trailing trivia of the brace</param>
    /// <returns>The token without the blank lines, or the original if none is removed</returns>
    internal static SyntaxToken RemoveBlankLinesBelowOpeningBrace(SyntaxToken token, SyntaxTriviaList braceTrailingTrivia)
    {
        var trivia = token.LeadingTrivia;

        TokenGapAnalysis.TryFindOpeningBraceLineEnd(braceTrailingTrivia, trivia, out _, out var lineBelowStartIndex);

        if (lineBelowStartIndex < 0)
        {
            return token;
        }

        var contentLineStartIndex = lineBelowStartIndex;

        for (var triviaIndex = lineBelowStartIndex; triviaIndex < trivia.Count; triviaIndex++)
        {
            if (trivia[triviaIndex].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                contentLineStartIndex = triviaIndex + 1;
            }
            else if (trivia[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia) == false)
            {
                break;
            }
        }

        return contentLineStartIndex == lineBelowStartIndex
               || KeptDocumentationComments.IsBlankLineBelowBraceRequiredForDirective(braceTrailingTrivia,
                                                                                      trivia,
                                                                                      lineBelowStartIndex,
                                                                                      contentLineStartIndex)
                   ? token
                   : token.WithLeadingTrivia(trivia.Take(lineBelowStartIndex).Concat(trivia.Skip(contentLineStartIndex)));
    }

    /// <summary>
    /// Determines whether a token starts with a line break followed by a single-line documentation comment
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> when one boundary line break can be preserved before the documentation comment</returns>
    private static bool StartsWithSingleLineDocumentationCommentAfterLineBreak(SyntaxToken token)
    {
        var foundLineBreak = false;

        foreach (var trivia in token.LeadingTrivia)
        {
            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                continue;
            }

            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                foundLineBreak = true;

                continue;
            }

            return foundLineBreak && trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia);
        }

        return false;
    }

    /// <summary>
    /// Finds the end of the leading run of line breaks and whitespace in a trivia list
    /// </summary>
    /// <param name="trivia">The leading trivia</param>
    /// <param name="indentationTrivia">Receives the whitespace behind the last line break of the run, the indentation of the line the run ends on</param>
    /// <param name="endOfLineCount">The number of line breaks in the run</param>
    /// <returns>The index of the first trivia behind the run</returns>
    private static int FindLeadingBlankLineRunEnd(SyntaxTriviaList trivia, List<SyntaxTrivia> indentationTrivia, out int endOfLineCount)
    {
        var runEnd = 0;

        endOfLineCount = 0;

        while (runEnd < trivia.Count)
        {
            if (trivia[runEnd].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                endOfLineCount++;
                indentationTrivia.Clear();
            }
            else if (trivia[runEnd].IsKind(SyntaxKind.WhitespaceTrivia) == false)
            {
                break;
            }
            else if (endOfLineCount > 0)
            {
                indentationTrivia.Add(trivia[runEnd]);
            }

            runEnd++;
        }

        return runEnd;
    }

    /// <summary>
    /// Removes blank lines that appear between a trailing <c>#endregion</c> directive in the
    /// leading trivia and the token itself
    /// </summary>
    /// <param name="token">The token to update</param>
    /// <param name="endOfLine">The detected line ending, written for the line break that is kept</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveBlankLinesAfterTrailingEndRegion(SyntaxToken token, string endOfLine)
    {
        var trivia = token.LeadingTrivia;
        var endRegionIndex = -1;

        for (var triviaIndex = trivia.Count - 1; triviaIndex >= 0; triviaIndex--)
        {
            if (trivia[triviaIndex].IsKind(SyntaxKind.EndRegionDirectiveTrivia))
            {
                endRegionIndex = triviaIndex;

                break;
            }
        }

        if (endRegionIndex < 0)
        {
            return token;
        }

        return RemoveExcessBlankLinesAfterIndex(token, endRegionIndex, endOfLine);
    }

    /// <summary>
    /// Removes blank lines that appear between a trailing, non-region directive or disabled-text
    /// block — the last significant trivia in the leading trivia — and the anchor token itself. Unlike
    /// <see cref="RemoveBlankLinesAfterTrailingEndRegion"/>, which owns the region-specific case, this
    /// method is the counterpart that lets an anchor token whose own adjacent run <see cref="CollapseLeadingBlankLines"/>
    /// cannot reach — because a directive or disabled-text block sits between the run it inspects and
    /// the token — still enforce the "no blank line directly adjacent" rule RH5024/RH5025/RH5026/RH5027
    /// require, for every anchor kind, the chained keywords <c>else</c>/<c>catch</c>/<c>finally</c>/<c>while</c>
    /// and the closing brackets and parentheses of FMT-BLANK-019 included (FMT-BLANK-009).
    /// </summary>
    /// <param name="token">The token to update</param>
    /// <param name="endOfLine">The detected line ending, written for the line break that is kept</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveBlankLinesAfterTrailingDirective(SyntaxToken token, string endOfLine)
    {
        var trivia = token.LeadingTrivia;
        var lastContentIndex = SyntaxTriviaUtilities.FindLastSignificantTriviaIndex(trivia);

        if (lastContentIndex < 0)
        {
            return token;
        }

        return RemoveExcessBlankLinesAfterIndex(token, lastContentIndex, endOfLine);
    }

    /// <summary>
    /// Removes blank lines that appear between the trivia at <paramref name="anchorIndex"/> and the
    /// token itself, leaving exactly the line break the anchor trivia's own termination requires — zero
    /// when it already embeds one (see <see cref="SyntaxTriviaUtilities.EndsWithLineBreak"/>), one
    /// otherwise
    /// </summary>
    /// <param name="token">The token to update</param>
    /// <param name="anchorIndex">The leading-trivia index whose trailing run should be normalized</param>
    /// <param name="endOfLine">The detected line ending, written for the line break that is kept</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveExcessBlankLinesAfterIndex(SyntaxToken token, int anchorIndex, string endOfLine)
    {
        return RemoveExcessBlankLinesBetweenIndices(token, anchorIndex, token.LeadingTrivia.Count, endOfLine);
    }

    /// <summary>
    /// Removes blank lines that appear between the trivia at <paramref name="anchorIndex"/> and the trivia at
    /// <paramref name="endIndex"/> — or the token itself when it is the end of the list — leaving exactly the line break the
    /// anchor trivia's own termination requires: zero when it already embeds one (see
    /// <see cref="SyntaxTriviaUtilities.EndsWithLineBreak"/>), one otherwise
    /// </summary>
    /// <param name="token">The token to update</param>
    /// <param name="anchorIndex">The leading-trivia index whose trailing run should be normalized</param>
    /// <param name="endIndex">The leading-trivia index of the content behind the run, or the count of the list for the token</param>
    /// <param name="endOfLine">The detected line ending, written for the line break that is kept</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveExcessBlankLinesBetweenIndices(SyntaxToken token, int anchorIndex, int endIndex, string endOfLine)
    {
        var trivia = token.LeadingTrivia;

        // The anchor trivia may carry its own trailing line break (a directive or #endregion), so any
        // end-of-line trivia that follows it in the list represents a blank line
        var endOfLineCount = 0;
        var indentationTrivia = new List<SyntaxTrivia>();

        for (var triviaIndex = anchorIndex + 1; triviaIndex < endIndex; triviaIndex++)
        {
            if (trivia[triviaIndex].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                endOfLineCount++;
                indentationTrivia.Clear();
            }
            else if (trivia[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                indentationTrivia.Add(trivia[triviaIndex]);
            }
            else
            {
                // A comment or other directive sits between the anchor trivia and the token — leave it alone
                return token;
            }
        }

        var anchorEndsWithLineBreak = SyntaxTriviaUtilities.EndsWithLineBreak(trivia[anchorIndex]);
        var requiredLineBreaks = anchorEndsWithLineBreak ? 0 : 1;

        if (endOfLineCount <= requiredLineBreaks)
        {
            return token;
        }

        var newTrivia = new List<SyntaxTrivia>(trivia.Count - endIndex + anchorIndex + 1 + requiredLineBreaks + indentationTrivia.Count);

        for (var triviaIndex = 0; triviaIndex <= anchorIndex; triviaIndex++)
        {
            newTrivia.Add(trivia[triviaIndex]);
        }

        if (requiredLineBreaks == 1)
        {
            newTrivia.Add(SyntaxFactory.EndOfLine(endOfLine));
        }

        newTrivia.AddRange(indentationTrivia);

        for (var triviaIndex = endIndex; triviaIndex < trivia.Count; triviaIndex++)
        {
            newTrivia.Add(trivia[triviaIndex]);
        }

        return token.WithLeadingTrivia(SyntaxFactory.TriviaList(newTrivia));
    }

    /// <summary>
    /// Finds the last content trivia in a leading trivia list in front of the specified index
    /// </summary>
    /// <param name="trivia">The leading trivia to inspect</param>
    /// <param name="endExclusive">The exclusive end of the inspected range</param>
    /// <returns>The index of the last content trivia in front of <paramref name="endExclusive"/>; <c>-1</c> when there is none</returns>
    private static int FindLastContentIndexBefore(SyntaxTriviaList trivia, int endExclusive)
    {
        for (var triviaIndex = endExclusive - 1; triviaIndex >= 0; triviaIndex--)
        {
            if (trivia[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia) == false
                && trivia[triviaIndex].IsKind(SyntaxKind.EndOfLineTrivia) == false)
            {
                return triviaIndex;
            }
        }

        return -1;
    }

    /// <summary>
    /// Removes the blank lines above the comment glued to the token (FMT-BLANK-018), as directly before the token. The blank
    /// lines between the comment and the content in front of it, another comment or the previous token, are removed. When a
    /// directive or disabled text stands in the gap, nothing is removed: the blank line below a region directive is the
    /// region's (SHARED-BLANK-006), and the others are the author's
    /// </summary>
    /// <param name="token">The token to update; the caller has established that it is one whose blank lines directly before it are removed</param>
    /// <param name="previousToken">The facts about the token that precedes <paramref name="token"/></param>
    /// <param name="context">The formatting context, which carries the detected line ending and the facts about the formatting root</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveBlankLinesAboveGluedComment(SyntaxToken token, PrecedingTokenFacts previousToken, FormattingContext context)
    {
        var trivia = token.LeadingTrivia;
        var gluedCommentIndex = BraceBlankLinePolicy.FindGluedCommentIndex(token, previousToken);

        if (gluedCommentIndex < 0
            || trivia.Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia))
        {
            return token;
        }

        var previousContentIndex = FindLastContentIndexBefore(trivia, gluedCommentIndex);

        return previousContentIndex < 0
                   ? CollapseLeadingBlankLines(token, context.EndOfLine, keepSingleLineBreak: previousToken.EndsLine == false)
                   : RemoveExcessBlankLinesBetweenIndices(token, previousContentIndex, gluedCommentIndex, context.EndOfLine);
    }

    /// <summary>
    /// Removes the blank lines between an ordinary comment on its own line and the token behind it, when that comment is the
    /// last content of the gap and its line starts a line of its own (FMT-BLANK-020). The position is the one
    /// <see cref="BraceBlankLinePolicy.FindTokenLineStartIndex"/> classifies: a comment on the token's line, also one that
    /// starts on an earlier line, is FMT-BLANK-018's. What stands in front of the comment on its line does not matter
    /// </summary>
    /// <param name="token">The token to update; the caller has established that it is one FMT-BLANK-020 names</param>
    /// <param name="previousToken">The facts about the token that precedes <paramref name="token"/></param>
    /// <param name="context">The formatting context, which carries the detected line ending and the facts about the formatting root</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveBlankLinesBehindLastOwnLineComment(SyntaxToken token,
                                                                        PrecedingTokenFacts previousToken,
                                                                        FormattingContext context)
    {
        var trivia = token.LeadingTrivia;
        var lastContentIndex = FindLastContentIndexBefore(trivia, trivia.Count);

        if (lastContentIndex < 0
            || TriviaListUtilities.IsOrdinaryComment(trivia[lastContentIndex]) == false
            || BraceBlankLinePolicy.FindTokenLineStartIndex(token) >= 0
            || TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token,
                                                               TriviaListUtilities.FindFirstContentIndexOnLine(trivia, lastContentIndex + 1),
                                                               previousToken.Exists,
                                                               previousToken.TrailingTrivia) == false)
        {
            return token;
        }

        return RemoveExcessBlankLinesAfterIndex(token, lastContentIndex, context.EndOfLine);
    }

    /// <summary>
    /// Removes blank lines that appear after a documentation comment in leading trivia, except where a directive below may
    /// need one (SHARED-BLANK-011)
    /// </summary>
    /// <param name="trivia">The leading trivia to update</param>
    /// <param name="documentationCommentIndex">The documentation comment index</param>
    /// <returns>The updated leading trivia</returns>
    private static SyntaxTriviaList RemoveBlankLinesAfterDocumentationComment(SyntaxTriviaList trivia,
                                                                              int documentationCommentIndex)
    {
        if (documentationCommentIndex == trivia.Count - 1)
        {
            return trivia;
        }

        var documentationCommentEndsWithLineBreak = SyntaxTriviaUtilities.EndsWithLineBreak(trivia[documentationCommentIndex]);

        if (TryGetDocumentationBlankLineRun(trivia,
                                            documentationCommentIndex,
                                            documentationCommentEndsWithLineBreak,
                                            out var firstEndOfLineIndex,
                                            out var removeUntil,
                                            out var indentationTrivia) == false
            || TokenGapAnalysis.IsBlankLineRequiredForDirective(trivia, documentationCommentIndex + 1, removeUntil + 1))
        {
            return trivia;
        }

        var preservedLineBreakCount = documentationCommentEndsWithLineBreak ? 0 : 1;
        var newTrivia = new List<SyntaxTrivia>(trivia.Count - (removeUntil - documentationCommentIndex) + preservedLineBreakCount);

        for (var triviaIndex = 0; triviaIndex <= documentationCommentIndex; triviaIndex++)
        {
            newTrivia.Add(trivia[triviaIndex]);
        }

        if (documentationCommentEndsWithLineBreak == false)
        {
            newTrivia.Add(trivia[firstEndOfLineIndex]);
        }

        newTrivia.AddRange(indentationTrivia);

        for (var triviaIndex = removeUntil + 1; triviaIndex < trivia.Count; triviaIndex++)
        {
            newTrivia.Add(trivia[triviaIndex]);
        }

        return SyntaxFactory.TriviaList(newTrivia);
    }

    /// <summary>
    /// Removes blank lines that appear after every documentation comment that documents the declaration a token starts
    /// (<see cref="RemoveBlankLinesAfterDocumentationComment"/>). The blank lines behind one that documents nothing are those
    /// behind an ordinary comment and stay (FMT-BLANK-010)
    /// </summary>
    /// <param name="token">The first token of a declaration</param>
    /// <returns>The updated token</returns>
    private static SyntaxToken RemoveBlankLinesAfterLeadingDocumentationComments(SyntaxToken token)
    {
        var trivia = token.LeadingTrivia;
        var firstDocumentingIndex = DocumentingCommentUtilities.GetFirstDocumentingIndex(trivia, SyntaxTriviaUtilities.IsDocumentationCommentTrivia);

        if (firstDocumentingIndex < 0)
        {
            return token;
        }

        for (var documentationCommentIndex = trivia.Count - 1; documentationCommentIndex >= firstDocumentingIndex; documentationCommentIndex--)
        {
            if (SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia[documentationCommentIndex]))
            {
                trivia = RemoveBlankLinesAfterDocumentationComment(trivia, documentationCommentIndex);
            }
        }

        return token.WithLeadingTrivia(trivia);
    }

    /// <summary>
    /// Tries to locate the blank-line run that follows the specified documentation comment
    /// </summary>
    /// <param name="trivia">The trivia list to inspect</param>
    /// <param name="documentationCommentIndex">The documentation comment index</param>
    /// <param name="documentationCommentEndsWithLineBreak">Whether the documentation comment embeds its terminating line break</param>
    /// <param name="firstEndOfLineIndex">The index of the first explicit end-of-line after the documentation comment</param>
    /// <param name="removeUntil">The final trivia index that belongs to the removable run</param>
    /// <param name="indentationTrivia">Indentation trivia that should be preserved for the next line</param>
    /// <returns><see langword="true"/> when removable blank-line trivia was found; otherwise, <see langword="false"/></returns>
    private static bool TryGetDocumentationBlankLineRun(SyntaxTriviaList trivia,
                                                        int documentationCommentIndex,
                                                        bool documentationCommentEndsWithLineBreak,
                                                        out int firstEndOfLineIndex,
                                                        out int removeUntil,
                                                        out List<SyntaxTrivia> indentationTrivia)
    {
        var endOfLineCount = 1;
        firstEndOfLineIndex = documentationCommentIndex + 1;
        indentationTrivia = [];
        removeUntil = firstEndOfLineIndex;

        while (firstEndOfLineIndex < trivia.Count
               && trivia[firstEndOfLineIndex].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            firstEndOfLineIndex++;
        }

        if (firstEndOfLineIndex >= trivia.Count
            || trivia[firstEndOfLineIndex].IsKind(SyntaxKind.EndOfLineTrivia) == false)
        {
            return false;
        }

        removeUntil = firstEndOfLineIndex;

        while (removeUntil + 1 < trivia.Count
               && (trivia[removeUntil + 1].IsKind(SyntaxKind.EndOfLineTrivia)
                   || trivia[removeUntil + 1].IsKind(SyntaxKind.WhitespaceTrivia)))
        {
            removeUntil++;

            if (trivia[removeUntil].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                endOfLineCount++;
                indentationTrivia.Clear();
            }
            else if (trivia[removeUntil].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                indentationTrivia.Add(trivia[removeUntil]);
            }
        }

        var requiredEndOfLineCount = documentationCommentEndsWithLineBreak ? 0 : 1;

        return endOfLineCount > requiredEndOfLineCount;
    }

    /// <summary>
    /// Removes the blank lines directly before a token in front of which no blank line stands (FMT-BLANK-008,
    /// FMT-BLANK-009): the leading run of blank lines is collapsed unless a non-region directive or disabled text stands in
    /// the leading trivia or the run stands behind an opening token that decides it on its own, and the blank lines behind a
    /// trailing non-region directive are removed
    /// </summary>
    /// <param name="token">The visited token</param>
    /// <param name="previousToken">The facts of the token in front of it</param>
    /// <returns>The updated token</returns>
    private SyntaxToken RemoveBlankLinesDirectlyBeforeToken(SyntaxToken token, PrecedingTokenFacts previousToken)
    {
        // These are two independent questions, not alternatives: a non-region directive or disabled
        // text anywhere in the leading trivia means the run CollapseLeadingBlankLines inspects — the
        // one starting at the first leading trivia — is the author's separator in front of that
        // directive, not a blank line adjacent to this token, so collapsing it would delete a blank
        // line RH5024/25/26/27 do not report; that run must be left alone whenever such a directive
        // is present anywhere, however far from the token. Separately, when the *last* significant
        // trivia specifically is a non-region directive, the run that genuinely is adjacent to the
        // token sits after it, and RemoveBlankLinesAfterTrailingDirective is what enforces the "no
        // blank line directly adjacent" rule there (FMT-BLANK-009). This phase is the only owner of
        // these blank lines; the line-break phase keeps the ones it finds (FMT-BREAK-030).
        var hasNonRegionDirective = token.LeadingTrivia.Any(static trivia => SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(trivia)
                                                                             && SyntaxTriviaUtilities.IsRegionDirective(trivia) == false);

        // Behind an opening token, a leading blank line above a comment is the author's blank line behind that token,
        // not one directly before this token, and it is kept (FMT-BLANK-011, FMT-BLANK-019). Behind an opening brace
        // VisitToken has already removed the run (FMT-BLANK-007), and what it left keeps a directive valid (SHARED-BLANK-011)
        var isRunBehindOpeningTokenKept = previousToken.Kind == SyntaxKind.OpenBraceToken
                                          || (previousToken.OpensContent
                                              && token.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia));

        if (hasNonRegionDirective == false
            && isRunBehindOpeningTokenKept == false)
        {
            var keepSingleLineBreak = previousToken.EndsLine == false;
            token = CollapseLeadingBlankLines(token, _context.EndOfLine, keepSingleLineBreak);
        }

        var lastSignificantIndex = SyntaxTriviaUtilities.FindLastSignificantTriviaIndex(token.LeadingTrivia);
        var lastSignificantIsNonRegionDirective = lastSignificantIndex >= 0
                                                  && SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(token.LeadingTrivia[lastSignificantIndex])
                                                  && SyntaxTriviaUtilities.IsRegionDirective(token.LeadingTrivia[lastSignificantIndex]) == false;

        if (lastSignificantIsNonRegionDirective)
        {
            token = RemoveBlankLinesAfterTrailingDirective(token, _context.EndOfLine);
        }

        return token;
    }

    #endregion // Methods

    #region CSharpSyntaxRewriter

    /// <inheritdoc />
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        // Read before the base visit: a token it rewrites is detached and no longer knows its position in the text or its parent
        var startsText = token.FullSpan.Start == 0;
        var removesBlankLinesDirectlyBefore = BraceBlankLinePolicy.RemovesBlankLinesDirectlyBefore(token);
        var startsDeclaration = DocumentingCommentUtilities.GetDeclarationStartingWith(token) != null;

        token = base.VisitToken(token);

        var tokenInFront = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        var previousToken = PrecedingTokenFacts.From(tokenInFront);

        if (previousToken.Exists == false)
        {
            // Neither the visited tree nor the caller knows a preceding token: the root starts its file, or the caller
            // formats a node on its own. Leading blank lines are collapsed, except that node-scoped formatting keeps one
            // line break before the root's documentation
            var keepDocumentationBoundary = _context.PreserveRootDocumentationBoundary
                                            && StartsWithSingleLineDocumentationCommentAfterLineBreak(token);

            token = CollapseLeadingBlankLines(token, _context.EndOfLine, keepDocumentationBoundary, startsText);
        }

        if (previousToken.Kind == SyntaxKind.OpenBraceToken)
        {
            token = RemoveBlankLinesBelowOpeningBrace(token, tokenInFront.TrailingTrivia);
        }

        // The opening brace of a block statement that follows a statement starts a statement; the statement rules decide the
        // blank lines above it (FMT-BLANK-017), so neither FMT-BLANK-008 nor FMT-BLANK-009 reaches it
        if (removesBlankLinesDirectlyBefore)
        {
            token = RemoveBlankLinesDirectlyBeforeToken(token, previousToken);
        }

        if (token.IsKind(SyntaxKind.CloseBraceToken))
        {
            token = RemoveBlankLinesAfterTrailingEndRegion(token, _context.EndOfLine);
        }

        // The tokens directly before which no blank line stands are also those behind an own-line comment that no blank
        // line separates from them (FMT-BLANK-020), and above a comment glued to them FMT-BLANK-018 decides as directly
        // before the token
        if (removesBlankLinesDirectlyBefore)
        {
            token = RemoveBlankLinesBehindLastOwnLineComment(token, previousToken, _context);
            token = RemoveBlankLinesAboveGluedComment(token, previousToken, _context);
        }

        if (startsDeclaration)
        {
            token = RemoveBlankLinesAfterLeadingDocumentationComments(token);
        }

        return token;
    }

    #endregion // CSharpSyntaxRewriter
}