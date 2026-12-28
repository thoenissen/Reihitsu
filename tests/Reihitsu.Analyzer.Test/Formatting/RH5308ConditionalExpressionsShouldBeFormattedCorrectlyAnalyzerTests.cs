using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that a conditional expression on a single line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    public async Task VerifySingleLineConditionalIsNotReported()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string Method(bool condition)
                                    {
                                        return condition ? "1" : "2";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a correctly aligned multi-line conditional expression is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    public async Task VerifyAlignedMultiLineConditionalIsNotReported()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string Method(bool condition)
                                    {
                                        var value = condition
                                                        ? "1"
                                                        : "2";

                                        return value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a misaligned multi-line conditional expression is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    public async Task VerifyMisalignedConditionalIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string Method(bool condition)
                                    {
                                        var value = condition
                                {|#0:?|} "1"
                                : "2";

                                        return value;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH5308
                                  {
                                      string Method(bool condition)
                                      {
                                          var value = condition
                                                          ? "1"
                                                          : "2";

                                          return value;
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that a <c>?</c> token left on the condition line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    public async Task VerifyQuestionTokenOnConditionLineIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string Method(bool condition)
                                    {
                                        var value = condition {|#0:?|} "1"
                                                        : "2";

                                        return value;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH5308
                                  {
                                      string Method(bool condition)
                                      {
                                          var value = condition
                                                          ? "1"
                                                          : "2";

                                          return value;
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that two separate misaligned conditional expressions are each detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    public async Task VerifyMultipleConditionalsAreDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string First(bool condition)
                                    {
                                        return condition
                                {|#0:?|} "1"
                                : "2";
                                    }

                                    string Second(bool condition)
                                    {
                                        return condition
                                {|#1:?|} "3"
                                : "4";
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH5308
                                  {
                                      string First(bool condition)
                                      {
                                          return condition
                                                     ? "1"
                                                     : "2";
                                      }

                                      string Second(bool condition)
                                      {
                                          return condition
                                                     ? "3"
                                                     : "4";
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a nested conditional whose operators break the indentation stair is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    public async Task VerifyNestedConditionalStairIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string Method(bool a, bool b)
                                    {
                                        var value = a
                                                        ? "1"
                                                        : b
                                {|#0:?|} "2"
                                : "3";

                                        return value;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH5308
                                  {
                                      string Method(bool a, bool b)
                                      {
                                          var value = a
                                                          ? "1"
                                                          : b
                                                              ? "2"
                                                              : "3";

                                          return value;
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that two sibling conditionals in the same statement are each detected and fixed, each laid out from the
    /// column its condition keeps, while the argument list around them stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifySiblingConditionalsInOneStatementAreDetectedAndFixed()
    {
        const string testData = """
                                internal class RH5308
                                {
                                    string Method(bool a, bool b)
                                    {
                                        return Combine(a
                                {|#0:?|} "1"
                                : "2", b
                                {|#1:?|} "3"
                                : "4");
                                    }

                                    string Combine(string x, string y) => x + y;
                                }
                                """;

        const string resultData = """
                                  internal class RH5308
                                  {
                                      string Method(bool a, bool b)
                                      {
                                          return Combine(a
                                                             ? "1"
                                                             : "2", b
                                                                        ? "3"
                                                                        : "4");
                                      }

                                      string Combine(string x, string y) => x + y;
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the spec example: a wrapped conditional whose question mark is on the line of its condition, or whose colon
    /// is on the line of its true branch, is reported, as is a conditional on one line that is the false branch of a wrapped
    /// conditional, while an outermost conditional on one line is not reported, also where a branch is itself a
    /// conditional or holds one in parentheses
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOperatorThatDoesNotStartItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a {|RH5308:?|}
                                                1 :
                                                2;
                                        var y = a
                                                    ? 1 {|RH5308::|} 2;
                                        var z = a ? 1 : 2;
                                        var w = a ? 1 : b ? 2 : 3;
                                        var v = a ? b ? 1 : 2 : 3;
                                        var u = a
                                                    ? 1
                                                    : b {|RH5308:?|} 2 : 3;
                                        var s = a ? (b ? 1 : 2) : 3;

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional nested in the false branch of a wrapped conditional is reported when its colon is on
    /// the line of its true branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-003")]
    public async Task VerifyNestedConditionalInBranchIsCheckedTheSameWay()
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                    ? 1
                                                    : b
                                                        ? 2 {|RH5308::|}
                                                        3;

                                        return x;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a conditional on one line whose true and false branches are both conditionals is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneLineConditionalWithAConditionalInBothBranchesIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b, bool c)
                                    {
                                        var x = a ? b ? 1 : 2 : c ? 3 : 4;

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional on one line whose false branch holds a conditional two levels deep is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneLineConditionalWithAConditionalTwoLevelsDeepIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b, bool c)
                                    {
                                        var x = a ? 1 : b ? 2 : c ? 3 : 4;

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional on one line whose false branch is a conditional with a comment behind its question mark is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneLineConditionalWithACommentInItsNestedConditionalIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a ? 1 : b ? /* c */ 2 : 3;

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional on one line that is the true branch of a wrapped conditional is checked with it and reported on its question mark
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneLineConditionalInTheTrueBranchOfAWrappedConditionalIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                    ? b {|RH5308:?|} 1 : 2
                                                    : 3;

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional on one line in an argument in a branch of a wrapped conditional is not a branch, so it is an outermost conditional on one line and is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneLineConditionalInAnArgumentInABranchOfAWrappedConditionalIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                    ? 1
                                                    : N(b ? 2 : 3);

                                        return x;
                                    }

                                    int N(int v)
                                    {
                                        return v;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional on one line in a lambda body in a branch of a wrapped conditional is not a branch, so it is an outermost conditional on one line and is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOneLineConditionalInALambdaBodyInABranchOfAWrappedConditionalIsNotReported(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Func<int> M(bool a, bool b)
                                    {
                                        Func<int> x = a
                                                          ? () => 1
                                                          : () => b ? 2 : 3;

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an operator which starts its line outside the column one level deeper than the condition, and one
    /// further level per nesting, is reported, while operators in those columns are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-003")]
    public async Task VerifyOperatorThatStartsItsLineOutsideItsColumnIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                {|RH5308:?|} 1
                                                : 2;
                                        var y = a
                                                    ? 1
                                                    : b
                                                    {|RH5308:?|} 2
                                                    : 3;
                                        var z = a
                                                    ? 1
                                                    : b
                                                        ? 2
                                                        : 3;

                                        return x;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that one diagnostic per outermost conditional is reported, on the question mark when both the question
    /// mark and the colon are misplaced
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    public async Task VerifyOnlyFirstMisplacedOperatorIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        var x = a {|RH5308:?|}
                                                1 :
                                                2;

                                        return x;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix puts every question mark and colon on its own line followed by its branch, one level
    /// deeper than the condition and one further level for each nested conditional
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    public async Task VerifyFixLaysOutConditionalAsStair()
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a {|RH5308:?|}
                                                1 :
                                                b ? 2 : 3;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x = a
                                                     ? 1
                                                     : b
                                                         ? 2
                                                         : 3;

                                         return x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix puts every question mark and colon on its own line followed by its branch, one level
    /// deeper than the condition and one further level for each nested conditional, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    public async Task VerifyFixLaysOutConditionalAsStairWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a {|RH5308:?|}
                                                1 :
                                                b ? 2 : 3;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x = a
                                                     ? 1
                                                     : b
                                                         ? 2
                                                         : 3;

                                         return x;
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that a refused comment between the type and the name of the declaration that holds the conditional
    /// expression does not withhold the fix: the fix formats only the conditional, which holds no refused shape, and the
    /// declaration around it stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-005")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixIsOfferedWhenTheStatementHoldsACommentTheFormatterRefusesOutsideTheConditional()
    {
        const string source = """
                              internal class C
                              {
                                  private string M(bool condition)
                                  {
                                      string /* c */ other = null,
                                                     value = condition {|RH5308:?|} "1"
                                                                 : "2";

                                      return value + other;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class C
                                   {
                                       private string M(bool condition)
                                       {
                                           string /* c */ other = null,
                                                          value = condition
                                                                      ? "1"
                                                                      : "2";

                                           return value + other;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the <c>?</c> of one conditional and behind the <c>:</c> of another
    /// is reported, and no code fix is offered for either, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    public async Task SpecExampleNoFixIsOfferedForACommentBehindAnOperator()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      var x = a {|RH5308:?|} // c
                                          1
                                          : 2;
                                      var y = a
                                                  ? 1 {|RH5308::|} // c
                                                  2;

                                      return x;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies the specification example: the conditional whose <c>?</c> a comment follows is reported, although the formatter
    /// leaves the input unchanged, because the formatter refuses the shape as unsupported and does not keep it; the fix is
    /// withheld
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH5308-005")]
    public async Task SpecExampleConditionalTheFormatterRefusesIsReported()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      var x = a {|RH5308:?|} // c
                                          1
                                          : 2;

                                      return x;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that an inline block comment behind the <c>?</c> of a conditional that is not laid out yet withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    public async Task NoFixIsOfferedForAnInlineCommentBehindTheQuestionMark()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      var z = a {|RH5308:?|} /* c */ 1
                                              : 2;

                                      return z;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a directive and disabled text behind the <c>?</c> withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    public async Task NoFixIsOfferedForADirectiveBehindTheQuestionMark()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      return a {|RH5308:?|}
                              #if DEBUG
                                          1
                              #else
                                          2
                              #endif
                                          : 3;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a reported conditional without a comment gets its fix when the statement holds another conditional with a
    /// comment behind its operator, outside the reported conditional: the fix formats only the reported conditional
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-005")]
    public async Task FixIsOfferedWhenTheStatementHoldsAnotherConditionalWithACommentBehindItsOperator()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      return N(a {|RH5308:?|} 1
                                               : 2, a ? /* c */ 3 : 4);
                                  }

                                  int N(int x, int y) => x + y;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(bool a)
                                       {
                                           return N(a
                                                        ? 1
                                                        : 2, a ? /* c */ 3 : 4);
                                       }

                                       int N(int x, int y) => x + y;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment on the line above the operator's line does not withhold
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    public async Task SpecExampleCommentAboveTheOperatorsLineDoesNotWithholdTheFix()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      var x = a
                                              // c
                                              {|RH5308:?|} 1
                                              : 2;

                                      return x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(bool a)
                                       {
                                           var x = a

                                                       // c
                                                       ? 1
                                                       : 2;

                                           return x;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example: a conditional in an argument of an <c>[assembly:]</c> attribute stands in no statement
    /// and no member; it is reported, and the fix lays it out from the column its condition keeps
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    public async Task SpecExampleFixIsOfferedForAConditionalInAnAssemblyAttribute()
    {
        const string source = """
                              [assembly: System.CLSCompliant(true {|RH5308:?|}
                                  true :
                                  false)]
                              """;
        const string fixedSource = """
                                   [assembly: System.CLSCompliant(true
                                                                      ? true
                                                                      : false)]
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that a conditional in an argument of a <c>[module:]</c> attribute is reported, and the fix lays it out from the
    /// column its condition keeps
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    public async Task FixIsOfferedForAConditionalInAModuleAttribute()
    {
        const string source = """
                              [module: System.CLSCompliant(true {|RH5308:?|}
                                  true :
                                  false)]
                              """;
        const string fixedSource = """
                                   [module: System.CLSCompliant(true
                                                                    ? true
                                                                    : false)]
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
    }

    /// <summary>
    /// Verifies that the fix is offered for a conditional in an argument of an attribute on a type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    public async Task FixIsOfferedForAConditionalInAnAttributeOnAType()
    {
        const string source = """
                              [System.CLSCompliant(true {|RH5308:?|}
                                  true :
                                  false)]
                              public class C
                              {
                              }
                              """;

        Assert.IsNotNull(await TryApplyCodeFixAsync(RemoveMarkup(source)), "The fix must be offered for a conditional in a type's attribute.");
        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: in a file with a syntax error elsewhere the conditional is reported, and no code fix
    /// is offered, because the formatter returns the document unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task SpecExampleNoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      var x = a {|RH5308:?|}
                                              1 :
                                              2;

                                      return x;
                                  }

                                  void N(
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a conditional operator behind a comment that starts its line outside the operator column is reported, although the operator behind the comment reaches that column, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyOperatorBehindMisplacedLeadingCommentIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        return a
                                           /* t */ {|RH5308:?|} 1
                                                   : 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a)
                                     {
                                         return a
                                                    /* t */ ? 1
                                                    : 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: the fix lays out the conditional from the column its condition keeps, while the
    /// misspaced declaration in front of it and the code of the branch stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixLeavesTheCodeInFrontOfTheConditionalAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, int b)
                                    {
                                        var  r=a {|RH5308:?|} b+1
                                            : 2;

                                        return r;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, int b)
                                     {
                                         var  r=a
                                                    ? b+1
                                                    : 2;

                                         return r;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a conditional with a comment behind its question mark elsewhere in the statement,
    /// outside the reported conditional, does not withhold the fix, which lays out only the reported conditional
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-005")]
    public async Task SpecExampleConditionalWithACommentElsewhereInTheStatementDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = (a {|RH5308:?|}
                                            1 : 2)
                                            + (b ? /* c */ 3 : 4);

                                        return x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x = (a
                                                      ? 1
                                                      : 2)
                                             + (b ? /* c */ 3 : 4);

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a conditional that holds, in a branch, a conditional with a comment behind
    /// its question mark, which the formatter refuses as part of the reported conditional
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    public async Task NoFixIsOfferedWhenTheConditionalHoldsAConditionalWithACommentBehindItsOperatorInABranch()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a, bool b)
                                  {
                                      var x = a {|RH5308:?|}
                                          (b ? /* c */ 3 : 4) : 2;

                                      return x;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a reported conditional in an argument inside a branch of a reported conditional is laid out with
    /// the outer one, and that Fix All corrects both in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllCorrectsAReportedConditionalInsideABranchOfAReportedConditionalInOneApplication()
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a {|RH5308:?|} N(b {|RH5308:?|} 1
                                            : 2) : 3;

                                        return x;
                                    }

                                    int N(int v)
                                    {
                                        return v;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x = a
                                                     ? N(b
                                                             ? 1
                                                             : 2)
                                                     : 3;

                                         return x;
                                     }

                                     int N(int v)
                                     {
                                         return v;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, static config => config.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that the fix of a conditional expression whose branch's argument list stands on the line below the invoked name
    /// joins the argument list onto the name
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-039")]
    public async Task VerifyFixJoinsBranchArgumentListBelowItsName(string endOfLine)
    {
        const string testData = """
                                internal class Example
                                {
                                    private static int Method(bool a)
                                    {
                                        return a {|RH5308:?|} Get
                                        (1)
                                            : 2;
                                    }

                                    private static int Get(int value)
                                    {
                                        return value;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static int Method(bool a)
                                     {
                                         return a
                                                    ? Get(1)
                                                    : 2;
                                     }

                                     private static int Get(int value)
                                     {
                                         return value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the conditional expression, joins the wrapped list of a conditional element access in a
    /// branch, as it joins the list of an element access there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-014")]
    public async Task VerifyFixJoinsConditionalElementAccessListInABranch(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool x, int[,] c)
                                    {
                                        var a = x {|RH5308:?|}
                                                    (c?[1,
                                                        2] ?? 0) : 1;
                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool x, int[,] c)
                                     {
                                         var a = x
                                                     ? (c?[1, 2] ?? 0)
                                                     : 1;
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the code of a condition that spans lines: the condition's first token keeps its column, so
    /// its continuation line keeps its column too, and only the operators are laid out from the condition
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsTheContinuationLineOfAConditionThatSpansLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var s = ( // c
                                        x + 3) > 0 ? 1 :
                                        2;

                                        return s;
                                    }
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          var s = ( // c
                                          x + 3) > 0
                                                      ? 1
                                                      : 2;

                                          return s;
                                      }
                                  }
                                  """;

        var actual = await ApplyCodeFixAsync(ConvertEndOfLine(testData, endOfLine));

        Assert.AreEqual(ConvertEndOfLine(resultData, endOfLine), actual);
    }

    /// <summary>
    /// Verifies that the fix of a conditional whose operators end their lines also spreads the conditional in parentheses that is
    /// its true branch, because a nested conditional in parentheses belongs to the construct
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5308-004")]
    public async Task VerifyFixSpreadsAParenthesizedConditionalInTheBranchOfAReportedConditional(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var q = a {|RH5308:?|}
                                                (b ? 1 : 2) :
                                                3;

                                        return q;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var q = a
                                                     ? (b
                                                            ? 1
                                                            : 2)
                                                     : 3;

                                         return q;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the conditional expression, leaves the argument list in its branch on one line when
    /// the list's only line break split a member access inside the first argument
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-061")]
    public async Task VerifyFixLeavesTheArgumentListInABranchOnOneLineWhenAnArgumentSplitAMemberAccess(string endOfLine)
    {
        const string testCode = """
                                class E
                                {
                                    public int B;
                                }

                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a;
                                    }

                                    int N(E e, int y, bool c)
                                    {
                                        return c {|RH5308:?|} M(e.
                                            B, y)
                                            : 0;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class E
                                 {
                                     public int B;
                                 }

                                 class C
                                 {
                                     int M(int a, int b)
                                     {
                                         return a;
                                     }

                                     int N(E e, int y, bool c)
                                     {
                                         return c
                                                    ? M(e.B, y)
                                                    : 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5308-004 example: a nested conditional in parentheses is laid out with the outer one, and its condition and
    /// the branches keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task SpecExampleFixSpreadsAConditionalInParenthesesAndKeepsTheCodeOfItsParts(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b, int c)
                                    {
                                        var x = a {|RH5308:?|}
                                                c+1 :
                                                ( b==a ? c+2 : 3 );

                                        return x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b, int c)
                                     {
                                         var x = a
                                                     ? c+1
                                                     : (b==a
                                                            ? c+2
                                                            : 3);

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5308-004 example: a conditional that is a branch without parentheses is laid out with the outer one, and
    /// its condition keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheConditionOfANestedConditional(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, int b, int c)
                                    {
                                        var r = a {|RH5308:?|} 1
                                            : b==c ? 2 : 3;

                                        return r;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, int b, int c)
                                     {
                                         var r = a
                                                     ? 1
                                                     : b==c
                                                         ? 2
                                                         : 3;

                                         return r;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5308-004 example: a line break formatting would join inside a branch is joined, the conditional is then
    /// judged on one line and laid out on it, and the other branch keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5308-004")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutTheConditionalOnOneLineWhenAJoinRemovesItsOnlyLineBreak(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, string s)
                                    {
                                        var r = a {|RH5308:?|} s
                                            .Length : 1+2;

                                        return r;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, string s)
                                     {
                                         var r = a ? s.Length : 1+2;

                                         return r;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the blank lines between an operator and the branch behind it are laid out as the formatter lays them out:
    /// they are no gap between two parts
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixRemovesABlankLineBetweenAnOperatorAndItsBranch(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        var r = a {|RH5308:?|} 1 :

                                            2;

                                        return r;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a)
                                     {
                                         var r = a
                                                     ? 1
                                                     : 2;

                                         return r;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line breaks behind the operators of a conditional in parentheses, which is a branch of the reported
    /// conditional and so belongs to the construct, are moved in front of them by the one fix of the outer operator
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    public async Task FixMovesTheLineBreaksBehindTheOperatorsOfAConditionalInParenthesesInABranch(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int N(bool a, bool b)
                                    {
                                        return a {|RH5308:?|} 1
                                            : (b ?
                                                  2 :
                                                  3);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int N(bool a, bool b)
                                     {
                                         return a
                                                    ? 1
                                                    : (b
                                                           ? 2
                                                           : 3);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example: a comment line above the condition, which is the leading trivia of the
    /// conditional's first token, keeps its text and its column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task SpecExampleACommentAboveTheConditionStaysAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        return
                                         // c
                                            a {|RH5308:?|}
                                                1 : 2;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a)
                                     {
                                         return
                                          // c
                                             a
                                                 ? 1
                                                 : 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies a comment line above the outermost condition stays as written where the reported conditional is nested
    /// in the false branch and the fix lays out the outermost conditional, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsACommentAboveTheOutermostConditionOfANestedConditional(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        return
                                    // c
                                            a
                                                ? 1
                                                : b {|RH5308:?|} 2 : 3;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         return
                                     // c
                                             a
                                                 ? 1
                                                 : b
                                                     ? 2
                                                     : 3;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the lines above the condition stay as written where formatting would change them: a comment line in column 0 and a documentation comment off the column of the condition, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheLinesAboveTheConditionAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        return
                                // c
                                                /// <summary>x</summary>
                                            a {|RH5308:?|}
                                                1 : 2;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a)
                                     {
                                         return
                                 // c
                                                 /// <summary>x</summary>
                                             a
                                                 ? 1
                                                 : 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies Fix All corrects two conditionals in one document, each with a comment line in another column above its
    /// condition, in one iteration, and both comment lines stay as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixAllCorrectsConditionalsWithACommentAboveEachCondition(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x =
                                    // c
                                            a {|RH5308:?|}
                                                1 : 2;
                                        var y =
                                    // d
                                            b {|RH5308:?|}
                                                3 : 4;

                                        return x + y;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x =
                                     // c
                                             a
                                                 ? 1
                                                 : 2;
                                         var y =
                                     // d
                                             b
                                                 ? 3
                                                 : 4;

                                         return x + y;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a branch is laid out as formatting lays it out where the target's line starts in column 0 and the lines
    /// of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              class C { static bool B;
                              string _x = B {|RH5308:?|} "" : """
                              →→a
                              →→  b
                              →→"""; }
                              """";
        const string fixedSource = """"
                                   class C { static bool B;
                                   string _x = B
                                                   ? ""
                                                   : """
                                                     a
                                                       b
                                                     """; }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a conditional expression a <c>switch</c> inside an argument switches on joins the line break
    /// behind <c>checked</c>, as formatting the document does
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsALineBreakInFrontOfAnOpeningDelimiterInsideAnArgument(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(long a, bool f)
                                    {
                                        Use((f {|RH5308:?|} checked
                                             ((int)a)
                                             : 2) switch
                                            {
                                                _ => 1
                                            });
                                    }

                                    void Use(object value)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(long a, bool f)
                                     {
                                         Use((f
                                                  ? checked((int)a)
                                                  : 2) switch
                                             {
                                                 _ => 1
                                             });
                                     }

                                     void Use(object value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional operator behind the closing line of a comment that spans several lines is reported, and the formatter refuses the
    /// code the fix would format, so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("SHARED-FIX-010")]
    public async Task OperatorBehindTheClosingLineOfACommentIsReportedWithoutFix()
    {
        const string source = """
                              class C
                              {
                                  int M(bool a)
                                  {
                                      return a
                                             /* one
                                                two */ {|RH5308:?|} 1
                                                 : 2;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that the fix, which keeps the code of the lambda and moves it as one piece, leaves the lines of the inactive
    /// directives in its body as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfABranchNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                using System;

                                class C
                                {
                                    void M(bool a)
                                    {
                                        Func<int, int> f = a {|RH5308:?|} x =>
                                                               {
                                                                   int y = x;


                                {{KeptDirectiveLines.InsideAString}}


                                                                   return y;
                                                               }
                                                             : null;
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     using System;

                                     class C
                                     {
                                         void M(bool a)
                                         {
                                             Func<int, int> f = a
                                                                    ? x =>
                                                                      {
                                                                          int y = x;


                                     {{KeptDirectiveLines.InsideAString}}


                                                                          return y;
                                                                      }
                                                                    : null;
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    string Method(bool a, bool b)
                                    {
                                        return (a
                                {|#0:?|} "1"
                                : "2") + (b
                                {|#1:?|} "3"
                                : "4");
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     string Method(bool a, bool b)
                                     {
                                         return (a
                                                     ? "1"
                                                     : "2") + (b
                                                                   ? "3"
                                                                   : "4");
                                     }
                                 }
                                 """;

        // The two conditionals sit side by side in one return statement, so both resolve to the identical fix
        // target: the enclosing return statement. The batch fixer discards the second, overlapping action, and
        // the surviving single fix already re-anchors both conditionals' ? and : tokens in one pass
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}