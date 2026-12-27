using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyFormatterTests : FormatterTestsBase<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter aligns a misaligned multi-line conditional expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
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
        const string fixedData = """
                                 internal class Example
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

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId,
                                                 6,
                                                 1,
                                                 6,
                                                 2,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that a conditional operator behind a comment that starts its line in the operator column is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyOperatorBehindLeadingCommentInOperatorColumnIsNotReported()
    {
        const string testData = """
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

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that a conditional on one line whose branch is a conditional is not reported, that the formatter spreads it
    /// one branch per line nonetheless, and that its output is not reported either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("FMT-BREAK-018")]
    public async Task VerifyFormatterSpreadsUnreportedOneLineConditionalWithANestedConditional()
    {
        const string input = """
                             class C
                             {
                                 int M(bool a, bool b)
                                 {
                                     var w = a ? 1 : b ? 2 : 3;
                                     var v = a ? b ? 1 : 2 : 3;

                                     return w + v;
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var w = a
                                                     ? 1
                                                     : b
                                                         ? 2
                                                         : 3;
                                         var v = a
                                                     ? b
                                                         ? 1
                                                         : 2
                                                     : 3;

                                         return w + v;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter joins every operator that stands on a line without its branch with that branch, and that each conditional is reported on its first such operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-008")]
    [Requirement("FMT-BREAK-018")]
    public async Task VerifyFormatterJoinsLoneOperatorsWithTheirBranches()
    {
        const string input = """
                             class C
                             {
                                 int M(bool a)
                                 {
                                     var x = a
                                                 {|RH5308:?|}
                                                 1
                                                 :

                                                 2;
                                     var y = a
                                                 ? 1
                                                 {|RH5308::|}
                                                 2;

                                     return x;
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a)
                                     {
                                         var x = a
                                                     ? 1
                                                     : 2;
                                         var y = a
                                                     ? 1
                                                     : 2;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that an operator whose branch starts on its line and spans several lines is not reported and stays as the formatter writes it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-008")]
    public async Task VerifyBranchThatSpansLinesBehindItsOperatorIsNotReported()
    {
        const string testData = """"
                                class C
                                {
                                    int M(bool a, bool b, int n)
                                    {
                                        var x = a
                                                    ? N(1,
                                                        2)
                                                    : N(3,
                                                        4);
                                        var y = a
                                                    ? (b
                                                           ? 1
                                                           : 2)
                                                    : 3;
                                        var z = a
                                                    ? n switch
                                                      {
                                                          1 => 2,
                                                          _ => 3,
                                                      }
                                                    : 4;
                                        int[] w = a
                                                      ? [
                                                            1,
                                                            2
                                                        ]
                                                      : [];
                                        var v = a
                                                    ? new C
                                                      {
                                                          P = 1,
                                                      }
                                                    : null;
                                        var u = a
                                                    ? """
                                                      text
                                                      """
                                                    : "";

                                        return x;
                                    }

                                    int P { get; set; }

                                    int N(int d, int e)
                                    {
                                        return d;
                                    }
                                }
                                """";

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter spreads every branch that is a conditional in parentheses, so that no reported one is left, and spreads one on one line that is not reported as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-003")]
    [Requirement("FMT-BREAK-018")]
    public async Task VerifyFormatterSpreadsConditionalsInParenthesesInABranch()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? (b {|RH5308:?|} 1 : 2)
                                                 : ((c ? 3 : 4));
                                     var y = a
                                                 ? b
                                                     ? (c {|RH5308:?|} 1 : 2)
                                                     : 3
                                                 : (b
                                                        ? c
                                                            ? 1
                                                            : 2
                                                        : 3);
                                     var z = a ? (b ? 1 : 2) : 3;
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, bool c)
                                     {
                                         var x = a
                                                     ? (b
                                                            ? 1
                                                            : 2)
                                                     : ((c
                                                             ? 3
                                                             : 4));
                                         var y = a
                                                     ? b
                                                         ? (c
                                                                ? 1
                                                                : 2)
                                                         : 3
                                                     : (b
                                                            ? c
                                                                ? 1
                                                                : 2
                                                            : 3);
                                         var z = a
                                                     ? (b
                                                            ? 1
                                                            : 2)
                                                     : 3;
                                     }

                                     int N(int i)
                                     {
                                         return i;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the layout the formatter gives a conditional in parentheses in a branch is not reported, also with comments and directives in the gaps of the parentheses, and neither is one that is only a piece of a branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormattedConditionalsInParenthesesInABranchAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, bool c)
                                    {
                                        var x = a
                                                    ? (b ? 1 : 2) + 1
                                                    : N(b ? 1 : 2);
                                        var y = a
                                                    ? ( // n
                                                        b
                                                            ? 1
                                                            : 2)
                                                    : (/* n */ b
                                                                   ? 1
                                                                   : 2);
                                        var z = a
                                                    ? (b // n
                                                           ? 1

                                                           // n
                                                           : 2 /* n */)
                                                    : (
                                #pragma warning disable CS0168
                                                        b
                                                            ? 1
                                                            : 2);
                                        var w = (a
                                                     ? (b
                                                            ? 1
                                                            : 2)
                                                     : 3,
                                                 1);
                                        var v = $"{(a
                                                        ? (b
                                                               ? 1
                                                               : 2)
                                                        : 3)}";
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    #endregion // Tests
}