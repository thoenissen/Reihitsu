using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the time <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer"/> and
/// <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer"/> take on a wrapped list with many elements
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class WrappedListAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of elements of the base input
    /// </summary>
    private const int BaseSize = 2000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a collection expression with many elements is analyzed in time proportional to their number
    /// </summary>
    /// <param name="element">The text of each element, with the separator behind it</param>
    /// <param name="last">The text behind the last separator</param>
    /// <param name="expectedCount">The number of diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    1,\n", "    2\n", 0, DisplayName = "Every element in its place")]
    [DataRow("    /* c */ 1,\n", "    2\n", 0, DisplayName = "A comment starts the line of every element")]
    [DataRow("1, ", "2\n", 1, DisplayName = "Every element on one line")]
    public async Task ACollectionExpressionWithManyElementsIsAnalyzedInLinearTime(string element, string last, int expectedCount)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                                       DocumentationMode.Parse,
                                                                                                                                       BaseSize,
                                                                                                                                       size => $"class C\n{{\nobject _a =\n[\n{AnalysisCostVerifier.Repeat(element, size)}{last}];\n}}",
                                                                                                                                       _ => expectedCount)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a list pattern with many inner patterns is analyzed in time proportional to their number
    /// </summary>
    /// <param name="element">The text of each element, with the separator behind it</param>
    /// <param name="last">The text behind the last separator</param>
    /// <param name="expectedCount">The number of diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    1,\n", "    2\n", 0, DisplayName = "Every element in its place")]
    [DataRow("    /* c */ 1,\n", "    2\n", 0, DisplayName = "A comment starts the line of every element")]
    [DataRow("1, ", "2\n", 1, DisplayName = "Every element on one line")]
    public async Task AListPatternWithManyInnerPatternsIsAnalyzedInLinearTime(string element, string last, int expectedCount)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                              DocumentationMode.Parse,
                                                                                                                              BaseSize,
                                                                                                                              size => $"class C\n{{\nbool _a = _b is\n[\n{AnalysisCostVerifier.Repeat(element, size)}{last}];\n}}",
                                                                                                                              _ => expectedCount)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}