using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3005UseReadableConditionsCodeFixProvider"/> on comparisons whose two operands both span lines: the fix is withheld for them, and offered where only one operand spans lines
/// </summary>
[TestClass]
public class RH3005UseReadableConditionsMultiLineOperandsTests : BatchCodeFixTestsBase<RH3005UseReadableConditionsAnalyzer, RH3005UseReadableConditionsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the fix is withheld, and the diagnostics are still reported, for two operands that both span lines and are written as formatting lays them out, and for a left operand that spans lines inside its verbatim string in front of a right operand that spans lines, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task SpecExampleTwoOperandsThatSpanLinesAreReportedWithoutACodeFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    string Text(int a, int b)
                                    {
                                        return "";
                                    }

                                    void M(int x)
                                    {
                                        var b1 = (Max
                                                  + Two) {|RH3005:<|} Get(x,
                                                               _a);
                                        var b2 = @"a
                                b" {|RH3005:==|} Text(x,
                                           _a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered, and moves the later line of the right operand with its first token, where the line break stands between the left operand and the operator, so only the right operand spans lines, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task SpecExampleALineBreakBetweenTheLeftOperandAndTheOperatorKeepsTheFixOffered(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b3 = (Max + Two)
                                                 {|RH3005:<|} Get(x,
                                                       _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;

                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b3 = Get(x,
                                                      _a) > (Max + Two);
                                     }
                                 }
                                 """;

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedCode, endOfLine));

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when both operands span lines and a later line of the right operand is laid out from a token that a join inside it moves, so the column at which the right operand ends is decided by the formatter, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenTheRightOperandEndsOnALineAJoinInsideItMoves(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = (Max
                                         + Two) {|RH3005:<|} Get(x,
                                          _a
                                                                        );
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines through a line break behind a cast that formatting joins and the right operand spans lines, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenALeftOperandWithACastJoinStandsInFrontOfARightOperandThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = (long)
                                                                  (Max
                                  + Two) {|RH3005:<|} Get( x,
                                                _a );
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines through a line break behind a prefix operator that formatting joins and the right operand spans lines, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenALeftOperandWithAPrefixOperatorJoinStandsInFrontOfARightOperandThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = -
                                                                  (Max
                                  + Two) {|RH3005:<|} Get( x,
                                                _a );
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines through a line break behind its opening parenthesis that formatting joins and the right operand spans lines, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenALeftOperandWithALineBreakBehindItsOpeningParenthesisStandsInFrontOfARightOperandThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = (
                                                                  Max
                                          + Two) {|RH3005:<|} Get( x,
                                                        _a );
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines and the right operand spans lines through a line break behind the conditional access of a chain, which formatting removes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenALeftOperandThatSpansLinesStandsInFrontOfAChainWithALineBreakBehindItsConditionalAccess(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    void M(List<string> list)
                                    {
                                        var b = (Max
                                                 + Two) {|RH3005:<|} list.FirstOrDefault()?.
                                                              ToString().Length;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines and the right operand spans lines only inside its verbatim string, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenTheRightOperandSpansLinesOnlyInsideAVerbatimString(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    void M()
                                    {
                                        var b = (Max
                                                     + Two) {|RH3005:<|} Len(@"a
                                b");
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines and the right operand spans lines as written, although formatting would join it onto one line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenTheRightOperandSpansLinesAsWrittenThoughAJoinWouldPutItOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = (Max
                                                 + Two) {|RH3005:<|} Get(
                                                              x, _a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines in front of a right operand with a lambda block body that spans lines, also where the later line of the left operand, moved with its first token behind the right operand, would start in the column the line of the comparison is indented to, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenALeftOperandThatSpansLinesStandsInFrontOfALambdaBlockBodyThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x)
                                    {
                                        var b = (Max
                                           + Two) {|RH3005:<|} Run(() =>
                                            {
                                                return x;
                                            });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when the left operand spans lines in front of a right operand with a lambda block body that spans lines and the later line of the left operand, moved with its first token behind the right operand, would start left of column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsWithheldWhenALeftOperandWhoseLaterLineWouldStartLeftOfColumnZeroStandsInFrontOfALambdaBlockBodyThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x)
                                    {
                                        var b = (Max
                                  + Two) {|RH3005:<|} Run(() =>
                                   {
                                       return x;
                                   });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is offered, and moves the later line of the left operand with its first token, where the left operand spans lines and a line break stands between the operator and the right operand on one line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsOfferedWhenALineBreakStandsBetweenTheOperatorAndARightOperandOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = (Max
                                                 + Two) {|RH3005:<|}
                                            Get(x, _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;

                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b = Get(x, _a) > (Max
                                                               + Two);
                                     }
                                 }
                                 """;

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedCode, endOfLine));

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is offered, and moves the later line of the left operand with its first token, where the left operand spans lines and a line break stands behind the last token of the right operand on one line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixIsOfferedWhenALineBreakStandsBehindTheLastTokenOfARightOperandOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = (Max
                                                 + Two) {|RH3005:<|} Get(x, _a)
                                                          && x > 0;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b = Get(x, _a) > (Max
                                                               + Two)
                                                           && x > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies Fix All corrects the comparison whose left operand is on one line and leaves the comparison whose two operands span lines, with its diagnostic, as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-011")]
    public async Task FixAllLeavesAComparisonWithTwoOperandsThatSpanLinesAndFixesTheOther(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b1 = (Max
                                                  + Two) {|RH3005:<|} Get(x,
                                                               _a);
                                        var b3 = (Max + Two)
                                                 {|RH3005:<|} Get(x,
                                                       _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b1 = (Max
                                                   + Two) {|RH3005:<|} Get(x,
                                                                _a);
                                         var b3 = Get(x,
                                                      _a) > (Max + Two);
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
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