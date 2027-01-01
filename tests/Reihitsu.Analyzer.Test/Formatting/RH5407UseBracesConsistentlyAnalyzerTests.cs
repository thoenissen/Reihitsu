using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5407UseBracesConsistentlyAnalyzer"/> and <see cref="RH5407UseBracesConsistentlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5407UseBracesConsistentlyAnalyzerTests : BatchCodeFixTestsBase<RH5407UseBracesConsistentlyAnalyzer, RH5407UseBracesConsistentlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5407-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                            return;
                                        }
                                        else
                                        {
                                            return;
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
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5407-001")]
    [Requirement("RH5407-002")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                            return;
                                        }
                                        else
                                            {|#0:return;|}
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
                                             return;
                                         }
                                         else
                                         {
                                             return;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5407UseBracesConsistentlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that when the else-branch is already braced and the if-branch is not, the fix braces the
    /// if-branch and places the else keyword on its own line instead of appending it to the closing brace's
    /// line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5407-001")]
    [Requirement("RH5407-002")]
    public async Task VerifyIfBranchUnbracedIsFixedWithElseOnItsOwnLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                            {|#0:return;|}
                                        else
                                        {
                                            return;
                                        }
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
                                             return;
                                         }
                                         else
                                         {
                                             return;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5407UseBracesConsistentlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that else-if chains do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-001")]
    [Requirement("RH5407-001")]
    public async Task VerifyElseIfChainsDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool first, bool second)
                                    {
                                        if (first)
                                        {
                                            return;
                                        }
                                        else if (second)
                                            return;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is fixed without deleting the else keyword when the child shares the else line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("RH5407-001")]
    [Requirement("RH5407-002")]
    public async Task VerifyIssueIsFixedWhenChildSharesElseLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                            return;
                                        }
                                        else {|#0:return;|}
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
                                             return;
                                         }
                                         else
                                         {
                                             return;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5407UseBracesConsistentlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the unbraced body of an if statement whose other branch has braces is reported, also for an else
    /// if checked against its own else, while an if statement whose two bodies both lack braces is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5407-001")]
    [Requirement("RH5407-002")]
    [Requirement("SHARED-BRACE-001")]
    public async Task VerifyBranchWithoutBracesNextToBracedBranchIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5407:M(a, b);|}
                                        else
                                        {
                                            M(a, b);
                                        }

                                        if (a)
                                        {
                                            M(a, b);
                                        }
                                        else if (b)
                                            {|RH5407:M(a, b);|}
                                        else
                                        {
                                            M(a, b);
                                        }

                                        if (a)
                                            M(a, b);
                                        else
                                            M(a, b);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an if statement without else is not reported, whatever its body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5407-001")]
    public async Task VerifyIfStatementWithoutElseIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            M(a, b);
                                        if (b)
                                        {
                                            M(a, b);
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix wraps the unbraced branch in braces on their own lines in the column of the if
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWrapsUnbracedBranchInBraces()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5407:M(a, b);|}
                                        else
                                        {
                                            M(a, b);
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(a, b);
                                         }
                                         else
                                         {
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix wraps the unbraced branch in braces on their own lines in the column of the if, with CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWrapsUnbracedBranchInBracesWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5407:M(a, b);|}
                                        else
                                        {
                                            M(a, b);
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(a, b);
                                         }
                                         else
                                         {
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that the fix on the unbraced branch of an <c>if</c> whose condition carries a trailing line comment keeps the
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
                                            {|#0:return;|}
                                        else
                                        {
                                            return;
                                        }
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
                                             return;
                                         }
                                         else
                                         {
                                             return;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5407UseBracesConsistentlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a line comment behind an else body whose if body is braced is written once, behind the body inside the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWritesTrailingCommentOfElseBodyOnce()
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
                                        else
                                            {|RH5407:M(a, b);|} // trail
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
                                             M(a, b);
                                         }
                                         else
                                         {
                                             M(a, b); // trail
                                         }
                                         b++;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a line comment behind an else body whose if body is braced is written once, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    public async Task VerifyFixWritesTrailingCommentOfElseBodyOnceWithCarriageReturnLineFeed()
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
                                        else
                                            {|RH5407:M(a, b);|} // trail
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
                                             M(a, b);
                                         }
                                         else
                                         {
                                             M(a, b); // trail
                                         }
                                         b++;
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies the spec example: an else behind a closing brace stays there, and the braces of its body stand in the
    /// column of that brace, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsAnElseBehindAClosingBraceAndPlacesTheBracesInTheColumnOfThatBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        } else {|RH5407:M(a, b);|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(a, b);
                                         } else
                                         {
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the body of an else if behind a closing brace gets braces in the column of that brace, and the braced
    /// else that follows keeps its lines, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesTheBracesOfAnElseIfBodyBehindAClosingBraceInTheColumnOfThatBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        } else if (b) {|RH5407:M(a, b);|}
                                        else
                                        {
                                            M(a, b);
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(a, b);
                                         } else if (b)
                                         {
                                             M(a, b);
                                         }
                                         else
                                         {
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for the body of an else when a comment stands between it and the closing brace in
    /// front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAnElseBehindACommentBehindAClosingBrace()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        } /* c */ else {|RH5407:M(a, b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered when a pragma directive stands between the else and its body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAPragmaDirectiveBetweenTheElseAndItsBody()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        }
                                        else
                                #pragma warning disable CS0618
                                            {|RH5407:M(a, b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that whitespace at the end of the line of an else body stays there, and nothing is written behind the
    /// closing brace, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTrailingWhitespaceOnTheElseBodyLineAndWritesNoneBehindTheClosingBrace(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                                   void M(bool a, bool b)
                                                   {
                                                       if (a)
                                                       {
                                                           M(a, b);
                                                       }
                                                       else
                                                           {|RH5407:M(a, b);|} /* x */···
                                                   }
                                               }
                                               """);
        var fixedCode = ExpandWhitespaceMarkers("""
                                                class C
                                                {
                                                    void M(bool a, bool b)
                                                    {
                                                        if (a)
                                                        {
                                                            M(a, b);
                                                        }
                                                        else
                                                        {
                                                            M(a, b); /* x */···
                                                        }
                                                    }
                                                }
                                                """);

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for an else body in a document whose line breaks are all a lone carriage return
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
                                        {
                                            M(a, b);
                                        }
                                        else
                                            {|RH5407:M(a, b);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r"));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside an unbraced <c>else</c> body whose restore stands behind it
    /// would have the new closing brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBraceOfAnElseBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                      {
                                          M(a, b);
                                      }
                                      else
                                          {|RH5407:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                              #pragma warning restore CS0618
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside an unbraced <c>if</c> body whose restore stands in front of the
    /// <c>else</c> would have the new closing brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBraceOfAnIfBody()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                          {|RH5407:M(a,
                              #pragma warning disable CS0618
                                            b);|}
                              #pragma warning restore CS0618
                                      else
                                      {
                                          M(a, b);
                                      }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a conditional group that starts inside an unbraced <c>else</c> body and ends behind it would hold the new
    /// closing brace in one branch only, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForAConditionalGroupThatEndsBehindAnElseBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int b)
                                  {
                                      if (a)
                                      {
                                          M(a, b);
                                      }
                                      else
                                          {|RH5407:M(a,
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
    /// Verifies that <c>///</c> and <c>/** */</c> comments behind the <c>else</c> and behind its body stay on their lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DocumentationCommentsBehindTheElseAndTheBodyStayOnTheirLines()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a)
                                        {
                                            M(false);
                                        }
                                        else /// head
                                            {|RH5407:M(true);|} /** two */
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         if (a)
                                         {
                                             M(false);
                                         }
                                         else /// head
                                         {
                                             M(true); /** two */
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that no fix is offered for a body below an if behind a comment on its line, a line the fix would leave as written,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyBelowAnIfBehindACommentOnItsLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        /* x */ if (a)
                                            {|RH5407:M(a, b);|}
                                        else
                                        {
                                            M(b, a);
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered for a body below an else when a comment stands between the else and the closing brace in front
    /// of it, on a line the fix would leave as written, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyBelowAnElseBehindACommentBehindAClosingBrace()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        } /* c */ else
                                            {|RH5407:M(b, a);|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered for a body below an else if when a comment stands between the else and the if, on a line the fix
    /// would leave as written, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyBelowAnElseIfWithACommentBetweenItsKeywords()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            M(a, b);
                                        }
                                        else /* c */ if (b)
                                            {|RH5407:M(b, a);|}
                                        else
                                        {
                                            M(b, b);
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered for a body on the line of its if that a delimited comment behind it continues onto a later line,
    /// inside an interpolated string that spans lines, where RH5104 does not report the comment, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyWhoseCommentContinuesOntoALaterLineInsideAnInterpolatedString()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static string Run(Action f) => "";

                                    string M(bool a, bool b) => $"""
                                        {Run(() =>
                                        {
                                            if (a) {|RH5407:M(a, b);|} /* one
                                            two */
                                            else
                                            {
                                                M(b, a);
                                            }
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered for a body on the line of its if that a /** */ comment behind it continues onto a later line,
    /// inside an interpolated string that spans lines, where RH5104 does not report the comment, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-003")]
    public async Task NoFixIsOfferedForABodyWhoseDocumentationCommentContinuesOntoALaterLineInsideAnInterpolatedString()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static string Run(Action f) => "";

                                    string M(bool a, bool b) => $"""
                                        {Run(() =>
                                        {
                                            if (a) {|RH5407:M(a, b);|} /** one
                                            two */
                                            else
                                            {
                                                M(b, a);
                                            }
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the body of the if stays inside the block, and that the blank line, the <c>///</c> comment
    /// above the <c>else</c>, and the <c>else</c> stay on their lines below the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DocumentationCommentAboveTheElseStaysBelowTheBlockOfTheIfBody()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        if (a)
                                            {|RH5407:c++;|} /// x

                                        /// lead
                                        else
                                        {
                                            c--;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         if (a)
                                         {
                                             c++; /// x
                                         }

                                         /// lead
                                         else
                                         {
                                             c--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment behind the body of the <c>else</c> stays inside the block, and that the blank line and the
    /// <c>///</c> comment above the next statement stay below the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DocumentationCommentAboveTheNextStatementStaysBelowTheBlockOfTheElseBody()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        if (a)
                                        {
                                            c--;
                                        }
                                        else
                                            {|RH5407:c++;|} /** x */

                                        /// lead
                                        c--;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         if (a)
                                         {
                                             c--;
                                         }
                                         else
                                         {
                                             c++; /** x */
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
                                                else {|RH5407:return 2;|} case 2:
                                                return 3;
                                        }

                                        switch (x) { case 1:
                                                if (b) { return 1; }
                                                else {|RH5407:return 2;|} default:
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
                                                     return 2;
                                                 }
                                             case 2:
                                                 return 3;
                                         }

                                         switch (x) { case 1:
                                                 if (b) { return 1; }
                                                 else
                                                 {
                                                     return 2;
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
                                                else {|RH5407:return 2;|} case 2: switch (y) { case 5:
                                                if (b) { return 5; }
                                                else {|RH5407:return 6;|} case 6:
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
                                                     return 2;
                                                 }
                                             case 2: switch (y) { case 5:
                                                 if (b) { return 5; }
                                                 else {|RH5407:return 6;|} case 6:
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
    /// Verifies that Fix All writes the closing braces of two bodies that end at the same token when the <c>else</c> of the
    /// outer <c>if</c> follows, on a line of its own and on the line of the bodies
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllWrapsBodiesThatEndAtOneTokenInFrontOfTheElseOfTheOuterOne(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5407:if (b) { return 1; }
                                            else {|RH5407:return 2;|}|}
                                        else { b = a; }

                                        if (a)
                                            {|RH5407:if (b) { return 3; }
                                            else {|RH5407:return 4;|}|} else { return 5; }

                                        return 6;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             if (b) { return 1; }
                                             else
                                             {
                                                 return 2;
                                             }
                                         }
                                         else { b = a; }

                                         if (a)
                                         {
                                             if (b) { return 3; }
                                             else
                                             {
                                                 return 4;
                                             }
                                         } else { return 5; }

                                         return 6;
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
                                        {
                                            return;
                                        }
                                        else
                                            {|#0:return;|}
                                    }

                                    void Method2()
                                    {
                                        if (true)
                                        {
                                            return;
                                        }
                                        else
                                            {|#1:return;|}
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
                                             return;
                                         }
                                         else
                                         {
                                             return;
                                         }
                                     }

                                     void Method2()
                                     {
                                         if (true)
                                         {
                                             return;
                                         }
                                         else
                                         {
                                             return;
                                         }
                                     }
                                 }
                                 """;

        // Each diagnostic's fix inserts the braces around its own body as text changes, without formatting the
        // owning if statement. Two if/else statements in different methods give two fixes whose changes lie apart, so
        // the batch fixer applies both in one pass
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5407UseBracesConsistentlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}