using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer"/> and <see cref="RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests : BatchCodeFixTestsBase<RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer, RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5406-001")]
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
    [Requirement("SHARED-BRACE-001")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5406-001")]
    [Requirement("RH5406-002")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                            {|#0:Other(1,
                                                  2);|}
                                    }
                                
                                    void Other(int value1, int value2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         if (true)
                                         {
                                             Other(1,
                                                   2);
                                         }
                                     }
                                 
                                     void Other(int value1, int value2)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: no fix is offered for a body on the line of its if that spans several lines, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("RH5406-001")]
    [Requirement("RH5406-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedWhenAMultiLineChildStartsOnTheLineOfItsIf(string endOfLine)
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true) {|RH5406:Other(1,
                                                  2);|}
                                    }

                                    void Other(int value1, int value2)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a single-line brace-less child statement is not flagged by RH5406 (it is reported by RH5405),
    /// so the two rules never report the same statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5406-001")]
    public async Task VerifySingleLineChildStatementIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                            return;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a multi-line brace-less else child statement is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-001")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5406-001")]
    [Requirement("RH5406-002")]
    public async Task VerifyMultiLineElseChildStatementIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool x)
                                    {
                                        if (x)
                                        {
                                        }
                                        else
                                            {|#0:Other(1,
                                                  2);|}
                                    }

                                    void Other(int value1, int value2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(bool x)
                                     {
                                         if (x)
                                         {
                                         }
                                         else
                                         {
                                             Other(1,
                                                   2);
                                         }
                                     }

                                     void Other(int value1, int value2)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that when both the if-branch and the else-branch are multi-line brace-less child statements,
    /// the fix places the else keyword on its own line instead of appending it to the closing brace's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-001")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5406-001")]
    [Requirement("RH5406-002")]
    public async Task VerifyBothBranchesMultiLineUnbracedPlacesElseOnItsOwnLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool x)
                                    {
                                        if (x)
                                            {|#0:Other(1,
                                                  2);|}
                                        else
                                            {|#1:Other(3,
                                                  4);|}
                                    }

                                    void Other(int value1, int value2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(bool x)
                                     {
                                         if (x)
                                         {
                                             Other(1,
                                                   2);
                                         }
                                         else
                                         {
                                             Other(3,
                                                   4);
                                         }
                                     }

                                     void Other(int value1, int value2)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a body without braces that spans several lines is reported, whether it starts on the line of its
    /// else or on a later line, while a body on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5406-001")]
    [Requirement("RH5406-002")]
    [Requirement("SHARED-BRACE-001")]
    public async Task VerifyUnbracedBodyOnSeveralLinesIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b);|}
                                        else {|RH5406:M(a,
                                                    b);|}
                                        if (a)
                                            M(a, b);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the body without braces of a while statement that spans several lines is not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-001")]
    public async Task VerifyMultiLineLoopBodyIsNotChecked()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (a)
                                            M(a,
                                              b);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix wraps a body without braces that spans several lines in braces on their own lines in the
    /// column of the if
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWrapsMultiLineBodyInBraces()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b);|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                               b);
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix wraps a body without braces that spans several lines in braces on their own lines in the
    /// column of the if, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWrapsMultiLineBodyInBracesWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b);|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                               b);
                                         }
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that no fix is offered for a body below its if that spans several lines in a document whose line breaks
    /// are all a lone carriage return, because the line breaks of the code the fix moves are not the detected line ending
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("SHARED-FIX-008")]
    public async Task NoFixIsOfferedInADocumentWhoseLineBreaksAreLoneCarriageReturns()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r"));
    }

    /// <summary>
    /// Verifies that no fix is offered for a body on the line of its if that spans several lines in a document whose line
    /// breaks are all a lone carriage return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyOnTheLineOfItsIfInADocumentWhoseLineBreaksAreLoneCarriageReturns()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a) {|RH5406:M(a,
                                                 b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r"));
    }

    /// <summary>
    /// Verifies that the fix on the multi-line body of an <c>if</c> whose condition carries a trailing line comment keeps the
    /// comment behind the condition
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-036")]
    public async Task VerifyFixKeepsTheTrailingCommentOfAnIfCondition()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true) // c
                                            {|#0:Other(1,
                                                  2);|}
                                    }

                                    void Other(int value1, int value2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         if (true) // c
                                         {
                                             Other(1,
                                                   2);
                                         }
                                     }

                                     void Other(int value1, int value2)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a line comment behind a body that spans several lines is written once, behind the body inside the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWritesTrailingCommentOfMultiLineBodyOnce()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b);|} // trail
                                        b++;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                               b); // trail
                                         }
                                         b++;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a line comment behind a body that spans several lines is written once, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWritesTrailingCommentOfMultiLineBodyOnceWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b);|} // trail
                                        b++;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                               b); // trail
                                         }
                                         b++;
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies the spec example: a body below its if that spans several lines keeps its continuation line in its column,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheContinuationColumnOfABodyBelowItsIf(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                                b);|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                                 b);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a misindented body below its if that spans several lines keeps every line in its column,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsEveryColumnOfAMisindentedMultiLineBodyBelowItsIf(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                          {|RH5406:M(a,
                                              b);|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                           M(a,
                                               b);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for an else body on the line of its else that spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAMultiLineBodyOnTheLineOfItsElse()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        }
                                        else {|RH5406:M(a,
                                                    b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a body on the line of its if that spans several lines because of a verbatim string gets no fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyOnTheLineOfItsIfWithAVerbatimStringSpanningLines()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, string b)
                                    {
                                        if (a) {|RH5406:M(a, @"x
                                y");|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a body below its if that holds a verbatim string spanning lines gets the fix and keeps the literal,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsAVerbatimStringSpanningLinesInABodyBelowItsIf(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, string b)
                                    {
                                        if (a)
                                            {|RH5406:M(a, @"x
                                y");|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, string b)
                                     {
                                         if (a)
                                         {
                                             M(a, @"x
                                 y");
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that in a CRLF document an LF inside a verbatim string of the body below its if withholds the fix,
    /// because it lies in the code the fix moves
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("SHARED-FIX-008")]
    public async Task NoFixIsOfferedForALineFeedInsideAVerbatimStringOfTheBodyInACarriageReturnLineFeedDocument()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, string b)
                                    {
                                        if (a)
                                            {|RH5406:M(a, @"xLF
                                y");|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode).Replace("LF\r\n", "\n", StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that a directive between two lines of a body below its if does not withhold the fix and keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsOfferedForADirectiveBetweenTwoLinesOfABodyBelowItsIf()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                #pragma warning disable CS0618
                                              b);|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                 #pragma warning disable CS0618
                                               b);
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that no fix is offered when a pragma directive stands between the if and a body that spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAPragmaDirectiveBetweenTheIfAndItsBody()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                #pragma warning disable CS0618
                                            {|RH5406:M(a,
                                              b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a body below its if that holds braces of its own keeps all of its lines inside the new block, under
    /// LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheLinesOfABodyWithBracesOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int[] xs)
                                    {
                                        if (a)
                                            {|RH5406:foreach (var x in xs)
                                            {
                                                M(a,xs);
                                            }|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int[] xs)
                                     {
                                         if (a)
                                         {
                                             foreach (var x in xs)
                                             {
                                                 M(a,xs);
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a body below its if that holds a statement lambda keeps all of its lines inside the new block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task FixKeepsTheLinesOfABodyWithAStatementLambda()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, System.Action b)
                                    {
                                        if (a)
                                            {|RH5406:M(a, () =>
                                              {
                                                  M(a, null);
                                              });|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, System.Action b)
                                     {
                                         if (a)
                                         {
                                             M(a, () =>
                                               {
                                                   M(a, null);
                                               });
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that whitespace at the end of the last line of a body below its if, behind a delimited comment, stays there,
    /// and nothing is written behind the closing brace, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTrailingWhitespaceOnTheLastBodyLineAndWritesNoneBehindTheClosingBrace(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                                   void M(bool a, int b)
                                                   {
                                                       if (a)
                                                           {|RH5406:M(a,
                                                             b);|} /* x */···
                                                   }
                                               }
                                               """);
        var fixedCode = ExpandWhitespaceMarkers("""
                                                class C
                                                {
                                                    void M(bool a, int b)
                                                    {
                                                        if (a)
                                                        {
                                                            M(a,
                                                              b); /* x */···
                                                        }
                                                    }
                                                }
                                                """);

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a <c>#pragma warning</c> directive inside the body whose restore stands behind it
    /// would have the new closing brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                              #pragma warning restore CS0618
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive above the <c>if</c> whose restore stands inside the body would have the
    /// new opening brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheOpeningBrace()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                              #pragma warning disable CS0618
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning restore CS0618
                                            b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a <c>#nullable</c> directive inside the body whose restore stands behind it withholds the fix, as a
    /// <c>#pragma warning</c> pair does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForANullablePairSplitByTheClosingBrace()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, string b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #nullable disable
                                            null);|}
                              #nullable restore
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a <c>#line</c> directive inside the body withholds the fix when another <c>#line</c> directive stands
    /// behind the body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForALineDirectivePairSplitByTheClosingBrace()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #line 200
                                            b);|}
                              #line default
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example: a conditional group that starts inside the body and ends behind it would hold the
    /// new closing brace in one branch only, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForAConditionalGroupThatEndsBehindTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #if !X
                                            b);|}
                              #else
                                            0);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group that starts in front of the <c>if</c> and ends inside the body would hold the new
    /// opening brace in one branch only, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAConditionalGroupThatStartsInFrontOfTheBody()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                              #if !X
                                      if (a)
                                          {|RH5406:M(a,
                              #else
                                      if (!a)
                                          M(a,
                              #endif
                                            b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a <c>#region</c> inside the body whose <c>#endregion</c> stands behind it withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForARegionWhoseEndRegionStandsBehindTheBody()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #region R
                                            b);|}
                              #endregion
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that an <c>#endregion</c> inside the body whose <c>#region</c> stands in front of the <c>if</c> withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAnEndRegionWhoseRegionStandsInFrontOfTheBody()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                              #region R
                                      if (a)
                                          {|RH5406:M(a,
                              #endregion
                                            b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the directives are paired, not compared by kind: a <c>#pragma warning</c> directive for another warning in
    /// front of the <c>if</c> is no partner of the <c>#pragma warning</c> pair inside the body, so the fix is offered and the
    /// braces enclose the pair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAPragmaWarningForAnotherWarningStandsInFrontOfIt()
    {
        const string source = """
                              #pragma warning disable CS0168

                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b
                              #pragma warning restore CS0618
                                            );|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   #pragma warning disable CS0168

                                   class C
                                   {
                                       void M(bool a, int b)
                                       {
                                           if (a)
                                           {
                                               M(a,
                                   #pragma warning disable CS0618
                                                 b
                                   #pragma warning restore CS0618
                                                 );
                                           }
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: a <c>#pragma warning restore</c> behind the body that names another warning ends no
    /// effect of the <c>#pragma warning disable</c> inside the body, so the fix is offered and the <c>restore</c> stays behind
    /// the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsOfferedForAPragmaWarningInsideTheBodyWhoseRestoreBehindTheBodyNamesAnotherWarning(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                              #pragma warning restore CS0219
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, int b)
                                       {
                                           if (a)
                                           {
                                               M(a,
                                   #pragma warning disable CS0618
                                                 b);
                                           }
                                   #pragma warning restore CS0219
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning restore</c> behind the body that names no warning ends the effect of the
    /// <c>#pragma warning disable</c> inside the body, so the closing brace would split the pair and no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAPragmaWarningInsideTheBodyWhoseRestoreBehindTheBodyNamesNoWarning()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                              #pragma warning restore
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> pair that lies wholly inside the body keeps the fix, and the braces enclose both
    /// directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsOfferedForAPragmaWarningPairWhollyInsideTheBody()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b
                              #pragma warning restore CS0618
                                            );|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, int b)
                                       {
                                           if (a)
                                           {
                                               M(a,
                                   #pragma warning disable CS0618
                                                 b
                                   #pragma warning restore CS0618
                                                 );
                                           }
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a directive of another kind is no partner: a <c>#pragma warning</c> directive inside the body keeps the
    /// fix when the only directive outside it is a <c>#nullable</c> directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsOfferedForAPragmaWarningInsideTheBodyWhileOnlyADirectiveOfAnotherKindStandsOutsideIt()
    {
        const string source = """
                              #nullable enable

                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   #nullable enable

                                   class C
                                   {
                                       void M(bool a, int b)
                                       {
                                           if (a)
                                           {
                                               M(a,
                                   #pragma warning disable CS0618
                                                 b);
                                           }
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a conditional group that lies wholly inside the body withholds the fix, also in an argument list, where the
    /// braces would do no harm
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForAConditionalGroupWhollyInsideTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #if !X
                                            b
                              #else
                                            0
                              #endif
                                            );|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a region pair that lies wholly inside the body keeps the fix, and the braces enclose it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsOfferedForARegionPairWhollyInsideTheBody()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #region R
                                            b
                              #endregion
                                            );|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, int b)
                                       {
                                           if (a)
                                           {
                                               M(a,
                                   #region R
                                                 b
                                   #endregion
                                                 );
                                           }
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that Fix All leaves a body that holds a split <c>#pragma warning</c> pair as written and reported, and braces the
    /// body beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixAllBracesTheBodyBesideABodyWithASplitPragmaWarningPair()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                              #pragma warning restore CS0618

                                      if (b > 0)
                                          {|RH5406:M(a,
                                            b);|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, int b)
                                       {
                                           if (a)
                                               {|RH5406:M(a,
                                   #pragma warning disable CS0618
                                                 b);|}
                                   #pragma warning restore CS0618

                                           if (b > 0)
                                           {
                                               M(a,
                                                 b);
                                           }
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that a split <c>#pragma warning</c> pair inside a nested unbraced <c>if</c> withholds the fix for the inner body and
    /// for the outer body that holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitInsideANestedIf()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5406:if (b > 0)
                                              {|RH5406:M(a,
                              #pragma warning disable CS0618
                                                b);|}|}
                              #pragma warning restore CS0618
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a conditional group inside the body whose code the build leaves out withholds the fix, also where every line
    /// break of the document is the same
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForDisabledTextOfTheBody(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                #if NEVER
                                              a &&
                                #endif
                                              b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a body on several lines below a header with a <c>///</c> comment behind it moves one level deeper, and that the comments
    /// behind the header and the body stay on their lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DocumentationCommentsBehindTheHeaderAndTheBodyStayOnTheirLines()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b, int c)
                                    {
                                        if (a) /// head
                                            {|RH5406:M(a,
                                              b,
                                              c);|} /// one
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b, int c)
                                     {
                                         if (a) /// head
                                         {
                                             M(a,
                                               b,
                                               c); /// one
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind a body on several lines stays inside the block, and that the blank line and the
    /// <c>///</c> comment above the next statement stay below the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DocumentationCommentAboveTheNextStatementStaysBelowTheBlockBehindAMultiLineBody()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b, int c)
                                    {
                                        if (a)
                                            {|RH5406:M(a,
                                              b,
                                              c);|} /// x

                                        /// lead
                                        c--;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b, int c)
                                     {
                                         if (a)
                                         {
                                             M(a,
                                               b,
                                               c); /// x
                                         }

                                         /// lead
                                         c--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a label behind the wrapped body on its line goes under the closest label above that starts its
    /// line, and otherwise one level below the line of the opening brace of the <c>switch</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5122-004")]
    public async Task FixPutsALabelBehindTheBodyInTheColumnOfTheLabels(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                if (b) { return 1; }
                                                else
                                                    {|RH5406:return M(x,
                                                             y, b);|} case 2:
                                                return 3;
                                        }

                                        switch (x) { case 1:
                                                if (b) { return 1; }
                                                else
                                                    {|RH5406:return M(x,
                                                             y, b);|} default:
                                                return 3;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 if (b) { return 1; }
                                                 else
                                                 {
                                                     return M(x,
                                                              y, b);
                                                 }
                                             case 2:
                                                 return 3;
                                         }

                                         switch (x) { case 1:
                                                 if (b) { return 1; }
                                                 else
                                                 {
                                                     return M(x,
                                                              y, b);
                                                 }
                                             default:
                                                 return 3;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a body is withheld when the label behind it would take its column from the line of a
    /// <c>{</c> that starts with a label of an outer <c>switch</c>, in front of the fixes for the other bodies and behind them,
    /// and that Fix All and the single fixes correct every other body
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixIsWithheldForALabelBehindTheBodyWhoseColumnAnotherFixCanChange(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                if (b) { return 1; }
                                                else
                                                    {|RH5406:return M(x,
                                                             1, b);|} case 2: switch (y) { case 5:
                                                if (b) { return 5; }
                                                else
                                                    {|RH5406:return M(x,
                                                             2, b);|} case 6:
                                                return 7; }
                                                return 0;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 if (b) { return 1; }
                                                 else
                                                 {
                                                     return M(x,
                                                              1, b);
                                                 }
                                             case 2: switch (y) { case 5:
                                                 if (b) { return 5; }
                                                 else
                                                     {|RH5406:return M(x,
                                                              2, b);|} case 6:
                                                 return 7; }
                                                 return 0;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(testData, fixedData, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that Fix All writes the closing brace of each of three bodies that end at the same token, of which two stand
    /// in one column and the third one deeper
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllWrapsBodiesThatEndAtOneToken(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool a, bool b)
                                    {
                                        if (a)
                                        {|RH5406:if (b)
                                            {|RH5406:if (x > 1)
                                                {|RH5406:return M(x,
                                                         a, b);|}|}|}

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool a, bool b)
                                     {
                                         if (a)
                                         {
                                         if (b)
                                         {
                                             if (x > 1)
                                             {
                                                 return M(x,
                                                          a, b);
                                             }
                                         }
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void Method1()
                                    {
                                        if (true)
                                            {|#0:Other(1,
                                                  2);|}
                                    }

                                    void Method2(bool y)
                                    {
                                        if (y)
                                            {|#1:Other(3,
                                                  4);|}
                                    }

                                    void Other(int value1, int value2)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     void Method1()
                                     {
                                         if (true)
                                         {
                                             Other(1,
                                                   2);
                                         }
                                     }

                                     void Method2(bool y)
                                     {
                                         if (y)
                                         {
                                             Other(3,
                                                   4);
                                         }
                                     }

                                     void Other(int value1, int value2)
                                     {
                                     }
                                 }
                                 """;

        // Each diagnostic's fix inserts the braces around its own body as text changes, without formatting the
        // owning if statement. Two if statements in different methods give two fixes whose changes lie apart, so
        // the batch fixer applies both in one pass
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}