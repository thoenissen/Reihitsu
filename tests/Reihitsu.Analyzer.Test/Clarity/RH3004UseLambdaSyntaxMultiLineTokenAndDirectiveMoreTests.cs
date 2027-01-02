using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3004UseLambdaSyntaxCodeFixProvider"/> on blocks that hold directives, or strings and comments that span lines, continued from <see cref="RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests"/>
/// </summary>
[TestClass]
public class RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveMoreTests : BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies a block holding a delimited comment over several lines behind the first statement, in a document whose
    /// line breaks are CRLF: only a comment behind whose <c>*/</c> the first statement starts withholds the fix, so the
    /// fix is offered, the comment's first line moves with the block, and its later line keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfADelimitedCommentBehindTheFirstStatementInItsColumnWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(1);
                                            /* first
                                               second */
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
                                                        Console.WriteLine(1);
                                                        /* first
                                                second */
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example of a block whose strings and comments each stand on one line: the fix is
    /// offered and moves the lines as the layout requirement states
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixRewritesABlockWhoseStringsAndCommentsEachStandOnOneLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            // Greets the user.
                                            Console.WriteLine("Hello " + name); /* done */
                                            Console.WriteLine($"{name}!");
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
                                                                // Greets the user.
                                                                Console.WriteLine("Hello " + name); /* done */
                                                                Console.WriteLine($"{name}!");
                                                            };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a block whose strings and comments each stand on one line in a document whose line breaks are CRLF: the
    /// fix is offered and keeps the line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixRewritesABlockWhoseStringsAndCommentsEachStandOnOneLineWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Action<string> b = delegate (string name)
                                                                 {
                                                                     // Greets the user.
                                                                     Console.WriteLine("Hello " + name); /* done */
                                                                     Console.WriteLine($"{name}!");
                                                                 };
                                                             }
                                                         }
                                                         """);

        var expectedCode = NormalizeToCarriageReturnLineFeed("""
                                                             using System;

                                                             class C
                                                             {
                                                                 void M()
                                                                 {
                                                                     Action<string> b = (string name) =>
                                                                                        {
                                                                                            // Greets the user.
                                                                                            Console.WriteLine("Hello " + name); /* done */
                                                                                            Console.WriteLine($"{name}!");
                                                                                        };
                                                                 }
                                                             }
                                                             """);

        Assert.AreEqual(expectedCode, await ApplyCodeFixAsync(testCode));
    }

    /// <summary>
    /// Verifies the specification example of a chain that starts in the parameter list and ends in the block, with
    /// <c>A</c> defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListIntoTheBlock()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            Console.WriteLine(x);
                                #else
                                            int x) { Console.WriteLine(-x);
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a chain that starts in the parameter list and ends in the block, with no symbol defined: the diagnostic
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListIntoTheBlockWithoutTheSymbol()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            Console.WriteLine(x);
                                #else
                                            int x) { Console.WriteLine(-x);
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a chain that starts in the parameter list and ends after the anonymous method, with <c>A</c> defined:
    /// the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListPastTheAnonymousMethod()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            Console.WriteLine(x);
                                        };
                                #else
                                            int x) { Console.WriteLine(-x); };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a chain that starts in the parameter list and ends after an anonymous method whose block only returns a
    /// value, with <c>A</c> defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListPastTheAnonymousMethodOnTheExpressionBodyPath()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            return x;
                                        };
                                #else
                                            int x) { return -x; };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a chain wholly inside the parameter list of an anonymous method whose
    /// block only returns a value: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainInsideTheParameterListOnTheExpressionBodyPath()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = {|RH3004:delegate|} (
                                #if A
                                            int x
                                #else
                                            int x
                                #endif
                                            ) { return x + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a <c>#region</c> before <c>delegate</c> whose <c>#endregion</c> stands in the block: the diagnostic is
    /// reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForARegionBeforeTheAnonymousMethodThatEndsInsideItsBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #region R
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #endregion
                                                Console.WriteLine(2);
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a chain and a <c>#region</c> that start before <c>delegate</c> and end in
    /// the block, with <c>A</c> defined: each diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainAndARegionThatCrossTheDelegateKeyword()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #if A
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #else
                                            () =>
                                            {
                                                Console.WriteLine(2);
                                #endif
                                                Console.WriteLine(3);
                                            };
                                        Action b =
                                #region Init
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #endregion
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a <c>#region</c> in the block whose <c>#endregion</c> stands after the anonymous method: the diagnostic
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForARegionInsideTheBlockThatEndsAfterTheAnonymousMethod()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                                   {
                                                       Console.WriteLine(1);
                                #region R
                                                       Console.WriteLine(2);
                                                   };
                                #endregion
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of <c>#region</c> and <c>#pragma</c> directives inside the block: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForRegionAndPragmaDirectivesInsideTheBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #region Output
                                #pragma warning disable CS0168
                                            Console.WriteLine(x);
                                #pragma warning restore CS0168
                                #endregion
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method inside a region whose <c>#region</c> and <c>#endregion</c> stand wholly outside it:
    /// the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixRewritesAnAnonymousMethodInsideARegionThatLiesWhollyOutsideIt()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #region Init
                                        Action a = {|RH3004:delegate|} () { Console.WriteLine(1); };
                                #endregion
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                 #region Init
                                         Action a = () =>
                                                    {
                                                        Console.WriteLine(1);
                                                    };
                                 #endregion
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a refused comment in the block of the anonymous method withholds the fix: the fix formats the
    /// lambda it builds, which keeps the block and so the comment, and the formatter refuses it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedWhenTheAnonymousMethodBodyHoldsACommentTheFormatterRefuses()
    {
        const string source = """
                              using System;

                              public class Test
                              {
                                  public Func<int, int> Run()
                                  {
                                      return {|RH3004:delegate|}(int x)
                                             {
                                                 int /* c */ y = x;

                                                 return y;
                                             };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies a block holding an interpolated verbatim string written with @$" whose continuation line starts with a hole
    /// is fixed, and that line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAnAtDollarInterpolatedStringThatStartsWithAHoleInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = @$"Hello
                                {name}";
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = @$"Hello
                                 {name}";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding a regular interpolated string whose hole spans lines is fixed, and the hole's later line
    /// keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAHoleThatSpansLinesInARegularInterpolatedStringInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            var s = $"{x
                                                + 1}";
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
                                         Action<int> b = (int x) =>
                                                         {
                                                             var s = $"{x
                                                 + 1}";
                                                             Console.WriteLine(s);
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines on a line of its own in the parameter list on
    /// the expression-body path: the later line of the comment keeps its column although it no longer stands under the
    /// comment's first line, and formatting the result changes nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentThatSpansLinesInItsColumn()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> a = {|RH3004:delegate|} (int x,
                                                                        /* first
                                                                           second */
                                                                        int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> a = (int x,

                                                                    /* first
                                                                                second */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);

        AssertFormattingChangesNothing(fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list whose later line stands left of
    /// the column the parameter list moves to: the fix is offered, and the later line keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentLeftOfTheNewParameterListColumn()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> g = {|RH3004:delegate|} (int x,
                                                                              /* first
                                          second */
                                                                              int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> g = (int x,

                                                                    /* first
                                               second */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list whose later line stands left of
    /// the column the parameter list moves to, in a document whose line breaks are CRLF: the fix is offered, the later line
    /// keeps its column, and the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentLeftOfTheNewParameterListColumnWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> g = {|RH3004:delegate|} (int x,
                                                                                /* first
                                            second */
                                                                                int y) { return x + y; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int, int> g = (int x,

                                                                  /* first
                                             second */
                                                                  int y) => x + y;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list of an <c>async</c> anonymous
    /// method on the expression-body path: the parameter list moves behind <c>async</c> and one space, and the later line of
    /// the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentOfAnAsyncAnonymousMethod()
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, Task<int>> g = async {|RH3004:delegate|} (int x,
                                                  /* first
                                                                  second */
                                                  int y) { return await Task.FromResult(x + y); };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, Task<int>> g = async (int x,

                                                                                /* first
                                                                       second */
                                                                                int y) => await Task.FromResult(x + y);
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines on lines of its own behind the last parameter,
    /// with the closing parenthesis on the line after the comment: the fix is offered, the later line of the comment keeps its
    /// column, the arrow and the expression body follow the closing parenthesis on its line, and formatting the result changes
    /// nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListComment()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int> g = {|RH3004:delegate|} (int x
                                          /* first
                                          second */
                                          ) { return x; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int> g = (int x

                                                               /* first
                                               second */
                                                               ) => x;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);

        AssertFormattingChangesNothing(fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list with the closing parenthesis on a line after
    /// the comment's last line, in a document whose line breaks are CRLF: the arrow and the expression body follow the
    /// closing parenthesis on its line, and the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListCommentWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x
                                            /* first
                                            second */
                                            ) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x

                                                             /* first
                                             second */
                                                             ) => x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines behind a comma next to one between a
    /// parameter and a comma on a later line: the first anonymous method is fixed with the later line of the comment in
    /// its column, and for the second the diagnostic stays and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixKeepsAParameterListCommentBehindACommaAndIsWithheldForOneInFrontOfACommaOnALaterLine()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> a = {|RH3004:delegate|} (int x,
                                          /* first
                                          second */
                                          int y) { return x + y; };
                                      Func<int, int, int> b = {|RH3004:delegate|} (int x
                                          /* first
                                          second */
                                          , int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> a = (int x,

                                                                    /* first
                                               second */
                                                                    int y) => x + y;
                                           Func<int, int, int> b = {|RH3004:delegate|} (int x
                                               /* first
                                               second */
                                               , int y) { return x + y; };
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies a delimited comment over two lines between a parameter and the comma behind it, with the comma on a
    /// later line than the parameter: the formatter refuses the lambda the fix builds, so the diagnostic is reported
    /// and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixWithheldForAParameterListCommentBetweenAParameterAndACommaOnALaterLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> b = {|RH3004:delegate|} (int x /* first
                                                    second */, int y) { return x + y; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a comment that shares a line with a parameter withholds the fix, on one line as well
    /// as over two lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleACommentOnTheLineOfAParameterWithholdsTheFix()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int> b = {|RH3004:delegate|} (int x /* first
                                                                            second */) { return x; };
                                      Func<int, int> c = {|RH3004:delegate|} (int x /* note */) { return x; };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies a comment written with two asterisks over two lines on a line of its own in the parameter list on the
    /// expression-body path: the fix is offered, and the later line of the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfADelimitedDocumentationCommentInTheParameterList()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> g = {|RH3004:delegate|} (int x,
                                                  /** first
                                                  second */
                                                  int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> g = (int x,

                                                                    /** first
                                                       second */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list, which starts on the line after
    /// <c>delegate</c>: the lambda starts where the anonymous method started, the parameter list moves into the column of
    /// <c>delegate</c>, and the later line of the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixMovesTheParameterListOntoTheLineOfDelegateAndKeepsTheLaterCommentLine()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> g = {|RH3004:delegate|}
                                                  (int x,
                                                  /* first
                                                  second */
                                                  int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> g = (int x,

                                                                    /* first
                                                       second */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list whose later line starts in column
    /// 0: the fix is offered, and the later line stays in column 0
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentInColumnZero()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> g = {|RH3004:delegate|} (int x,
                                                  /* first
                              second */
                                                  int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> g = (int x,

                                                                    /* first
                                   second */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over three lines on a line of its own in the parameter list whose later lines stand in
    /// different columns: the fix is offered, and every later line keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsEveryLaterLineOfAParameterListCommentOverThreeLines()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> g = {|RH3004:delegate|} (int x,
                                                  /* first
                                                      second
                                                  third */
                                                  int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> g = (int x,

                                                                    /* first
                                                           second
                                                       third */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list of an anonymous method whose
    /// single <c>return</c> statement stands in a block on lines of its own: the fix writes an expression body behind the
    /// parameter list, and the later line of the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentWhenTheBlockStandsOnLinesOfItsOwn()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> g = {|RH3004:delegate|} (int x,
                                                  /* first
                                                  second */
                                                  int y)
                                              {
                                                  return x + y;
                                              };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> g = (int x,

                                                                    /* first
                                                       second */
                                                                    int y) => x + y;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment that opens behind the opening brace and ends in front
    /// of the block's first statement, once in front of a call and once in front of the block's only statement, a
    /// <c>return</c>: the comment keeps the block a block body, the diagnostics are reported, and no code fix is
    /// offered for either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForADelimitedCommentThatOpensBehindTheOpeningBraceAndEndsInFrontOfTheFirstStatement()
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
                                        Action a = {|RH3004:delegate|} () { /* first
                                            second */ Foo();
                                        };
                                        Func<int, int> b = {|RH3004:delegate|} (int x) { /* first
                                            second */ return x;
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Func<int, Func<int, int>> GetCurried()
                                    {
                                        return {|#0:delegate|}(int x)
                                        {
                                            return {|#1:delegate|}(int y) { return x + y; };
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     public Func<int, Func<int, int>> GetCurried()
                                     {
                                         return (int x) => (int y) => x + y;
                                     }
                                 }
                                 """;

        // Verifying anonymous methods nested in expressions are reported and fixed
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3004UseLambdaSyntaxAnalyzer.DiagnosticId, MessageFormat, 2),
                                  config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}