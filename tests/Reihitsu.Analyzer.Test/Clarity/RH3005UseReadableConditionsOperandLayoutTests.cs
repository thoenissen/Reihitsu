using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3005UseReadableConditionsCodeFixProvider"/> on the layout of the swapped operands: each operand keeps its own code, and the later lines of an operand that spans lines move with its first token
/// </summary>
[TestClass]
public class RH3005UseReadableConditionsOperandLayoutTests : BatchCodeFixTestsBase<RH3005UseReadableConditionsAnalyzer, RH3005UseReadableConditionsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the fix moves the later line of a right operand whose arguments are aligned with the operand's first token, so the argument stays under the first argument, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixOfARightOperandWithAlignedArgumentsMovesItsLaterLineWithIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|} Get(x,
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b7 = Get(x,
                                                      _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the operand layout: an operand on one line keeps its spacing and its block body, and a right and a left operand that span lines move their later lines with their first token, in one Fix All application, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixAllOfTheOperandLayoutExampleKeepsEachOperandsCodeAndMovesItsLaterLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x)
                                    {
                                        var b1 = 0 {|RH3005:<|} Get( x,_a );
                                        var b2 = 0 {|RH3005:<|} Run(() => { return 1; });
                                        var b3 = 1 {|RH3005:<|} Get(x,
                                                         _a);
                                        var b4 = (Max
                                                  + Two) {|RH3005:<|} x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     int Run(Func<int> f)
                                     {
                                         return f();
                                     }

                                     void M(int x)
                                     {
                                         var b1 = Get( x,_a ) > 0;
                                         var b2 = Run(() => { return 1; }) > 0;
                                         var b3 = Get(x,
                                                      _a) > 1;
                                         var b4 = x > (Max
                                                       + Two);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the spacing between the tokens of a right operand on one line as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsTheSpacingInsideARightOperandOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b1 = 0 {|RH3005:<|} Get( x,_a );
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b1 = Get( x,_a ) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps a lambda whose block body is written on one line inside the right operand as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsALambdaBlockBodyOnOneLineInsideARightOperand(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x)
                                    {
                                        var b2 = 0 {|RH3005:<|} Run(() => { return 1; });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int Run(Func<int> f)
                                     {
                                         return f();
                                     }

                                     void M(int x)
                                     {
                                         var b2 = Run(() => { return 1; }) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix joins the line break behind the opening parenthesis of an argument list inside the right operand, as formatting does, and keeps the next argument under the joined one, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixJoinsTheLineBreakBehindTheOpeningParenthesisInsideARightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b5 = 0 {|RH3005:<|} Get(
                                                         x,
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b5 = Get(x,
                                                      _a) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the later line of a left operand that spans lines to the right with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesALeftOperandThatSpansLinesToTheRightWithItsLaterLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;

                                    void M(int x)
                                    {
                                        var b4 = (Max
                                                  + Two) {|RH3005:<|} x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;

                                     void M(int x)
                                     {
                                         var b4 = x > (Max
                                                       + Two);
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: an operand that the formatter does not let keep its code is laid out as formatting the document lays it out, in one Fix All application, while the other operand keeps its code, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task SpecExampleAnOperandTheFormatterDoesNotLetKeepItsCodeIsLaidOutAsFormattingLaysItOut(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, List<string> list)
                                    {
                                        var b1 = 0 {|RH3005:<|} Get(
                                                                         x,
                                                         _a);
                                        var b2 = 0 {|RH3005:<|} list.FirstOrDefault()?.
                                                               ToString().Length;
                                        var b3 = (long)
                                                                   (Max
                                   + Two) {|RH3005:<|} Get(x,  _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, List<string> list)
                                     {
                                         var b1 = Get(x,
                                                      _a) > 0;
                                         var b2 = list.FirstOrDefault()?.ToString().Length > 0;
                                         var b3 = Get(x,  _a) > (long)(Max
                                                                       + Two);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix lays out a right operand as formatting the document lays it out where a join moves the token a later line of it is laid out from so that line would start left of the statement, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixLaysOutARightOperandAsFormattingWhereAJoinMovesALaterLineLeftOfTheStatement(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, List<string> list)
                                    {
                                        var b1 = 0 {|RH3005:<|} Get(
                                                                         x,
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, List<string> list)
                                     {
                                         var b1 = Get(x,
                                                      _a) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix lays out a right operand as formatting the document lays it out where formatting removes the line break behind the conditional access of a chain, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixLaysOutARightOperandAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, List<string> list)
                                    {
                                        var b2 = 0 {|RH3005:<|} list.FirstOrDefault()?.
                                                               ToString().Length;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, List<string> list)
                                     {
                                         var b2 = list.FirstOrDefault()?.ToString().Length > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the spacing of a left operand on one line as written where a join moves a later line of the right operand left of the statement and the right operand is laid out as formatting lays it out, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereAJoinMovesALaterLine(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, List<string> list)
                                    {
                                        var b1 = (Max  +Two) {|RH3005:<|} Get(
                                                                             x,
                                                             _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, List<string> list)
                                     {
                                         var b1 = Get(x,
                                                      _a) > (Max  +Two);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the spacing of a left operand on one line as written where formatting removes the line break behind the conditional access of the right operand and the right operand is laid out as formatting lays it out, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, List<string> list)
                                    {
                                        var b2 = (Max  +Two) {|RH3005:<|} list.FirstOrDefault()?.
                                                               ToString().Length;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, List<string> list)
                                     {
                                         var b2 = list.FirstOrDefault()?.ToString().Length > (Max  +Two);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix lays out a left operand as formatting the document lays it out where a cast join moves the token its later line is laid out from, and keeps the code of the right operand on one line as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixLaysOutALeftOperandAsFormattingWhereACastJoinMovesItsLaterLineAndKeepsTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    const int Max = 10;
                                    const int Two = 2;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, List<string> list)
                                    {
                                        var b3 = (long)
                                                                   (Max
                                   + Two) {|RH3005:<|} Get(x,  _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     const int Max = 10;
                                     const int Two = 2;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, List<string> list)
                                     {
                                         var b3 = Get(x,  _a) > (long)(Max
                                                                       + Two);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the next link of a method chain in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheLaterLineOfAMethodChainInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    int[] _list;

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} _list.Where(i => i == x)
                                                         .Count();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     int[] _list;

                                     void M(int x)
                                     {
                                         var b = _list.Where(i => i == x)
                                                      .Count() > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the braces and statements of a lambda block body in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheBlockBodyOfALambdaInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} Run(() =>
                                                        {
                                                            return x;
                                                        });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int Run(Func<int> f)
                                     {
                                         return f();
                                     }

                                     void M(int x)
                                     {
                                         var b = Run(() =>
                                                     {
                                                         return x;
                                                     }) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the initializer of an array creation in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheInitializerOfAnArrayCreationInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} new[]
                                                    {
                                                        x,
                                                        2
                                                    }.Length;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var b = new[]
                                                 {
                                                     x,
                                                     2
                                                 }.Length > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the operator line that continues a binary right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheContinuationOfABinaryRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var b = 0 {|RH3005:<|} x
                                                    + y;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x, int y)
                                     {
                                         var b = x
                                                 + y > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the branches of a parenthesized conditional expression in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheBranchesOfAParenthesizedConditionalInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, bool c)
                                    {
                                        var b = 0 {|RH3005:<|} (c
                                                         ? x
                                                         : 2);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x, bool c)
                                     {
                                         var b = (c
                                                      ? x
                                                      : 2) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the braces and arms of a switch expression in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheArmsOfASwitchExpressionInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} x switch
                                                    {
                                                        1 => 2,
                                                        _ => 3
                                                    };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var b = x switch
                                                 {
                                                     1 => 2,
                                                     _ => 3
                                                 } > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the column of a later line inside a verbatim string in the right operand and moves the argument behind the string with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsTheColumnOfAVerbatimStringLineAndMovesTheNextArgumentInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    int Len2(string s, int i)
                                    {
                                        return s.Length + i;
                                    }

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} Len2(@"first
                                  second",
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Len(string s)
                                     {
                                         return s.Length;
                                     }

                                     int Len2(string s, int i)
                                     {
                                         return s.Length + i;
                                     }

                                     void M(int x)
                                     {
                                         var b = Len2(@"first
                                   second",
                                                      _a) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the content and the closing quotes of a raw string in the right operand with its opening quotes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesEveryLineOfARawStringInTheRightOperandWithItsOpeningQuotes(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    int _a;

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    int Len2(string s, int i)
                                    {
                                        return s.Length + i;
                                    }

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} Len("""
                                                        abc
                                                        """);
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     int _a;

                                     int Len(string s)
                                     {
                                         return s.Length;
                                     }

                                     int Len2(string s, int i)
                                     {
                                         return s.Length + i;
                                     }

                                     void M(int x)
                                     {
                                         var b = Len("""
                                                     abc
                                                     """) > 0;
                                     }
                                 }
                                 """";

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the column of a later line inside a verbatim interpolated string in the right operand and moves the argument behind the string with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsTheColumnOfAVerbatimInterpolatedStringLineAndMovesTheNextArgumentInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    int Len2(string s, int i)
                                    {
                                        return s.Length + i;
                                    }

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} Len2($@"a{x}
                                b",
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Len(string s)
                                     {
                                         return s.Length;
                                     }

                                     int Len2(string s, int i)
                                     {
                                         return s.Length + i;
                                     }

                                     void M(int x)
                                     {
                                         var b = Len2($@"a{x}
                                 b",
                                                      _a) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the content, the hole, and the closing lines of an interpolated raw string in the right operand with its opening quotes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesEveryLineOfAnInterpolatedRawStringWithAHoleThatSpansLinesInTheRightOperand(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    int _a;

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    int Len2(string s, int i)
                                    {
                                        return s.Length + i;
                                    }

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} Len($"""
                                                         a {x
                                                            + 1}
                                                         """);
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     int _a;

                                     int Len(string s)
                                     {
                                         return s.Length;
                                     }

                                     int Len2(string s, int i)
                                     {
                                         return s.Length + i;
                                     }

                                     void M(int x)
                                     {
                                         var b = Len($"""
                                                      a {x
                                                         + 1}
                                                      """) > 0;
                                     }
                                 }
                                 """";

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the elements and the closing bracket of a collection expression in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheElementsOfACollectionExpressionInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int Count(int[] a)
                                    {
                                        return a.Length;
                                    }

                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} Count([
                                                              x,
                                                              2
                                                          ]);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int Count(int[] a)
                                     {
                                         return a.Length;
                                     }

                                     void M(int x)
                                     {
                                         var b = Count([
                                                           x,
                                                           2
                                                       ]) > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the initializer of an object creation in the right operand with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheInitializerOfAnObjectCreationInTheRightOperand(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int X;
                                }

                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 0 {|RH3005:<|} new P
                                                    {
                                                        X = x
                                                    }.X;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class P
                                 {
                                     public int X;
                                 }

                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var b = new P
                                                 {
                                                     X = x
                                                 }.X > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the content and the closing quotes of a raw string left operand to the right with its opening quotes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesEveryLineOfARawStringLeftOperandWithItsOpeningQuotes(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    void M(string s)
                                    {
                                        var b = """
                                                abc
                                                """ {|RH3005:==|} s;
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     void M(string s)
                                     {
                                         var b = s == """
                                                      abc
                                                      """;
                                     }
                                 }
                                 """";

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the column of a later line inside a verbatim string left operand, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixKeepsTheColumnOfAVerbatimStringLineOfTheLeftOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(string s)
                                    {
                                        var b = @"first
                                  second" {|RH3005:==|} s;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(string s)
                                     {
                                         var b = s == @"first
                                   second";
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix writes the mirrored operator without the line break that stood behind the operator, and moves the later line of the right operand with its first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixRemovesALineBreakBehindTheOperatorAndMovesTheRightOperandsLaterLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|}
                                                 Get(x,
                                                     _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b7 = Get(x,
                                                      _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix writes the mirrored operator without the line break that stood in front of the operator, and moves the later line of the right operand with its first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixRemovesALineBreakInFrontOfTheOperatorAndMovesTheRightOperandsLaterLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1
                                                 {|RH3005:<|} Get(x,
                                                       _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b7 = Get(x,
                                                      _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix writes two operands on one line, separated by a line break in front of the operator, on one line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixWritesOperandsOnOneLineSeparatedByALineBreakInFrontOfTheOperatorOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 1
                                                {|RH3005:<|} x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var b = x > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix of a comparison behind a logical operator that starts a later line of an if condition moves the later line of the right operand with its first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixOfAComparisonBehindALogicalOperatorOnALaterLineMovesTheRightOperandsLaterLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x, bool c)
                                    {
                                        if (c
                                            && 1 {|RH3005:<|} Get(x,
                                                       _a))
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x, bool c)
                                     {
                                         if (c
                                             && Get(x,
                                                    _a) > 1)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix of a comparison in a return statement with a constant field on the left moves the later line of the right operand with its first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixOfAComparisonInAReturnStatementMovesTheRightOperandsLaterLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    bool M(int x)
                                    {
                                        return Max {|RH3005:<|} Get(x,
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     bool M(int x)
                                     {
                                         return Get(x,
                                                    _a) > Max;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves the later line of a right operand that starts on the line behind the operator, left of the comparison's first token, to the right with the operand's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesTheLaterLineOfARightOperandWrittenLeftOfTheComparisonToTheRight(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|}
                                            Get(x,
                                                _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b7 = Get(x,
                                                      _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies one Fix All application moves the later lines of the right operands of two comparisons whose operators differ in length, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllMovesTheLaterLinesOfRightOperandsBehindOperatorsOfDifferentLengths(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b1 = 1 {|RH3005:<|} Get(x,
                                                         _a);
                                        var b2 = 2 {|RH3005:==|} Get(x,
                                                          _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b1 = Get(x,
                                                      _a) > 1;
                                         var b2 = Get(x,
                                                      _a) == 2;
                                     }
                                 }
                                 """;

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedCode, endOfLine));

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies one Fix All application swaps a comparison that spans lines nested in the right operand of another one, and moves the later lines of both operands, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixAllSwapsAComparisonThatSpansLinesNestedInTheRightOperandOfAnother(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    bool Check(bool a, int b)
                                    {
                                        return a;
                                    }

                                    int Num(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b = true {|RH3005:==|} Check(1 {|RH3005:==|} Num(x,
                                                                       _a),
                                                              _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     bool Check(bool a, int b)
                                     {
                                         return a;
                                     }

                                     int Num(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var b = Check(Num(x,
                                                           _a) == 1,
                                                       _a) == true;
                                     }
                                 }
                                 """;

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedCode, endOfLine));

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix of a comparison on a line indented with a tab lays out the later line of the right operand from the column of its first token, with the tab counted as one column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixLaysOutTheRightOperandFromItsFirstTokenBehindATabInFrontOfTheStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                →    var b7 = 1 {|RH3005:<|} Get(x,
                                                      _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                 →    var b7 = Get(x,
                                                   _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the fix is not offered when a tab stands in front of a later line of an operand that spans lines, and the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-013")]
    public async Task FixIsWithheldForATabInFrontOfALaterLineOfAnOperand()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|} Get(x,
                                →→→→→→→→→→→→→→→→→→→→→→→→→_a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(testCode));
    }

    /// <summary>
    /// Verifies a tab between two tokens of an operand that spans lines does not withhold the fix and stays as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsATabBetweenTwoTokensOfAnOperandThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b, int c)
                                    {
                                        return a + b + c;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|} Get(x,→_a,
                                                         _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b, int c)
                                     {
                                         return a + b + c;
                                     }

                                     void M(int x)
                                     {
                                         var b7 = Get(x,→_a,
                                                      _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies a comment at the end of a line inside an operand that spans lines withholds the fix, and the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    public async Task CommentInsideAnOperandThatSpansLinesWithholdsTheCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|} Get(x, // c
                                                         _a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a directive inside an operand that spans lines withholds the fix, and the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    public async Task DirectiveInsideAnOperandThatSpansLinesWithholdsTheCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 {|RH3005:<|} Get(x,
                                #pragma warning disable CS0168
                                                         _a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the fix of a comparison on one line is offered, and not once a syntax error is added to the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task FixOfAComparisonOnOneLineIsNotOfferedInAFileWithASyntaxError()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 0 < x;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(testCode);
    }

    /// <summary>
    /// Verifies the fix of a comparison whose right operand spans lines is offered, and not once a syntax error is added to the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task FixOfAComparisonWhoseOperandSpansLinesIsNotOfferedInAFileWithASyntaxError()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var b7 = 1 < Get(x,
                                                         _a);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(testCode);
    }

    /// <summary>
    /// Verifies the fix keeps the spacing of the code in front of the comparison as written, and lays out the later line of the right operand from the column the comparison starts in, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheSpacingOfTheCodeInFrontOfAComparisonWhoseOperandSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    int Get(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M(int x)
                                    {
                                        var  b7 = 1 {|RH3005:<|} Get(x,
                                                          _a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int Get(int a, int b)
                                     {
                                         return a + b;
                                     }

                                     void M(int x)
                                     {
                                         var  b7 = Get(x,
                                                       _a) > 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix moves a line that starts in a hole of an interpolated string that is not raw, nested in a hole of a raw string in the right operand, with the raw string, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    public async Task FixMovesALineInANonRawInterpolationHoleNestedInARawStringOfTheRightOperandWithTheRawString(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    string F(string s)
                                    {
                                        return s;
                                    }

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int y)
                                    {
                                        var b = 0 {|RH3005:<|} Len($"""
                                                         a{F($"x{
                                                           y}z")}b
                                                         """);
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     string F(string s)
                                     {
                                         return s;
                                     }

                                     int Len(string s)
                                     {
                                         return s.Length;
                                     }

                                     void M(int y)
                                     {
                                         var b = Len($"""
                                                      a{F($"x{
                                                        y}z")}b
                                                      """) > 0;
                                     }
                                 }
                                 """";

        await VerifyCodeFixLaysOutAsFormatter(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts that formatting the expected fixed source, with every line break written as <paramref name="endOfLine"/>,
    /// changes nothing in it, and verifies that the code fix produces exactly that source under that line ending
    /// </summary>
    /// <param name="source">The source text with markup for the expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup and without a final line break</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixLaysOutAsFormatter(string source, string fixedSource, string endOfLine)
    {
        AssertFormattingChangesNothing(ConvertEndOfLine(fixedSource, endOfLine));

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Methods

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