using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer, RH3205ExpressionStyleOperatorsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that an expression-bodied binary operator is detected and fixed to a return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodiedBinaryOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right) {|#0:=> left|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator +(RH3205 left, RH3205 right)
                                      {
                                          return left;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied unary operator is detected and fixed to a return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodiedUnaryOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static bool operator !(RH3205 value) {|#0:=> value == null|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static bool operator !(RH3205 value)
                                      {
                                          return value == null;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a throw-expression-bodied operator is fixed to a throw statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyThrowExpressionBodiedOperatorIsFixedToThrowStatement()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator -(RH3205 value) {|#0:=> throw new System.NotSupportedException()|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator -(RH3205 value)
                                      {
                                          throw new System.NotSupportedException();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a void compound assignment operator is fixed to an expression statement without a return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyVoidCompoundAssignmentOperatorIsFixedToExpressionStatement()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    private int _value;

                                    public void operator +=(int amount) {|#0:=> _value += amount|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      private int _value;

                                      public void operator +=(int amount)
                                      {
                                          _value += amount;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a void instance increment operator is fixed to an expression statement without a return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyVoidIncrementOperatorIsFixedToExpressionStatement()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    private int _value;

                                    public void operator ++() {|#0:=> _value++|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      private int _value;

                                      public void operator ++()
                                      {
                                          _value++;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied static virtual interface operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyStaticVirtualInterfaceOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal interface IRH3205<T>
                                    where T : IRH3205<T>
                                {
                                    static virtual T operator +(T left, T right) {|#0:=> left|};
                                }
                                """;

        const string resultData = """
                                  internal interface IRH3205<T>
                                      where T : IRH3205<T>
                                  {
                                      static virtual T operator +(T left, T right)
                                      {
                                          return left;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an abstract interface operator without a body is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    public async Task VerifyOperatorWithoutBodyIsNotReported()
    {
        const string testData = """
                                internal interface IRH3205<T>
                                    where T : IRH3205<T>
                                {
                                    static abstract T operator +(T left, T right);
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a block-bodied operator is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    public async Task VerifyBlockBodiedOperatorIsNotReported()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right)
                                    {
                                        return left;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an operator whose expression body carries a directive before the expression is not reported,
    /// because the formatter refuses to rewrite it and the code fix could therefore not converge
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithDirectiveBeforeExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right) =>
                                #pragma warning disable CS0618
                                        left;
                                #pragma warning restore CS0618
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an operator whose expression body carries a directive after the expression is still reported
    /// and fixed, because that directive travels into the generated statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right) {|#0:=> left|}
                                #pragma warning disable CS0618
                                        ;
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator +(RH3205 left, RH3205 right)
                                      {
                                          return left
                                  #pragma warning disable CS0618
                                              ;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an operator whose expression starts on the line after the arrow is fixed to a single-spaced return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionOnNextLineIsFixedToSingleSpacedReturn()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right) {|#0:=>
                                        left|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator +(RH3205 left, RH3205 right)
                                      {
                                          return left;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix of a operator whose expression stands behind a blank line below the arrow joins the expression to the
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
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right) {|#0:=>

                                        left|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator +(RH3205 left, RH3205 right)
                                      {
                                          return left;
                                      }
                                  }
                                  """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(resultData, endOfLine),
                     Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment trailing the semicolon survives the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyCommentTrailingTheSemicolonSurvivesFix()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator -(RH3205 left, RH3205 right) {|#0:=> right|}; // because
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator -(RH3205 left, RH3205 right)
                                      {
                                          return right;
                                      } // because
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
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
                              internal class RH3205
                              {
                                  public static RH3205 operator +(RH3205 left, RH3205 right) {|RH3205:=> // why
                                      left|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies expression-bodied unary, binary, compound-assignment, <c>true</c>, and static virtual interface
    /// operators are reported, while a block-bodied operator and an abstract operator are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3205-001")]
    public async Task EveryExpressionBodiedOperatorKindIsReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private int _value;

                                    public static C operator +(C a, C b) {|RH3205:=> a|};

                                    public static C operator -(C a) {|RH3205:=> throw new InvalidOperationException()|};

                                    public void operator +=(int value) {|RH3205:=> _value += value|};

                                    public static bool operator true(C c) {|RH3205:=> true|};

                                    public static bool operator false(C c)
                                    {
                                        return false;
                                    }
                                }

                                interface I<T> where T : I<T>
                                {
                                    static abstract T operator *(T a, T b);

                                    static virtual T operator /(T a, T b) {|RH3205:=> a|};
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the diagnostic covers the arrow and an expression on the next line, without the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-002")]
    public async Task DiagnosticCoversTheArrowAndTheExpressionOnTheNextLine()
    {
        const string testData = """
                                class C
                                {
                                    public static C operator +(C a, C b) {|RH3205:=>
                                        a|};
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix converts only the body of an operator and keeps the spacing of its signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheSpacingOfTheSignature()
    {
        const string testData = """
                                class C
                                {
                                    public static C  operator +( C a, C b ) {|RH3205:=> a|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      public static C  operator +( C a, C b )
                                      {
                                          return a;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class RH3205
                              {
                                  public static RH3205 operator +(RH3205 left, RH3205 right) => left;

                                  public static RH3205 operator -(RH3205 left, RH3205 right) => right;
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that an operator whose expression body the fix converts, and which shares its line with a field behind
    /// it, keeps its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAnOperatorThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public static C operator +(C left, C right) {|RH3205:=> left|}; int _b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public static C operator +(C left, C right)
                                     {
                                         return left;
                                     }
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an operator whose expression body the fix converts, and which shares its line with a field behind it
    /// across a comment, keeps its own line, the comment stays behind the new closing brace, and the field starts the next
    /// line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixSeparatesAnOperatorFromAFieldBehindItAcrossAComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public static C operator +(C left, C right) {|RH3205:=> left|}; /* c */ int _b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public static C operator +(C left, C right)
                                     {
                                         return left;
                                     } /* c */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported operators on one line gives the result of the single fixes one after another,
    /// in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoOperatorsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public static C operator +(C a, C b) {|RH3205:=> a|}; public static C operator -(C a, C b) {|RH3205:=> a|};
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public static C operator +(C a, C b)
                                     {
                                         return a;
                                     }
                                     public static C operator -(C a, C b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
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
                                  public static C operator +(C a, C b) // c
                                      {|RH3205:=> a|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside the expression body of an operator whose restore stands behind the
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
                                  static C Foo(C a, C b)
                                  {
                                      return a;
                                  }

                                  public static C operator +(C left, C right) {|RH3205:=> Foo(left,
                              #pragma warning disable CS0618
                                      right)|};
                              #pragma warning restore CS0618
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment between the expression and the semicolon withholds the fix, because the formatter refuses the
    /// operator it would format, while the diagnostic stays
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
                              internal class RH3205
                              {
                                  public static RH3205 operator -(RH3205 value) {|RH3205:=> value|} /* c */;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix replaces only the body and keeps the signature as written: a line break between the return type and
    /// the <c>operator</c> keyword stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsALineBreakBetweenTheReturnTypeAndTheOperatorKeywordAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public static C
                                        operator +(C a, C b) {|RH3205:=> a|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      public static C
                                          operator +(C a, C b)
                                      {
                                          return a;
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifying that the fix of an expression-bodied checked operator keeps <c>checked</c> glued to the operator token as
    /// written, because the fix converts only the body and does not format the signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheCheckedOfTheOperatorHeadAsWritten()
    {
        const string testData = """
                                internal class C
                                {
                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static C operator checked+(C a, C b) {|#0:=> a|};
                                }
                                """;

        const string resultData = """
                                  internal class C
                                  {
                                      public static C operator +(C a, C b)
                                      {
                                          return a;
                                      }

                                      public static C operator checked+(C a, C b)
                                      {
                                          return a;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the closing brace of the type behind the converted operator on its line gets a line of its own, in the
    /// column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfTheTypeBehindTheConvertedOperatorALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    public static C operator +(C a, C b) {|RH3205:=> a|}; }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public static C operator +(C a, C b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class RH3205
                                {
                                    public static RH3205 operator +(RH3205 left, RH3205 right) {|#0:=> left|};

                                    public static RH3205 operator -(RH3205 left, RH3205 right) {|#1:=> right|};
                                }
                                """;

        const string resultData = """
                                  internal class RH3205
                                  {
                                      public static RH3205 operator +(RH3205 left, RH3205 right)
                                      {
                                          return left;
                                      }

                                      public static RH3205 operator -(RH3205 left, RH3205 right)
                                      {
                                          return right;
                                      }
                                  }
                                  """;

        // Verifies two expression-bodied operators are fixed in one Fix All iteration
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}