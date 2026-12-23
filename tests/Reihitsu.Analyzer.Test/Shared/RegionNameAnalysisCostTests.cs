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

    #endregion // Methods
}