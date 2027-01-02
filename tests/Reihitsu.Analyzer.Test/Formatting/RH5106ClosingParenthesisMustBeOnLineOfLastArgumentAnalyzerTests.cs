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
/// Test methods for <see cref="RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer"/> and <see cref="RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests : BatchCodeFixTestsBase<RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer, RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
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
    [Requirement("RH5106-001")]
    [Requirement("RH5106-002")]
    [Requirement("RH5106-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first,
                                                int second
                                    {|#0:)|}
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

        await Verify(testData, fixedData, Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that methods are valid when the closing parenthesis is on the line of the last argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    public async Task VerifyNoDiagnosticsWhenClosingParenthesisIsOnLastArgumentLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first,
                                                int second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed for constructors
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("RH5106-003")]
    public async Task VerifyConstructorIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass(int first,
                                              int second
                                    {|#0:)|}
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass(int first,
                                               int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported and no fix is offered when the token gap contains a preprocessor
    /// directive, because the formatter refuses to collapse the closing parenthesis across that directive.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticAndNoCodeFixWhenDirectivesArePresent()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                #if FEATURE
                                                , int second
                                #endif
                                    )
                                    {
                                    }
                                }
                                """;
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method(int first
                                   #if FEATURE
                                                   , int second
                                   #endif
                                       )
                                       {
                                       }
                                   }
                                   """;

        await Verify(testData);

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .First()
                                                               .ParameterList
                                                               .CloseParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported and no fix is offered when a comment sits in the gap before the
    /// closing parenthesis, because the formatter refuses to collapse across that comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticAndNoCodeFixWhenCommentIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first,
                                                int second // note
                                    )
                                    {
                                    }
                                }
                                """;

        await Verify(testData);

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .First()
                                                               .ParameterList
                                                               .CloseParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that parameter-list closers are checked for the remaining direct parent shapes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("RH5106-002")]
    public async Task VerifyRemainingDirectParameterListParentsAreDetected()
    {
        const string testData = """
                                using System;

                                internal class Primary(int value
                                {|#0:)|}
                                {
                                    ~Primary(
                                    {|#1:)|}
                                    {
                                    }

                                    void Method()
                                    {
                                        void Local(int item
                                        {|#7:)|}
                                        {
                                        }

                                        Func<int, int> parenthesized = (int item
                                        {|#2:)|} => item;
                                        Func<int, int> anonymous = delegate(int item
                                        {|#3:)|} { return item; };
                                    }

                                    public static Primary operator +(Primary left, Primary right
                                    {|#8:)|} => left;

                                    public static implicit operator int(Primary value
                                    {|#9:)|} => 0;
                                }

                                internal struct Value(int value
                                {|#4:)|}
                                {
                                }

                                internal interface Contract(int value
                                {|#5:)|}
                                {
                                }

                                extension(string value
                                {|#6:)|}
                                {
                                }

                                internal delegate void Handler(int value
                                {|#10:)|};

                                internal record Item(int value
                                {|#11:)|};

                                internal record struct Pair(int value
                                {|#12:)|};
                                """;

        await Verify(testData,
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat, 13));
    }

    /// <summary>
    /// Verifies that malformed parameter lists do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyMalformedSyntaxIsIgnored()
    {
        const string testData = """
                                internal class Example
                                {
                                    void Broken(
                                }
                                """;

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a syntax error in an unrelated member suppresses the rule for the whole file, including a
    /// well-formed parameter list elsewhere in that file that would otherwise be reported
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

                                    private void Valid(int first,
                                                       int second
                                                       )
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the same parameter list is reported once the unrelated syntax error is removed, so the
    /// suppression above is caused by the error and not by the shape of the parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("SHARED-JOIN-002")]
    public async Task VerifySameParameterListIsReportedWithoutTheUnrelatedSyntaxError()
    {
        const string testData = """
                                internal class Example
                                {
                                    private void Valid(int first,
                                                       int second
                                                       {|#0:)|}
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the closing parenthesis of a parameter list without parameters is reported when it starts a line
    /// below the opening parenthesis, and that the fix joins it to the opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("RH5106-002")]
    [Requirement("RH5106-003")]
    public async Task VerifyEmptyParameterListIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        {|#0:)|}
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a block comment ends in front of the closing parenthesis on its
    /// line, because the gap in front of the parenthesis holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentPrecedesTheClosingParenthesis()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first,
                                                int second
                                                /* end */ )
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when disabled text sits in the gap in front of the closing parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDisabledTextIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first,
                                                int second
                                #if false
                                                , int third
                                #endif
                                    )
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix joins the closing parenthesis under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-003")]
    public async Task VerifyIssueIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first,
                                                int second
                                    {|#0:)|}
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

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the union example of RH5106-001: the closing parenthesis of a union's case-type list below the last
    /// case type is reported and joined to it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    [Requirement("RH5106-002")]
    [Requirement("RH5106-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task UnionCaseTypeListClosingParenthesisBelowLastCaseTypeIsReportedAndJoined(string endOfLine)
    {
        const string testCode = """
                                union U(int, string
                                    {|RH5106:)|};

                                union V(int, string);

                                public class C
                                {
                                    union N(int, string
                                        {|RH5106:)|}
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
    /// Verifies that the closing parenthesis of a union's case-type list is not reported when a comment or a directive
    /// sits in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-001")]
    public async Task UnionCaseTypeListClosingParenthesisBehindCommentOrDirectiveIsNotReported()
    {
        const string testCode = """
                                union U(int, string // note
                                    );

                                union V(int, string
                                #pragma warning disable CS0168
                                    );
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies the spec example of RH5106-003: the fix lays out the parameter list of a method and of a lambda, whose body
    /// keeps its line, and joins the closing parenthesis of a list without parameters to the opening one, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-003")]
    public async Task SpecExampleFixLaysOutTheParameterList(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(int a,
                                        int b
                                        {|RH5106:)|}
                                    {
                                        Func<int, int, int> f = (int x,
                                            int y
                                            {|RH5106:)|} => x;
                                    }

                                    void N(
                                        {|RH5106:)|}
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                         Func<int, int, int> f = (int x,
                                                                  int y) => x;
                                     }

                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(fixedData);
    }

    /// <summary>
    /// Verifies that the fix also puts a first parameter below the opening parenthesis behind it and aligns the further
    /// parameters under it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-003")]
    public async Task FixPutsAFirstParameterBelowTheOpeningParenthesisBehindIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        int a,
                                        int b
                                        {|RH5106:)|}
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
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the closing parenthesis of a list with one parameter, and puts parameters that share a line
    /// among wrapped ones each on a line of their own in a list with three, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-003")]
    public async Task FixLaysOutAListOfOneAndAListOfThreeParameters(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                        {|RH5106:)|}
                                    {
                                    }

                                    void P(int a, int b,
                                        int c
                                        {|RH5106:)|}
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

                                     void P(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment below the closing parenthesis and a comment on the line of the token in front of the opening
    /// parenthesis, on lines the fix does not change, lie outside the list and keep the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-003")]
    [Requirement("RH5106-004")]
    public async Task CommentsOutsideTheListKeepTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a,
                                        int b
                                        {|RH5106:)|}
                                        // after
                                    {
                                    }

                                    void N /* note */
                                        (int a,
                                        int b
                                        {|RH5106:)|}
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
    /// Verifies the spec example of RH5106-004: a comment in the parameter list keeps the diagnostic and withholds the fix,
    /// under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5106-004")]
    public async Task SpecExampleCommentInTheListWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, // first
                                        int b
                                        {|RH5106:)|}
                                    {
                                    }

                                    void N( // all
                                        int a,
                                        int b
                                        {|RH5106:)|}
                                    {
                                    }

                                    void O(int a,
                                        // second
                                        int b
                                        {|RH5106:)|}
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
    /// Verifies that a comment, a directive, or disabled text in each further gap of the parameter list, and inside a
    /// parameter, keeps the diagnostic and withholds the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis, up to the line of the closing one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* c */ int a,\n        int b", DisplayName = "Delimited comment in front of the first parameter")]
    [DataRow("\n        // c\n        int a,\n        int b", DisplayName = "Comment on a line of its own in front of the first parameter")]
    [DataRow("int a /* c */,\n        int b", DisplayName = "Delimited comment in front of a comma")]
    [DataRow("int a, /* c */ int b,\n        int c", DisplayName = "Delimited comment between two parameters on one line")]
    [DataRow("int /* c */ a,\n        int b", DisplayName = "Delimited comment inside a parameter")]
    [DataRow("int a = /* c */ 1,\n        int b = 0", DisplayName = "Delimited comment behind the equals sign of a default value")]
    [DataRow("int a,\n#pragma warning disable CS0168\n        int b", DisplayName = "Pragma between two parameters")]
    [DataRow("int a,\n#if false\n        int x,\n#endif\n        int b", DisplayName = "Disabled text between two parameters")]
    [DataRow("int a,\n#if DEBUG\n        int x,\n#endif\n        int b", DisplayName = "Conditional directive around a parameter")]
    [Requirement("RH5106-004")]
    public async Task CommentOrDirectiveInAFurtherGapOrInsideAParameterWithholdsTheFix(string list)
    {
        var testData = $$"""
                         class C
                         {
                             void M({{list}}
                                 {|RH5106:)|}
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
    /// <param name="list">The text of the parameter list behind the opening parenthesis, up to the line of the closing one</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int a, /// c\n        int b", DocumentationMode.Parse, DisplayName = "Single-line, ending the line, Parse")]
    [DataRow("int a, /// c\n        int b", DocumentationMode.Diagnose, DisplayName = "Single-line, ending the line, Diagnose")]
    [DataRow("int a, /// c\n        int b", DocumentationMode.None, DisplayName = "Single-line, ending the line, None")]
    [DataRow("int a,\n        /// c\n        int b", DocumentationMode.Parse, DisplayName = "Single-line, own line, Parse")]
    [DataRow("int a,\n        /// c\n        int b", DocumentationMode.Diagnose, DisplayName = "Single-line, own line, Diagnose")]
    [DataRow("int a,\n        /// c\n        int b", DocumentationMode.None, DisplayName = "Single-line, own line, None")]
    [Requirement("RH5106-004")]
    public async Task SingleLineDocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string list, DocumentationMode documentationMode)
    {
        await VerifyListWithholdsTheFix(list, documentationMode);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in the parameter list keeps the diagnostic and withholds the fix in every
    /// documentation mode, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis, up to the line of the closing one</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int a, /** c */ int b,\n        int c", DocumentationMode.Parse, DisplayName = "Delimited, followed by a parameter, Parse")]
    [DataRow("int a, /** c */ int b,\n        int c", DocumentationMode.Diagnose, DisplayName = "Delimited, followed by a parameter, Diagnose")]
    [DataRow("int a, /** c */ int b,\n        int c", DocumentationMode.None, DisplayName = "Delimited, followed by a parameter, None")]
    [DataRow("int a, /** c */\n        int b", DocumentationMode.Parse, DisplayName = "Delimited, ending the line, Parse")]
    [DataRow("int a, /** c */\n        int b", DocumentationMode.Diagnose, DisplayName = "Delimited, ending the line, Diagnose")]
    [DataRow("int a, /** c */\n        int b", DocumentationMode.None, DisplayName = "Delimited, ending the line, None")]
    [Requirement("RH5106-004")]
    public async Task DelimitedDocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode(string list, DocumentationMode documentationMode)
    {
        await VerifyListWithholdsTheFix(list, documentationMode);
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
    [Requirement("RH5106-003")]
    public async Task FixLaysOutTheParameterListOfEveryKindOfType(string endOfLine)
    {
        const string testData = """
                                record R(int A,
                                    int B
                                    {|RH5106:)|};

                                record struct S(int A,
                                    int B, int C
                                    {|RH5106:)|};

                                delegate void D(int a,
                                    int b
                                    {|RH5106:)|};

                                union U(int, string,
                                    long
                                    {|RH5106:)|};

                                class P(int a,
                                    int b
                                    {|RH5106:)|}
                                {
                                    public int Sum => a + b;
                                }

                                struct Q(int a,
                                    int b
                                    {|RH5106:)|}
                                {
                                    public int Sum => a + b;
                                }

                                static class X
                                {
                                    extension(string s
                                        {|RH5106:)|}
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
    [Requirement("RH5106-003")]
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
                                    public C(int a,
                                        int b
                                        {|RH5106:)|}
                                        : base(a)
                                    {
                                    }

                                    ~C(
                                        {|RH5106:)|}
                                    {
                                    }

                                    void G<T>(T a,
                                        T b
                                        {|RH5106:)|}
                                        where T : class
                                    {
                                    }

                                    public static C operator +(C a,
                                        C b
                                        {|RH5106:)|} => a;

                                    public static implicit operator int(C a
                                        {|RH5106:)|} => 0;

                                    void M()
                                    {
                                        void L(int x,
                                            int y
                                            {|RH5106:)|}
                                        {
                                        }

                                        Func<int, int, int> g = delegate(int x,
                                            int y
                                            {|RH5106:)|}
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
                                    void M(int a,
                                        int b = 1 +
                                →→→→→→→→2
                                        {|RH5106:)|}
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
                                    void M(int a,
                                        int b
                                        {|RH5106:)|}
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
    /// Verifies that one Fix All application lays out a method's parameter list and the parameter list of a lambda on the line
    /// that the method's fix moves, as the single fixes applied one after another in document order do, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5106-003")]
    public async Task FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int F(Func<int, int, int> f) => 0;

                                    int M(int a,
                                        int b
                                        {|RH5106:)|} => F((int x,
                                            int y
                                            {|RH5106:)|} => x);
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

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the parameter list keeps the diagnostic and that no fix is offered in the given documentation mode, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="list">The text of the parameter list behind the opening parenthesis, up to the line of the closing one</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyListWithholdsTheFix(string list, DocumentationMode documentationMode)
    {
        var testData = $$"""
                         class C
                         {
                             void M({{list}}
                                 {|RH5106:)|}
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
                                    void MethodA(int first,
                                        int second
                                    {|#0:)|}
                                    {
                                    }

                                    void MethodB(int first,
                                        int second, int third
                                    {|#1:)|}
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
                                  Diagnostics(RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}