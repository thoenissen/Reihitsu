using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5108ParameterListMustFollowDeclarationAnalyzer"/> and <see cref="RH5108ParameterListMustFollowDeclarationCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5108ParameterListMustFollowDeclarationAnalyzerTests : BatchCodeFixTestsBase<RH5108ParameterListMustFollowDeclarationAnalyzer, RH5108ParameterListMustFollowDeclarationCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-002")]
    [Requirement("RH5108-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        {|#0:int|} value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the violation is not flagged when the token gap contains a preprocessor directive, because the
    /// formatter refuses to collapse the first parameter across that directive.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDirectivesArePresent()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                #if FEATURE
                                #endif
                                        int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the violation is not flagged when a comment sits in the token gap, because the formatter
    /// refuses to collapse the first parameter across that comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentSitsInParameterGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method( // note
                                        int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attributed first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-002")]
    [Requirement("RH5108-003")]
    public async Task VerifyAttributedFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                [System.AttributeUsage(System.AttributeTargets.Parameter)]
                                internal class TagAttribute : System.Attribute { }

                                internal class TestClass
                                {
                                    void Method(
                                        {|#0:[|}Tag] int value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 [System.AttributeUsage(System.AttributeTargets.Parameter)]
                                 internal class TagAttribute : System.Attribute { }

                                 internal class TestClass
                                 {
                                     void Method([Tag] int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a constructor first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyConstructorFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass(
                                        {|#0:int|} value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a local function first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyLocalFunctionFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Outer()
                                    {
                                        void Local(
                                            {|#0:int|} value)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Outer()
                                     {
                                         void Local(int value)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an operator first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyOperatorFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static TestClass operator +(
                                        {|#0:TestClass|} left, TestClass right)
                                    {
                                        return left;
                                    }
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

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a conversion operator first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyConversionOperatorFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static implicit operator int(
                                        {|#0:TestClass|} value)
                                    {
                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public static implicit operator int(TestClass value)
                                     {
                                         return 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a delegate first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyDelegateFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal delegate void TestDelegate(
                                    {|#0:int|} value);
                                """;
        const string fixedData = """
                                 internal delegate void TestDelegate(int value);
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a record first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyRecordFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal record TestRecord(
                                    {|#0:int|} Value);
                                """;
        const string fixedData = """
                                 internal record TestRecord(int Value);
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a record struct first parameter on the next line after the opening parenthesis is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task VerifyRecordStructFirstParameterOnNextLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal record struct TestRecord(
                                    {|#0:int|} Value);
                                """;
        const string fixedData = """
                                 internal record struct TestRecord(int Value);
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the violation is not flagged when a block comment ends in front of the first parameter on its
    /// line, because the gap in front of the parameter holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentPrecedesTheFirstParameter()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        /* note */ int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the violation is not flagged when disabled text sits in the gap in front of the first parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDisabledTextIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                #if false
                                        int disabled,
                                #endif
                                        int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix joins the first parameter to the opening parenthesis under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-003")]
    public async Task VerifyIssueIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        {|#0:int|} value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the union example of RH5108-001: the first case type of a union below the opening parenthesis is
    /// reported and joined to it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-002")]
    [Requirement("RH5108-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task UnionFirstCaseTypeBelowOpeningParenthesisIsReportedAndJoined(string endOfLine)
    {
        const string testCode = """
                                union U(
                                    {|RH5108:int|}, string);

                                union V(int, string);

                                public class C
                                {
                                    union N(
                                        {|RH5108:int|}, string)
                                    {
                                        public int X => 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 union U(int, string);

                                 union V(int, string);

                                 public class C
                                 {
                                     union N(int, string)
                                     {
                                         public int X => 1;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the first case type of a union is not reported when a comment or a directive sits between it and
    /// the opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-001")]
    public async Task UnionFirstCaseTypeBehindCommentOrDirectiveIsNotReported()
    {
        const string testCode = """
                                union U( // note
                                    int, string);

                                union V(
                                #pragma warning disable CS0168
                                    int, string);
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies the first spec example of RH5108-003: the fix lays out the whole parameter list, aligns every further
    /// parameter under the first one, and splits parameters that share a line among wrapped ones, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task SpecExampleFixLaysOutTheWholeParameterList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a)
                                    {
                                    }

                                    void N(
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                    }

                                    void O(
                                        {|RH5108:int|} a, int b)
                                    {
                                    }

                                    void P(
                                        {|RH5108:int|} a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                     }

                                     void N(int a,
                                            int b)
                                     {
                                     }

                                     void O(int a, int b)
                                     {
                                     }

                                     void P(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(fixedData);
    }

    /// <summary>
    /// Verifies the second spec example of RH5108-003: each parameter keeps its own code apart from the join of a type and
    /// its name, a blank line behind a comma stays, and a parameter that spans lines moves as one piece, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task SpecExampleFixKeepsTheCodeOfEachParameter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|}
                                            a,

                                        int  b,
                                        int c = 1 +
                                                2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,

                                            int  b,
                                            int c = 1 +
                                                    2)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the third spec example of RH5108-003: a comment below the closing parenthesis and a comment on the line of the
    /// token in front of the opening parenthesis lie outside the list, on lines the fix does not change, and keep the fix,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    [Requirement("RH5108-004")]
    public async Task SpecExampleCommentsOutsideTheListKeepTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a,
                                        int b)
                                        // after
                                    {
                                    }

                                    void N /* note */
                                        (
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                         // after
                                     {
                                     }

                                     void N /* note */
                                         (int a,
                                          int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example of RH5108-004: a comment, a directive, or disabled text anywhere in the parameter list keeps
    /// the diagnostic and withholds the fix, in every documentation mode, under LF and CRLF line endings, and with and without
    /// the symbol of the conditional directive defined
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    [Requirement("RH5108-004")]
    public async Task SpecExampleCommentOrDirectiveInTheListWithholdsTheFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a, // first
                                        int b)
                                    {
                                    }

                                    void N(
                                        {|RH5108:int|} a,
                                        int b // last
                                        )
                                    {
                                    }

                                    void O(
                                        {|RH5108:int|} a,
                                        // second
                                        int b)
                                    {
                                    }

                                    void P(
                                        {|RH5108:int|} a, /* second */ int b,
                                        int c)
                                    {
                                    }

                                    void Q(
                                        {|RH5108:int|} a, /** second */
                                        int b)
                                    {
                                    }

                                    void R(
                                        {|RH5108:int|} // type
                                            a,
                                        int b)
                                    {
                                    }

                                    void S(
                                        {|RH5108:int|} a, /* first
                                                             second */
                                        int b)
                                    {
                                    }

                                    void T(
                                        {|RH5108:int|} a,
                                #if DEBUG
                                        int b,
                                #endif
                                        int c)
                                    {
                                    }
                                }
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode, "DEBUG");
        }
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text in each further gap of the parameter list, and inside a
    /// parameter, keeps the diagnostic and withholds the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="listTail">The text of the parameter list behind the name of the first parameter</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */,\n        int b)", DisplayName = "Delimited comment in front of a comma")]
    [DataRow(",\n        /* c */\n        int b)", DisplayName = "Delimited comment on a line of its own")]
    [DataRow(",\n        int b /* c */)", DisplayName = "Delimited comment in front of the closing parenthesis")]
    [DataRow(",\n        int /* c */ b)", DisplayName = "Delimited comment inside a parameter")]
    [DataRow(" = /* c */ 1,\n        int b = 0)", DisplayName = "Delimited comment behind the equals sign of a default value")]
    [DataRow(",\n#pragma warning disable CS0168\n        int b)", DisplayName = "Pragma between two parameters")]
    [DataRow(",\n        int b\n#pragma warning disable CS0168\n        )", DisplayName = "Pragma in front of the closing parenthesis")]
    [DataRow(",\n#if false\n        int x,\n#endif\n        int b)", DisplayName = "Disabled text between two parameters")]
    [Requirement("RH5108-004")]
    public async Task CommentOrDirectiveInAFurtherGapOrInsideAParameterWithholdsTheFix(string listTail)
    {
        var testData = $$"""
                         class C
                         {
                             void M(
                                 {|RH5108:int|} a{{listTail}}
                             {
                             }
                         }
                         """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a single-line documentation comment in the parameter list, at the end of a line or on a line of its own, keeps
    /// the diagnostic and withholds the fix in every documentation mode, under LF and CRLF line endings
    /// </summary>
    /// <param name="listTail">The text of the parameter list behind the name of the first parameter</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(", /// c\n        int b)", DocumentationMode.Parse, DisplayName = "Single-line, ending the line, Parse")]
    [DataRow(", /// c\n        int b)", DocumentationMode.Diagnose, DisplayName = "Single-line, ending the line, Diagnose")]
    [DataRow(", /// c\n        int b)", DocumentationMode.None, DisplayName = "Single-line, ending the line, None")]
    [DataRow(",\n        /// c\n        int b)", DocumentationMode.Parse, DisplayName = "Single-line, own line, Parse")]
    [DataRow(",\n        /// c\n        int b)", DocumentationMode.Diagnose, DisplayName = "Single-line, own line, Diagnose")]
    [DataRow(",\n        /// c\n        int b)", DocumentationMode.None, DisplayName = "Single-line, own line, None")]
    [Requirement("RH5108-004")]
    public async Task SingleLineDocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string listTail,
                                                                                                     DocumentationMode documentationMode)
    {
        await VerifyListWithholdsTheFix(listTail, documentationMode);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in the parameter list, on a line of its own or between two tokens of a line,
    /// keeps the diagnostic and withholds the fix in every documentation mode, under LF and CRLF line endings
    /// </summary>
    /// <param name="listTail">The text of the parameter list behind the name of the first parameter</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(", /** c */ int b,\n        int c)", DocumentationMode.Parse, DisplayName = "Delimited, followed by a parameter, Parse")]
    [DataRow(", /** c */ int b,\n        int c)", DocumentationMode.Diagnose, DisplayName = "Delimited, followed by a parameter, Diagnose")]
    [DataRow(", /** c */ int b,\n        int c)", DocumentationMode.None, DisplayName = "Delimited, followed by a parameter, None")]
    [DataRow(",\n        /** c */\n        int b)", DocumentationMode.Parse, DisplayName = "Delimited, own line, Parse")]
    [DataRow(",\n        /** c */\n        int b)", DocumentationMode.Diagnose, DisplayName = "Delimited, own line, Diagnose")]
    [DataRow(",\n        /** c */\n        int b)", DocumentationMode.None, DisplayName = "Delimited, own line, None")]
    [Requirement("RH5108-004")]
    public async Task DelimitedDocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string listTail,
                                                                                                    DocumentationMode documentationMode)
    {
        await VerifyListWithholdsTheFix(listTail, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment or a directive on a line of its own in front of an opening parenthesis that starts a line,
    /// which is the leading trivia of the parenthesis and so part of the list, keeps the diagnostic and withholds the fix,
    /// under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-004")]
    public async Task CommentOrDirectiveInFrontOfAnOpeningParenthesisThatStartsALineWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void M
                                        // c
                                        (
                                            {|RH5108:int|} a,
                                            int b)
                                    {
                                    }

                                    void N
                                #pragma warning disable CS0168
                                        (
                                            {|RH5108:int|} a,
                                            int b)
                                    {
                                    }
                                }
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that the fix of a list whose opening parenthesis starts a line keeps the parenthesis on its line and puts the
    /// first parameter behind it, and that an end-of-line comment behind the token in front of the parenthesis lies outside
    /// the list and keeps the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    [Requirement("RH5108-004")]
    public async Task FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M
                                        (
                                            {|RH5108:int|} a,
                                            int b)
                                    {
                                    }

                                    void N // c
                                        (
                                            {|RH5108:int|} a,
                                            int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M
                                         (int a,
                                          int b)
                                     {
                                     }

                                     void N // c
                                         (int a,
                                          int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of a record, a record struct, a delegate, and the case-type list of a
    /// union, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheParameterListOfARecordADelegateAndAUnion(string endOfLine)
    {
        const string testData = """
                                record R(
                                    {|RH5108:int|} A,
                                    int B);

                                record struct S(
                                    {|RH5108:int|} A,
                                    int B, int C);

                                delegate void D(
                                    {|RH5108:int|} a,
                                    int b);

                                union U(
                                    {|RH5108:int|}, string,
                                    long);
                                """;
        const string fixedData = """
                                 record R(int A,
                                          int B);

                                 record struct S(int A,
                                                 int B,
                                                 int C);

                                 delegate void D(int a,
                                                 int b);

                                 union U(int,
                                         string,
                                         long);
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of every kind of member RH5108 reports — a constructor with an
    /// initializer on the next line, an expression-bodied method, a generic method with a constraint, an operator, a
    /// conversion operator, a method with an attribute list on a line of its own, and a local function — and leaves the
    /// tokens behind the closing parenthesis where they are, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheParameterListOfEveryKindOfMember(string endOfLine)
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    public C(
                                        {|RH5108:int|} a,
                                        int b)
                                        : base(a)
                                    {
                                    }

                                    int E(
                                        {|RH5108:int|} a,
                                        int b) => a;

                                    void G<T>(
                                        {|RH5108:T|} a,
                                        T b)
                                        where T : class
                                    {
                                    }

                                    public static C operator +(
                                        {|RH5108:C|} a,
                                        C b) => a;

                                    public static implicit operator int(
                                        {|RH5108:C|} a) => 0;

                                    void M(
                                        {|RH5108:[|}NotNull]
                                        object a,
                                        object b)
                                    {
                                        void L(
                                            {|RH5108:int|} x,
                                            int y)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Diagnostics.CodeAnalysis;

                                 class B
                                 {
                                     public B(int a)
                                     {
                                     }
                                 }

                                 class C : B
                                 {
                                     public C(int a,
                                              int b)
                                         : base(a)
                                     {
                                     }

                                     int E(int a,
                                           int b) => a;

                                     void G<T>(T a,
                                               T b)
                                         where T : class
                                     {
                                     }

                                     public static C operator +(C a,
                                                                C b) => a;

                                     public static implicit operator int(C a) => 0;

                                     void M([NotNull] object a,
                                            object b)
                                     {
                                         void L(int x,
                                                int y)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example of RH5108-005: in a document with a syntax error, the diagnostic is reported, no fix is
    /// offered, and a Fix All leaves the document unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-005")]
    public async Task SpecExampleNoFixIsOfferedInADocumentWithASyntaxError()
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                    }

                                    void N()
                                    {
                                        int x = 1
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(testData,
                     testData,
                     test =>
                     {
                         test.CompilerDiagnostics = CompilerDiagnostics.None;
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that the fix is offered for a list that spans lines and is withheld once a syntax error is added to the
    /// document, while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-005")]
    public async Task NoFixIsOfferedOnceASyntaxErrorIsAdded()
    {
        const string source = """
                              class C
                              {
                                  void M(
                                      int a,
                                      int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that the fix is withheld when a parameter that spans lines has a tab in front of its later line, which moves,
    /// and that the diagnostic is still reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsWithheldForATabInFrontOfALaterLineOfAParameter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a,
                                        int b = 1 +
                                →→→→→→→→2)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
    }

    /// <summary>
    /// Verifies that a declaration the formatter refuses, outside the parameter list, does not withhold the fix, because the
    /// fix formats only the parameter list, and that the refused declaration stays as written, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                        int /* c */ x = 1;
                                        System.Console.WriteLine(x);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                         int /* c */ x = 1;
                                         System.Console.WriteLine(x);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a parameter is laid out as formatting lays it out where the target's line starts in column 0 and the
    /// lines of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              class C {
                              void F(
                                            {|RH5108:string|} a = """
                              →→a
                              →→  b
                              →→""") { } }
                              """";
        const string fixedSource = """"
                                   class C {
                                   void F(string a = """
                                                     a
                                                       b
                                                     """) { } }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example of RH5108-001 for the primary constructors of a class and a struct, extension blocks,
    /// anonymous methods, and parenthesized lambdas: a first parameter below the opening parenthesis is reported on its first
    /// token, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-002")]
    public async Task SpecExampleListsOfPrimaryConstructorsExtensionBlocksAndAnonymousFunctionsAreReported(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P(
                                    {|RH5108:int|} a)
                                {
                                    public int A => a;
                                }

                                struct S(
                                    {|RH5108:int|} a)
                                {
                                    public int A => a;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = (
                                            {|RH5108:int|} x) => x;
                                        Func<int, int, int> g = (
                                            {|RH5108:x|}, y) => x + y;
                                        Func<int, int> h = delegate (
                                            {|RH5108:int|} x) { return x; };
                                    }
                                }

                                static class E
                                {
                                    extension(
                                        {|RH5108:int|} value)
                                    {
                                        public int Twice() => value * 2;
                                    }

                                    extension(
                                        {|RH5108:string|})
                                    {
                                        public static string Nothing => "";
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example of RH5108-001 with the first parameter on the line of the opening parenthesis, also when a
    /// later parameter starts its own line, and with a simple lambda: nothing is reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    public async Task SpecExampleListsWithTheFirstParameterOnTheOpeningLineAndASimpleLambdaAreNotReported(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P(int a,
                                        int b)
                                {
                                    public int A => a + b;
                                }

                                struct S(int a)
                                {
                                    public int A => a;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> f = (int x,
                                                                 int y) => x + y;
                                        Func<int, int> g = delegate (int x) { return x; };
                                        Func<int, int> h =
                                            x => x;
                                    }
                                }

                                static class E
                                {
                                    extension(int value)
                                    {
                                        public int Twice() => value * 2;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example of RH5108-001 with a comment or a directive between the opening parenthesis and the first
    /// parameter of a primary constructor, a lambda, an anonymous method, and an extension block: nothing is reported, under
    /// LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task SpecExampleCommentOrDirectiveInFrontOfTheFirstParameterIsNotReportedForEveryKindOfList(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P( // c
                                    int a)
                                {
                                    public int A => a;
                                }

                                struct S(
                                #pragma warning disable CS0168
                                    int a)
                                {
                                    public int A => a;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = ( // c
                                            int x) => x;
                                        Func<int, int> g = delegate ( // c
                                            int x) { return x; };
                                    }
                                }

                                static class E
                                {
                                    extension( // c
                                        int value)
                                    {
                                        public int Twice() => value * 2;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a delimited comment, on the line of the opening parenthesis or on its own line, a directive, and
    /// disabled text between the opening parenthesis and the first parameter keep a primary constructor, a lambda, an
    /// anonymous method, and an extension block from being reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task BlockCommentDirectiveOrDisabledTextInFrontOfTheFirstParameterIsNotReported(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P( /* c */
                                    int a)
                                {
                                    public int A => a;
                                }

                                struct S(
                                #if FEATURE
                                    long l,
                                #endif
                                    int a)
                                {
                                    public int A => a;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = (
                                            /* c */
                                            int x) => x;
                                        Func<int, int> g = (
                                #pragma warning disable CS0168
                                            int x) => x;
                                        Func<int, int> h = delegate (
                                #if FEATURE
                                            long x) { return 0; };
                                #else
                                            int x) { return x; };
                                #endif
                                    }
                                }

                                static class E
                                {
                                    extension(
                                #pragma warning disable CS0168
                                        int value)
                                    {
                                        public int Twice() => value * 2;
                                    }

                                    extension(
                                        /* c */ string text)
                                    {
                                        public int Size() => text.Length;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the boundaries of the lists RH5108 checks: an empty parameter list whose parentheses stand on different
    /// lines, an anonymous method without a list, and the bracketed parameter list of an indexer with an expression body are
    /// not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    public async Task ListsWithoutAParameterInParenthesesAreNotReported(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P(
                                    )
                                {
                                }

                                struct S(
                                    )
                                {
                                }

                                class C
                                {
                                    public int this[
                                        int index] => index;

                                    void M()
                                    {
                                        Action f = (
                                            ) => { };
                                        Action g = delegate (
                                            ) { };
                                        Action<int> h = delegate
                                        {
                                        };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a list whose first parameter is empty, which parses but does not compile, is not reported, whatever the
    /// list belongs to: an empty parameter has no token, so there is no location for a diagnostic. The rows are the
    /// placements of the comma behind the empty parameter and of the parameter behind it, a list of empty parameters only,
    /// and a comment or a directive in the gap, each under LF and CRLF line endings
    /// </summary>
    /// <param name="parameterList">Parameter list every owner gets</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("(, int b)", DisplayName = "On the line of the opening parenthesis")]
    [DataRow("(,\n        int b)", DisplayName = "On the line of the opening parenthesis, the second parameter below")]
    [DataRow("(\n        , int b)", DisplayName = "Below the opening parenthesis")]
    [DataRow("(\n        ,\n        int b)", DisplayName = "Below the opening parenthesis, the second parameter below it")]
    [DataRow("(\n        ,)", DisplayName = "Below the opening parenthesis, every parameter empty")]
    [DataRow("( // c\n        , int b)", DisplayName = "Below the opening parenthesis, behind a comment")]
    [DataRow("(\n#pragma warning disable CS0168\n        , int b)", DisplayName = "Below the opening parenthesis, behind a directive")]
    [Requirement("SHARED-DIAG-007")]
    [Requirement("RH5108-002")]
    public async Task ListWithAnEmptyFirstParameterIsNotReportedForEveryKindOfList(string parameterList)
    {
        var testData = WriteListOfEveryOwner(parameterList);
        var compilationUnit = SyntaxFactory.ParseCompilationUnit(testData, options: new CSharpParseOptions(LanguageVersion.Latest));
        var emptyFirstParameters = compilationUnit.DescendantNodes()
                                                  .OfType<ParameterListSyntax>()
                                                  .Count(list => list.Parameters.Count == 2 && list.Parameters[0].Span.IsEmpty);

        Assert.AreEqual(17, emptyFirstParameters, "Every owner must hold a list with an empty first parameter.");

        await Verify(ConvertEndOfLine(testData, "\n"), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(ConvertEndOfLine(testData, "\r\n"), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a list whose first parameter is empty because the parser skips the token written there is not reported,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-DIAG-007")]
    [Requirement("RH5108-002")]
    public async Task ListWithASkippedTokenInPlaceOfTheFirstParameterIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(
                                        5, int b)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a first parameter that is incomplete but holds a token is still reported on its first token, whatever
    /// the list belongs to, each under LF and CRLF line endings
    /// </summary>
    /// <param name="parameterList">Parameter list every owner gets, with markup for the diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("(\n        {|RH5108:int|}, int b)", DisplayName = "Type without a name")]
    [DataRow("(\n        {|RH5108:ref|}, int b)", DisplayName = "Modifier alone")]
    [DataRow("(\n        {|RH5108:[|}A], int b)", DisplayName = "Attribute list alone")]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-002")]
    public async Task IncompleteFirstParameterWithATokenIsReportedForEveryKindOfList(string parameterList)
    {
        var testData = WriteListOfEveryOwner(parameterList);

        await Verify(ConvertEndOfLine(testData, "\n"), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(ConvertEndOfLine(testData, "\r\n"), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the interface example of RH5108-001: the parameter list of an interface, which parses but does not compile,
    /// is reported, and the fix joins the first parameter to the opening parenthesis, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task SpecExampleListOfAnInterfaceIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                interface I(
                                    {|RH5108:int|} a)
                                {
                                }
                                """;
        const string fixedData = """
                                 interface I(int a)
                                 {
                                 }
                                 """;

        var source = ConvertEndOfLine(testData, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData, endOfLine);

        await Verify(source, fixedSource, test => test.CompilerDiagnostics = CompilerDiagnostics.None);

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(RemoveMarkup(source)));
    }

    /// <summary>
    /// Verifies the spec example of RH5108-003 for the primary constructors of a class and a struct, an extension block, an
    /// anonymous method, and parenthesized lambdas: each list is laid out like the list of a method, and the code behind each
    /// list stays as written, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    public async Task SpecExampleFixLaysOutTheListsOfPrimaryConstructorsExtensionBlocksAndAnonymousFunctions(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P(
                                    {|RH5108:int|} a)
                                {
                                    public int A => a;
                                }

                                struct S(
                                    {|RH5108:int|} a, int b,
                                    int c)
                                {
                                    public int A => a + b + c;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> f = (
                                            {|RH5108:int|} a, int b) => a + b;
                                        Func<int, int, int> g = delegate (
                                            {|RH5108:int|} a, int b) { return a + b; };
                                        Func<int, int, int> h = (
                                            {|RH5108:int|} a,
                                            int b) => a
                                                      + b;
                                    }
                                }

                                static class E
                                {
                                    extension(
                                        {|RH5108:int|} value)
                                    {
                                        public int Twice() => value * 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class P(int a)
                                 {
                                     public int A => a;
                                 }

                                 struct S(int a,
                                          int b,
                                          int c)
                                 {
                                     public int A => a + b + c;
                                 }

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int, int> f = (int a, int b) => a + b;
                                         Func<int, int, int> g = delegate (int a, int b) { return a + b; };
                                         Func<int, int, int> h = (int a,
                                                                  int b) => a
                                                       + b;
                                     }
                                 }

                                 static class E
                                 {
                                     extension(int value)
                                     {
                                         public int Twice() => value * 2;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the primary constructor list of a generic partial class with a base list and a
    /// constraint, a nested class, a class without a body, a class whose parameter spans two lines, and a read-only ref
    /// struct, and leaves the tokens behind the closing parenthesis where they are, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutThePrimaryConstructorListOfAClassAndAStruct(string endOfLine)
    {
        const string testData = """
                                class B(int a)
                                {
                                    public int A => a;
                                }

                                partial class D<T>(
                                    {|RH5108:T|} t, int a) : B(a)
                                    where T : class
                                {
                                    public T Value => t;

                                    class Nested(
                                        {|RH5108:int|} a,
                                        int b,
                                        int c)
                                        : B(a)
                                    {
                                        public int Sum => b + c;
                                    }
                                }

                                class Semicolon(
                                    {|RH5108:(|}int, int) p);

                                class Spanning(
                                    {|RH5108:int|} a = 1 +
                                            2)
                                {
                                    public int A => a;
                                }

                                readonly ref struct R(
                                    {|RH5108:ref|} int r, int s,
                                    int t)
                                {
                                    public int Sum => s + t;
                                }
                                """;
        const string fixedData = """
                                 class B(int a)
                                 {
                                     public int A => a;
                                 }

                                 partial class D<T>(T t, int a) : B(a)
                                     where T : class
                                 {
                                     public T Value => t;

                                     class Nested(int a,
                                                  int b,
                                                  int c)
                                         : B(a)
                                     {
                                         public int Sum => b + c;
                                     }
                                 }

                                 class Semicolon((int, int) p);

                                 class Spanning(int a = 1 +
                                                        2)
                                 {
                                     public int A => a;
                                 }

                                 readonly ref struct R(ref int r,
                                                       int s,
                                                       int t)
                                 {
                                     public int Sum => s + t;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list of a generic extension block with a constraint, of one whose parameter has no
    /// name, of one whose parameter has a modifier, and of one whose parameter has an attribute list, which is reported on
    /// its opening bracket, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-002")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheListOfAnExtensionBlock(string endOfLine)
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                static class E
                                {
                                    extension<T>(
                                        {|RH5108:T|} value)
                                        where T : class
                                    {
                                        public bool IsMissing() => value == null;
                                    }

                                    extension(
                                        {|RH5108:string|})
                                    {
                                        public static string Nothing => "";
                                    }

                                    extension(
                                        {|RH5108:ref|} int number)
                                    {
                                        public void Increase() => number++;
                                    }

                                    extension(
                                        {|RH5108:[|}NotNull] object instance)
                                    {
                                        public int Hash() => instance.GetHashCode();
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Diagnostics.CodeAnalysis;

                                 static class E
                                 {
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public bool IsMissing() => value == null;
                                     }

                                     extension(string)
                                     {
                                         public static string Nothing => "";
                                     }

                                     extension(ref int number)
                                     {
                                         public void Increase() => number++;
                                     }

                                     extension([NotNull] object instance)
                                     {
                                         public int Hash() => instance.GetHashCode();
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list of a lambda behind a modifier, an explicit return type, or an attribute list,
    /// of a lambda whose three parameters have the same name, of one with a default value, and of anonymous methods with and
    /// without a modifier, whose further parameters are aligned under the first one, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheListOfALambdaOrAnonymousMethodBehindAModifierAReturnTypeOrAnAttribute(string endOfLine)
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static (
                                            {|RH5108:int|} x) => x;
                                        Func<int, Task> b = async (
                                            {|RH5108:int|} x) => await Task.Delay(x);
                                        Func<int, int> c = int (
                                            {|RH5108:int|} x) => x;
                                        Func<int, int> d = [Obsolete] (
                                            {|RH5108:int|} x) => x;
                                        Func<int, int, int, int> e = (
                                            {|RH5108:_|}, _, _) => 0;
                                        var f = (
                                            {|RH5108:int|} x = 1) => x;
                                        Func<int, int, int> g = delegate (
                                            {|RH5108:int|} x,
                                            int y) { return x + y; };
                                        Func<int, int, int> h = static delegate (
                                            {|RH5108:int|} x,
                                            int y) { return x + y; };
                                        Func<int, int, int, Task> i = async delegate (
                                            {|RH5108:int|} x, int y,
                                            int z) { await Task.Delay(x + y + z); };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = static (int x) => x;
                                         Func<int, Task> b = async (int x) => await Task.Delay(x);
                                         Func<int, int> c = int (int x) => x;
                                         Func<int, int> d = [Obsolete] (int x) => x;
                                         Func<int, int, int, int> e = (_, _, _) => 0;
                                         var f = (int x = 1) => x;
                                         Func<int, int, int> g = delegate (int x,
                                                                           int y) { return x + y; };
                                         Func<int, int, int> h = static delegate (int x,
                                                                                  int y) { return x + y; };
                                         Func<int, int, int, Task> i = async delegate (int x,
                                                                                       int y,
                                                                                       int z) { await Task.Delay(x + y + z); };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list of a lambda that stands in a field initializer, a constructor initializer, an
    /// expression body, a yield return, and a return, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheListOfALambdaInAMember(string endOfLine)
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class B
                                {
                                    protected B(Func<int, int> f)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    private Func<int, int> _field = (
                                        {|RH5108:int|} x) => x;

                                    public C()
                                        : base((
                                            {|RH5108:int|} x) => x)
                                    {
                                    }

                                    Func<int, int> Property => (
                                        {|RH5108:int|} x) => x;

                                    IEnumerable<Func<int, int>> Yield()
                                    {
                                        yield return (
                                            {|RH5108:int|} x) => x;
                                    }

                                    Func<int, int, int> Return()
                                    {
                                        return (
                                            {|RH5108:int|} x,
                                            int y) => x + y;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;

                                 class B
                                 {
                                     protected B(Func<int, int> f)
                                     {
                                     }
                                 }

                                 class C : B
                                 {
                                     private Func<int, int> _field = (int x) => x;

                                     public C()
                                         : base((int x) => x)
                                     {
                                     }

                                     Func<int, int> Property => (int x) => x;

                                     IEnumerable<Func<int, int>> Yield()
                                     {
                                         yield return (int x) => x;
                                     }

                                     Func<int, int, int> Return()
                                     {
                                         return (int x,
                                                 int y) => x + y;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list of a lambda that stands in an assignment, a collection expression, a
    /// collection initializer, an object initializer, a cast, a conditional, a switch expression, an if header, and a query
    /// clause, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheListOfALambdaInsideAnExpression(string endOfLine)
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    public Func<int, int> Value { get; set; }

                                    int Run(Func<int, int> f) => f(1);

                                    void M(bool flag, Func<int, int> other)
                                    {
                                        other ??= (
                                            {|RH5108:int|} x) => x;
                                        other += (
                                            {|RH5108:int|} x) => x;
                                        List<Func<int, int>> expression = [(
                                            {|RH5108:int|} x) => x];
                                        var initializer = new List<Func<int, int>> { (
                                            {|RH5108:int|} x) => x };
                                        var instance = new C { Value = (
                                            {|RH5108:int|} x) => x };
                                        var cast = (Func<int, int>)((
                                            {|RH5108:int|} x) => x);
                                        other = flag ? (
                                            {|RH5108:int|} x) => x : other;
                                        other = flag switch
                                                {
                                                    true => (
                                                        {|RH5108:int|} x) => x,
                                                    _ => other
                                                };

                                        if (Run((
                                            {|RH5108:int|} x) => x) > 0)
                                        {
                                        }

                                        var query = from item in expression
                                                    where Run((
                                                        {|RH5108:int|} x) => x) > 0
                                                    select item;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     public Func<int, int> Value { get; set; }

                                     int Run(Func<int, int> f) => f(1);

                                     void M(bool flag, Func<int, int> other)
                                     {
                                         other ??= (int x) => x;
                                         other += (int x) => x;
                                         List<Func<int, int>> expression = [(int x) => x];
                                         var initializer = new List<Func<int, int>> { (int x) => x };
                                         var instance = new C { Value = (int x) => x };
                                         var cast = (Func<int, int>)((int x) => x);
                                         other = flag ? (int x) => x : other;
                                         other = flag switch
                                                 {
                                                     true => (int x) => x,
                                                     _ => other
                                                 };

                                         if (Run((int x) => x) > 0)
                                         {
                                         }

                                         var query = from item in expression
                                                     where Run((int x) => x) > 0
                                                     select item;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list of a lambda in the hole of an interpolated, an interpolated verbatim, and an
    /// interpolated raw string and keeps the text of the string, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    public async Task FixLaysOutTheListOfALambdaInAnInterpolationHole(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    int Run(Func<int, int> f) => f(1);

                                    void M()
                                    {
                                        var a = $"a {Run((
                                            {|RH5108:int|} x) => x)}  b";
                                        var b = $@"a {Run((
                                            {|RH5108:int|} x) => x)}  b";
                                        var c = $"""a {Run((
                                            {|RH5108:int|} x) => x)}  b""";
                                    }
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     int Run(Func<int, int> f) => f(1);

                                     void M()
                                     {
                                         var a = $"a {Run((int x) => x)}  b";
                                         var b = $@"a {Run((int x) => x)}  b";
                                         var c = $"""a {Run((int x) => x)}  b""";
                                     }
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a lambda whose opening parenthesis starts a line keeps the parenthesis in its line and column,
    /// and that a comment behind the comma on the line above it, one behind the equals sign on the line above it, and one below
    /// the closing parenthesis lie outside the list, on lines the fix does not change, and keep the fix, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-003")]
    [Requirement("RH5108-004")]
    public async Task FixKeepsTheOpeningParenthesisOfALambdaThatStartsALineAndTheCommentsOutsideTheList(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void Run(int n, Func<int, int, int> f)
                                    {
                                    }

                                    void M()
                                    {
                                        Run(1,
                                            (
                                                {|RH5108:int|} x, int y) => x);
                                        Run(2, // behind the comma
                                            (
                                                {|RH5108:int|} x,
                                                int y) => x);
                                        Func<int, int> f = // before
                                            (
                                            {|RH5108:int|} x)
                                                // behind
                                                => x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void Run(int n, Func<int, int, int> f)
                                     {
                                     }

                                     void M()
                                     {
                                         Run(1,
                                             (int x, int y) => x);
                                         Run(2, // behind the comma
                                             (int x,
                                              int y) => x);
                                         Func<int, int> f = // before
                                             (int x)
                                                 // behind
                                                 => x;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment or a directive on a line of its own in front of the opening parenthesis of a lambda, which is
    /// the leading trivia of the parenthesis and so part of the list, keeps the diagnostic and withholds the fix, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-004")]
    public async Task CommentOrDirectiveInFrontOfTheOpeningParenthesisOfALambdaThatStartsALineWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void Run(int n, Func<int, int> f)
                                    {
                                    }

                                    void M()
                                    {
                                        Run(1,
                                            // c
                                            (
                                                {|RH5108:int|} x) => x);
                                        Run(2,
                                #pragma warning disable CS0168
                                            (
                                                {|RH5108:int|} x) => x);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment or a directive behind the first parameter of a primary constructor, an extension block, a
    /// lambda, and an anonymous method keeps the diagnostic and withholds the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-004")]
    public async Task CommentOrDirectiveInTheListOfAPrimaryConstructorAnExtensionBlockOrAnAnonymousFunctionWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class P(
                                    {|RH5108:int|} a, // c
                                    int b)
                                {
                                    public int A => a + b;
                                }

                                struct S(
                                    {|RH5108:int|} a,
                                #pragma warning disable CS0168
                                    int b)
                                {
                                    public int A => a + b;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = (
                                            {|RH5108:int|} x // c
                                            ) => x;
                                        Func<int, int, int> g = delegate (
                                            {|RH5108:int|} x, /* c */ int y) { return x; };
                                    }
                                }

                                static class E
                                {
                                    extension(
                                        {|RH5108:int|} /* c */ value)
                                    {
                                        public int Twice() => value * 2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the lists of a primary constructor, an extension block, a lambda, and an anonymous method are reported
    /// in a document with a syntax error elsewhere and that no fix is offered for them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-005")]
    public async Task NoFixIsOfferedForAPrimaryConstructorAnExtensionBlockOrAnAnonymousFunctionInADocumentWithASyntaxError()
    {
        const string testData = """
                                using System;

                                class P(
                                    {|RH5108:int|} a)
                                {
                                    public int A => a;
                                }

                                struct S(
                                    {|RH5108:int|} a)
                                {
                                    public int A => a;
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = (
                                            {|RH5108:int|} x) => x;
                                        Func<int, int> g = delegate (
                                            {|RH5108:int|} x) { return x; };
                                    }

                                    void N()
                                    {
                                        int x = 1
                                    }
                                }

                                static class E
                                {
                                    extension(
                                        {|RH5108:int|} value)
                                    {
                                        public int Twice() => value * 2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that one Fix All application lays out the list of a lambda and the list of the lambda that is its body, which
    /// end up on one line, and the lists of an anonymous method and of one in its block, as the single fixes applied one
    /// after another in document order do, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5108-003")]
    public async Task FixAllLaysOutTheListsOfNestedLambdasAndAnonymousMethods(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, Func<int, int>> n = (
                                            {|RH5108:int|} a) => (
                                            {|RH5108:int|} c) => a + c;
                                        Func<int, Func<int, int, int>> o = (
                                            {|RH5108:int|} a) => (
                                            {|RH5108:int|} c,
                                            int d) => a + c + d;
                                        Func<int, Func<int, int>> p = delegate (
                                            {|RH5108:int|} a) { return delegate (
                                            {|RH5108:int|} c) { return a + c; }; };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, Func<int, int>> n = (int a) => (int c) => a + c;
                                         Func<int, Func<int, int, int>> o = (int a) => (int c,
                                                                                        int d) => a + c + d;
                                         Func<int, Func<int, int>> p = delegate (int a) { return delegate (int c) { return a + c; }; };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application lays out a method's parameter list and the parameter list of a lambda on the
    /// line that the method's fix moves, as the single fixes applied one after another in document order do, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5108-003")]
    public async Task FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int F(Func<int, int, int> f) => 0;

                                    int M(
                                        {|RH5108:int|} a,
                                        int b) => F((
                                            {|RH5108:int|} x,
                                            int y) => x);
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int F(Func<int, int, int> f) => 0;

                                     int M(int a,
                                           int b) => F((int x,
                                                        int y) => x);
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: the fix joins a wrapped tuple type inside a parameter, so the parameter list it lays out stands on one
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5108-003")]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-063")]
    public async Task VerifyFixJoinsATupleTypeInAParameter(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(
                                        {|RH5108:int|} a, (int A,
                                                int B) p)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int A, int B) p)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5108-004: a <c>/** */</c> comment in front of the opening parenthesis withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-004")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void U /** note */ (
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the name, in front of an opening parenthesis on the next line, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-004")]
    public async Task SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void U /// note
                                        (
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between the token in front of the opening parenthesis and the parenthesis withholds the fix in every
    /// documentation mode, as a <c>/* */</c> comment does, because the fix would change the line that the comment shares with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void U /** note */ (
                                        {|RH5108:int|} a,
                                        int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH5108-004: inside an interpolated string that spans lines, where RH5104 does not report the comment, a
    /// <c>/** */</c> comment in front of the opening parenthesis withholds the fix where documentation comments are parsed, and keeps it where they are
    /// not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5108-004")]
    public async Task SpecExampleDocumentationCommentInFrontOfTheOpeningParenthesisInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N() => $"""
                                        {F(() =>
                                        {
                                            int L /** note */ (
                                                {|RH5108:int|} a,
                                                int b) => a;

                                            return L(1, 2);
                                        })}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N() => $"""
                                         {F(() =>
                                         {
                                             int L /** note */ (int a,
                                                                int b) => a;

                                             return L(1, 2);
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Writes a document that holds the given parameter list once for every kind of owner, and for a lambda in a local
    /// declaration, a field, and an argument
    /// </summary>
    /// <param name="parameterList">Parameter list, with its parentheses</param>
    /// <returns>The document, which need not compile</returns>
    private static string WriteListOfEveryOwner(string parameterList)
    {
        const string template = """
                                using System;

                                delegate void D$list$;

                                record R$list$;

                                record struct T$list$;

                                union U$list$;

                                class P$list$
                                {
                                }

                                struct S$list$
                                {
                                }

                                interface I$list$
                                {
                                }

                                static class E
                                {
                                    extension$list$
                                    {
                                    }
                                }

                                class C
                                {
                                    Func<int, int, int> _field = $list$ => 0;

                                    C$list$
                                    {
                                    }

                                    public static C operator +$list$ => null;

                                    public static implicit operator int$list$ => 0;

                                    void M$list$
                                    {
                                        void L$list$
                                        {
                                        }

                                        Func<int, int, int> f = $list$ => 0;
                                        Func<int, int, int> g = delegate $list$ { return 0; };

                                        N($list$ => 0);
                                    }
                                }
                                """;

        return template.Replace("$list$", parameterList);
    }

    /// <summary>
    /// Verifies that the parameter list keeps the diagnostic and that no fix is offered in the given documentation mode, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="listTail">The text of the parameter list behind the name of the first parameter</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyListWithholdsTheFix(string listTail, DocumentationMode documentationMode)
    {
        var testData = $$"""
                         class C
                         {
                             void M(
                                 {|RH5108:int|} a{{listTail}}
                             {
                             }
                         }
                         """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void MethodA(
                                        {|#0:int|} first,
                                        int second)
                                    {
                                    }

                                    void MethodB(
                                        {|#1:int|} first,
                                        int second, int third)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     void MethodA(int first,
                                                  int second)
                                     {
                                     }

                                     void MethodB(int first,
                                                  int second,
                                                  int third)
                                     {
                                     }
                                 }
                                 """;

        // Each fix lays out its own parameter list; the two lists are separated by a complete method body, so neither fix
        // moves the other list; a list on a line that an earlier fix moves is covered by
        // FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}