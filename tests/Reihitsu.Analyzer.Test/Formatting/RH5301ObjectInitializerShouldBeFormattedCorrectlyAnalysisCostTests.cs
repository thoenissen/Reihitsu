using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer"/> takes with the number of
/// members of an assigned initializer and with the nesting depth of assigned initializers, measured by the policy of
/// <see cref="LinearCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalysisCostTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that an assigned initializer with many members on the line of its opening brace is analyzed in time proportional to
    /// the number of members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyMembersOnOneLineAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                                   DocumentationMode.Parse,
                                                                                                                                   1000,
                                                                                                                                   static size => $"class C\n{{\n    void M()\n    {{\n        var a = new C\n                {{\n                    Inner = {{ {AnalysisCostVerifier.Repeat("[0] = 1, ", size)}\n                            }}\n                }};\n    }}\n}}\n",
                                                                                                                                   static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that misaligned assigned initializers inside each other are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DeeplyNestedAssignedInitializersAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                                   DocumentationMode.Parse,
                                                                                                                                   50,
                                                                                                                                   static size => $"class C\n{{\n    void M()\n    {{\n        var a = new C\n                {{\n{AnalysisCostVerifier.Repeat("Inner = {\n", size)}{AnalysisCostVerifier.Repeat("}\n", size)}                }};\n    }}\n}}\n",
                                                                                                                                   static size => size)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}