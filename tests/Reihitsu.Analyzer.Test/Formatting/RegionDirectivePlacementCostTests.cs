using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time the rules that read the places of region directives take: on many region directives or many types
/// in one file, and on a region directive in front of a deeply nested construct. The rules share
/// <see cref="Reihitsu.Core.RegionDirectiveUtilities"/>, so one rule per input stands for all that read the same helper of it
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

    /// <summary>
    /// Verifies that a region directly in front of a long left-nested expression is judged in time proportional to the depth of the expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionInFrontOfADeepExpressionIsJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer>(TestContext,
                                                                                                                   DocumentationMode.Parse,
                                                                                                                   2 * BaseSize,
                                                                                                                   static size => $"class C\n{{\nint a =\n#region R\n1{AnalysisCostVerifier.Repeat("+1", size)}\n#endregion\n;\n}}",
                                                                                                                   static size => 2)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a region directly in front of a long call chain in a method body is judged in time proportional to the length of the
    /// chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionInFrontOfALongCallChainIsJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer>(TestContext,
                                                                                                                   DocumentationMode.Parse,
                                                                                                                   BaseSize,
                                                                                                                   static size => $"class C\n{{\nvoid M()\n{{\n#region R\nx{AnalysisCostVerifier.Repeat(".M()", size)};\n#endregion\n}}\n}}",
                                                                                                                   static size => 2)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a region between two members, directly in front of a type name with many parts, is judged in time proportional to the
    /// number of parts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionInFrontOfAMemberWithALongTypeNameIsJudgedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7303DoNotPlaceRegionsWithinElementsAnalyzer>(TestContext,
                                                                                                                   DocumentationMode.Parse,
                                                                                                                   BaseSize,
                                                                                                                   static size => $"class C\n{{\n#region R\nN{AnalysisCostVerifier.Repeat(".N", size)} a;\n#endregion\n}}",
                                                                                                                   static size => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the regions of a type are read in time proportional to the depth of an expression one of them stands directly in
    /// front of
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsOfATypeWithADeepExpressionAreReadInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>(TestContext,
                                                                                                                                 DocumentationMode.Parse,
                                                                                                                                 3 * BaseSize,
                                                                                                                                 static size => $"class C\n{{\n#region R\n#endregion\n#region R\n#endregion\nint a =\n#region S\n1{AnalysisCostVerifier.Repeat("+1", size)}\n#endregion\n;\n}}",
                                                                                                                                 static size => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the regions of many types are read in time proportional to their number when a region of each type ends behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>(TestContext,
                                                                                                                                 DocumentationMode.Parse,
                                                                                                                                 BaseSize / 4,
                                                                                                                                 static size => $"namespace N\n{{\n{string.Concat(Enumerable.Range(0, size).Select(static index => $"class C{index}\n{{\n#region R\n#endregion\n#region R\n#endregion\n#region S\nint a;\n}}\n#endregion\n"))}}}",
                                                                                                                                 static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the regions of many types among many namespaces at the top level of a file are read in time proportional to the number of
    /// types and namespaces. The namespaces make the file long at a low cost of their own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsOfManyTypesAtTheTopLevelAreReadInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>(TestContext,
                                                                                                                                 DocumentationMode.Parse,
                                                                                                                                 BaseSize,
                                                                                                                                 static size => $"{AnalysisCostVerifier.Repeat("namespace N\n{\n}\n", 8 * size)}{string.Concat(Enumerable.Range(0, size).Select(static index => $"class C{index}\n{{\n#region R\n#endregion\n#region R\n#endregion\n}}\n"))}",
                                                                                                                                 static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the regions of many types behind many top-level statements are read in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsOfManyTypesBehindTopLevelStatementsAreReadInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>(TestContext,
                                                                                                                                 DocumentationMode.Parse,
                                                                                                                                 BaseSize,
                                                                                                                                 static size => $"{AnalysisCostVerifier.Repeat("M();\n", 8 * size)}{string.Concat(Enumerable.Range(0, size).Select(static index => $"class C{index}\n{{\n#region R\n#endregion\n#region R\n#endregion\n}}\n"))}",
                                                                                                                                 static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many empty regions between members are found in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task EmptyRegionsBetweenManyMembersAreFoundInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7310EmptyRegionsShouldBeRemovedAnalyzer>(TestContext,
                                                                                                               DocumentationMode.Parse,
                                                                                                               BaseSize,
                                                                                                               static size => $"class C\n{{\n{string.Concat(Enumerable.Range(0, size).Select(static index => $"#region R\n#endregion\nint a{index};\n"))}}}",
                                                                                                               static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many regions that each hold a member are found not to be empty in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegionsAroundManyMembersAreFoundNotEmptyInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7310EmptyRegionsShouldBeRemovedAnalyzer>(TestContext,
                                                                                                               DocumentationMode.Parse,
                                                                                                               2 * BaseSize,
                                                                                                               static size => $"class C\n{{\n{string.Concat(Enumerable.Range(0, size).Select(static index => $"#region R\nint a{index};\n#endregion\n"))}}}",
                                                                                                               static size => 0)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}