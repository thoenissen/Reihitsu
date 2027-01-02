using System.Diagnostics;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Cleanup;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Cleanup;

/// <summary>
/// Tests that the time <see cref="CleanupPhase"/> takes to remove the whitespace at the end of directive lines does not grow with
/// the square of the number of directives, whether they stand in front of one token or each in front of a token of its own. Each
/// test compares one large file with small files that hold the same number of directives in total, cleaned right before it. The
/// comparison is a ratio, never an absolute budget, so a slow or loaded machine slows both sides
/// </summary>
[TestClass]
public class CleanupPhaseDirectiveLineEndCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The number of directive lines of the large file, and of all small files together
    /// </summary>
    private const int DirectiveCount = 40000;

    /// <summary>
    /// The number of small files
    /// </summary>
    private const int SmallFileCount = 100;

    /// <summary>
    /// The largest accepted ratio between the time for the large file and the time for all small files. A walk linear in the
    /// number of directives gives one to two. One replacement of all directives at once, whose cost grows with the square of their
    /// number, gives thirty or more, so the bound leaves a wide margin on both sides
    /// </summary>
    private const double MaximumTimeRatio = 7;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The directive lines a file repeats, without whitespace at their end. The compiler keeps the whitespace behind them in a
    /// trivia of its own, as the end of a message, and as the end of a token's text
    /// </summary>
    private static readonly string[] _directives = ["#pragma warning disable CS0169", "#warning a", "#pragma foo \"a"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that the time to clean many directives in front of one token grows in proportion to their number
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void ManyDirectivesInFrontOfOneTokenAreCleanedAtLinearCost()
    {
        AssertCleanedAtLinearCost(string.Empty);
    }

    /// <summary>
    /// Verifies that the time to clean many directives, each in front of a member of its own, grows in proportion to their number
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void ManyDirectivesInFrontOfAMemberEachAreCleanedAtLinearCost()
    {
        AssertCleanedAtLinearCost("    int _x;\n");
    }

    /// <summary>
    /// Creates a class that holds directive lines
    /// </summary>
    /// <param name="directiveCount">The number of directive lines</param>
    /// <param name="whitespace">The whitespace at the end of each directive line</param>
    /// <param name="linesBehindDirective">The lines behind each directive, with LF line endings</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateClass(int directiveCount, string whitespace, string linesBehindDirective)
    {
        var lines = Enumerable.Range(0, directiveCount)
                              .Select(index => $"{_directives[index % _directives.Length]}{whitespace}\n{linesBehindDirective}");

        return $"class C\n{{\n{string.Concat(lines)}}}";
    }

    /// <summary>
    /// Asserts that the phase removes the whitespace behind every directive of a large class, and that it takes no longer than
    /// <see cref="MaximumTimeRatio"/> times the time for the small classes
    /// </summary>
    /// <param name="linesBehindDirective">The lines behind each directive, with LF line endings</param>
    private void AssertCleanedAtLinearCost(string linesBehindDirective)
    {
        const int smallFileDirectiveCount = DirectiveCount / SmallFileCount;

        var largeRoot = Parse(CreateClass(DirectiveCount, "   ", linesBehindDirective));
        var smallRoots = Enumerable.Range(0, SmallFileCount)
                                   .Select(_ => Parse(CreateClass(smallFileDirectiveCount, "   ", linesBehindDirective)))
                                   .ToArray();

        // The runtime compiles the phase during the first pass over the small files, so that pass is not the measured one
        CleanAll(smallRoots);

        var smallStopwatch = Stopwatch.StartNew();

        CleanAll(smallRoots);

        smallStopwatch.Stop();

        var largeStopwatch = Stopwatch.StartNew();
        var cleaned = new CleanupPhase().Execute(largeRoot, new FormattingContext("\n"), TestContext.CancellationToken);

        largeStopwatch.Stop();

        var expected = CreateClass(DirectiveCount, string.Empty, linesBehindDirective);
        var actual = cleaned.ToFullString();
        var firstDifference = expected.Split('\n')
                                      .Zip(actual.Split('\n'))
                                      .FirstOrDefault(pair => pair.First != pair.Second);

        Assert.AreEqual(firstDifference.First, firstDifference.Second, "The whitespace behind every directive must be removed, and nothing else.");
        Assert.AreEqual(expected.Length, actual.Length, "The output must hold every line of the input.");

        var ratio = largeStopwatch.Elapsed / smallStopwatch.Elapsed;
        var times = $"{largeStopwatch.Elapsed.TotalSeconds:F2} s for one file of {DirectiveCount} directives and {smallStopwatch.Elapsed.TotalSeconds:F2} s for {SmallFileCount} files of {smallFileDirectiveCount}, a ratio of {ratio:F1}";

        TestContext.WriteLine(times);

        Assert.IsLessThanOrEqualTo(MaximumTimeRatio, ratio, $"The time of the phase must grow in proportion to the number of directives: {times}.");
    }

    /// <summary>
    /// Runs the phase on every tree
    /// </summary>
    /// <param name="roots">The roots of the trees</param>
    private void CleanAll(SyntaxNode[] roots)
    {
        foreach (var root in roots)
        {
            new CleanupPhase().Execute(root, new FormattingContext("\n"), TestContext.CancellationToken);
        }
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