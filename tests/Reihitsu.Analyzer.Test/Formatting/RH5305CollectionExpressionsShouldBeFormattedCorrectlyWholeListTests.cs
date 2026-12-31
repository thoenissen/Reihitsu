using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the place of every bracket, element, and comma that <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer"/> checks in a wrapped collection expression, and for the comments and directives in it
/// </summary>
[TestClass]
public class RH5305CollectionExpressionsShouldBeFormattedCorrectlyWholeListTests : BatchCodeFixTestsBase<RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5305CollectionExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a wrapped collection expression is reported when its brackets share a column and every element starts
    /// its line in the same wrong column, and that the fix moves every element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-003")]
    [Requirement("RH5305-004")]
    public async Task EveryElementInOneWrongColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                  1,
                                                  2,
                                                  3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one element between two others, one column right of its place, is enough for the collection expression
    /// to be reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task OnlyTheMiddleElementOneColumnRightIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                     2,
                                                    3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one element between two others, one column left of its place, is enough for the collection expression
    /// to be reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task OnlyTheMiddleElementOneColumnLeftIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                   2,
                                                    3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the last element alone in another column is enough for the collection expression to be reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task OnlyTheLastElementOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2,
                                                        3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an element behind the last line of one that spans several lines is reported, and that the fix gives it
    /// a line of its own while the one in front keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task ElementBehindTheLastLineOfAnotherIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    N(1,
                                                      2), 3
                                                ]|};
                                  }

                                  static int N(int x, int y)
                                  {
                                      return x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         N(1,
                                                           2),
                                                         3
                                                     ];
                                       }

                                       static int N(int x, int y)
                                       {
                                           return x;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a collection expression whose elements start their own lines in the right column is not reported when
    /// one of them spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    public async Task ElementsOverSeveralLinesInTheirPlaceAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [
                                                    N(1,
                                                      2),
                                                    3
                                                ];
                                  }

                                  static int N(int x, int y)
                                  {
                                      return x;
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an element behind the closing quotes of a raw string literal that spans several lines is reported and
    /// gets a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task ElementBehindTheLastLineOfARawStringIsReportedAndFixed(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      string[] a = {|RH5305:[
                                                       """
                                                       a
                                                       """, "b"
                                                   ]|};
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           string[] a = [
                                                            """
                                                            a
                                                            """,
                                                            "b"
                                                        ];
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an element behind the last line of a verbatim string literal that spans several lines is reported and
    /// gets a line of its own, while the literal keeps its text
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-003")]
    public async Task ElementBehindTheLastLineOfAVerbatimStringIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      string[] a = {|RH5305:[
                                                       @"a
                              b", "c"
                                                   ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           string[] a = [
                                                            @"a
                                   b",
                                                            "c"
                                                        ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a closing bracket in the column of the opening bracket is reported when it stands behind the last line
    /// of an element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-004")]
    public async Task ClosingBracketBehindAnElementInItsColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    N(1,
                                            2)  ]|};
                                  }

                                  static int N(int x, int y)
                                  {
                                      return x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         N(1,
                                                 2)
                                                     ];
                                       }

                                       static int N(int x, int y)
                                       {
                                           return x;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>with(…)</c> element in another column than its place is reported and moved like any other element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task WithElementOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class C
                              {
                                  void M(int[] v)
                                  {
                                      List<int> a = {|RH5305:[
                                                      with(4),
                                                        1,
                                                        2
                                                    ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           List<int> a = [
                                                             with(4),
                                                             1,
                                                             2
                                                         ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a spread element in another column than its place is reported and moved like any other element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task SpreadElementOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                  .. v,
                                                    2
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         .. v,
                                                         2
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comma that starts the line of the next element is reported, and that the fix puts it behind the
    /// element in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task CommaInFrontOfTheNextElementIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1
                                                    , 2
                                                    , 3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comma alone on its line is reported although every element and the closing bracket stand in their
    /// place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task CommaAloneOnItsLineIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2
                                                    ,
                                                    3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a trailing comma alone on its line is reported and joins the line of the last element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task TrailingCommaAloneOnItsLineIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2,
                                                    3
                                                    ,
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3,
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a trailing comma on a later line than its element, with the closing bracket behind it, is reported, and
    /// that the fix gives the bracket a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task ClosingBracketBehindATrailingCommaIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2,
                                                    3
                                                , ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2,
                                                         3,
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comma behind the end of a comment that starts on the line of its element and spans several lines
    /// stands on that line, as a comma behind a comment on one line does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task CommaBehindACommentThatEndsOnALaterLineIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [
                                                    1 /* one
                                                         more */,
                                                    2 /* two */,
                                                    3
                                                ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment that starts the line of an element or of the closing bracket in the right column keeps the
    /// collection expression from being reported, wherever the token behind the comment stands
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task CommentsInThePlaceOfTheElementAndTheBracketAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [
                                                    /* one */    1,
                                                    /* a */ /* b */ 2,
                                                    3
                                                /* end */    ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment that starts the line of an element in the wrong column is reported although the element
    /// behind it stands in its own column, and that the fix moves the comment with the element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task CommentThatStartsTheLineOfAnElementOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                            /* a */ 2,
                                                    3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         /* a */ 2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the first of two comments in front of an element decides the column of its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task TwoCommentsThatStartTheLineOfAnElementOutOfColumnAreReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                  /* a */ /* b */ 2,
                                                    3
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         /* a */ /* b */ 2,
                                                         3
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in the right place exempts only the element behind it, so another one on the line is
    /// reported, and that no fix is offered, because the fix would split the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("SHARED-COMMENT-011")]
    [Requirement("SHARED-FIX-017")]
    public async Task SecondElementBehindACommentedElementIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    /* one */ 1, 2,
                                                    3
                                                ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment in the column of the brackets exempts only the comma behind it, so the closing bracket behind
    /// the comma is reported, and that no fix is offered, because the comment stands between the last element and its comma
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("FMT-UNSUP-009")]
    public async Task ClosingBracketBehindACommentAndACommaIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2
                                                /* x */ , ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an element behind the end of a comment that starts on an earlier line is reported, whatever column it
    /// reaches, and that no fix is offered, because the formatter refuses the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("SHARED-COMMENT-012")]
    [Requirement("FMT-UNSUP-026")]
    public async Task ElementBehindTheEndOfACommentOfSeveralLinesIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    /* one
                                                 */ 1,
                                                    2
                                                ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a closing bracket behind the end of a comment that starts on an earlier line is reported, also in the
    /// column of the opening bracket, and that no fix is offered, because the formatter refuses the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("SHARED-COMMENT-012")]
    [Requirement("FMT-UNSUP-026")]
    public async Task ClosingBracketBehindTheEndOfACommentOfSeveralLinesIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2
                                                /* end
                                             */ ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a wrapped collection expression without an element is not reported when its brackets share a column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    public async Task BracketsWithoutAnElementInOneColumnAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [
                                                ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a wrapped collection expression that holds only a comment is not reported when its brackets share a
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    public async Task BracketsAroundACommentInOneColumnAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [
                                                    // none
                                                ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a wrapped collection expression without an element is reported when its closing bracket stands in
    /// another column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-004")]
    public async Task BracketsWithoutAnElementInTwoColumnsAreReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                  ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                     ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own is neither a bracket nor an element, so its column is not judged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    public async Task CommentOnItsOwnLineInAnotherColumnIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [
                                                        // far
                                                    1,
                                                    2
                                                  // left
                                                ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind the opening bracket, behind an element, and in front of a comma on the same line
    /// leaves a collection expression in its place unreported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    public async Task CommentsBehindElementsInTheirPlaceAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = [ // open
                                                    1, // one
                                                    2 /* two */,
                                                    3 // three
                                                ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text between an element and a comma on a later line does not keep
    /// the comma from being reported, and that no fix is offered, because the formatter refuses the code
    /// </summary>
    /// <param name="gap">Text between the element and the comma behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n                 ")]
    [DataRow("\n                 // c\n                 ")]
    [DataRow("\n/* c */ ")]
    [DataRow("\n                 /// c\n                 ")]
    [DataRow(" /** c */\n                 ")]
    [DataRow("\n#pragma warning restore\n                 ")]
    [DataRow("\n#if NEVER\n                 + 5\n#endif\n                 ")]
    [Requirement("RH5305-002")]
    [Requirement("FMT-UNSUP-009")]
    public async Task CommaBehindACommentOrADirectiveOnALaterLineIsReportedWithoutAFix(string gap)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1,
                                                    2→,
                                                    3
                                                ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", gap), "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", gap), "\r\n"));
    }

    /// <summary>
    /// Verifies that a line comment or a delimited comment on lines of its own inside a wrapped collection expression keeps it
    /// neither from being reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first element, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("                    // c", 0)]
    [DataRow("                    // c", 1)]
    [DataRow("                    // c", 2)]
    [DataRow("                    /* c */", 0)]
    [DataRow("                    /* c */", 1)]
    [DataRow("                    /* c */", 2)]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task CommentOnItsOwnLineInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        await VerifyTriviaInsideTheListLeavesTheReportAndTheFix(trivia, gap);
    }

    /// <summary>
    /// Verifies that a documentation comment on lines of its own inside a wrapped collection expression keeps it neither from being
    /// reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first element, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("                    /// c", 0)]
    [DataRow("                    /// c", 1)]
    [DataRow("                    /// c", 2)]
    [DataRow("                    /** c */", 0)]
    [DataRow("                    /** c */", 1)]
    [DataRow("                    /** c */", 2)]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task DocumentationCommentOnItsOwnLineInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        await VerifyTriviaInsideTheListLeavesTheReportAndTheFix(trivia, gap);
    }

    /// <summary>
    /// Verifies that a directive or disabled text on lines of its own inside a wrapped collection expression keeps it neither from
    /// being reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first element, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma warning restore", 0)]
    [DataRow("#pragma warning restore", 1)]
    [DataRow("#pragma warning restore", 2)]
    [DataRow("#if NEVER\n9,\n#endif", 0)]
    [DataRow("#if NEVER\n9,\n#endif", 1)]
    [DataRow("#if NEVER\n9,\n#endif", 2)]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task DirectiveInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        await VerifyTriviaInsideTheListLeavesTheReportAndTheFix(trivia, gap);
    }

    /// <summary>
    /// Verifies that a comment behind the opening bracket or behind an element, on a line the fix only moves, keeps the
    /// collection expression neither from being reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="bracketLine">The opening bracket and the comment behind it</param>
    /// <param name="elementLine">The first element and the comment behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[ // c", "1,")]
    [DataRow("[ /* c */", "1,")]
    [DataRow("[ /** c */", "1,")]
    [DataRow("[", "1, // c")]
    [DataRow("[", "1, /* c */")]
    [DataRow("[", "1, /// c")]
    [DataRow("[", "1, /** c */")]
    [DataRow("[", "1 /* c */,")]
    [DataRow("[", "1 /** c */,")]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindTheBracketOrAnElementLeavesTheReportAndTheFix(string bracketLine, string elementLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:←
                                                  →
                                                  2
                                              ]|};
                                  }
                              }
                              """;

        var code = source.Replace("←", bracketLine)
                         .Replace("→", elementLine);

        await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(code, "\n"));
        await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(code, "\r\n"));
    }

    /// <summary>
    /// Verifies that a comment on the line of the opening bracket and of an element does not keep the collection expression
    /// from being reported, and that no fix is offered, because the fix would split the line of the comment
    /// </summary>
    /// <param name="comment">The comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// c")]
    [DataRow("/* c */")]
    [DataRow("/// c")]
    [DataRow("/** c */")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnALineTheFixWouldSplitIsReportedWithoutAFix(string comment)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[1, →
                                                 2]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", comment), "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", comment), "\r\n"));
    }

    /// <summary>
    /// Verifies that a comment behind the closing bracket does not keep the collection expression from being reported, and
    /// that no fix is offered when the fix would split the line of the comment
    /// </summary>
    /// <param name="comment">The comment and the line break it needs</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// c\n        ")]
    [DataRow("/* c */")]
    [DataRow("/// c\n        ")]
    [DataRow("/** c */")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindTheClosingBracketOnAChangedLineIsReportedWithoutAFix(string comment)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[1,
                                                 2]|} →;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", comment), "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", comment), "\r\n"));
    }

    /// <summary>
    /// Verifies that a comment behind the closing bracket leaves the fix offered when the closing bracket already stands in
    /// its place, so the fix does not change the comment's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-017")]
    [Requirement("SHARED-FIX-019")]
    public async Task CommentBehindTheClosingBracketOnAnUnchangedLineLeavesTheFixOffered(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                                                    1, 2
                                                ]|} /* two */;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           int[] a = [
                                                         1,
                                                         2
                                                     ] /* two */;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix writes a collection expression inside a tuple on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListInATupleIsWrittenOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      (int, int[]) t = (1, {|RH5305:[1,
                                                            2]|});
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           (int, int[]) t = (1, [1, 2]);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside a collection expression in a tuple keeps it on several lines, and that the fix then
    /// gives every element its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListWithACommentInATupleGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      (int, int[]) t = (1, {|RH5305:[1,
                                                            // two
                                                            2]|});
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           (int, int[]) t = (1, [
                                                                    1,

                                                                    // two
                                                                    2
                                                                ]);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a lambda block written on one line keeps its code and does not keep a collection expression in a tuple
    /// on several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListWithAOneLineLambdaBlockInATupleIsWrittenOnOneLine(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      (int, Func<int>[]) t = (1, {|RH5305:[() => { return 1; },
                                                                  () => 2]|});
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           (int, Func<int>[]) t = (1, [() => { return 1; }, () => 2]);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix gives every element its own line when the braces of a lambda block stand between the tuple and
    /// the collection expression
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListInALambdaBlockInATupleGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      (int, Func<int[]>) t = (1, () =>
                                                                 {
                                                                     return {|RH5305:[1,
                                                                             2]|};
                                                                 });
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           (int, Func<int[]>) t = (1, () =>
                                                                      {
                                                                          return [
                                                                                     1,
                                                                                     2
                                                                                 ];
                                                                      });
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix writes a collection expression inside a for header on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-099")]
    public async Task ListInAForHeaderIsWrittenOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      for (int[] e = {|RH5305:[1,
                                                      2]|}; e.Length > 0; e = [])
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           for (int[] e = [1, 2]; e.Length > 0; e = [])
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside a collection expression in a for header keeps it on several lines, and that the fix
    /// then gives every element its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-099")]
    public async Task ListWithACommentInAForHeaderGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      for (int[] e = {|RH5305:[1,
                                                      // two
                                                      2]|}; e.Length > 0; e = [])
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           for (int[] e = [
                                                              1,

                                                              // two
                                                              2
                                                          ]; e.Length > 0; e = [])
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix gives every element its own line when the braces of a lambda block stand between the for
    /// header and the collection expression
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-099")]
    public async Task ListInALambdaBlockInAForHeaderGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      for (Func<int[]> e = () =>
                                                           {
                                                               return {|RH5305:[1,
                                                                       2]|};
                                                           }; e != null; e = null)
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           for (Func<int[]> e = () =>
                                                                {
                                                                    return [
                                                                               1,
                                                                               2
                                                                           ];
                                                                }; e != null; e = null)
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the given trivia on lines of its own inside a wrapped collection expression keeps it neither from being
    /// reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first element, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTriviaInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      int[] a = {|RH5305:[
                              →0
                                                  1,
                              →1
                                                  2
                              →2
                                              ]|};
                                  }
                              }
                              """;

        var code = source;

        for (var index = 0; index < 3; index++)
        {
            code = code.Replace($"→{index}\n", index == gap ? $"{trivia}\n" : string.Empty);
        }

        await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(code, "\n"));
        await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(code, "\r\n"));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a = {|#0:[
                                                  1,
                                                  2
                                                ]|};
                                      int[] b = {|#1:[
                                                    1
                                                    ,
                                                    2
                                                ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[] a = [
                                                         1,
                                                         2
                                                     ];
                                           int[] b = [
                                                         1,
                                                         2
                                                     ];
                                       }
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}