using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// The one change a phase may make when it runs alone on a final output (FMT-PIPE-027): the line-break phase joins an
/// <c>orderby</c> clause that is one ordering per line only because of its length (FMT-BREAK-088), since a phase knows no length.
/// A clause whose joined line is within the maximum line length is not such a clause, so joining it stays a failure
/// </summary>
internal static class LengthWrappedOrderByClauses
{
    #region Methods

    /// <summary>
    /// Determines whether the changed text is the given text with nothing changed but such clauses joined
    /// </summary>
    /// <param name="text">The final output a phase ran on</param>
    /// <param name="changedText">What the phase returned</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <param name="maximumLineLength">The maximum line length the output was formatted with</param>
    /// <returns><see langword="true"/> when the phase only joined such clauses</returns>
    public static bool AreAllThatDiffers(string text, string changedText, CSharpParseOptions parseOptions, int maximumLineLength)
    {
        var joined = text;
        var isJoined = false;

        while (FindWrappedGaps(joined, parseOptions) is { Count: > 0 } gaps)
        {
            foreach (var gap in gaps.OrderByDescending(gap => gap.Start))
            {
                joined = $"{joined[..gap.Start]} {joined[gap.End..]}";
            }

            isJoined = true;

            var line = SourceText.From(joined).Lines.GetLineFromPosition(gaps[0].Start);

            if (line.Span.Length <= maximumLineLength)
            {
                return false;
            }
        }

        return isJoined
               && RemoveSpaces(joined) == RemoveSpaces(changedText);
    }

    /// <summary>
    /// Finds the gaps behind the commas of the last clause each of whose orderings stands on one line of its own and whose gaps
    /// hold nothing but whitespace, the clause the line-break phase joins; the clauses inside an ordering come before the clause
    /// around them
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <returns>The gaps that hold a line break, or an empty list when there is no such clause</returns>
    private static List<TextSpan> FindWrappedGaps(string text, CSharpParseOptions parseOptions)
    {
        var clauses = CSharpSyntaxTree.ParseText(text, parseOptions)
                                      .GetRoot()
                                      .DescendantNodes()
                                      .OfType<OrderByClauseSyntax>()
                                      .Reverse();

        foreach (var clause in clauses)
        {
            var gaps = clause.Orderings
                             .GetSeparators()
                             .Select(comma => TextSpan.FromBounds(comma.Span.End, comma.GetNextToken().SpanStart))
                             .ToList();

            if (gaps.Exists(gap => HoldsLineBreak(text, gap))
                && gaps.TrueForAll(gap => string.IsNullOrWhiteSpace(text.Substring(gap.Start, gap.Length)))
                && clause.Orderings.All(ordering => HoldsLineBreak(text, ordering.Span) == false))
            {
                return gaps.Where(gap => HoldsLineBreak(text, gap)).ToList();
            }
        }

        return [];
    }

    /// <summary>
    /// Determines whether a span of the text holds a line break
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="span">The span</param>
    /// <returns><see langword="true"/> when the span holds a line break</returns>
    private static bool HoldsLineBreak(string text, TextSpan span)
    {
        return text.AsSpan(span.Start, span.Length).IndexOfAny('\r', '\n') >= 0;
    }

    /// <summary>
    /// Removes the spaces of a text, which the line-break phase leaves to the spacing phase where it joins two lines
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text without its spaces</returns>
    private static string RemoveSpaces(string text)
    {
        return text.Replace(" ", string.Empty, StringComparison.Ordinal);
    }

    #endregion // Methods
}