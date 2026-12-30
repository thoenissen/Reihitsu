using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests that the cost of <see cref="RH5517FieldAttributesMustFollowPlacementRulesAnalyzer"/>, which finds the token in front of every attribute
/// list, grows in proportion to the number of members with an attribute list
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5517FieldAttributesMustFollowPlacementRulesAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// Number of fields of the smaller input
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
    /// Verifies that a type with many attributed fields, each list on a line of its own, is analyzed in time proportional to their number and that
    /// nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyAttributedFieldsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5517FieldAttributesMustFollowPlacementRulesAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseSize,
                                                                                                                               static size => $"class C\n{{\n{string.Concat(Enumerable.Range(0, size).Select(static index => $"    [A]\n    int _a{index};\n"))}}}",
                                                                                                                               static _ => 0);
    }

    #endregion // Tests
}