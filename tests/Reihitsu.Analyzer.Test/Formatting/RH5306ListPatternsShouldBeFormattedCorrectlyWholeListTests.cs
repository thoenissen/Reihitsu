using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the place of every bracket, element, and comma that <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer"/> checks in a wrapped list pattern, and for the comments and directives in it
/// </summary>
[TestClass]
public class RH5306ListPatternsShouldBeFormattedCorrectlyWholeListTests : BatchCodeFixTestsBase<RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer, RH5306ListPatternsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a wrapped list pattern is reported when its brackets share a column and every inner pattern starts its
    /// line in the same wrong column, and that the fix moves every inner pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-003")]
    [Requirement("RH5306-004")]
    public async Task EveryElementInOneWrongColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that one inner pattern between two others, one column right of its place, is enough for the list pattern to
    /// be reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task OnlyTheMiddleElementOneColumnRightIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that one inner pattern between two others, one column left of its place, is enough for the list pattern to
    /// be reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task OnlyTheMiddleElementOneColumnLeftIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that the last inner pattern alone in another column is enough for the list pattern to be reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task OnlyTheLastElementOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that an inner pattern behind the last line of one that spans several lines is reported, and that the fix
    /// gives it a line of its own while the one in front keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task ElementBehindTheLastLineOfAnotherIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(string[] v)
                                  {
                                      return v is {|RH5306:[
                                                      { Length: 1,
                                                        Length: > 0 }, "b"
                                                  ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(string[] v)
                                       {
                                           return v is [
                                                           { Length: 1,
                                                             Length: > 0 },
                                                           "b"
                                                       ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a list pattern whose inner patterns start their own lines in the right column is not reported when one
    /// of them spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    public async Task ElementsOverSeveralLinesInTheirPlaceAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(string[] v)
                                  {
                                      return v is [
                                                      { Length: 1,
                                                        Length: > 0 },
                                                      "b"
                                                  ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an inner pattern behind the closing quotes of a raw string literal that spans several lines is reported
    /// and gets a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task ElementBehindTheLastLineOfARawStringIsReportedAndFixed(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  bool M(string[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(string[] v)
                                       {
                                           return v is [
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
    /// Verifies that an inner pattern behind the last line of a verbatim string literal that spans several lines is reported
    /// and gets a line of its own, while the literal keeps its text
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-003")]
    public async Task ElementBehindTheLastLineOfAVerbatimStringIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(string[] v)
                                  {
                                      return v is {|RH5306:[
                                                      @"a
                              b", "c"
                                                  ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(string[] v)
                                       {
                                           return v is [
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
    /// of an inner pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-004")]
    public async Task ClosingBracketBehindAnInnerPatternInItsColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(string[] v)
                                  {
                                      return v is {|RH5306:[
                                                      @"a
                              0123456789012345678"]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(string[] v)
                                       {
                                           return v is [
                                                           @"a
                                   0123456789012345678"
                                                       ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a slice pattern in another column than its place is reported and moved like any other inner pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task SlicePatternOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
                                                      1,
                                                    .. var rest,
                                                      2
                                                  ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(int[] v)
                                       {
                                           return v is [
                                                           1,
                                                           .. var rest,
                                                           2
                                                       ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comma that starts the line of the next inner pattern is reported, and that the fix puts it behind the
    /// inner pattern in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task CommaInFrontOfTheNextElementIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that a comma alone on its line is reported although every inner pattern and the closing bracket stand in
    /// their place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task CommaAloneOnItsLineIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that a trailing comma alone on its line is reported and joins the line of the last inner pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task TrailingCommaAloneOnItsLineIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that a trailing comma on a later line than its inner pattern, with the closing bracket behind it, is
    /// reported, and that the fix gives the bracket a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task ClosingBracketBehindATrailingCommaIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that a comma behind the end of a comment that starts on the line of its inner pattern and spans several
    /// lines stands on that line, as a comma behind a comment on one line does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task CommaBehindACommentThatEndsOnALaterLineIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is [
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
    /// Verifies that a comment that starts the line of an inner pattern or of the closing bracket in the right column keeps
    /// the list pattern from being reported, wherever the token behind the comment stands
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task CommentsInThePlaceOfTheElementAndTheBracketAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is [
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
    /// Verifies that a comment that starts the line of an inner pattern in the wrong column is reported although the inner
    /// pattern behind it stands in its own column, and that the fix moves the comment with the inner pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task CommentThatStartsTheLineOfAnElementOutOfColumnIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that the first of two comments in front of an inner pattern decides the column of its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task TwoCommentsThatStartTheLineOfAnElementOutOfColumnAreReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                       bool M(int[] v)
                                       {
                                           return v is [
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
    /// Verifies that a comment in the right place exempts only the inner pattern behind it, so another one on the line is
    /// reported, and that no fix is offered, because the fix would split the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-COMMENT-011")]
    [Requirement("SHARED-FIX-017")]
    public async Task SecondElementBehindACommentedElementIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
    /// the comma is reported, and that no fix is offered, because the comment stands between the last inner pattern and its
    /// comma
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("FMT-UNSUP-009")]
    public async Task ClosingBracketBehindACommentAndACommaIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
                                                      1,
                                                      2
                                                  /* x */ , ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an inner pattern behind the end of a comment that starts on an earlier line is reported, whatever
    /// column it reaches, and that no fix is offered, because the formatter refuses the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-COMMENT-012")]
    [Requirement("FMT-UNSUP-026")]
    public async Task ElementBehindTheEndOfACommentOfSeveralLinesIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
    [Requirement("RH5306-001")]
    [Requirement("SHARED-COMMENT-012")]
    [Requirement("FMT-UNSUP-026")]
    public async Task ClosingBracketBehindTheEndOfACommentOfSeveralLinesIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
    /// Verifies that a wrapped list pattern without an inner pattern is not reported when its brackets share a column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    public async Task BracketsWithoutAnElementInOneColumnAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is [
                                                  ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a wrapped list pattern that holds only a comment is not reported when its brackets share a column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    public async Task BracketsAroundACommentInOneColumnAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is [
                                                      // none
                                                  ];
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a wrapped list pattern without an inner pattern is reported when its closing bracket stands in another
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-004")]
    public async Task BracketsWithoutAnElementInTwoColumnsAreReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
                                                    ]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(int[] v)
                                       {
                                           return v is [
                                                       ];
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own is neither a bracket nor an inner pattern, so its column is not judged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    public async Task CommentOnItsOwnLineInAnotherColumnIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is [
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
    /// Verifies that a comment behind the opening bracket, behind an inner pattern, and in front of a comma on the same line
    /// leaves a list pattern in its place unreported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    public async Task CommentsBehindElementsInTheirPlaceAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is [ // open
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
    /// Verifies that a comment, a directive, or disabled text between an inner pattern and a comma on a later line does not
    /// keep the comma from being reported, and that no fix is offered, because the formatter refuses the code
    /// </summary>
    /// <param name="gap">Text between the inner pattern and the comma behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n                 ")]
    [DataRow("\n                 // c\n                 ")]
    [DataRow("\n/* c */ ")]
    [DataRow("\n                 /// c\n                 ")]
    [DataRow(" /** c */\n                 ")]
    [DataRow("\n#pragma warning restore\n                 ")]
    [DataRow("\n#if NEVER\n                 + 5\n#endif\n                 ")]
    [Requirement("RH5306-002")]
    [Requirement("FMT-UNSUP-009")]
    public async Task CommaBehindACommentOrADirectiveOnALaterLineIsReportedWithoutAFix(string gap)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
    /// Verifies that a line comment or a delimited comment on lines of its own inside a wrapped list pattern keeps it neither from
    /// being reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first inner pattern, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("                      // c", 0)]
    [DataRow("                      // c", 1)]
    [DataRow("                      // c", 2)]
    [DataRow("                      /* c */", 0)]
    [DataRow("                      /* c */", 1)]
    [DataRow("                      /* c */", 2)]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task CommentOnItsOwnLineInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        await VerifyTriviaInsideTheListLeavesTheReportAndTheFix(trivia, gap);
    }

    /// <summary>
    /// Verifies that a documentation comment on lines of its own inside a wrapped list pattern keeps it neither from being reported
    /// nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first inner pattern, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("                      /// c", 0)]
    [DataRow("                      /// c", 1)]
    [DataRow("                      /// c", 2)]
    [DataRow("                      /** c */", 0)]
    [DataRow("                      /** c */", 1)]
    [DataRow("                      /** c */", 2)]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task DocumentationCommentOnItsOwnLineInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        await VerifyTriviaInsideTheListLeavesTheReportAndTheFix(trivia, gap);
    }

    /// <summary>
    /// Verifies that a directive or disabled text on lines of its own inside a wrapped list pattern keeps it neither from being
    /// reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first inner pattern, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma warning restore", 0)]
    [DataRow("#pragma warning restore", 1)]
    [DataRow("#pragma warning restore", 2)]
    [DataRow("#if NEVER\n9,\n#endif", 0)]
    [DataRow("#if NEVER\n9,\n#endif", 1)]
    [DataRow("#if NEVER\n9,\n#endif", 2)]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task DirectiveInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        await VerifyTriviaInsideTheListLeavesTheReportAndTheFix(trivia, gap);
    }

    /// <summary>
    /// Verifies that a comment behind the opening bracket or behind an inner pattern, on a line the fix only moves, keeps
    /// the list pattern neither from being reported nor from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="bracketLine">The opening bracket and the comment behind it</param>
    /// <param name="elementLine">The first inner pattern and the comment behind it</param>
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
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindTheBracketOrAnElementLeavesTheReportAndTheFix(string bracketLine, string elementLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:←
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
    /// Verifies that a comment on the line of the opening bracket and of an inner pattern does not keep the list pattern
    /// from being reported, and that no fix is offered, because the fix would split the line of the comment
    /// </summary>
    /// <param name="comment">The comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// c")]
    [DataRow("/* c */")]
    [DataRow("/// c")]
    [DataRow("/** c */")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnALineTheFixWouldSplitIsReportedWithoutAFix(string comment)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[1, →
                                                   2]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", comment), "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source.Replace("→", comment), "\r\n"));
    }

    /// <summary>
    /// Verifies that a comment behind the closing bracket does not keep the list pattern from being reported, and that no
    /// fix is offered when the fix would split the line of the comment
    /// </summary>
    /// <param name="comment">The comment and the line break it needs</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// c\n        ")]
    [DataRow("/* c */")]
    [DataRow("/// c\n        ")]
    [DataRow("/** c */")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindTheClosingBracketOnAChangedLineIsReportedWithoutAFix(string comment)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[1,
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
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-017")]
    [Requirement("SHARED-FIX-019")]
    public async Task CommentBehindTheClosingBracketOnAnUnchangedLineLeavesTheFixOffered(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
                                                      1, 2
                                                  ]|} /* two */;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(int[] v)
                                       {
                                           return v is [
                                                           1,
                                                           2
                                                       ] /* two */;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a region directive inside a list pattern does not keep it from being reported, and that no fix is
    /// offered, because the formatter refuses a region directive inside a member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-001")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-023")]
    public async Task RegionInsideAListPatternIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
                              #region R
                                                    1,
                              #endregion
                                                    2
                                                  ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix writes a list pattern inside a tuple on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListInATupleIsWrittenOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      var t = (1, v is {|RH5306:[1,
                                                        2]|});
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           var t = (1, v is [1, 2]);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside a list pattern in a tuple keeps it on several lines, and that the fix then gives
    /// every inner pattern its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListWithACommentInATupleGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      var t = (1, v is {|RH5306:[1,
                                                        // two
                                                        2]|});
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           var t = (1, v is [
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
    /// Verifies that the fix gives every inner pattern its own line when the braces of a lambda block stand between the
    /// tuple and the list pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task ListInALambdaBlockInATupleGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(int[] v)
                                  {
                                      (int, Func<bool>) t = (1, () =>
                                                                {
                                                                    return v is {|RH5306:[1,
                                                                                 2]|};
                                                                });
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           (int, Func<bool>) t = (1, () =>
                                                                     {
                                                                         return v is [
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
    /// Verifies that the fix writes a list pattern inside a for header on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("FMT-BREAK-099")]
    public async Task ListInAForHeaderIsWrittenOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      for (var i = 0; v is {|RH5306:[1,
                                                            2]|}; i++)
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           for (var i = 0; v is [1, 2]; i++)
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside a list pattern in a for header keeps it on several lines, and that the fix then gives
    /// every inner pattern its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("FMT-BREAK-099")]
    public async Task ListWithACommentInAForHeaderGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      for (var i = 0; v is {|RH5306:[1,
                                                            // two
                                                            2]|}; i++)
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           for (var i = 0; v is [
                                                                    1,

                                                                    // two
                                                                    2
                                                                ]; i++)
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix gives every inner pattern its own line when the braces of a lambda block stand between the for
    /// header and the list pattern
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("FMT-BREAK-099")]
    public async Task ListInALambdaBlockInAForHeaderGetsOneElementPerLine(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(int[] v)
                                  {
                                      for (Func<bool> e = () =>
                                                          {
                                                              return v is {|RH5306:[1,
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
                                       void M(int[] v)
                                       {
                                           for (Func<bool> e = () =>
                                                               {
                                                                   return v is [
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
    /// Verifies that the given trivia on lines of its own inside a wrapped list pattern keeps it neither from being reported nor
    /// from being fixed as the formatter lays it out
    /// </summary>
    /// <param name="trivia">The comment, the directive, or the disabled text</param>
    /// <param name="gap">The gap that holds it: above the first inner pattern, above the second one, or above the closing bracket</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTriviaInsideTheListLeavesTheReportAndTheFix(string trivia, int gap)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[] v)
                                  {
                                      return v is {|RH5306:[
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
                                  void M(int[] v)
                                  {
                                      var a = v is {|#0:[
                                                     1,
                                                     2
                                                   ]|};
                                      var b = v is {|#1:[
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
                                       void M(int[] v)
                                       {
                                           var a = v is [
                                                            1,
                                                            2
                                                        ];
                                           var b = v is [
                                                            1,
                                                            2
                                                        ];
                                       }
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}