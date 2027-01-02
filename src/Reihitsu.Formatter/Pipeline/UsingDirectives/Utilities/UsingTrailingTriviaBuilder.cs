using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.UsingDirectives.Utilities;

/// <summary>
/// The trailing-trivia reconstruction half of the using-directive ordering phase. Reordering carries
/// each directive's original trailing trivia along with its node, but that trivia was authored for the
/// directive's old neighbor. It only becomes wrong when the old neighbor relationship it encodes cannot
/// safely carry over: a directive that ends up with a successor must not share its line with it. When
/// <see cref="RequiresSeparatingLineBreak"/> finds that the trailing trivia does not already separate the
/// two, the whitespace run at the end of the trailing trivia is replaced by exactly one line break, so a
/// block comment stays on the directive's line and no trailing whitespace is left behind; otherwise the
/// trailing trivia is left untouched. A directive that ends up last needs none of that — nothing follows
/// it within the block — except that an unterminated single-line comment it already carries, or a comment that spans several
/// lines when code follows the block, must still be closed before the block's own original closing shape
/// (whitespace and/or a line break, transplanted rather than reduced to a single flag) is appended after it
/// </summary>
internal static class UsingTrailingTriviaBuilder
{
    #region Methods

    /// <summary>
    /// Creates the trailing trivia for a reordered directive
    /// </summary>
    /// <param name="current">Current using directive</param>
    /// <param name="isLast"><see langword="true"/> if the directive is the last in the reordered block</param>
    /// <param name="requiresSeparatingLineBreak">
    /// <see langword="true"/> if the directive is not the last one and must gain a line break before its
    /// successor, as decided by <see cref="RequiresSeparatingLineBreak"/>
    /// </param>
    /// <param name="originalBlockEnd">
    /// The layout trivia (whitespace and end-of-line) that trailed the original, pre-reorder block, and whether code
    /// follows the block on the line of its last directive
    /// </param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <returns>The trailing trivia to apply</returns>
    public static SyntaxTriviaList CreateTrailingTrivia(UsingDirectiveSyntax current,
                                                        bool isLast,
                                                        bool requiresSeparatingLineBreak,
                                                        (SyntaxTriviaList TerminalTrivia, bool IsFollowedByCode) originalBlockEnd,
                                                        string endOfLine)
    {
        var trailingTrivia = current.GetTrailingTrivia();

        if (isLast)
        {
            var contentPrefix = StripTrailingLayoutTrivia(trailingTrivia);

            // Code behind the closing line of a comment that spans several lines is a shape the formatter refuses (FMT-UNSUP-005)
            if ((EndsInUnterminatedSingleLineComment(contentPrefix) && ContainsLineBreak(originalBlockEnd.TerminalTrivia) == false)
                || (originalBlockEnd.IsFollowedByCode && SyntaxTriviaUtilities.EndsOnClosingLineOfComment(contentPrefix)))
            {
                return contentPrefix.Add(SyntaxFactory.EndOfLine(endOfLine)).AddRange(originalBlockEnd.TerminalTrivia);
            }

            return contentPrefix.AddRange(originalBlockEnd.TerminalTrivia);
        }

        return requiresSeparatingLineBreak
                   ? StripTrailingLayoutTrivia(trailingTrivia).Add(SyntaxFactory.EndOfLine(endOfLine))
                   : trailingTrivia;
    }

    /// <summary>
    /// Removes comments that leave the line of their directive. The whitespace in front of such a comment goes with it: only the
    /// whitespace behind it stays, or one space where none stood there (FMT-USING-006)
    /// </summary>
    /// <param name="trailingTrivia">Trailing trivia of the directive</param>
    /// <param name="comments">The comments to remove</param>
    /// <returns>The trailing trivia without the comments</returns>
    public static SyntaxTriviaList RemoveComments(SyntaxTriviaList trailingTrivia, IReadOnlyCollection<SyntaxTrivia> comments)
    {
        var result = SyntaxFactory.TriviaList();

        foreach (var trivia in trailingTrivia)
        {
            var isRemoved = comments.Contains(trivia);
            var isBehindWhitespace = result.Count > 0 && result[result.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia);

            if (isBehindWhitespace && (isRemoved || trivia.IsKind(SyntaxKind.WhitespaceTrivia)))
            {
                result = result.RemoveAt(result.Count - 1);
            }

            if (isRemoved == false)
            {
                result = result.Add(trivia);
            }
            else if (isBehindWhitespace)
            {
                result = result.Add(SyntaxFactory.Space);
            }
        }

        return result;
    }

    /// <summary>
    /// Extracts the trailing run of whitespace and end-of-line trivia from a trivia list — the layout
    /// shape that trailed whatever content, if any, came before it
    /// </summary>
    /// <param name="trivia">Trivia list to inspect</param>
    /// <returns>The trailing layout trivia</returns>
    public static SyntaxTriviaList GetTrailingLayoutTrivia(SyntaxTriviaList trivia)
    {
        return SyntaxFactory.TriviaList(trivia.Skip(FindTrailingLayoutSplitIndex(trivia)));
    }

    /// <summary>
    /// Removes the trailing run of whitespace and end-of-line trivia from a trivia list, keeping any
    /// content — such as a comment — that precedes it
    /// </summary>
    /// <param name="trivia">Trivia list to strip</param>
    /// <returns>The trivia list without its trailing layout trivia</returns>
    public static SyntaxTriviaList StripTrailingLayoutTrivia(SyntaxTriviaList trivia)
    {
        return SyntaxFactory.TriviaList(trivia.Take(FindTrailingLayoutSplitIndex(trivia)));
    }

    /// <summary>
    /// Determines whether a directive must gain a line break before its successor in the rebuilt block.
    /// That is the case when its trailing trivia ends in an unterminated single-line comment, which would
    /// otherwise swallow whatever follows it, and when its trailing trivia contains no end-of-line trivia
    /// while the successor would otherwise not start a line of its own. A successor that starts a new group
    /// always needs the line break, because its blank-line separator only forms a blank line after trailing
    /// trivia that ends in an end-of-line trivia. So does a successor whose first comment got a line of its own
    /// from the rebuild (<see cref="UsingLeadingTriviaBuilder.InsertDocumentationLines"/>), which its leading trivia
    /// shows by a line break in front of that comment: in the source, that line break ends the directive's
    /// trailing trivia. For any other successor of the same group that directly followed the directive in the
    /// source, a line break inside a comment in the gap between them already places it on a later line — the
    /// same rule the analyzer applies. When the rebuild made the two neighbors, no line break inside a comment
    /// counts, because the successor would be put behind the comment's closing line (FMT-USING-005, FMT-UNSUP-005)
    /// </summary>
    /// <param name="trailingTrivia">Trailing trivia of the directive</param>
    /// <param name="successorLeadingTrivia">Leading trivia of the directive that follows it</param>
    /// <param name="successorStartsNewGroup"><see langword="true"/> if the successor starts a new group</param>
    /// <param name="wereSourceNeighbors"><see langword="true"/> if the successor directly followed the directive in the source</param>
    /// <returns><see langword="true"/> if a line break must be added; otherwise, <see langword="false"/></returns>
    public static bool RequiresSeparatingLineBreak(SyntaxTriviaList trailingTrivia,
                                                   SyntaxTriviaList successorLeadingTrivia,
                                                   bool successorStartsNewGroup,
                                                   bool wereSourceNeighbors)
    {
        if (EndsInUnterminatedSingleLineComment(trailingTrivia))
        {
            return true;
        }

        if (ContainsLineBreak(trailingTrivia))
        {
            return false;
        }

        if (successorStartsNewGroup
            || UsingLeadingTriviaBuilder.HasLineBreakBeforeSignificantTrivia(successorLeadingTrivia))
        {
            return true;
        }

        return wereSourceNeighbors == false
               || (SpansLine(trailingTrivia) == false && SpansLine(successorLeadingTrivia) == false);
    }

    /// <summary>
    /// Determines whether a trivia list contains an end-of-line trivia anywhere in it. For the block's own
    /// terminating trivia, which <see cref="GetTrailingLayoutTrivia"/> guarantees contains only whitespace
    /// and end-of-line trivia, anything ahead of its first end-of-line is therefore whitespace, and
    /// re-parsing it directly after an unterminated single-line comment absorbs that whitespace into the
    /// comment's own text the same way it would have absorbed it originally, so the terminal trivia
    /// already closes the comment on its own without an additional inserted break
    /// </summary>
    /// <param name="trivia">Trivia list to inspect</param>
    /// <returns><see langword="true"/> if the list contains an end-of-line trivia; otherwise, <see langword="false"/></returns>
    public static bool ContainsLineBreak(SyntaxTriviaList trivia)
    {
        return trivia.Any(static item => item.IsKind(SyntaxKind.EndOfLineTrivia));
    }

    /// <summary>
    /// Determines whether a trivia list ends in a single-line comment that has not been terminated by a
    /// line break. Such a comment extends to the end of whatever line it sits on, so any content placed
    /// after it — a transplanted block terminator included — would be silently absorbed into the comment
    /// unless a line break closes it first. A self-terminating block comment carries no such risk and is
    /// not covered here
    /// </summary>
    /// <param name="trivia">Trivia list to inspect</param>
    /// <returns><see langword="true"/> if the list ends in an unterminated single-line comment; otherwise, <see langword="false"/></returns>
    private static bool EndsInUnterminatedSingleLineComment(SyntaxTriviaList trivia)
    {
        if (trivia.Count == 0)
        {
            return false;
        }

        var lastTrivia = trivia[trivia.Count - 1];

        return lastTrivia.IsKind(SyntaxKind.SingleLineCommentTrivia);
    }

    /// <summary>
    /// Determines whether the text of a trivia list spans a line, recognizing every C# line terminator:
    /// carriage return, line feed, next line, line separator, and paragraph separator
    /// </summary>
    /// <param name="trivia">Trivia list to inspect</param>
    /// <returns><see langword="true"/> if the text contains a line break; otherwise, <see langword="false"/></returns>
    private static bool SpansLine(SyntaxTriviaList trivia)
    {
        return LineEndingUtilities.ContainsLineTerminator(trivia.ToFullString());
    }

    /// <summary>
    /// Finds the index at which the trailing run of whitespace and end-of-line trivia begins
    /// </summary>
    /// <param name="trivia">Trivia list to inspect</param>
    /// <returns>The split index between any leading content and the trailing layout trivia</returns>
    private static int FindTrailingLayoutSplitIndex(SyntaxTriviaList trivia)
    {
        var splitIndex = trivia.Count;

        while (splitIndex > 0 && IsLayoutTrivia(trivia[splitIndex - 1]))
        {
            splitIndex--;
        }

        return splitIndex;
    }

    /// <summary>
    /// Determines whether a trivia is whitespace or an end-of-line marker
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is whitespace or an end-of-line marker; otherwise, <see langword="false"/></returns>
    private static bool IsLayoutTrivia(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.WhitespaceTrivia) || trivia.IsKind(SyntaxKind.EndOfLineTrivia);
    }

    #endregion // Methods
}