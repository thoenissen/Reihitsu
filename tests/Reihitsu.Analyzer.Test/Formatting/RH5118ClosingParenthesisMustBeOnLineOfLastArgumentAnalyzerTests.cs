using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer"/> and <see cref="RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests : BatchCodeFixTestsBase<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer, RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the closing parenthesis is reported below the last argument of a call, an object
    /// creation, an implicit object creation, a constructor initializer, and a primary constructor base type, behind an argument
    /// that spans lines, and in a list without arguments, while one on the line on which the last argument ends is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("RH5118-002")]
    public async Task ClosingParenthesisBelowTheLastArgumentIsReportedForEveryOwner()
    {
        const string testCode = """
                                using System;

                                class B
                                {
                                    public B(params object[] values)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    public C()
                                        : base(1
                                               {|RH5118:)|}
                                    {
                                        M(1,
                                          2
                                          {|RH5118:)|};
                                        M(
                                            {|RH5118:)|};
                                        M(1,
                                          () =>
                                          {
                                          }
                                          {|RH5118:)|};
                                        _ = new B(1
                                                  {|RH5118:)|};
                                        B b = new(1
                                                  {|RH5118:)|};
                                        M(1,
                                          2);
                                        M(1,
                                          () =>
                                          {
                                          });
                                        M();
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }

                                class D(int a) : B(a
                                                   {|RH5118:)|}
                                {
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: the closing parenthesis of an attribute argument list is reported below the last argument
    /// and in a list without arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("RH5118-002")]
    public async Task ClosingParenthesisOfAnAttributeArgumentListIsReported()
    {
        const string testCode = """
                                using System;

                                [A(1, 2
                                   {|RH5118:)|}]
                                [A(
                                   {|RH5118:)|}]
                                [A(1,
                                   2)]
                                class C
                                {
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true
                                                {|RH5118:)|}]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: the closing parenthesis of a with element of a collection expression is reported below
    /// its last argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("RH5118-002")]
    public async Task ClosingParenthesisOfAWithElementIsReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        List<int> a = [with(4
                                                            {|RH5118:)|}, 1];
                                        List<int> b = [with(4), 1];
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive between the last argument, or the opening parenthesis of an
    /// empty list, and the closing parenthesis holds the parenthesis on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    public async Task CommentOrDirectiveInFrontOfTheParenthesisKeepsItFromBeingReported()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1, 2 // two
                                          );
                                        M( // none
                                          );
                                        M(1,
                                          2
                                #pragma warning disable CS0168
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: the closing parenthesis of a parenthesized expression and of typeof is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    public async Task ClosingParenthesisOfAParenthesizedExpressionAndOfTypeofIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        int c = (a
                                                 + b
                                                );
                                        Type t = typeof(int
                                                       );
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that each other kind of comment and disabled text in front of the parenthesis keeps it from being reported, on the
    /// line of the last argument, on a line of its own, and on the line of the parenthesis, in a call and in an attribute
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task EveryKindOfTriviaInFrontOfTheParenthesisKeepsItFromBeingReported()
    {
        const string testCode = """
                                using System;

                                [A(1
                                   // one
                                   )]
                                class C
                                {
                                    void N()
                                    {
                                        M(1 /* one */
                                          );
                                        M(1
                                          /* one */ );
                                        M(1
                                          /** one */
                                          );
                                        M(1
                                #if DEBUG
                                          , 2
                                #endif
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that only the line on which the last argument ends decides, for one, two, and three arguments, for equal arguments,
    /// with the opening parenthesis on a line of its own, and behind a last argument that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("RH5118-002")]
    public async Task TheOwnLinesOfTheListDoNotMatter()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1
                                          {|RH5118:)|};
                                        M(1, 1
                                        {|RH5118:)|};
                                        M(1, 1, 1

                                          {|RH5118:)|};
                                        M(1,
                                          1,
                                          1);
                                        M(
                                            1,
                                            1);
                                        M
                                            (
                                            {|RH5118:)|};
                                        M(1, Add(1,
                                                 2)
                                          {|RH5118:)|};
                                        M(1, Add(1,
                                                 2));
                                    }

                                    int Add(int a, int b) => a + b;

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that nameof, which is written as a call, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("RH5118-002")]
    public async Task ClosingParenthesisOfNameofIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    string N() => nameof(C
                                                         {|RH5118:)|};
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the closing parenthesis of a parameter list, a tuple, a cast, default, and an if statement and the closing
    /// bracket of an element access are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    public async Task ClosingTokensOfOtherConstructsAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int N(int[] a,
                                          object b
                                          )
                                    {
                                        (int x, int y) c = (1,
                                                            2
                                                           );
                                        int d = (int
                                                )b;
                                        int e = default(int
                                                       );

                                        if (a[0
                                             ] > 0
                                           )
                                        {
                                            return c.x + d;
                                        }

                                        return e;
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a closing parenthesis is not reported in a file with a syntax error elsewhere, and is reported once the error
    /// is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-JOIN-002")]
    [Requirement("RH5118-001")]
    public async Task ParenthesisInAFileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 class C
                                 {
                                     int _broken = ;

                                     void N()
                                     {
                                         M(1
                                           );
                                     }

                                     void M(int a)
                                     {
                                     }
                                 }
                                 """;
        const string withoutError = """
                                    class C
                                    {
                                        int _broken = 1;

                                        void N()
                                        {
                                            M(1
                                              {|RH5118:)|};
                                        }

                                        void M(int a)
                                        {
                                        }
                                    }
                                    """;

        await Verify(withError, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(withoutError);
    }

    /// <summary>
    /// Verifies the specification example: a wrapped list, a joined list, and an empty list are laid out as the formatter lays them
    /// out, and each argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheArgumentList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1+2,
                                            3
                                            {|RH5118:)|};
                                        M(
                                            1, 2
                                            {|RH5118:)|};
                                        M(
                                            {|RH5118:)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1+2,
                                            3);
                                          M(1, 2);
                                          M();
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 3);
    }

    /// <summary>
    /// Verifies the specification example: the argument lists of attributes are laid out, and each argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutAnAttributeArgumentList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [A(1+2,
                                    3
                                    {|RH5118:)|}]
                                [A(
                                    {|RH5118:)|}]
                                class C
                                {
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  [A(1+2,
                                     3)]
                                  [A()]
                                  class C
                                  {
                                  }

                                  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                  class A : Attribute
                                  {
                                      public A(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: a lambda that has room keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheCodeOfALastArgumentThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M(1,
                                          () =>
                                          {
                                              int  a = 1;
                                              Console.WriteLine(a);
                                          }
                                          {|RH5118:)|};
                                    }

                                    void M(int a, Action b)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            () =>
                                            {
                                                int  a = 1;
                                                Console.WriteLine(a);
                                            });
                                      }

                                      void M(int a, Action b)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a lambda whose lines would land left of the statement when moved as one piece is
    /// formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixFormatsAnArgumentThatWouldLandLeftOfItsStatement(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M(1, x =>
                                        {
                                            int  y = x;
                                            Console.WriteLine(y);
                                        }
                                        {|RH5118:)|};
                                    }

                                    void M(int a, Action<int> b)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            x =>
                                            {
                                                int y = x;

                                                Console.WriteLine(y);
                                            });
                                      }

                                      void M(int a, Action<int> b)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: one application of the fix to the outer list corrects the reported list inside its
    /// argument as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfTheOuterListAlsoJoinsTheParenthesisOfANestedList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int N()
                                    {
                                        return M(M(1
                                                   {|RH5118:)|}, 2
                                                 {|RH5118:)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int N()
                                      {
                                          return M(M(1), 2);
                                      }

                                      int M(params int[] values) => 0;
                                  }
                                  """;

        await Verify(testCode);
        await Verify(resultCode);

        var result = await TryApplyCodeFixAtAsync(ConvertEndOfLine(RemoveMarkup(testCode), endOfLine),
                                                  RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId,
                                                  OuterClosingParenthesis).ConfigureAwait(false);

        Assert.AreEqual(ConvertEndOfLine(resultCode, endOfLine), result);
    }

    /// <summary>
    /// Verifies that the single fixes one after another, inner list first, and one Fix All give the same result for nested lists
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllLaysOutNestedLists(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int N()
                                    {
                                        return M(M(1
                                                   {|RH5118:)|}, 2
                                                 {|RH5118:)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int N()
                                      {
                                          return M(M(1), 2);
                                      }

                                      int M(params int[] values) => 0;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a comma, a comment line and a directive in front of an argument, and a
    /// comment line in front of the opening parenthesis withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    public async Task CommentOrDirectiveBetweenTheArgumentsWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    int N()
                                    {
                                        M(1, // first
                                          2
                                          {|RH5118:)|};
                                        M(1,
                                          // second
                                          2
                                          {|RH5118:)|};
                                        M(1,
                                #pragma warning disable CS0168
                                          2
                                          {|RH5118:)|};

                                        return M
                                            /* note */ (1,
                                                        2
                                                        {|RH5118:)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: comments, a conditional directive, and disabled text in the body of a lambda do not
    /// withhold the fix and stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentsAndADirectiveInsideAnArgumentKeepTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M(1,
                                          () =>
                                          {
                                              // note
                                              Console.WriteLine(); // done
                                #if DEBUG
                                              Console.Write(1);
                                #endif
                                          }
                                          {|RH5118:)|};
                                    }

                                    void M(int a, Action b)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            () =>
                                            {
                                                // note
                                                Console.WriteLine(); // done
                                  #if DEBUG
                                                Console.Write(1);
                                  #endif
                                            });
                                      }

                                      void M(int a, Action b)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix of a list whose lambda is formatted keeps the comment line inside it, and is
    /// withheld where a comment shares a line whose spacing the fix would change; a Fix All corrects only the first list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ArgumentThatIsFormattedKeepsACommentOnItsOwnLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M(1, x =>
                                        {
                                            // note
                                            Console.WriteLine(x);
                                        }
                                        {|RH5118:)|};
                                        M(2, x =>
                                        {
                                            int  y = x; // copy
                                            Console.WriteLine(y);
                                        }
                                        {|RH5118:)|};
                                    }

                                    void M(int a, Action<int> b)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            x =>
                                            {
                                                // note
                                                Console.WriteLine(x);
                                            });
                                          M(2, x =>
                                          {
                                              int  y = x; // copy
                                              Console.WriteLine(y);
                                          }
                                          {|RH5118:)|};
                                      }

                                      void M(int a, Action<int> b)
                                      {
                                      }
                                  }
                                  """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(resultCode, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(resultCode, endOfLine));

        Assert.AreEqual(ConvertEndOfLine(RemoveMarkup(resultCode), endOfLine),
                        await ApplyCodeFixAsync(ConvertEndOfLine(RemoveMarkup(testCode), endOfLine)).ConfigureAwait(false));
    }

    /// <summary>
    /// Verifies the specification example: a comment behind an operator of an argument and a region directive inside a lambda
    /// withhold the fix, because the formatter refuses the list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [Requirement("SHARED-FIX-010")]
    public async Task ArgumentTheFormatterRefusesWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        M(a +
                                          // why
                                          b
                                          {|RH5118:)|};
                                        M(1,
                                          () =>
                                          {
                                              #region r

                                              Console.WriteLine();

                                              #endregion
                                          }
                                          {|RH5118:)|};
                                    }

                                    void M(params object[] values)
                                    {
                                    }

                                    void M(int a, Action b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a comment that belongs to the token in front of the opening parenthesis, on a line the
    /// fix does not change, does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentBehindTheInvokedNameKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M /* note */ (1,
                                                      2
                                                      {|RH5118:)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M /* note */ (1,
                                                        2);
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the closing parenthesis shares a line that the fix changes and withholds
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindTheClosingParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1,
                                          2
                                          {|RH5118:)|}; // sum
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a comment of every kind, a directive, active and disabled code between directives withhold the fix in each gap
    /// of the list: behind the opening parenthesis, in front of and behind a comma, and in front of an argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    public async Task CommentOrDirectiveInEveryGapOfTheListWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M( // a
                                          1,
                                          2
                                          {|RH5118:)|};
                                        M(
                                          /* b */
                                          1,
                                          2
                                          {|RH5118:)|};
                                        M(1 // c
                                          , 2
                                          {|RH5118:)|};
                                        M(1
                                          // d
                                          , 2
                                          {|RH5118:)|};
                                        M(1,
                                          /** e */
                                          2
                                          {|RH5118:)|};
                                        M(1,
                                #if true
                                          2,
                                #endif
                                          3
                                          {|RH5118:)|};
                                        M(1,
                                #if false
                                          2,
                                #endif
                                          3
                                          {|RH5118:)|};
                                        M(1
                                #pragma warning disable CS0168
                                          , 2
                                          {|RH5118:)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a comment between the arguments, a directive between them, and a comment line in front of the opening
    /// parenthesis withhold the fix of an attribute argument list as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    public async Task CommentInsideAnAttributeArgumentListWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                [A(1, // first
                                   2
                                   {|RH5118:)|}]
                                [A(1,
                                #pragma warning disable CS0168
                                   2
                                   {|RH5118:)|}]
                                [A
                                 // second
                                 (1,
                                  2
                                  {|RH5118:)|}]
                                class C
                                {
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a documentation-style comment behind the invoked name, which the parser gives to the opening parenthesis,
    /// withholds the fix also on a line the fix does not change
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    public async Task DocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M /** note */ (1,
                                                       2
                                                       {|RH5118:)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a comment between the arguments of a list inside an argument belongs to that argument and does not withhold the
    /// fix of the outer list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentInAGapOfANestedListKeepsTheFixOfTheOuterList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(Add(1, // one
                                              2), 3
                                          {|RH5118:)|};
                                    }

                                    int Add(int a, int b) => a + b;

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(Add(1, // one
                                                2),
                                            3);
                                      }

                                      int Add(int a, int b) => a + b;

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line, a comment that spans lines, a directive, and disabled text inside an argument that moves stay
    /// next to the same code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-004")]
    [Requirement("RH5118-003")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentsInsideAnArgumentMoveWithIt(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M(1,
                                            () =>
                                            {
                                                // note
                                                Console.WriteLine();
                                #pragma warning disable CS0618
                                                /* a
                                                   b */
                                                Console.WriteLine();
                                #pragma warning restore CS0618
                                #if DEBUG
                                                Console.Write(1);
                                #endif
                                            }
                                            {|RH5118:)|};
                                    }

                                    void M(int a, Action b)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            () =>
                                            {
                                                // note
                                                Console.WriteLine();
                                  #pragma warning disable CS0618
                                                /* a
                                                     b */
                                                Console.WriteLine();
                                  #pragma warning restore CS0618
                                  #if DEBUG
                                                  Console.Write(1);
                                  #endif
                                            });
                                      }

                                      void M(int a, Action b)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list of two constructor initializers, an object creation, an implicit object creation, a
    /// with element, and a primary constructor base type
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheListOfEveryOwner(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class B
                                {
                                    public B(params int[] values)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    public C()
                                        : base(1,
                                                 2
                                        {|RH5118:)|}
                                    {
                                        B a = new B(1
                                                    {|RH5118:)|};
                                        B b = new(1
                                        {|RH5118:)|};
                                        List<int> c = [with(4
                                                            {|RH5118:)|}, 1];
                                    }

                                    public C(int x)
                                        : this(
                                        {|RH5118:)|}
                                    {
                                    }
                                }

                                class D(int a) : B(a
                                                   {|RH5118:)|};
                                """;
        const string resultCode = """
                                  using System.Collections.Generic;

                                  class B
                                  {
                                      public B(params int[] values)
                                      {
                                      }
                                  }

                                  class C : B
                                  {
                                      public C()
                                          : base(1,
                                                 2)
                                      {
                                          B a = new B(1);
                                          B b = new(1);
                                          List<int> c = [with(4), 1];
                                      }

                                      public C(int x)
                                          : this()
                                      {
                                      }
                                  }

                                  class D(int a) : B(a);
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 6);
    }

    /// <summary>
    /// Verifies that a list whose arguments start on several lines gets one argument per line and one on a single line stays there,
    /// for one and for three arguments, equal ones included, and that commas that start a line move behind the argument in front of
    /// them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsAPartlyWrappedListOnOneLinePerArgument(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1, 1, 1
                                          {|RH5118:)|};
                                        M(1,
                                          2, 3
                                          {|RH5118:)|};
                                        M(
                                            1
                                            {|RH5118:)|};
                                        M(1
                                          , 2
                                          , 3
                                          {|RH5118:)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1, 1, 1);
                                          M(1,
                                            2,
                                            3);
                                          M(1);
                                          M(1,
                                            2,
                                            3);
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that an opening parenthesis on the line below the invoked name or the attribute name keeps its line and column, and
    /// the arguments align behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [Requirement("FMT-PIPE-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheLineOfTheOpeningParenthesis(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [A
                                 (1,
                                     2
                                     {|RH5118:)|}]
                                class C
                                {
                                    void N()
                                    {
                                        M
                                          (1,
                                          2
                                          {|RH5118:)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  [A
                                   (1,
                                    2)]
                                  class C
                                  {
                                      void N()
                                      {
                                          M
                                            (1,
                                             2);
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }

                                  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                  class A : Attribute
                                  {
                                      public A(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a list inside an argument that still spans lines keeps the outer list on one line per argument, with the same
    /// result for the single fixes and one Fix All
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllLaysOutNestedListsThatStayWrapped(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(Add(1,
                                                  2
                                                  {|RH5118:)|}, 3
                                          {|RH5118:)|};
                                    }

                                    int Add(int a, int b) => a + b;

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(Add(1,
                                                2),
                                            3);
                                      }

                                      int Add(int a, int b) => a + b;

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a list behind a closing parenthesis that moves to another line is laid out in its new column, in a binary
    /// expression and in a chain of calls
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllLaysOutAListBehindAParenthesisThatMoves(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    C _next;

                                    bool N()
                                    {
                                        Add(1
                                            {|RH5118:)|}.Add(2
                                                  {|RH5118:)|};

                                        return M(1
                                                 {|RH5118:)|} > 2 && M(3,
                                                            4
                                                            {|RH5118:)|} > 2;
                                    }

                                    C Add(int a) => _next;

                                    int M(params int[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      C _next;

                                      bool N()
                                      {
                                          Add(1).Add(2);

                                          return M(1) > 2 && M(3,
                                                               4) > 2;
                                      }

                                      C Add(int a) => _next;

                                      int M(params int[] values) => 0;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that the parenthesis joins the last line of a verbatim and of a raw string literal, whose text, comment-looking text
    /// included, stays as written, and that a list inside an interpolation is laid out there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheValueOfStringLiterals(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    void N()
                                    {
                                        M("a",
                                          @"b // c
                                d"
                                          {|RH5118:)|};
                                        M("a",
                                          """
                                          b /* c */
                                            d
                                          """
                                          {|RH5118:)|};
                                        M($@"a {M(
                                                  "b"
                                                  {|RH5118:)|}} c");
                                        M($"a {M("b"
                                                 {|RH5118:)|}} c");
                                    }

                                    int M(params string[] values) => 0;
                                }
                                """";
        const string resultCode = """"
                                  class C
                                  {
                                      void N()
                                      {
                                          M("a",
                                            @"b // c
                                  d");
                                          M("a",
                                            """
                                            b /* c */
                                              d
                                            """);
                                          M($@"a {M("b")} c");
                                          M($"a {M("b")} c");
                                      }

                                      int M(params string[] values) => 0;
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that the fix changes only the reported list: the code in front of it, behind it, and in other statements stays as
    /// written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-003")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheCodeAroundTheList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int N(int  x)
                                    {
                                        int  a = 1+M(1+2,
                                                    3
                                                    {|RH5118:)|}+2;
                                        a=M( 1,2 );
                                        return  a;
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int N(int  x)
                                      {
                                          int  a = 1+M(1+2,
                                                       3)+2;
                                          a=M( 1,2 );
                                          return  a;
                                      }

                                      int M(params int[] values) => 0;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Selects the closing parenthesis of the first argument list of the document
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <returns>The location of the parenthesis</returns>
    private static Location OuterClosingParenthesis(SyntaxNode root)
    {
        return root.DescendantNodes()
                   .OfType<ArgumentListSyntax>()
                   .First()
                   .CloseParenToken
                   .GetLocation();
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                [A(1,
                                     2
                                   {|#0:)|}]
                                class C
                                {
                                    void N()
                                    {
                                        M(1,
                                            2
                                        {|#1:)|};
                                        M(
                                        {|#2:)|};
                                        M(3, // three
                                          4);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [A(1,
                                    2)]
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           2);
                                         M();
                                         M(3, // three
                                           4);
                                     }

                                     void M(params int[] values)
                                     {
                                     }
                                 }

                                 [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                 class A : Attribute
                                 {
                                     public A(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}