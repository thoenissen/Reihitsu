using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Regression tests for the time the rules that read region names take to analyze a type with many regions and many members
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RegionNameAnalysisCostTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many regions with a prescribed name in a type with as many members are analyzed in time proportional to
    /// their number, not to the number of regions times the number of members. Only the one other lower-case name is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyRegionsWithAPrescribedNameInATypeWithManyMembersAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer>(TestContext,
                                                                                                                          DocumentationMode.Parse,
                                                                                                                          500,
                                                                                                                          static size => CreateType(string.Concat(Enumerable.Range(0,
                                                                                                                                                                                   size)
                                                                                                                                                                            .Select(static index => $"#region iFoo\nvoid M{index}() {{ }}\n#endregion\n"))
                                                                                                                                                    + "#region other\n#endregion\n"),
                                                                                                                          static _ => 1,
                                                                                                                          true)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many regions with different names are compared in time proportional to their number, not to the number of
    /// their pairs. Only the last region, which repeats the name in front of it, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyRegionsWithDifferentNamesAreComparedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             2000,
                                                                                                                             static size => CreateType(string.Concat(Enumerable.Range(0,
                                                                                                                                                                                      size)
                                                                                                                                                                               .Select(static index => $"#region Region{index}\n#endregion\n"))
                                                                                                                                                       + $"#region Region{size - 1}\n#endregion\n"),
                                                                                                                             static _ => 1,
                                                                                                                             true)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many regions that each enclose an excluded branch are analyzed in time proportional to their number, not to the
    /// number of regions times the number of directives. Only the one other lower-case name is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyRegionsAroundAnExcludedBranchAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer>(TestContext,
                                                                                                                          DocumentationMode.Parse,
                                                                                                                          500,
                                                                                                                          static size => CreateTypeWithoutImplementation(string.Concat(Enumerable.Range(0,
                                                                                                                                                                                                        size)
                                                                                                                                                                                                 .Select(static index => $"#region iFoo\nvoid M{index}() {{ }}\n#if FEATURE\n#endif\n#endregion\n"))
                                                                                                                                                                         + "#region other\n#endregion\n"),
                                                                                                                          static _ => 1,
                                                                                                                          true)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that regions nested in each other around one excluded branch are analyzed in time proportional to their number, not to
    /// the sum of their lengths. Only the one other lower-case name is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyNestedRegionsAroundOneExcludedBranchAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer>(TestContext,
                                                                                                                          DocumentationMode.Parse,
                                                                                                                          500,
                                                                                                                          static size => CreateTypeWithoutImplementation(CreateNestedRegions(size)),
                                                                                                                          static _ => 1,
                                                                                                                          true)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many regions around an excluded branch whose names differ in casing are compared in time proportional to their
    /// number. Every region but the first one of each of the two names is reported as an exact repeat
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyRegionsAroundAnExcludedBranchAreComparedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             250,
                                                                                                                             static size => CreateTypeWithoutImplementation(AnalysisCostVerifier.Repeat("#region iFoo\n#if FEATURE\n#endif\n#endregion\n#region IFOO\n#if FEATURE\n#endif\n#endregion\n",
                                                                                                                                                                                                        size)),
                                                                                                                             static size => (2 * size)
                                                                                                                                            - 2,
                                                                                                                             true)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a source with a type that implements an interface <c>iFoo</c>
    /// </summary>
    /// <param name="content">Further content of the type</param>
    /// <returns>The source</returns>
    private static string CreateType(string content)
    {
        return $"interface iFoo\n{{\nvoid N();\n}}\n\nclass C : iFoo\n{{\npublic void N() {{ }}\n{content}}}\n";
    }

    /// <summary>
    /// Creates a source with a type that has the interfaces <c>iFoo</c> and <c>IFOO</c>, from which no member of it comes
    /// </summary>
    /// <param name="content">Content of the type</param>
    /// <returns>The source</returns>
    private static string CreateTypeWithoutImplementation(string content)
    {
        return $"interface iFoo\n{{\n}}\n\ninterface IFOO\n{{\n}}\n\nclass C : iFoo, IFOO\n{{\n{content}}}\n";
    }

    /// <summary>
    /// Creates regions named <c>iFoo</c> that are nested in each other around one excluded branch, each with a method of its
    /// own, and a region <c>other</c> behind them
    /// </summary>
    /// <param name="count">Number of nested regions</param>
    /// <returns>The regions</returns>
    private static string CreateNestedRegions(int count)
    {
        var openings = string.Concat(Enumerable.Range(0, count).Select(static index => $"#region iFoo\nvoid M{index}() {{ }}\n"));
        var closings = AnalysisCostVerifier.Repeat("#endregion\n", count);

        return $"{openings}#if FEATURE\n#endif\n{closings}#region other\n#endregion\n";
    }

    #endregion // Methods
}