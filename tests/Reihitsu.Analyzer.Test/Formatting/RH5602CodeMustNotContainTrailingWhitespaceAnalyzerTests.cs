using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5602CodeMustNotContainTrailingWhitespaceAnalyzer"/> and <see cref="RH5602CodeMustNotContainTrailingWhitespaceCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests : BatchCodeFixTestsBase<RH5602CodeMustNotContainTrailingWhitespaceAnalyzer, RH5602CodeMustNotContainTrailingWhitespaceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that lines without trailing whitespace do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenTrailingWhitespaceIsAbsent()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var value = 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-003")]
    [Requirement("RH5602-004")]
    public async Task VerifyTrailingWhitespaceIsDetectedAndFixed()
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

        await Verify(testData, fixedData, Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that trailing whitespace inside raw strings does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-002")]
    public async Task VerifyRawStringsDoNotProduceDiagnostics()
    {
        const string testData = """"
                                internal class TestClass
                                {
                                    string Property => """
                                                       value    
                                                       """;
                                }
                                """";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace inside verbatim strings does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-002")]
    public async Task VerifyVerbatimStringsDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Property => @"Value    
                                Another";
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace inside a single-line comment does not produce diagnostics, since the
    /// whitespace is part of the comment trivia's own text and no formatter phase can remove it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForTrailingWhitespaceInSingleLineComment()
    {
        const string testData = "internal class TestClass\r\n{\r\n    // note \r\n    void Method()\r\n    {\r\n    }\r\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace on an interior line of a multi-line comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForTrailingWhitespaceInMultiLineComment()
    {
        const string testData = "internal class TestClass\r\n{\r\n    void Method()\r\n    {\r\n        /* first line   \r\n           second line */\r\n    }\r\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace inside a single-line documentation comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForTrailingWhitespaceInSingleLineDocumentationComment()
    {
        const string testData = "internal class TestClass\r\n{\r\n    /// <summary>\r\n    /// note \r\n    /// </summary>\r\n    void Method()\r\n    {\r\n    }\r\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace on an interior line of a multi-line documentation comment does not
    /// produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForTrailingWhitespaceInMultiLineDocumentationComment()
    {
        const string testData = "internal class TestClass\r\n{\r\n    /**\r\n     * note   \r\n     */\r\n    void Method()\r\n    {\r\n    }\r\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace inside preprocessor-disabled text does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForTrailingWhitespaceInDisabledText()
    {
        const string testData = "internal class TestClass\r\n{\r\n#if false\r\n    void Disabled()   \r\n    {\r\n    }\r\n#endif\r\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace behind the closing delimiter of a multi-line comment that shares its line with code is
    /// still detected, since that whitespace sits outside the comment, and that the comment withholds the fix: a comment that
    /// RH5104 reports stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyTrailingWhitespaceBehindACommentIsReportedAndTheCommentWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var value = 0; /* note */{|RH5602:   |}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the whitespace behind an opening brace, a statement, and a comment on its own line is deleted, and that a line
    /// of whitespace only becomes an empty line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyTrailingWhitespaceBehindCodeAndACommentOnItsOwnLineIsDeleted(string endOfLine)
    {
        const string source = """
                              class C
                              {{|RH5602:···|}
                                  int x;{|RH5602:·|}
                              {|RH5602:········|}
                                  /* note */{|RH5602:···|}
                                  int y;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int x;

                                       /* note */
                                       int y;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that trailing whitespace on a preprocessor directive line itself is still detected and fixed,
    /// since that whitespace is ordinary formatting rather than comment or disabled-text content
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    public async Task VerifyIssueIsDetectedAndFixedForTrailingWhitespaceInPragmaDirective()
    {
        const string testData = "internal class TestClass\r\n{\r\n#pragma warning disable CS0168{|#0:   |}\r\n    void Method()\r\n    {\r\n    }\r\n#pragma warning restore CS0168\r\n}";
        const string fixedData = "internal class TestClass\r\n{\r\n#pragma warning disable CS0168\r\n    void Method()\r\n    {\r\n    }\r\n#pragma warning restore CS0168\r\n}";

        await Verify(testData, fixedData, Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that trailing whitespace after an opening brace, after a statement, and after a character literal
    /// is reported once per line and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-003")]
    [Requirement("RH5602-004")]
    public async Task VerifyTrailingWhitespaceAfterBraceStatementAndCharacterLiteralIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\n{{|#0:   |}\n    int x;{|#1: |}\n    char c = 'a';{|#2:  |}\n}";
        const string fixedData = "internal class TestClass\n{\n    int x;\n    char c = 'a';\n}";

        await Verify(testData, fixedData, Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a line of whitespace only is reported as a whole and becomes an empty line that stays in place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-003")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceOnlyLineIsReportedAsAWholeAndBecomesEmpty()
    {
        const string testData = "internal class TestClass\n{\n    int x;\n{|#0:        |}\n    int y;\n}";
        const string fixedData = "internal class TestClass\n{\n    int x;\n\n    int y;\n}";

        await Verify(testData, fixedData, Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace inside a line, followed by more code on the same line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    public async Task VerifyWhitespaceInsideALineIsNotReported()
    {
        const string testData = "internal class TestClass\n{\n    int z;  int w;\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that whitespace at the end of a line inside an interpolated verbatim string literal is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-002")]
    public async Task VerifyInterpolatedVerbatimStringsDoNotProduceDiagnostics()
    {
        const string testData = "internal class TestClass\n{\n    string Property => $@\"{1}   \nAnother\";\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that trailing whitespace in the text behind a hole of an interpolated multi-line raw string is part of the literal and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-002")]
    public async Task VerifyNoDiagnosticsForTrailingWhitespaceBehindAHoleInAnInterpolatedRawString()
    {
        const string testData = """"
                                class C
                                {
                                    string w = $"""
                                        {1}··
                                        """;
                                }
                                """";

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that every run of the requirement's example is reported, the whitespace behind the end of each kind of
    /// literal and inside an interpolation hole included, while the whitespace inside a verbatim literal's text is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-002")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyEveryRunOfTheRequirementExampleIsReported()
    {
        const string testData = """"
                                class C
                                {{|RH5602:···|}
                                    int x;{|RH5602:→|}
                                {|RH5602:········|}
                                    char c = 'a';{|RH5602:··|}
                                    int y; /* note */{|RH5602:···|}
                                    int z;  int w;
                                    string s = "a";{|RH5602:···|}
                                    string t = $"a{1}b";{|RH5602:··|}
                                    string u = @"a";{|RH5602:·|}
                                    string v = $@"{1 +{|RH5602:··|}
                                        2}";
                                    string p = @"a··
                                b";{|RH5602:··|}
                                    string q = """
                                        a
                                        """;{|RH5602:·|}
                                }
                                """";

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that whitespace behind a regular string literal at the end of its line is code, and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindAStringLiteralIsDetectedAndFixed()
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

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind a regular string literal at the end of its line is reported and deleted under
    /// CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindAStringLiteralIsDetectedAndFixedWithCarriageReturnLineFeed()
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

        await Verify(NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(testData)),
                     NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(fixedData)),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind an interpolated string at the end of its line is code, and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindAnInterpolatedStringIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string t = $"a{1}b";{|#0:··|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string t = $"a{1}b";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind a verbatim string literal at the end of its line is code, and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindAVerbatimStringLiteralIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string u = @"a";{|#0:·|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string u = @"a";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind the <c>u8</c> suffix of a UTF-8 string literal is code, and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindAUtf8StringLiteralIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = "a"u8;{|#0:··|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var v = "a"u8;
                                     }
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind the closing quotes of a multi-line raw string literal is code, and is reported and
    /// deleted, while its content lines stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindTheClosingQuotesOfARawStringIsDetectedAndFixed()
    {
        const string testData = """"
                                class C
                                {
                                    string x = """
                                        a
                                        """;{|#0:·|}
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string x = """
                                         a
                                         """;
                                 }
                                 """";

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that on the last line of a multi-line verbatim string literal the whitespace behind its end is reported and
    /// deleted, while the whitespace at the end of its first line is part of its text and stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-002")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindAMultiLineVerbatimStringIsDetectedAndFixedAndItsTextIsKept()
    {
        const string testData = """
                                class C
                                {
                                    string w = @"a··
                                b";{|#0:··|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string w = @"a··
                                 b";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace at the end of a line inside an interpolation hole of an interpolated verbatim string is
    /// code, and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyWhitespaceAtTheEndOfAHoleLineOfAnInterpolatedVerbatimStringIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string v = $@"{1 +{|#0:··|}
                                        2}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string v = $@"{1 +
                                         2}";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace at the end of a line inside an interpolation hole of a regular interpolated string that
    /// spans lines is code, and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyWhitespaceAtTheEndOfAHoleLineOfARegularInterpolatedStringIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string v = $"{1 +{|#0:··|}
                                        2}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string v = $"{1 +
                                         2}";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace at the end of a line inside an interpolation hole of an interpolated raw string is code,
    /// and is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyWhitespaceAtTheEndOfAHoleLineOfAnInterpolatedRawStringIsDetectedAndFixed()
    {
        const string testData = """"
                                class C
                                {
                                    string r = $"""
                                        {1 +{|#0:··|}
                                        2}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string r = $"""
                                         {1 +
                                         2}
                                         """;
                                 }
                                 """";

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a line of whitespace only inside an interpolation hole of an interpolated raw string is code, and is
    /// reported as a whole and becomes an empty line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyWhitespaceOnlyLineInAHoleOfAnInterpolatedRawStringIsDetectedAndFixed()
    {
        const string testData = """"
                                class C
                                {
                                    string r = $"""
                                        {1 +
                                {|#0:············|}
                                        2}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string r = $"""
                                         {1 +

                                         2}
                                         """;
                                 }
                                 """";

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind the opening quotes of a multi-line raw string literal, interpolated or not, is
    /// part of the literal and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-002")]
    public async Task VerifyNoDiagnosticsForWhitespaceBehindTheOpeningQuotesOfARawString()
    {
        const string testData = """"
                                class C
                                {
                                    string x = """··
                                        a
                                        """;
                                    string y = $"""··
                                        {1}
                                        """;
                                }
                                """";

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a content line of whitespace only in a multi-line raw string literal, interpolated or not, and in a
    /// verbatim string literal is part of the literal and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-002")]
    public async Task VerifyNoDiagnosticsForWhitespaceOnlyContentLinesOfMultiLineLiterals()
    {
        const string testData = """"
                                class C
                                {
                                    string x = """
                                        a
                                ··········
                                        b
                                        """;
                                    string y = $"""
                                        {1}
                                ··········
                                        b
                                        """;
                                    string z = @"a
                                ····
                                b";
                                }
                                """";

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that whitespace at the end of a line that a string literal starts on the next line is code, and is
    /// reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceAtTheEndOfTheLineInFrontOfAStringLiteralIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    string s ={|#0:··|}
                                        "a";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s =
                                         "a";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the whitespace behind several literals and in a hole of one document is reported and deleted
    /// together, as Fix All does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-004")]
    public async Task VerifyWhitespaceBehindSeveralLiteralsIsDetectedAndFixedTogether()
    {
        const string testData = """
                                class C
                                {
                                    string s = "a";{|#0:··|}
                                    string t = $"a{1}b";{|#1:··|}
                                    string v = $@"{1 +{|#2:··|}
                                        2}";{|#3:·|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = "a";
                                     string t = $"a{1}b";
                                     string v = $@"{1 +
                                         2}";
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData),
                     ExpandWhitespaceMarkers(fixedData),
                     Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the spec example for directive lines: the whitespace at the end of every directive line is reported and deleted,
    /// behind a token, a comment, a region description, a message, skipped text, and inside a string that is not closed, while the
    /// whitespace at the end of a comment behind code is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5602-001")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyWhitespaceAtTheEndOfEveryDirectiveLineIsDetectedAndFixed(string endOfLine)
    {
        const string testData = """
                                #if DEBUG{|RH5602:···|}
                                #endif // DEBUG{|RH5602:··|}
                                class C
                                {
                                    #region R{|RH5602:··|}
                                    int x; // note···
                                    #endregion
                                #warning a  b{|RH5602:·|}
                                #pragma foo bar{|RH5602:··|}
                                #pragma foo "a{|RH5602:··|}
                                }
                                """;
        const string fixedData = """
                                 #if DEBUG
                                 #endif // DEBUG
                                 class C
                                 {
                                     #region R
                                     int x; // note···
                                     #endregion
                                 #warning a  b
                                 #pragma foo bar
                                 #pragma foo "a
                                 }
                                 """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine), ConvertEndOfLine(ExpandWhitespaceMarkers(fixedData), endOfLine));
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a directive's line is reported and deleted in a branch the build does not compile,
    /// and that the disabled text next to it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-001")]
    public async Task VerifyWhitespaceAtTheEndOfAnInactiveDirectiveLineIsDetectedAndFixed()
    {
        const string testData = """
                                #if NEVER
                                #error no{|RH5602:··|}
                                disabled··
                                #endif
                                class C
                                {
                                }
                                """;
        const string fixedData = """
                                 #if NEVER
                                 #error no
                                 disabled··
                                 #endif
                                 class C
                                 {
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData));
    }

    /// <summary>
    /// Verifies that a tab at the end of a comment, of a message, and of any other text of a directive is reported and that the fix
    /// is offered and removes it, one after the other and with Fix All, because RH5601 does not report such a tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5601-002")]
    [Requirement("RH5602-001")]
    [Requirement("SHARED-FIX-015")]
    public async Task VerifyTabAtTheEndOfTheTextOfADirectiveIsDetectedAndFixed(string endOfLine)
    {
        const string testData = """
                                #pragma warning disable CS1591 // a{|RH5602:→|}

                                class C
                                {
                                #warning a{|RH5602:→|}
                                    int _a;
                                #pragma foo a{|RH5602:→|}
                                #if NEVER
                                #:package x{|RH5602:→|}
                                #endif
                                }
                                """;
        const string fixedData = """
                                 #pragma warning disable CS1591 // a

                                 class C
                                 {
                                 #warning a
                                     int _a;
                                 #pragma foo a
                                 #if NEVER
                                 #:package x
                                 #endif
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(testData), fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a tab at the end of a region's text and behind the last token of a directive is reported, and no
    /// fix is offered, because RH5601 reports the same tab
    /// </summary>
    /// <param name="lines">The lines of the class, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    #region Na{|RH5602:→|}\n    #endregion", DisplayName = "Region name")]
    [DataRow("    #region\n    #endregion // Na{|RH5602:→|}", DisplayName = "Text behind the end of a region")]
    [DataRow("#if NEVER\n#endif{|RH5602:→|}", DisplayName = "Last token of a directive")]
    [Requirement("RH5602-001")]
    [Requirement("SHARED-FIX-015")]
    public async Task VerifyTabAtTheEndOfADirectiveLineRH5601ReportsWithholdsTheFix(string lines)
    {
        var source = ExpandWhitespaceMarkers($"class C\n{{\n{lines}\n}}");

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies that Fix All removes the whitespace at the end of a line without a comment, and leaves the whitespace behind a
    /// comment that shares its line with code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentInFrontOfTheReportedWhitespaceWithholdsTheFixInFixAll(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;{|RH5602:  |}
                                      a++; // c
                                      /* d */{|RH5602:  |}
                                      a--; /* e */{|RH5602:  |}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++;
                                           a++; // c
                                           /* d */
                                           a--; /* e */{|RH5602:  |}
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies the spec example: the whitespace behind the <c>#endif</c> that closes the branch is reported and removed, that on
    /// the directive lines inside the string is neither reported nor changed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-005")]
    public async Task WhitespaceAtTheEndOfDirectiveLinesInsideAStringOfAnotherBuildIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              #region Na me···
                              #endregion // Na me···
                              #pragma warning disable X···
                              ";
                              #endif{|RH5602:···|}
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"
                                   #region Na me···
                                   #endregion // Na me···
                                   #pragma warning disable X···
                                   ";
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine), ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the whitespace behind the <c>#pragma</c> is
    /// reported and removed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5602-001")]
    [Requirement("RH5602-005")]
    public async Task WhitespaceAtTheEndOfADirectiveOfAnUncompiledBranchBelowARegularStringIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = "a";
                              #pragma warning disable X{|RH5602:···|}
                              #endif
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = "a";
                                   #pragma warning disable X
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine), ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine));
    }

    /// <summary>
    /// Verifies that an opening behind the directives, in another branch, silences the whitespace at the end of the line of every
    /// directive of an uncompiled branch, while that behind the <c>#elif</c> that divides the branches is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5602-005")]
    public async Task WhitespaceAtTheEndOfEveryDirectiveOfAnUncompiledBranchIsNotReportedWithAnOpeningInAnotherBranch(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  int _b;
                              #pragma warning disable X // x···
                                  #region
                                  #endregion // Name→
                              #nullable enable···
                              #define FOO···
                              #if FOO···
                              #elif BAR···
                              #else···
                              #endif···
                              #elif OTHER{|RH5602:···|}
                                  string _s = @"C:\temp";
                              #endif
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       int _b;
                                   #pragma warning disable X // x···
                                       #region
                                       #endregion // Name→
                                   #nullable enable···
                                   #define FOO···
                                   #if FOO···
                                   #elif BAR···
                                   #else···
                                   #endif···
                                   #elif OTHER
                                       string _s = @"C:\temp";
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine), ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var first = 0;{|#0:    |}
                                        var second = 0;{|#1:    |}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var first = 0;
                                         var second = 0;
                                     }
                                 }
                                 """;

        // The rule reports one diagnostic per trailing-whitespace run, and each statement's run is on its own
        // line; the two adjacent statements exercise the batch fixer applying two genuinely separate, surgical
        // removals
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}