using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// Runs the production pipeline with a phase observer and records the input and output of every phase, so a test can
/// assert what a single phase did, or what every phase after a given one received and returned
/// </summary>
public static class ObservedPipeline
{
    #region Constants

    /// <summary>
    /// Name under which the pipeline observer reports the precheck phase, which runs first and changes nothing
    /// </summary>
    public const string PrecheckPhaseName = "PrecheckPhase";

    /// <summary>
    /// Name under which the pipeline observer reports the TabReplacement sub-phase of the preparation phase
    /// </summary>
    public const string TabReplacementPhaseName = "PreparationPhase/TabReplacement";

    /// <summary>
    /// Name under which the pipeline observer reports the LineEndings sub-phase of the preparation phase
    /// </summary>
    public const string LineEndingsPhaseName = "PreparationPhase/LineEndings";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The openings of a string that can span lines; one of them in the disabled text of a file keeps all of its disabled text
    /// </summary>
    private static readonly string[] _spanningStringOpenings = ["@\"", "@$\"", "\"\"\""];

    /// <summary>
    /// Matches one line break inside the text of a comment or of disabled text
    /// </summary>
    private static readonly Regex _lineBreakInText = new("\\r\\n|[\\r\\n\\u0085\\u2028\\u2029]", RegexOptions.None, Regex.InfiniteMatchTimeout);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Formats the input through the production pipeline and records every phase
    /// </summary>
    /// <param name="input">The source text to format</param>
    /// <param name="endOfLine">The end-of-line sequence of the formatting context</param>
    /// <returns>The phases in the order they ran</returns>
    public static IReadOnlyList<ObservedPhase> Run(string input, string endOfLine)
    {
        return Run(input, endOfLine, null);
    }

    /// <summary>
    /// Formats the input, parsed with the given parse options, through the production pipeline and records every phase behind
    /// the precheck, after verifying that the precheck ran first and changed nothing
    /// </summary>
    /// <param name="input">The source text to format</param>
    /// <param name="endOfLine">The end-of-line sequence of the formatting context</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <returns>The phases behind the precheck in the order they ran</returns>
    public static IReadOnlyList<ObservedPhase> Run(string input, string endOfLine, CSharpParseOptions parseOptions)
    {
        var (root, context) = SecondPassInput.Create(input, endOfLine, parseOptions);

        var phases = new List<ObservedPhase>();

        FormattingPipeline.Execute(root,
                                   context,
                                   (phaseName, before, after) => phases.Add(new ObservedPhase(phaseName, before, after)),
                                   CancellationToken.None);

        // The precheck runs first and changes nothing (FMT-PIPE-001); the phases behind it are the ones the callers observe
        Assert.IsNotEmpty(phases, "The pipeline must report its phases.");
        Assert.AreEqual(PrecheckPhaseName, phases[0].Name, "The first phase of the pipeline should be the precheck phase.");
        Assert.AreEqual(phases[0].Input.ToFullString(), phases[0].Output.ToFullString(), "The precheck phase must change nothing.");

        return phases.Skip(1).ToList();
    }

    /// <summary>
    /// Formats the input through the production pipeline and returns the tree the named phase returned
    /// </summary>
    /// <param name="input">The source text to format</param>
    /// <param name="endOfLine">The end-of-line sequence of the formatting context</param>
    /// <param name="phaseName">The name under which the pipeline observer reports the phase</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <returns>The tree the phase returned</returns>
    public static SyntaxNode GetPhaseOutput(string input, string endOfLine, string phaseName, CSharpParseOptions parseOptions = null)
    {
        var phase = Run(input, endOfLine, parseOptions).SingleOrDefault(observedPhase => observedPhase.Name == phaseName);

        Assert.IsNotNull(phase, $"The pipeline should run the phase {phaseName}.");

        return phase.Output;
    }

    /// <summary>
    /// Returns the output of the first phase and asserts that the first phase is the TabReplacement sub-phase of the
    /// preparation phase
    /// </summary>
    /// <param name="input">The source text to format</param>
    /// <param name="endOfLine">The end-of-line sequence of the formatting context</param>
    /// <returns>The source text the first phase returned</returns>
    public static string RunTabReplacementPhase(string input, string endOfLine)
    {
        var phases = Run(input, endOfLine);

        Assert.AreEqual(TabReplacementPhaseName,
                        phases[0].Name,
                        "The first phase of the pipeline should be the TabReplacement sub-phase of the preparation phase.");

        return phases[0].Output.ToFullString();
    }

    /// <summary>
    /// Describes every tab in the whitespace of the code — the whitespace trivia of tokens outside documentation comments
    /// and directives, and the whitespace in front of the <c>///</c> of every line of a documentation comment — and in the
    /// whitespace between the tokens of a directive. A <c>#region</c> or <c>#endregion</c> that holds a tab anywhere, its
    /// text included, is described as a whole. Tabs in the text of comments, documentation comments, and literals outside
    /// these two directives, in disabled text, and in the text of any other directive are not reported
    /// </summary>
    /// <param name="root">The syntax root to scan</param>
    /// <returns>One description per whitespace trivia and per <c>#region</c> or <c>#endregion</c> that holds a tab</returns>
    public static IReadOnlyList<string> FindTabsInCodeAndDirectiveWhitespace(SyntaxNode root)
    {
        var findings = new List<string>();

        foreach (var token in root.DescendantTokens())
        {
            foreach (var trivia in token.LeadingTrivia.Concat(token.TrailingTrivia))
            {
                if (IsWhitespaceWithTab(trivia))
                {
                    findings.Add(Describe(trivia, "code whitespace"));
                }
                else if (trivia.IsDirective
                         && trivia.GetStructure() is DirectiveTriviaSyntax directive)
                {
                    AddDirectiveWhitespaceTabs(directive, findings);
                }
                else if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
                {
                    AddDocumentationMarkerTabs(trivia, findings);
                }
            }
        }

        return findings;
    }

    /// <summary>
    /// Describes every line break that the line-ending rules cover and that differs from the given line ending: end-of-line
    /// trivia between tokens, the line break that ends a directive, the newlines of a documentation comment, the line breaks
    /// inside a block comment, and the line breaks inside disabled text, unless the disabled text of the file holds the opening
    /// of a string that can span lines and is therefore kept as written. Line breaks inside literals are not reported
    /// </summary>
    /// <param name="root">The syntax root to scan</param>
    /// <param name="endOfLine">The line ending every reported line break should have</param>
    /// <returns>One description per line break that differs from the line ending</returns>
    public static IReadOnlyList<string> FindForeignLineBreaks(SyntaxNode root, string endOfLine)
    {
        var findings = new List<string>();

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia)
                && trivia.ToFullString() != endOfLine)
            {
                findings.Add(DescribeLineBreak(trivia.ToFullString(),
                                               trivia.GetLocation(),
                                               trivia.IsPartOfStructuredTrivia() ? "directive or documentation trivia" : "end-of-line trivia"));
            }
        }

        foreach (var token in root.DescendantTokens(descendIntoTrivia: true))
        {
            if (token.IsKind(SyntaxKind.XmlTextLiteralNewLineToken)
                && token.Text != endOfLine)
            {
                findings.Add(DescribeLineBreak(token.Text, token.GetLocation(), "documentation newline"));
            }
        }

        AddForeignLineBreaksInText(root, endOfLine, findings);

        return findings;
    }

    /// <summary>
    /// Splits text into lines without their line-ending characters and without the whitespace that ends them, and drops
    /// the empty lines at the end of the text. Two texts with equal lines place every token, comment, and directive in the
    /// same column
    /// </summary>
    /// <param name="text">The text to split</param>
    /// <returns>The lines of the text</returns>
    public static IReadOnlyList<string> GetLinesWithoutTrailingWhitespace(string text)
    {
        var lines = text.Replace("\r\n", "\n")
                        .Split('\n')
                        .Select(line => line.TrimEnd())
                        .ToList();

        while (lines.Count > 0
               && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return lines;
    }

    /// <summary>
    /// Determines whether the trivia is whitespace that holds a tab
    /// </summary>
    /// <param name="trivia">The trivia to inspect</param>
    /// <returns><see langword="true"/> when the trivia is whitespace with a tab</returns>
    private static bool IsWhitespaceWithTab(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.WhitespaceTrivia)
               && trivia.ToFullString().Contains('\t');
    }

    /// <summary>
    /// Describes every tab in front of the <c>///</c> of a later line of a documentation comment; the whitespace is part of the
    /// trivia that holds the marker
    /// </summary>
    /// <param name="documentationComment">The trivia of the documentation comment</param>
    /// <param name="findings">The descriptions found so far, which the new ones are appended to</param>
    private static void AddDocumentationMarkerTabs(SyntaxTrivia documentationComment, List<string> findings)
    {
        findings.AddRange(documentationComment.GetStructure()
                                              .DescendantTrivia()
                                              .Where(static trivia => trivia.IsKind(SyntaxKind.DocumentationCommentExteriorTrivia)
                                                                      && trivia.ToFullString().Contains('\t'))
                                              .Select(static trivia => Describe(trivia, "whitespace in front of a documentation marker")));
    }

    /// <summary>
    /// Describes every tab in the whitespace between the tokens of a directive, and a <c>#region</c> or <c>#endregion</c> that
    /// holds a tab anywhere, its text included; a tab in the text of any other directive is not reported
    /// </summary>
    /// <param name="directive">The directive to scan</param>
    /// <param name="findings">The descriptions found so far, which the new ones are appended to</param>
    private static void AddDirectiveWhitespaceTabs(DirectiveTriviaSyntax directive, List<string> findings)
    {
        if (directive is RegionDirectiveTriviaSyntax or EndRegionDirectiveTriviaSyntax)
        {
            if (directive.ToFullString().Contains('\t'))
            {
                findings.Add(Describe(directive.ParentTrivia, "region directive"));
            }

            return;
        }

        foreach (var directiveToken in directive.DescendantTokens())
        {
            foreach (var directiveTrivia in directiveToken.LeadingTrivia.Concat(directiveToken.TrailingTrivia))
            {
                if (IsWhitespaceWithTab(directiveTrivia))
                {
                    findings.Add(Describe(directiveTrivia, "directive whitespace"));
                }
            }
        }
    }

    /// <summary>
    /// Describes every line break inside a block comment that differs from the given line ending, and every such line break inside
    /// disabled text, unless some disabled text of the file holds the opening of a string that can span lines
    /// </summary>
    /// <param name="root">The syntax root to scan</param>
    /// <param name="endOfLine">The line ending every reported line break should have</param>
    /// <param name="findings">The descriptions found so far, which the new ones are appended to</param>
    private static void AddForeignLineBreaksInText(SyntaxNode root, string endOfLine, List<string> findings)
    {
        var disabledTexts = root.DescendantTrivia()
                                .Where(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia))
                                .ToList();
        var keepsDisabledText = disabledTexts.Exists(trivia => Array.Exists(_spanningStringOpenings, trivia.ToFullString().Contains));
        var comments = root.DescendantTrivia(descendIntoTrivia: true)
                           .Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia));

        foreach (var trivia in keepsDisabledText ? comments : comments.Concat(disabledTexts))
        {
            findings.AddRange(_lineBreakInText.Matches(trivia.ToFullString())
                                              .Where(match => match.Value != endOfLine)
                                              .Select(match => DescribeLineBreak(match.Value, trivia.GetLocation(), "comment or disabled text")));
        }
    }

    /// <summary>
    /// Describes a line break by its characters, its carrier, and its position
    /// </summary>
    /// <param name="text">The characters of the line break</param>
    /// <param name="location">The location of the line break</param>
    /// <param name="carrier">What carries the line break</param>
    /// <returns>The description</returns>
    private static string DescribeLineBreak(string text, Location location, string carrier)
    {
        var position = location.GetLineSpan().StartLinePosition;
        var characters = string.Join(" ", text.Select(character => $"U+{(int)character:X4}"));

        return $"{characters} in {carrier} at line {position.Line + 1}, column {position.Character + 1}";
    }

    /// <summary>
    /// Describes a trivia by its kind of whitespace and its position
    /// </summary>
    /// <param name="trivia">The trivia to describe</param>
    /// <param name="kind">The kind of whitespace</param>
    /// <returns>The description</returns>
    private static string Describe(SyntaxTrivia trivia, string kind)
    {
        var position = trivia.GetLocation().GetLineSpan().StartLinePosition;

        return $"tab in {kind} at line {position.Line + 1}, column {position.Character + 1}";
    }

    #endregion // Methods
}