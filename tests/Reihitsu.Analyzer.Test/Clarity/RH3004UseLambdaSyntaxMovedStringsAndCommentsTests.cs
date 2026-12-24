using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3004UseLambdaSyntaxCodeFixProvider"/> on blocks it keeps as the lambda's block body that hold
/// a string literal or a delimited comment that spans lines: a line inside a raw string literal moves as the line of the
/// literal's opening quotes moves, and a later line of any other string or of a comment keeps its column
/// </summary>
[TestClass]
public class RH3004UseLambdaSyntaxMovedStringsAndCommentsTests : BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of a block that assigns a multi-line raw string literal to a local and goes on
    /// behind it: every line of the literal moves with the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-007")]
    public async Task SpecExampleRawStringLiteralAssignedToALocalMovesWithTheBlock(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> f = {|RH3004:delegate|} ()
                                        {
                                            var t = """
                                                    a
                                                    """;
                                            return t;
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<string> f = () =>
                                                          {
                                                              var t = """
                                                                      a
                                                                      """;
                                                              return t;
                                                          };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a raw string literal opened behind the end of a verbatim string, on that
    /// string's later line: the line keeps its column, so the raw string literal keeps its lines as written, while the line
    /// the verbatim string starts on moves eleven columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-007")]
    public async Task SpecExampleRawStringLiteralOpenedOnTheLaterLineOfAVerbatimStringKeepsItsLines(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void Run(string a, string b)
                                    {
                                    }

                                    void M()
                                    {
                                        Action f = {|RH3004:delegate|} ()
                                        {
                                            Run(@"a
                                ", """
                                   x
                                   """);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void Run(string a, string b)
                                     {
                                     }

                                     void M()
                                     {
                                         Action f = () =>
                                                    {
                                                        Run(@"a
                                 ", """
                                    x
                                    """);
                                                    };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a block whose first statement starts behind the end of a delimited comment
    /// that starts on a line of its own and spans lines: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task SpecExampleFirstStatementBehindTheEndOfACommentOnALineOfItsOwnWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void Foo()
                                    {
                                    }

                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            /* first
                                               second */ Foo();
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over several lines in front of the first statement that
    /// ends on a line of its own: the fix is offered, the comment's first line moves, and its later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task SpecExampleCommentThatEndsOnALineOfItsOwnInFrontOfTheFirstStatementKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void Foo()
                                    {
                                    }

                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            /* first
                                               second */
                                            Foo();
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void Foo()
                                     {
                                     }

                                     void M()
                                     {
                                         Action a = () =>
                                                    {
                                                        /* first
                                                second */
                                                        Foo();
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a block indented deeper than the statement column moves left by the shift, and the later line of a
    /// verbatim string in column 0, which keeps its column, does not count for the leftmost line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixMovesTheBlockLeftByTheShiftAndALaterLineOfAVerbatimStringInColumnZeroDoesNotCount(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                                                        Console.WriteLine(@"a
                                b");
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action b = () =>
                                                    {
                                                        Console.WriteLine(@"a
                                 b");
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the lines of a raw string literal that moves count for the leftmost line: where the shift to the left
    /// would put the literal's lines left of column 0, every moving line moves so the literal's lines stand in the
    /// statement column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixMovesTheBlockSoTheClosingQuotesOfARawStringLiteralStandInTheStatementColumnWhenTheShiftWouldCrossColumnZero(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                                                        Console.WriteLine("""
                                          a
                                          """);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action b = () =>
                                                    {
                                                                                      Console.WriteLine("""
                                                        a
                                                        """);
                                                    };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a content line of a raw string literal that holds only whitespace, fewer characters than the shift to
    /// the left removes, loses its whitespace and does not count for the leftmost line, so the block moves by the shift
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixWritesAWhitespaceOnlyContentLineOfARawStringLiteralThatIsShorterThanALeftShiftEmpty(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   void M()
                                                   {
                                                       Action b = {|RH3004:delegate|} ()
                                                       {
                                                                                       Console.WriteLine("""
                                                                                           a
                                               ·····
                                                                                           """);
                                                       };
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    void M()
                                                    {
                                                        Action b = () =>
                                                                   {
                                                                       Console.WriteLine("""
                                                                           a

                                                                           """);
                                                                   };
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the later line of a verbatim string opened by a first statement on the line of the opening brace keeps
    /// column 0 and does not count as a line left of the first statement, so the later statement keeps its indentation
    /// relative to the first one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixKeepsTheLaterLineOfAVerbatimStringOpenedOnASharedOpeningBraceLineOutOfTheLeftmostLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name) { var s = @"a
                                b";
                                                                                    Console.WriteLine(s + name);
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = @"a
                                 b";
                                                                Console.WriteLine(s + name);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of the later line of a verbatim string, which keeps its column, does not withhold the
    /// fix, and the line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixIsOfferedForATabInFrontOfTheLaterLineOfAVerbatimString(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers("""
                                               using System;

                                               class C
                                               {
                                                   void M()
                                                   {
                                                       Action b = {|RH3004:delegate|} ()
                                                       {
                                                           Console.WriteLine(@"a
                                               →b");
                                                       };
                                                   }
                                               }
                                               """);

        var fixedCode = ExpandWhitespaceMarkers("""
                                                using System;

                                                class C
                                                {
                                                    void M()
                                                    {
                                                        Action b = () =>
                                                                   {
                                                                       Console.WriteLine(@"a
                                                →b");
                                                                   };
                                                    }
                                                }
                                                """);

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of the later line of a delimited comment, which keeps its column, does not withhold the
    /// fix, and the line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixIsOfferedForATabInFrontOfTheLaterLineOfADelimitedComment(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers("""
                                               using System;

                                               class C
                                               {
                                                   void M()
                                                   {
                                                       Action b = {|RH3004:delegate|} ()
                                                       {
                                                           Console.WriteLine();
                                                           /* one
                                               →two */
                                                       };
                                                   }
                                               }
                                               """);

        var fixedCode = ExpandWhitespaceMarkers("""
                                                using System;

                                                class C
                                                {
                                                    void M()
                                                    {
                                                        Action b = () =>
                                                                   {
                                                                       Console.WriteLine();
                                                                       /* one
                                                →two */
                                                                   };
                                                    }
                                                }
                                                """);

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of the lines of a raw string literal opened on the later line of a verbatim string,
    /// which keep their columns with the line of the opening quotes, does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixIsOfferedForATabInFrontOfTheLinesOfARawStringLiteralThatKeepsItsLines(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   void Run(string a, string b)
                                                   {
                                                   }

                                                   void M()
                                                   {
                                                       Action f = {|RH3004:delegate|} ()
                                                       {
                                                           Run(@"a
                                               ", """
                                               →x
                                               →""");
                                                       };
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    void Run(string a, string b)
                                                    {
                                                    }

                                                    void M()
                                                    {
                                                        Action f = () =>
                                                                   {
                                                                       Run(@"a
                                                ", """
                                                →x
                                                →""");
                                                                   };
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: each line of a raw string literal indented with tabs gets the columns of the shift
    /// in front of its whitespace, so the literal moves with the block and keeps its value, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleARawStringLiteralIndentedWithTabsMovesWithTheBlock(string endOfLine)
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Action b = {|RH3004:delegate|} ()
                                      {
                                          var t = """
                              →→a
                              →→""";
                                          Console.WriteLine(t);
                                      };
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Action b = () =>
                                                      {
                                                          var t = """
                                              →→a
                                              →→""";
                                                          Console.WriteLine(t);
                                                      };
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab on a content line of a moving raw string literal that holds only whitespace does not withhold
    /// the fix, and that a shift to the right goes in front of the line's whitespace and keeps the tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixMovesAWhitespaceOnlyContentLineWithATabOfARawStringLiteralRightInFrontOfItsWhitespace(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   Func<int, string> F()
                                                   {
                                                       Func<int, string> f = {|RH3004:delegate|} (int x)
                                                       {
                                                       var t = """
                                                               a
                                               ················→
                                                               """;
                                                       return t;
                                                       };
                                                       return f;
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    Func<int, string> F()
                                                    {
                                                        Func<int, string> f = (int x) =>
                                                                              {
                                                                                  var t = """
                                                                                          a
                                                ··········································→
                                                                                          """;
                                                                                  return t;
                                                                              };
                                                        return f;
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab on a content line of a moving raw string literal that holds only whitespace does not withhold
    /// the fix, and that a shift to the left takes only whitespace in front of the tab and keeps the tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    public async Task FixMovesAWhitespaceOnlyContentLineWithATabOfARawStringLiteralLeftByTheWhitespaceInFrontOfTheTab(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   Func<int, string> F()
                                                   {
                                                       return {|RH3004:delegate|} (int x)
                                                                  {
                                                                      var t = """
                                                                              a
                                               ·································→
                                                                              """;
                                                                      return t;
                                                                  };
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    Func<int, string> F()
                                                    {
                                                        return (int x) =>
                                                               {
                                                                   var t = """
                                                                           a
                                                ·····························→
                                                                           """;
                                                                   return t;
                                                               };
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in column 0 that starts in a hole of a raw string literal follows the literal and moves
    /// with the block, unlike a comment line in column 0 outside a raw string literal
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("RH3004-006")]
    public async Task FixMovesAColumnZeroCommentLineInAHoleOfARawStringLiteralWithTheLiteral(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine($"""
                                                a {x
                                // c
                                                }
                                                """);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine($"""
                                                                 a {x
                                                 // c
                                                                 }
                                                                 """);
                                                         };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that holds only whitespace in a hole of a raw string literal that moves is a blank line of the
    /// code in the hole and is written empty
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixWritesAWhitespaceOnlyLineInAHoleOfARawStringLiteralThatMovesEmpty(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   void M()
                                                   {
                                                       Action<int> b = {|RH3004:delegate|} (int x)
                                                       {
                                                           Console.WriteLine($"""
                                                               a {x
                                               ····
                                                               }
                                                               """);
                                                       };
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    void M()
                                                    {
                                                        Action<int> b = (int x) =>
                                                                        {
                                                                            Console.WriteLine($"""
                                                                                a {x

                                                                                }
                                                                                """);
                                                                        };
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a raw string literal in a hole of a verbatim interpolated string, whose opening quotes stand on a line
    /// that moves, moves with the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-007")]
    public async Task FixMovesARawStringLiteralInAHoleOfAVerbatimInterpolatedStringWithItsOpeningLine(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> f = {|RH3004:delegate|} ()
                                        {
                                            var t = $@"a{"""
                                                         x
                                                         """}b";
                                            return t;
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<string> f = () =>
                                                          {
                                                              var t = $@"a{"""
                                                                           x
                                                                           """}b";
                                                              return t;
                                                          };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a raw string literal opened behind the end of a delimited comment that spans lines, on the comment's
    /// later line, keeps every line as written, while the comment's first line and the statements move
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-007")]
    public async Task FixKeepsTheLinesOfARawStringLiteralOpenedBehindTheEndOfACommentThatSpansLines(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine();
                                            /* one
                                               two */ Console.WriteLine("""
                                                                        x
                                                                        """);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action b = () =>
                                                    {
                                                        Console.WriteLine();
                                                        /* one
                                                two */ Console.WriteLine("""
                                                                         x
                                                                         """);
                                                    };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the change that offers the fix for strings and comments that span lines: a block holding an
    /// interpolated verbatim string and a delimited comment that span lines is fixed, the later lines of both keep their
    /// columns, and the other lines move with the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLinesOfAnInterpolatedVerbatimStringAndOfACommentBetweenTheStatements(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> c = {|RH3004:delegate|} (string name)
                                        {
                                            var s = $@"Hello
                                {name}";
                                            /* first
                                               second */
                                            Console.WriteLine(s);
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<string> c = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 {name}";
                                                                /* first
                                                second */
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the later line of a delimited documentation comment that spans lines in the block keeps its column,
    /// whether the comment is parsed as structured trivia or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH3004-006")]
    public async Task FixKeepsTheLaterLineOfADelimitedDocumentationCommentInItsColumn(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine(x);
                                            /** one
                                               two */
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine(x);
                                                             /** one
                                                two */
                                                         };
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add((solution,
                                                          projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                            ? solution.WithProjectParseOptions(projectId,
                                                                                                               parseOptions.WithDocumentationMode(documentationMode))
                                                                            : solution));
    }

    /// <summary>
    /// Verifies that one Fix All application rewrites an anonymous method that holds a raw string literal over several
    /// lines inside the block of another one: the literal's lines move with both blocks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH3004-007")]
    public async Task FixAllRewritesNestedAnonymousMethodsThatHoldARawStringLiteral(string endOfLine)
    {
        var scenario = GetFixAllScenario();
        var testCode = scenario.Source
                               .Replace("{|#0:", "{|RH3004:")
                               .Replace("{|#1:", "{|RH3004:");

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, scenario.FixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of an anonymous method whose block spans lines in a hole of a verbatim
    /// interpolated string, with the first statement behind the opening brace: the fix would keep the block, so it is
    /// withheld
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task SpecExampleBlockOverSeveralLinesInAHoleOfAVerbatimInterpolatedStringWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $@"x{Run({|RH3004:delegate|} () { var t = "y";
                                                return t; })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example of an anonymous method whose block spans lines, with statements on lines of their
    /// own, in a hole of an interpolated raw string literal: the fix would keep the block, so it is withheld
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task SpecExampleBlockOverSeveralLinesInAHoleOfAnInterpolatedRawStringWithholdsTheFix()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $"""
                                            x{Run({|RH3004:delegate|} ()
                                            {
                                                var t = "y";
                                                return t;
                                            })}z
                                            """;
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld for an anonymous method whose block spans lines, with statements on lines of their
    /// own, in a hole of an interpolated string written with <c>$"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task BlockOverSeveralLinesInAHoleOfAnInterpolatedStringWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $"x{Run({|RH3004:delegate|} ()
                                        {
                                            var t = "y";
                                            return t;
                                        })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld for an anonymous method whose block spans lines, with statements on lines of their
    /// own, in a hole of a verbatim interpolated string written with <c>$@"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task BlockOverSeveralLinesInAHoleOfADollarAtStringWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $@"x{Run({|RH3004:delegate|} ()
                                        {
                                            var t = "y";
                                            return t;
                                        })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld for an anonymous method whose block spans lines, with statements on lines of their
    /// own, in a hole of a verbatim interpolated string written with <c>@$"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task BlockOverSeveralLinesInAHoleOfAnAtDollarStringWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return @$"x{Run({|RH3004:delegate|} ()
                                        {
                                            var t = "y";
                                            return t;
                                        })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld, also when the code is compiled with C# 10, for an anonymous method whose block
    /// spans lines in a hole of a verbatim interpolated string, where RH3004-010 alone would offer it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    [Requirement("RH3004-010")]
    public async Task BlockOverSeveralLinesInAHoleOfAVerbatimInterpolatedStringWithholdsTheFixBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $@"x{Run({|RH3004:delegate|} ()
                                        {
                                            var t = "y";
                                            return t;
                                        })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, LanguageVersion.CSharp10);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode), LanguageVersion.CSharp10);
    }

    /// <summary>
    /// Verifies that the fix is withheld for an anonymous method whose block spans lines, passed to a call in the body of a
    /// lambda in a hole of an interpolated string: the interpolation holds the anonymous method at a deeper level
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task BlockOverSeveralLinesDeeperInAHoleOfAnInterpolatedStringWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $"x{Run(() => Run({|RH3004:delegate|} ()
                                        {
                                            var t = "y";
                                            return t;
                                        }))}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example of an anonymous method whose block spans lines in a hole of an interpolated
    /// string written with <c>$"</c>, with its braces already in the column in which the lambda would start, so that no
    /// line of the block would move: the fix is withheld there as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task SpecExampleBlockOverSeveralLinesInAHoleWithItsBracesInTheLambdaColumnWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $"x{Run({|RH3004:delegate|} ()
                                                       {
                                                           var t = "y";
                                                           return t;
                                                       })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld for an anonymous method whose block spans lines in a hole of a verbatim
    /// interpolated string written with <c>$@"</c>, with its braces already in the column in which the lambda would start,
    /// so that no line of the block would move
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task BlockOverSeveralLinesInAHoleOfADollarAtStringWithItsBracesInTheLambdaColumnWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $@"x{Run({|RH3004:delegate|} ()
                                                        {
                                                            var t = "y";
                                                            return t;
                                                        })}z";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld for an anonymous method whose block spans lines in a hole of an interpolated raw
    /// string literal, with its braces already in the column in which the lambda would start, so that no line of the block
    /// would move
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task BlockOverSeveralLinesInAHoleOfAnInterpolatedRawStringWithItsBracesInTheLambdaColumnWithholdsTheFix()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $"""
                                            x{Run({|RH3004:delegate|} ()
                                                  {
                                                      var t = "y";
                                                      return t;
                                                  })}z
                                            """;
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example of an anonymous method whose block spans lines in a hole of an interpolated
    /// string and only returns a value: the fix writes an expression body, which moves no line, so it is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-008")]
    public async Task SpecExampleReturnOnlyBlockOverSeveralLinesInAHoleOfAnInterpolatedStringIsFixedAsAnExpressionBody(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static string Run(Func<string> f) => f();

                                    string M()
                                    {
                                        return $"x{Run({|RH3004:delegate|} ()
                                        {
                                            return "y";
                                        })}z";
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static string Run(Func<string> f) => f();

                                     string M()
                                     {
                                         return $"x{Run(() => "y")}z";
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the first content line of an interpolated raw string literal in a block the fix keeps, holding only
    /// whitespace, more than the closing quotes' indentation, moves with the literal by the block's shift, so the literal
    /// keeps its value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixMovesAWhitespaceOnlyFirstContentLineOfAnInterpolatedRawStringLiteralWithTheLiteral(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   void M()
                                                   {
                                                       Func<int, string> f = {|RH3004:delegate|} (int n)
                                                       {
                                                           var t = $"""
                                               ··························
                                                                   {n}
                                                                   """;
                                                           return t;
                                                       };
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    void M()
                                                    {
                                                        Func<int, string> f = (int n) =>
                                                                              {
                                                                                  var t = $"""
                                                ················································
                                                                                          {n}
                                                                                          """;
                                                                                  return t;
                                                                              };
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """"
                                using System;

                                public class Test
                                {
                                    public void M()
                                    {
                                        Action a = {|#0:delegate|} ()
                                        {
                                            Action b = {|#1:delegate|} ()
                                            {
                                                Console.WriteLine("""
                                                    x
                                                    """);
                                            };
                                            b();
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 public class Test
                                 {
                                     public void M()
                                     {
                                         Action a = () =>
                                                    {
                                                        Action b = () =>
                                                                   {
                                                                       Console.WriteLine("""
                                                                           x
                                                                           """);
                                                                   };
                                                        b();
                                                    };
                                     }
                                 }
                                 """";

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3004UseLambdaSyntaxAnalyzer.DiagnosticId, MessageFormat, 2),
                                  config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}