using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// Finds the lines on which a comment stands that RH5104 reports, and decides whether a fix changed one of them
/// (SHARED-FIX-017). A comment that spans lines puts all of them into one block, because the fix leaves the comment as it is
/// exactly when the lines still follow each other
/// </summary>
internal static class ReportedCommentLineUtilities
{
    #region Methods

    /// <summary>
    /// Gets the blocks of lines on which the comments stand that RH5104 reports, whatever the configuration of the rule.
    /// Comments that share a line give one block
    /// </summary>
    /// <param name="syntaxTree">Syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The first and the last line of each block, in source order</returns>
    public static ImmutableArray<(int Start, int End)> GetCommentLineBlocks(SyntaxTree syntaxTree, CancellationToken cancellationToken)
    {
        var lines = syntaxTree.GetText(cancellationToken).Lines;
        var blocks = ImmutableArray.CreateBuilder<(int Start, int End)>();

        foreach (var commentSpan in RH5104CommentsMustBeOnTheirOwnLineAnalyzer.GetReportedCommentSpans(syntaxTree, cancellationToken))
        {
            var start = lines.IndexOf(commentSpan.Start);
            var end = lines.IndexOf(commentSpan.End);

            if (blocks.Count > 0
                && blocks[blocks.Count - 1].End >= start)
            {
                blocks[blocks.Count - 1] = (blocks[blocks.Count - 1].Start, end);
            }
            else
            {
                blocks.Add((start, end));
            }
        }

        return blocks.ToImmutable();
    }

    /// <summary>
    /// Gets the text of a syntax tree as <see cref="ChangesBlock"/> compares it: without the whitespace at the end of the lines
    /// of its comments, which a fix may remove (SHARED-FIX-017). Every line keeps its number
    /// </summary>
    /// <param name="syntaxTree">Syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The text</returns>
    public static SourceText GetComparedText(SyntaxTree syntaxTree, CancellationToken cancellationToken)
    {
        var changes = syntaxTree.GetRoot(cancellationToken)
                                .DescendantTrivia()
                                .Where(SyntaxTriviaUtilities.IsCommentTrivia)
                                .Select(static comment => (comment.FullSpan, Text: comment.ToFullString()))
                                .Select(static comment => (comment.FullSpan, comment.Text, TrimmedText: LineEndingUtilities.TrimLineEnds(comment.Text)))
                                .Where(static comment => comment.TrimmedText != comment.Text)
                                .Select(static comment => new TextChange(comment.FullSpan, comment.TrimmedText));

        return syntaxTree.GetText(cancellationToken).WithChanges(changes);
    }

    /// <summary>
    /// Determines whether the changed text no longer holds one of the blocks of lines. The whitespace at the start of a line
    /// and the line break behind it do not count, and a block may stand elsewhere. Only the lines between the first and the
    /// last difference of the texts are compared, and there a block is lost when the changed text holds it less often: which
    /// of two equal blocks is gone cannot be told from the text, so a lost one counts even if it is not a comment's
    /// </summary>
    /// <param name="originalText">Text the fix changes (<see cref="GetComparedText"/>)</param>
    /// <param name="blocks">Blocks of lines of the original text (<see cref="GetCommentLineBlocks"/>)</param>
    /// <param name="changedText">Text the fix gives (<see cref="GetComparedText"/>)</param>
    /// <returns><see langword="true"/> if the fix changed one of the blocks</returns>
    public static bool ChangesBlock(SourceText originalText, ImmutableArray<(int Start, int End)> blocks, SourceText changedText)
    {
        var original = (Text: originalText.ToString(), originalText.Lines);
        var changed = (Text: changedText.ToString(), changedText.Lines);
        var (start, originalEnd) = GetChangedLines(original, changed);
        var affectedBlocks = blocks.Where(block => block.End >= start && block.Start < originalEnd).ToList();

        if (affectedBlocks.Count == 0)
        {
            return false;
        }

        // A block at the edge is compared as a whole; the lines it adds to the range are equal in both texts
        var lineCountDifference = changed.Lines.Count - original.Lines.Count;

        start = Math.Min(start, affectedBlocks[0].Start);
        originalEnd = Math.Max(originalEnd, affectedBlocks[affectedBlocks.Count - 1].End + 1);

        var blockLengths = affectedBlocks.ToLookup(block => GetLine(original, block.Start).ToString(), static block => block.End - block.Start + 1);
        var originalCounts = CountBlocks(original, start, originalEnd, blockLengths);
        var changedCounts = CountBlocks(changed, start, originalEnd + lineCountDifference, blockLengths);

        return affectedBlocks.Select(block => GetBlockText(original, block.Start, block.End - block.Start + 1))
                             .Any(blockText => changedCounts.TryGetValue(blockText, out var count) == false
                                               || count < originalCounts[blockText]);
    }

    /// <summary>
    /// Gets the lines of the original text between the equal lines at the start and the equal lines at the end of the texts
    /// </summary>
    /// <param name="original">Original text and its lines</param>
    /// <param name="changed">Changed text and its lines</param>
    /// <returns>The first changed line, and the first line behind the changed ones</returns>
    private static (int Start, int End) GetChangedLines((string Text, TextLineCollection Lines) original,
                                                        (string Text, TextLineCollection Lines) changed)
    {
        var sharedLineCount = Math.Min(original.Lines.Count, changed.Lines.Count);
        var start = 0;

        while (start < sharedLineCount
               && GetLine(original, start).SequenceEqual(GetLine(changed, start)))
        {
            start++;
        }

        var equalAtEnd = 0;

        while (equalAtEnd < sharedLineCount - start
               && GetLine(original, original.Lines.Count - 1 - equalAtEnd).SequenceEqual(GetLine(changed, changed.Lines.Count - 1 - equalAtEnd)))
        {
            equalAtEnd++;
        }

        return (start, original.Lines.Count - equalAtEnd);
    }

    /// <summary>
    /// Counts how often each block stands in a range of lines
    /// </summary>
    /// <param name="source">Text and its lines</param>
    /// <param name="start">First line of the range</param>
    /// <param name="end">First line behind the range</param>
    /// <param name="blockLengths">Line counts of the blocks, by the text of their first line</param>
    /// <returns>The number of occurrences by the text of the block</returns>
    private static Dictionary<string, int> CountBlocks((string Text, TextLineCollection Lines) source,
                                                       int start,
                                                       int end,
                                                       ILookup<string, int> blockLengths)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);

        for (var lineIndex = start; lineIndex < end; lineIndex++)
        {
            var maximumLength = end - lineIndex;

            foreach (var length in blockLengths[GetLine(source, lineIndex).ToString()].Distinct().Where(length => length <= maximumLength))
            {
                var blockText = GetBlockText(source, lineIndex, length);

                counts.TryGetValue(blockText, out var count);
                counts[blockText] = count + 1;
            }
        }

        return counts;
    }

    /// <summary>
    /// Gets the text of a block of lines, without the whitespace at the start of each line and with one kind of line break
    /// </summary>
    /// <param name="source">Text and its lines</param>
    /// <param name="start">First line</param>
    /// <param name="length">Number of lines</param>
    /// <returns>The text</returns>
    private static string GetBlockText((string Text, TextLineCollection Lines) source, int start, int length)
    {
        return string.Join("\n", Enumerable.Range(start, length).Select(lineIndex => GetLine(source, lineIndex).ToString()));
    }

    /// <summary>
    /// Gets a line without the whitespace at its start and the line break behind it
    /// </summary>
    /// <param name="source">Text and its lines</param>
    /// <param name="lineIndex">Index of the line</param>
    /// <returns>The text of the line</returns>
    private static ReadOnlySpan<char> GetLine((string Text, TextLineCollection Lines) source, int lineIndex)
    {
        var line = source.Lines[lineIndex];

        return source.Text.AsSpan(line.Start, line.End - line.Start).TrimStart();
    }

    #endregion // Methods
}