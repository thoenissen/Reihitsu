using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3005UseReadableConditionsCodeFixProvider"/> on operands that cannot keep their lines: the fix is withheld when a later line of an operand that moves with it would start left of the indentation of the line the comparison starts on, and offered on the other side of that boundary
/// </summary>
[TestClass]
public class RH3005UseReadableConditionsUnkeptOperandTests : BatchCodeFixTestsBase<RH3005UseReadableConditionsAnalyzer, RH3005UseReadableConditionsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the fix is withheld, and the diagnostics are still reported, for a right operand whose later line would start left of column 0, one whose content line of a raw string that holds only whitespace would start left of column 0, and one whose later line would start one column left of the line the comparison starts on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task SpecExampleOperandsThatCannotKeepTheirLinesAreReportedWithoutACodeFix(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int x)
                                    {
                                        var b1 = 1000000 {|RH3005:<|} Run(() =>
                                         {
                                             return x;
                                         });
                                        var b2 = 0 {|RH3005:<|} Len("""
                                                         a
                                ··
                                                         """);
                                        var b3 = 1000000 {|RH3005:<|} Run(() =>
                                                 {
                                                     return x;
                                                 });
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered, in one Fix All application, for a right operand whose later line moves exactly to the column the line of the comparison is indented to, and for one with a line that keeps its column left of that indentation, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task SpecExampleOperandsThatKeepTheirLinesAtOrRightOfTheIndentationAreFixed(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    int Len(string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int x)
                                    {
                                        var b4 = 1000000 {|RH3005:<|} Run(() =>
                                                  {
                                                      return x;
                                                  });
                                        var b5 = 0 {|RH3005:<|} Len(@"a
                                  b");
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

                                     int Len(string s)
                                     {
                                         return s.Length;
                                     }

                                     void M(int x)
                                     {
                                         var b4 = Run(() =>
                                         {
                                             return x;
                                         }) > 1000000;
                                         var b5 = Len(@"a
                                   b") > 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when moving the right operand with its first token would put a later line of it one column left of column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartLeftOfColumnZero(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
                                         {
                                             return x;
                                         });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when moving the right operand with its first token would put a later line of it in column 0, left of the line the comparison starts on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartInColumnZero(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
                                          {
                                              return x;
                                          });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when moving the right operand with its first token would put a later line of it right of column 0 but left of the line the comparison starts on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartLeftOfTheStatement(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
                                                {
                                                    return x;
                                                });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when moving the right operand with its first token would put a later line of it one column left of the column the line of the comparison is indented to, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartOneColumnLeftOfTheStatement(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
                                                 {
                                                     return x;
                                                 });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix keeps the code of a right operand and moves its later lines with its first token when its leftmost later line moves exactly to the column the line of the comparison is indented to, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheStatement(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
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
                                         }) > 1000000;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when a later line of the left operand, moved with its opening parenthesis behind the kept right operand, would start one column left of column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperandWouldStartLeftOfColumnZero(string endOfLine)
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
    /// Verifies the fix is withheld, and the diagnostic still reported, when a later line of the left operand, moved with its opening parenthesis behind the kept right operand, would start in column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperandWouldStartInColumnZero(string endOfLine)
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
    /// Verifies the fix is withheld, and the diagnostic still reported, when a later line of the left operand, moved with its opening parenthesis behind the kept right operand, would start one column left of the column the line of the comparison is indented to, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperandWouldStartOneColumnLeftOfTheStatement(string endOfLine)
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
    /// Verifies the fix keeps the code of a left operand and moves its later line with its opening parenthesis behind the kept right operand when that line moves exactly to the column the line of the comparison is indented to, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfALeftOperandWhoseLaterLineMovesBehindTheKeptRightOperandToTheColumnOfTheStatement(string endOfLine)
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

        const string fixedCode = """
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
                                         var b = Run(() =>
                                         {
                                             return x;
                                         }) > (Max
                                         + Two);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when a content line of a raw string in the right operand that holds only whitespace would start left of column 0 once the operand moves with its first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenAWhitespaceOnlyRawStringLineOfTheRightOperandWouldStartLeftOfColumnZero(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    int Len3(int a, int b, string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int x, int y)
                                    {
                                        var b = 0 {|RH3005:<|} Len3(x,y+1, """
                                                                a
                                ··
                                                                b
                                                                """);
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when a content line of a raw string in the right operand that holds only whitespace would start right of column 0 but left of the line the comparison starts on once the operand moves with its first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenAWhitespaceOnlyRawStringLineOfTheRightOperandWouldStartLeftOfTheStatement(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    int Len3(int a, int b, string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int x, int y)
                                    {
                                        var b = 0 {|RH3005:<|} Len3(x,y+1, """
                                                                a
                                ··········
                                                                b
                                                                """);
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the fix keeps the code of a right operand whose raw string has a content line that holds only whitespace and moves exactly to the column the line of the comparison is indented to, and that the line keeps the whitespace in front of that column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfARightOperandWhoseWhitespaceOnlyRawStringLineMovesToTheColumnOfTheStatement(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    int Len3(int a, int b, string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int x, int y)
                                    {
                                        var b = 0 {|RH3005:<|} Len3(x,y+1, """
                                                                a
                                ············
                                                                b
                                                                """);
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     int Len3(int a, int b, string s)
                                     {
                                         return s.Length;
                                     }

                                     void M(int x, int y)
                                     {
                                         var b = Len3(x,y+1, """
                                                             a
                                 ········
                                                             b
                                                             """) > 0;
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies an empty content line of a raw string in the right operand does not withhold the fix, although column 0 lies left of the line the comparison starts on, and stays empty, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfARightOperandWithAnEmptyRawStringLine(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    int Len3(int a, int b, string s)
                                    {
                                        return s.Length;
                                    }

                                    void M(int x, int y)
                                    {
                                        var b = 0 {|RH3005:<|} Len3(x,y+1, """
                                                                a

                                                                b
                                                                """);
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     int Len3(int a, int b, string s)
                                     {
                                         return s.Length;
                                     }

                                     void M(int x, int y)
                                     {
                                         var b = Len3(x,y+1, """
                                                             a

                                                             b
                                                             """) > 0;
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a blank line in the right operand does not withhold the fix, although column 0 lies left of the line the comparison starts on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfARightOperandWithABlankLine(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
                                                  {
                                                      var y = x;

                                                      return y;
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
                                             var y = x;

                                             return y;
                                         }) > 1000000;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a line in the right operand that holds only whitespace, fewer columns than the operand moves, does not withhold the fix, because it is a blank line, and is written empty, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfARightOperandWithAWhitespaceOnlyLineAndWritesTheLineEmpty(string endOfLine)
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
                                        var b = 1000000 {|RH3005:<|} Run(() =>
                                                  {
                                                      var y = x;
                                ··
                                                      return y;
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
                                             var y = x;

                                             return y;
                                         }) > 1000000;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the fix is withheld, and the diagnostic still reported, when a later line of the right operand would start right of the statement but left of the indentation of the continuation line the comparison starts on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-010")]
    public async Task FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartLeftOfTheContinuationLineTheComparisonStartsOn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x, bool c)
                                    {
                                        if (c
                                            && 1000000 {|RH3005:<|} Run(() =>
                                                     {
                                                         return x;
                                                     }))
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the fix keeps the code of a right operand whose later line moves exactly to the indentation of the continuation line the comparison starts on, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3005-009")]
    [Requirement("RH3005-010")]
    public async Task FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheContinuationLineTheComparisonStartsOn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int Run(Func<int> f)
                                    {
                                        return f();
                                    }

                                    void M(int x, bool c)
                                    {
                                        if (c
                                            && 1000000 {|RH3005:<|} Run(() =>
                                                      {
                                                          return x;
                                                      }))
                                        {
                                        }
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

                                     void M(int x, bool c)
                                     {
                                         if (c
                                             && Run(() =>
                                             {
                                                 return x;
                                             }) > 1000000)
                                         {
                                         }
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