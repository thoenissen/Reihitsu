using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5602CodeMustNotContainTrailingWhitespaceAnalyzer"/>
/// </summary>
[TestClass]
public class RH5602CodeMustNotContainTrailingWhitespaceFormatterTests : FormatterTestsBase<RH5602CodeMustNotContainTrailingWhitespaceAnalyzer>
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
                                    void Method()
                                    {
                                        var value = 0;{|#0:    |}
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var value = 0;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind a string literal at the end of its line is reported, and that the formatter
    /// removes it and clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    public async Task VerifyFormatterRemovesWhitespaceBehindAStringLiteral()
    {
        const string testData = """
                                class C
                                {
                                    string s = "a";{|#0:··|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = "a";
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData),
                              fixedData,
                              Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests
}