using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Core;

/// <summary>
/// Immutable result of analysing a token gap or trivia range for line breaks and blank lines
/// </summary>
public readonly struct TokenGapAnalysis
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="hasLineBreak">Whether any line break was found</param>
    /// <param name="hasTerminalLineBreak">Whether a line break occurs after the last content in the range</param>
    /// <param name="blankLineCount">Number of blank lines found</param>
    private TokenGapAnalysis(bool hasLineBreak, bool hasTerminalLineBreak, int blankLineCount)
    {
        HasLineBreak = hasLineBreak;
        HasTerminalLineBreak = hasTerminalLineBreak;
        BlankLineCount = blankLineCount;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Whether the analysed gap contains at least one line break
    /// </summary>
    public bool HasLineBreak { get; }

    /// <summary>
    /// Whether the analysed range contains a line break after its last non-whitespace content. Unlike
    /// <see cref="HasLineBreak"/>, an embedded line break followed by more comment content does not satisfy this
    /// property
    /// </summary>
    public bool HasTerminalLineBreak { get; }

    /// <summary>
    /// Number of line breaks that must be inserted at the end of this range to create one blank line. A terminal
    /// line break already ends the content line, so only the blank-line terminator remains; otherwise both are
    /// required
    /// </summary>
    public int RequiredLineBreakCountForBlankLine => HasTerminalLineBreak ? 1 : 2;

    /// <summary>
    /// Number of blank lines found in the analysed gap
    /// </summary>
    public int BlankLineCount { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Analyses the full gap between two adjacent tokens
    /// </summary>
    /// <param name="previous">The token preceding the gap</param>
    /// <param name="next">The token following the gap</param>
    /// <returns>Analysis result for the gap</returns>
    public static TokenGapAnalysis Between(SyntaxToken previous, SyntaxToken next)
    {
        return Between(previous, next, next.LeadingTrivia.Count);
    }

    /// <summary>
    /// Analyses the gap between two adjacent tokens up to a leading-trivia prefix of the next token
    /// </summary>
    /// <param name="previous">The token preceding the gap</param>
    /// <param name="next">The token following the gap</param>
    /// <param name="leadingTriviaEndExclusive">Exclusive upper bound in the leading-trivia list of <paramref name="next"/></param>
    /// <returns>Analysis result for the gap</returns>
    public static TokenGapAnalysis Between(SyntaxToken previous, SyntaxToken next, int leadingTriviaEndExclusive)
    {
        var sawLineBreak = false;
        var lineHasContent = false;
        var blankLineCount = 0;

        AnalyzeTriviaList(previous.TrailingTrivia, 0, previous.TrailingTrivia.Count, ref sawLineBreak, ref lineHasContent, ref blankLineCount);
        AnalyzeTriviaList(next.LeadingTrivia, 0, leadingTriviaEndExclusive, ref sawLineBreak, ref lineHasContent, ref blankLineCount);

        return new TokenGapAnalysis(sawLineBreak, sawLineBreak && lineHasContent == false, blankLineCount);
    }

    /// <summary>
    /// Analyses an arbitrary subrange of a trivia list
    /// </summary>
    /// <param name="trivia">The trivia list to analyse</param>
    /// <param name="startIndex">Inclusive start index</param>
    /// <param name="endExclusive">Exclusive end index</param>
    /// <returns>Analysis result for the trivia range</returns>
    public static TokenGapAnalysis OfTriviaRange(SyntaxTriviaList trivia, int startIndex, int endExclusive)
    {
        var sawLineBreak = false;
        var lineHasContent = false;
        var blankLineCount = 0;

        AnalyzeTriviaList(trivia, startIndex, endExclusive, ref sawLineBreak, ref lineHasContent, ref blankLineCount);

        return new TokenGapAnalysis(sawLineBreak, sawLineBreak && lineHasContent == false, blankLineCount);
    }

    /// <summary>
    /// Determines whether the trivia at the specified index of a token's leading trivia starts its line, so that nothing but
    /// whitespace precedes it on that line. The preceding token is resolved from the token's own tree; use
    /// <see cref="StartsLineAtLeadingTriviaIndex(SyntaxToken, int, bool, SyntaxTriviaList)"/> for a token whose preceding
    /// token lies outside its tree
    /// </summary>
    /// <param name="token">The token whose leading trivia holds the trivia</param>
    /// <param name="leadingTriviaIndex">The index of the trivia in the leading trivia</param>
    /// <returns><see langword="true"/> if the trivia starts its line; otherwise, <see langword="false"/></returns>
    public static bool StartsLineAtLeadingTriviaIndex(SyntaxToken token, int leadingTriviaIndex)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        var hasPreviousToken = previousToken.IsKind(SyntaxKind.None) == false;

        return StartsLineAtLeadingTriviaIndex(token, leadingTriviaIndex, hasPreviousToken, hasPreviousToken ? previousToken.TrailingTrivia : default);
    }

    /// <summary>
    /// Determines whether the trivia at the specified index of a token's leading trivia starts its line, so that nothing but
    /// whitespace precedes it on that line. The gap in front of the trivia — the preceding token's trailing trivia and the
    /// leading trivia before the index — must end with a line break after its last content. Line breaks inside comment text
    /// do not count, so a trivia behind a multi-line comment that ends on its line does not start that line, whereas a
    /// single-line documentation comment or a directive in front of it ends the previous line. Without a preceding token
    /// the gap opens the file or a detached formatting root, so the trivia also starts its line when nothing but whitespace
    /// precedes it there
    /// </summary>
    /// <param name="token">The token whose leading trivia holds the trivia</param>
    /// <param name="leadingTriviaIndex">The index of the trivia in the leading trivia</param>
    /// <param name="hasPreviousToken">Whether a token precedes <paramref name="token"/></param>
    /// <param name="previousTokenTrailingTrivia">The trailing trivia of the preceding token; ignored when there is none</param>
    /// <returns><see langword="true"/> if the trivia starts its line; otherwise, <see langword="false"/></returns>
    public static bool StartsLineAtLeadingTriviaIndex(SyntaxToken token,
                                                      int leadingTriviaIndex,
                                                      bool hasPreviousToken,
                                                      SyntaxTriviaList previousTokenTrailingTrivia)
    {
        var precedingIndex = leadingTriviaIndex - 1;

        while (precedingIndex >= 0
               && token.LeadingTrivia[precedingIndex].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            precedingIndex--;
        }

        // Behind a line break the answer is known; reading the whole gap for every comment of a long run of comment lines
        // would take quadratic time
        if (precedingIndex >= 0
            && token.LeadingTrivia[precedingIndex].IsKind(SyntaxKind.EndOfLineTrivia))
        {
            return true;
        }

        var sawLineBreak = false;
        var lineHasContent = false;
        var blankLineCount = 0;

        if (hasPreviousToken)
        {
            AnalyzeTriviaList(previousTokenTrailingTrivia,
                              0,
                              previousTokenTrailingTrivia.Count,
                              ref sawLineBreak,
                              ref lineHasContent,
                              ref blankLineCount);
        }

        AnalyzeTriviaList(token.LeadingTrivia, 0, leadingTriviaIndex, ref sawLineBreak, ref lineHasContent, ref blankLineCount);

        if (hasPreviousToken == false
            && sawLineBreak == false)
        {
            return lineHasContent == false;
        }

        return sawLineBreak && lineHasContent == false;
    }

    /// <summary>
    /// Finds the line break that ends the line of an opening brace, and so the line directly below the brace. This is the one
    /// statement of the rule (SHARED-BLANK-010): the brace ends its line when nothing but whitespace and comments of any kind
    /// stands between it and the first line break outside the text of a delimited comment. A <c>///</c> comment ends with its
    /// line, so a further <c>///</c> line is a line of its own, although the parser may join both lines in one trivia. The
    /// analyzers and code fixes read the rule through
    /// <see cref="FormattingTextAnalysisUtilities.GetOpeningBraceLineEndIndices"/>, the formatter reads it from the trivia
    /// </summary>
    /// <param name="braceTrailingTrivia">The trailing trivia of the brace</param>
    /// <param name="nextTokenLeadingTrivia">The leading trivia of the token behind the brace</param>
    /// <param name="lineEnd">The trivia whose first line break ends the brace's line; it starts on the line that break ends</param>
    /// <param name="lineBelowStartIndex">
    /// The index in <paramref name="nextTokenLeadingTrivia"/> at which the line directly below the brace starts; <c>-1</c>
    /// when the brace does not end its line, or when that line is a further line of <paramref name="lineEnd"/>
    /// </param>
    /// <returns><see langword="true"/> if the brace ends its line; otherwise, <see langword="false"/></returns>
    public static bool TryFindOpeningBraceLineEnd(SyntaxTriviaList braceTrailingTrivia,
                                                  SyntaxTriviaList nextTokenLeadingTrivia,
                                                  out SyntaxTrivia lineEnd,
                                                  out int lineBelowStartIndex)
    {
        lineEnd = default;
        lineBelowStartIndex = -1;

        for (var gapIndex = 0; gapIndex < braceTrailingTrivia.Count + nextTokenLeadingTrivia.Count; gapIndex++)
        {
            var leadingIndex = gapIndex - braceTrailingTrivia.Count;
            var trivia = leadingIndex < 0
                             ? braceTrailingTrivia[gapIndex]
                             : nextTokenLeadingTrivia[leadingIndex];
            var isComment = SyntaxTriviaUtilities.IsCommentTrivia(trivia);

            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia)
                || (isComment && SyntaxTriviaUtilities.EndsWithLineBreak(trivia)))
            {
                var holdsFurtherLine = isComment
                                       && LineEndingUtilities.SplitLines(trivia.ToFullString()).Count > 2;

                lineEnd = trivia;
                lineBelowStartIndex = holdsFurtherLine ? -1 : Math.Max(leadingIndex + 1, 0);

                return true;
            }

            if (isComment == false
                && trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false)
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a run of blank lines has to keep a blank line, because a directive below it may not compile
    /// otherwise. This is the one statement of the rule (SHARED-BLANK-011): an ordinary delimited comment in a token's
    /// leading trivia ends the state in which the compiler accepts a directive, and the line break of a <c>///</c> comment
    /// behind it does not restore that state, because it belongs to the comment's text. Any directive, comment, or disabled
    /// text behind the run keeps the line; directly in front of the token, no directive can follow. The code fixes read the
    /// rule through <see cref="FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective"/>, the formatter reads it
    /// from the trivia
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia that holds the run</param>
    /// <param name="runStartIndex">The index at which the first line of the run starts</param>
    /// <param name="contentSearchStartIndex">
    /// The index from which the content behind the run is searched, over further whitespace and line breaks. It lies behind
    /// <paramref name="runStartIndex"/> when the caller removes trivia in between
    /// </param>
    /// <returns><see langword="true"/> if a blank line has to stay; otherwise, <see langword="false"/></returns>
    public static bool IsBlankLineRequiredForDirective(SyntaxTriviaList leadingTrivia, int runStartIndex, int contentSearchStartIndex)
    {
        if (runStartIndex <= 0
            || leadingTrivia[runStartIndex - 1].IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            return false;
        }

        var contentIndex = contentSearchStartIndex;

        while (contentIndex < leadingTrivia.Count
               && (leadingTrivia[contentIndex].IsKind(SyntaxKind.WhitespaceTrivia)
                   || leadingTrivia[contentIndex].IsKind(SyntaxKind.EndOfLineTrivia)))
        {
            contentIndex++;
        }

        if (contentIndex >= leadingTrivia.Count
            || (SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia[contentIndex]) == false
                && SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(leadingTrivia[contentIndex]) == false))
        {
            return false;
        }

        // Only a line break of its own restores the state, so the search for the ordinary comment passes documentation comments
        var commentIndex = runStartIndex - 2;

        while (commentIndex >= 0
               && (leadingTrivia[commentIndex].IsKind(SyntaxKind.WhitespaceTrivia)
                   || SyntaxTriviaUtilities.IsDocumentationCommentTrivia(leadingTrivia[commentIndex])))
        {
            commentIndex--;
        }

        return commentIndex >= 0
               && leadingTrivia[commentIndex].IsKind(SyntaxKind.MultiLineCommentTrivia);
    }

    /// <summary>
    /// Determines whether the specified list of trivia constitutes a blank line
    /// </summary>
    /// <param name="triviaLine">The trivia items that form a single logical line</param>
    /// <returns><see langword="true"/> if the line contains only whitespace and an end-of-line</returns>
    public static bool IsBlankLine(IReadOnlyList<SyntaxTrivia> triviaLine)
    {
        var hasEndOfLine = false;

        foreach (var triviaItem in triviaLine)
        {
            var kind = triviaItem.Kind();

            if (kind == SyntaxKind.EndOfLineTrivia)
            {
                hasEndOfLine = true;
            }
            else if (kind != SyntaxKind.WhitespaceTrivia)
            {
                return false;
            }
        }

        return hasEndOfLine;
    }

    /// <summary>
    /// Accumulates blank-line gap state over a trivia subrange
    /// </summary>
    /// <param name="triviaList">Trivia list to analyse</param>
    /// <param name="startIndex">Inclusive start index</param>
    /// <param name="endExclusive">Exclusive end index</param>
    /// <param name="sawLineBreak">Tracks whether a line break has already been encountered</param>
    /// <param name="lineHasContent">Tracks whether the current logical line contains non-whitespace trivia</param>
    /// <param name="blankLineCount">Accumulates the number of blank lines seen</param>
    private static void AnalyzeTriviaList(SyntaxTriviaList triviaList,
                                          int startIndex,
                                          int endExclusive,
                                          ref bool sawLineBreak,
                                          ref bool lineHasContent,
                                          ref int blankLineCount)
    {
        for (var triviaIndex = startIndex; triviaIndex < endExclusive; triviaIndex++)
        {
            var trivia = triviaList[triviaIndex];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                continue;
            }

            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                if (sawLineBreak && lineHasContent == false)
                {
                    blankLineCount++;
                }

                sawLineBreak = true;
                lineHasContent = false;

                continue;
            }

            lineHasContent = true;

            AnalyzeTriviaText(trivia.ToFullString(), ref sawLineBreak, ref lineHasContent, ref blankLineCount);
        }
    }

    /// <summary>
    /// Accumulates blank-line gap state over the text of a single trivia entry that may span multiple lines. Every C# line
    /// terminator counts (<see cref="LineEndingUtilities.GetLineTerminatorLength"/>), as in Roslyn's line table
    /// </summary>
    /// <param name="text">Full text of the trivia entry</param>
    /// <param name="sawLineBreak">Tracks whether a line break has already been encountered</param>
    /// <param name="lineHasContent">Tracks whether the current logical line contains non-whitespace trivia</param>
    /// <param name="blankLineCount">Accumulates the number of blank lines seen</param>
    private static void AnalyzeTriviaText(string text, ref bool sawLineBreak, ref bool lineHasContent, ref int blankLineCount)
    {
        var textIndex = 0;

        while (textIndex < text.Length)
        {
            var lineBreakLength = LineEndingUtilities.GetLineTerminatorLength(text, textIndex);

            if (lineBreakLength == 0)
            {
                textIndex++;

                continue;
            }

            if (sawLineBreak && lineHasContent == false)
            {
                blankLineCount++;
            }

            sawLineBreak = true;
            lineHasContent = textIndex + lineBreakLength < text.Length;
            textIndex += lineBreakLength;
        }
    }

    #endregion // Methods
}