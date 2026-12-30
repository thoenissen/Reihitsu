using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Tests for the time <see cref="RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer"/> takes to analyze a long list
/// of data rows, by the measuring policy of <see cref="LinearCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of data rows of the base input
    /// </summary>
    private const int BaseLength = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many data rows on one method are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RowsOfOneMethodAreAnalyzedInLinearTime()
    {
        await AssertGrowsLinearly(static size => $"class C\n{{\n{CreateRows(size)}void M(int value) {{ }}\n}}");
    }

    /// <summary>
    /// Verifies that many data rows on one part of a partial method are analyzed in time proportional to their number, on
    /// either part
    /// </summary>
    /// <param name="onDefiningPart">Whether the defining part carries the rows; otherwise the implementing part does</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(true, DisplayName = "Defining part")]
    [DataRow(false, DisplayName = "Implementing part")]
    public async Task RowsOfOnePartAreAnalyzedInLinearTime(bool onDefiningPart)
    {
        await AssertGrowsLinearly(size =>
                                  {
                                      var rows = CreateRows(size);

                                      return $"partial class C\n{{\n{(onDefiningPart ? rows : string.Empty)}public partial void M(int value);\n"
                                             + $"{(onDefiningPart ? string.Empty : rows)}public partial void M(int value) {{ }}\n}}";
                                  });
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates data rows, one per line
    /// </summary>
    /// <param name="count">Number of data rows</param>
    /// <returns>The attribute lists</returns>
    private static string CreateRows(int count)
    {
        return AnalysisCostVerifier.Repeat("[Microsoft.VisualStudio.TestTools.UnitTesting.DataRow(1)]\n", count);
    }

    /// <summary>
    /// Asserts that the one method of a source is reported and that the time of the analysis grows with the number of data rows
    /// </summary>
    /// <param name="createSource">Creates the source with the given number of data rows</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertGrowsLinearly(Func<int, string> createSource)
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             BaseLength,
                                                                                                                             createSource,
                                                                                                                             static _ => 1,
                                                                                                                             true)
                                  .ConfigureAwait(false);
    }

    #endregion // Methods
}