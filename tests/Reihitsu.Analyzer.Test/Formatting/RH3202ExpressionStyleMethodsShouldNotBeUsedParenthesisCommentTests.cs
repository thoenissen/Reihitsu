using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider"/> on a method whose expression holds a
/// comment behind an opening parenthesis
/// </summary>
[TestClass]
public class RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests : BatchCodeFixTestsBase<RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer, RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the fix keeps the signature with a comment on a line of its own as written, and writes one space behind the
    /// comment that follows the <c>(</c> in the body it lays out, as the formatter does; the comment stands in an interpolated
    /// string that spans lines, where RH5104 does not report it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixWritesOneSpaceBehindACommentThatFollowsAParenthesisInTheBody(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string N(
                                        /* c */
                                        int a) {|RH3202:=> $"""
                                        {Get(/* c */a)}
                                        """|};

                                    int Get(int value)
                                    {
                                        return value;
                                    }
                                }
                                """";

        const string resultData = """"
                                  class C
                                  {
                                      string N(
                                          /* c */
                                          int a)
                                      {
                                          return $"""
                                                  {Get(/* c */ a)}
                                                  """;
                                      }

                                      int Get(int value)
                                      {
                                          return value;
                                      }
                                  }
                                  """";

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which lays out the body through the formatter, leaves a delimited documentation comment inside an
    /// argument list where it was written and wraps nothing, in an interpolated string that spans lines, where RH5104 does not
    /// report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-DOC-014")]
    public async Task FixDoesNotWrapAnArgumentListWithADocumentationCommentThatDocumentsNothing()
    {
        const string testData = """"
                                class C
                                {
                                    int N(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    string M() {|RH3202:=> $"""
                                        {N(1, /** x */ 2)}
                                        """|};
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     int N(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     string M()
                                     {
                                         return $"""
                                                 {N(1, /** x */ 2)}
                                                 """;
                                     }
                                 }
                                 """";

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the specification example: a comment inside the changed code gets its missing space, and one that touches the
    /// changed code from outside stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentThatTouchesTheChangedCodeStaysAsWritten(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  /** b */int N(int a) {|RH3202:=> Offset(a)|};

                                  string M(int a) {|RH3202:=> $"""
                                      {Offset(a/* c */)}
                                      """|};

                                  static int Offset(int value)
                                  {
                                      return value;
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       /** b */int N(int a)
                                       {
                                           return Offset(a);
                                       }

                                       string M(int a)
                                       {
                                           return $"""
                                                   {Offset(a /* c */)}
                                                   """;
                                       }

                                       static int Offset(int value)
                                       {
                                           return value;
                                       }
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: comments that RH5104 reports in front of, inside, and behind the converted method
    /// withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleReportedCommentsThatTouchOrStandInTheChangedCodeWithholdTheFix()
    {
        const string source = """
                              class C
                              {
                                  /* b */int N(int a) {|RH3202:=> Offset(a/* c */)|};// d

                                  static int Offset(int value)
                                  {
                                      return value;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """"
                                class C
                                {
                                    string First(int a) {|#0:=> $"""
                                        {(/* c */a + 1) * 2}
                                        """|};

                                    string Second(int a) {|#1:=> $"""
                                        {(/* c */ a + 2) * 2}
                                        """|};
                                }
                                """";

        const string resultData = """"
                                  class C
                                  {
                                      string First(int a)
                                      {
                                          return $"""
                                                  {(/* c */ a + 1) * 2}
                                                  """;
                                      }

                                      string Second(int a)
                                      {
                                          return $"""
                                                  {(/* c */ a + 2) * 2}
                                                  """;
                                      }
                                  }
                                  """";

        // Verifies that two methods whose expressions hold such a comment are fixed in one Fix All iteration
        return new FixAllScenario(testData.Replace("\r\n", "\n"),
                                  resultData.Replace("\r\n", "\n"),
                                  Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}