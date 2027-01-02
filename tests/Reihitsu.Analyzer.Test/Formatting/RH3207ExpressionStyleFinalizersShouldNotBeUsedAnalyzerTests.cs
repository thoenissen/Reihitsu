using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer, RH3207ExpressionStyleFinalizersShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that an expression-bodied finalizer is detected and fixed to an expression statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3207-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodiedFinalizerIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207() {|#0:=> Release()|};

                                    private void Release()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3207
                                  {
                                      ~RH3207()
                                      {
                                          Release();
                                      }

                                      private void Release()
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a throw-expression-bodied finalizer is fixed to a throw statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3207-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyThrowExpressionBodiedFinalizerIsFixedToThrowStatement()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207() {|#0:=> throw new System.InvalidOperationException()|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3207
                                  {
                                      ~RH3207()
                                      {
                                          throw new System.InvalidOperationException();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a block-bodied finalizer is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3207-001")]
    public async Task VerifyBlockBodiedFinalizerIsNotReported()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207()
                                    {
                                        System.GC.KeepAlive(this);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a finalizer whose expression body carries a directive before the expression is not reported,
    /// because the formatter refuses to rewrite it and the code fix could therefore not converge
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithDirectiveBeforeExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207() =>
                                #pragma warning disable CS0618
                                        System.GC.KeepAlive(this);
                                #pragma warning restore CS0618
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a finalizer whose expression body carries a region directive after the expression is not reported,
    /// because the formatter refuses to move a region directive into the generated block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithRegionAfterExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207() => System.GC.KeepAlive(this)
                                #region Finalizer
                                        ;
                                #endregion // Finalizer
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a finalizer whose expression body carries a directive after the expression is still reported
    /// and fixed, because that directive travels into the generated statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207() {|#0:=> System.GC.KeepAlive(this)|}
                                #pragma warning disable CS0618
                                        ;
                                }
                                """;

        const string resultData = """
                                  internal class RH3207
                                  {
                                      ~RH3207()
                                      {
                                          System.GC.KeepAlive(this)
                                  #pragma warning disable CS0618
                                              ;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a finalizer whose expression starts on the line after the arrow is fixed to an expression statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionOnNextLineIsFixedToExpressionStatement()
    {
        const string testData = """
                                internal class RH3207
                                {
                                    ~RH3207() {|#0:=>
                                        System.GC.KeepAlive(this)|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3207
                                  {
                                      ~RH3207()
                                      {
                                          System.GC.KeepAlive(this);
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment trailing the semicolon of a finalizer withholds the fix: a comment that RH5104 reports stands on
    /// a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyCommentTrailingTheSemicolonWithholdsTheFix()
    {
        const string source = """
                              internal class RH3207Second
                              {
                                  ~RH3207Second() {|RH3207:=> System.GC.KeepAlive(this)|}; // because
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment trailing the arrow withholds the fix, because the formatter refuses the member it would format,
    /// while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentTrailingTheArrow(string endOfLine)
    {
        const string source = """
                              internal class RH3207First
                              {
                                  ~RH3207First() {|RH3207:=> // why
                                      System.GC.KeepAlive(this)|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies an expression-bodied finalizer is reported, while a block-bodied finalizer is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3207-001")]
    public async Task ExpressionBodiedFinalizerIsReportedAndBlockBodiedFinalizerIsNot()
    {
        const string testData = """
                                class C
                                {
                                    ~C() {|RH3207:=> Release()|};

                                    private void Release()
                                    {
                                    }
                                }

                                class D
                                {
                                    ~D()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment between the expression and the semicolon of a finalizer whose expression stands on the line after
    /// the arrow withholds the fix, because the formatter refuses the finalizer it would format, while the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyNoFixIsOfferedForACommentBetweenTheExpressionAndTheSemicolon()
    {
        const string source = """
                              class C
                              {
                                  ~C() {|RH3207:=>
                                      Release()|} /* why */;

                                  private void Release()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix converts only the body of a finalizer and keeps its documentation comment and the spacing of
    /// its signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheSpacingOfTheSignature()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    ///<summary>x</summary>
                                    ~C( ) {|RH3207:=> Console.WriteLine()|};
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      ///<summary>x</summary>
                                      ~C( )
                                      {
                                          Console.WriteLine();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that a finalizer whose expression body the fix converts, and which shares its line with a field behind
    /// it, keeps its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAFinalizerThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    ~C() {|RH3207:=> Release()|}; int _b;

                                    void Release()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     ~C()
                                     {
                                         Release();
                                     }
                                     int _b;

                                     void Release()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in front of the arrow withholds the fix, because the formatter refuses the member it would format,
    /// while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheArrow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  ~C() // c
                                      {|RH3207:=> Release()|};

                                  void Release()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside the expression body of a finalizer whose restore stands behind the
    /// member would have the new closing brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-005")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace()
    {
        const string source = """
                              class C
                              {
                                  static void Bar(int a, int b)
                                  {
                                  }

                                  ~C() {|RH3207:=> Bar(1,
                              #pragma warning disable CS0618
                                      2)|};
                              #pragma warning restore CS0618
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("~C() {|RH3207:=> _ = 1|}; /** c\n        d */ int _a;")]
    [DataRow("int _a; /* c\n        d */ ~C()\n        {|RH3207:=> _ = 1|};")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class RH3207First
                                {
                                    ~RH3207First() {|#0:=> System.GC.KeepAlive(this)|};
                                }

                                internal class RH3207Second
                                {
                                    ~RH3207Second() {|#1:=> System.GC.KeepAlive(this)|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3207First
                                  {
                                      ~RH3207First()
                                      {
                                          System.GC.KeepAlive(this);
                                      }
                                  }

                                  internal class RH3207Second
                                  {
                                      ~RH3207Second()
                                      {
                                          System.GC.KeepAlive(this);
                                      }
                                  }
                                  """;

        // Verifies two expression-bodied finalizers are fixed in one Fix All iteration
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}