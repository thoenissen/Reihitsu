using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer, RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that an expression-bodied implicit conversion operator is detected and fixed to a return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3206-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyImplicitConversionOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    private int _value;

                                    public static implicit operator int(RH3206 instance) {|#0:=> instance._value|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      private int _value;

                                      public static implicit operator int(RH3206 instance)
                                      {
                                          return instance._value;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied explicit conversion operator is detected and fixed to a return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3206-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExplicitConversionOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static explicit operator RH3206(int value) {|#0:=> new RH3206()|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      public static explicit operator RH3206(int value)
                                      {
                                          return new RH3206();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that expression-bodied checked and unchecked explicit conversion operators are both detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3206-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyCheckedExplicitConversionOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    private long _value;

                                    public static explicit operator int(RH3206 instance) {|#0:=> (int)instance._value|};

                                    public static explicit operator checked int(RH3206 instance) {|#1:=> checked((int)instance._value)|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      private long _value;

                                      public static explicit operator int(RH3206 instance)
                                      {
                                          return (int)instance._value;
                                      }

                                      public static explicit operator checked int(RH3206 instance)
                                      {
                                          return checked((int)instance._value);
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a throw-expression-bodied conversion operator is fixed to a throw statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3206-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyThrowExpressionBodiedConversionOperatorIsFixedToThrowStatement()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static explicit operator int(RH3206 instance) {|#0:=> throw new System.InvalidCastException()|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      public static explicit operator int(RH3206 instance)
                                      {
                                          throw new System.InvalidCastException();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a block-bodied conversion operator is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3206-001")]
    public async Task VerifyBlockBodiedConversionOperatorIsNotReported()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static implicit operator int(RH3206 instance)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a conversion operator whose expression body carries a directive before the expression is not reported,
    /// because the formatter refuses to rewrite it and the code fix could therefore not converge
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithDirectiveBeforeExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static implicit operator int(RH3206 instance) =>
                                #pragma warning disable CS0618
                                        0;
                                #pragma warning restore CS0618
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a conversion operator whose expression body carries a directive after the expression is still reported
    /// and fixed, because that directive travels into the generated statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static implicit operator int(RH3206 instance) {|#0:=> 0|}
                                #pragma warning disable CS0618
                                        ;
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      public static implicit operator int(RH3206 instance)
                                      {
                                          return 0
                                  #pragma warning disable CS0618
                                              ;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a conversion operator whose expression starts on the line after the arrow is fixed to a single-spaced return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionOnNextLineIsFixedToSingleSpacedReturn()
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static implicit operator int(RH3206 instance) {|#0:=>
                                        0|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      public static implicit operator int(RH3206 instance)
                                      {
                                          return 0;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix of a conversion operator whose expression stands behind a blank line below the arrow joins the expression to the
    /// created <c>return</c> keyword and drops the blank line, as the formatter does, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("SHARED-BODY-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyExpressionBehindABlankLineIsFixedToSingleSpacedReturn(string endOfLine)
    {
        const string testData = """
                                internal class RH3206
                                {
                                    public static implicit operator int(RH3206 instance) {|#0:=>

                                        0|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      public static implicit operator int(RH3206 instance)
                                      {
                                          return 0;
                                      }
                                  }
                                  """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(resultData, endOfLine),
                     Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment trailing the semicolon of a conversion operator withholds the fix: a comment that RH5104 reports
    /// stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyCommentTrailingTheSemicolonWithholdsTheFix()
    {
        const string source = """
                              internal class RH3206
                              {
                                  public static explicit operator RH3206(int value) {|RH3206:=> new RH3206()|}; // because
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
                              internal class RH3206
                              {
                                  public static implicit operator int(RH3206 instance) {|RH3206:=> // why
                                      0|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies expression-bodied implicit, explicit, and checked explicit conversion operators are reported, while a
    /// block-bodied conversion operator is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3206-001")]
    public async Task EveryExpressionBodiedConversionOperatorKindIsReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private int _value;

                                    public static implicit operator int(C c) {|RH3206:=> c._value|};

                                    public static explicit operator C(int v) {|RH3206:=> throw new NotSupportedException()|};

                                    public static explicit operator checked byte(C c) {|RH3206:=> checked((byte)c._value)|};

                                    public static explicit operator byte(C c)
                                    {
                                        return (byte)c._value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix converts only the body of a conversion operator and keeps the spacing of its signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheSpacingOfTheSignature()
    {
        const string testData = """
                                class C
                                {
                                    public static implicit  operator int( C a ) {|RH3206:=> 0|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      public static implicit  operator int( C a )
                                      {
                                          return 0;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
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
                                  public static implicit operator int(C c) // c
                                      {|RH3206:=> 1|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside the expression body of a conversion operator whose restore stands behind the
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
                                  static int Foo(int a, int b)
                                  {
                                      return a + b;
                                  }

                                  public static implicit operator int(C instance) {|RH3206:=> Foo(1,
                              #pragma warning disable CS0618
                                      2)|};
                              #pragma warning restore CS0618
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment between the expression and the semicolon withholds the fix, because the formatter refuses the
    /// conversion operator it would format, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheSemicolon(string endOfLine)
    {
        const string source = """
                              internal class RH3206
                              {
                                  public static implicit operator int(RH3206 instance) {|RH3206:=> 0|} /* c */;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifying that the fix of an expression-bodied checked conversion to a tuple type keeps <c>checked</c> glued to the
    /// tuple type as written, because the fix converts only the body and does not format the signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheCheckedInFrontOfATupleTypeAsWritten()
    {
        const string testData = """
                                internal class C
                                {
                                    public static explicit operator (int, int)(C c)
                                    {
                                        return default;
                                    }

                                    public static explicit operator checked(int, int)(C c) {|#0:=> default|};
                                }
                                """;

        const string resultData = """
                                  internal class C
                                  {
                                      public static explicit operator (int, int)(C c)
                                      {
                                          return default;
                                      }

                                      public static explicit operator checked(int, int)(C c)
                                      {
                                          return default;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public static implicit operator int(C a) {|RH3206:=> 1|}; /** c\n        d */ int _a;")]
    [DataRow("int _a; /* c\n        d */ public static implicit operator int(C a)\n        {|RH3206:=> 1|};")]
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
                                internal class RH3206
                                {
                                    public static implicit operator int(RH3206 instance) {|#0:=> 0|};

                                    public static explicit operator RH3206(int value) {|#1:=> new RH3206()|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3206
                                  {
                                      public static implicit operator int(RH3206 instance)
                                      {
                                          return 0;
                                      }

                                      public static explicit operator RH3206(int value)
                                      {
                                          return new RH3206();
                                      }
                                  }
                                  """;

        // Verifies two expression-bodied conversion operators are fixed in one Fix All iteration
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}