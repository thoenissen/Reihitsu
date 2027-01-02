using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer"/> and <see cref="RH5126FirstAttributeArgumentShouldBeOnSameLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzerTests : BatchCodeFixTestsBase<RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer, RH5126FirstAttributeArgumentShouldBeOnSameLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a positional and a named first argument below the opening parenthesis are
    /// reported, with one and with several arguments and behind a blank line, and a first argument on the line of the
    /// parenthesis and a list without arguments are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-001")]
    [Requirement("RH5126-003")]
    public async Task FirstArgumentBelowTheOpeningParenthesisIsReported()
    {
        const string testCode = """
                                using System;

                                [assembly: A(
                                    {|RH5126:1|})]

                                [A(
                                    {|RH5126:P = 1|})]
                                class C
                                {
                                    [A(
                                        {|RH5126:1|},
                                        2)]
                                    [A(1,
                                       2)]
                                    [A(
                                      )]
                                    void M([A(
                                               {|RH5126:1|})] int a)
                                    {
                                        Func<int, int> f = [A(

                                                               {|RH5126:1|})] (x) => x;
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that the first argument is reported whatever the attribute stands on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-001")]
    public async Task FirstArgumentIsReportedOnEveryTarget()
    {
        const string testCode = """
                                using System;

                                [assembly: A(
                                            {|RH5126:1|}, 2)]
                                [module: A(
                                            {|RH5126:1|}, 2)]

                                [A(
                                            {|RH5126:1|}, 2)]
                                class C<[A(
                                            {|RH5126:1|}, 2)] T>
                                {
                                    [A(
                                            {|RH5126:1|}, 2)]
                                    int _f;

                                    [A(
                                            {|RH5126:1|}, 2)]
                                    C([A(
                                            {|RH5126:1|}, 2)] int a)
                                    {
                                        _f = a;
                                    }

                                    int P
                                    {
                                        [A(
                                            {|RH5126:1|}, 2)]
                                        get;
                                        [param: A(
                                            {|RH5126:1|}, 2)]
                                        set;
                                    }

                                    [return: A(
                                            {|RH5126:1|}, 2)]
                                    int M(int a)
                                    {
                                        Func<int, int> f = [A(
                                            {|RH5126:1|}, 2)] (x) => x;

                                        return L(f(a));

                                        [A(
                                            {|RH5126:1|}, 2)]
                                        int L(int b) => b + _f;
                                    }
                                }

                                [A(
                                            {|RH5126:1|}, 2)]
                                enum E
                                {
                                    [A(
                                            {|RH5126:1|}, 2)]
                                    X
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that the diagnostic covers the whole first argument, the name in front of a colon or an equals sign and
    /// every line of the argument included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-001")]
    [Requirement("RH5126-003")]
    public async Task WholeFirstArgumentIsReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:values: new object[] { 1 }|},
                                        P = 2)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:P
                                            = 1|})]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[]
                                        {
                                            1
                                        }|})]
                                    void M3()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that a first argument that starts on the line of the opening parenthesis is not reported when it spans
    /// lines or a list nested in it has its first argument on a later line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-001")]
    public async Task LineBreakInsideTheFirstArgumentIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(P =
                                        1)]
                                    void M1()
                                    {
                                    }

                                    [A(nameof(
                                        C))]
                                    void M2()
                                    {
                                    }

                                    [A(1 +
                                       2,
                                       3)]
                                    void M3()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that the first argument of a call, an object creation, and a constructor initializer and the first
    /// parameter of a method are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-001")]
    public async Task FirstElementOfOtherListsIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    C(
                                        int a)
                                    {
                                    }

                                    C()
                                        : this(
                                            1)
                                    {
                                    }

                                    C M(
                                        int a)
                                    {
                                        M(
                                            1);

                                        return new C(
                                            a);
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies the specification example: a first argument behind a comment or a directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-002")]
    public async Task CommentOrDirectiveBehindTheOpeningParenthesisPreventsTheReport()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A( // c
                                        1)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        /* c */
                                        1)]
                                    void M2()
                                    {
                                    }

                                    [A(
                                #pragma warning disable CS0168
                                        1)]
                                    void M3()
                                    {
                                    }

                                    [A(/* c */ 1, 2)]
                                    void M4()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that every kind of comment and directive between the opening parenthesis and the first argument keeps
    /// the argument from being reported, in every documentation mode
    /// </summary>
    /// <param name="list">The argument list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-002")]
    [DynamicData(nameof(ListsWithTriviaBehindTheOpeningParenthesis))]
    public async Task EveryKindOfTriviaBehindTheOpeningParenthesisPreventsTheReport(string list)
    {
        await VerifyInEveryDocumentationMode(AttributeArgumentListSources.CreateListSource(list));
    }

    /// <summary>
    /// Verifies that a first argument between an <c>#if</c> and its <c>#endif</c> is not reported in the build that
    /// compiles it, and neither is the argument behind the group in the build that excludes it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-002")]
    public async Task FirstArgumentInsideAConditionalGroupIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                #if X
                                        1,
                                #endif
                                        2)]
                                    void M1()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await VerifyWithPreprocessorSymbols(AttributeArgumentListSources.WithAttributeDeclaration(testCode), "X");
    }

    /// <summary>
    /// Verifies the specification example: a list on one line, one with an argument per line, one whose arguments also
    /// share a line, and one with its closing parenthesis on a line of its own are laid out, and each argument keeps
    /// its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheArgumentList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|})]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|}, 2)]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1+2|},
                                        P = 3)]
                                    void M3()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|}, 2,
                                        3)]
                                    void M4()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|}
                                      )]
                                    void M5()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1)]
                                      void M1()
                                      {
                                      }

                                      [A(1, 2)]
                                      void M2()
                                      {
                                      }

                                      [A(1+2,
                                         P = 3)]
                                      void M3()
                                      {
                                      }

                                      [A(1,
                                         2,
                                         3)]
                                      void M4()
                                      {
                                      }

                                      [A(1)]
                                      void M5()
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      5);
    }

    /// <summary>
    /// Verifies the specification example: an argument that spans lines keeps its code and moves as one piece, and a
    /// line break that formatting joins is joined
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixMovesAnArgumentThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:"a"+
                                            "b"|})]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[]
                                        {
                                            1+2,
                                            3
                                        }|},
                                        4)]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:int
                                            .MaxValue|}, 1+2)]
                                    void M3()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A("a"+
                                             "b")]
                                      void M1()
                                      {
                                      }

                                      [A(new[]
                                         {
                                             1+2,
                                             3
                                         },
                                         4)]
                                      void M2()
                                      {
                                      }

                                      [A(int.MaxValue, 1+2)]
                                      void M3()
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      3);
    }

    /// <summary>
    /// Verifies the specification example: an opening parenthesis that starts a line keeps its place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsThePlaceOfTheOpeningParenthesis(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A
                                        (
                                            {|RH5126:1|},
                                            2)]
                                    void M1()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A
                                          (1,
                                           2)]
                                      void M1()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the list stands on one line in the header of a <c>for</c> statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("FMT-BREAK-099")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsAListInAForHeaderOnOneLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        for (Func<int, int> f = ([A(
                                                                      {|RH5126:1|},
                                                                      2)] int x) => x; f == null; )
                                        {
                                        }
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          for (Func<int, int> f = ([A(1, 2)] int x) => x; f == null; )
                                          {
                                          }
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that the list stands on one line in a tuple, and that a list in the header of a <c>for</c> statement
    /// whose argument has to keep its line breaks and a list in an interpolation get one argument per line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutAListInAForHeaderATupleAndAnInterpolation(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        for (Func<int, int> f = ([A(
                                                                      {|RH5126:"""
                                                                      a
                                                                      """|}, 1)] int x) => x; f == null; )
                                        {
                                        }

                                        var t = (1, (Func<int, int>)(([A(
                                                                           {|RH5126:1|},
                                                                           2)] int x) => x));
                                        var s = $"{((Func<int, int>)(([A(
                                                                           {|RH5126:1|},
                                                                           2)] int x) => x))(1)}";
                                    }
                                }
                                """";
        const string resultCode = """"
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          for (Func<int, int> f = ([A("""
                                                                      a
                                                                      """,
                                                                      1)] int x) => x; f == null; )
                                          {
                                          }

                                          var t = (1, (Func<int, int>)(([A(1, 2)] int x) => x));
                                          var s = $"{((Func<int, int>)(([A(1,
                                                                           2)] int x) => x))(1)}";
                                      }
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      3);
    }

    /// <summary>
    /// Verifies that an argument whose later lines would start left of the line of the attribute when moved as one
    /// piece is laid out as the formatter lays it out: an array far right of its braces, and a raw string literal
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixFormatsAnArgumentThatWouldLandLeftOfItsLine(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    [A(
                                                       {|RH5126:new[]
                                        {
                                            1+2,
                                            3
                                        }|})]
                                    void M1()
                                    {
                                    }

                                    [A(
                                               {|RH5126:"""
                                    a
                                    """|}, 1)]
                                    void M2()
                                    {
                                    }
                                }
                                """";
        const string resultCode = """"
                                  using System;

                                  class C
                                  {
                                      [A(new[]
                                         {
                                             1 + 2,
                                             3
                                         })]
                                      void M1()
                                      {
                                      }

                                      [A("""
                                         a
                                         """,
                                         1)]
                                      void M2()
                                      {
                                      }
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      2);
    }

    /// <summary>
    /// Verifies that a verbatim string and an interpolated verbatim string keep their columns, and that a raw string
    /// and an interpolated raw string move as a whole, text that looks like a comment included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheValueOfStringLiterals(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:@"a // b
                                c"|}, 1)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:$@"a /* b
                                c"|}, 1)]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:"""
                                        a // b
                                          c
                                        """|})]
                                    void M3()
                                    {
                                    }

                                    [A(
                                        {|RH5126:$"""
                                        a
                                        """|}, 1)]
                                    void M4()
                                    {
                                    }
                                }
                                """";
        const string resultCode = """"
                                  using System;

                                  class C
                                  {
                                      [A(@"a // b
                                  c",
                                         1)]
                                      void M1()
                                      {
                                      }

                                      [A($@"a /* b
                                  c",
                                         1)]
                                      void M2()
                                      {
                                      }

                                      [A("""
                                         a // b
                                           c
                                         """)]
                                      void M3()
                                      {
                                      }

                                      [A($"""
                                         a
                                         """,
                                         1)]
                                      void M4()
                                      {
                                      }
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      4);
    }

    /// <summary>
    /// Verifies that the blank lines behind the opening parenthesis go with the line break
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixRemovesTheBlankLinesInFrontOfTheFirstArgument(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(


                                        {|RH5126:1|},
                                        2)]
                                    void M1()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1,
                                         2)]
                                      void M1()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that the fix changes only the reported list: the attributes next to it and the member stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheCodeAroundTheList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A( 5,6 )]
                                    [A(
                                        {|RH5126:1|}, 2)] [Obsolete]
                                    int  M(int  a) => a+1;
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A( 5,6 )]
                                      [A(1, 2)] [Obsolete]
                                      int  M(int  a) => a+1;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that another attribute of the same attribute list moves with the closing parenthesis, and that its
    /// wrapped argument keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task AttributeBehindTheListKeepsTheColumnsOfItsLaterLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|}), A(4,
                                                    5)]
                                    void M1()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1), A(4,
                                                      5)]
                                      void M1()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that the single fixes and one Fix All correct two reported lists in one attribute list, the second of
    /// which starts on a line the first fix changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllCorrectsTwoAttributesOfOneAttributeList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|}), A(
                                        {|RH5126:2|}, 3)]
                                    void M1()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1), A(2, 3)]
                                      void M1()
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      2);
    }

    /// <summary>
    /// Verifies that one application leaves nothing for the rules that report the parentheses, the commas, and the
    /// lines of the arguments of an attribute
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("RH5127-004")]
    [Requirement("SHARED-FIX-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLeavesNothingForTheOtherArgumentListRules(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|}
                                        , 1+2, P = 3
                                      )]
                                    void M1()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1,
                                         1+2,
                                         P = 3)]
                                      void M1()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);

        await VerifyIsCleanAsync<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer>(AttributeArgumentListSources.WithAttributeDeclaration(resultCode));
        await VerifyIsCleanAsync<RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer>(AttributeArgumentListSources.WithAttributeDeclaration(resultCode));
        await VerifyIsCleanAsync<RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer>(AttributeArgumentListSources.WithAttributeDeclaration(resultCode));
        await VerifyIsCleanAsync<RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>(AttributeArgumentListSources.WithAttributeDeclaration(resultCode));
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive between the arguments, in front of the closing
    /// parenthesis, and in front of the opening parenthesis withholds the fix, and so does one on a line the fix
    /// changes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOrDirectiveBetweenTheArgumentsWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|}, // one
                                        2)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|},
                                #pragma warning disable CS0168
                                        2)]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|}
                                        // one
                                      )]
                                    void M3()
                                    {
                                    }

                                    [A
                                        /* c */ (
                                            {|RH5126:1|})]
                                    void M4()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|})] // c
                                    void M5()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[] { 1, // one
                                                2 }|})]
                                    void M6()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that every kind of comment and directive in every gap of the list but the one behind the opening
    /// parenthesis withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-005")]
    [DynamicData(nameof(ListsWithTriviaInAGap))]
    public async Task EveryKindOfTriviaInEveryGapOfTheListWithholdsTheFix(string list)
    {
        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.CreateListSource(list));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.CreateListSource(list)));
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive inside an argument, and a comment behind the name
    /// of the attribute on a line the fix does not change, do not withhold the fix, and disabled text keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-005")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentOrDirectiveInsideAnArgumentKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:new[]
                                        {
                                            1, // one
                                            2
                                        }|})]
                                    void M1()
                                    {
                                    }

                                    [A // c
                                        (
                                            {|RH5126:1|})]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[]
                                        {
                                            1,
                                #if X
                                            2,
                                #endif
                                #pragma warning disable CS0168
                                            3
                                        }|},
                                        4)]
                                    void M3()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(new[]
                                         {
                                             1, // one
                                             2
                                         })]
                                      void M1()
                                      {
                                      }

                                      [A // c
                                          (1)]
                                      void M2()
                                      {
                                      }

                                      [A(new[]
                                         {
                                             1,
                                  #if X
                                              2,
                                  #endif
                                  #pragma warning disable CS0168
                                             3
                                         },
                                         4)]
                                      void M3()
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      3);
    }

    /// <summary>
    /// Verifies that every kind of comment and directive between two elements of an array argument, on lines the fix
    /// does not change, moves with the argument
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <param name="fixedList">The argument list after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-005")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1, // one\n            2\n        }|})", "(new[]\n       {\n           1, // one\n           2\n       })", DisplayName = "Line comment")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1, /* one */\n            2\n        }|})", "(new[]\n       {\n           1, /* one */\n           2\n       })", DisplayName = "Block comment")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1, /** one */\n            2\n        }|})", "(new[]\n       {\n           1, /** one */\n           2\n       })", DisplayName = "Delimited documentation comment")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1, /// one\n            2\n        }|})", "(new[]\n       {\n           1, /// one\n           2\n       })", DisplayName = "Single-line documentation comment")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1,\n            // one\n            2\n        }|})", "(new[]\n       {\n           1,\n           // one\n           2\n       })", DisplayName = "Line comment on a line of its own")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1,\n            /** one */\n            2\n        }|})", "(new[]\n       {\n           1,\n           /** one */\n           2\n       })", DisplayName = "Documentation comment on a line of its own")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1, /* o\n ne */\n            2\n        }|})", "(new[]\n       {\n           1, /* o\n ne */\n           2\n       })", DisplayName = "Comment that spans lines")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1,\n            /* o\n ne */\n            2\n        }|})", "(new[]\n       {\n           1,\n           /* o\n ne */\n           2\n       })", DisplayName = "Comment that spans lines on lines of its own")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1,\n#pragma warning disable CS0168\n            2\n        }|})", "(new[]\n       {\n           1,\n#pragma warning disable CS0168\n           2\n       })", DisplayName = "Pragma directive")]
    [DataRow("(\n        {|RH5126:new[]\n        {\n            1,\n#if X\n            9,\n#endif\n            2\n        }|})", "(new[]\n       {\n           1,\n#if X\n            9,\n#endif\n           2\n       })", DisplayName = "Disabled text")]
    public async Task EveryKindOfTriviaBetweenTheElementsOfAnArgumentKeepsTheFix(string list, string fixedList)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.CreateListSource(list),
                                             AttributeArgumentListSources.CreateListSource(fixedList),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment inside the first argument, on the line that the fix joins with the opening parenthesis,
    /// and one in front of the attribute or its opening parenthesis withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-005")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnALineTheFixJoinsWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1 + /* c */ 2|})]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1 + // c
                                            2|})]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[] // c
                                        {
                                            1
                                        }|})]
                                    void M3()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[] { /* c */ 1 }|}, 2)]
                                    void M4()
                                    {
                                    }

                                    [A /* c */ (
                                        {|RH5126:1|})]
                                    void M5()
                                    {
                                    }

                                    [A(1), /* c */ A(
                                        {|RH5126:1|})]
                                    void M6()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that a comment behind the attribute does not withhold the fix when the line it stands on is only
    /// indented
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-005")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentBehindAListWhoseLastLineTheFixKeepsDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|},
                                        2)] // c
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1,
                                         2)] // c
                                      void M()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All corrects the list that has a fix and leaves the two behind it, whose fix a comment
    /// withholds, reported and as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-004")]
    [Requirement("RH5126-005")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllKeepsTheListsWhoseFixIsWithheld(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(
                                        {|RH5126:1|}, 2)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        {|RH5126:1|}, // one
                                        2)]
                                    void M2()
                                    {
                                    }

                                    [A(
                                        {|RH5126:new[] { 1, // one
                                                2 }|})]
                                    void M3()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1, 2)]
                                      void M1()
                                      {
                                      }

                                      [A(
                                          {|RH5126:1|}, // one
                                          2)]
                                      void M2()
                                      {
                                      }

                                      [A(
                                          {|RH5126:new[] { 1, // one
                                                  2 }|})]
                                      void M3()
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                                AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                                endOfLine,
                                                                1);
    }

    /// <summary>
    /// Verifies the specification example: a syntax error anywhere in the file suppresses the report, and the same list
    /// is reported once the error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5126-006")]
    [Requirement("SHARED-JOIN-002")]
    public async Task FileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 using System;

                                 class C
                                 {
                                     int _broken = ;

                                     [A(
                                         1)]
                                     void M1()
                                     {
                                     }
                                 }
                                 """;
        const string withoutError = """
                                    using System;

                                    class C
                                    {
                                        int _broken = 1;

                                        [A(
                                            {|RH5126:1|})]
                                        void M1()
                                        {
                                        }
                                    }
                                    """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(withError), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(withError)),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(withoutError));
    }

    #endregion // Tests

    #region Properties

    /// <summary>
    /// Argument lists with every kind of comment and directive between the opening parenthesis and the first argument
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ListsWithTriviaBehindTheOpeningParenthesis => AttributeArgumentListSources.InsertIntoGaps(("One argument", "($1)"),
                                                                                                                                              ("One argument per line", "($1,\n        2)"));

    /// <summary>
    /// Argument lists with every kind of comment and directive in each gap the fix lays out
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ListsWithTriviaInAGap => AttributeArgumentListSources.InsertIntoGaps(("In front of the comma", "(\n        {|RH5126:1|}$, 2)"),
                                                                                                                         ("Behind the comma", "(\n        {|RH5126:1|},$2)"),
                                                                                                                         ("In front of the closing parenthesis", "(\n        {|RH5126:1|},\n        2$)"),
                                                                                                                         ("In front of the opening parenthesis", "\n       $(\n        {|RH5126:1|})"));

    #endregion // Properties

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                [A(
                                    {|#0:1|})]
                                class C
                                {
                                    [A(
                                        {|#1:1+2|},
                                        2)]
                                    void M([A(
                                        {|#2:P = 1|})] int a)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [A(1)]
                                 class C
                                 {
                                     [A(1+2,
                                        2)]
                                     void M([A(P = 1)] int a)
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                  AttributeArgumentListSources.WithAttributeDeclaration(fixedCode),
                                  Diagnostics(RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}