using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer"/> and <see cref="RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests : BatchCodeFixTestsBase<RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer, RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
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
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-002")]
    [Requirement("RH5105-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                    {|#0:(|}int value)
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

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for constructors
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyConstructorIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass
                                    {|#0:(|}int value)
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

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a comment sits in the gap before the parenthesis, because the
    /// formatter refuses to collapse the opening parenthesis across that comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                    // why
                                    (int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a preprocessor directive sits in the gap before the parenthesis,
    /// because the formatter refuses to collapse the opening parenthesis across that directive.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDirectiveIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                #if FEATURE
                                #endif
                                    (int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix is not offered when a comment sits in the gap before the parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixIsNotOfferedWhenCommentIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                    // why
                                    (int value)
                                    {
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the fix is not offered when a preprocessor directive sits in the gap before the parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixIsNotOfferedWhenDirectiveIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                #if FEATURE
                                #endif
                                    (int value)
                                    {
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for local functions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyLocalFunctionIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Outer()
                                    {
                                        void Local
                                        {|#0:(|}int value)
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

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for operators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyOperatorIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static TestClass operator +
                                    {|#0:(|}TestClass left, TestClass right)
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

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for conversion operators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyConversionOperatorIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static implicit operator int
                                    {|#0:(|}TestClass value)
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

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for delegate declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyDelegateIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal delegate void TestDelegate
                                {|#0:(|}int value);
                                """;
        const string fixedData = """
                                 internal delegate void TestDelegate(int value);
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for record declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyRecordIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal record TestRecord
                                {|#0:(|}int Value);
                                """;
        const string fixedData = """
                                 internal record TestRecord(int Value);
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for record struct declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-003")]
    public async Task VerifyRecordStructIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal record struct TestRecord
                                {|#0:(|}int Value);
                                """;
        const string fixedData = """
                                 internal record struct TestRecord(int Value);
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that every remaining syntax-valid direct parameter-list parent with an intrinsic opening anchor is covered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-002")]
    public async Task VerifyRemainingDirectParameterListParentsAreDetected()
    {
        const string testData = """
                                using System;

                                internal class Primary
                                {|#0:(|}int value)
                                {
                                    ~Primary
                                    {|#1:(|})
                                    {
                                    }

                                    void Method()
                                    {
                                        Func<int, int> parenthesized =
                                        (int item) => item;
                                        Func<int, int> anonymous = delegate
                                        {|#2:(|}int item) { return item; };
                                    }
                                }

                                internal struct Value
                                {|#3:(|}int value)
                                {
                                }

                                internal interface Contract
                                {|#4:(|}int value)
                                {
                                }

                                extension
                                {|#5:(|}string value)
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies that parenthesized lambdas are ignored because their opening parenthesis belongs to the expression and
    /// has no declaration-internal anchor
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    public async Task VerifyParenthesizedLambdasAreIgnored()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    void Method()
                                    {
                                        Func<int, int> inline = (int item) => item;

                                        Accept("callback",
                                               (int item) => item);
                                    }

                                    void Accept(string name, Func<int, int> callback)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that malformed syntax is ignored and simple lambdas remain outside the rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyMalformedSyntaxAndSimpleLambdaAreIgnored()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    Func<int, int> simple = value => value;

                                    void Broken
                                    (
                                }
                                """;

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a syntax error in an unrelated member suppresses the rule for the whole file, including a
    /// well-formed declaration elsewhere in that file that would otherwise be reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-JOIN-002")]
    public async Task VerifyUnrelatedSyntaxErrorSuppressesTheWholeFile()
    {
        const string testData = """
                                internal class Example
                                {
                                    private int _broken = ;

                                    private void Valid
                                    (int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the same declaration is reported once the unrelated syntax error is removed, so the
    /// suppression above is caused by the error and not by the shape of the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("SHARED-JOIN-002")]
    public async Task VerifySameDeclarationIsReportedWithoutTheUnrelatedSyntaxError()
    {
        const string testData = """
                                internal class Example
                                {
                                    private void Valid
                                    {|#0:(|}int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a block comment follows the declaration's name on its line,
    /// because the gap in front of the parenthesis holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentFollowsTheDeclarationName()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method /* why */
                                        (int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when disabled text sits in the gap in front of the parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDisabledTextIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                #if false
                                        Disabled
                                #endif
                                        (int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list from the new column of the parenthesis, so the further parameter is
    /// aligned under the first one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-003")]
    public async Task VerifyFixAlignsTheRemainingParametersUnderTheFirst()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                        {|#0:(|}int first,
                                               int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix joins the parenthesis under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-003")]
    public async Task VerifyIssueIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                        {|#0:(|}int value)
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
                     Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the union example of RH5105-001: the opening parenthesis of a union's case-type list below its name is
    /// reported and joined to the name
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-002")]
    [Requirement("RH5105-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task UnionCaseTypeListOpeningParenthesisBelowNameIsReportedAndJoined(string endOfLine)
    {
        const string testCode = """
                                union U
                                    {|RH5105:(|}int, string);

                                union V(int, string);

                                public class C
                                {
                                    union N<T>
                                        {|RH5105:(|}T, string)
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
                                     union N<T>(T, string)
                                     {
                                         public int X => 1;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the opening parenthesis of a union's case-type list is not reported when a comment or a directive
    /// sits between the name and the parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-001")]
    public async Task UnionCaseTypeListOpeningParenthesisBehindCommentOrDirectiveIsNotReported()
    {
        const string testCode = """
                                union U // note
                                    (int, string);

                                union V
                                #pragma warning disable CS0168
                                    (int, string);
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies the spec example of RH5105-003: the fix moves the opening parenthesis behind the token in front of it and lays
    /// out the parameter list from its new column, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    public async Task SpecExampleFixLaysOutTheParameterList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M
                                        {|RH5105:(|}int a,
                                               int b)
                                    {
                                    }
                                }

                                delegate void D
                                    {|RH5105:(|}int a,
                                    int b);
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                     }
                                 }

                                 delegate void D(int a,
                                                 int b);
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(fixedData);
    }

    /// <summary>
    /// Verifies that the fix puts parameters that share a line among wrapped ones each on a line of their own, aligned under
    /// the first one, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    public async Task FixSplitsParametersThatShareALineAmongWrappedOnes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void P
                                        {|RH5105:(|}int a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void P(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the closing parenthesis lies outside the list and keeps the fix, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    [Requirement("RH5105-004")]
    public async Task CommentBehindTheClosingParenthesisKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M
                                        {|RH5105:(|}int a,
                                        int b) // after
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
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example of RH5105-004: a comment in the parameter list keeps the diagnostic and withholds the fix,
    /// under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-004")]
    public async Task SpecExampleCommentInTheListWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void M
                                        {|RH5105:(|}int a, // first
                                        int b)
                                    {
                                    }

                                    void N
                                        {|RH5105:(|}int a,
                                        // second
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
    /// Verifies that a comment, a directive, or disabled text in each gap of the parameter list, and inside a parameter, keeps
    /// the diagnostic and withholds the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // all\n        int a,\n        int b)", DisplayName = "End-of-line comment behind the opening parenthesis")]
    [DataRow("/* c */ int a,\n        int b)", DisplayName = "Delimited comment in front of the first parameter")]
    [DataRow("int a /* c */,\n        int b)", DisplayName = "Delimited comment in front of a comma")]
    [DataRow("int a, /* c */ int b,\n        int c)", DisplayName = "Delimited comment between two parameters on one line")]
    [DataRow("int a,\n        int b /* c */)", DisplayName = "Delimited comment in front of the closing parenthesis")]
    [DataRow("int /* c */ a,\n        int b)", DisplayName = "Delimited comment inside a parameter")]
    [DataRow("int a,\n#pragma warning disable CS0168\n        int b)", DisplayName = "Pragma between two parameters")]
    [DataRow("int a,\n#if false\n        int x,\n#endif\n        int b)", DisplayName = "Disabled text between two parameters")]
    [DataRow("int a,\n#if DEBUG\n        int x,\n#endif\n        int b)", DisplayName = "Conditional directive around a parameter")]
    [Requirement("RH5105-004")]
    public async Task CommentOrDirectiveInTheListWithholdsTheFix(string list)
    {
        var testData = $$"""
                         class C
                         {
                             void M
                                 {|RH5105:(|}{{list}}
                             {
                             }
                         }
                         """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse);
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
        }
    }

    /// <summary>
    /// Verifies that a single-line documentation comment in the parameter list keeps the diagnostic and withholds the fix in every
    /// documentation mode, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int a, /// c\n        int b)", DocumentationMode.Parse, DisplayName = "Single-line, ending the line, Parse")]
    [DataRow("int a, /// c\n        int b)", DocumentationMode.Diagnose, DisplayName = "Single-line, ending the line, Diagnose")]
    [DataRow("int a, /// c\n        int b)", DocumentationMode.None, DisplayName = "Single-line, ending the line, None")]
    [DataRow("int a,\n        /// c\n        int b)", DocumentationMode.Parse, DisplayName = "Single-line, own line, Parse")]
    [DataRow("int a,\n        /// c\n        int b)", DocumentationMode.Diagnose, DisplayName = "Single-line, own line, Diagnose")]
    [DataRow("int a,\n        /// c\n        int b)", DocumentationMode.None, DisplayName = "Single-line, own line, None")]
    [Requirement("RH5105-004")]
    public async Task SingleLineDocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string list, DocumentationMode documentationMode)
    {
        await VerifyListWithholdsTheFix(list, documentationMode);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in the parameter list keeps the diagnostic and withholds the fix in every
    /// documentation mode, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int a, /** c */ int b,\n        int c)", DocumentationMode.Parse, DisplayName = "Delimited, followed by a parameter, Parse")]
    [DataRow("int a, /** c */ int b,\n        int c)", DocumentationMode.Diagnose, DisplayName = "Delimited, followed by a parameter, Diagnose")]
    [DataRow("int a, /** c */ int b,\n        int c)", DocumentationMode.None, DisplayName = "Delimited, followed by a parameter, None")]
    [DataRow("int a, /** c */\n        int b)", DocumentationMode.Parse, DisplayName = "Delimited, ending the line, Parse")]
    [DataRow("int a, /** c */\n        int b)", DocumentationMode.Diagnose, DisplayName = "Delimited, ending the line, Diagnose")]
    [DataRow("int a, /** c */\n        int b)", DocumentationMode.None, DisplayName = "Delimited, ending the line, None")]
    [Requirement("RH5105-004")]
    public async Task DelimitedDocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string list, DocumentationMode documentationMode)
    {
        await VerifyListWithholdsTheFix(list, documentationMode);
    }

    /// <summary>
    /// Verifies the withheld spec example of RH5105-005: a parameter whose first token stands on the line of the reported
    /// opening parenthesis and that ends on a later line keeps the diagnostic and withholds the fix, whether the join shifts
    /// it right or left, whether it is the only parameter, and whether it is the first parameter or a later one on that line,
    /// under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-005")]
    public async Task SpecExampleParameterThatSpansLinesFromTheParenthesisLineWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void N
                                        {|RH5105:(|}int a = 1 +
                                                 2,
                                        int b = 0)
                                    {
                                    }

                                    void O
                                                        {|RH5105:(|}int a = 1 +
                                                                 2,
                                        int b = 0)
                                    {
                                    }

                                    void P
                                        {|RH5105:(|}int a = 1 +
                                                 2)
                                    {
                                    }

                                    void Q
                                        {|RH5105:(|}int a, int b = 3 +
                                                        4)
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
    /// Verifies that a parameter whose first token stands on the line of the reported opening parenthesis and that ends on a
    /// later line withholds the fix for every kind of later line: the content and closing lines of a raw string, the lines of
    /// a verbatim string, and a parameter name below its type, for the first parameter, a later one on that line, and a list
    /// of one parameter, with the join shifting the line right or left, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The opening parenthesis with its indentation, and the parameter list behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        {|RH5105:(|}string s = \"\"\"\n            x\n            \"\"\",\n        int b = 0)", DisplayName = "Raw string, first parameter, join shifts right")]
    [DataRow("                        {|RH5105:(|}string s = \"\"\"\n                            x\n                            \"\"\",\n        int b = 0)", DisplayName = "Raw string, first parameter, join shifts left")]
    [DataRow("        {|RH5105:(|}string s = \"\"\"\n            x\n            \"\"\")", DisplayName = "Raw string, list of one parameter")]
    [DataRow("        {|RH5105:(|}int a, string s = \"\"\"\n            x\n            \"\"\")", DisplayName = "Raw string, later parameter on the parenthesis line")]
    [DataRow("        {|RH5105:(|}string s = @\"x\ny\",\n        int b = 0)", DisplayName = "Verbatim string, first parameter")]
    [DataRow("        {|RH5105:(|}int\n            a,\n        int b)", DisplayName = "Parameter name below its type, first parameter")]
    [DataRow("        {|RH5105:(|}int a = 1 +\n                 2, int b = 0)", DisplayName = "First parameter ends on the line of the next parameter")]
    [DataRow("        {|RH5105:(|}int a, int b = 1 +\n                2, int c = 0)", DisplayName = "Middle of three parameters, followed by one on its last line")]
    [Requirement("RH5105-005")]
    public async Task ParameterThatSpansLinesFromTheParenthesisLineWithholdsTheFix(string list)
    {
        var testData = $$"""
                         class C
                         {
                             void M
                         {{list}}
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
    /// Verifies the kept spec example of RH5105-005: a parameter that spans lines but starts a later line than the opening
    /// parenthesis keeps the fix, and moves as one piece with its first token, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    [Requirement("RH5105-005")]
    public async Task SpecExampleParameterThatSpansLinesFromALaterLineKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void R
                                        {|RH5105:(|}int a,
                                        int b = 1 +
                                                2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void R(int a,
                                            int b = 1 +
                                                    2)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the kept side of RH5105-005 next to its withheld side: parameters that stand on the line of the opening
    /// parenthesis from their first to their last token, followed by a parameter that spans lines from a later line, keep the
    /// fix when the join shifts the line left, and a raw string that starts a later line moves as one piece with its
    /// parameter, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    [Requirement("RH5105-005")]
    public async Task ParameterThatSpansLinesFromALaterLineKeepsTheFix(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void R
                                                        {|RH5105:(|}int a,
                                        int b = 1 +
                                                2)
                                    {
                                    }

                                    void S
                                        {|RH5105:(|}int a,
                                        string s = """
                                            x
                                            """)
                                    {
                                    }

                                    void T
                                                        {|RH5105:(|}int a, int b,
                                        int c = 1 +
                                                2)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void R(int a,
                                            int b = 1 +
                                                    2)
                                     {
                                     }

                                     void S(int a,
                                            string s = """
                                                x
                                                """)
                                     {
                                     }

                                     void T(int a,
                                            int b,
                                            int c = 1 +
                                                    2)
                                     {
                                     }
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All lays out a parameter list whose fix RH5105-005 keeps and leaves a list whose fix it withholds as
    /// written, with its diagnostic still reported, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5105-005")]
    public async Task FixAllLeavesAListWhoseFixIsWithheldForAParameterThatSpansLines()
    {
        const string testData = """
                                class C
                                {
                                    void M
                                        {|RH5105:(|}int a,
                                        int b)
                                    {
                                    }

                                    void N
                                        {|RH5105:(|}int a = 1 +
                                                 2,
                                        int b = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                     }

                                     void N
                                         {|RH5105:(|}int a = 1 +
                                                  2,
                                         int b = 0)
                                     {
                                     }
                                 }
                                 """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testData, endOfLine),
                         ConvertEndOfLine(fixedData, endOfLine),
                         static test =>
                                {
                                    // The diagnostic whose fix is withheld stays and is marked in the expected source
                                    test.FixedState.MarkupHandling = MarkupMode.Allow;
                                    test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                });
        }
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of a record, a record struct, a delegate, the case-type list of a
    /// union, the primary constructor of a class and of a struct, and the parameter of an extension block, and leaves the
    /// body behind the closing parenthesis where it is, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    public async Task FixLaysOutTheParameterListOfEveryKindOfType(string endOfLine)
    {
        const string testData = """
                                record R
                                    {|RH5105:(|}int A,
                                    int B);

                                record struct S
                                    {|RH5105:(|}int A,
                                    int B, int C);

                                delegate void D
                                    {|RH5105:(|}int a,
                                    int b);

                                union U
                                    {|RH5105:(|}int, string,
                                    long);

                                class P
                                    {|RH5105:(|}int a,
                                    int b)
                                {
                                    public int Sum => a + b;
                                }

                                struct Q
                                    {|RH5105:(|}int a,
                                    int b)
                                {
                                    public int Sum => a + b;
                                }

                                static class X
                                {
                                    extension
                                        {|RH5105:(|}string s)
                                    {
                                        public int Size => s.Length;
                                    }
                                }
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

                                 class P(int a,
                                         int b)
                                 {
                                     public int Sum => a + b;
                                 }

                                 struct Q(int a,
                                          int b)
                                 {
                                     public int Sum => a + b;
                                 }

                                 static class X
                                 {
                                     extension(string s)
                                     {
                                         public int Size => s.Length;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of a constructor with an initializer on the next line, a finalizer,
    /// a generic method with a constraint, an expression-bodied operator, a conversion operator, a local function, and an
    /// anonymous method, and leaves the tokens and the body behind the closing parenthesis where they are, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-003")]
    public async Task FixLaysOutTheParameterListOfEveryKindOfMember(string endOfLine)
    {
        const string testData = """
                                using System;

                                class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    public C
                                        {|RH5105:(|}int a,
                                        int b)
                                        : base(a)
                                    {
                                    }

                                    ~C
                                        {|RH5105:(|})
                                    {
                                    }

                                    void G<T>
                                        {|RH5105:(|}T a,
                                        T b)
                                        where T : class
                                    {
                                    }

                                    public static C operator +
                                        {|RH5105:(|}C a,
                                        C b) => a;

                                    public static implicit operator int
                                        {|RH5105:(|}C a) => 0;

                                    void M()
                                    {
                                        void L
                                            {|RH5105:(|}int x,
                                            int y)
                                        {
                                        }

                                        Func<int, int, int> g = delegate
                                            {|RH5105:(|}int x,
                                            int y)
                                        {
                                            return x;
                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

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

                                     ~C()
                                     {
                                     }

                                     void G<T>(T a,
                                               T b)
                                         where T : class
                                     {
                                     }

                                     public static C operator +(C a,
                                                                C b) => a;

                                     public static implicit operator int(C a) => 0;

                                     void M()
                                     {
                                         void L(int x,
                                                int y)
                                         {
                                         }

                                         Func<int, int, int> g = delegate(int x,
                                                                          int y)
                                         {
                                             return x;
                                         };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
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
                                    void M
                                        {|RH5105:(|}int a,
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
                                    void M
                                        {|RH5105:(|}int a,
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
    /// Verifies that one Fix All application lays out a method's parameter list and the parameter list of an anonymous method
    /// on a line that the method's fix moves, as the single fixes applied one after another in document order do, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5105-003")]
    public async Task FixAllLaysOutAnAnonymousMethodParameterListOnALineTheFixOfAnEarlierListMoves(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int F(Func<int, int, int> f) => 0;

                                    int M
                                        {|RH5105:(|}int a,
                                        int b) => F(delegate
                                            {|RH5105:(|}int x,
                                            int y) { return x; });
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int F(Func<int, int, int> f) => 0;

                                     int M(int a,
                                           int b) => F(delegate(int x,
                                                                int y) { return x; });
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which changes only the line breaks of a parameter list, keeps the member in front of the method
    /// and the closing brace of the type behind it on the method's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheMemberInFrontAndTheClosingBraceBehindOnTheMethodsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; void M
                                        {|RH5105:(|}int x) { } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a; void M(int x) { } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the parameter list keeps the diagnostic and that no fix is offered in the given documentation mode, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyListWithholdsTheFix(string list, DocumentationMode documentationMode)
    {
        var testData = $$"""
                         class C
                         {
                             void M
                                 {|RH5105:(|}{{list}}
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
                                    void MethodA
                                    {|#0:(|}int first,
                                    int second)
                                    {
                                    }

                                    void MethodB
                                    {|#1:(|}int first,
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

        // Each fix moves its own opening parenthesis and lays out its own parameter list; the two lists are separated by a
        // complete method body, so neither fix moves the other list; a list on a line that an earlier fix moves is covered by
        // FixAllLaysOutAnAnonymousMethodParameterListOnALineTheFixOfAnEarlierListMoves
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}