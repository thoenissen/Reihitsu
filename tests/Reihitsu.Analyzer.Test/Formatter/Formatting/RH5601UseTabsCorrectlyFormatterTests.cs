using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5601UseTabsCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5601UseTabsCorrectlyFormatterTests : FormatterTestsBase<RH5601UseTabsCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        var testData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}{{|#0:\t|}}void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}}}";
        var fixedData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}}}";

        await VerifyFormatter(testData, fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter converts a tab used as the gap before a trailing comment, a position no
    /// other phase normalizes, and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesTabBeforeTrailingComment()
    {
        var testData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}        var x = 1;{{|#0:\t|}}// comment{Environment.NewLine}    }}{Environment.NewLine}}}";
        var fixedData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}        var x = 1;    // comment{Environment.NewLine}    }}{Environment.NewLine}}}";

        await VerifyFormatter(testData, fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter converts a tab used as the keyword gap inside a #pragma directive, a
    /// position the token-level cleanup pass cannot reach directly since directive trivia is structured,
    /// and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesTabInsidePragmaDirective()
    {
        var testData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}#pragma{{|#0:\t|}}warning disable CS0168{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}#pragma warning restore CS0168{Environment.NewLine}}}";
        var fixedData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}#pragma    warning disable CS0168{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}#pragma warning restore CS0168{Environment.NewLine}}}";

        await VerifyFormatter(testData, fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the tab in the closing line of an interpolated multi-line raw string is not reported, and that the
    /// formatter aligns the closing marker under the opening quotes, counting the tab as one column, and writes the tab as a
    /// space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-002")]
    [Requirement("FMT-RAW-001")]
    [Requirement("FMT-RAW-010")]
    public async Task VerifyFormatterWritesTheClosingLineTabOfAnInterpolatedRawStringAsASpaceAndItIsNotReported()
    {
        const string testData = """"
                                class C
                                {
                                    string s = $"""
                                                →a
                                                →""";
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string s = $"""
                                                 a
                                                 """;
                                 }
                                 """";

        await VerifyFormatter(testData.Replace("→", "\t"), fixedData.Replace("→", "\t"));
    }

    /// <summary>
    /// Verifies that the formatter replaces a tab in front of a delimited documentation comment before it aligns the wrapped
    /// chain link behind it, clears the diagnostic, and stays stable on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-TAB-001")]
    public async Task VerifyFormatterAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass()
    {
        const string testData = """
                                class C
                                {
                                    void M(string a)
                                    {
                                        var x = a{|#0:→|}/** c */.Trim()
                                .ToUpper();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(string a)
                                     {
                                         var x = a /** c */.Trim()
                                                           .ToUpper();
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData.Replace("→", "\t"), fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tab behind a string literal is reported, and that the formatter replaces it and clears the
    /// diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    public async Task VerifyFormatterFixesTabBehindAStringLiteral()
    {
        const string testData = """
                                class C
                                {
                                    string f = "a"{|#0:→|}+ "b";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string f = "a" + "b";
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter writes four spaces for a tab in front of a later line of a <c>///</c> comment that starts behind
    /// code and documents nothing, behind a statement and behind a member, and clears the diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("FMT-TAB-001")]
    [Requirement("FMT-DOC-003")]
    public async Task VerifyFormatterFixesTabInFrontOfALaterLineOfACommentBehindCodeThatDocumentsNothing()
    {
        const string testData = """
                                class C
                                {
                                    int _a; /// one
                                {|RH5601:→|}/// two

                                    // x
                                    /// <summary>
                                    /// S
                                    /// </summary>
                                    int _b;

                                    void M(int a)
                                    {
                                        a++; /// one
                                {|RH5601:→|}/// two
                                        a--;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a; /// one
                                     /// two

                                     // x
                                     /// <summary>
                                     /// S
                                     /// </summary>
                                     int _b;

                                     void M(int a)
                                     {
                                         a++; /// one
                                     /// two
                                         a--;
                                     }
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    #endregion // Tests
}