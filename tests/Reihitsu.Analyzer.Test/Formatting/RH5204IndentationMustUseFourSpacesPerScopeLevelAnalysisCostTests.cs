using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer"/> takes to analyze a file,
/// along the length of the call chain a statement starts with, the number of attribute lists in front of a member, and the
/// number of comment lines in a run
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5204IndentationMustUseFourSpacesPerScopeLevelAnalysisCostTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a statement that starts with a long chain of calls, each on its own line and nested one level deeper than the next one, is analyzed in time proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task StatementThatStartsWithALongWrappedChainIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             250,
                                                                                                                             static size => $"class C\n{{\n    C M(C c)\n    {{\n      c{AnalysisCostVerifier.Repeat(".M(null)\n", size)};\n    }}\n}}",
                                                                                                                             static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a member behind many attribute lists is analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task MemberBehindManyAttributeListsIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             500,
                                                                                                                             static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("  [A]\n", size)}  int _a;\n}}",
                                                                                                                             static size => size + 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a long run of comment lines above a type and another one at the end of the file are analyzed in time proportional to their length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LongRunsOfCommentLinesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             1000,
                                                                                                                             static size => $"{AnalysisCostVerifier.Repeat("// c\n", size)}  // c\nclass C\n{{\n}}\n{AnalysisCostVerifier.Repeat("// c\n", size)}",
                                                                                                                             static _ => 1)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}