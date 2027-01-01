using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Regression tests for the cost of <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer"/> on many
/// declarations with a semicolon behind their closing brace, next to each other, by the measuring policy of
/// <see cref="AnalysisCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of classes next to each other in the base input
    /// </summary>
    private const int BaseCount = 250;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many classes next to each other whose semicolons are not reported, because each holds a conditional
    /// directive, are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyClassesWithAConditionalDirectiveAreAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(static size => string.Concat(Enumerable.Range(0, size)
                                                                         .Select(static index => $"class C{index}\n{{\n#if X\n    int _x;\n#endif\n}};\n")),
                                  static _ => 0);
    }

    /// <summary>
    /// Verifies that many classes next to each other with a directive of no conditional group inside are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyClassesWithAPragmaDirectiveAreAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(static size => string.Concat(Enumerable.Range(0, size)
                                                                         .Select(static index => $"class C{index}\n{{\n#pragma warning disable CS0169\n    int _x;\n}};\n")),
                                  static size => size);
    }

    /// <summary>
    /// Verifies that many classes next to each other with a conditional group around each semicolon are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyClassesWithAConditionalGroupAroundTheSemicolonAreAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(static size => string.Concat(Enumerable.Range(0, size)
                                                                         .Select(static index => $"class C{index}\n{{\n    int _x;\n}}\n#if !X\n;\n#endif\n")),
                                  static size => size);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts the number of diagnostics and that the time of the analysis grows in proportion to the size of the input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <param name="getExpectedCount">Gets the number of diagnostics of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertGrowsLinearly(Func<int, string> createSource, Func<int, int> getExpectedCount)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer>(TestContext,
                                                                                                                                          DocumentationMode.Parse,
                                                                                                                                          BaseCount,
                                                                                                                                          createSource,
                                                                                                                                          getExpectedCount);
    }

    #endregion // Methods
}