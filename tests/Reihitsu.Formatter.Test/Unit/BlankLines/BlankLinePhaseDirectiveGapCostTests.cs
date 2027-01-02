using System.Diagnostics;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.BlankLines;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.BlankLines;

/// <summary>
/// Tests that the time <see cref="BlankLinePhase"/> takes for the gap between two members does not grow with the square of the
/// number of directives in it, whether it inserts no blank line there or one for every pair of directives. Each test compares one
/// large file with small files that hold the same number of directives in total, run right before it. The comparison is a ratio,
/// never an absolute budget, so a slow or loaded machine slows both sides. It uses the shortest of several measurements of each
/// side, so a pause during one of them neither fails the test nor hides a cost that grows too fast
/// </summary>
[TestClass]
public class BlankLinePhaseDirectiveGapCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The line of a restoring directive
    /// </summary>
    private const string RestoringDirective = "#pragma warning restore CA1822\n";

    /// <summary>
    /// The line of a switching directive
    /// </summary>
    private const string SwitchingDirective = "#pragma warning disable CA1801\n";

    /// <summary>
    /// The number of pairs of a restoring and a switching directive below one comment in the large file, and in all small files
    /// together
    /// </summary>
    private const int PairCountBelowComment = 40000;

    /// <summary>
    /// The number of pairs of a restoring and a switching directive without a comment above them in the large file, and in all
    /// small files together. It is smaller, because an insertion that copies the whole gap takes seconds at this size already
    /// </summary>
    private const int PairCountWithoutComment = 4000;

    /// <summary>
    /// The number of small files
    /// </summary>
    private const int SmallFileCount = 100;

    /// <summary>
    /// The largest accepted ratio between the time for the large file and the time for all small files. A walk linear in the
    /// number of directives gives about one; a cost with the square of their number, such as a search back to the comment for every
    /// directive or a copy of the gap for every inserted blank line, approaches <see cref="SmallFileCount"/>
    /// </summary>
    private const double MaximumTimeRatio = 7;

    /// <summary>
    /// The number of measurements of each side, of which the shortest counts
    /// </summary>
    private const int MeasurementCount = 3;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that the time for many directives below one comment grows in proportion to their number, and that the comment keeps
    /// all of them together
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    public void ManyDirectivesBelowOneCommentArePlacedAtLinearCost()
    {
        AssertLinearCost(PairCountBelowComment,
                         static pairCount => CreateClass("\n    // c\n", RestoringDirective + SwitchingDirective, pairCount),
                         static pairCount => CreateClass("\n    // c\n", RestoringDirective + SwitchingDirective, pairCount));
    }

    /// <summary>
    /// Verifies that the time for many alternating restoring and switching directives grows in proportion to their number, although
    /// every restoring directive gets a blank line behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    public void ManyAlternatingDirectivesAreSeparatedAtLinearCost()
    {
        AssertLinearCost(PairCountWithoutComment,
                         static pairCount => CreateClass(string.Empty, RestoringDirective + SwitchingDirective, pairCount),
                         static pairCount => CreateClass(string.Empty, RestoringDirective + "\n" + SwitchingDirective, pairCount));
    }

    /// <summary>
    /// Creates a class with two methods and, between them, repeated pairs of a restoring and a switching directive
    /// </summary>
    /// <param name="textAbovePairs">The text between the first method and the pairs</param>
    /// <param name="pair">The text of one pair</param>
    /// <param name="pairCount">The number of pairs</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateClass(string textAbovePairs, string pair, int pairCount)
    {
        var pairs = string.Concat(Enumerable.Repeat(pair, pairCount));

        return $"class C\n{{\n    void M()\n    {{\n    }}\n{textAbovePairs}{pairs}    void N()\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Verifies that the phase gives the expected text for one large file, and that it takes about as long for that file as for
    /// small files that hold the same number of pairs in total
    /// </summary>
    /// <param name="pairCount">The number of pairs in the large file, and in all small files together</param>
    /// <param name="createSource">Creates the input with the specified number of pairs</param>
    /// <param name="createExpected">Creates the expected text for the specified number of pairs</param>
    private void AssertLinearCost(int pairCount, Func<int, string> createSource, Func<int, string> createExpected)
    {
        var smallFilePairCount = pairCount / SmallFileCount;
        var largeRoot = Parse(createSource(pairCount));
        var smallRoots = Enumerable.Range(0, SmallFileCount)
                                   .Select(_ => Parse(createSource(smallFilePairCount)))
                                   .ToArray();

        // The runtime compiles the phase during the first pass over the small files, so that pass is not a measured one
        ExecuteAll(smallRoots);

        var smallTime = TimeSpan.MaxValue;
        var largeTime = TimeSpan.MaxValue;
        var result = largeRoot;

        for (var measurement = 0; measurement < MeasurementCount; measurement++)
        {
            var smallStopwatch = Stopwatch.StartNew();

            ExecuteAll(smallRoots);

            smallStopwatch.Stop();

            var largeStopwatch = Stopwatch.StartNew();

            result = Execute(largeRoot);

            largeStopwatch.Stop();

            smallTime = smallStopwatch.Elapsed < smallTime ? smallStopwatch.Elapsed : smallTime;
            largeTime = largeStopwatch.Elapsed < largeTime ? largeStopwatch.Elapsed : largeTime;
        }

        Assert.IsTrue(string.Equals(createExpected(pairCount), result.ToFullString(), StringComparison.Ordinal),
                      "The phase must place the blank lines of the large file as specified.");

        var ratio = largeTime / smallTime;
        var times = $"{largeTime.TotalSeconds:F3} s for one file of {pairCount} pairs and {smallTime.TotalSeconds:F3} s for {SmallFileCount} files of {smallFilePairCount}, a ratio of {ratio:F1}";

        TestContext.WriteLine(times);

        Assert.IsLessThanOrEqualTo(MaximumTimeRatio, ratio, $"The time of the phase must grow in proportion to the number of directives: {times}.");
    }

    /// <summary>
    /// Runs the phase on a tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>The root the phase returns</returns>
    private SyntaxNode Execute(SyntaxNode root)
    {
        return new BlankLinePhase().Execute(root, new FormattingContext("\n"), TestContext.CancellationToken);
    }

    /// <summary>
    /// Runs the phase on every tree
    /// </summary>
    /// <param name="roots">The roots of the trees</param>
    private void ExecuteAll(SyntaxNode[] roots)
    {
        foreach (var root in roots)
        {
            Execute(root);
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