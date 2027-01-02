using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// that verify the fix keeps the comments and directives around the semicolon behind a type's closing brace, and the semicolon
/// where one stands in front of it, both where the body is laid out as formatting the declaration lays it out and where it keeps its
/// lines
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example, parsed without a symbol <c>X</c>, of bodies that are laid out as formatting the declaration
    /// lays them out: a comment or a directive between the closing brace and the semicolon stays, and so does the semicolon, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-INDENT-040")]
    [Requirement("FMT-BLANK-011")]
    public async Task VerifySpecificationExampleOfTextInFrontOfTheSemicolonOfABodyThatIsLaidOut(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  } /* c */;

                                  class L<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  } // d
                                      ; // e

                                  class M<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  }
                                  // f
                                  ;

                                  class N<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  }
                              #pragma warning disable CS0169
                                      ;
                              #pragma warning restore CS0169

                                  class P<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  }
                              #if !X
                                  ;
                              #endif

                                  class Q<T> {|RH5110:where|} T : class
                                  {
                                } /* c */;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       } /* c */;

                                       class L<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       } // d
                                       ; // e

                                       class M<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       }

                                       // f
                                       ;

                                       class N<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       }
                                   #pragma warning disable CS0169
                                       ;
                                   #pragma warning restore CS0169

                                       class P<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       }
                                   #if !X
                                       ;
                                   #endif

                                       class Q<T>
                                           where T : class
                                       {
                                       } /* c */;
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the other side of each condition: only whitespace in front of the semicolon, the semicolon of
    /// a nested type, and a body that keeps its lines, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifySpecificationExampleOfTheOtherSideOfTextInFrontOfTheSemicolon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  }
                                  ;

                                  class L<T> {|RH5110:where|} T : class
                                  {
                                };

                                  class M<T> {|RH5110:where|} T : class
                                  {
                                      class I
                                      {
                                          int _y;
                                      }
                                      /* c */
                                      ;

                                      int _x = 1 +
                                2;
                                  }
                                  /* d */
                                  ;

                                  class N<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                  2;
                                  }
                                  /* c */
                                  ;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       }

                                       class L<T>
                                           where T : class;

                                       class M<T>
                                           where T : class
                                       {
                                           class I
                                           {
                                               int _y;
                                           }

                                           /* c */

                                           int _x = 1
                                                    + 2;
                                       }

                                       /* d */
                                       ;

                                       class N<T>
                                           where T : class
                                       {
                                           int _x = 1 +
                                       2;
                                       }
                                       /* c */
                                       ;
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that ends on the semicolon's line behind the closing brace stays there together with the semicolon
    /// where a line of the body would start left of the declaration's line, so that the body is laid out as formatting the declaration
    /// lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */;", " /* c */;", "\n")]
    [DataRow(" /* c */;", " /* c */;", "\r\n")]
    [DataRow(" /* c */ /* d */;", " /* c */ /* d */;", "\n")]
    [DataRow(" /* c */ /* d */;", " /* c */ /* d */;", "\r\n")]
    [DataRow(" /** d */;", " /** d */;", "\n")]
    [DataRow(" /** d */;", " /** d */;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentOnTheClosingBracesLineStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a type whose semicolon stands behind the closing line of a comment that spans several lines is reported, and the
    /// formatter refuses the code the fix would format, so no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-010")]
    public async Task SemicolonBehindTheLastLineOfAMultiLineCommentIsReportedWithoutFix(string endOfLine)
    {
        const string source = """
                              class K<T> {|RH5110:where|} T : class
                              {
                                  int _a;
                              } /* c
                                 d */;
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind the closing brace stays there and that a semicolon on a later line stays below it, in the column
    /// of the closing brace whatever column it was written in, when the body is laid out as formatting the declaration lays it out,
    /// under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n    ;", " // c\n    ;", "\n")]
    [DataRow(" // c\n    ;", " // c\n    ;", "\r\n")]
    [DataRow(" /* c */\n    ;", " /* c */\n    ;", "\n")]
    [DataRow(" /* c */\n    ;", " /* c */\n    ;", "\r\n")]
    [DataRow(" // c\n        ;", " // c\n    ;", "\n")]
    [DataRow(" // c\n        ;", " // c\n    ;", "\r\n")]
    [DataRow(" // c\n;", " // c\n    ;", "\n")]
    [DataRow(" // c\n;", " // c\n    ;", "\r\n")]
    [DataRow(" // c\n\n\n    ;", " // c\n\n    ;", "\n")]
    [DataRow(" // c\n\n\n    ;", " // c\n\n    ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    public async Task SemicolonBelowACommentStaysInTheColumnOfTheClosingBraceWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in front of the semicolon and one behind it on its line both stay, in their order and each once, also
    /// where both have the same text, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */; // d", " /* c */; // d", "\n")]
    [DataRow(" /* c */; // d", " /* c */; // d", "\r\n")]
    [DataRow(" /* c */; /* d */", " /* c */; /* d */", "\n")]
    [DataRow(" /* c */; /* d */", " /* c */; /* d */", "\r\n")]
    [DataRow(" /* c */; /* c */", " /* c */; /* c */", "\n")]
    [DataRow(" /* c */; /* c */", " /* c */; /* c */", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentsInFrontOfAndBehindTheSemicolonStayWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a line comment on a line of its own behind a blank line, in front of the semicolon, keeps its line and the
    /// blank line, and that the semicolon stays, when the body is laid out as formatting the declaration lays it out, under LF and
    /// CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c\n    ;", "\n")]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c\n    ;", "\r\n")]
    [DataRow(" // c\n\n    // d\n    ;", " // c\n\n    // d\n    ;", "\n")]
    [DataRow(" // c\n\n    // d\n    ;", " // c\n\n    // d\n    ;", "\r\n")]
    [DataRow("\n\n    // c\n\n    ;", "\n\n    // c\n\n    ;", "\n")]
    [DataRow("\n\n    // c\n\n    ;", "\n\n    // c\n\n    ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task LineCommentOnItsOwnLineStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a delimited comment on a line of its own behind a blank line, in front of the semicolon, keeps its line and the
    /// blank line, and that the semicolon stays, when the body is laid out as formatting the declaration lays it out, under LF and
    /// CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n\n    /* c */\n    ;", "\n\n    /* c */\n    ;", "\n")]
    [DataRow("\n\n    /* c */\n    ;", "\n\n    /* c */\n    ;", "\r\n")]
    [DataRow("\n\n    /* c */ ;", "\n\n    /* c */ ;", "\n")]
    [DataRow("\n\n    /* c */ ;", "\n\n    /* c */ ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task DelimitedCommentOnItsOwnLineStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment on a line of its own behind a blank line, in front of the semicolon, keeps its line and
    /// the blank line, and that the semicolon stays, when the body is laid out as formatting the declaration lays it out, under LF
    /// and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n\n    /// d\n    ;", "\n\n    /// d\n    ;", "\n")]
    [DataRow("\n\n    /// d\n    ;", "\n\n    /// d\n    ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task DocumentationCommentOnItsOwnLineStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own directly below the closing brace or below a comment gets the blank line the
    /// formatter writes in front of it, and that it and the semicolon get the column of the closing brace whatever column they were
    /// written in, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n    // c\n    ;", "\n\n    // c\n    ;", "\n")]
    [DataRow("\n    // c\n    ;", "\n\n    // c\n    ;", "\r\n")]
    [DataRow("\n// c\n;", "\n\n    // c\n    ;", "\n")]
    [DataRow("\n// c\n;", "\n\n    // c\n    ;", "\r\n")]
    [DataRow("\n        // c\n        ;", "\n\n    // c\n    ;", "\n")]
    [DataRow("\n        // c\n        ;", "\n\n    // c\n    ;", "\r\n")]
    [DataRow("\n    /// d\n    ;", "\n\n    /// d\n    ;", "\n")]
    [DataRow("\n    /// d\n    ;", "\n\n    /// d\n    ;", "\r\n")]
    [DataRow(" // c\n    // d\n    ;", " // c\n\n    // d\n    ;", "\n")]
    [DataRow(" // c\n    // d\n    ;", " // c\n\n    // d\n    ;", "\r\n")]
    [Requirement("FMT-BLANK-011")]
    [Requirement("FMT-INDENT-040")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentOnItsOwnLineGetsTheBlankLineTheFormatterWritesWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that begins the line of the semicolon gets the column of the closing brace and no blank line in front of
    /// it, and that the semicolon stays behind it, when the body is laid out as formatting the declaration lays it out, under LF and
    /// CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n    /* c */ ;", "\n    /* c */ ;", "\n")]
    [DataRow("\n    /* c */ ;", "\n    /* c */ ;", "\r\n")]
    [DataRow("\n        /* c */ ;", "\n    /* c */ ;", "\n")]
    [DataRow("\n        /* c */ ;", "\n    /* c */ ;", "\r\n")]
    [DataRow("\n/* c */ ;", "\n    /* c */ ;", "\n")]
    [DataRow("\n/* c */ ;", "\n    /* c */ ;", "\r\n")]
    [DataRow(" // c\n    /* d */ ;", " // c\n    /* d */ ;", "\n")]
    [DataRow(" // c\n    /* d */ ;", " // c\n    /* d */ ;", "\r\n")]
    [Requirement("FMT-INDENT-040")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentThatBeginsTheLineOfTheSemicolonStaysInFrontOfItWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a pragma between the closing brace and the semicolon keeps its line, and that the semicolon stays below it, in
    /// the column of the closing brace, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [DataRow(" // c\n#pragma warning disable CS0169\n    ;", " // c\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow(" // c\n#pragma warning disable CS0169\n    ;", " // c\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    // c\n    ;", "\n#pragma warning disable CS0169\n    // c\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    // c\n    ;", "\n#pragma warning disable CS0169\n    // c\n    ;", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n        ;", "\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n        ;", "\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    public async Task PragmaInFrontOfTheSemicolonStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional directive between the closing brace and the semicolon keeps its line, and that the semicolon
    /// stays below it or inside the conditional group that holds it, in the column of the closing brace, when the body is laid out
    /// as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#if X\n#endif\n    ;", "\n#if X\n#endif\n    ;", "\n")]
    [DataRow("\n#if X\n#endif\n    ;", "\n#if X\n#endif\n    ;", "\r\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n    ;\n#endif", "\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n    ;\n#endif", "\r\n")]
    [DataRow("\n#if !X\n;\n#endif", "\n#if !X\n    ;\n#endif", "\n")]
    [DataRow("\n#if !X\n;\n#endif", "\n#if !X\n    ;\n#endif", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    public async Task ConditionalDirectiveInFrontOfTheSemicolonStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that disabled text between the closing brace and the semicolon stays together with the semicolon when the body is laid
    /// out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#if X\n    class G { }\n#endif\n    ;", "\n#if X\n    class G { }\n#endif\n    ;", "\n")]
    [DataRow("\n#if X\n    class G { }\n#endif\n    ;", "\n#if X\n    class G { }\n#endif\n    ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task DisabledTextInFrontOfTheSemicolonStaysWithTheSemicolonWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: with only whitespace and line breaks between the closing brace and the semicolon, the semicolon
    /// goes when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(";", "", "\n")]
    [DataRow(";", "", "\r\n")]
    [DataRow("\n    ;", "", "\n")]
    [DataRow("\n    ;", "", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task SemicolonWithOnlyWhitespaceInFrontOfItGoesWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that what stood behind the semicolon on its line stays behind it, once, where the semicolon stands on a line below the
    /// comment or directive in front of it, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n    ; // d", " // c\n    ; // d", "\n")]
    [DataRow(" // c\n    ; // d", " // c\n    ; // d", "\r\n")]
    [DataRow(" /* c */\n    ; // d", " /* c */\n    ; // d", "\n")]
    [DataRow(" /* c */\n    ; // d", " /* c */\n    ; // d", "\r\n")]
    [DataRow("\n\n    // c\n    ; /* d */", "\n\n    // c\n    ; /* d */", "\n")]
    [DataRow("\n\n    // c\n    ; /* d */", "\n\n    // c\n    ; /* d */", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ; // d", "\n#pragma warning disable CS0169\n    ; // d", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ; // d", "\n#pragma warning disable CS0169\n    ; // d", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task TextBehindASemicolonOnALaterLineStaysBehindItWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment in front of the semicolon stays whatever keeps the body from keeping its lines: a raw string literal
    /// indented with tabs or with spaces, interpolated or not, or a wrapped line of code, left of the declaration's line, under LF
    /// and CRLF
    /// </summary>
    /// <param name="body">The field of the body</param>
    /// <param name="fixedBody">The expected field</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("string _s = \"\"\"\n  a\n  \"\"\";", "string _s = \"\"\"\n                    a\n                    \"\"\";", "\n")]
    [DataRow("string _s = \"\"\"\n  a\n  \"\"\";", "string _s = \"\"\"\n                    a\n                    \"\"\";", "\r\n")]
    [DataRow("string _s = $\"\"\"\n\t\t{1}\n\t\t\"\"\";", "string _s = $\"\"\"\n                     {1}\n                     \"\"\";", "\n")]
    [DataRow("string _s = $\"\"\"\n\t\t{1}\n\t\t\"\"\";", "string _s = $\"\"\"\n                     {1}\n                     \"\"\";", "\r\n")]
    [DataRow("string _s = $\"\"\"\n  {1}\n  \"\"\";", "string _s = $\"\"\"\n                     {1}\n                     \"\"\";", "\n")]
    [DataRow("string _s = $\"\"\"\n  {1}\n  \"\"\";", "string _s = $\"\"\"\n                     {1}\n                     \"\"\";", "\r\n")]
    [DataRow("int _x = 1 +\n  2;", "int _x = 1\n                 + 2;", "\n")]
    [DataRow("int _x = 1 +\n  2;", "int _x = 1\n                 + 2;", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentInFrontOfTheSemicolonStaysForEveryBodyThatCannotKeepItsLines(string body, string fixedBody, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      BODY
                                  } /* c */;
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           BODY
                                       } /* c */;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("BODY", body), fixedSource.Replace("BODY", fixedBody), endOfLine);
    }

    /// <summary>
    /// Verifies that the text around the semicolon stays where a wrapped line of code, and no raw string literal, would start left of
    /// the declaration's line, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */; // d", " /* c */; // d", "\n")]
    [DataRow(" /* c */; // d", " /* c */; // d", "\r\n")]
    [DataRow(" // c\n    ;", " // c\n    ;", "\n")]
    [DataRow(" // c\n    ;", " // c\n    ;", "\r\n")]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c\n    ;", "\n")]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c\n    ;", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task TextAroundTheSemicolonStaysBehindABodyWithAWrappedLineLeftOfTheDeclaration(string gap, string fixedGap, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  }GAP
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           int _x = 1
                                                    + 2;
                                       }GAP
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("GAP", gap), fixedSource.Replace("GAP", fixedGap), endOfLine);
    }

    /// <summary>
    /// Verifies that a line comment stays behind the closing brace of a type in column 0, and the semicolon below it in that column,
    /// where the type's raw string literal, indented with spaces, would start left of column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task LineCommentAndSemicolonStayBehindTheClosingBraceOfATypeInColumnZero(string endOfLine)
    {
        const string source = """"
                              class E<T> {|RH5110:where|} T : class
                                  {
                                  string _s = """
                                a
                                """;
                                  } // c
                                  ;
                              """";
        const string fixedSource = """"
                                   class E<T>
                                       where T : class
                                   {
                                       string _s = """
                                                   a
                                                   """;
                                   } // c
                                   ;
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment and the semicolon behind it stay for each other kind of type declaration when the body is laid out as
    /// formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="head">The declaration in front of its constraint clause</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("struct K<T>", "\n")]
    [DataRow("struct K<T>", "\r\n")]
    [DataRow("interface K<T>", "\n")]
    [DataRow("interface K<T>", "\r\n")]
    [DataRow("record K<T>", "\n")]
    [DataRow("record K<T>", "\r\n")]
    [DataRow("record struct K<T>", "\n")]
    [DataRow("record struct K<T>", "\r\n")]
    [DataRow("union K<T>(T, string)", "\n")]
    [DataRow("union K<T>(T, string)", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut(string head, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  HEAD {|RH5110:where|} T : class
                                  {
                                      const string S = """
                              →→a
                              →→""";
                                  } /* c */;
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       HEAD
                                           where T : class
                                       {
                                           const string S = """
                                                            a
                                                            """;
                                       } /* c */;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source).Replace("HEAD", head), fixedSource.Replace("HEAD", head), endOfLine);
    }

    /// <summary>
    /// Verifies that the comment and the semicolon behind an extension block stay when its body is laid out as formatting the
    /// declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentInFrontOfTheSemicolonOfAnExtensionBlockStaysWhenTheBodyIsLaidOut(string endOfLine)
    {
        const string source = """"
                              static class S
                              {
                                  extension<T>(T t) {|RH5110:where|} T : class
                                  {
                                      public string M()
                                      {
                                          return """
                              →→a
                              →→""";
                                      }
                                  } /* c */;
                              }
                              """";
        const string fixedSource = """"
                                   static class S
                                   {
                                       extension<T>(T t)
                                           where T : class
                                       {
                                           public string M()
                                           {
                                               return """
                                                      a
                                                      """;
                                           }
                                       } /* c */;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty type whose closing brace stands left of the declaration's line keeps its braces, laid out as formatting the
    /// declaration lays them out, where a comment or a directive in front of the semicolon keeps the semicolon, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */;", " /* c */;", "\n")]
    [DataRow(" /* c */;", " /* c */;", "\r\n")]
    [DataRow(" // c\n    ;", " // c\n    ;", "\n")]
    [DataRow(" // c\n    ;", " // c\n    ;", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [DataRow("\n    // c\n    ;", "\n\n    // c\n    ;", "\n")]
    [DataRow("\n    // c\n    ;", "\n\n    // c\n    ;", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task EmptyTypeKeepsItsBracesAndItsSemicolonBehindTextWhenItsBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                }GAP
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                       }GAP
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("GAP", gap), fixedSource.Replace("GAP", fixedGap), endOfLine);
    }

    /// <summary>
    /// Verifies the other side: an empty type whose closing brace stands left of the declaration's line becomes a semicolon
    /// declaration where only whitespace and line breaks stand in front of the semicolon, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(";", "", "\n")]
    [DataRow(";", "", "\r\n")]
    [DataRow("\n    ;", "", "\n")]
    [DataRow("\n    ;", "", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task EmptyTypeBecomesASemicolonDeclarationWithOnlyWhitespaceInFrontOfTheSemicolonWhenItsBodyIsLaidOut(string gap,
                                                                                                                       string fixedGap,
                                                                                                                       string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                }GAP
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class;GAP
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("GAP", gap), fixedSource.Replace("GAP", fixedGap), endOfLine);
    }

    /// <summary>
    /// Verifies that the comment and the semicolon stay behind the closing brace when a member behind the semicolon is moved
    /// to a line of its own and the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through its semicolon</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n    ;", "\n")]
    [DataRow(" // c\n    ;", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentAndSemicolonStayWhenTheNextMemberIsMovedToItsOwnLine(string gap, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      const string S = """
                              →→a
                              →→""";
                                  }GAP class Z
                                  {
                                      int _z;
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           const string S = """
                                                            a
                                                            """;
                                       }GAP
                                       class Z
                                       {
                                           int _z;
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source).Replace("GAP", gap), fixedSource.Replace("GAP", gap), endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the semicolon of a type withholds the fix that would remove the semicolon, and one
    /// between the closing brace and the semicolon withholds the fix that would move the member behind it to a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnALineBehindTheClosingBraceThatTheFixChangesWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  }; // d

                                  class L<T> {|RH5110:where|} T : class
                                  {
                                }; // e

                                  class M<T> {|RH5110:where|} T : class
                                  {
                                      int _x = 1 +
                                2;
                                  } /* c */; class Z
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the boundary: where every line of a raw string literal starts in exactly the indentation of the
    /// declaration's line, the body keeps its code and its lines, and so do the semicolon and the comments around it, under LF and
    /// CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */;", " /* c */;", "\n")]
    [DataRow(" /* c */;", " /* c */;", "\r\n")]
    [DataRow(" /* c */; // d", " /* c */; // d", "\n")]
    [DataRow(" /* c */; // d", " /* c */; // d", "\r\n")]
    [DataRow(" /** d */;", " /** d */;", "\n")]
    [DataRow(" /** d */;", " /** d */;", "\r\n")]
    [DataRow(" // c\n    ; // d", " // c\n    ; // d", "\n")]
    [DataRow(" // c\n    ; // d", " // c\n    ; // d", "\r\n")]
    [DataRow("\n    // c\n    ;", "\n    // c\n    ;", "\n")]
    [DataRow("\n    // c\n    ;", "\n    // c\n    ;", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    public async Task CommentAroundTheSemicolonStaysWithTheSemicolonWhenTheBodyKeepsItsLines(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyKeepsItsLines(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the boundary: where every line of a raw string literal starts in exactly the indentation of the
    /// declaration's line, the body keeps its code and its lines, and so do the semicolon and the directives around it, under LF and
    /// CRLF
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n    ;\n#endif", "\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n    ;\n#endif", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    public async Task DirectiveAroundTheSemicolonStaysWithTheSemicolonWhenTheBodyKeepsItsLines(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyKeepsItsLines(gap, fixedGap, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the fix of a class whose raw string literal, indented with tabs, would start left of the class's line, so that the
    /// body is laid out as formatting the declaration lays it out
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      const string S = """
                              →→a
                              →→""";
                                  }GAP
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           const string S = """
                                                            a
                                                            """;
                                       }GAP
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source).Replace("GAP", gap), fixedSource.Replace("GAP", fixedGap), endOfLine);
    }

    /// <summary>
    /// Verifies the text behind the closing brace after the fix, where every line of a raw string literal of the body starts in
    /// exactly the indentation of the declaration's line
    /// </summary>
    /// <param name="gap">The text behind the closing brace, through the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTextBehindTheClosingBraceWhenTheBodyKeepsItsLines(string gap, string fixedGap, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      int  _x;
                                      string _s = """
                              →→→→a
                              →→→→""";
                                  }GAP
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class K<T>
                                           where T : class
                                       {
                                           int  _x;
                                           string _s = """
                                       a
                                       """;
                                       }GAP
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source).Replace("GAP", gap), fixedSource.Replace("GAP", fixedGap), endOfLine);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """"
                                namespace N
                                {
                                    class A<T> {|#0:where|} T : class
                                    {
                                        string _s = """
                                  a
                                  """;
                                    } /* a */; // b

                                    class B<T> {|#1:where|} T : class
                                    {
                                        int _x = 1 +
                                  2;
                                    } // c
                                    ;
                                }
                                """";
        const string fixedCode = """"
                                 namespace N
                                 {
                                     class A<T>
                                         where T : class
                                     {
                                         string _s = """
                                                     a
                                                     """;
                                     } /* a */; // b

                                     class B<T>
                                         where T : class
                                     {
                                         int _x = 1
                                                  + 2;
                                     } // c
                                     ;
                                 }
                                 """";

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}