using System.Linq;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// that verify the fix keeps the comments and directives around the semicolon behind a type's closing brace, both where the body is laid out
/// as formatting the declaration lays it out and where it keeps its lines
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a comment behind the closing brace, in front of the semicolon, stays behind the brace where a line of the body
    /// would start left of the declaration's line, so that the body is laid out as formatting the declaration lays it out and the
    /// semicolon goes, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */;", " /* c */", "\n")]
    [DataRow(" /* c */;", " /* c */", "\r\n")]
    [DataRow(" /* c */ /* d */;", " /* c */ /* d */", "\n")]
    [DataRow(" /* c */ /* d */;", " /* c */ /* d */", "\r\n")]
    [DataRow(" /** d */;", " /** d */", "\n")]
    [DataRow(" /** d */;", " /** d */", "\r\n")]
    [DataRow(" /* c\n   d */;", " /* c\n   d */", "\n")]
    [DataRow(" /* c\n   d */;", " /* c\n   d */", "\r\n")]
    [DataRow(" // c\n    ;", " // c", "\n")]
    [DataRow(" // c\n    ;", " // c", "\r\n")]
    [DataRow(" /* c */\n    ;", " /* c */", "\n")]
    [DataRow(" /* c */\n    ;", " /* c */", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentOnTheClosingBracesLineStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in front of the semicolon and one behind it on its line both stay, in their order and each once, also
    /// where both have the same text, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */; // d", " /* c */ // d", "\n")]
    [DataRow(" /* c */; // d", " /* c */ // d", "\r\n")]
    [DataRow(" /* c */; /* d */", " /* c */ /* d */", "\n")]
    [DataRow(" /* c */; /* d */", " /* c */ /* d */", "\r\n")]
    [DataRow(" /* c */; /* c */", " /* c */ /* c */", "\n")]
    [DataRow(" /* c */; /* c */", " /* c */ /* c */", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentsInFrontOfAndBehindTheSemicolonStayWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own behind a blank line, in front of the semicolon, keeps its line and the blank line
    /// when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c", "\n")]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c", "\r\n")]
    [DataRow("\n\n    /* c */\n    ;", "\n\n    /* c */", "\n")]
    [DataRow("\n\n    /* c */\n    ;", "\n\n    /* c */", "\r\n")]
    [DataRow("\n\n    /* c */ ;", "\n\n    /* c */", "\n")]
    [DataRow("\n\n    /* c */ ;", "\n\n    /* c */", "\r\n")]
    [DataRow("\n\n    /// d\n    ;", "\n\n    /// d", "\n")]
    [DataRow("\n\n    /// d\n    ;", "\n\n    /// d", "\r\n")]
    [DataRow(" // c\n\n    // d\n    ;", " // c\n\n    // d", "\n")]
    [DataRow(" // c\n\n    // d\n    ;", " // c\n\n    // d", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentOnItsOwnLineStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own directly below the closing brace gets the blank line that formatting the
    /// declaration writes in front of it, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n    // c\n    ;", "\n\n    // c", "\n")]
    [DataRow("\n    // c\n    ;", "\n\n    // c", "\r\n")]
    [Requirement("FMT-BLANK-011")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentOnItsOwnLineGetsTheBlankLineTheFormatterWritesWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that a directive between the closing brace and the semicolon keeps its line, and that a conditional group that held
    /// only the semicolon stays empty, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169", "\r\n")]
    [DataRow(" // c\n#pragma warning disable CS0169\n    ;", " // c\n#pragma warning disable CS0169", "\n")]
    [DataRow(" // c\n#pragma warning disable CS0169\n    ;", " // c\n#pragma warning disable CS0169", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    // c\n    ;", "\n#pragma warning disable CS0169\n    // c", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    // c\n    ;", "\n#pragma warning disable CS0169\n    // c", "\r\n")]
    [DataRow("\n#if X\n#endif\n    ;", "\n#if X\n#endif", "\n")]
    [DataRow("\n#if X\n#endif\n    ;", "\n#if X\n#endif", "\r\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n#endif", "\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n#endif", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task DirectiveInFrontOfTheSemicolonStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that disabled text between the closing brace and the semicolon stays together with the semicolon, which another
    /// build can read differently, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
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
    /// Verifies the other side: with nothing but the semicolon behind the closing brace, a comment behind the semicolon follows the
    /// brace, once, when the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("; // d", " // d", "\n")]
    [DataRow("; // d", " // d", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentBehindTheSemicolonStaysWhenTheBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
    {
        await VerifyTextBehindTheClosingBraceWhenTheBodyIsLaidOut(gap, fixedGap, endOfLine);
    }

    /// <summary>
    /// Verifies that what stood behind the semicolon on its line stays, once and on a line below the comment or directive nearest in
    /// front of the semicolon where that one ends its line, when the body is laid out as formatting the declaration lays it out, under
    /// LF and CRLF. The lines are compared without their indentation and without blank lines
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="expectedLines">The expected lines from the closing brace on, separated by <c>|</c></param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n    ; // d", "} // c|// d|}", "\n")]
    [DataRow(" // c\n    ; // d", "} // c|// d|}", "\r\n")]
    [DataRow(" /* c */\n    ; // d", "} /* c */|// d|}", "\n")]
    [DataRow(" /* c */\n    ; // d", "} /* c */|// d|}", "\r\n")]
    [DataRow("\n    // c\n    ; /* d */", "}|// c|/* d */|}", "\n")]
    [DataRow("\n    // c\n    ; /* d */", "}|// c|/* d */|}", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ; // d", "}|#pragma warning disable CS0169|// d|}", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ; // d", "}|#pragma warning disable CS0169|// d|}", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task TextOnTheLineOfTheSemicolonStaysBelowTextThatEndsItsLineWhenTheBodyIsLaidOut(string gap, string expectedLines, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> where T : class
                                  {
                                      const string S = """
                              →→a
                              →→""";
                                  }GAP
                              }
                              """";

        var fixedSource = await ApplyCodeFixAsync(ExpandWhitespaceMarkers(source).Replace("GAP", gap).Replace("\n", endOfLine));
        var lines = fixedSource.Split(endOfLine)
                               .Select(static line => line.Trim())
                               .Where(static line => line.Length > 0)
                               .ToList();
        var linesBehindTheBody = lines.Skip(lines.IndexOf("\"\"\";") + 1);

        Assert.AreEqual(expectedLines, string.Join("|", linesBehindTheBody));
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
                                       } /* c */
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("BODY", body), fixedSource.Replace("BODY", fixedBody), endOfLine);
    }

    /// <summary>
    /// Verifies that the text around the semicolon stays where a wrapped line of code, and no raw string literal, would start left of
    /// the declaration's line, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */; // d", " /* c */ // d", "\n")]
    [DataRow(" /* c */; // d", " /* c */ // d", "\r\n")]
    [DataRow(" // c\n    ;", " // c", "\n")]
    [DataRow(" // c\n    ;", " // c", "\r\n")]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c", "\n")]
    [DataRow("\n\n    // c\n    ;", "\n\n    // c", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169", "\r\n")]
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
    /// Verifies that a line comment in front of a semicolon on a line of its own stays behind the closing brace of a type in column 0
    /// whose raw string literal, indented with spaces, would start left of column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task LineCommentStaysBehindTheClosingBraceOfATypeInColumnZero(string endOfLine)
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
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment in front of the semicolon stays for each other kind of type declaration when the body is laid out as
    /// formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="kind">The keywords of the declaration</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("struct", "\n")]
    [DataRow("struct", "\r\n")]
    [DataRow("interface", "\n")]
    [DataRow("interface", "\r\n")]
    [DataRow("record", "\n")]
    [DataRow("record", "\r\n")]
    [DataRow("record struct", "\n")]
    [DataRow("record struct", "\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut(string kind, string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  KIND K<T> {|RH5110:where|} T : class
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
                                       KIND K<T>
                                           where T : class
                                       {
                                           const string S = """
                                                            a
                                                            """;
                                       } /* c */
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source).Replace("KIND", kind), fixedSource.Replace("KIND", kind), endOfLine);
    }

    /// <summary>
    /// Verifies that the comment in front of the semicolon of an extension block stays when its body is laid out as formatting the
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
                                       } /* c */
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the text in front of the semicolon follows the semicolon declaration that formatting makes of an empty type
    /// whose closing brace stands left of the declaration's line, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
    /// <param name="fixedGap">The expected text behind the closing brace</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */;", " /* c */", "\n")]
    [DataRow(" /* c */;", " /* c */", "\r\n")]
    [DataRow(" // c\n    ;", " // c", "\n")]
    [DataRow(" // c\n    ;", " // c", "\r\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    public async Task TextInFrontOfTheSemicolonStaysWhenAnEmptyBodyIsLaidOut(string gap, string fixedGap, string endOfLine)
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
    /// Verifies that the comment in front of the semicolon stays behind the closing brace when a member behind the semicolon is moved
    /// to a line of its own and the body is laid out as formatting the declaration lays it out, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-STRUCT-031")]
    public async Task CommentInFrontOfTheSemicolonStaysWhenTheNextMemberIsMovedToItsOwnLine(string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class K<T> {|RH5110:where|} T : class
                                  {
                                      const string S = """
                              →→a
                              →→""";
                                  } /* c */; class Z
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
                                       } /* c */
                                       class Z
                                       {
                                           int _z;
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the boundary: where every line of a raw string literal starts in exactly the indentation of the
    /// declaration's line, the body keeps its code and its lines, and so do the semicolon and the text around it, under LF and CRLF
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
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
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\n")]
    [DataRow("\n#pragma warning disable CS0169\n    ;", "\n#pragma warning disable CS0169\n    ;", "\r\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n    ;\n#endif", "\n")]
    [DataRow("\n#if !X\n    ;\n#endif", "\n#if !X\n    ;\n#endif", "\r\n")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5110-003")]
    public async Task TextAroundTheSemicolonStaysWithTheSemicolonWhenTheBodyKeepsItsLines(string gap, string fixedGap, string endOfLine)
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

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the fix of a class whose raw string literal, indented with tabs, would start left of the class's line, so that the
    /// body is laid out as formatting the declaration lays it out
    /// </summary>
    /// <param name="gap">The text between the closing brace and the end of the line of its semicolon</param>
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
                                     } /* a */ // b

                                     class B<T>
                                         where T : class
                                     {
                                         int _x = 1
                                                  + 2;
                                     } // c
                                 }
                                 """";

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}