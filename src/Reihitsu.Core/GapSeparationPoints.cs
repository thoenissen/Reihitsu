using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one owner of where the blank lines of a gap go that holds a comment or a preprocessor directive: in front of a member,
/// a header element, or a switch section (FMT-BLANK-026). The formatter inserts the blank lines at the places this type
/// names, and the rules for the blank line behind a header element (SHARED-HEADER-001) and their code fixes read the same
/// places, so formatted code is never reported. The gap is read line by line, from the last line of the code in front of it to
/// the first line of the code behind it, blank lines aside. A gap that holds text the parser skips is left as written, so
/// none of its places is named
/// </summary>
public sealed class GapSeparationPoints
{
    #region Fields

    /// <summary>
    /// The leading trivia of the first token of the code behind the gap
    /// </summary>
    private readonly SyntaxTriviaList _leadingTrivia;

    /// <summary>
    /// Whether the gap holds text the parser skips
    /// </summary>
    private readonly bool _holdsSkippedText;

    /// <summary>
    /// The lines in source order, each with the leading-trivia index at which it starts, the index of its first content
    /// trivia, and the number of blank lines directly above it. The first line is the last line of the code in front, whose
    /// content lies in front of the list (content index <c>-1</c>), and the last one is the first line of the code behind,
    /// whose content is the token behind the list (content index <c>Count</c>); the comments on the token's line are glued to
    /// it and belong to that line. The list is empty when the code behind continues the line of the code in front
    /// </summary>
    private readonly List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> _lines;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="trailingTrivia">The trailing trivia of the last token of the code in front of the gap</param>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="startIndex">
    /// The index of the first leading trivia that does not belong to the last line of the code in front of the gap, or <c>0</c>
    /// </param>
    public GapSeparationPoints(SyntaxTriviaList trailingTrivia, SyntaxTriviaList leadingTrivia, int startIndex)
    {
        var startsLine = startIndex > 0
                             ? SyntaxTriviaUtilities.EndsLine(leadingTrivia[startIndex - 1])
                             : trailingTrivia.Any(SyntaxTriviaUtilities.EndsLine);

        _leadingTrivia = leadingTrivia;
        _holdsSkippedText = HoldsSkippedText(trailingTrivia, leadingTrivia);
        _lines = ReadLines(leadingTrivia, startIndex, startsLine);
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Whether a line break outside a delimited comment separates the code behind the gap from the code in front of it
    /// </summary>
    public bool HasLineBreak => _lines.Count > 0;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Determines whether a gap holds text the parser skips (FMT-BLANK-026), on either of its sides. The words behind a
    /// directive and a malformed reference inside a documentation comment belong to the directive or the comment, and do not count
    /// </summary>
    /// <param name="trailingTrivia">The trailing trivia of the last token of the code in front of the gap</param>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <returns><see langword="true"/> if the gap holds such text</returns>
    public static bool HoldsSkippedText(SyntaxTriviaList trailingTrivia, SyntaxTriviaList leadingTrivia)
    {
        return trailingTrivia.Any(SyntaxKind.SkippedTokensTrivia)
               || leadingTrivia.Any(SyntaxKind.SkippedTokensTrivia);
    }

    /// <summary>
    /// Determines whether a comment of the gap starts its line: a comment on its own line, or one glued to the token that
    /// starts the token's line. A comment that continues the line of the code in front of the gap, such as a documentation
    /// comment written behind a field (FMT-BLANK-012), does not
    /// </summary>
    /// <returns><see langword="true"/> if a comment of the gap starts its line</returns>
    public bool HasCommentStartingItsLine()
    {
        for (var lineIndex = 1; lineIndex < _lines.Count; lineIndex++)
        {
            var contentIndex = _lines[lineIndex].LineStartIndex;

            while (contentIndex < _leadingTrivia.Count
                   && _leadingTrivia[contentIndex].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                contentIndex++;
            }

            if (contentIndex < _leadingTrivia.Count
                && SyntaxTriviaUtilities.IsCommentTrivia(_leadingTrivia[contentIndex]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Finds every separation point of the gap that holds no blank line, for the gap between two members (FMT-BLANK-021) and in
    /// front of a switch section (FMT-BLANK-025). A whole conditional group is so separated from the code on both of its sides.
    /// A gap with text the parser skips has none
    /// </summary>
    /// <returns>The leading-trivia indexes in front of which a blank line is missing, each the start of a line, in source order</returns>
    public IReadOnlyList<int> FindMissingBlankLines()
    {
        return FindMissingBlankLines(0, _lines.Count - 1, false);
    }

    /// <summary>
    /// Finds the places of the gap behind a header element at which its blank lines are missing. These are the separation points
    /// that do not cut a conditional group off from the code it belongs to: behind a block of the header, those with no
    /// <c>#endif</c> below them (FMT-BLANK-023, FMT-BLANK-027, FMT-BLANK-028); behind the head of a file-scoped namespace, those with
    /// no <c>#if</c> of a whole group above them (FMT-BLANK-024). A comment on its own line directly below the element
    /// (FMT-BLANK-011) and a region directive directly below a line that ends what stands above it (FMT-BLANK-013) are places as well.
    /// A gap with text the parser skips has none
    /// </summary>
    /// <param name="isBehindNamespaceHead">Whether the element is the head of a file-scoped namespace, not a block of the header</param>
    /// <returns>The leading-trivia indexes in front of which a blank line is missing, each the start of a line, in source order</returns>
    public IReadOnlyList<int> FindMissingBlankLinesBehindHeaderElement(bool isBehindNamespaceHead)
    {
        return isBehindNamespaceHead
                   ? FindMissingBlankLines(0, FindFirstWholeGroupLineIndex(), true)
                   : FindMissingBlankLines(FindLastEndIfLineIndex(), _lines.Count - 1, true);
    }

    /// <summary>
    /// Reads the lines of the gap, see <see cref="_lines"/>
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the first token of the code behind the gap</param>
    /// <param name="startIndex">The index of the first trivia to read</param>
    /// <param name="startsLine">Whether that trivia starts a line</param>
    /// <returns>The lines</returns>
    private static List<(int LineStartIndex, int ContentIndex, int BlankLineCount)> ReadLines(SyntaxTriviaList leadingTrivia,
                                                                                              int startIndex,
                                                                                              bool startsLine)
    {
        var lines = new List<(int LineStartIndex, int ContentIndex, int BlankLineCount)>
                    {
                        (-1, -1, 0)
                    };
        var lineHasContent = startsLine == false;
        var lineStartIndex = startIndex;
        var blankLineCount = 0;

        for (var triviaIndex = startIndex; triviaIndex < leadingTrivia.Count; triviaIndex++)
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
    /// Finds the last active <c>#endif</c> of the gap
    /// </summary>
    /// <returns>The index of the <c>#endif</c>'s line; <c>0</c>, the last line of the code in front, when the gap holds none</returns>
    private int FindLastEndIfLineIndex()
    {
        for (var lineIndex = _lines.Count - 2; lineIndex > 0; lineIndex--)
        {
            if (IsActiveDirective(_leadingTrivia[_lines[lineIndex].ContentIndex], SyntaxKind.EndIfDirectiveTrivia))
            {
                return lineIndex;
            }
        }

        return 0;
    }

    /// <summary>
    /// Finds the first conditional group of the gap whose <c>#if</c> and <c>#endif</c> both stand in the gap (FMT-BLANK-026).
    /// An <c>#endif</c> whose <c>#if</c> stands in front of the gap, and an <c>#if</c> that stays open in it, form none
    /// </summary>
    /// <returns>The index of the line of the group's <c>#if</c>; the index of the last line, the first one of the code behind, when the gap holds no such group</returns>
    private int FindFirstWholeGroupLineIndex()
    {
        var firstLineIndex = _lines.Count - 1;
        var openIfLineIndexes = new Stack<int>();

        for (var lineIndex = 1; lineIndex < _lines.Count - 1; lineIndex++)
        {
            var trivia = _leadingTrivia[_lines[lineIndex].ContentIndex];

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
    /// Determines whether a line of the gap ends what stands above it (FMT-BLANK-026): the last line of the code in front, an
    /// active <c>#endif</c>, or a restoring directive that does not stand below a comment. A switching directive, and a
    /// restoring one below a comment, ends it only when a comment or an <c>#if</c> stands directly below
    /// </summary>
    /// <param name="contentIndex">The index of the line's first content trivia; <c>-1</c> for the last line of the code in front</param>
    /// <param name="isBelowComment">Whether a comment on its own line stands above the line, with no active <c>#endif</c> between the two</param>
    /// <param name="isAboveCommentOrIf">Whether the line directly below is a comment on its own line or an active <c>#if</c></param>
    /// <returns><see langword="true"/> if the line ends what stands above it</returns>
    private bool EndsWhatStandsAbove(int contentIndex, bool isBelowComment, bool isAboveCommentOrIf)
    {
        if (contentIndex < 0)
        {
            return true;
        }

        var trivia = _leadingTrivia[contentIndex];

        if (IsNonConditionalDirective(trivia))
        {
            return isAboveCommentOrIf
                   || (isBelowComment == false && IsRestoringDirective(trivia));
        }

        return IsActiveDirective(trivia, SyntaxKind.EndIfDirectiveTrivia);
    }

    /// <summary>
    /// Determines whether a line of the gap starts what stands below it (FMT-BLANK-026): a comment on its own line, an active
    /// <c>#if</c>, a switching directive, or the first line of the code behind
    /// </summary>
    /// <param name="contentIndex">The index of the line's first content trivia; <c>Count</c> for the first line of the code behind</param>
    /// <returns><see langword="true"/> if the line starts what stands below it</returns>
    private bool StartsWhatStandsBelow(int contentIndex)
    {
        return contentIndex == _leadingTrivia.Count
               || IsCommentOrIf(_leadingTrivia[contentIndex])
               || (IsNonConditionalDirective(_leadingTrivia[contentIndex])
                   && IsRestoringDirective(_leadingTrivia[contentIndex]) == false);
    }

    /// <summary>
    /// Determines whether a line gets a blank line above it behind a header element wherever a line that ends what stands above
    /// it stands directly above, also in front of a conditional group that stays with the element: a comment on its own line
    /// directly below the element (FMT-BLANK-011), or an active region directive (FMT-BLANK-013)
    /// </summary>
    /// <param name="lineIndex">The index of the line</param>
    /// <returns><see langword="true"/> if the line is such a comment or region directive</returns>
    private bool IsCommentBelowElementOrRegionDirective(int lineIndex)
    {
        var contentIndex = _lines[lineIndex].ContentIndex;

        if (contentIndex == _leadingTrivia.Count)
        {
            return false;
        }

        var trivia = _leadingTrivia[contentIndex];

        return (lineIndex == 1 && SyntaxTriviaUtilities.IsCommentTrivia(trivia))
               || (SyntaxTriviaUtilities.IsRegionDirective(trivia) && SyntaxTriviaUtilities.IsInactiveDirective(trivia) == false);
    }

    /// <summary>
    /// Finds the separation points that hold no blank line. A separation point lies between a line that ends what stands above
    /// it (<see cref="EndsWhatStandsAbove"/>) and a line directly below it that starts what stands below it
    /// (<see cref="StartsWhatStandsBelow"/>). Whether a comment stands above a line is carried along, so the cost stays linear.
    /// Text the parser skips anywhere in the gap leaves the whole gap as written
    /// </summary>
    /// <param name="firstLineIndex">The index of the first line below which a separation point counts</param>
    /// <param name="lastLineIndex">The index of the last line in front of which a blank line is asked for</param>
    /// <param name="isBehindHeaderElement">
    /// Whether the lines <see cref="IsCommentBelowElementOrRegionDirective"/> names count as well, also in front of <paramref name="firstLineIndex"/>
    /// </param>
    /// <returns>The leading-trivia indexes at which the lines directly below these points start, in source order</returns>
    private List<int> FindMissingBlankLines(int firstLineIndex, int lastLineIndex, bool isBehindHeaderElement)
    {
        var lineStartIndexes = new List<int>();

        if (_holdsSkippedText)
        {
            return lineStartIndexes;
        }

        var isBelowComment = false;

        for (var lineIndex = 1; lineIndex <= lastLineIndex; lineIndex++)
        {
            var (lineStartIndex, contentIndex, blankLineCount) = _lines[lineIndex];
            var isCode = contentIndex == _leadingTrivia.Count;
            var isPlace = (lineIndex > firstLineIndex && StartsWhatStandsBelow(contentIndex))
                          || (isBehindHeaderElement && IsCommentBelowElementOrRegionDirective(lineIndex));

            if (blankLineCount == 0
                && isPlace
                && EndsWhatStandsAbove(_lines[lineIndex - 1].ContentIndex,
                                       isBelowComment,
                                       isCode == false && IsCommentOrIf(_leadingTrivia[contentIndex])))
            {
                lineStartIndexes.Add(lineStartIndex);
            }

            if (isCode == false)
            {
                isBelowComment = SyntaxTriviaUtilities.IsCommentTrivia(_leadingTrivia[contentIndex])
                                 || (isBelowComment && IsActiveDirective(_leadingTrivia[contentIndex], SyntaxKind.EndIfDirectiveTrivia) == false);
            }
        }

        return lineStartIndexes;
    }

    #endregion // Methods
}