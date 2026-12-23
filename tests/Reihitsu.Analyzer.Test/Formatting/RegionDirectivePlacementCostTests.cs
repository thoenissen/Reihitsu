using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time the rules that decide whether a region directive lies inside an element take on many region
/// directives in one file
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RegionDirectivePlacementCostTests
{
    #region Constants

    /// <summary>
    /// The size of the base input
    /// </summary>
    private const int BaseSize = 500;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many members with a region in their parameter list and one that ends directly behind them are analyzed in time
    /// proportional to their number. Each member has its own name, because the compiler takes quadratic time to report diagnostics in
    /// members that share a signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsInManyMembersAreJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer>(TestContext,
                                                                                                                   DocumentationMode.Parse,
                                                                                                                   BaseSize,
                                                                                                                   static size => $"class C\n{{\n{string.Concat(Enumerable.Range(0, size).Select(static index => $"int M{index}(\n#region R\nint a\n#endregion\n) =>\n#region S\n1;\n#endregion\n"))}}}",
                                                                                                                   static size => 4 * size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many regions around top-level statements are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsAroundManyTopLevelStatementsAreJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer>(TestContext,
                                                                                                                   DocumentationMode.Parse,
                                                                                                                   BaseSize,
                                                                                                                   static size => AnalysisCostVerifier.Repeat("#region R\nM();\n#endregion\n",
                                                                                                                                                              size),
                                                                                                                   static size => 2 * size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that regions nested deeply in each other, which start in one member and end directly behind it, are analyzed in
    /// time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DeeplyNestedRegionsThatEndBehindAMemberAreJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer>(TestContext,
                                                                                                                   DocumentationMode.Parse,
                                                                                                                   BaseSize,
                                                                                                                   static size => $"class C\n{{\nint M() =>\n{AnalysisCostVerifier.Repeat("#region R\n", size)}1;\n{AnalysisCostVerifier.Repeat("#endregion\n", size)}}}",
                                                                                                                   static size => 2 * size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the alignment rule skips many regions with a directive inside a member in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AlignmentOfRegionsAroundManyMembersWithARegionIsJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer>(TestContext,
                                                                                                                                DocumentationMode.Parse,
                                                                                                                                BaseSize,
                                                                                                                                static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("#region R\nint M() =>\n#region S\n1;\n#endregion\n#endregion\n", size)}}}",
                                                                                                                                static size => 0)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}