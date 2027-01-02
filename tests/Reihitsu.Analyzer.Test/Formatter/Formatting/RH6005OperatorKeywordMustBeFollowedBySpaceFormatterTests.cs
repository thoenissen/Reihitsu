using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer"/>
/// </summary>
[TestClass]
public class RH6005OperatorKeywordMustBeFollowedBySpaceFormatterTests : FormatterTestsBase<RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static TestClass {|#0:operator|}+(TestClass left, TestClass right) => left;
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public static TestClass operator +(TestClass left, TestClass right)
                                     {
                                         return left;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter writes one space for every gap the rule reports behind the keyword and clears the diagnostic
    /// </summary>
    /// <param name="gap">The whitespace behind the keyword, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", DisplayName = "Two spaces")]
    [DataRow("→", DisplayName = "Tab")]
    [DataRow("\f", DisplayName = "Form feed")]
    [DataRow("\u00A0", DisplayName = "No-break space")]
    [Requirement("RH6005-001")]
    [Requirement("FMT-SPACE-012")]
    public async Task VerifyFormatterWritesOneSpaceForEveryReportedGap(string gap)
    {
        var testData = $$"""
                         class C
                         {
                             public static C {|RH6005:operator|}{{gap}}+(C a, C b)
                             {
                                 return a;
                             }
                         }
                         """;
        const string fixedData = """
                                 class C
                                 {
                                     public static C operator +(C a, C b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    #endregion // Tests
}