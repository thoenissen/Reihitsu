using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider"/> on a method that shares a line
/// with a brace of its type, with the member in front of it, or with the member behind it, with and without a comment in the
/// gap between them
/// </summary>
[TestClass]
public class RH3202ExpressionStyleMethodsShouldNotBeUsedSharedLineTests : BatchCodeFixTestsBase<RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer, RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix keeps a delimited documentation comment behind the opening brace of the type when the converted
    /// method starts behind it on the brace's line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixKeepsDelimitedDocumentationBehindOpeningBraceWhenMethodSharesItsLine()
    {
        const string testData = "internal class C\n{ /** d */ public int M() {|#0:=> 1|};\n}";
        const string fixedData = "internal class C\n{ /** d */ public int M()\n  {\n      return 1;\n  }\n}";

        await Verify(testData, fixedData, Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind the previous member, in front of the converted method on its
    /// line, belongs to the method and starts the next line with it, and the method is laid out from the column of the line,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixMovesDelimitedDocumentationOntoTheNextLineWithTheMethodWhenItSharesTheLineOfThePreviousMember()
    {
        const string testData = "internal class C\n{\n    private int _a; /** d */ public int M() {|#0:=> 1|};\n}";
        const string fixedData = "internal class C\n{\n    private int _a;\n    /** d */ public int M()\n    {\n        return 1;\n    }\n}";

        await Verify(testData, fixedData, Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a member behind the converted expression body on its line starts on the line after the new closing
    /// brace, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixPutsAMemberBehindTheExpressionBodyOnTheNextLine()
    {
        const string testCode = """
                                class C
                                {
                                    private int _value;

                                    public int GetValue() {|RH3202:=> _value|}; private int _x;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private int _value;

                                     public int GetValue()
                                     {
                                         return _value;
                                     }
                                     private int _x;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies the specification example: when the line of the converted method begins with the header of a type
    /// written on one line, the fix separates neither the member in front of it nor the member behind it, and lays out
    /// the block from the method's column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3202-002")]
    public async Task FixLeavesTheMembersOnTheLinesOfAMethodOfATypeWrittenOnOneLine()
    {
        const string testCode = """
                                namespace N
                                {
                                    class C { int _value; public int GetValue() {|RH3202:=> _value|}; private int _x; }
                                }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     class C { int _value; public int GetValue()
                                                           {
                                                               return _value;
                                                           } private int _x; }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a member behind the converted method, separated from it by a comment on their line, starts the next
    /// line, and the comment stays behind the new closing brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3202-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberBehindTheConvertedMethodAcrossACommentThatStaysBehindTheClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private int _value;

                                    public int GetValue() {|RH3202:=> _value|}; /* c */ private int _x;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private int _value;

                                     public int GetValue()
                                     {
                                         return _value;
                                     } /* c */
                                     private int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the converted method, separated from the member in front of it by a comment on their line, starts the
    /// next line in the column of that line, and the comment stays behind the member in front, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3202-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheConvertedMethodFromTheMemberInFrontAcrossACommentThatStaysBehindThatMember(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private int _value; /* c */ public int GetValue() {|RH3202:=> _value|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private int _value; /* c */
                                     public int GetValue()
                                     {
                                         return _value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: an ordinary comment in the gap behind the converted method and in front of it
    /// stays behind the token in front of it, and the member behind each comment starts the next line in the column of
    /// the line, one fix at a time and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfASharedLineAcrossAComment(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; int M() {|RH3202:=> 1|}; /* c */ int _b;

                                    int _c; /* d */ int N() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int M()
                                     {
                                         return 1;
                                     } /* c */
                                     int _b;

                                     int _c; /* d */
                                     int N()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a documentation comment in the gap belongs to the member behind it and starts the
    /// next line with that member, without a blank line in front of it, where the document is parsed with documentation
    /// comments, one fix at a time and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfADocumentationCommentInTheGap(DocumentationMode documentationMode, string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; int M() {|RH3202:=> 1|}; /** c */ int _b;

                                    int _c; /** d */ int N() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int M()
                                     {
                                         return 1;
                                     }
                                     /** c */ int _b;

                                     int _c;
                                     /** d */ int N()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies that a documentation comment in the gap stays behind the token in front of it, as an ordinary comment does,
    /// where the document is parsed without documentation comments, one fix at a time and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsADocumentationCommentInTheGapBehindTheTokenInFrontWithoutDocumentationParsing(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; int M() {|RH3202:=> 1|}; /** c */ int _b;

                                    int _c; /** d */ int N() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int M()
                                     {
                                         return 1;
                                     } /** c */
                                     int _b;

                                     int _c; /** d */
                                     int N()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: an ordinary comment and a documentation comment in one gap are separated between
    /// them, the ordinary comment staying behind the new closing brace and the documentation comment starting the next line
    /// with the member it documents, where the document is parsed with documentation comments, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfAnOrdinaryAndADocumentationCommentInOneGap(DocumentationMode documentationMode, string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M() {|RH3202:=> 1|}; /* c */ /** d */ int _b;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M()
                                     {
                                         return 1;
                                     } /* c */
                                     /** d */ int _b;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies that an ordinary comment and a documentation comment in one gap both stay behind the new closing brace where
    /// the document is parsed without documentation comments, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsAnOrdinaryAndADocumentationCommentInOneGapBehindTheClosingBraceWithoutDocumentationParsing(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M() {|RH3202:=> 1|}; /* c */ /** d */ int _b;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M()
                                     {
                                         return 1;
                                     } /* c */ /** d */
                                     int _b;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that two ordinary comments in the gap behind the converted method both stay behind the new closing brace, and
    /// the member behind them starts the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTwoCommentsInTheGapBehindTheClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M() {|RH3202:=> 1|}; /* c */ /* d */ int _b;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M()
                                     {
                                         return 1;
                                     } /* c */ /* d */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in the gap in front of the converted method keeps the whitespace in front of it, that the
    /// whitespace behind it goes, so the line of the member in front does not end in whitespace, and that the converted
    /// method starts the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheWhitespaceInFrontOfACommentInTheGapAndRemovesTheWhitespaceBehindIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;   /* c */   int M() {|RH3202:=> 1|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;   /* c */
                                     int M()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the converted method is separated from the members on its line where the gaps hold no trivia at all,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheConvertedMethodAcrossEmptyGaps(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;int M() {|RH3202:=> 1|};int _b;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int M()
                                     {
                                         return 1;
                                     }
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that on a line that begins with a comment and then a member, the members separated across a comment in the
    /// gap start with the whitespace in front of the comment that begins the line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAcrossACommentInTheGapOnALineThatBeginsWithACommentAndAMember(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    /* x */ int _a; int M() {|RH3202:=> 1|}; /* c */ int _b;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* x */ int _a;
                                     int M()
                                     {
                                         return 1;
                                     } /* c */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that on a tab-indented line, the members separated across a comment in the gap start with the tab that stands
    /// at the start of the line, as written, and the converted method is laid out from its column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab(string endOfLine)
    {
        const string testCode = "class C\n{\n\tint _a; int M() {|RH3202:=> 1|}; /* c */ int _b;\n}";
        const string fixedCode = "class C\n{\n\tint _a;\n\tint M()\n {\n     return 1;\n } /* c */\n\tint _b;\n}";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: when the line of the converted method begins with the continuation of a
    /// sibling's wrapped initializer, the chain starts on the line of that sibling, which begins with a member, so the fix
    /// gives the method lines of its own in that line's column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3202-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMethodOnALineThatBeginsWithTheContinuationOfASiblingsInitializer()
    {
        const string testCode = """
                                class C
                                {
                                    int _a = Compute(1,
                                                     2); int Get() {|RH3202:=> _a|};

                                    static int Compute(int a, int b)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a = Compute(1,
                                                      2);
                                     int Get()
                                     {
                                         return _a;
                                     }

                                     static int Compute(int a, int b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the line of the converted method begins with a statement inside a sibling's body, the chain starts
    /// on the line of that sibling, which begins with a member, so the fix gives the method lines of its own in that line's
    /// column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3202-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMethodOnALineThatBeginsWithAStatementOfASiblingsBody()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    void A()
                                    {
                                        A(); } int Get() {|RH3202:=> _a|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     void A()
                                     {
                                         A(); }
                                     int Get()
                                     {
                                         return _a;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the line of the converted method begins with the closing line of a sibling's verbatim string in
    /// column 0, the chain starts on the line of that sibling, which begins with a member, so the fix gives the method lines
    /// of its own in that line's column, not in column 0, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3202-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMethodOnALineThatBeginsWithTheClosingLineOfASiblingsVerbatimString()
    {
        const string testCode = """
                                class C
                                {
                                    string _s = @"a
                                b"; int Get() {|RH3202:=> 1|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     string _s = @"a
                                 b";
                                     int Get()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the line of the converted method begins with the tail of the method's own multi-line comment,
    /// the fix does not separate the member behind it, and the result is the one the fix gave before the shared-line
    /// separation existed, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3202-002")]
    public async Task FixLeavesTheMemberBehindOnALineThatBeginsWithTheTailOfAMultiLineComment()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* a
                                       b */ int Get() {|RH3202:=> _a|}; int _y;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /* a
                                        b */ int Get()
                                     {
                                         return _a;
                                     } int _y;
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the converted method is the first token of its line behind a comment that starts on that line,
    /// the fix still gives the member behind it a line of its own in the column of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3202-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberBehindWhenTheConvertedMethodBeginsItsLineBehindAComment()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* c */ int Get() {|RH3202:=> _a|}; int _y;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /* c */ int Get()
                                     {
                                         return _a;
                                     }
                                     int _y;
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the change doc's example: the closing brace of the type behind the converted method on its line gets a line
    /// of its own, in the column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfTheTypeBehindTheConvertedMethodALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M() {|RH3202:=> 1|}; }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int _a; int M() {|#0:=> 1|}; int _b;

                                    int _c; int N() {|#1:=> 2|};
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      int _a;
                                      int M()
                                      {
                                          return 1;
                                      }
                                      int _b;

                                      int _c;
                                      int N()
                                      {
                                          return 2;
                                      }
                                  }
                                  """;

        // Verifies two methods that share their lines with other members are fixed in one Fix All iteration
        return new FixAllScenario(testData.Replace("\r\n", "\n"),
                                  resultData.Replace("\r\n", "\n"),
                                  Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}