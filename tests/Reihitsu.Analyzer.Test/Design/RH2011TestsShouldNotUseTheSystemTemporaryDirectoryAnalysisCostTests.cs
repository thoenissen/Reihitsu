using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Tests for the time <see cref="RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer"/> takes to analyze a test project
/// with many uses or with a deeply nested one, by the measuring policy of <see cref="LinearCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// A call of a listed method
    /// </summary>
    private const string Use = "System.IO.Path.GetTempPath()";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many uses in one method are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UsesInOneMethodAreAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(500,
                                  static size => $"class C\n{{\nvoid M()\n{{\n{AnalysisCostVerifier.Repeat($"{Use};\n", size)}}}\n}}",
                                  static size => size);
    }

    /// <summary>
    /// Verifies that a use inside nested calls is analyzed in time proportional to the depth of the calls
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UseInsideNestedCallsIsAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(50,
                                  static size => $"class C\n{{\nstring N(string value) => value;\nstring M() => {AnalysisCostVerifier.Repeat("N(\n", size)}{Use}{new string(')', size)};\n}}",
                                  static _ => 1);
    }

    /// <summary>
    /// Verifies that a use at the start of a chain of calls is analyzed in time proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UseAtTheStartOfACallChainIsAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(200,
                                  static size => $"class C\n{{\nstring M() => {Use}{AnalysisCostVerifier.Repeat("\n.Trim()", size)};\n}}",
                                  static _ => 1);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts the number of diagnostics of a source in a test project and that the time of the analysis grows with its size
    /// </summary>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="createSource">Creates the source of the given size</param>
    /// <param name="getExpectedCount">Gets the number of diagnostics of a source of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertGrowsLinearly(int baseSize, Func<int, string> createSource, Func<int, int> getExpectedCount)
    {
        await AnalysisCostVerifier.AssertTestProjectAnalysisGrowsLinearlyAsync<RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer>(TestContext,
                                                                                                                                           DocumentationMode.Parse,
                                                                                                                                           baseSize,
                                                                                                                                           createSource,
                                                                                                                                           getExpectedCount)
                                  .ConfigureAwait(false);
    }

    #endregion // Methods
}