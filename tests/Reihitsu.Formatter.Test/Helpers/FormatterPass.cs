using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Pipeline;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// One formatter pass of a test fixture, shared by the formatter tests and the analyzer tests' formatter-parity helpers: the
/// text is parsed and given its formatting context as <see cref="SecondPassInput"/> does, run through the production pipeline,
/// and checked. A pass fails when the formatter refuses the text as unsupported, because a refused input comes back unchanged
/// and would otherwise pass an expectation that the formatter keeps it, and, for text without syntax errors, when a phase's
/// tree does not parse back to itself (FMT-PIPE-021) or adds elastic trivia (FMT-PIPE-034). When a line of the laid-out text is
/// longer than the maximum line length, only the whole-document entry point can wrap it (FMT-PIPE-042), so the pass returns what
/// <see cref="ReihitsuFormatter.FormatSyntaxTree"/> gives for the text, after the same checks of its tree
/// </summary>
public static class FormatterPass
{
    #region Constants

    /// <summary>
    /// The maximum line length of a pass whose caller names none, the default of SHARED-LIMIT-003
    /// </summary>
    public const int DefaultMaximumLineLength = 150;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Formats the text once and fails when the formatter refuses it or when a phase's tree does not round-trip
    /// </summary>
    /// <param name="text">The source text to format</param>
    /// <param name="endOfLine">The end-of-line sequence of the formatting context</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <param name="maximumLineLength">The maximum line length</param>
    /// <returns>The formatted source text</returns>
    public static string Format(string text, string endOfLine, CSharpParseOptions parseOptions, int maximumLineLength = DefaultMaximumLineLength)
    {
        var (root, context) = SecondPassInput.Create(text, endOfLine, parseOptions);

        if (root.ContainsDiagnostics
            && root.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))
        {
            var result = FormattingPipeline.Execute(root, context, CancellationToken.None);

            AssertNotRefused(result.Unsupported);

            return result.Output.ToFullString();
        }

        var (checkedResult, failures) = PhaseTreeRoundTrip.ExecuteAndCompare(root, context, (CSharpParseOptions)root.SyntaxTree.Options);

        AssertNotRefused(checkedResult.Unsupported);

        if (failures.Count > 0)
        {
            Assert.Fail(string.Join(Environment.NewLine, failures));
        }

        var laidOut = checkedResult.Output.ToFullString();

        return HoldsLineLongerThan(laidOut, maximumLineLength)
               && ReihitsuFormatter.GetDocumentSkipReason(root.SyntaxTree) == DocumentSkipReason.None
                   ? FormatDocumentText(text, laidOut, endOfLine, parseOptions, maximumLineLength)
                   : laidOut;
    }

    /// <summary>
    /// Formats the text through the whole-document entry point, which wraps the lines over the maximum line length, and checks
    /// the tree it returns as the trees of the phases are checked
    /// </summary>
    /// <param name="text">The source text to format</param>
    /// <param name="laidOut">
    /// The text as the phases lay it out, which is formatted instead of a text that holds no line break: the entry point detects
    /// the line ending in the text, and such a text names none
    /// </param>
    /// <param name="endOfLine">The end-of-line sequence of the text</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <param name="maximumLineLength">The maximum line length</param>
    /// <returns>The formatted source text</returns>
    private static string FormatDocumentText(string text,
                                             string laidOut,
                                             string endOfLine,
                                             CSharpParseOptions parseOptions,
                                             int maximumLineLength)
    {
        var tree = CSharpSyntaxTree.ParseText(text.Contains(endOfLine, StringComparison.Ordinal) ? text : laidOut, parseOptions);
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, maximumLineLength: maximumLineLength);

        AssertNotRefused(result.Unsupported);

        var output = result.Output.GetRoot();
        var difference = PhaseTreeRoundTrip.FindDifference(output, (CSharpParseOptions)tree.Options, tree.GetRoot());

        Assert.IsNull(difference, $"The formatted document does not parse back to its tree (FMT-PIPE-021): {difference}");

        var elastic = PhaseTreeRoundTrip.FindElasticTrivia(output);

        Assert.IsNull(elastic, $"The formatted document carries elastic trivia its input did not carry (FMT-PIPE-034): {elastic}");

        return output.ToFullString();
    }

    /// <summary>
    /// Determines whether a line of the text is longer than the given length
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="length">The length</param>
    /// <returns><see langword="true"/> when a line is longer</returns>
    private static bool HoldsLineLongerThan(string text, int length)
    {
        return Array.Exists(text.Split('\n'), line => line.TrimEnd('\r').Length > length);
    }

    /// <summary>
    /// Fails, naming the reason, when the formatter refused the input as unsupported
    /// </summary>
    /// <param name="unsupported">The shape the formatter reports, or <see langword="null"/></param>
    private static void AssertNotRefused(UnsupportedSyntax unsupported)
    {
        Assert.IsNull(unsupported, $"The formatter must not refuse the input as unsupported: {unsupported?.Reason}");
    }

    #endregion // Methods
}