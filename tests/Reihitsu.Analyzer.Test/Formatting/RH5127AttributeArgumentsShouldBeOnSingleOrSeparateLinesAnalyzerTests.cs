using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer"/> and <see cref="RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer, RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a list that spans lines and in which two arguments share a line is reported
    /// once, on the whole list, whether the line break stands between two arguments or inside one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-003")]
    public async Task ArgumentsThatShareALineInAMultiLineListAreReported()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, 2,
                                       P = 3)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(
                                        1, 2,
                                        3)|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:(1, new[]
                                       {
                                           2,
                                           3
                                       })|}]
                                    void M3()
                                    {
                                    }

                                    [A{|RH5127:(new[]
                                       {
                                           1,
                                           2
                                       }, 3)|}]
                                    void M4()
                                    {
                                    }

                                    [A{|RH5127:("a" +
                                       "b", 1)|}]
                                    void M5()
                                    {
                                    }

                                    [A{|RH5127:("""
                                       a
                                       """, 1)|}]
                                    void M6()
                                    {
                                    }

                                    [A{|RH5127:(int
                                           .MaxValue, 1)|}]
                                    void M7()
                                    {
                                    }

                                    [A{|RH5127:(1
                                       , 2, 3)|}]
                                    void M8()
                                    {
                                    }

                                    [A{|RH5127:($@"a
                                b", 1)|}]
                                    void M9()
                                    {
                                    }
                                }
                                """";

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies the specification example: a list with all arguments on one line, one with an argument per line, one
    /// with a single argument that spans lines, and one with a comma that starts a line are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    public async Task ListOnOneLineOrWithOneArgumentPerLineIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(1, 2, 3)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                        1, 2
                                      )]
                                    void M2()
                                    {
                                    }

                                    [A(1,
                                       2,
                                       P = 3)]
                                    void M3()
                                    {
                                    }

                                    [A(new[]
                                       {
                                           1,
                                           2
                                       },
                                       3)]
                                    void M4()
                                    {
                                    }

                                    [A(new[]
                                       {
                                           1,
                                           2
                                       })]
                                    void M5()
                                    {
                                    }

                                    [A(1
                                       , 2)]
                                    void M6()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that the list is reported whatever the attribute stands on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    public async Task ListIsReportedOnEveryTarget()
    {
        const string testCode = """
                                using System;

                                [assembly: A{|RH5127:(1, 2,
                                            3)|}]
                                [module: A{|RH5127:(1, 2,
                                            3)|}]

                                [A{|RH5127:(1, 2,
                                            3)|}]
                                class C<[A{|RH5127:(1, 2,
                                            3)|}] T>
                                {
                                    [A{|RH5127:(1, 2,
                                            3)|}]
                                    int _f;

                                    [A{|RH5127:(1, 2,
                                            3)|}]
                                    C([A{|RH5127:(1, 2,
                                            3)|}] int a)
                                    {
                                        _f = a;
                                    }

                                    int P
                                    {
                                        [A{|RH5127:(1, 2,
                                            3)|}]
                                        get;
                                        [param: A{|RH5127:(1, 2,
                                            3)|}]
                                        set;
                                    }

                                    [return: A{|RH5127:(1, 2,
                                            3)|}]
                                    int M(int a)
                                    {
                                        Func<int, int> f = [A{|RH5127:(1, 2,
                                            3)|}] (x) => x;

                                        return L(f(a));

                                        [A{|RH5127:(1, 2,
                                            3)|}]
                                        int L(int b) => b + _f;
                                    }
                                }

                                [A{|RH5127:(1, 2,
                                            3)|}]
                                enum E
                                {
                                    [A{|RH5127:(1, 2,
                                            3)|}]
                                    X
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that a line break in front of a comma, behind it, and on both sides of it separates two arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    public async Task ListWithALineBreakOnEitherSideOfEachCommaIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A(1
                                       , 2
                                       , 3)]
                                    void M1()
                                    {
                                    }

                                    [A(1
                                       ,
                                       2,
                                       3)]
                                    void M2()
                                    {
                                    }

                                    [A(1,
                                       2
                                       , 3)]
                                    void M3()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that the arguments of a call and of an object creation and the parameters of a method that share a line
    /// in a multi-line list are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    public async Task OtherListsAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    C(int a, int b,
                                      int c)
                                    {
                                    }

                                    C M(int a, int b,
                                        int c)
                                    {
                                        M(1, 2,
                                          3);

                                        return new C(a, b,
                                                     c);
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that two arguments that share a line are reported and corrected at the start, in the middle, and at the
    /// end of the list, also when several lines are shared or the arguments are equal
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <param name="fixedList">The argument list after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-004")]
    [DataRow("{|RH5127:(1, 2,\n       3)|}", "(1,\n       2,\n       3)", DisplayName = "First pair")]
    [DataRow("{|RH5127:(1,\n       2, 3,\n       4)|}", "(1,\n       2,\n       3,\n       4)", DisplayName = "Middle pair")]
    [DataRow("{|RH5127:(1,\n       2, 3)|}", "(1,\n       2,\n       3)", DisplayName = "Last pair")]
    [DataRow("{|RH5127:(1, 2,\n       3, 4)|}", "(1,\n       2,\n       3,\n       4)", DisplayName = "Two lines")]
    [DataRow("{|RH5127:(1, 1,\n       1)|}", "(1,\n       1,\n       1)", DisplayName = "Equal arguments")]
    [DataRow("{|RH5127:(1\n       , 2, 3)|}", "(1,\n       2,\n       3)", DisplayName = "Behind a comma that starts a line")]
    [DataRow("{|RH5127:(1, 2\n       , 3)|}", "(1,\n       2,\n       3)", DisplayName = "In front of a comma that starts a line")]
    [DataRow("{|RH5127:(values: 1,\n       P = 2, Q = 3)|}", "(values: 1,\n       P = 2,\n       Q = 3)", DisplayName = "Named arguments")]
    public async Task SharedLineAtEveryPositionIsReportedAndFixed(string list, string fixedList)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.CreateListSource(list),
                                             AttributeArgumentListSources.CreateListSource(fixedList),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies the specification example: a list whose arguments stand on one line or on a line each is not reported
    /// when a comment or a directive stands in it, and a line break in the text of a delimited comment does not count
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-002")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task CommentInTheListDoesNotKeepItFromBeingJudgedByItsLines()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A( // c
                                        1, 2)]
                                    void M1()
                                    {
                                    }

                                    [A(
                                #pragma warning disable CS0168
                                        1, 2)]
                                    void M2()
                                    {
                                    }

                                    [A(1, 2 // c
                                      )]
                                    void M3()
                                    {
                                    }

                                    [A(1, 2, /* c
                                        d */ 3)]
                                    void M4()
                                    {
                                    }

                                    [A(1,
                                       /* c
                                       d */ 2)]
                                    void M5()
                                    {
                                    }

                                    [A(/* c */ 1, 2)]
                                    void M6()
                                    {
                                    }

                                    [A(1, /// c
                                       2)]
                                    void M7()
                                    {
                                    }
                                }
                                """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await Verify(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies the specification example: a list in which arguments share a line is reported, and no code fix is
    /// offered, when a comment or a directive stands between its arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-002")]
    [Requirement("RH5127-005")]
    public async Task ListWithACommentOrADirectiveIsReportedWithoutFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, 2, // two
                                       3)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1, 2,
                                #pragma warning disable CS0168
                                       3)|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:(1, 2,
                                #if X
                                       3,
                                #endif
                                       4)|}]
                                    void M3()
                                    {
                                    }

                                    [A{|RH5127:(1, /// c
                                       2, 3)|}]
                                    void M4()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that arguments that share a line inside a conditional group are reported only in the build that
    /// compiles them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-002")]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-DIAG-008")]
    public async Task ConditionalDirectiveIsJudgedInTheBuildBeingAnalyzed()
    {
        const string cleanCode = """
                                 using System;

                                 class C
                                 {
                                     [A(1,
                                 #if X
                                        2, 3,
                                 #endif
                                        4)]
                                     void M1()
                                     {
                                     }
                                 }
                                 """;
        const string reportedCode = """
                                    using System;

                                    class C
                                    {
                                        [A{|RH5127:(1,
                                    #if X
                                           2, 3,
                                    #endif
                                           4)|}]
                                        void M1()
                                        {
                                        }
                                    }
                                    """;

        await Verify(AttributeArgumentListSources.WithAttributeDeclaration(cleanCode));
        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.WithAttributeDeclaration(reportedCode), DocumentationMode.Parse, "X");
    }

    /// <summary>
    /// Verifies that a line break in the text of a delimited comment, between two arguments or inside one, does not
    /// make the list span lines, and that one that ends a documentation comment separates two arguments, in every
    /// documentation mode
    /// </summary>
    /// <param name="list">The argument list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-002")]
    [Requirement("SHARED-BLANK-008")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("(1, 2, /* c\n d */ 3)", DisplayName = "Behind a comma")]
    [DataRow("(1, 2, /** c\n d */ 3)", DisplayName = "Documentation comment behind a comma")]
    [DataRow("(1 /* c\n d */, 2, 3)", DisplayName = "In front of a comma")]
    [DataRow("(1, /* a\n b */ /* c\n d */ 2, 3)", DisplayName = "Two comments")]
    [DataRow("(new[] { 1, /* c\n d */ 2 }, 3)", DisplayName = "Inside an argument")]
    [DataRow("(1, /// c\n       2)", DisplayName = "Single-line documentation comment behind a comma")]
    [DataRow("(1\n       /// c\n       , 2)", DisplayName = "Single-line documentation comment in front of a comma")]
    [DataRow("(1,\n       /* c\n       d */ 2)", DisplayName = "On a later line than the argument in front")]
    [DataRow("(/* c */ 1, 2)", DisplayName = "Behind the opening parenthesis")]
    public async Task LineBreakInACommentDoesNotCountInEveryDocumentationMode(string list)
    {
        await VerifyInEveryDocumentationMode(AttributeArgumentListSources.CreateListSource(list));
    }

    /// <summary>
    /// Verifies that arguments that share a line are reported without a fix when the line break that makes the list
    /// span lines stands behind a comment or ends one, in every documentation mode
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-002")]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-BLANK-008")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("{|RH5127:(1, 2, /* c\n d */ 3,\n       4)|}", DisplayName = "Comment that spans lines")]
    [DataRow("{|RH5127:(1, /// c\n       2, 3)|}", DisplayName = "Single-line documentation comment")]
    [DataRow("{|RH5127:(1, 2 /** c */,\n       3)|}", DisplayName = "Delimited documentation comment")]
    [DataRow("{|RH5127:(/* c */ 1, 2,\n       3)|}", DisplayName = "Behind the opening parenthesis")]
    [DataRow("{|RH5127:( /// c\n       1, 2,\n       3)|}", DisplayName = "Single-line documentation comment behind the opening parenthesis")]
    [DataRow("{|RH5127:(new[] { 1, /* c\n d */ 2,\n                3 }, 4)|}", DisplayName = "Comment that spans lines inside an argument")]
    public async Task SharedLineNextToACommentIsReportedWithoutFixInEveryDocumentationMode(string list)
    {
        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(AttributeArgumentListSources.CreateListSource(list));
    }

    /// <summary>
    /// Verifies that the line break that ends a comment inside an argument makes the list span lines, in every
    /// documentation mode
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-002")]
    [Requirement("SHARED-BLANK-008")]
    [DataRow("{|RH5127:(new[] { 1, /// c\n                2 }, 3)|}", DisplayName = "Single-line documentation comment")]
    [DataRow("{|RH5127:(new[] { 1, // c\n                2 }, 3)|}", DisplayName = "Line comment")]
    public async Task DocumentationCommentInsideAnArgumentEndsALineInEveryDocumentationMode(string list)
    {
        await VerifyInEveryDocumentationMode(AttributeArgumentListSources.CreateListSource(list));
    }

    /// <summary>
    /// Verifies the specification example: every argument gets a line of its own under the first one, which moves to
    /// the opening parenthesis, every comma and the closing parenthesis follow their argument, and each argument keeps
    /// its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheArgumentList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1+2, 3,
                                       4)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(
                                        1, 2,
                                        P = 3
                                      )|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:(1
                                       , 2, 3)|}]
                                    void M3()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1+2,
                                         3,
                                         4)]
                                      void M1()
                                      {
                                      }

                                      [A(1,
                                         2,
                                         P = 3)]
                                      void M2()
                                      {
                                      }

                                      [A(1,
                                         2,
                                         3)]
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
    /// Verifies the specification example: an argument that spans lines keeps its code and moves as one piece with its
    /// first token
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixMovesAnArgumentThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    [A{|RH5127:(new[]
                                       {
                                           1+2,
                                           3
                                       }, 4)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1, new[]
                                          {
                                              1+2,
                                              3
                                          })|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:("a"+
                                       "b", 1)|}]
                                    void M3()
                                    {
                                    }

                                    [A{|RH5127:("""
                                       a
                                       """, 1)|}]
                                    void M4()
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
                                             1+2,
                                             3
                                         },
                                         4)]
                                      void M1()
                                      {
                                      }

                                      [A(1,
                                         new[]
                                         {
                                             1+2,
                                             3
                                         })]
                                      void M2()
                                      {
                                      }

                                      [A("a"+
                                         "b",
                                         1)]
                                      void M3()
                                      {
                                      }

                                      [A("""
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
    /// Verifies the specification example: an array whose braces would start left of the line of the attribute is laid
    /// out as the formatter lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixFormatsAnArgumentThatWouldLandLeftOfItsLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, new[]
                                    {
                                        1+2,
                                        3
                                    })|}]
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
                                         new[]
                                         {
                                             1 + 2,
                                             3
                                         })]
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
    /// Verifies the specification example: a list whose only line breaks are ones that formatting joins inside an
    /// argument stands on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsAListOnOneLineWhenFormattingJoinsItsLineBreaks(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(int
                                           .MaxValue, 1+2)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1, P =
                                              2)|}]
                                    void M2()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(int.MaxValue, 1+2)]
                                      void M1()
                                      {
                                      }

                                      [A(1, P = 2)]
                                      void M2()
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
    /// Verifies the specification example: the list stands on one line in a tuple
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsAListInATupleOnOneLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var t = (1, (Func<int, int>)(([A{|RH5127:(1, 2,
                                                                         3)|}] int x) => x));
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          var t = (1, (Func<int, int>)(([A(1, 2, 3)] int x) => x));
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                         AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that an argument behind the last line of one whose line break formatting joins is reported, and that
    /// the fix puts the list on one line
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <param name="fixedList">The argument list after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("{|RH5127:(int\n           .MaxValue, 3+4)|}", "(int.MaxValue, 3+4)", DisplayName = "Member access")]
    [DataRow("{|RH5127:(typeof(Func<int,\n                   string>), 3+4)|}", "(typeof(Func<int, string>), 3+4)", DisplayName = "Type argument list")]
    [DataRow("{|RH5127:(typeof((int,\n               string)), 3+4)|}", "(typeof((int, string)), 3+4)", DisplayName = "Tuple type")]
    [DataRow("{|RH5127:(nameof(\n           C), 3+4)|}", "(nameof(C), 3+4)", DisplayName = "Argument list")]
    [DataRow("{|RH5127:((object)\n           1, 3+4)|}", "((object)1, 3+4)", DisplayName = "Cast")]
    [DataRow("{|RH5127:(new int[]\n       { 1, 2 }, 3+4)|}", "(new int[] { 1, 2 }, 3+4)", DisplayName = "Array initializer")]
    public async Task ArgumentWhoseLineBreakFormattingJoinsLeavesTheListOnOneLine(string list, string fixedList)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.CreateListSource(list),
                                             AttributeArgumentListSources.CreateListSource(fixedList),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that an argument behind the last line of one that keeps its line break is reported, and that the fix
    /// puts it on a line of its own and keeps the code of both
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <param name="fixedList">The argument list after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("{|RH5127:(1 +\n       2, 3+4)|}", "(1 +\n       2,\n       3+4)", DisplayName = "Binary expression")]
    [DataRow("{|RH5127:(true\n       ? 1 : 2, 3+4)|}", "(true\n       ? 1 : 2,\n       3+4)", DisplayName = "Conditional expression")]
    [DataRow("{|RH5127:(new int[] { 1,\n                   2 }, 3+4)|}", "(new int[] { 1,\n                   2 },\n       3+4)", DisplayName = "Array")]
    [DataRow("{|RH5127:(@\"a // b\nc\", 3+4)|}", "(@\"a // b\nc\",\n       3+4)", DisplayName = "Verbatim string")]
    [DataRow("{|RH5127:($@\"a /* b\nc\", 3+4)|}", "($@\"a /* b\nc\",\n       3+4)", DisplayName = "Interpolated verbatim string")]
    [DataRow("{|RH5127:(\"\"\"\n       a // b\n         c\n       \"\"\", 3+4)|}", "(\"\"\"\n       a // b\n         c\n       \"\"\",\n       3+4)", DisplayName = "Raw string")]
    [DataRow("{|RH5127:($\"\"\"\n       a\n       \"\"\", 3+4)|}", "($\"\"\"\n       a\n       \"\"\",\n       3+4)", DisplayName = "Interpolated raw string")]
    public async Task ArgumentThatKeepsItsLineBreakPutsEachArgumentOnItsOwnLine(string list, string fixedList)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.CreateListSource(list),
                                             AttributeArgumentListSources.CreateListSource(fixedList),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a raw string behind another argument moves as a whole when it has room, and is laid out as the
    /// formatter lays it out when it has none
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixMovesARawStringThatIsNotTheFirstArgument(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, """
                                          a
                                          """)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1, """
                                    a
                                    """)|}]
                                    void M2()
                                    {
                                    }
                                }
                                """";
        const string resultCode = """"
                                  using System;

                                  class C
                                  {
                                      [A(1,
                                         """
                                         a
                                         """)]
                                      void M1()
                                      {
                                      }

                                      [A(1,
                                         """
                                         a
                                         """)]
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
    /// Verifies that an opening parenthesis that starts a line keeps its place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsThePlaceOfTheOpeningParenthesis(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A
                                        {|RH5127:(1, 2,
                                         3)|}]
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
                                           2,
                                           3)]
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
    /// Verifies that the list stands on one line in the header of a <c>for</c> statement and in a tuple, and gets one
    /// argument per line there when an argument has to keep its line breaks, and in an interpolation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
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
                                        for (Func<int, int> f = ([A{|RH5127:(1, 2,
                                                                    3)|}] int x) => x; f == null; )
                                        {
                                        }

                                        for (Func<int, int> f = ([A{|RH5127:("""
                                                                    a
                                                                    """, 1)|}] int x) => x; f == null; )
                                        {
                                        }

                                        var t = (1, (Func<int, int>)(([A{|RH5127:(new[] { 1+2,
                                                                                 2 }, 3)|}] int x) => x));
                                        var u = (1, (Func<int, int>)(([A{|RH5127:("""
                                                                         a
                                                                         """, 1)|}] int x) => x));
                                        var s = $"{((Func<int, int>)(([A{|RH5127:(1, 2,
                                                                         3)|}] int x) => x))(1)}";
                                    }
                                }
                                """";
        const string resultCode = """"
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          for (Func<int, int> f = ([A(1, 2, 3)] int x) => x; f == null; )
                                          {
                                          }

                                          for (Func<int, int> f = ([A("""
                                                                      a
                                                                      """,
                                                                      1)] int x) => x; f == null; )
                                          {
                                          }

                                          var t = (1, (Func<int, int>)(([A(new[] { 1+2, 2 }, 3)] int x) => x));
                                          var u = (1, (Func<int, int>)(([A("""
                                                                           a
                                                                           """,
                                                                           1)] int x) => x));
                                          var s = $"{((Func<int, int>)(([A(1,
                                                                           2,
                                                                           3)] int x) => x))(1)}";
                                      }
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                                      AttributeArgumentListSources.WithAttributeDeclaration(resultCode),
                                                      endOfLine,
                                                      5);
    }

    /// <summary>
    /// Verifies that the fix changes only the reported list: the attributes next to it and the member stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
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
                                    [A{|RH5127:(1, 2,
                                        3)|}] [Obsolete]
                                    int  M(int  a) => a+1;
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A( 5,6 )]
                                      [A(1,
                                         2,
                                         3)] [Obsolete]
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
    [Requirement("RH5127-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task AttributeBehindTheListKeepsTheColumnsOfItsLaterLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, 2,
                                         3)|}, A(4,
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
                                      [A(1,
                                         2,
                                         3), A(4,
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
    [Requirement("RH5127-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllCorrectsTwoAttributesOfOneAttributeList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(int
                                           .MaxValue, 1)|}, A{|RH5127:(int
                                           .MinValue, 2)|}]
                                    void M1()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(int.MaxValue, 1), A(int.MinValue, 2)]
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
    /// first argument of an attribute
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
                                    [A{|RH5127:(
                                        1
                                        , 1+2, P = 3
                                      )|}]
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
        await VerifyIsCleanAsync<RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer>(AttributeArgumentListSources.WithAttributeDeclaration(resultCode));
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive between the parentheses and the arguments or in
    /// front of the opening parenthesis withholds the fix, and so does one inside an argument on a line the fix splits
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOrDirectiveBetweenTheArgumentsWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, 2, // two
                                       3)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1, 2,
                                #pragma warning disable CS0168
                                       3)|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:( // c
                                        1, 2,
                                        3)|}]
                                    void M3()
                                    {
                                    }

                                    [A{|RH5127:(1, 2,
                                       3 // three
                                      )|}]
                                    void M4()
                                    {
                                    }

                                    [A
                                        // c
                                        {|RH5127:(1, 2,
                                         3)|}]
                                    void M5()
                                    {
                                    }

                                    [A{|RH5127:(new[] { 1,
                                               2 /* two */ }, 3)|}]
                                    void M6()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that every kind of comment and directive in every gap of the list leaves it reported and withholds the
    /// fix
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-002")]
    [Requirement("RH5127-005")]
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
    [Requirement("RH5127-005")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentOrDirectiveInsideAnArgumentKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(new[]
                                       {
                                           1, // one
                                           2
                                       }, 3)|}]
                                    void M1()
                                    {
                                    }

                                    [A // c
                                        {|RH5127:(1, 2,
                                         3)|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:(new[]
                                       {
                                           1,
                                #if X
                                            2,
                                #endif
                                #pragma warning disable CS0168
                                           3
                                       }, 4)|}]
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
                                         },
                                         3)]
                                      void M1()
                                      {
                                      }

                                      [A // c
                                          (1,
                                           2,
                                           3)]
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
    [Requirement("RH5127-005")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1, // one\n              2\n          })|}", "(1,\n       new[]\n       {\n           1, // one\n           2\n       })", DisplayName = "Line comment")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1, /* one */\n              2\n          })|}", "(1,\n       new[]\n       {\n           1, /* one */\n           2\n       })", DisplayName = "Block comment")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1, /** one */\n              2\n          })|}", "(1,\n       new[]\n       {\n           1, /** one */\n           2\n       })", DisplayName = "Delimited documentation comment")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1, /// one\n              2\n          })|}", "(1,\n       new[]\n       {\n           1, /// one\n           2\n       })", DisplayName = "Single-line documentation comment")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1,\n              // one\n              2\n          })|}", "(1,\n       new[]\n       {\n           1,\n           // one\n           2\n       })", DisplayName = "Line comment on a line of its own")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1,\n              /** one */\n              2\n          })|}", "(1,\n       new[]\n       {\n           1,\n           /** one */\n           2\n       })", DisplayName = "Documentation comment on a line of its own")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1, /* o\n ne */\n              2\n          })|}", "(1,\n       new[]\n       {\n           1, /* o\n ne */\n           2\n       })", DisplayName = "Comment that spans lines")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1,\n              /* o\n ne */\n              2\n          })|}", "(1,\n       new[]\n       {\n           1,\n           /* o\n ne */\n           2\n       })", DisplayName = "Comment that spans lines on lines of its own")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1,\n#pragma warning disable CS0168\n              2\n          })|}", "(1,\n       new[]\n       {\n           1,\n#pragma warning disable CS0168\n           2\n       })", DisplayName = "Pragma directive")]
    [DataRow("{|RH5127:(1, new[]\n          {\n              1,\n#if X\n              9,\n#endif\n              2\n          })|}", "(1,\n       new[]\n       {\n           1,\n#if X\n              9,\n#endif\n           2\n       })", DisplayName = "Disabled text")]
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
    /// Verifies that a comment inside an argument does not withhold the fix when its line stays, next to the opening
    /// parenthesis and in an argument that is formatted
    /// </summary>
    /// <param name="list">The argument list, with markup</param>
    /// <param name="fixedList">The argument list after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("{|RH5127:(new[] { 1, // one\n                2 }, 3)|}", "(new[] { 1, // one\n                2 },\n       3)", DisplayName = "On the line of the opening parenthesis")]
    [DataRow("{|RH5127:(1, new[]\n    {\n        1, // one\n        3\n    })|}", "(1,\n       new[]\n       {\n           1, // one\n           3\n       })", DisplayName = "In an argument that is formatted")]
    public async Task CommentOnALineTheFixKeepsDoesNotWithholdTheFix(string list, string fixedList)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(AttributeArgumentListSources.CreateListSource(list),
                                             AttributeArgumentListSources.CreateListSource(fixedList),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment inside an argument withholds the fix when formatting the argument changes its line or
    /// the formatter refuses the argument, and that one in front of the attribute or its opening parenthesis, on a line
    /// the fix splits, does as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnALineTheFixChangesWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, new[]
                                    {
                                        1+2, // one
                                        3
                                    })|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1 + // c
                                       2, 3)|}]
                                    void M2()
                                    {
                                    }

                                    [A /* c */ {|RH5127:(1, 2,
                                       3)|}]
                                    void M3()
                                    {
                                    }

                                    [A(1), /* c */ A{|RH5127:(1, 2,
                                       3)|}]
                                    void M4()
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
    [Requirement("RH5127-005")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentBehindAListWhoseLastLineTheFixKeepsDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, 2,
                                        3)|}] // c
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
                                         2,
                                         3)] // c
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
    /// Verifies that a comment behind the attribute withholds the fix when the fix splits the line it stands on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindAListWhoseLastLineTheFixSplitsWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1,
                                       2, 3)|}] // c
                                    void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(AttributeArgumentListSources.WithAttributeDeclaration(testCode));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(AttributeArgumentListSources.WithAttributeDeclaration(testCode)));
    }

    /// <summary>
    /// Verifies that Fix All corrects the list that has a fix and leaves the two behind it, whose fix a comment
    /// withholds, reported and as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-004")]
    [Requirement("RH5127-005")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllKeepsTheListsWhoseFixIsWithheld(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [A{|RH5127:(1, 2,
                                       3)|}]
                                    void M1()
                                    {
                                    }

                                    [A{|RH5127:(1, 2, // two
                                       3)|}]
                                    void M2()
                                    {
                                    }

                                    [A{|RH5127:(new[] { 1,
                                               2 /* two */ }, 3)|}]
                                    void M3()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      [A(1,
                                         2,
                                         3)]
                                      void M1()
                                      {
                                      }

                                      [A{|RH5127:(1, 2, // two
                                         3)|}]
                                      void M2()
                                      {
                                      }

                                      [A{|RH5127:(new[] { 1,
                                                 2 /* two */ }, 3)|}]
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
    [Requirement("RH5127-006")]
    [Requirement("SHARED-JOIN-002")]
    public async Task FileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 using System;

                                 class C
                                 {
                                     int _broken = ;

                                     [A(1, 2,
                                        3)]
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

                                        [A{|RH5127:(1, 2,
                                           3)|}]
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
    /// Argument lists with every kind of comment and directive in each gap the fix lays out
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ListsWithTriviaInAGap => AttributeArgumentListSources.InsertIntoGaps(("Behind the opening parenthesis", "{|RH5127:($1, 2,\n        3)|}"),
                                                                                                                         ("In front of the comma", "{|RH5127:(1, 2$,\n        3)|}"),
                                                                                                                         ("Behind the comma", "{|RH5127:(1,$2, 3,\n        4)|}"),
                                                                                                                         ("In front of the closing parenthesis", "{|RH5127:(1, 2,\n        3$)|}"),
                                                                                                                         ("In front of the opening parenthesis", "\n       ${|RH5127:(1, 2,\n        3)|}"));

    #endregion // Properties

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                [A{|#0:(1, 1+2,
                                   3)|}]
                                class C
                                {
                                    [A{|#1:(
                                        1, 2,
                                        3
                                      )|}]
                                    void M([A{|#2:(int
                                                  .MaxValue, 2)|}] int a)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [A(1,
                                    1+2,
                                    3)]
                                 class C
                                 {
                                     [A(1,
                                        2,
                                        3)]
                                     void M([A(int.MaxValue, 2)] int a)
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(AttributeArgumentListSources.WithAttributeDeclaration(testCode),
                                  AttributeArgumentListSources.WithAttributeDeclaration(fixedCode),
                                  Diagnostics(RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}