using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer"/> takes to compare the top-level statements of a file, measured as
/// <see cref="AnalysisCostVerifier"/> states
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of lines with two top-level statements of the base input
    /// </summary>
    private const int BaseSize = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many top-level statements are analyzed in time proportional to their number. The second one on each line is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyTopLevelStatementsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer>(TestContext,
                                                                                                                                     DocumentationMode.Parse,
                                                                                                                                     BaseSize,
                                                                                                                                     static size => $"int a = 0;\n{AnalysisCostVerifier.Repeat("a++; a--;\n", size)}",
                                                                                                                                     static size => size);
    }

    #endregion // Tests
}