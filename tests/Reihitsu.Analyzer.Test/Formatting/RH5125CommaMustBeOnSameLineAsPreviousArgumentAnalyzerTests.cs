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
/// Test methods for <see cref="RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer"/> and <see cref="RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzerTests : BatchCodeFixTestsBase<RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer, RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: every comma below the argument in front of it is reported in the argument list of
    /// every construct the requirement names, alone on its line, in front of the next argument, touching it, and below an
    /// argument that spans lines, and one behind its argument is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-001")]
    [Requirement("RH5125-003")]
    public async Task SpecExampleCommaBelowItsArgumentIsReportedForEveryOwner()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                [AttributeUsage(AttributeTargets.All
                                                {|RH5125:,|} AllowMultiple = true)]
                                class C : Attribute
                                {
                                    C(int a, int b)
                                    {
                                    }

                                    C()
                                        : this(1
                                               {|RH5125:,|} 2)
                                    {
                                    }

                                    void M(Action<int, Action> run)
                                    {
                                        Foo(1
                                            {|RH5125:,|} 2
                                            {|RH5125:,|}3);
                                        run(1,
                                            () =>
                                            {
                                            });
                                        Bar(() =>
                                            {
                                            }
                                            {|RH5125:,|} 1);

                                        var a = new Version(1
                                                            {|RH5125:,|}
                                                            2);
                                        Version b = new(1
                                                        {|RH5125:,|} 2);
                                        Dictionary<string, int> c = [with(4
                                                                          {|RH5125:,|} null)];
                                    }

                                    void Foo(int a, int b, int c)
                                    {
                                    }

                                    void Bar(Action a, int b)
                                    {
                                    }
                                }

                                class B(int a, int b)
                                {
                                }

                                class D() : B(1
                                              {|RH5125:,|} 2);
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: commas of a parameter list, a tuple, an initializer, an index, and an array type
    /// that start a line are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-001")]
    public async Task SpecExampleCommasOfOtherConstructsAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a
                                           , int[,] grid)
                                    {
                                        var b = (1
                                                 , 2);
                                        int[] c = {
                                                      1
                                                      , 2
                                                  };
                                        var d = grid[1
                                                     , 2];
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a comma that starts a line is not reported in an attribute list, a type parameter and a type argument
    /// list, a base list, a collection expression, a list pattern, a positional pattern, a tuple type, an enum, a switch
    /// expression, a field declaration, and a lambda parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-001")]
    public async Task CommaOfEveryOtherListIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                [Serializable
                                 , Obsolete]
                                class C<T
                                        , U> : List<T>
                                               , IDisposable
                                {
                                    int _a
                                        , _b;

                                    public void Dispose()
                                    {
                                        Dictionary<int
                                                   , int> a = null;
                                        int[] b = [1
                                                   , 2];
                                        var c = b is [1
                                                      , 2];
                                        var d = (1, 2) is (1
                                                           , 2);
                                        (int
                                         , int) e = (1, 2);
                                        var f = _a switch
                                                {
                                                    1 => 1
                                                    , _ => _b
                                                };
                                        Func<int, int, int> g = (x
                                                                 , y) => x;
                                    }
                                }

                                enum E
                                {
                                    A
                                    , B
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a syntax error anywhere in the file suppresses the report, and the same comma is
    /// reported once the error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-001")]
    [Requirement("SHARED-JOIN-002")]
    public async Task SpecExampleCommaInAFileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 class C
                                 {
                                     int _broken = ;

                                     void M()
                                     {
                                         Foo(1
                                             , 2);
                                     }

                                     void Foo(int a, int b)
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
                                            Foo(1
                                                {|RH5125:,|} 2);
                                        }

                                        void Foo(int a, int b)
                                        {
                                        }
                                    }
                                    """;

        await Verify(withError, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(withoutError);
    }

    /// <summary>
    /// Verifies the specification example: a comma below a comment or a directive is reported without a fix, and one behind a
    /// comment that starts on the line of its argument is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-002")]
    [Requirement("RH5125-005")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task SpecExampleCommentOrDirectiveInFrontOfTheCommaIsReportedWithoutFix()
    {
        const string testCode = """
                                using System;

                                [AttributeUsage(AttributeTargets.All // all
                                                {|RH5125:,|} AllowMultiple = true)]
                                class C : Attribute
                                {
                                    void M()
                                    {
                                        Foo(1 // one
                                            {|RH5125:,|} 2);
                                        Foo(1
                                            /* one */ {|RH5125:,|} 2);
                                        Foo(1
                                            /* o
                                            ne */ {|RH5125:,|} 2);
                                        Foo(1 /* o
                                            ne */ , 2);
                                        Foo(1
                                #if X
                                            , 3);
                                #else
                                            {|RH5125:,|} 2);
                                #endif
                                        Foo(1 /* one */, 2);
                                    }

                                    void Foo(int a, int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the comma of the branch the build compiles is reported in a build that defines the symbol, and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-002")]
    [Requirement("RH5125-005")]
    [Requirement("SHARED-DIAG-008")]
    public async Task ConditionalDirectiveInTheGapIsJudgedInTheBuildThatDefinesTheSymbol()
    {
        const string testCode = """
                                using System;

                                [AttributeUsage(AttributeTargets.All // all
                                                {|RH5125:,|} AllowMultiple = true)]
                                class C : Attribute
                                {
                                    void M()
                                    {
                                        Foo(1 // one
                                            {|RH5125:,|} 2);
                                        Foo(1
                                            /* one */ {|RH5125:,|} 2);
                                        Foo(1
                                            /* o
                                            ne */ {|RH5125:,|} 2);
                                        Foo(1 /* o
                                            ne */ , 2);
                                        Foo(1
                                #if X
                                            {|RH5125:,|} 3);
                                #else
                                            , 2);
                                #endif
                                        Foo(1 /* one */, 2);
                                    }

                                    void Foo(int a, int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "X");
    }

    /// <summary>
    /// Verifies that every kind of comment and directive, on every line of the gap, leaves the comma of a call and of an
    /// attribute reported, and that no code fix is offered
    /// </summary>
    /// <param name="gap">The text between the first argument and the comma</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-002")]
    [Requirement("RH5125-005")]
    [DynamicData(nameof(GapsInFrontOfTheComma))]
    public async Task EveryKindOfTriviaInFrontOfTheCommaIsReportedWithoutFix(string gap)
    {
        var testCode = CreateGapSource(gap, true);

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a comma that starts a line leaves it reported without a code fix, in
    /// every documentation mode
    /// </summary>
    /// <param name="gap">The text between the first argument and the comma</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-002")]
    [Requirement("RH5125-005")]
    [DataRow(" /** c */\n            ", DisplayName = "Delimited, behind the name")]
    [DataRow("\n            /** c */\n            ", DisplayName = "Delimited, on a line of its own")]
    [DataRow("\n            /** c */ ", DisplayName = "Delimited, in front of the token")]
    [DataRow("\n            /** a\n * b */ ", DisplayName = "Delimited, spans lines, on a later line")]
    [DataRow(" /// c\n            ", DisplayName = "Single-line, behind the name")]
    [DataRow("\n            /// c\n            ", DisplayName = "Single-line, on a line of its own")]
    public async Task DocumentationCommentInFrontOfTheCommaIsReportedWithoutFixInEveryDocumentationMode(string gap)
    {
        var testCode = CreateGapSource(gap, true);

        foreach (var documentationMode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
        {
            await VerifyNoCodeFixIsOffered(testCode, documentationMode);
            await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode), documentationMode);
        }
    }

    /// <summary>
    /// Verifies that a comma is not reported when no line break, or only one in the text of a comment, separates it from its
    /// argument, in every documentation mode
    /// </summary>
    /// <param name="gap">The text between the first argument and the comma</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-001")]
    [Requirement("RH5125-002")]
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
    public async Task CommaThatNoLineBreakOutsideACommentSeparatesFromItsArgumentIsNotReported(string gap)
    {
        await VerifyInEveryDocumentationMode(CreateGapSource(gap, false));
    }

    /// <summary>
    /// Verifies the specification example: the list gets one argument per line under the first one, every argument keeps its
    /// code, and an opening parenthesis that starts a line keeps its place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixLaysOutTheArgumentList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1+2
                                            {|RH5125:,|} 3, 4);
                                        M(
                                            1
                                            {|RH5125:,|}2
                                            {|RH5125:,|}
                                                3
                                        );
                                        M
                                            (1
                                             {|RH5125:,|} 2);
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
                                            3,
                                            4);
                                          M(1,
                                            2,
                                            3);
                                          M
                                              (1,
                                               2);
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 3);
    }

    /// <summary>
    /// Verifies the specification example: the list stands on one line in the header of a <c>for</c> statement and in a tuple,
    /// and gets one argument per line in an index
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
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
                                        for (var i = F(1
                                                       {|RH5125:,|} 2); i < 3; i++)
                                        {
                                        }

                                        var t = (F(1
                                                   {|RH5125:,|} 2), 3);
                                        var u = xs[F(1
                                                     {|RH5125:,|} 2)];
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
    /// Verifies the specification example: the argument list of an attribute is laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixLaysOutAnAttributeArgumentList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [AttributeUsage(AttributeTargets.Class|AttributeTargets.Struct
                                    {|RH5125:,|} AllowMultiple = true, Inherited = false)]
                                class A : Attribute
                                {
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  [AttributeUsage(AttributeTargets.Class|AttributeTargets.Struct,
                                                  AllowMultiple = true,
                                                  Inherited = false)]
                                  class A : Attribute
                                  {
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a lambda in front of the comma stays, one behind it moves with its first token and
    /// keeps its code, and one that would land left of its statement is formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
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
                                        Do(x =>
                                           {
                                               int  y = x;
                                               Console.WriteLine(y);
                                           }
                                           {|RH5125:,|} 1);
                                        Run(1
                                            {|RH5125:,|} x =>
                                              {
                                                  int  y = x;
                                                  Console.WriteLine(y);
                                              });
                                        Run(1
                                            {|RH5125:,|} x =>
                                        {
                                            int  y = x;
                                            Console.WriteLine(y);
                                        });
                                    }

                                    void Do(Action<int> a, int b)
                                    {
                                    }

                                    void Run(int a, Action<int> b)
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
                                          Do(x =>
                                             {
                                                 int  y = x;
                                                 Console.WriteLine(y);
                                             },
                                             1);
                                          Run(1,
                                              x =>
                                              {
                                                  int  y = x;
                                                  Console.WriteLine(y);
                                              });
                                          Run(1,
                                              x =>
                                              {
                                                  int y = x;

                                                  Console.WriteLine(y);
                                              });
                                      }

                                      void Do(Action<int> a, int b)
                                      {
                                      }

                                      void Run(int a, Action<int> b)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that one application corrects the whole list, whether its first, its middle, its last, or every comma starts a
    /// line
    /// </summary>
    /// <param name="arguments">The arguments, with every reported comma marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-003")]
    [Requirement("RH5125-004")]
    [DataRow("1\n          {|RH5125:,|} 2, 3, 4", DisplayName = "First comma")]
    [DataRow("1, 2\n          {|RH5125:,|} 3, 4", DisplayName = "Middle comma")]
    [DataRow("1, 2, 3\n          {|RH5125:,|} 4", DisplayName = "Last comma")]
    [DataRow("1\n          {|RH5125:,|} 2, 3\n          {|RH5125:,|} 4", DisplayName = "First and last comma")]
    [DataRow("1\n          {|RH5125:,|} 2\n          {|RH5125:,|} 3\n          {|RH5125:,|} 4", DisplayName = "Every comma")]
    public async Task OneApplicationToAnyCommaCorrectsEveryComma(string arguments)
    {
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            2,
                                            3,
                                            4);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """;

        var testCode = $"class C\n{{\n    void N()\n    {{\n        M({arguments});\n    }}\n\n    void M(params object[] values)\n    {{\n    }}\n}}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
        }
    }

    /// <summary>
    /// Verifies that the fix lays out the argument list of every owner, whatever column the comma stands in, and that each
    /// argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheListOfEveryOwner(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class B(params object[] values)
                                {
                                }

                                class D() : B(1+2
                                              {|RH5125:,|} 2);

                                class C : B
                                {
                                    C(int a, int b)
                                    {
                                    }

                                    C()
                                        : this(1+2
                                           {|RH5125:,|} 2)
                                    {
                                    }

                                    C(int a)
                                        : base(a
                                                 {|RH5125:,|} 2)
                                    {
                                    }

                                    void M(Func<int, int, int> f)
                                    {
                                        var a = new B(1+2
                                          {|RH5125:,|} 2);
                                        B b = new(1+2
                                                        {|RH5125:,|} 2);
                                        Dictionary<string, int> c = [with(4
                                                                     {|RH5125:,|} null)];
                                        var d = (f ?? f)(1+2
                                                         {|RH5125:,|} 2);
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;
                                  using System.Collections.Generic;

                                  class B(params object[] values)
                                  {
                                  }

                                  class D() : B(1+2,
                                                2);

                                  class C : B
                                  {
                                      C(int a, int b)
                                      {
                                      }

                                      C()
                                          : this(1+2,
                                                 2)
                                      {
                                      }

                                      C(int a)
                                          : base(a,
                                                 2)
                                      {
                                      }

                                      void M(Func<int, int, int> f)
                                      {
                                          var a = new B(1+2,
                                                        2);
                                          B b = new(1+2,
                                                    2);
                                          Dictionary<string, int> c = [with(4,
                                                                            null)];
                                          var d = (f ?? f)(1+2,
                                                           2);
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line in front of the comma goes with the line break, and one between the comma and the argument
    /// behind it stays, as the formatter keeps it there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [Requirement("FMT-BREAK-012")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlankLineInFrontOfTheCommaGoesAndOneBehindItStays(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1

                                          {|RH5125:,|} 2);
                                        M(1
                                          {|RH5125:,|}

                                          2);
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
                                          M(1,

                                            2);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument behind the comma moves as one piece: a brace that was not under the first token keeps its
    /// offset, one that lands exactly in the column of the statement keeps its code, and so does an argument that moves to the
    /// right
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ArgumentBehindTheCommaKeepsItsCodeAndItsOffset(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        Run(1
                                            {|RH5125:,|} x =>
                                            {
                                                int  y = x;
                                                System.Console.WriteLine(y);
                                            });
                                        Run(1
                                            {|RH5125:,|} x =>
                                          {
                                              int  y = x;
                                              System.Console.WriteLine(y);
                                          });
                                        Run(1
                                  {|RH5125:,|} x =>
                                    {
                                        int  y = x;
                                        System.Console.WriteLine(y);
                                    });
                                    }

                                    void Run(int a, System.Action<int> action)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          Run(1,
                                              x =>
                                            {
                                                int  y = x;
                                                System.Console.WriteLine(y);
                                            });
                                          Run(1,
                                              x =>
                                          {
                                              int  y = x;
                                              System.Console.WriteLine(y);
                                          });
                                          Run(1,
                                              x =>
                                              {
                                                  int  y = x;
                                                  System.Console.WriteLine(y);
                                              });
                                      }

                                      void Run(int a, System.Action<int> action)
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
    [Requirement("RH5125-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ArgumentBehindTheCommaIsFormattedWhenItsBraceLandsLeftOfTheStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        Run(1
                                            {|RH5125:,|} x =>
                                         {
                                             int  y = x;
                                             System.Console.WriteLine(y);
                                         });
                                    }

                                    void Run(int a, System.Action<int> action)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          Run(1,
                                              x =>
                                              {
                                                  int y = x;

                                                  System.Console.WriteLine(y);
                                              });
                                      }

                                      void Run(int a, System.Action<int> action)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a verbatim, a raw, and an interpolated string over several lines in front of and behind the comma keep
    /// their value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheValueOfStringLiterals(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    void N()
                                    {
                                        M(@"a // b
                                  c"
                                          {|RH5125:,|} 1+2);
                                        M(1+2
                                          {|RH5125:,|} @"a
                                  /* c */");
                                        M(1
                                          {|RH5125:,|} """
                                            a /* b */
                                              c
                                            """
                                          {|RH5125:,|} $"""
                                              {1+2}
                                             d
                                             """);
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
                                          M(1+2,
                                            @"a
                                    /* c */");
                                          M(1,
                                            """
                                            a /* b */
                                              c
                                            """,
                                            $"""
                                              {1+2}
                                             d
                                             """);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 3);
    }

    /// <summary>
    /// Verifies nested lists: each list is corrected by its own fix, and the arguments of the nested list stay aligned
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-003")]
    [Requirement("RH5125-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task EveryCommaOfNestedListsIsCorrected(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(M(1+2
                                            {|RH5125:,|} 2)
                                          {|RH5125:,|} 3);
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
                                              2),
                                            3);
                                      }

                                      int M(params object[] values) => 0;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a nested list leaves the list around it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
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
                                        M(M(1
                                            {|RH5125:,|} 2), 3+4);
                                    }

                                    int M(params object[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(M(1,
                                              2), 3+4);
                                      }

                                      int M(params object[] values) => 0;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a list inside a member-access chain changes only the list, and the chain keeps its lines and
    /// its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixInsideAChainLeavesTheChainAsWritten(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1
                                          {|RH5125:,|} 2)
                                            .M(3+4, 5)
                                            .M(6, 7);
                                    }

                                    C M(int a, int b) => this;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            2)
                                              .M(3+4, 5)
                                              .M(6, 7);
                                      }

                                      C M(int a, int b) => this;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix changes only the reported list: the code in front of it, behind it, and in other statements stays
    /// as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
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
                                        int  a = 1+M(1+2
                                               {|RH5125:,|} 3)+2;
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
    /// Verifies that the fix lays out a list in the hole of an interpolated string
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutAListInAnInterpolation(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M($"a {M(1
                                                 {|RH5125:,|} 2)} b");
                                    }

                                    int M(params object[] values) => 0;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M($"a {M(1,
                                                   2)} b");
                                      }

                                      int M(params object[] values) => 0;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive between the arguments, or in front of an opening
    /// parenthesis that starts a line, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-005")]
    public async Task SpecExampleCommentOrDirectiveBetweenTheArgumentsWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1
                                          {|RH5125:,|} /* two */ 2, 3);
                                        M(1
                                          {|RH5125:,|} 2, // two
                                          3);
                                        M(1
                                          {|RH5125:,|} 2
                                #pragma warning disable CS0168
                                          {|RH5125:,|} 3);
                                        M(1
                                          {|RH5125:,|} 2 // two
                                          );
                                        M
                                            // note
                                            (1
                                             {|RH5125:,|} 2);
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
    /// Verifies the specification example: comments, a directive, and disabled text inside an argument do not withhold the fix
    /// and stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentsAndADirectiveInsideAnArgumentKeepTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Run(() =>
                                            {
                                                // note
                                                int  a = 1;
                                #if DEBUG
                                                Console.Write(a);
                                #endif
                                                Console.WriteLine(a); // done
                                            }
                                            {|RH5125:,|} 1);
                                    }

                                    void Run(Action action, int a)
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
                                          Run(() =>
                                              {
                                                  // note
                                                  int  a = 1;
                                  #if DEBUG
                                                  Console.Write(a);
                                  #endif
                                                  Console.WriteLine(a); // done
                                              },
                                              1);
                                      }

                                      void Run(Action action, int a)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the name, on a line the fix does not change, does not withhold the
    /// fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentBehindTheInvokedNameKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M // note
                                            (1
                                             {|RH5125:,|} 2);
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
                                          M // note
                                              (1,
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
    /// Verifies the specification example: a comment behind the list, in front of the call, and behind the name on a line the
    /// fix changes withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentOnALineTheFixChangesWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1
                                          {|RH5125:,|} 2); // sum
                                        /* first */ M(1
                                                      {|RH5125:,|} 2);
                                        M /* note */ (1
                                                      {|RH5125:,|} 2);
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
    [Requirement("RH5125-005")]
    [DataRow("/* c */ 1\n             {|RH5125:,|} 2)", DisplayName = "In front of the first argument")]
    [DataRow(" // c\n             1\n             {|RH5125:,|} 2)", DisplayName = "Behind the opening parenthesis")]
    [DataRow("1\n             {|RH5125:,|} /** c */ 2)", DisplayName = "Documentation comment behind the reported comma")]
    [DataRow("1\n             {|RH5125:,|}\n             /// c\n             2)", DisplayName = "Documentation comment on a line of its own")]
    [DataRow("1 /* c */, 2\n             {|RH5125:,|} 3)", DisplayName = "In front of another comma")]
    [DataRow("1\n             {|RH5125:,|} 2, 3 /* c */)", DisplayName = "In front of the closing parenthesis")]
    [DataRow("1\n             {|RH5125:,|}\n#if X\n             3,\n#endif\n             2)", DisplayName = "Disabled text")]
    [DataRow("1\n             {|RH5125:,|} 2\n#pragma warning disable CS0168\n            )", DisplayName = "Pragma directive in front of the closing parenthesis")]
    public async Task CommentOrDirectiveInEveryOtherGapOfTheListWithholdsTheFix(string list)
    {
        var testCode = CreateListSource(list);

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that no fix is offered where the formatter refuses the list: a comment behind an operator of an argument, and
    /// one in front of the parenthesis of a nested list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-005")]
    [Requirement("SHARED-FIX-010")]
    public async Task ArgumentTheFormatterRefusesWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        M(a + // why
                                          b
                                          {|RH5125:,|} 1);
                                        M(1
                                          {|RH5125:,|} M // c
                                                (2));
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that Fix All corrects the list that has a fix and leaves the two behind it, whose fix a comment withholds,
    /// reported and as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [Requirement("RH5125-005")]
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
                                        M(1
                                          {|RH5125:,|} 2);
                                        M(1
                                          {|RH5125:,|} 2); // two
                                        M(1
                                          {|RH5125:,|} /* three */ 2);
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
                                          M(1
                                            {|RH5125:,|} 2); // two
                                          M(1
                                            {|RH5125:,|} /* three */ 2);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that one application leaves nothing for the rules that report the first argument, arguments that share a line,
    /// the columns, and the closing parenthesis of an argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-004")]
    [Requirement("SHARED-FIX-004")]
    public async Task FixLeavesNothingForTheOtherArgumentListRules()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            1
                                            {|RH5125:,|} 2, 3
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
                                            2,
                                            3);
                                      }

                                      void M(params object[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, "\n");

        await VerifyIsCleanAsync<RH5101FirstArgumentShouldBeOnSameLineAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5203MultiLineArgumentsShouldBeAlignedAnalyzer>(resultCode);
    }

    #endregion // Tests

    #region Properties

    /// <summary>
    /// The gaps with every kind of comment and directive between the argument and the comma
    /// </summary>
    private static IEnumerable<TestDataRow<string>> GapsInFrontOfTheComma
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
            yield return new TestDataRow<string>("\n#if X\n            , 2)\n#endif\n            ")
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
    /// Creates a source with a call and an attribute that hold the given text between their first argument and the comma
    /// </summary>
    /// <param name="gap">The text in front of the comma</param>
    /// <param name="isReported">Whether both commas are marked as reported</param>
    /// <returns>The source with markup</returns>
    private static string CreateGapSource(string gap, bool isReported)
    {
        var comma = isReported
                        ? "{|RH5125:,|}"
                        : ",";

        return $"using System;\n\nclass C\n{{\n    void M()\n    {{\n        Foo(1{gap}{comma} 2);\n    }}\n\n    [A(1{gap}{comma} 2)]\n    void Foo(params int[] values)\n    {{\n    }}\n}}\n\nclass A : Attribute\n{{\n    public A(params int[] values)\n    {{\n    }}\n}}\n";
    }

    /// <summary>
    /// Creates a source with a call and an attribute whose opening parenthesis is followed by the given text
    /// </summary>
    /// <param name="list">The text behind the opening parenthesis, through the closing one</param>
    /// <returns>The source with markup</returns>
    private static string CreateListSource(string list)
    {
        return $"using System;\n\nclass C\n{{\n    void M()\n    {{\n        Foo({list};\n    }}\n\n    [A({list}]\n    void Foo(params int[] values)\n    {{\n    }}\n}}\n\nclass A : Attribute\n{{\n    public A(params int[] values)\n    {{\n    }}\n}}\n";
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

                                [A(1+2
                                     {|#0:,|} 3)]
                                class C
                                {
                                    void N()
                                    {
                                        M(1
                                          {|#1:,|} 2, 3+4);
                                        M(1
                                      {|#2:,|} M(2
                                           {|#3:,|} 3));
                                    }

                                    int M(params int[] values) => 0;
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
                                         M(1,
                                           2,
                                           3+4);
                                         M(1,
                                           M(2,
                                             3));
                                     }

                                     int M(params int[] values) => 0;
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
                                  Diagnostics(RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}