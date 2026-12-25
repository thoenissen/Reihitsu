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
/// number of directives in it when all of them stand below one comment. The test compares one large file with small files that
/// hold the same number of directives in total, run right before it. The comparison is a ratio, never an absolute budget, so a
/// slow or loaded machine slows both sides
/// </summary>
[TestClass]
public class BlankLinePhaseDirectiveGapCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The number of pairs of a restoring and a switching directive in the gap of the large file, and in all small files together
    /// </summary>
    private const int PairCount = 40000;

    /// <summary>
    /// The number of small files
    /// </summary>
    private const int SmallFileCount = 100;

    /// <summary>
    /// The largest accepted ratio between the time for the large file and the time for all small files. A walk linear in the
    /// number of directives gives about one; a cost with the square of their number, such as a search back to the comment for every
    /// directive, approaches <see cref="SmallFileCount"/>
    /// </summary>
    private const double MaximumTimeRatio = 7;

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
        const int smallFilePairCount = PairCount / SmallFileCount;

        var largeSource = CreateClass(PairCount);
        var largeRoot = Parse(largeSource);
        var smallRoots = Enumerable.Range(0, SmallFileCount)
                                   .Select(_ => Parse(CreateClass(smallFilePairCount)))
                                   .ToArray();

        // The runtime compiles the phase during the first pass over the small files, so that pass is not the measured one
        ExecuteAll(smallRoots);

        var smallStopwatch = Stopwatch.StartNew();

        ExecuteAll(smallRoots);

        smallStopwatch.Stop();

        var largeStopwatch = Stopwatch.StartNew();
        var result = Execute(largeRoot);

        largeStopwatch.Stop();

        Assert.IsTrue(string.Equals(largeSource, result.ToFullString(), StringComparison.Ordinal),
                      "No blank line may be inserted below the comment.");

        var ratio = largeStopwatch.Elapsed / smallStopwatch.Elapsed;
        var times = $"{largeStopwatch.Elapsed.TotalSeconds:F2} s for one file of {PairCount} pairs and {smallStopwatch.Elapsed.TotalSeconds:F2} s for {SmallFileCount} files of {smallFilePairCount}, a ratio of {ratio:F1}";

        TestContext.WriteLine(times);

        Assert.IsLessThanOrEqualTo(MaximumTimeRatio, ratio, $"The time of the phase must grow in proportion to the number of directives: {times}.");
    }

    /// <summary>
    /// Creates a class with two methods and, between them, a comment with pairs of a restoring and a switching directive below it
    /// </summary>
    /// <param name="pairCount">The number of pairs</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateClass(int pairCount)
    {
        var pairs = Enumerable.Repeat("#pragma warning restore CA1822\n#pragma warning disable CA1801\n", pairCount);

        return $"class C\n{{\n    void M()\n    {{\n    }}\n\n    // c\n{string.Concat(pairs)}    void N()\n    {{\n    }}\n}}";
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