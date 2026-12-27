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

    /// <summary>
    /// Verifies that the formatter removes the whitespace at the end of every directive line the rule reports, also where it is
    /// part of the text of a directive's token, so its output raises no diagnostic. The whitespace at the end of a comment behind
    /// code goes as well, although the rule does not report it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("RH5602-001")]
    public async Task VerifyFormatterRemovesWhitespaceAtTheEndOfDirectiveLines()
    {
        const string testData = """
                                #if NEVER{|#0:···|}
                                #error no{|#1:··|}
                                #:package x{|#6:··|}
                                #endif // NEVER{|#2:→|}

                                class C
                                {
                                #pragma warning disable CS0169{|#3:→|}
                                    int _x; // note···
                                #warning a  b{|#4:·|}
                                #pragma foo bar{|#5:··|}
                                #pragma foo "a{|#7:·→|}
                                }
                                """;
        const string fixedData = """
                                 #if NEVER
                                 #error no
                                 #:package x
                                 #endif // NEVER

                                 class C
                                 {
                                 #pragma warning disable CS0169
                                     int _x; // note
                                 #warning a  b
                                 #pragma foo bar
                                 #pragma foo "a
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData),
                              ExpandWhitespaceMarkers(fixedData),
                              Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    #endregion // Tests
}