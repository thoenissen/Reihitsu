using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider"/> on a comment that shares a line with the local
/// function, outside and inside an interpolated string that spans lines, where RH5104 does not report the comment
/// </summary>
[TestClass]
public class RH3208ExpressionStyleLocalFunctionsCommentTests : BatchCodeFixTestsBase<RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer, RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no code fix is offered when a comment stands on the line in front of the label of the local function inside
    /// an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    public async Task FixIsWithheldForACommentInFrontOfTheLabelInsideAnInterpolatedString()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() =>
                                        {
                                            /* a */ L: int G() {|RH3208:=> 1|};

                                            return G();
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the example of SHARED-AFTERBRACE-001: outside an interpolated string that spans lines, a <c>///</c> comment behind the local function
    /// withholds the fix in every documentation mode, because the fix would split the line that the comment shares with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-001")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleDocumentationCommentBehindTheLocalFunctionWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    int F(int a)
                                    {
                                        int L(int x) {|RH3208:=> x|}; /// local
                                        return L(a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment behind the local function withholds the fix in every documentation mode, also with a comment line below
    /// it, because the fix would split the line that the comment shares with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentBehindTheLocalFunctionWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    int F(int a)
                                    {
                                        int L(int x) {|RH3208:=> x|}; /** local */
                                        /// next
                                        return L(a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of SHARED-AFTERBRACE-001: inside an interpolated string that spans lines, a <c>///</c> comment behind the converted local
    /// function stays behind the new closing brace, with the blank line below it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-001")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task SpecExampleDocumentationCommentBehindTheLocalFunctionInsideAnInterpolatedStringStaysBehindTheBrace()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int a) => $"""
                                        {F(() =>
                                        {
                                            int L(int x) {|RH3208:=> x|}; /// local
                                            return L(a);
                                        })}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M(int a) => $"""
                                         {F(() =>
                                         {
                                             int L(int x)
                                             {
                                                 return x;
                                             } /// local

                                             return L(a);
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an interpolated string that spans lines, a <c>/** */</c> comment behind the converted local function stays behind the new
    /// closing brace, and that a comment line below it stays above the statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-001")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DelimitedDocumentationCommentBehindTheLocalFunctionInsideAnInterpolatedStringStaysBehindTheBrace()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int a) => $"""
                                        {F(() =>
                                        {
                                            int L(int x) {|RH3208:=> x|}; /** local */
                                            /// next
                                            return L(a);
                                        })}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M(int a) => $"""
                                         {F(() =>
                                         {
                                             int L(int x)
                                             {
                                                 return x;
                                             } /** local */

                                             /// next
                                             return L(a);
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int a) => $"""
                                        {F(() =>
                                        {
                                            int L(int x) {|#0:=> x|}; // first
                                            int K(int x) {|#1:=> x + 1|}; /* second */
                                            return L(a) + K(a);
                                        })}
                                        """;
                                }
                                """";

        const string resultData = """"
                                  using System;

                                  class C
                                  {
                                      static int F(Func<int> f) => f();

                                      string M(int a) => $"""
                                          {F(() =>
                                          {
                                              int L(int x)
                                              {
                                                  return x;
                                              } // first

                                              int K(int x)
                                              {
                                                  return x + 1;
                                              } /* second */

                                              return L(a) + K(a);
                                          })}
                                          """;
                                  }
                                  """";

        // Two expression-bodied local functions, each with a comment behind it that stays behind the new closing brace
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}