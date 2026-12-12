using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// Keeps the lines above a part of the layout-only mode as written (FMT-PIPE-037): the lines of the leading trivia of the
/// part's first token in front of the part's first line, from the first that holds text through the last. Each line that
/// holds text keeps its trivia, while the blank lines in front of the first of them and the trivia on the part's first line
/// stay the phases', and so do the blank lines between them, where a phase left as many lines that hold text as were kept.
/// The columns of these lines are the indentation phase's
/// (<see cref="Reihitsu.Formatter.Pipeline.Indentation.Utilities.KeptPartLayout"/>)
/// </summary>
internal static class KeptLinesAbove
{
    #region Methods

    /// <summary>
    /// Records the lines above a part as plain values (FMT-PIPE-024)
    /// </summary>
    /// <param name="triviaList">The leading trivia of the part's first token</param>
    /// <returns>The kind and the text of each trivia of each line, from the first line that holds text through the last line in front of the part's first line</returns>
    public static (SyntaxKind Kind, string Text)[][] Record(SyntaxTriviaList triviaList)
    {
        var lines = SplitLines(triviaList);
        var firstTextLine = lines.FindIndex(static line => line.IsBlank == false);

        return firstTextLine < 0
                   ? []
                   : [.. lines.Skip(firstTextLine).Select(line => ToValues(triviaList, line.Start, line.End))];
    }

    /// <summary>
    /// Puts the lines above a part back as they were kept: every line in front of the part's first line that holds text gets
    /// its kept trivia, in order, while the blank lines in front of the first of them and the trivia on the part's first line
    /// keep what the phase wrote, and so do the blank lines between them, where the phase left as many lines that hold text as
    /// were kept. Where it did not, such as a phase that spread one line over several, the kept lines come back with the blank
    /// lines between them as kept
    /// </summary>
    /// <param name="triviaList">The leading trivia of the part's first token, as the phase wrote it</param>
    /// <param name="keptLines">The kept lines above the part (<see cref="Record"/>)</param>
    /// <param name="restored">The leading trivia with the lines above put back</param>
    /// <returns><see langword="true"/> if the phase changed a line above the part</returns>
    public static bool TryRestore(SyntaxTriviaList triviaList, (SyntaxKind Kind, string Text)[][] keptLines, out SyntaxTriviaList restored)
    {
        restored = triviaList;

        var lines = SplitLines(triviaList);

        if (lines.Count == 0)
        {
            return false;
        }

        var firstTextLine = lines.FindIndex(static line => line.IsBlank == false);
        var writtenLines = firstTextLine < 0 ? [] : lines.GetRange(firstTextLine, lines.Count - firstTextLine);
        var keptTextLines = keptLines.Where(static line => IsBlank(line) == false).ToArray();
        var result = new List<SyntaxTrivia>(triviaList.Count);

        AddRange(result, triviaList, 0, firstTextLine < 0 ? lines[lines.Count - 1].End : lines[firstTextLine].Start);

        var changed = writtenLines.Count(static line => line.IsBlank == false) == keptTextLines.Length
                          ? AddTextLines(result, triviaList, writtenLines, keptTextLines)
                          : AddKeptLines(result, keptLines);

        if (changed == false)
        {
            return false;
        }

        AddRange(result, triviaList, lines[lines.Count - 1].End, triviaList.Count);

        restored = SyntaxFactory.TriviaList(result);

        return true;
    }

    /// <summary>
    /// Splits the lines of a token's leading trivia that stand in front of the token's line: each line runs through the trivia
    /// that ends it, a line break or a trivia whose text ends with one, such as a directive or a documentation comment, and
    /// holds text unless it holds only whitespace and line breaks. The trivia behind the last line stands on the token's line
    /// </summary>
    /// <param name="triviaList">The leading trivia</param>
    /// <returns>The start and the end of each line in the list, and whether it is blank</returns>
    private static List<(int Start, int End, bool IsBlank)> SplitLines(SyntaxTriviaList triviaList)
    {
        var lines = new List<(int Start, int End, bool IsBlank)>();
        var start = 0;
        var isBlank = true;

        for (var index = 0; index < triviaList.Count; index++)
        {
            var trivia = triviaList[index];

            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                lines.Add((start, index + 1, isBlank));
                start = index + 1;
                isBlank = true;
            }
            else if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false)
            {
                if (EndsWithLineBreak(trivia))
                {
                    lines.Add((start, index + 1, false));
                    start = index + 1;
                    isBlank = true;
                }
                else
                {
                    isBlank = false;
                }
            }
        }

        return lines;
    }

    /// <summary>
    /// Determines whether the text of a trivia ends with a line break, as the text of a directive, of a <c>///</c> comment, and
    /// of disabled text does
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> if the trivia's text ends with a line break</returns>
    private static bool EndsWithLineBreak(SyntaxTrivia trivia)
    {
        var text = trivia.ToFullString();

        return text.Length > 0
               && text[text.Length - 1] is '\n' or '\r';
    }

    /// <summary>
    /// Adds the lines above a part as the phase wrote them, each line that holds text replaced by the kept line in its place
    /// </summary>
    /// <param name="result">The rebuilt trivia</param>
    /// <param name="triviaList">The leading trivia as the phase wrote it</param>
    /// <param name="writtenLines">The lines from the first that holds text through the last, as the phase wrote them</param>
    /// <param name="keptTextLines">The kept lines that hold text, as many as <paramref name="writtenLines"/> holds</param>
    /// <returns><see langword="true"/> if a line differs from the kept line in its place</returns>
    private static bool AddTextLines(List<SyntaxTrivia> result, SyntaxTriviaList triviaList, List<(int Start, int End, bool IsBlank)> writtenLines, (SyntaxKind Kind, string Text)[][] keptTextLines)
    {
        var changed = false;
        var textLineIndex = 0;

        foreach (var (start, end, isBlank) in writtenLines)
        {
            if (isBlank)
            {
                AddRange(result, triviaList, start, end);

                continue;
            }

            var keptLine = keptTextLines[textLineIndex++];

            if (Matches(triviaList, start, end, keptLine))
            {
                AddRange(result, triviaList, start, end);
            }
            else
            {
                result.AddRange(KeptParts.FromValues(keptLine));
                changed = true;
            }
        }

        return changed;
    }

    /// <summary>
    /// Adds the kept lines above a part, the blank lines between them included
    /// </summary>
    /// <param name="result">The rebuilt trivia</param>
    /// <param name="keptLines">The kept lines</param>
    /// <returns><see langword="true"/>, as the phase changed how many lines hold text</returns>
    private static bool AddKeptLines(List<SyntaxTrivia> result, (SyntaxKind Kind, string Text)[][] keptLines)
    {
        foreach (var keptLine in keptLines)
        {
            result.AddRange(KeptParts.FromValues(keptLine));
        }

        return true;
    }

    /// <summary>
    /// Determines whether a kept line holds only whitespace and line breaks
    /// </summary>
    /// <param name="line">The kind and the text of each trivia of the line</param>
    /// <returns><see langword="true"/> if the line is blank</returns>
    private static bool IsBlank((SyntaxKind Kind, string Text)[] line)
    {
        return line.All(static trivia => trivia.Kind is SyntaxKind.WhitespaceTrivia or SyntaxKind.EndOfLineTrivia);
    }

    /// <summary>
    /// Adds a range of a trivia list to a list
    /// </summary>
    /// <param name="result">The list</param>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="start">The index of the first trivia</param>
    /// <param name="end">The index behind the last trivia</param>
    private static void AddRange(List<SyntaxTrivia> result, SyntaxTriviaList triviaList, int start, int end)
    {
        for (var index = start; index < end; index++)
        {
            result.Add(triviaList[index]);
        }
    }

    /// <summary>
    /// Records a range of a trivia list as plain values, the kind and the text of each trivia
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="start">The index of the first trivia</param>
    /// <param name="end">The index behind the last trivia</param>
    /// <returns>The kind and the text of each trivia</returns>
    private static (SyntaxKind Kind, string Text)[] ToValues(SyntaxTriviaList triviaList, int start, int end)
    {
        var values = new (SyntaxKind Kind, string Text)[end - start];

        for (var index = start; index < end; index++)
        {
            values[index - start] = (triviaList[index].Kind(), triviaList[index].ToFullString());
        }

        return values;
    }

    /// <summary>
    /// Determines whether a range of a trivia list holds the kept trivia
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="start">The index of the first trivia</param>
    /// <param name="end">The index behind the last trivia</param>
    /// <param name="values">The kind and the text of each kept trivia</param>
    /// <returns><see langword="true"/> if the range holds the same trivia</returns>
    private static bool Matches(SyntaxTriviaList triviaList, int start, int end, (SyntaxKind Kind, string Text)[] values)
    {
        if (end - start != values.Length)
        {
            return false;
        }

        for (var index = 0; index < values.Length; index++)
        {
            if (triviaList[start + index].IsKind(values[index].Kind) == false
                || triviaList[start + index].ToFullString() != values[index].Text)
            {
                return false;
            }
        }

        return true;
    }

    #endregion // Methods
}