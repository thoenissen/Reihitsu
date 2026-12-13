using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3005UseReadableConditionsCodeFixProvider"/> on the lines above the comparison: they are the leading trivia of the comparison's first token, stay as written, and a tab in front of one of them withholds nothing
/// </summary>
[TestClass]
public class RH3005UseReadableConditionsLinesAboveComparisonTests : BatchCodeFixTestsBase<RH3005UseReadableConditionsAnalyzer, RH3005UseReadableConditionsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of the lines above the comparison: a documentation comment, a comment line in column 0, and a comment line behind a tab stay as written, and the fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-013")]
    public async Task SpecExampleTheLinesAboveTheComparisonStayAsWrittenAndATabInFrontOfOneWithholdsNothing(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        if (
                                                /// <summary>x</summary>
                                // c
                                →        // d
                                            0 {|RH3005:<|} a)
                                        {
                                            return true;
                                        }

                                        return false;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a)
                                     {
                                         if (
                                                 /// <summary>x</summary>
                                 // c
                                 →        // d
                                             a > 0)
                                         {
                                             return true;
                                         }

                                         return false;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies a tab in front of a documentation comment line above the comparison withholds nothing, and the line keeps its tab and its text, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixIsOfferedForATabInFrontOfADocumentationCommentAboveTheComparisonAndKeepsTheTab(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        return
                                →    /// <summary>x</summary>
                                            0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a)
                                     {
                                         return
                                 →    /// <summary>x</summary>
                                             a > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies a tab in front of the first line of a comment that spans lines above the comparison withholds nothing, and every line of the comment keeps its text and its column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixIsOfferedForATabInFrontOfACommentThatSpansLinesAboveTheComparisonAndKeepsIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        return
                                →     /* a
                                      b */
                                            0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a)
                                     {
                                         return
                                 →     /* a
                                       b */
                                             a > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies directive lines above the comparison, a <c>#region</c> and a <c>#pragma</c> off the column formatting gives them, stay as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsDirectiveLinesAboveTheComparisonAsWritten(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        #region r
                                        return
                                                #endregion
                                      #pragma warning disable CS0162
                                            0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a)
                                     {
                                         #region r
                                         return
                                                 #endregion
                                       #pragma warning disable CS0162
                                             a > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a tab in front of a comment line above the comparison withholds nothing where the comparison is an argument, and the line keeps its tab, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixIsOfferedForATabInFrontOfACommentAboveAComparisonThatIsAnArgument(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        N(
                                →   // c
                                            0 {|RH3005:<|} a);
                                    }

                                    void N(bool b)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         N(
                                 →   // c
                                             a > 0);
                                     }

                                     void N(bool b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies Fix All corrects two comparisons in one document, each with a comment line behind a tab above it, in one iteration, and both lines keep their tab, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixAllCorrectsComparisonsWithATabInFrontOfACommentAboveEach(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, int b)
                                    {
                                        var x =
                                →   // c
                                            0 {|RH3005:<|} a;
                                        var y =
                                →   // d
                                            1 {|RH3005:==|} b;

                                        return x && y;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, int b)
                                     {
                                         var x =
                                 →   // c
                                             a > 0;
                                         var y =
                                 →   // d
                                             b == 1;

                                         return x && y;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the lines above the comparison: a comment line behind a tab above the right operand stands inside the comparison, so the fix is withheld and the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    [Requirement("RH3005-009")]
    public async Task NoFixIsOfferedForATabInFrontOfACommentAboveTheRightOperand()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        return 0 {|RH3005:<|}
                                →   // c
                                            a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(testCode));
    }

    /// <summary>
    /// Verifies the other side of the lines above the comparison without a tab: a comment line above the right operand stands inside the comparison, so the fix is withheld and the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    [Requirement("RH3005-009")]
    public async Task NoFixIsOfferedForACommentAboveTheRightOperand()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        return 0 {|RH3005:<|}
                                            // c
                                            a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count, string name)
                                    {
                                        return 0 {|#0:<|} count && null {|#1:!=|} name;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int count, string name)
                                     {
                                         return count > 0 && name != null;
                                     }
                                 }
                                 """;

        // Both operands of the same AND expression are swapped, so the two rewrites replace siblings of one parent node
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}