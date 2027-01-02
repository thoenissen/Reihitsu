using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter writes one space for every gap the rule reports next to the colon and clears the diagnostic
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon, with <c>→</c> for each tab</param>
    /// <param name="gapBehind">The whitespace behind the colon, written alike</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "", DisplayName = "No space on both sides")]
    [DataRow("  ", "  ", DisplayName = "Two spaces on both sides")]
    [DataRow("\n        ", "", DisplayName = "Line break in front and no space behind")]
    [DataRow("", "\n        ", DisplayName = "No space in front and line break behind")]
    [DataRow("→ ", " ", DisplayName = "Tab and a space in front")]
    [DataRow("\f ", " ", DisplayName = "Form feed and a space in front")]
    [DataRow("\u00A0 ", " ", DisplayName = "No-break space and a space in front")]
    [Requirement("RH6028-001")]
    [Requirement("FMT-SPACE-009")]
    public async Task VerifyFormatterWritesOneSpaceForEveryReportedGap(string gapInFront, string gapBehind)
    {
        var testData = $$"""
                         class C<T>
                             where T{{gapInFront}}{|RH6028::|}{{gapBehind}}class;
                         """;
        const string fixedData = """
                                 class C<T>
                                     where T : class;
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    #endregion // Tests
}