using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6021ColonsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6021ColonsMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6021ColonsMustBeSpacedCorrectlyAnalyzer>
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
                                internal class TestClass{|#0::|}System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass : System.IDisposable
                                 {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter's output for a constructor-initializer colon directly followed by a documentation comment
    /// gets one space between them, and that neither the source nor the output raises a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    [Requirement("FMT-SPACE-046")]
    public async Task VerifyFormatterOutputWithStrayDocumentationCommentBehindColonIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C()
                                        :/// x
                                            base(1)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class B
                                 {
                                     public B(int a)
                                     {
                                     }
                                 }

                                 internal class C : B
                                 {
                                     public C()
                                         : /// x
                                             base(1)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter writes one space for every gap the rule reports next to the colon and clears the diagnostic
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon, with <c>→</c> for each tab</param>
    /// <param name="gapBehind">The whitespace behind the colon, written alike</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "  ", DisplayName = "Two spaces on both sides")]
    [DataRow("→ ", " ", DisplayName = "Tab and a space in front")]
    [DataRow("\f ", " ", DisplayName = "Form feed and a space in front")]
    [DataRow("\u00A0 ", " ", DisplayName = "No-break space and a space in front")]
    [Requirement("RH6021-001")]
    [Requirement("FMT-SPACE-009")]
    public async Task VerifyFormatterWritesOneSpaceForEveryReportedGap(string gapInFront, string gapBehind)
    {
        var testData = $$"""
                         class B;

                         class C{{gapInFront}}{|RH6021::|}{{gapBehind}}B;
                         """;
        const string fixedData = """
                                 class B;

                                 class C : B;
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    #endregion // Tests
}