using System.Diagnostics;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline.Cleanup;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Cleanup;

/// <summary>
/// Tests that the time <see cref="CleanupPhase"/> takes to remove the whitespace at the end of directive lines does not grow with
/// the square of the number of directives, whether they stand in front of one token or each in front of a token of its own
/// </summary>
[TestClass]
public class CleanupPhaseDirectiveLineEndCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The number of directive lines of a large file
    /// </summary>
    private const int DirectiveCount = 20000;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The time the phase may take for a large file. A walk linear in the number of directives stays far below it, and a
    /// replacement whose cost grows with the square of the number of directives takes far longer
    /// </summary>
    private static readonly TimeSpan _budget = TimeSpan.FromSeconds(5);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that many directives in front of one token lose the whitespace at the end of their lines within the budget
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void ManyDirectivesInFrontOfOneTokenAreCleanedWithinBudget()
    {
        AssertCleanedWithinBudget(string.Empty);
    }

    /// <summary>
    /// Verifies that many directives, each in front of a member of its own, lose the whitespace at the end of their lines within
    /// the budget
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void ManyDirectivesInFrontOfAMemberEachAreCleanedWithinBudget()
    {
        AssertCleanedWithinBudget("    int _x;\n");
    }

    /// <summary>
    /// Asserts that the phase removes the whitespace behind every directive of a large class within the budget
    /// </summary>
    /// <param name="linesBehindDirective">The lines behind each directive, with LF line endings</param>
    private void AssertCleanedWithinBudget(string linesBehindDirective)
    {
        var input = CreateClass("   ");
        var expected = CreateClass(string.Empty);
        var root = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);

        var stopwatch = Stopwatch.StartNew();
        var actual = CleanupPhase.Execute(root, TestContext.CancellationToken).ToFullString();

        stopwatch.Stop();

        var firstDifference = expected.Split('\n')
                                      .Zip(actual.Split('\n'))
                                      .FirstOrDefault(pair => pair.First != pair.Second);

        Assert.AreEqual(firstDifference.First, firstDifference.Second, "The whitespace behind every directive must be removed, and nothing else.");
        Assert.AreEqual(expected.Length, actual.Length, "The output must hold every line of the input.");
        Assert.IsLessThanOrEqualTo(_budget, stopwatch.Elapsed, $"The phase must stay within {_budget.TotalSeconds} s; it took {stopwatch.Elapsed.TotalSeconds:F2} s.");

        string CreateClass(string whitespace)
        {
            var lines = Enumerable.Range(0, DirectiveCount)
                                  .Select(index => $"{(index % 2 == 0 ? "#pragma warning disable CS0169" : "#warning a")}{whitespace}\n{linesBehindDirective}");

            return $"class C\n{{\n{string.Concat(lines)}}}";
        }
    }

    #endregion // Methods
}