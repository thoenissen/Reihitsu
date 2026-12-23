using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Provides helpers for analyzing blank lines around <c>#region</c> and <c>#endregion</c> directives
/// </summary>
public static class RegionDirectiveBlankLineUtilities
{
    #region Methods

    /// <summary>
    /// Removes whole directive lines from a text, together with the blank lines the removal leaves at the start of a body,
    /// at the end of a body, at the start of the file, or doubled between two lines, and the line breaks it leaves at the end
    /// of the file, where only a directive keeps its own (SHARED-FIX-007, <i>Removed directive line</i>). The start of a
    /// body is the line directly below an opening brace, also with a comment behind the brace (SHARED-BLANK-010), except where a
    /// directive may need the blank line there (SHARED-BLANK-011), which is then one between two lines. Its end is the line
    /// in front of a line whose first token is a closing brace, whatever construct the braces belong to. Where the removal
    /// joins blank lines that a removed line separated, the blank lines in front of the first removed line stay and the
    /// others go. No blank line is inserted, and a blank line that no removed line touches stays
    /// </summary>
    /// <param name="root">Syntax root of the text</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="removedLineIndices">Zero-based indices of the lines to remove</param>
    /// <returns>The text without the lines</returns>
    public static SourceText RemoveDirectiveLines(SyntaxNode root, SourceText sourceText, ISet<int> removedLineIndices)
    {
        var lines = sourceText.Lines;
        var removedLines = new HashSet<int>(removedLineIndices);
        var openBraceLineEndIndices = FormattingTextAnalysisUtilities.GetOpeningBraceLineEndIndices(root, sourceText);

        for (var lineIndex = 0; lineIndex < lines.Count; lineIndex++)
        {
            if (removedLines.Contains(lineIndex) == false
                && FormattingTextAnalysisUtilities.IsBlankLine(sourceText, lineIndex)
                && IsBlankLineLeftOverByRemoval(root, sourceText, removedLines, removedLineIndices, openBraceLineEndIndices, lineIndex))
            {
                removedLines.Add(lineIndex);
            }
        }

        var changes = new List<TextChange>();

        foreach (var lineIndex in removedLines)
        {
            changes.Add(new TextChange(lines[lineIndex].SpanIncludingLineBreak, string.Empty));
        }

        var lastKeptLineIndex = lines.Count - 1;

        while (lastKeptLineIndex >= 0
               && removedLines.Contains(lastKeptLineIndex))
        {
            lastKeptLineIndex--;
        }

        if (lastKeptLineIndex >= 0
            && lastKeptLineIndex < lines.Count - 1
            && root.FindTrivia(GetContentStart(sourceText, lastKeptLineIndex)).IsDirective == false)
        {
            changes.Add(new TextChange(TextSpan.FromBounds(lines[lastKeptLineIndex].End, lines[lastKeptLineIndex].EndIncludingLineBreak),
                                       string.Empty));
        }

        return sourceText.WithChanges(changes);
    }

    /// <summary>
    /// Determines whether removing directive lines would leave a comment directly above other code (RH7303-006, RH7310-005): a
    /// comment starts the line directly above the first of them, or ends there and starts an earlier line, and the line directly
    /// below the last of them holds more than whitespace and does not start with a closing brace. Such a brace is the one that
    /// encloses the region, and a comment left directly above it describes no other code
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="firstDirective">The first directive of the lines</param>
    /// <param name="lastDirective">The last directive of the lines</param>
    /// <returns><see langword="true"/> if the removal would move a comment onto other code; otherwise, <see langword="false"/></returns>
    public static bool WouldRemovalLeaveCommentAboveCode(SourceText sourceText, SyntaxTrivia firstDirective, SyntaxTrivia lastDirective)
    {
        var followingLineIndex = sourceText.Lines.GetLineFromPosition(lastDirective.SpanStart).LineNumber + 1;

        if (followingLineIndex >= sourceText.Lines.Count)
        {
            return false;
        }

        var followingLine = FormattingTextAnalysisUtilities.GetLineText(sourceText, sourceText.Lines[followingLineIndex]).TrimStart();

        return followingLine.Length > 0
               && followingLine[0] != '}'
               && StandsDirectlyBelowCommentLine(sourceText, firstDirective);
    }

    /// <summary>
    /// Gets the first and the last of the directives whose lines, with nothing between them, separate the line above from the line
    /// below an <c>#endregion</c> (RH7303-006): every <c>#region</c> and <c>#endregion</c> line directly above it counts, and
    /// every <c>#endregion</c> line directly below it. A <c>#region</c> below starts another region, which a comment above
    /// would head
    /// </summary>
    /// <param name="endRegionTrivia">End-region directive</param>
    /// <returns>The first and the last directive, each of which can be the given one</returns>
    public static (SyntaxTrivia First, SyntaxTrivia Last) GetAdjacentRegionDirectives(SyntaxTrivia endRegionTrivia)
    {
        var leadingTrivia = endRegionTrivia.Token.LeadingTrivia;
        var firstIndex = leadingTrivia.IndexOf(endRegionTrivia);
        var lastIndex = firstIndex;

        // A directive carries the line break that ends its line, so only whitespace stands between two adjacent directive lines
        for (var index = firstIndex;
             index >= 0 && SyntaxTriviaUtilities.IsRegionDirective(leadingTrivia[index]);
             index = SkipWhitespaceBackward(leadingTrivia, index - 1))
        {
            firstIndex = index;
        }

        for (var index = lastIndex + 1; index < leadingTrivia.Count; index++)
        {
            if (leadingTrivia[index].IsKind(SyntaxKind.EndRegionDirectiveTrivia))
            {
                lastIndex = index;
            }
            else if (leadingTrivia[index].IsKind(SyntaxKind.WhitespaceTrivia) == false)
            {
                break;
            }
        }

        return (leadingTrivia[firstIndex], leadingTrivia[lastIndex]);
    }

    /// <summary>
    /// Determines whether a region or end region directive is missing the blank line that must precede it. This is the one
    /// statement of the rule: the line directly above the directive has to be blank, unless the directive stands on the
    /// first line or directly below an opening brace, with or without a comment behind the brace (SHARED-BLANK-010). Nothing
    /// else on the line above, such as a conditional directive, and no other directive in the same gap exempts it. The analyzer and its code fix read the facts from the
    /// source text, the formatter reads them from the trivia around the directive
    /// </summary>
    /// <param name="hasLineAbove">Whether a line stands above the directive, that is whether it is not on the first line</param>
    /// <param name="isLineAboveBlank">Whether the line directly above the directive holds nothing but whitespace</param>
    /// <param name="isDirectlyBelowOpenBrace">
    /// Whether the directive stands on the line directly below an opening brace that ends its line
    /// </param>
    /// <returns><see langword="true"/> when a blank line must be inserted before the directive</returns>
    public static bool IsMissingRequiredBlankLineBefore(bool hasLineAbove, bool isLineAboveBlank, bool isDirectlyBelowOpenBrace)
    {
        return hasLineAbove
               && isLineAboveBlank == false
               && isDirectlyBelowOpenBrace == false;
    }

    /// <summary>
    /// Determines whether the directive on the specified line is missing the blank line that must precede it, reading the
    /// facts of <see cref="IsMissingRequiredBlankLineBefore(bool, bool, bool)"/> from the source text
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="directiveLineIndex">Zero-based line index of the directive</param>
    /// <param name="openBraceLineEndIndices">Indices of the lines whose line break ends the line of an opening brace</param>
    /// <returns><see langword="true"/> when a blank line must be inserted before the directive</returns>
    public static bool IsMissingRequiredBlankLineBefore(SourceText sourceText, int directiveLineIndex, ISet<int> openBraceLineEndIndices)
    {
        var hasLineAbove = directiveLineIndex > 0;

        return IsMissingRequiredBlankLineBefore(hasLineAbove,
                                                hasLineAbove && FormattingTextAnalysisUtilities.IsBlankLine(sourceText, directiveLineIndex - 1),
                                                hasLineAbove && openBraceLineEndIndices.Contains(directiveLineIndex - 1));
    }

    /// <summary>
    /// Determines whether a region or end region directive requires the line below it to be blank (SHARED-BLANK-006). This is
    /// the one statement of the closing-brace exemption: a <c>#region</c> always requires the blank line, an
    /// <c>#endregion</c> requires it unless the line below begins with a closing brace <c>}</c>. Whether the directive stands
    /// on the last line is the caller's fact
    /// </summary>
    /// <param name="isEndRegion">Whether the directive is an <c>#endregion</c></param>
    /// <param name="doesLineBelowBeginWithCloseBrace">Whether the first token of the line below the directive is a closing brace</param>
    /// <returns><see langword="true"/> when the line below the directive has to be blank</returns>
    public static bool RequiresBlankLineBelow(bool isEndRegion, bool doesLineBelowBeginWithCloseBrace)
    {
        return isEndRegion == false
               || doesLineBelowBeginWithCloseBrace == false;
    }

    /// <summary>
    /// Determines whether the directive on the specified line is missing the blank line that must follow it, applying
    /// <see cref="RequiresBlankLineBelow(bool, bool)"/> to the line directly below the directive
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="directiveLineIndex">Zero-based line index of the directive</param>
    /// <param name="isEndRegion">Whether the directive is an <c>#endregion</c></param>
    /// <param name="closeBraceStartLineIndices">Line indices whose first token is a closing brace</param>
    /// <returns><see langword="true"/> when a blank line must be inserted after the directive</returns>
    public static bool IsMissingRequiredBlankLineAfter(SourceText sourceText,
                                                       int directiveLineIndex,
                                                       bool isEndRegion,
                                                       ISet<int> closeBraceStartLineIndices)
    {
        return directiveLineIndex < sourceText.Lines.Count - 1
               && FormattingTextAnalysisUtilities.IsBlankLine(sourceText, directiveLineIndex + 1) == false
               && RequiresBlankLineBelow(isEndRegion, closeBraceStartLineIndices.Contains(directiveLineIndex + 1));
    }

    /// <summary>
    /// Determines whether the blank lines directly above a target line follow a region directive that requires the blank
    /// line below it, so a rule that deletes blank lines in front of the target must not report them. The nearest line above
    /// the target that is not blank has to start with an active <c>#region</c> or <c>#endregion</c>, and
    /// <see cref="RequiresBlankLineBelow(bool, bool)"/> decides the closing-brace exemption on the target line
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="targetLineIndex">Zero-based index of the line below the blank lines</param>
    /// <returns><see langword="true"/> when the blank lines above the target follow a region directive that requires one</returns>
    public static bool FollowsRegionDirectiveRequiringBlankLine(SyntaxNode root, SourceText sourceText, int targetLineIndex)
    {
        var directiveLineIndex = FormattingTextAnalysisUtilities.FindPreviousNonBlankLineIndex(sourceText, targetLineIndex);

        if (directiveLineIndex < 0)
        {
            return false;
        }

        var directive = root.FindTrivia(GetContentStart(sourceText, directiveLineIndex)).GetStructure();

        if (directive is not (RegionDirectiveTriviaSyntax { IsActive: true } or EndRegionDirectiveTriviaSyntax { IsActive: true }))
        {
            return false;
        }

        var targetContentStart = GetContentStart(sourceText, targetLineIndex);
        var targetFirstToken = root.FindToken(targetContentStart);
        var doesTargetBeginWithCloseBrace = targetFirstToken.IsKind(SyntaxKind.CloseBraceToken)
                                            && targetFirstToken.SpanStart == targetContentStart;

        return RequiresBlankLineBelow(directive is EndRegionDirectiveTriviaSyntax, doesTargetBeginWithCloseBrace);
    }

    /// <summary>
    /// Determines whether a kept blank line has to go with the removal: it belongs to a run of blank and removed lines that
    /// a removed line touches, and it is doubled by the removal, or the run starts or ends the file, starts directly below an
    /// opening brace and what the removal leaves behind it needs no blank line there (SHARED-BLANK-011), or ends in front of
    /// a line whose first token is a closing brace
    /// </summary>
    /// <param name="root">Syntax root of the text</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="removedLines">Lines removed so far, the blank lines this removal already takes included</param>
    /// <param name="removedLineIndices">Zero-based indices of the lines the caller removes</param>
    /// <param name="openBraceLineEndIndices">Indices of the lines whose line break ends the line of an opening brace</param>
    /// <param name="lineIndex">Zero-based index of the blank line</param>
    /// <returns><see langword="true"/> when the blank line has to be removed</returns>
    private static bool IsBlankLineLeftOverByRemoval(SyntaxNode root,
                                                     SourceText sourceText,
                                                     ISet<int> removedLines,
                                                     ISet<int> removedLineIndices,
                                                     ISet<int> openBraceLineEndIndices,
                                                     int lineIndex)
    {
        var lines = sourceText.Lines;

        // The run of blank and removed lines this blank line belongs to, between two kept lines that hold content
        var runStart = lineIndex;
        var runEnd = lineIndex;

        while (runStart > 0
               && IsBlankOrRemovedLine(sourceText, removedLines, runStart - 1))
        {
            runStart--;
        }

        while (runEnd < lines.Count - 1
               && IsBlankOrRemovedLine(sourceText, removedLines, runEnd + 1))
        {
            runEnd++;
        }

        var contentStart = lines[runEnd].EndIncludingLineBreak;
        var touchesRemoval = TouchesRemoval(removedLineIndices, runStart, runEnd, lineIndex, out var isDoubled);

        return touchesRemoval
               && (isDoubled
                   || runStart == 0
                   || runEnd == lines.Count - 1
                   || (openBraceLineEndIndices.Contains(runStart - 1)
                       && FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective(root, lines[runStart].Start, contentStart) == false)
                   || IsFirstTokenOfLine(root, lines[runEnd + 1], SyntaxKind.CloseBraceToken));
    }

    /// <summary>
    /// Determines whether a comment starts the line directly above a directive, or ends on that line and starts an earlier one,
    /// with no blank line between them. Every comment on that line is read back to the first one, which must not stand behind
    /// code: a documentation comment behind code belongs to the leading trivia of the next token, as the directive does, and any
    /// other comment behind code to the trailing trivia of the code's token
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="directiveTrivia">The directive trivia</param>
    /// <returns><see langword="true"/> if the directive stands directly below such a comment; otherwise, <see langword="false"/></returns>
    private static bool StandsDirectlyBelowCommentLine(SourceText sourceText, SyntaxTrivia directiveTrivia)
    {
        var leadingTrivia = directiveTrivia.Token.LeadingTrivia;
        var triviaIndex = SkipWhitespaceBackward(leadingTrivia, leadingTrivia.IndexOf(directiveTrivia) - 1);
        var hasLineBreak = triviaIndex >= 0 && leadingTrivia[triviaIndex].IsKind(SyntaxKind.EndOfLineTrivia);

        if (hasLineBreak)
        {
            triviaIndex = SkipWhitespaceBackward(leadingTrivia, triviaIndex - 1);
        }

        // A comment ends its line with a separate line break, except a single-line documentation comment, which carries
        // that line break in its own text
        if (triviaIndex < 0
            || SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia[triviaIndex]) == false
            || SyntaxTriviaUtilities.EndsWithLineBreak(leadingTrivia[triviaIndex]) == hasLineBreak)
        {
            return false;
        }

        do
        {
            triviaIndex = SkipWhitespaceBackward(leadingTrivia, triviaIndex - 1);
        }
        while (triviaIndex >= 0
               && SyntaxTriviaUtilities.EndsLine(leadingTrivia[triviaIndex]) == false);

        var leadingTriviaStart = leadingTrivia.FullSpan.Start;

        return triviaIndex >= 0
               || sourceText.Lines.GetLineFromPosition(leadingTriviaStart).Start == leadingTriviaStart;
    }

    /// <summary>
    /// Moves backward over whitespace trivia
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="triviaIndex">The index to start at</param>
    /// <returns>The index of the nearest trivia at or in front of <paramref name="triviaIndex"/> that is not whitespace, or a negative value</returns>
    private static int SkipWhitespaceBackward(SyntaxTriviaList triviaList, int triviaIndex)
    {
        while (triviaIndex >= 0
               && triviaList[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            triviaIndex--;
        }

        return triviaIndex;
    }

    /// <summary>
    /// Determines whether a line is removed or blank
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="removedLines">Lines removed so far</param>
    /// <param name="lineIndex">Zero-based line index</param>
    /// <returns><see langword="true"/> when the line is removed or blank</returns>
    private static bool IsBlankOrRemovedLine(SourceText sourceText, ISet<int> removedLines, int lineIndex)
    {
        return removedLines.Contains(lineIndex)
               || FormattingTextAnalysisUtilities.IsBlankLine(sourceText, lineIndex);
    }

    /// <summary>
    /// Determines whether a removed line lies in a run of blank and removed lines, and whether the removal doubles the given
    /// blank line of the run: the first blank line of the run stays, and a blank line that a removed line separates from an
    /// earlier blank line of the run is doubled by the removal
    /// </summary>
    /// <param name="removedLineIndices">Zero-based indices of the lines the caller removes</param>
    /// <param name="runStart">Zero-based index of the first line of the run</param>
    /// <param name="runEnd">Zero-based index of the last line of the run</param>
    /// <param name="lineIndex">Zero-based index of the blank line in the run</param>
    /// <param name="isDoubled">Whether a removed line separates the blank line from an earlier blank line of the run</param>
    /// <returns><see langword="true"/> when a removed line lies in the run</returns>
    private static bool TouchesRemoval(ISet<int> removedLineIndices, int runStart, int runEnd, int lineIndex, out bool isDoubled)
    {
        var touchesRemoval = false;
        var seenBlankLine = false;

        isDoubled = false;

        for (var runLine = runStart; runLine < lineIndex; runLine++)
        {
            if (removedLineIndices.Contains(runLine))
            {
                touchesRemoval = true;
                isDoubled |= seenBlankLine;
            }
            else
            {
                seenBlankLine = true;
            }
        }

        for (var runLine = lineIndex + 1; runLine <= runEnd && touchesRemoval == false; runLine++)
        {
            touchesRemoval = removedLineIndices.Contains(runLine);
        }

        return touchesRemoval;
    }

    /// <summary>
    /// Gets the position of the first character on the specified line that is not whitespace
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="lineIndex">Zero-based line index</param>
    /// <returns>The position behind the line's leading whitespace</returns>
    private static int GetContentStart(SourceText sourceText, int lineIndex)
    {
        var line = sourceText.Lines[lineIndex];

        return line.Start
               + FormattingTextAnalysisUtilities.GetLeadingWhitespace(FormattingTextAnalysisUtilities.GetLineText(sourceText, line)).Length;
    }

    /// <summary>
    /// Determines whether the first token on a line is of the given kind and starts the line
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="line">Line</param>
    /// <param name="kind">Kind of the token</param>
    /// <returns><see langword="true"/> if the first token on the line is of the given kind</returns>
    private static bool IsFirstTokenOfLine(SyntaxNode root, TextLine line, SyntaxKind kind)
    {
        var token = root.FindToken(line.Start);

        if (token.SpanStart < line.Start)
        {
            token = SyntaxTokenNavigationUtilities.GetNextToken(token);
        }

        return token.IsKind(kind)
               && token.SpanStart <= line.End
               && line.ToString().TrimStart().StartsWith(token.Text, System.StringComparison.Ordinal);
    }

    #endregion // Methods
}