using System.Diagnostics;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Cleanup;
using Reihitsu.Formatter.Pipeline.LineEndings;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Cleanup;

/// <summary>
/// Tests that the time <see cref="CleanupPhase"/> and <see cref="LineEndingNormalizationPhase"/> take to normalize the ends of the
/// lines of comments and of disabled text does not grow with the square of the number of lines, whether they stand in one comment, in
/// one run of disabled text, or in many comments. Each test compares one large file with small files that hold the same number of
/// lines in total. The comparison is a ratio, never an absolute budget, so a slow or loaded machine slows both
/// sides
/// </summary>
[TestClass]
public class CommentLineEndCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The number of lines with whitespace at their end in the large file, and in all small files together
    /// </summary>
    private const int LineCount = 40000;

    /// <summary>
    /// The number of small files
    /// </summary>
    private const int SmallFileCount = 100;

    /// <summary>
    /// The number of runs whose fastest one is compared. One run takes only milliseconds, so a single garbage collection would decide
    /// the ratio
    /// </summary>
    private const int Rounds = 5;

    /// <summary>
    /// The largest accepted ratio between the time for the large file and the time for all small files. A cost in proportion to the
    /// number of lines gives one to two, and one that grows with the square of it comes close to the number of small files, so the
    /// bound leaves a wide margin on both sides
    /// </summary>
    private const double MaximumTimeRatio = 7;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that the time to remove the whitespace at the end of the lines of one block comment, of one documentation comment, of
    /// one run of disabled text, of many comments in front of one token, and of many comments behind a member each grows in proportion
    /// to the number of the lines
    /// </summary>
    /// <param name="front">The lines in front of the repeated line, with LF line endings</param>
    /// <param name="line">The repeated line, without whitespace at its end</param>
    /// <param name="behind">The lines behind the repeated line, with LF line endings</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-CLEAN-013")]
    [DataRow("    /*\n", "       a", "    */\n    int _x;\n", DisplayName = "One block comment")]
    [DataRow("    /// <remarks>\n", "    /// a", "    /// </remarks>\n    int _x;\n", DisplayName = "One documentation comment")]
    [DataRow("#if NEVER\n", "    int _a;", "#endif\n    int _x;\n", DisplayName = "One run of disabled text")]
    [DataRow("", "    // a", "    int _x;\n", DisplayName = "Comments in front of one token")]
    [DataRow("", "    int _x; // a", "", DisplayName = "Comments behind a member each")]
    public void WhitespaceAtTheEndOfTheLinesIsRemovedAtLinearCost(string front, string line, string behind)
    {
        AssertLinearCost(front,
                         line,
                         "   \n",
                         behind,
                         root => new CleanupPhase().Execute(root, new FormattingContext("\n"), TestContext.CancellationToken));
    }

    /// <summary>
    /// Verifies that the time to rewrite the line breaks inside one block comment and inside one run of disabled text grows in
    /// proportion to their number
    /// </summary>
    /// <param name="front">The lines in front of the repeated line, with LF line endings</param>
    /// <param name="line">The repeated line</param>
    /// <param name="behind">The lines behind the repeated line, with LF line endings</param>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-EOL-006")]
    [DataRow("    /*\n", "       a", "    */\n    int _x;\n", DisplayName = "One block comment")]
    [DataRow("#if NEVER\n", "    int _a;", "#endif\n    int _x;\n", DisplayName = "One run of disabled text")]
    public void ForeignLineBreaksAreRewrittenAtLinearCost(string front, string line, string behind)
    {
        AssertLinearCost(front,
                         line,
                         "\r\n",
                         behind,
                         root => new LineEndingNormalizationPhase().Execute(root, new FormattingContext("\n"), TestContext.CancellationToken));
    }

    /// <summary>
    /// Creates a class that repeats a line
    /// </summary>
    /// <param name="front">The lines in front of the repeated line</param>
    /// <param name="line">The repeated line, its line break included</param>
    /// <param name="count">The number of repetitions</param>
    /// <param name="behind">The lines behind the repeated line</param>
    /// <returns>The source text</returns>
    private static string CreateClass(string front, string line, int count, string behind)
    {
        return $"class C\n{{\n{front}{string.Concat(Enumerable.Repeat(line, count))}{behind}}}";
    }

    /// <summary>
    /// Runs the phase on every tree
    /// </summary>
    /// <param name="roots">The roots of the trees</param>
    /// <param name="execute">Runs the phase</param>
    private static void ExecuteAll(SyntaxNode[] roots, Func<SyntaxNode, SyntaxNode> execute)
    {
        foreach (var root in roots)
        {
            execute(root);
        }
    }

    /// <summary>
    /// Measures the fastest of several runs
    /// </summary>
    /// <param name="run">The run</param>
    /// <returns>The time of the fastest run</returns>
    private static TimeSpan MeasureFastest(Action run)
    {
        var fastest = TimeSpan.MaxValue;

        for (var round = 0; round < Rounds; round++)
        {
            var stopwatch = Stopwatch.StartNew();

            run();

            stopwatch.Stop();

            if (stopwatch.Elapsed < fastest)
            {
                fastest = stopwatch.Elapsed;
            }
        }

        return fastest;
    }

    /// <summary>
    /// Asserts that the phase cleans every line of a large class, and that it takes no longer than <see cref="MaximumTimeRatio"/>
    /// times the time for the small classes
    /// </summary>
    /// <param name="front">The lines in front of the repeated line</param>
    /// <param name="line">The repeated line, as the phase writes it</param>
    /// <param name="lineEnd">What stands behind the repeated line in the input: whitespace and a line break</param>
    /// <param name="behind">The lines behind the repeated line</param>
    /// <param name="execute">Runs the phase</param>
    private void AssertLinearCost(string front, string line, string lineEnd, string behind, Func<SyntaxNode, SyntaxNode> execute)
    {
        const int smallFileLineCount = LineCount / SmallFileCount;

        var largeRoot = Parse(CreateClass(front, $"{line}{lineEnd}", LineCount, behind));
        var smallRoots = Enumerable.Range(0, SmallFileCount)
                                   .Select(_ => Parse(CreateClass(front, $"{line}{lineEnd}", smallFileLineCount, behind)))
                                   .ToArray();

        // The runtime compiles the phase during the first pass over the small files, so that pass is not measured
        ExecuteAll(smallRoots, execute);

        var smallTime = MeasureFastest(() => ExecuteAll(smallRoots, execute));
        var largeTime = MeasureFastest(() => execute(largeRoot));

        var ratio = largeTime / smallTime;
        var times = $"{largeTime.TotalMilliseconds:F1} ms for one file of {LineCount} lines and {smallTime.TotalMilliseconds:F1} ms for {SmallFileCount} files of {smallFileLineCount}, a ratio of {ratio:F1}";

        TestContext.WriteLine(times);

        var expected = CreateClass(front, $"{line}\n", LineCount, behind);
        var actual = execute(largeRoot).ToFullString();
        var firstDifference = expected.Split('\n')
                                      .Zip(actual.Split('\n'))
                                      .FirstOrDefault(pair => pair.First != pair.Second);

        Assert.AreEqual(firstDifference.First, firstDifference.Second, "The end of every line must be cleaned, and nothing else.");
        Assert.AreEqual(expected.Length, actual.Length, "The output must hold every line of the input.");
        Assert.IsLessThanOrEqualTo(MaximumTimeRatio, ratio, $"The time must grow in proportion to the number of lines: {times}.");
    }

    /// <summary>
    /// Parses the source text
    /// </summary>
    /// <param name="source">The source text</param>
    /// <returns>The root of the parsed tree</returns>
    private SyntaxNode Parse(string source)
    {
        return CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
    }

    #endregion // Methods
}