using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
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
    /// Verifies the third spec example of RH5108-003: a comment behind the closing parenthesis and a comment on the line of
    /// the token in front of the opening parenthesis lie outside the list and keep the fix, under LF and CRLF line endings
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
                                        int b) // after
                                    {
                                    }

                                    void N /* note */ (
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
                                            int b) // after
                                     {
                                     }

                                     void N /* note */ (int a,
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
    /// Verifies that a documentation comment in the parameter list, at the end of a line, on a line of its own, or between two
    /// tokens of a line, keeps the diagnostic and withholds the fix in every documentation mode, under LF and CRLF line
    /// endings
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
    [DataRow(", /** c */ int b,\n        int c)", DocumentationMode.Parse, DisplayName = "Delimited, followed by a parameter, Parse")]
    [DataRow(", /** c */ int b,\n        int c)", DocumentationMode.Diagnose, DisplayName = "Delimited, followed by a parameter, Diagnose")]
    [DataRow(", /** c */ int b,\n        int c)", DocumentationMode.None, DisplayName = "Delimited, followed by a parameter, None")]
    [DataRow(",\n        /** c */\n        int b)", DocumentationMode.Parse, DisplayName = "Delimited, own line, Parse")]
    [DataRow(",\n        /** c */\n        int b)", DocumentationMode.Diagnose, DisplayName = "Delimited, own line, Diagnose")]
    [DataRow(",\n        /** c */\n        int b)", DocumentationMode.None, DisplayName = "Delimited, own line, None")]
    [Requirement("RH5108-004")]
    public async Task DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string listTail, DocumentationMode documentationMode)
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

    #endregion // Tests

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

        // Each fix lays out its own parameter list; the two lists are separated by a complete method body, and no list
        // RH5108 reports can stand on a line that the fix of another list moves, so the scenario proves that both lists
        // are laid out in one Fix All application
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}