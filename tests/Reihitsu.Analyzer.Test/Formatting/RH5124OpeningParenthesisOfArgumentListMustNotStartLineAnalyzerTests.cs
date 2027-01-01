using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer"/> and <see cref="RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzerTests : BatchCodeFixTestsBase<RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer, RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the opening parenthesis of the argument list of every construct the requirement
    /// names is reported when it starts a line, in a chain as elsewhere, behind a blank line, and in a list without arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    [Requirement("RH5124-003")]
    public async Task SpecExampleParenthesisBelowTheCodeInFrontOfItIsReportedForEveryOwner()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                [Obsolete
                                    {|RH5124:(|}"old")]
                                class C : B
                                {
                                    C()
                                        : base
                                            {|RH5124:(|}4)
                                    {
                                    }

                                    C(int a)
                                        : this
                                            {|RH5124:(|})
                                    {
                                    }

                                    void M(List<int> items, Func<int, int> f)
                                    {
                                        Foo
                                            {|RH5124:(|}4);
                                        var a = new List<int>

                                            {|RH5124:(|}4);
                                        List<int> b = new
                                            {|RH5124:(|}4);
                                        List<int> c = [with
                                            {|RH5124:(|}4)];
                                        var d = items.Where
                                            {|RH5124:(|}x => x > 0)
                                                     .ToList();
                                        var e = (f ?? f)
                                            {|RH5124:(|}1);
                                    }

                                    void Foo(int a)
                                    {
                                    }
                                }

                                class B(int a)
                                {
                                }

                                class D() : B
                                    {|RH5124:(|}4);
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: an opening parenthesis on the line of the code in front of it, and one of a
    /// parameter list, a tuple, a parenthesized expression, a cast, and a <c>typeof</c>, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    public async Task SpecExampleParenthesisOnItsLineAndParenthesesOfOtherConstructsAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M
                                        (int a)
                                    {
                                        Foo(a);
                                        Foo(
                                            a);

                                        var b =
                                            (1, 2);
                                        var c =
                                            (a + 1)
                                            * 2;
                                        object d =
                                            (object)a;
                                        Type e = typeof
                                            (int);
                                    }

                                    void Foo(int a)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that an opening parenthesis that starts a line is not reported where it opens no argument list: behind
    /// <c>default</c>, <c>sizeof</c>, <c>checked</c>, and statement keywords, of a positional pattern, a lambda, an anonymous
    /// method, a local function, a delegate, a primary constructor, and a tuple type, and neither is the bracket of an index
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    public async Task OpeningParenthesisOfEveryOtherConstructIsNotReported()
    {
        const string testCode = """
                                using System;

                                delegate int D
                                    (int a);

                                record P
                                    (int X, int Y);

                                class C
                                {
                                    void M(object o, int[] xs)
                                    {
                                        var a = default
                                            (int);
                                        var b = sizeof
                                            (int);
                                        var c = checked
                                            (a + b);
                                        var d = o is P
                                            (1, 2);
                                        Func<int, int> e = static
                                            (int x) => x;
                                        Func<int, int> f = delegate
                                            (int x) { return x; };
                                        var g = xs
                                            [0];

                                        if
                                            (d)
                                        {
                                        }

                                        int L
                                            (int x) => x;

                                        static
                                            (int, int) T() => (1, 2);
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a syntax error anywhere in the file suppresses the report, and the same parenthesis
    /// is reported once the error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    [Requirement("SHARED-JOIN-002")]
    public async Task SpecExampleParenthesisInAFileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 class C
                                 {
                                     int _broken = ;

                                     void M()
                                     {
                                         Foo
                                             (1);
                                     }

                                     void Foo(int a)
                                     {
                                     }
                                 }
                                 """;
        const string withoutError = """
                                    class C
                                    {
                                        int _broken = 1;

                                        void M()
                                        {
                                            Foo
                                                {|RH5124:(|}1);
                                        }

                                        void Foo(int a)
                                        {
                                        }
                                    }
                                    """;

        await Verify(withError, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(withoutError);
    }

    /// <summary>
    /// Verifies the specification example: a parenthesis below a comment or a directive is reported without a fix for a call
    /// and for an attribute, and one behind a comment that starts on the line of the name is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-002")]
    [Requirement("RH5124-006")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task SpecExampleCommentOrDirectiveInFrontOfTheParenthesisIsReportedWithoutFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Foo // four
                                            {|RH5124:(|}4);
                                        Foo
                                            /* four */ {|RH5124:(|}4);
                                        Foo
                                            /* fo
                                            ur */ {|RH5124:(|}4);
                                        Foo /* fo
                                            ur */ (4);
                                        Foo
                                #if X
                                            (1);
                                #else
                                            {|RH5124:(|}2);
                                #endif
                                        Foo /* four */ (4);
                                    }

                                    [Obsolete // old
                                        {|RH5124:(|}"old")]
                                    void Foo(int a)
                                    {
                                    }

                                    [Obsolete
                                #pragma warning disable CS0168
                                        {|RH5124:(|}"old")]
                                    void Bar()
                                    {
                                    }

                                    [Obsolete /* old */ ("old")]
                                    void Baz()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the parenthesis of the branch the build compiles is reported in a build that defines the symbol, and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-002")]
    [Requirement("RH5124-006")]
    [Requirement("SHARED-DIAG-008")]
    public async Task ConditionalDirectiveInTheGapIsJudgedInTheBuildThatDefinesTheSymbol()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Foo // four
                                            {|RH5124:(|}4);
                                        Foo
                                            /* four */ {|RH5124:(|}4);
                                        Foo
                                            /* fo
                                            ur */ {|RH5124:(|}4);
                                        Foo /* fo
                                            ur */ (4);
                                        Foo
                                #if X
                                            {|RH5124:(|}1);
                                #else
                                            (2);
                                #endif
                                        Foo /* four */ (4);
                                    }

                                    [Obsolete // old
                                        {|RH5124:(|}"old")]
                                    void Foo(int a)
                                    {
                                    }

                                    [Obsolete
                                #pragma warning disable CS0168
                                        {|RH5124:(|}"old")]
                                    void Bar()
                                    {
                                    }

                                    [Obsolete /* old */ ("old")]
                                    void Baz()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "X");
    }

    /// <summary>
    /// Verifies that every kind of comment and directive, on every line of the gap, leaves the parenthesis of a call and of an
    /// attribute reported, and that no code fix is offered
    /// </summary>
    /// <param name="gap">The text between the name and the opening parenthesis</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-002")]
    [Requirement("RH5124-006")]
    [DynamicData(nameof(GapsInFrontOfTheParenthesis))]
    public async Task EveryKindOfTriviaInFrontOfTheParenthesisIsReportedWithoutFix(string gap)
    {
        var testCode = CreateGapSource(gap, true);

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a parenthesis that starts a line leaves it reported without a code
    /// fix, in every documentation mode
    /// </summary>
    /// <param name="gap">The text between the name and the opening parenthesis</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-002")]
    [Requirement("RH5124-006")]
    [DataRow(" /** c */\n            ", DisplayName = "Delimited, behind the name")]
    [DataRow("\n            /** c */\n            ", DisplayName = "Delimited, on a line of its own")]
    [DataRow("\n            /** c */ ", DisplayName = "Delimited, in front of the token")]
    [DataRow("\n            /** a\n * b */ ", DisplayName = "Delimited, spans lines, on a later line")]
    [DataRow(" /// c\n            ", DisplayName = "Single-line, behind the name")]
    [DataRow("\n            /// c\n            ", DisplayName = "Single-line, on a line of its own")]
    public async Task DocumentationCommentInFrontOfTheParenthesisIsReportedWithoutFixInEveryDocumentationMode(string gap)
    {
        var testCode = CreateGapSource(gap, true);

        foreach (var documentationMode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
        {
            await VerifyNoCodeFixIsOffered(testCode, documentationMode);
            await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode), documentationMode);
        }
    }

    /// <summary>
    /// Verifies that a parenthesis is not reported when no line break, or only one in the text of a comment, separates it from
    /// the name, in every documentation mode
    /// </summary>
    /// <param name="gap">The text between the name and the opening parenthesis</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    [Requirement("RH5124-002")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("", DisplayName = "Nothing")]
    [DataRow(" ", DisplayName = "Space")]
    [DataRow(" /* c */ ", DisplayName = "Block comment")]
    [DataRow("/* c */", DisplayName = "Block comment that touches both tokens")]
    [DataRow(" /** c */ ", DisplayName = "Delimited documentation comment")]
    [DataRow(" /* a\n b */ ", DisplayName = "Comment that spans lines")]
    [DataRow(" /** a\n * b */ ", DisplayName = "Documentation comment that spans lines")]
    [DataRow(" /* a\n b */ /* c */ ", DisplayName = "Comment behind one that spans lines")]
    [DataRow(" /* c */ /* a\n b */ ", DisplayName = "Comment that spans lines behind another one")]
    [DataRow(" /* a\n b */ /* c\n d */ ", DisplayName = "Two comments that span lines")]
    public async Task ParenthesisThatNoLineBreakOutsideACommentSeparatesFromItsNameIsNotReported(string gap)
    {
        await VerifyInEveryDocumentationMode(CreateGapSource(gap, false));
    }

    /// <summary>
    /// Verifies the specification example: two argument lists of one expression are reported each on its own parenthesis, and
    /// the fixes join both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-003")]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleTwoArgumentListsOfOneExpressionAreReportedAndJoined(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Make
                                            {|RH5124:(|}1)
                                            {|RH5124:(|}2);
                                    }

                                    Action<int> Make(int a)
                                    {
                                        return x => { };
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          Make(1)(2);
                                      }

                                      Action<int> Make(int a)
                                      {
                                          return x => { };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a wrapped list, a joined list, an empty list, and a list behind a blank line are
    /// laid out as the formatter lays them out, and each argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixLaysOutTheArgumentList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int N()
                                    {
                                        M
                                            {|RH5124:(|}1+2,
                                             3);
                                        M
                                            {|RH5124:(|}
                                            1, 2
                                            );
                                        M
                                            {|RH5124:(|});

                                        return M

                                            {|RH5124:(|}1)+2;
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int N()
                                      {
                                          M(1+2,
                                            3);
                                          M(1, 2);
                                          M();

                                          return M(1)+2;
                                      }

                                      int M(params int[] values) => 0;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the lists of an attribute, a constructor initializer, and a primary constructor base
    /// type are laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixLaysOutAnAttributeAnInitializerAndABaseType(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [A
                                    {|RH5124:(|}1+2,
                                     3)]
                                class C : B
                                {
                                    C()
                                        : base
                                            {|RH5124:(|}1,
                                             2)
                                    {
                                    }
                                }

                                class B(int a, int b)
                                {
                                }

                                class D() : B
                                    {|RH5124:(|}1,
                                     2);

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
                                  class C : B
                                  {
                                      C()
                                          : base(1,
                                                 2)
                                      {
                                      }
                                  }

                                  class B(int a, int b)
                                  {
                                  }

                                  class D() : B(1,
                                                2);

                                  class A : Attribute
                                  {
                                      public A(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a lambda that starts on the line of the parenthesis moves with its first token and
    /// keeps its code, and one that would land left of its statement is formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleArgumentThatSpansLinesMovesOrIsFormatted(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Run
                                            {|RH5124:(|}x =>
                                             {
                                                 int  y = x;
                                                 Console.WriteLine(y);
                                             });
                                        Run
                                                {|RH5124:(|}x =>
                                            {
                                                int  y = x;
                                                Console.WriteLine(y);
                                            });
                                    }

                                    void Run(Action<int> action)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          Run(x =>
                                              {
                                                  int  y = x;
                                                  Console.WriteLine(y);
                                              });
                                          Run(x =>
                                              {
                                                  int y = x;

                                                  Console.WriteLine(y);
                                              });
                                      }

                                      void Run(Action<int> action)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the list stands on one line in the header of a <c>for</c> statement and in a tuple,
    /// and keeps its line break in an index
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListInAForHeaderAndATupleStandsOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        for (var i = F
                                                 {|RH5124:(|}1,
                                                  2); i < 3; i++)
                                        {
                                        }

                                        var t = (F
                                                     {|RH5124:(|}1,
                                                      2), 3);
                                        var u = xs[F
                                                       {|RH5124:(|}1,
                                                        2)];
                                    }

                                    int F(int a, int b) => a;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void M(int[] xs)
                                      {
                                          for (var i = F(1, 2); i < 3; i++)
                                          {
                                          }

                                          var t = (F(1, 2), 3);
                                          var u = xs[F(1,
                                                       2)];
                                      }

                                      int F(int a, int b) => a;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a list in a parenthesized root, in an argument of a call, and in an argument of the
    /// object creation at the root is laid out alone, and the chain keeps its lines and its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListInsideAChainItIsNotAnAttachedPartOfIsLaidOutAlone(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c)
                                    {
                                        (Make
                                            {|RH5124:(|}1+2)).Foo(3+4)
                                                 .Foo(2);
                                        c.Foo(Get
                                                  {|RH5124:(|}3)).Foo(1)
                                         .Foo(2);
                                        new D(Get
                                                  {|RH5124:(|}3)).Foo(1)
                                              .Foo(2);
                                    }

                                    C Make(int a) => this;

                                    int Get(int a) => a;

                                    C Foo(int a) => this;
                                }

                                class D(int a) : C
                                {
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void M(C c)
                                      {
                                          (Make(1+2)).Foo(3+4)
                                                   .Foo(2);
                                          c.Foo(Get(3)).Foo(1)
                                           .Foo(2);
                                          new D(Get(3)).Foo(1)
                                                .Foo(2);
                                      }

                                      C Make(int a) => this;

                                      int Get(int a) => a;

                                      C Foo(int a) => this;
                                  }

                                  class D(int a) : C
                                  {
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the argument list of every owner that is no attribute, without a line break or a column
    /// from the reported parenthesis, and that each argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheListOfEveryOwner(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    C(params object[] values)
                                    {
                                    }

                                    C(int a)
                                        : this
                                            {|RH5124:(|}1+2,
                                             "b")
                                    {
                                    }

                                    C(string a)
                                        : this
                                    {|RH5124:(|})
                                    {
                                    }

                                    void M(Func<int, int> f)
                                    {
                                        var a = new List<int>
                                            {|RH5124:(|}1+2);
                                        List<int> b = new

                                              {|RH5124:(|}4);
                                        List<int> c = [with
                                                           {|RH5124:(|}1+2), 1];
                                        var d = (f ?? f)
                                                    {|RH5124:(|}1+2);
                                        var e = nameof
                                            {|RH5124:(|}C);
                                        C g = new
                                {|RH5124:(|});
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;
                                  using System.Collections.Generic;

                                  class C
                                  {
                                      C(params object[] values)
                                      {
                                      }

                                      C(int a)
                                          : this(1+2,
                                                 "b")
                                      {
                                      }

                                      C(string a)
                                          : this()
                                      {
                                      }

                                      void M(Func<int, int> f)
                                      {
                                          var a = new List<int>(1+2);
                                          List<int> b = new(4);
                                          List<int> c = [with(1+2), 1];
                                          var d = (f ?? f)(1+2);
                                          var e = nameof(C);
                                          C g = new();
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the argument list of an attribute of every owner, whatever target specifier stands in front
    /// of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixJoinsTheListOfTheAttributeOfEveryOwner(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [assembly: A
                                               {|RH5124:(|}1)]

                                [A
                                    {|RH5124:(|}1+2)]
                                class C<[A
                                             {|RH5124:(|}1)] T>
                                {
                                    [field: A
                                                {|RH5124:(|}1)]
                                    [Obsolete, A
                                                   {|RH5124:(|}1)]
                                    int Value { [A
                                                     {|RH5124:(|}1)] get; set; }

                                    [return: A
                                                 {|RH5124:(|}1)]
                                    int M([A
                                               {|RH5124:(|}1)] int a, int b)
                                    {
                                        Func<int, int> f = [A
                                                                {|RH5124:(|}1)] (x) => x;

                                        [A
                                    {|RH5124:(|})]
                                        void L()
                                        {
                                        }

                                        L();

                                        return f(a);
                                    }
                                }

                                enum E
                                {
                                    [A
                                        {|RH5124:(|}1)]
                                    X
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

                                  [assembly: A(1)]

                                  [A(1+2)]
                                  class C<[A(1)] T>
                                  {
                                      [field: A(1)]
                                      [Obsolete, A(1)]
                                      int Value { [A(1)] get; set; }

                                      [return: A(1)]
                                      int M([A(1)] int a, int b)
                                      {
                                          Func<int, int> f = [A(1)] (x) => x;

                                          [A()]
                                          void L()
                                          {
                                          }

                                          L();

                                          return f(a);
                                      }
                                  }

                                  enum E
                                  {
                                      [A(1)]
                                      X
                                  }

                                  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                  class A : Attribute
                                  {
                                      public A(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the argument list behind a generic and a qualified attribute name
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixJoinsTheListOfAnAttributeWithAGenericOrQualifiedName(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [G<int>
                                    {|RH5124:(|}1)]
                                [global::G<int>
                                    {|RH5124:(|}1)]
                                class C
                                {
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class G<T> : Attribute
                                {
                                    public G(int a)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  [G<int>(1)]
                                  [global::G<int>(1)]
                                  class C
                                  {
                                  }

                                  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                  class G<T> : Attribute
                                  {
                                      public G(int a)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the list of a call wherever the call stands, and leaves the code around it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixJoinsAListInEveryKindOfParent(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    int _field = F
                                        {|RH5124:(|}1);

                                    int Property => F
                                        {|RH5124:(|}1);

                                    IEnumerable<int> M(int[] xs)
                                    {
                                        yield return F
                                            {|RH5124:(|}1);

                                        int a = 1+F
                                            {|RH5124:(|}1)+2;
                                        a = F
                                            {|RH5124:(|}1);
                                        a = G(F
                                                  {|RH5124:(|}1), 2);
                                        a = xs[F
                                                   {|RH5124:(|}1)];

                                        var b = new[] { F
                                                            {|RH5124:(|}1), 2 };
                                        Func<int> c = () => F
                                            {|RH5124:(|}1);
                                        var d = $"{F
                                                       {|RH5124:(|}1)}";
                                        var e = F
                                            {|RH5124:(|}1) > 0 ? 1 : 2;

                                        if (F
                                                {|RH5124:(|}1) > 0)
                                        {
                                        }
                                    }

                                    static int F(int a) => a;

                                    static int G(int a, int b) => a;
                                }
                                """;
        const string resultCode = """
                                  using System;
                                  using System.Collections.Generic;

                                  class C
                                  {
                                      int _field = F(1);

                                      int Property => F(1);

                                      IEnumerable<int> M(int[] xs)
                                      {
                                          yield return F(1);

                                          int a = 1+F(1)+2;
                                          a = F(1);
                                          a = G(F(1), 2);
                                          a = xs[F(1)];

                                          var b = new[] { F(1), 2 };
                                          Func<int> c = () => F(1);
                                          var d = $"{F(1)}";
                                          var e = F(1) > 0 ? 1 : 2;

                                          if (F(1) > 0)
                                          {
                                          }
                                      }

                                      static int F(int a) => a;

                                      static int G(int a, int b) => a;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the boundary of an argument that keeps its code: a brace that lands exactly in the column of the statement, an
    /// argument that keeps its column, and one that moves to the right
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ArgumentKeepsItsCodeWhenItsBraceLandsInTheColumnOfTheStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        Run
                                            {|RH5124:(|}x =>
                                         {
                                             int  y = x;
                                             System.Console.WriteLine(y);
                                         });
                                        Run
                                           {|RH5124:(|}x =>
                                            {
                                                int  y = x;
                                                System.Console.WriteLine(y);
                                            });
                                        Run
                                    {|RH5124:(|}x =>
                                     {
                                         int  y = x;
                                         System.Console.WriteLine(y);
                                     });
                                    }

                                    void Run(System.Action<int> action)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          Run(x =>
                                          {
                                              int  y = x;
                                              System.Console.WriteLine(y);
                                          });
                                          Run(x =>
                                              {
                                                  int  y = x;
                                                  System.Console.WriteLine(y);
                                              });
                                          Run(x =>
                                              {
                                                  int  y = x;
                                                  System.Console.WriteLine(y);
                                              });
                                      }

                                      void Run(System.Action<int> action)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the boundary: an argument whose brace would land one column left of the statement is
    /// formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ArgumentIsFormattedWhenItsBraceLandsLeftOfTheStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        Run
                                            {|RH5124:(|}x =>
                                        {
                                            int  y = x;
                                            System.Console.WriteLine(y);
                                        });
                                    }

                                    void Run(System.Action<int> action)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          Run(x =>
                                              {
                                                  int y = x;

                                                  System.Console.WriteLine(y);
                                              });
                                      }

                                      void Run(System.Action<int> action)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a verbatim, a raw, and an interpolated string over several lines on the line of the parenthesis keep their
    /// value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheValueOfStringLiterals(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    void N()
                                    {
                                        M
                                            {|RH5124:(|}@"a // b
                                  c",
                                             1+2);
                                        M
                                            {|RH5124:(|}"""
                                             a /* b */
                                               c
                                             """,
                                             1);
                                        M
                                            {|RH5124:(|}$"""
                                              {1+2}
                                                d
                                              """);
                                        M
                                            {|RH5124:(|}$@"a {1+2}
                                  c", 1);
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """";
        const string resultCode = """"
                                  class C
                                  {
                                      void N()
                                      {
                                          M(@"a // b
                                    c",
                                            1+2);
                                          M("""
                                            a /* b */
                                              c
                                            """,
                                            1);
                                          M($"""
                                             {1+2}
                                               d
                                             """);
                                          M($@"a {1+2}
                                    c",
                                            1);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix changes only the reported list: the code in front of it, behind it, and in other statements stays
    /// as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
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
                                        int  a = 1+M
                                                       {|RH5124:(|}1+2,
                                                        3)+2;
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

    /// <summary>
    /// Verifies nested lists: the join inside an argument goes with the fix of the outer list, so one application corrects
    /// both, and the arguments of the nested list stay aligned
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-003")]
    [Requirement("RH5124-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfTheOuterListAlsoJoinsANestedList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M
                                            {|RH5124:(|}M
                                                 {|RH5124:(|}1+2,
                                                  3),
                                             4);
                                    }

                                    int M(params object[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(M(1+2,
                                              3),
                                            4);
                                      }

                                      int M(params object[] values) => 0;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that the fix of a nested list leaves the list around it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfANestedListLeavesTheOuterListAsWritten(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(M
                                              {|RH5124:(|}1+2,
                                               3),
                                          4+5);
                                    }

                                    int M(params object[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(M(1+2,
                                              3),
                                            4+5);
                                      }

                                      int M(params object[] values) => 0;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a list that is an attached part of a chain with links is joined with the chain laid
    /// out and formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixLaysOutTheChain(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c)
                                    {
                                        c.Foo
                                            {|RH5124:(|}1, 2)
                                            .Foo(3+4, 5)
                                            .Foo(6, 7);
                                        Make
                                            {|RH5124:(|}4).Foo(1, 2)
                                            .Foo(3, 4);
                                        c.Make
                                            {|RH5124:(|}1+2);
                                    }

                                    C Make(int a) => this;

                                    C Foo(int a, int b) => this;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void M(C c)
                                      {
                                          c.Foo(1, 2)
                                           .Foo(3 + 4, 5)
                                           .Foo(6, 7);
                                          Make(4).Foo(1, 2)
                                                 .Foo(3, 4);
                                          c.Make(1 + 2);
                                      }

                                      C Make(int a) => this;

                                      C Foo(int a, int b) => this;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the list of an object creation that is the root of a chain is joined with the chain
    /// laid out and formatted, its initializer included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixLaysOutTheChainBehindAnObjectCreation(string endOfLine)
    {
        const string testCode = """
                                class B
                                {
                                    public int X { get; set; }

                                    public B(int a)
                                    {
                                    }

                                    public B Add(int a)
                                    {
                                        return this;
                                    }

                                    public void M()
                                    {
                                        var x = new B
                                            {|RH5124:(|}1+2).Add(3+4)
                                                 .Add(5);
                                        var y = new B
                                            {|RH5124:(|}1+2) { X = 1+2 }.Add(3+4)
                                                 .Add(5);
                                    }
                                }
                                """;
        const string resultCode = """
                                  class B
                                  {
                                      public int X { get; set; }

                                      public B(int a)
                                      {
                                      }

                                      public B Add(int a)
                                      {
                                          return this;
                                      }

                                      public void M()
                                      {
                                          var x = new B(1 + 2).Add(3 + 4)
                                                              .Add(5);
                                          var y = new B(1 + 2)
                                                  {
                                                      X = 1 + 2
                                                  }.Add(3 + 4)
                                                   .Add(5);
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out a chain with a <c>?.</c>, a <c>!</c>, and an index, one in the header of a <c>for</c>
    /// statement and in an interpolation, and one whose root is an object creation with an index or a <c>!</c> behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-005")]
    [Requirement("FMT-BREAK-099")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutAChainWithOtherLinksAndAttachedPartsInEveryPlace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c)
                                    {
                                        var a = c?.Foo
                                                     {|RH5124:(|}1+2)
                                                     .Foo(3);
                                        var b = c!.Foo
                                                     {|RH5124:(|}1+2)[0]
                                                 .Foo(3);

                                        for (var e = c.Foo
                                                         {|RH5124:(|}1)
                                                  .Foo(2); ; )
                                        {
                                        }

                                        var f = $"{c.Foo
                                                         {|RH5124:(|}1)
                                                  .Foo(2)}";
                                        var g = new C
                                            {|RH5124:(|}1)[0].Foo(1)
                                              .Foo(2);
                                        var h = new C
                                            {|RH5124:(|}1)!.Foo(1)
                                              .Foo(2);
                                    }

                                    C(int a)
                                    {
                                    }

                                    C this[int a] => this;

                                    int Get(int a) => a;

                                    C Foo(int a) => this;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void M(C c)
                                      {
                                          var a = c?.Foo(1 + 2)
                                                   .Foo(3);
                                          var b = c!.Foo(1 + 2)[0]
                                                   .Foo(3);

                                          for (var e = c.Foo(1).Foo(2); ; )
                                          {
                                          }

                                          var f = $"{c.Foo(1)
                                                      .Foo(2)}";
                                          var g = new C(1)[0].Foo(1)
                                                             .Foo(2);
                                          var h = new C(1)!.Foo(1)
                                                          .Foo(2);
                                      }

                                      C(int a)
                                      {
                                      }

                                      C this[int a] => this;

                                      int Get(int a) => a;

                                      C Foo(int a) => this;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that one application of the fix corrects every reported list of one chain, and one nested in an argument of the
    /// chain
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task OneApplicationCorrectsEveryListOfAChain(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c)
                                    {
                                        var d = c.Foo
                                                    {|RH5124:(|}1)
                                         ?.Foo
                                                 {|RH5124:(|}2)!
                                             .Foo(3);
                                        c.Foo
                                            {|RH5124:(|}c.Get
                                                 {|RH5124:(|}1+2))
                                           .Foo(3);
                                    }

                                    C(int a)
                                    {
                                    }

                                    C this[int a] => this;

                                    int Get(int a) => a;

                                    C Foo(int a) => this;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void M(C c)
                                      {
                                          var d = c.Foo(1)
                                                   ?.Foo(2)
                                                   !.Foo(3);
                                          c.Foo(c.Get(1 + 2))
                                           .Foo(3);
                                      }

                                      C(int a)
                                      {
                                      }

                                      C this[int a] => this;

                                      int Get(int a) => a;

                                      C Foo(int a) => this;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the other side of an object creation at the root: without a link behind it, with only an index behind it, and
    /// in parentheses, only its list is laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ObjectCreationThatIsNotTheRootOfAChainIsLaidOutAlone(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c)
                                    {
                                        object a = new C
                                            {|RH5124:(|}1+2);
                                        a = new C
                                            {|RH5124:(|}1+2)[3+4];
                                        a = (new C
                                                 {|RH5124:(|}1+2)).Foo(3+4)
                                              .Foo(5);
                                    }

                                    C(int a)
                                    {
                                    }

                                    C this[int a] => this;

                                    int Get(int a) => a;

                                    C Foo(int a) => this;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void M(C c)
                                      {
                                          object a = new C(1+2);
                                          a = new C(1+2)[3+4];
                                          a = (new C(1+2)).Foo(3+4)
                                                .Foo(5);
                                      }

                                      C(int a)
                                      {
                                      }

                                      C this[int a] => this;

                                      int Get(int a) => a;

                                      C Foo(int a) => this;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive between the arguments withholds the fix outside a chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-007")]
    public async Task SpecExampleCommentOrDirectiveBetweenTheArgumentsWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M
                                            {|RH5124:(|}1, // one
                                             2);
                                        M
                                            {|RH5124:(|}1, /* two */ 2);
                                        M
                                            {|RH5124:(|}1,
                                #pragma warning disable CS0168
                                             2);
                                        M
                                            {|RH5124:(|}1, 2 // two
                                            );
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
    /// Verifies the specification example: a comment inside an argument, and one between the arguments of a call in a chain, do
    /// not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-007")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentInsideAnArgumentAndInAChainKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(C c)
                                    {
                                        Run
                                            {|RH5124:(|}() =>
                                             {
                                                 // note
                                                 Console.WriteLine();
                                             });
                                        c.Foo
                                            {|RH5124:(|}1,
                                             // two
                                             2)
                                            .Foo(3, 4);
                                    }

                                    void Run(Action action)
                                    {
                                    }

                                    C Foo(int a, int b) => this;
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M(C c)
                                      {
                                          Run(() =>
                                              {
                                                  // note
                                                  Console.WriteLine();
                                              });
                                          c.Foo(1,

                                                // two
                                                2)
                                           .Foo(3, 4);
                                      }

                                      void Run(Action action)
                                      {
                                      }

                                      C Foo(int a, int b) => this;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment in front of the call or behind the list, on a line the fix changes,
    /// withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-007")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentOnALineTheFixChangesWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        /* first */ M
                                            {|RH5124:(|}1);
                                        M
                                            {|RH5124:(|}2); // second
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
    /// Verifies that a comment, a documentation comment, a directive, or disabled text in any gap of the list of a call or an
    /// attribute withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="list">The text behind the opening parenthesis, through the closing one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-007")]
    [DataRow(" /* c */)", DisplayName = "Empty list")]
    [DataRow("/* c */ 1)", DisplayName = "In front of the first argument")]
    [DataRow(" // c\n             1)", DisplayName = "Behind the opening parenthesis")]
    [DataRow("1 /* c */)", DisplayName = "Behind the last argument")]
    [DataRow("1 /* c */, 2)", DisplayName = "In front of a comma")]
    [DataRow("1, /** c */ 2)", DisplayName = "Documentation comment behind a comma")]
    [DataRow("1,\n             /// c\n             2)", DisplayName = "Documentation comment on a line of its own")]
    [DataRow("1,\n#if X\n             3,\n#endif\n             2)", DisplayName = "Disabled text")]
    [DataRow("1\n#pragma warning disable CS0168\n            )", DisplayName = "Pragma directive in front of the closing parenthesis")]
    [DataRow("1, 2, // c\n             3)", DisplayName = "Behind the second of three arguments")]
    public async Task CommentOrDirectiveInEveryGapOfTheListWithholdsTheFix(string list)
    {
        var testCode = CreateListSource(list);

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that no fix is offered where the formatter refuses what the fix formats: a comment in front of the parenthesis
    /// of a nested list, one behind an operator of an argument, and either anywhere in a chain the fix lays out
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-007")]
    [Requirement("SHARED-FIX-010")]
    public async Task CodeTheFormatterRefusesWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c, int a, int b)
                                    {
                                        Get
                                            {|RH5124:(|}F // c
                                                 {|RH5124:(|}1));
                                        Get
                                            {|RH5124:(|}a + // why
                                                 b);
                                        c.Foo
                                            {|RH5124:(|}1)
                                         .Foo(a + // why
                                              b);
                                        c.Foo
                                            {|RH5124:(|}1)
                                         .Foo // c
                                              {|RH5124:(|}2);
                                    }

                                    int F(int a) => a;

                                    int Get(int a) => a;

                                    C Foo(int a) => this;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a comment behind an argument of a chain, on a line the fix changes, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-007")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnALineTheFixOfAChainChangesWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(C c)
                                    {
                                        c.Foo
                                            {|RH5124:(|}1) // one
                                         .Foo(3);
                                    }

                                    C(int a)
                                    {
                                    }

                                    C this[int a] => this;

                                    int Get(int a) => a;

                                    C Foo(int a) => this;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that one application leaves nothing for the rules that report the first argument, arguments that share a line,
    /// the columns, the closing parenthesis, and the commas of an argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("SHARED-FIX-004")]
    public async Task FixLeavesNothingForTheOtherArgumentListRules()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M
                                            {|RH5124:(|}1
                                             , 2);
                                        M
                                            {|RH5124:(|}
                                             1, 2
                                            );
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            2);
                                          M(1, 2);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, "\n");

        await VerifyIsCleanAsync<RH5101FirstArgumentShouldBeOnSameLineAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5203MultiLineArgumentsShouldBeAlignedAnalyzer>(resultCode);
    }

    /// <summary>
    /// Verifies that Fix All corrects the list that has a fix and leaves the two behind it, whose fix a comment withholds,
    /// reported and as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-004")]
    [Requirement("RH5124-006")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllKeepsTheListsWhoseFixIsWithheld(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M
                                            {|RH5124:(|}1, 2);
                                        M
                                            {|RH5124:(|}1); // two
                                        M // three
                                            {|RH5124:(|}3);
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1, 2);
                                          M
                                              {|RH5124:(|}1); // two
                                          M // three
                                              {|RH5124:(|}3);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    #endregion // Tests

    #region Properties

    /// <summary>
    /// The gaps with every kind of comment and directive between the name and the opening parenthesis
    /// </summary>
    private static IEnumerable<TestDataRow<string>> GapsInFrontOfTheParenthesis
    {
        get
        {
            yield return new TestDataRow<string>(" // c\n            ")
                         {
                             DisplayName = "Line comment behind the name"
                         };
            yield return new TestDataRow<string>(" /* c */\n            ")
                         {
                             DisplayName = "Block comment behind the name"
                         };
            yield return new TestDataRow<string>("\n            // c\n            ")
                         {
                             DisplayName = "Line comment on a line of its own"
                         };
            yield return new TestDataRow<string>("\n            /* c */\n            ")
                         {
                             DisplayName = "Block comment on a line of its own"
                         };
            yield return new TestDataRow<string>("\n\n            // c\n\n            ")
                         {
                             DisplayName = "Comment between blank lines"
                         };
            yield return new TestDataRow<string>("\n            /* c */ ")
                         {
                             DisplayName = "Block comment in front of the token"
                         };
            yield return new TestDataRow<string>(" // c\n            /* a\n b */ ")
                         {
                             DisplayName = "Comment that spans lines below a line comment"
                         };
            yield return new TestDataRow<string>(" /* a\n b */\n            ")
                         {
                             DisplayName = "Line break behind a comment that spans lines"
                         };
            yield return new TestDataRow<string>(" /* a\n b */ // c\n            ")
                         {
                             DisplayName = "Line comment behind a comment that spans lines"
                         };
            yield return new TestDataRow<string>("\n            /* a\n b */ /* c */ ")
                         {
                             DisplayName = "Comment that spans lines on a later line, with another one behind it"
                         };
            yield return new TestDataRow<string>("\n#pragma warning disable CS0168\n            ")
                         {
                             DisplayName = "Pragma directive"
                         };
            yield return new TestDataRow<string>("\n#nullable disable\n            ")
                         {
                             DisplayName = "Nullable directive"
                         };
            yield return new TestDataRow<string>("\n#region r\n#endregion\n            ")
                         {
                             DisplayName = "Region directives"
                         };
            yield return new TestDataRow<string>("\n#if X\n            (2)\n#endif\n            ")
                         {
                             DisplayName = "Disabled text"
                         };
            yield return new TestDataRow<string>("\n#if !X\n#endif\n            ")
                         {
                             DisplayName = "Conditional directives without disabled text"
                         };
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates a source with a call and an attribute that hold the given text between the name and the opening parenthesis
    /// </summary>
    /// <param name="gap">The text in front of the opening parenthesis</param>
    /// <param name="isReported">Whether both parentheses are marked as reported</param>
    /// <returns>The source with markup</returns>
    private static string CreateGapSource(string gap, bool isReported)
    {
        var parenthesis = isReported
                              ? "{|RH5124:(|}"
                              : "(";

        return $"using System;\n\nclass C\n{{\n    void M()\n    {{\n        Foo{gap}{parenthesis}1);\n    }}\n\n    [A{gap}{parenthesis}1)]\n    void Foo(int a)\n    {{\n    }}\n}}\n\nclass A : Attribute\n{{\n    public A(int a)\n    {{\n    }}\n}}\n";
    }

    /// <summary>
    /// Creates a source with a call and an attribute whose opening parenthesis starts a line and is followed by the given text
    /// </summary>
    /// <param name="list">The text behind the opening parenthesis, through the closing one</param>
    /// <returns>The source with markup</returns>
    private static string CreateListSource(string list)
    {
        return $"using System;\n\nclass C\n{{\n    void M()\n    {{\n        Foo\n            {{|RH5124:(|}}{list};\n    }}\n\n    [A\n            {{|RH5124:(|}}{list}]\n    void Foo(params int[] values)\n    {{\n    }}\n}}\n\nclass A : Attribute\n{{\n    public A(params int[] values)\n    {{\n    }}\n}}\n";
    }

    /// <summary>
    /// Verifies that another analyzer reports nothing on a source
    /// </summary>
    /// <typeparam name="TOther">The other analyzer</typeparam>
    /// <param name="source">The source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyIsCleanAsync<TOther>(string source)
        where TOther : DiagnosticAnalyzer, new()
    {
        var test = new CSharpAnalyzerVerifierTest<TOther>
                   {
                       TestCode = source,
                       ReferenceAssemblies = TestReferenceAssemblies.Value
                   };

        await test.RunAsync(CancellationToken.None);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                [A
                                    {|#0:(|}1+2,
                                     3)]
                                class C
                                {
                                    void N()
                                    {
                                        M
                                            {|#1:(|}1);
                                        M
                                            {|#2:(|});
                                        this.Foo
                                            {|#3:(|}1+2)
                                            .Foo(3);
                                    }

                                    void M(params int[] values)
                                    {
                                    }

                                    C Foo(int a) => this;
                                }

                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [A(1+2,
                                    3)]
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1);
                                         M();
                                         this.Foo(1 + 2)
                                             .Foo(3);
                                     }

                                     void M(params int[] values)
                                     {
                                     }

                                     C Foo(int a) => this;
                                 }

                                 class A : Attribute
                                 {
                                     public A(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}