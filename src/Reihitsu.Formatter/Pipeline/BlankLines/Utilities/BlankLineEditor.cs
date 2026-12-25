using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;

namespace Reihitsu.Formatter.Pipeline.BlankLines.Utilities;

/// <summary>
/// Shared collaborator for the blank-line subphases. Provides the blank-line gap queries and the
/// blank-line insertion edit that previously lived on the removed <c>BlankLineSubphaseRewriter</c> base type
/// </summary>
internal sealed class BlankLineEditor
{
    #region Fields

    /// <summary>
    /// Formatting context used to source the end-of-line sequence for inserted blank lines
    /// </summary>
    private readonly FormattingContext _context;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    public BlankLineEditor(FormattingContext context)
    {
        _context = context;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes the gap from the previous token to a leading-trivia prefix of the specified token
    /// </summary>
    /// <param name="token">The token whose leading-trivia prefix should be inspected</param>
    /// <param name="leadingTriviaEndExclusive">Exclusive upper bound in the leading-trivia list</param>
    /// <param name="previousToken">
    /// The facts about the token that precedes <paramref name="token"/>
    /// </param>
    /// <returns>The analysis of the trivia up to the specified leading-trivia index</returns>
    public static TokenGapAnalysis AnalyzeGapBeforeLeadingTriviaIndex(SyntaxToken token,
                                                                      int leadingTriviaEndExclusive,
                                                                      PrecedingTokenFacts previousToken)
    {
        var gap = SyntaxFactory.TriviaList(previousToken.TrailingTrivia.Concat(token.LeadingTrivia.Take(leadingTriviaEndExclusive)));

        return TokenGapAnalysis.OfTriviaRange(gap, 0, gap.Count);
    }

    /// <summary>
    /// Determines whether the region or end region directive whose line starts at the specified index of a trivia list is
    /// missing the blank line that must precede it. The decision is the Core rule
    /// <see cref="RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(bool, bool, bool)"/>, which RH5031's
    /// analyzer and code fix read from the source text; this method only reads its facts about the line directly above the
    /// directive from the trivia. Only that one line counts: a blank line further up the gap, such as above a header comment,
    /// does not satisfy the rule, and a conditional directive, a comment, or another directive on the line above does not
    /// exempt the directive
    /// </summary>
    /// <param name="trivia">The trivia list that holds the directive</param>
    /// <param name="lineStartIndex">The index in <paramref name="trivia"/> at which the directive's line starts, in front of its indentation</param>
    /// <param name="hasTokenBefore">Whether a token stands in front of <paramref name="trivia"/>; without one the list starts the file</param>
    /// <param name="tokenBeforeEndsLine">Whether the trivia of the token in front of <paramref name="trivia"/> ends that token's line</param>
    /// <param name="openBraceLineBelowStartIndex">
    /// The index in <paramref name="trivia"/> at which the line directly below the opening brace in front of the list starts
    /// (<see cref="TokenGapAnalysis.TryFindOpeningBraceLineEnd"/>); <c>-1</c> when no such line starts in the list
    /// </param>
    /// <returns><see langword="true"/> when a blank line must be inserted at <paramref name="lineStartIndex"/></returns>
    public static bool IsMissingRequiredBlankLineBeforeRegionDirective(SyntaxTriviaList trivia,
                                                                       int lineStartIndex,
                                                                       bool hasTokenBefore,
                                                                       bool tokenBeforeEndsLine,
                                                                       int openBraceLineBelowStartIndex)
    {
        if (lineStartIndex == openBraceLineBelowStartIndex)
        {
            return RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(true, false, true);
        }

        if (lineStartIndex == 0)
        {
            // The directive's line starts the list, so the line above is the line of the token in front of it
            return RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(hasTokenBefore, false, false);
        }

        if (trivia[lineStartIndex - 1].IsKind(SyntaxKind.EndOfLineTrivia) == false)
        {
            // A directive, a documentation comment, or disabled text carries the line break that ends the line above in its
            // own text, so that line holds it
            return RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(true, false, false);
        }

        var triviaIndex = lineStartIndex - 2;

        while (triviaIndex >= 0 && trivia[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            triviaIndex--;
        }

        if (triviaIndex >= 0)
        {
            return RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(true,
                                                                                      SyntaxTriviaUtilities.EndsLine(trivia[triviaIndex]),
                                                                                      false);
        }

        // The line above starts the list: it is blank when the list starts a line, and otherwise it continues the line of
        // the token in front of the list
        return RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(true, hasTokenBefore == false || tokenBeforeEndsLine, false);
    }

    /// <summary>
    /// Determines whether a blank line exists in the trivia list before the specified index
    /// </summary>
    /// <param name="trivia">The trivia list to search</param>
    /// <param name="endIndex">The exclusive upper bound index to search up to</param>
    /// <returns><see langword="true"/> if a blank line is found before the specified index</returns>
    /// <remarks>
    /// This intentionally does not route through <see cref="TokenGapAnalysis"/>. Region directive trivia carries
    /// its own trailing newline, so this method must treat it as resetting the line-start state, whereas
    /// <see cref="TokenGapAnalysis"/> treats directives as ordinary line content. Folding that quirk into the shared
    /// collaborator would change its behaviour for every other call site, so the two are deliberately kept distinct
    /// </remarks>
    public static bool HasBlankLineBeforeIndex(SyntaxTriviaList trivia, int endIndex)
    {
        var atLineStart = true;
        var sawLineBreak = false;

        for (var triviaIndex = 0; triviaIndex < endIndex; triviaIndex++)
        {
            var kind = trivia[triviaIndex].Kind();

            if (kind == SyntaxKind.EndOfLineTrivia)
            {
                if (sawLineBreak && atLineStart)
                {
                    return true;
                }

                sawLineBreak = true;
                atLineStart = true;
            }
            else if (kind == SyntaxKind.WhitespaceTrivia)
            {
                // Whitespace doesn't change line-start status
            }
            else if (SyntaxTriviaUtilities.IsRegionDirective(trivia[triviaIndex]))
            {
                // Structured directive trivia includes its own trailing newline,
                // so the next line effectively starts after it.
                atLineStart = true;
            }
            else
            {
                atLineStart = false;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the full gap before the specified token already contains a blank line. The formatting root's first
    /// token has no preceding token in its tree, so its gap starts at the start of the root's text
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if a blank line exists before the token; otherwise, <see langword="false"/></returns>
    public static bool HasBlankLineBeforeToken(SyntaxToken token)
    {
        return AnalyzeGapBeforeLeadingTriviaIndex(token,
                                                  token.LeadingTrivia.Count,
                                                  PrecedingTokenFacts.From(SyntaxTokenNavigationUtilities.GetPreviousToken(token))).BlankLineCount > 0;
    }

    /// <summary>
    /// Determines whether a comment in the gap in front of a token starts its line: a comment on its own line, or one glued
    /// to the token that starts the token's line. A comment that continues the line of the code in front of the gap, such
    /// as a documentation comment written behind a field (FMT-BLANK-012), does not
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="previousTokenEndsLine">Whether the trailing trivia of the last token of the code in front of the gap ends its line</param>
    /// <returns><see langword="true"/> if a comment of the gap starts its line</returns>
    public static bool HasCommentStartingItsLine(SyntaxTriviaList leadingTrivia, bool previousTokenEndsLine)
    {
        var lines = ReadGapLines(leadingTrivia, previousTokenEndsLine);

        for (var lineIndex = 1; lineIndex < lines.Count; lineIndex++)
        {
            var contentIndex = lines[lineIndex].LineStartIndex;

            while (contentIndex < leadingTrivia.Count
                   && leadingTrivia[contentIndex].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                contentIndex++;
            }

            if (contentIndex < leadingTrivia.Count
                && SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia[contentIndex]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Ensures a blank line exists before every active region or end region directive of the specified kind in the token's
    /// leading trivia that SHARED-BLANK-005 requires one for (<see cref="IsMissingRequiredBlankLineBeforeRegionDirective"/>).
    /// Directives inside a branch the compiler skipped are passed over
    /// </summary>
    /// <param name="token">The token whose leading trivia should be checked</param>
    /// <param name="directiveKind">Kind of the directive that requires a preceding blank line</param>
    /// <param name="previousToken">
    /// The facts about the token that precedes <paramref name="token"/> in the original, unmodified tree. Callers must
    /// resolve them before making any earlier trivia edit to <paramref name="token"/> in the same rewrite step and pass
    /// them through rather than letting them be re-derived from a possibly detached <paramref name="token"/>.
    /// </param>
    /// <returns>The token with a blank line inserted before each directive that lacks one, or the original if none does</returns>
    /// <remarks>
    /// The directives are visited from the last to the first, so an insertion never shifts the index of a directive still to
    /// be visited, and an insertion only adds a blank line above its own directive, so it never changes the line directly
    /// above another one
    /// </remarks>
    public SyntaxToken EnsureBlankLineBeforeRegionDirectives(SyntaxToken token, SyntaxKind directiveKind, PrecedingTokenFacts previousToken)
    {
        var trivia = token.LeadingTrivia;
        var isChanged = false;
        var openBraceLineBelowStartIndex = -1;

        if (previousToken.Kind == SyntaxKind.OpenBraceToken)
        {
            TokenGapAnalysis.TryFindOpeningBraceLineEnd(previousToken.TrailingTrivia, trivia, out _, out openBraceLineBelowStartIndex);
        }

        for (var directiveIndex = trivia.Count - 1; directiveIndex >= 0; directiveIndex--)
        {
            // A directive inside a branch the compiler skipped is surrounded by disabled text, so the inserted
            // line break merges into that text where the line above can never be read as blank again - the
            // next run would insert another one.
            if (trivia[directiveIndex].IsKind(directiveKind) == false
                || SyntaxTriviaUtilities.IsInactiveDirective(trivia[directiveIndex]))
            {
                continue;
            }

            var lineStartIndex = directiveIndex;

            while (lineStartIndex > 0 && trivia[lineStartIndex - 1].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                lineStartIndex--;
            }

            if (IsMissingRequiredBlankLineBeforeRegionDirective(trivia,
                                                                lineStartIndex,
                                                                previousToken.Exists,
                                                                previousToken.EndsLine,
                                                                openBraceLineBelowStartIndex))
            {
                trivia = trivia.Insert(lineStartIndex, SyntaxFactory.EndOfLine(_context.EndOfLine));
                isChanged = true;
            }
        }

        return isChanged
                   ? token.WithLeadingTrivia(trivia)
                   : token;
    }

    /// <summary>
    /// Ensures a blank line exists before the specified statement by inserting one if absent, exempting
    /// statements directly preceded by a preprocessor directive (FMT-BLANK-006). When the gap holds a directive that a
    /// comment separates from the statement, the blank line goes after the last directive (FMT-BLANK-016)
    /// </summary>
    /// <param name="statement">The statement to check and potentially modify</param>
    /// <returns>The statement with a blank line inserted before it, or the original if none is required or one already exists</returns>
    /// <remarks>
    /// No blank line is inserted when the statement is directly preceded by a preprocessor directive,
    /// mirroring the exemption the PrecededBy/FollowedBy analyzer bases apply. Callers whose
    /// rule has no such exemption, such as the "blank line after a closing brace" rule, must use
    /// <see cref="EnsureBlankLineAfterClosingBrace"/> instead
    /// </remarks>
    public StatementSyntax EnsureBlankLineBeforeStatement(StatementSyntax statement)
    {
        return EnsureBlankLineUnlessPrecededByDirective(statement);
    }

    /// <summary>
    /// Ensures a blank line exists before the first token of the specified switch section (FMT-BLANK-004), unless a
    /// preprocessor directive directly precedes the section (FMT-BLANK-006). When the gap holds a directive that a comment
    /// separates from the section, the blank line goes after the last directive (FMT-BLANK-016). The line-break phase,
    /// which runs before this phase, has already started the section's line (FMT-BREAK-033), so only the blank line is
    /// added
    /// </summary>
    /// <param name="section">The switch section</param>
    /// <returns>The section with a blank line inserted before it, or the original if none is required or one already exists</returns>
    public SwitchSectionSyntax EnsureBlankLineBeforeSection(SwitchSectionSyntax section)
    {
        return EnsureBlankLineUnlessPrecededByDirective(section);
    }

    /// <summary>
    /// Ensures a blank line exists between a closing brace and the specified statement, repositioning the
    /// insertion past any leading directive rather than exempting it
    /// </summary>
    /// <param name="statement">The statement to check and potentially modify</param>
    /// <returns>The statement with a blank line inserted before it, or the original if one already exists</returns>
    /// <remarks>
    /// RH5030 (blank line required after a closing brace) carries no directive exemption, unlike the
    /// PrecededBy/FollowedBy statement rules, so the blank line must still be inserted here — just after
    /// the directive instead of at leading-trivia index 0, which would otherwise land it inside the
    /// conditional region the directive opens or closes.
    /// </remarks>
    public StatementSyntax EnsureBlankLineAfterClosingBrace(StatementSyntax statement)
    {
        var firstToken = statement.GetFirstToken();

        if (HasBlankLineBeforeToken(firstToken))
        {
            return statement;
        }

        var insertIndex = SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives(firstToken.LeadingTrivia);

        return InsertBlankLineBeforeToken(statement, firstToken, insertIndex);
    }

    /// <summary>
    /// Ensures one blank line at every separation point of the gap in front of the specified token that holds none: the gap
    /// between two members (FMT-BLANK-021) and in front of a switch section behind a section that ends with a closing brace
    /// (FMT-BLANK-025). A whole conditional group in the gap is so separated from the code on both of its sides (FMT-BLANK-026)
    /// </summary>
    /// <param name="token">The first token of the code behind the gap</param>
    /// <param name="previousTokenEndsLine">Whether the trailing trivia of the last token of the code in front of the gap ends its line</param>
    /// <returns>The token with the blank lines inserted, or the original if every separation point holds one</returns>
    public SyntaxToken EnsureBlankLinesAtSeparationPoints(SyntaxToken token, bool previousTokenEndsLine)
    {
        var lines = ReadGapLines(token.LeadingTrivia, previousTokenEndsLine);

        return InsertBlankLinesAtSeparationPoints(token, lines, 1, lines.Count - 1);
    }

    /// <summary>
    /// Ensures one blank line at every separation point of the gap behind the head of a file-scoped namespace (FMT-BLANK-024)
    /// that holds none and has no <c>#if</c> of a whole conditional group above it, so such a group stays in one piece with
    /// the code behind it, and so does everything below the group (FMT-BLANK-026)
    /// </summary>
    /// <param name="token">The first token of the element behind the head</param>
    /// <param name="previousTokenEndsLine">Whether the trailing trivia of the head's semicolon ends its line</param>
    /// <returns>The token with the blank lines inserted, or the original if none is missing</returns>
    public SyntaxToken EnsureBlankLinesBehindNamespaceHead(SyntaxToken token, bool previousTokenEndsLine)
    {
        var lines = ReadGapLines(token.LeadingTrivia, previousTokenEndsLine);

        return InsertBlankLinesAtSeparationPoints(token, lines, 1, FindFirstWholeGroupLineIndex(token.LeadingTrivia, lines));
    }

    /// <summary>
    /// Ensures one blank line at every separation point of the gap behind the using block (FMT-BLANK-023) that holds none and
    /// has no <c>#endif</c> below it, so a conditional group at the end of the block stays in one piece with the block, and so
    /// does everything in front of the group (FMT-BLANK-026)
    /// </summary>
    /// <param name="token">The first token of the element behind the using block</param>
    /// <param name="previousTokenEndsLine">Whether the trailing trivia of the last using directive's semicolon ends its line</param>
    /// <returns>The token with the blank lines inserted, or the original if none is missing</returns>
    public SyntaxToken EnsureBlankLinesBehindUsingBlock(SyntaxToken token, bool previousTokenEndsLine)
    {
        var lines = ReadGapLines(token.LeadingTrivia, previousTokenEndsLine);

        return InsertBlankLinesAtSeparationPoints(token, lines, FindLastEndIfLineIndex(token.LeadingTrivia, lines) + 1, lines.Count - 1);
    }

    /// <summary>
    /// Determines whether a trivia is an active directive of the specified kind. A directive inside code the build does not
    /// compile is part of the disabled text around it (FMT-BLANK-026)
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <param name="directiveKind">The kind of the directive</param>
    /// <returns><see langword="true"/> if the trivia is such a directive</returns>
    private static bool IsActiveDirective(SyntaxTrivia trivia, SyntaxKind directiveKind)
    {
        return trivia.IsKind(directiveKind)
               && SyntaxTriviaUtilities.IsInactiveDirective(trivia) == false;
    }

    /// <summary>
    /// Determines whether a trivia is an active directive that is neither a conditional nor a region directive, such as
    /// <c>#pragma</c>, <c>#nullable</c>, <c>#line</c>, <c>#warning</c>, or <c>#error</c>: a restoring or a switching directive
    /// (FMT-BLANK-026)
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is such a directive</returns>
    private static bool IsNonConditionalDirective(SyntaxTrivia trivia)
    {
        return trivia.IsDirective
               && SyntaxTriviaUtilities.IsConditionalDirective(trivia) == false
               && SyntaxTriviaUtilities.IsRegionDirective(trivia) == false
               && SyntaxTriviaUtilities.IsInactiveDirective(trivia) == false;
    }

    /// <summary>
    /// Determines whether the words of a directive make it a restoring one (FMT-BLANK-026): <c>#pragma warning restore</c>,
    /// <c>#nullable restore</c>, or <c>#line default</c>, whatever stands behind these words. Every other directive that is
    /// neither a conditional nor a region directive is a switching one
    /// </summary>
    /// <param name="trivia">The directive</param>
    /// <returns><see langword="true"/> if the directive is a restoring one</returns>
    private static bool IsRestoringDirective(SyntaxTrivia trivia)
    {
        return trivia.GetStructure() switch
               {
                   PragmaWarningDirectiveTriviaSyntax pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.RestoreKeyword),
                   NullableDirectiveTriviaSyntax nullable => nullable.SettingToken.IsKind(SyntaxKind.RestoreKeyword),
                   LineDirectiveTriviaSyntax line => line.Line.IsKind(SyntaxKind.DefaultKeyword),
                   _ => false,
               };
    }

    /// <summary>
    /// Determines whether a line in front of the code behind a gap is a comment on its own line or an active <c>#if</c>. A
    /// switching directive, or a restoring one below a comment, directly above such a line ends what stands above it
    /// (FMT-BLANK-026)
    /// </summary>
    /// <param name="trivia">The line's first content trivia</param>
    /// <returns><see langword="true"/> if the line is a comment or an active <c>#if</c></returns>
    private static bool IsCommentOrIf(SyntaxTrivia trivia)
    {
        return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
               || IsActiveDirective(trivia, SyntaxKind.IfDirectiveTrivia);
    }

    /// <summary>
    /// Determines whether a line of a gap ends what stands above it (FMT-BLANK-026): the last line of the code in front, an
    /// active <c>#endif</c>, or a restoring directive that does not stand below a comment. A switching directive, and a
    /// restoring one below a comment, ends it only when a comment or an <c>#if</c> stands directly below
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="contentIndex">The index of the line's first content trivia; <c>-1</c> for the last line of the code in front</param>
    /// <param name="isBelowComment">Whether a comment on its own line stands above the line, with no active <c>#endif</c> between the two</param>
    /// <param name="isAboveCommentOrIf">Whether the line directly below is a comment on its own line or an active <c>#if</c></param>
    /// <returns><see langword="true"/> if the line ends what stands above it</returns>
    private static bool EndsWhatStandsAbove(SyntaxTriviaList leadingTrivia,
                                            int contentIndex,
                                            bool isBelowComment,
                                            bool isAboveCommentOrIf)
    {
        if (contentIndex < 0)
        {
            return true;
        }

        var trivia = leadingTrivia[contentIndex];

        if (IsNonConditionalDirective(trivia))
        {
            return isAboveCommentOrIf
                   || (isBelowComment == false && IsRestoringDirective(trivia));
        }

        return IsActiveDirective(trivia, SyntaxKind.EndIfDirectiveTrivia);
    }

    /// <summary>
    /// Reads the lines of the gap in front of a token, blank lines aside. The first line is the last line of the code in
    /// front, whose content lies in front of the list (content index <c>-1</c>), and the last one is the first line of the
    /// code behind, whose content is the token behind the list (content index <c>Count</c>); the comments on the token's line
    /// are glued to it and belong to that line
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="previousTokenEndsLine">Whether the trailing trivia of the last token of the code in front of the gap ends its line</param>
    /// <returns>
    /// The lines in source order, each with the leading-trivia index at which it starts, the index of its first content
    /// trivia, and the number of blank lines directly above it; empty when the code behind continues the
    /// line of the code in front, so no line break outside a comment separates them (SHARED-COMMENT-012)
    /// </returns>
    private static List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> ReadGapLines(SyntaxTriviaList leadingTrivia,
                                                                                                 bool previousTokenEndsLine)
    {
        var lines = new List<(int LineStartIndex, int ContentIndex, int BlankLineCount)>
                    {
                        (-1, -1, 0)
                    };
        var lineHasContent = previousTokenEndsLine == false;
        var lineStartIndex = 0;
        var blankLineCount = 0;

        for (var triviaIndex = 0; triviaIndex < leadingTrivia.Count; triviaIndex++)
        {
            var trivia = leadingTrivia[triviaIndex];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                continue;
            }

            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                blankLineCount += lineHasContent ? 0 : 1;
                lineHasContent = false;
                lineStartIndex = triviaIndex + 1;

                continue;
            }

            if (lineHasContent == false)
            {
                lines.Add((lineStartIndex, triviaIndex, blankLineCount));
                blankLineCount = 0;
                lineHasContent = true;
            }

            if (SyntaxTriviaUtilities.EndsWithLineBreak(trivia))
            {
                lineHasContent = false;
                lineStartIndex = triviaIndex + 1;
            }
        }

        if (lineHasContent == false)
        {
            lines.Add((lineStartIndex, leadingTrivia.Count, blankLineCount));

            return lines;
        }

        if (lines.Count == 1)
        {
            return [];
        }

        var lastLine = lines[lines.Count - 1];

        lines[lines.Count - 1] = (lastLine.LineStartIndex, leadingTrivia.Count, lastLine.BlankLineCount);

        return lines;
    }

    /// <summary>
    /// Finds the last active <c>#endif</c> of a gap
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="lines">The lines of the gap, see <see cref="ReadGapLines"/></param>
    /// <returns>The index of the <c>#endif</c>'s line; <c>0</c>, the last line of the code in front, when the gap holds none</returns>
    private static int FindLastEndIfLineIndex(SyntaxTriviaList leadingTrivia, List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> lines)
    {
        for (var lineIndex = lines.Count - 2; lineIndex > 0; lineIndex--)
        {
            if (IsActiveDirective(leadingTrivia[lines[lineIndex].ContentIndex], SyntaxKind.EndIfDirectiveTrivia))
            {
                return lineIndex;
            }
        }

        return 0;
    }

    /// <summary>
    /// Finds the first conditional group of a gap whose <c>#if</c> and <c>#endif</c> both stand in the gap (FMT-BLANK-026).
    /// An <c>#endif</c> whose <c>#if</c> stands in front of the gap, and an <c>#if</c> that stays open in it, form none
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="lines">The lines of the gap, see <see cref="ReadGapLines"/></param>
    /// <returns>The index of the line of the group's <c>#if</c>; the index of the last line, the first one of the code behind, when the gap holds no such group</returns>
    private static int FindFirstWholeGroupLineIndex(SyntaxTriviaList leadingTrivia,
                                                    List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> lines)
    {
        var firstLineIndex = lines.Count - 1;
        var openIfLineIndexes = new Stack<int>();

        for (var lineIndex = 1; lineIndex < lines.Count - 1; lineIndex++)
        {
            var trivia = leadingTrivia[lines[lineIndex].ContentIndex];

            if (IsActiveDirective(trivia, SyntaxKind.IfDirectiveTrivia))
            {
                openIfLineIndexes.Push(lineIndex);
            }
            else if (IsActiveDirective(trivia, SyntaxKind.EndIfDirectiveTrivia)
                     && openIfLineIndexes.Count > 0)
            {
                firstLineIndex = Math.Min(firstLineIndex, openIfLineIndexes.Pop());
            }
        }

        return firstLineIndex;
    }

    /// <summary>
    /// Finds the separation points of a gap that hold no blank line (FMT-BLANK-026). The gap is read line by line from the
    /// code in front of it to the code behind it, blank lines aside (<see cref="ReadGapLines"/>). A separation point lies
    /// between a line that ends what stands above it (<see cref="EndsWhatStandsAbove"/>) and a line directly below it that
    /// starts what stands below it: a comment on its own line, an active <c>#if</c>, a switching directive, or the first line
    /// of the code behind. Whether a comment stands above a line is carried along, so the cost stays linear
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="lines">The lines of the gap</param>
    /// <returns>The indexes of the lines directly below such a separation point, in source order</returns>
    private static List<int> FindLinesMissingBlankLine(SyntaxTriviaList leadingTrivia,
                                                       List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> lines)
    {
        var lineIndexes = new List<int>();
        var isBelowComment = false;

        for (var lineIndex = 1; lineIndex < lines.Count; lineIndex++)
        {
            var (_, contentIndex, blankLineCount) = lines[lineIndex];
            var isCode = contentIndex == leadingTrivia.Count;
            var isCommentOrIf = isCode == false && IsCommentOrIf(leadingTrivia[contentIndex]);
            var startsWhatStandsBelow = isCode
                                        || isCommentOrIf
                                        || (IsNonConditionalDirective(leadingTrivia[contentIndex])
                                            && IsRestoringDirective(leadingTrivia[contentIndex]) == false);

            if (blankLineCount == 0
                && startsWhatStandsBelow
                && EndsWhatStandsAbove(leadingTrivia, lines[lineIndex - 1].ContentIndex, isBelowComment, isCommentOrIf))
            {
                lineIndexes.Add(lineIndex);
            }

            if (isCode == false)
            {
                isBelowComment = SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia[contentIndex])
                                 || (isBelowComment && IsActiveDirective(leadingTrivia[contentIndex], SyntaxKind.EndIfDirectiveTrivia) == false);
            }
        }

        return lineIndexes;
    }

    /// <summary>
    /// Combines the trailing trivia of the token preceding the specified token with its own leading trivia
    /// </summary>
    /// <param name="token">The token whose preceding trivia gap should be combined</param>
    /// <returns>The combined trivia sequence, in source order</returns>
    private static IEnumerable<SyntaxTrivia> CombinedLeadingTrivia(SyntaxToken token)
    {
        return PrecedingTokenFacts.From(SyntaxTokenNavigationUtilities.GetPreviousToken(token)).TrailingTrivia.Concat(token.LeadingTrivia);
    }

    /// <summary>
    /// Ensures a blank line exists before the first token of the specified statement or switch section. No blank line is
    /// inserted when the gap already holds one or when the last trivia in front of the token, apart from whitespace and
    /// line breaks, is a directive — a whole conditional group ends with its <c>#endif</c> and so counts (FMT-BLANK-006).
    /// Otherwise the blank line is inserted after the last directive of the token's leading trivia, in front of the
    /// comments between that directive and the token, and never directly in front of a directive (FMT-BLANK-016)
    /// </summary>
    /// <typeparam name="TNode">The statement or switch section type</typeparam>
    /// <param name="node">The statement or switch section</param>
    /// <returns>The node with a blank line inserted before it, or the original if none is required or one already exists</returns>
    private TNode EnsureBlankLineUnlessPrecededByDirective<TNode>(TNode node)
        where TNode : SyntaxNode
    {
        var firstToken = node.GetFirstToken();

        if (HasBlankLineBeforeToken(firstToken)
            || SyntaxTriviaUtilities.IsPrecededByDirective(CombinedLeadingTrivia(firstToken)))
        {
            return node;
        }

        var insertIndex = SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives(firstToken.LeadingTrivia);

        return InsertBlankLineBeforeToken(node, firstToken, insertIndex);
    }

    /// <summary>
    /// Inserts one blank line at every separation point of a gap that holds none and whose line below lies in the specified
    /// range, directly in front of that line
    /// </summary>
    /// <param name="token">The first token of the code behind the gap</param>
    /// <param name="lines">The lines of the gap, see <see cref="ReadGapLines"/></param>
    /// <param name="firstLineIndex">The index of the first line in front of which a blank line may be inserted</param>
    /// <param name="lastLineIndex">The index of the last line in front of which a blank line may be inserted</param>
    /// <returns>The token with the blank lines inserted, or the original if none is missing</returns>
    private SyntaxToken InsertBlankLinesAtSeparationPoints(SyntaxToken token,
                                                           List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> lines,
                                                           int firstLineIndex,
                                                           int lastLineIndex)
    {
        var trivia = token.LeadingTrivia;
        var newTrivia = new List<SyntaxTrivia>(trivia.Count);
        var copiedCount = 0;

        // One forward pass that copies every trivia once, so the cost stays linear in the size of the gap
        foreach (var lineIndex in FindLinesMissingBlankLine(trivia, lines))
        {
            if (lineIndex < firstLineIndex
                || lineIndex > lastLineIndex)
            {
                continue;
            }

            for (; copiedCount < lines[lineIndex].LineStartIndex; copiedCount++)
            {
                newTrivia.Add(trivia[copiedCount]);
            }

            newTrivia.Add(SyntaxFactory.EndOfLine(_context.EndOfLine));
        }

        if (newTrivia.Count == 0)
        {
            return token;
        }

        for (; copiedCount < trivia.Count; copiedCount++)
        {
            newTrivia.Add(trivia[copiedCount]);
        }

        return token.WithLeadingTrivia(newTrivia);
    }

    /// <summary>
    /// Inserts a blank line into the leading trivia of the specified token at the given index. When the gap in front of the
    /// index does not end its line — the token stands on the line of the preceding token, or behind the last line of a
    /// multi-line comment there — the line break that ends that line is inserted together with the blank line
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the token</typeparam>
    /// <param name="node">The node whose token should be replaced</param>
    /// <param name="token">The token to insert the blank line before</param>
    /// <param name="insertIndex">The leading-trivia index at which to insert the blank line</param>
    /// <returns>The node with the token replaced by a copy carrying the inserted blank line</returns>
    private TNode InsertBlankLineBeforeToken<TNode>(TNode node, SyntaxToken token, int insertIndex)
        where TNode : SyntaxNode
    {
        var eol = SyntaxFactory.EndOfLine(_context.EndOfLine);
        var previousToken = PrecedingTokenFacts.From(SyntaxTokenNavigationUtilities.GetPreviousToken(token));
        var lineBreakCount = previousToken.Exists
                                 ? AnalyzeGapBeforeLeadingTriviaIndex(token,
                                                                      token.LeadingTrivia.Count,
                                                                      previousToken).RequiredLineBreakCountForBlankLine
                                 : 1;
        var newLeading = token.LeadingTrivia;

        for (var lineBreakIndex = 0; lineBreakIndex < lineBreakCount; lineBreakIndex++)
        {
            newLeading = newLeading.Insert(insertIndex, eol);
        }

        var newToken = token.WithLeadingTrivia(newLeading);

        return node.ReplaceToken(token, newToken);
    }

    #endregion // Methods
}