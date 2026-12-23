using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/>
/// where comment, documentation-comment, or directive lines stand above a member the fix lays out
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests : BatchCodeFixTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer, RH5404ElementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5404-003 example: a one-line documentation comment above a member stays on one line, as written, and is
    /// not spread over three lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsAOneLineDocumentationCommentAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                    /// <summary>x</summary>
                                    int _a; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     /// <summary>x</summary>
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the first FMT-PIPE-037 example: the member int _b moves six columns to the left, and the comment, the
    /// documentation comment, and the region directive above it move with it and keep their text, while the comment line in
    /// column 0 and the pragma line keep their columns; the endregion directive in front of the closing brace is laid out as
    /// before
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-INDENT-009")]
    [Requirement("FMT-INDENT-010")]
    public async Task FixMovesTheLinesAboveAMemberWithTheMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            // c
                                          /// <summary>x</summary>
                                //  int _old;
                                          #region R
                                          #pragma warning disable CS0169
                                          int _b;
                                          #endregion
                                }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       // c
                                     /// <summary>x</summary>
                                 //  int _old;
                                     #region R
                                           #pragma warning disable CS0169
                                     int _b;

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the second FMT-PIPE-037 example: the first line of a comment that spans lines above a member moves with the
    /// member, four columns to the left, and its later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesTheFirstLineOfACommentThatSpansLinesAboveAMemberAndKeepsTheColumnOfItsLaterLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /* c
                                               d */
                                        int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                         /* c
                                                d */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the third FMT-PIPE-037 example: the comment in front of the member's first token on its line is laid out with
    /// that line, the first token moves six columns to the left, and the comment above the member moves with it by the same six
    /// columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesTheLinesAboveAMemberByTheShiftOfItsFirstTokenBehindACommentOnItsLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            // c
                                          /* d */ int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       // c
                                     /* d */ int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the fourth FMT-PIPE-037 example: a documentation comment written behind the code of the member in front and a
    /// comment in front of the closing brace are above no member, and the fix lays them out as before
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutADocumentationCommentWrittenBehindAMemberAndACommentInFrontOfTheClosingBrace(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a; /// <summary>x</summary>
                                    int _b;
                                        // c
                                }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b;

                                     // c
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the fifth FMT-PIPE-037 example: a comment above a member that would start left of the line the declaration
    /// starts on is laid out, while the member keeps its code, and a comment that starts in exactly the indentation of that
    /// line stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutOnlyTheLinesAboveAMemberThatWouldLandLeftOfTheDeclarationsLine(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:K|} { int _a;
                                  // c
                                        int _b = 1+2;
                                    // d
                                        int _c = 3+4; }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class K
                                     {
                                         int _a;
                                         // c
                                         int _b = 1+2;
                                     // d
                                         int _c = 3+4;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the boundary of FMT-PIPE-037 next to the comment that starts in exactly the indentation of the declaration's
    /// line: a comment one column left of it is laid out, and the member keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutACommentAboveAMemberOneColumnLeftOfTheDeclarationsLine(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:K|} { int _a;
                                   // c
                                        int _b = 1+2; }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class K
                                     {
                                         int _a;
                                         // c
                                         int _b = 1+2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in column 0 and a pragma line above a member, which keep their columns, do not count as
    /// lines that would land left of the declaration's line, so the comment above the member stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-INDENT-009")]
    public async Task FixKeepsTheLinesAboveAMemberWhenOnlyLinesThatKeepTheirColumnStandLeftOfTheDeclarationsLine(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:K|} { int _a;
                                // x
                                #pragma warning disable CS0169
                                          // c
                                        int _b; }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class K
                                     {
                                         int _a;
                                 // x
                                 #pragma warning disable CS0169
                                           // c
                                         int _b;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the lines above a member whose later lines would start left of the declaration's line, and which is
    /// therefore laid out as if it were no part, are laid out with it, the blank line in front of them included, and do not
    /// move by its shift
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:E|} { int _a;
                                                // c
                                              void M()
                                    {
                                        M();
                                    } }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class E
                                     {
                                         int _a;

                                         // c
                                         void M()
                                         {
                                             M();
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that indented conditional directives and the disabled text between them above a member that moves keep their
    /// columns, while the member moves six columns to the left
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-INDENT-009")]
    public async Task FixKeepsTheColumnsOfAnIndentedConditionalDirectiveAndItsDisabledTextAboveAMemberThatMoves(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                          #if NEVER
                                            int _old;
                                          #endif
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                           #if NEVER
                                             int _old;
                                           #endif
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a region directive above one member and an endregion directive above the next member move with their
    /// members, six columns to the left, and that the blank line between the two members stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-INDENT-010")]
    public async Task FixMovesARegionDirectiveAboveOneMemberAndAnEndRegionDirectiveAboveTheNextWithTheirMembers(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            #region R
                                          int _b;

                                            #endregion
                                          int _c; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       #region R
                                     int _b;

                                       #endregion
                                     int _c;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that every line of a documentation comment that spans lines above a member moves with the member, six columns
    /// to the left, and keeps its text, whether the documentation comment is parsed or not, because all of its markers start in
    /// one column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesEveryLineOfADocumentationCommentThatSpansLinesWithTheMember(string endOfLine, DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>
                                            /// x
                                            /// </summary>
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /// <summary>
                                       /// x
                                       /// </summary>
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-037 example of a documentation comment whose markers start in different columns, 12, 10, and 14:
    /// the lines above the member are laid out as the phases lay them out, and the member keeps its code, whether the
    /// documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhoseDocumentationCommentMarkersStartInDifferentColumns(string endOfLine,
                                                                                                            DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>
                                          /// x
                                              /// </summary>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the lines above a member are laid out as the phases lay them out, and the member keeps its code, where a
    /// later line of a documentation comment starts its marker in column 0 and the other lines start theirs in column 12,
    /// whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhereALaterDocumentationCommentMarkerStartsInColumnZero(string endOfLine,
                                                                                                            DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>
                                /// x
                                            /// </summary>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the lines above a member are laid out as the phases lay them out, and the member keeps its code, where
    /// the first line of a documentation comment starts its marker in column 0 and the later lines start theirs in column 12,
    /// whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhereOnlyTheFirstDocumentationCommentMarkerStartsInColumnZero(string endOfLine,
                                                                                                                  DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                /// <summary>
                                            /// x
                                            /// </summary>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the lines above a member whose documentation comment markers start in columns 6, 5, and 6, where the member
    /// moves two columns to the left and the later line would start left of the declaration's line, are laid out as the phases
    /// lay them out, and the member keeps its code, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhoseDocumentationCommentMarkersStartInDifferentColumnsAndWouldLandLeftOfTheDeclarationsLine(string endOfLine,
                                                                                                                                                 DocumentationMode documentationMode)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:K|} { int _a;
                                      /// <summary>
                                     /// x
                                      /// </summary>
                                          int _b = 1+2; }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class K
                                     {
                                         int _a;
                                         /// <summary>
                                         /// x
                                         /// </summary>
                                         int _b = 1+2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment that spans lines with every marker in column 0 above a member that moves keeps
    /// column 0 on every line, whether the documentation comment is parsed or not, because all of its markers start in one
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixKeepsADocumentationCommentThatSpansLinesInColumnZeroAboveAMemberThatMoves(string endOfLine,
                                                                                                   DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                /// <summary>
                                /// x
                                /// </summary>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                 /// <summary>
                                 /// x
                                 /// </summary>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that two documentation comments in different columns with a comment line between them are not compared with
    /// each other: every line above the member moves with it, six columns to the left, whether the documentation comments are
    /// parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesTwoDocumentationCommentsInDifferentColumnsWithACommentLineBetweenThemWithTheMember(string endOfLine,
                                                                                                                 DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>x</summary>
                                            // c
                                              /// <remarks>y</remarks>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /// <summary>x</summary>
                                       // c
                                         /// <remarks>y</remarks>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that two documentation comments in different columns with a blank line between them are not compared with each
    /// other: every line above the member moves with it, six columns to the left, and the blank line between the members
    /// stays, whether the documentation comments are parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesTwoDocumentationCommentsInDifferentColumnsWithABlankLineBetweenThemWithTheMember(string endOfLine,
                                                                                                               DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>x</summary>

                                              /// <remarks>y</remarks>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /// <summary>x</summary>

                                         /// <remarks>y</remarks>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the marker of a documentation comment behind a block comment on its line counts with its own column: where
    /// it starts in column 18 and the markers of the next lines in column 12, the lines above the member are laid out as the
    /// phases lay them out, and the member keeps its code, whether the documentation comment is parsed or not. Where it is
    /// parsed, the phases move the documentation comment onto a line of its own behind the block comment (FMT-DOC-001)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhereADocumentationCommentMarkerBehindABlockCommentStartsInAnotherColumnThanTheNextMarkers(string endOfLine,
                                                                                                                                               DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                          /* a */ /// <summary>
                                            /// x
                                            /// </summary>
                                          int _b = 1+2; }
                                """;
        const string parsedFixedData = """
                                       class K
                                       {
                                           int _a;
                                           /* a */
                                           /// <summary>
                                           /// x
                                           /// </summary>
                                           int _b = 1+2;
                                       }
                                       """;
        const string notParsedFixedData = """
                                          class K
                                          {
                                              int _a;
                                              /* a */ /// <summary>
                                              /// x
                                              /// </summary>
                                              int _b = 1+2;
                                          }
                                          """;

        var fixedData = documentationMode == DocumentationMode.None ? notParsedFixedData : parsedFixedData;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment marker behind a block comment on its line is not the first text on its line: where
    /// it starts in column 18 as the markers of the next lines do, the lines above the member are still laid out as the phases
    /// lay them out, and the member keeps its code, whether the documentation comment is parsed or not. Where it is parsed, the
    /// phases move the documentation comment onto a line of its own behind the block comment (FMT-DOC-001)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhereADocumentationCommentMarkerBehindABlockCommentStartsInTheColumnOfTheNextMarkers(string endOfLine,
                                                                                                                                         DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                          /* a */ /// <summary>
                                                  /// x
                                                  /// </summary>
                                          int _b = 1+2; }
                                """;
        const string parsedFixedData = """
                                       class K
                                       {
                                           int _a;
                                           /* a */
                                           /// <summary>
                                           /// x
                                           /// </summary>
                                           int _b = 1+2;
                                       }
                                       """;
        const string notParsedFixedData = """
                                          class K
                                          {
                                              int _a;
                                              /* a */ /// <summary>
                                              /// x
                                              /// </summary>
                                              int _b = 1+2;
                                          }
                                          """;

        var fixedData = documentationMode == DocumentationMode.None ? notParsedFixedData : parsedFixedData;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment marker behind a block comment on a later line of a documentation comment is not the
    /// first text on its line: where all markers start in column 18, the lines above the member are laid out as the phases lay
    /// them out, and the member keeps its code, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhereALaterDocumentationCommentMarkerStandsBehindABlockCommentInTheColumnOfTheOtherMarkers(string endOfLine,
                                                                                                                                               DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                                  /// <summary>
                                          /* a */ /// x
                                                  /// </summary>
                                          int _b = 1+2; }
                                """;
        const string parsedFixedData = """
                                       class K
                                       {
                                           int _a;
                                           /// <summary>
                                           /* a */
                                           /// x
                                           /// </summary>
                                           int _b = 1+2;
                                       }
                                       """;
        const string notParsedFixedData = """
                                          class K
                                          {
                                              int _a;
                                              /// <summary>
                                              /* a */ /// x
                                              /// </summary>
                                              int _b = 1+2;
                                          }
                                          """;

        var fixedData = documentationMode == DocumentationMode.None ? notParsedFixedData : parsedFixedData;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment marker behind the end of a block comment that spans lines is not the first text on
    /// its line: where it starts in column 18 as the markers of the next lines do, the lines above the member are laid out as the
    /// phases lay them out, and the member keeps its code, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutTheLinesAboveAMemberWhereADocumentationCommentMarkerStandsBehindTheEndOfABlockCommentThatSpansLines(string endOfLine,
                                                                                                                                    DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                          /* a
                                             b */ /// <summary>
                                                  /// x
                                                  /// </summary>
                                          int _b = 1+2; }
                                """;
        const string parsedFixedData = """
                                       class K
                                       {
                                           int _a;
                                           /* a
                                                    b */
                                           /// <summary>
                                           /// x
                                           /// </summary>
                                           int _b = 1+2;
                                       }
                                       """;
        const string notParsedFixedData = """
                                          class K
                                          {
                                              int _a;
                                              /* a
                                                       b */ /// <summary>
                                              /// x
                                              /// </summary>
                                              int _b = 1+2;
                                          }
                                          """;

        var fixedData = documentationMode == DocumentationMode.None ? notParsedFixedData : parsedFixedData;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the refusal for documentation comment markers in different columns covers every line above that member, a
    /// comment line in front of the documentation comment included, and no line above another member: the comment above the next
    /// member still moves with it, six columns to the left, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixLaysOutOnlyTheLinesAboveTheMemberWhoseDocumentationCommentMarkersStartInDifferentColumns(string endOfLine,
                                                                                                                  DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            // c
                                            /// <summary>
                                          /// x
                                            /// </summary>
                                          int _b = 1+2;
                                            // d
                                          int _c = 3+4; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     // c
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b = 1+2;
                                       // d
                                     int _c = 3+4;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the whitespace behind a block comment at the end of a line above a member is removed, as behind the member's
    /// own lines, while the whitespace at the end of a single-line comment above the member is part of its text and stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixRemovesTheWhitespaceBehindABlockCommentAboveAMemberAndKeepsTheWhitespaceAtTheEndOfACommentLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /* c */···
                                            // d···
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /* c */
                                       // d···
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a one-line documentation comment in column 0 above a member that moves keeps column 0 and stays on one
    /// line, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixKeepsADocumentationCommentInColumnZeroAboveAMemberThatMoves(string endOfLine, DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                /// <summary>x</summary>
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                 /// <summary>x</summary>
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment above a member without attributes and modifiers moves with the member, six columns
    /// to the left, keeps its text, and keeps documenting that member, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixKeepsTheTextOfADocumentationCommentAboveAMemberWithoutAttributesWhetherParsedOrNot(string endOfLine,
                                                                                                            DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                              /// <summary>x</summary>
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                         /// <summary>x</summary>
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the first line of a delimited documentation comment that spans lines above a member without attributes and
    /// modifiers moves with the member, six columns to the left, and that its later line keeps its column, whether the
    /// documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesTheFirstLineOfADelimitedDocumentationCommentAboveAMemberAndKeepsTheColumnOfItsLaterLine(string endOfLine,
                                                                                                                      DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /** <summary>x</summary>
                                                */
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /** <summary>x</summary>
                                                 */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a member's first attribute list moves with the member, six columns to
    /// the left, and keeps its text, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesADocumentationCommentInFrontOfTheFirstAttributeListWithTheMember(string endOfLine, DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>x</summary>
                                          [System.Obsolete] int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /// <summary>x</summary>
                                     [System.Obsolete] int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a one-line delimited documentation comment in front of a member's first attribute list moves with the
    /// member, six columns to the left, and keeps its text, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesADelimitedDocumentationCommentInFrontOfTheFirstAttributeListWithTheMember(string endOfLine,
                                                                                                        DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /** <summary>x</summary> */
                                          [System.Obsolete] int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /** <summary>x</summary> */
                                     [System.Obsolete] int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment above the attribute list that starts a member moves with the member, six columns to the left
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesACommentAboveTheAttributeListThatStartsAMemberWithTheMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            // c
                                          [System.Obsolete] int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       // c
                                     [System.Obsolete] int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line above a member that holds a block comment in front of a one-line documentation comment, with no
    /// documentation comment line directly above or below it, stays one line, keeps its text, and moves with the member, six
    /// columns to the left, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixKeepsABlockCommentAndADocumentationCommentOnOneLineAboveAMemberAsOneLine(string endOfLine,
                                                                                                  DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /* c */ /// <summary>x</summary>
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                       /* c */ /// <summary>x</summary>
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a pragma line above a member that moves keeps its column and the tab between its tokens; the tab is not in
    /// front of the line, so it withholds nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheColumnAndTheTabBetweenTheTokensOfAPragmaLineAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                          #pragma→warning disable CS0169
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                           #pragma→warning disable CS0169
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the member in front stays behind it, and that the comment above the next
    /// member moves with that member, four columns to the left
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixKeepsTheEndOfLineCommentOfTheMemberInFrontAndMovesTheCommentAboveTheNextMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a; // t
                                          // c
                                        int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a; // t
                                       // c
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the visible output change of a comment in the member's column above a member written two columns right of it:
    /// the member moves two columns to the left, and the comment moves with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesACommentInTheMembersColumnWithAMemberWrittenOffItsColumn(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                    // c
                                      private int _a; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                   // c
                                     private int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the visible output change of a region directive in the member's column above a member written two columns right
    /// of it: the region directive moves two columns to the left with the member, the endregion directive above the next
    /// member, which does not move, keeps its column, and the blank line between the opening brace and the first member is laid
    /// out as before
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-INDENT-010")]
    public async Task FixMovesARegionDirectiveInTheMembersColumnWithAMemberWrittenOffItsColumn(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                    #region R
                                      int _a;
                                    #endregion
                                    int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                   #region R

                                     int _a;
                                     #endregion
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment above an enum member moves with the enum member, six columns to the left; the blank line in
    /// front of it, between the comma and the enum member, is laid out as before
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixMovesACommentAboveAnEnumMemberWithTheEnumMember(string endOfLine)
    {
        const string testData = """
                                enum {|RH5404:E|} { A,
                                            // c
                                          B }
                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     A,

                                       // c
                                     B
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application lays out an outer type and a reported type nested in it as the single fixes do one
    /// after the other, and that the comments above the members of both move with their members
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllMovesTheLinesAboveTheMembersOfAnOuterAndANestedTypeWithTheirMembers(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:A|} { int _a;
                                            // c
                                          class {|RH5404:B|} { int _b;
                                                    // d
                                                  int _c; } }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     int _a;
                                       // c
                                     class B
                                     {
                                         int _b;
                                           // d
                                         int _c;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example: a tab in front of a comment line above a member withholds the fix, also where the
    /// member does not move; the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfACommentAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                →// c
                                    int _a; }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)));
    }

    /// <summary>
    /// Verifies the other side of the SHARED-FIX-013 example: a tab in front of a pragma line above a member, which keeps its
    /// column, withholds nothing, and the line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixIsOfferedForATabInFrontOfAPragmaLineAboveAMemberAndKeepsTheTab(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                →#pragma warning disable CS0169
                                    int _a; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                 →#pragma warning disable CS0169
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of a documentation comment line above a member withholds the fix: the class is reported,
    /// and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →/// <summary>x</summary>
                                          int _b; }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)));
    }

    /// <summary>
    /// Verifies that a tab in front of the first line of a documentation comment above a member whose markers do not line up
    /// withholds nothing: the lines above that member are laid out as the phases lay them out, the tab included, and the member
    /// keeps its code, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixIsOfferedForATabInFrontOfTheFirstLineOfADocumentationCommentAboveAMemberWhoseMarkersDoNotLineUp(string endOfLine,
                                                                                                                         DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →           /// <summary>
                                          /// x
                                              /// </summary>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(ExpandWhitespaceMarkers(testData), fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a tab in front of a later line of a documentation comment above a member whose markers do not line up
    /// withholds nothing: the lines above that member are laid out as the phases lay them out, the tab included, and the member
    /// keeps its code, whether the documentation comment is parsed or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixIsOfferedForATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberWhoseMarkersDoNotLineUp(string endOfLine,
                                                                                                                       DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>
                                →         /// x
                                              /// </summary>
                                          int _b = 1+2; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(ExpandWhitespaceMarkers(testData), fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the other side of the markers condition: a tab in front of the first line of a documentation comment that spans
    /// lines above a member, whose markers line up with the tab counted as one column, withholds the fix, whether the
    /// documentation comment is parsed or not; the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfTheFirstLineOfADocumentationCommentAboveAMemberWhoseMarkersLineUp(string endOfLine,
                                                                                                                      DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →           /// <summary>
                                            /// x
                                            /// </summary>
                                          int _b; }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)), documentationMode);
    }

    /// <summary>
    /// Verifies the other side of the markers condition: a tab in front of a later line of a documentation comment above a
    /// member, whose markers line up with the tab counted as one column, withholds the fix, whether the documentation comment
    /// is parsed or not; the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Diagnose, DisplayName = "LF, parsed")]
    [DataRow("\r\n", DocumentationMode.Diagnose, DisplayName = "CRLF, parsed")]
    [DataRow("\n", DocumentationMode.None, DisplayName = "LF, not parsed")]
    [DataRow("\r\n", DocumentationMode.None, DisplayName = "CRLF, not parsed")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberWhoseMarkersLineUp(string endOfLine,
                                                                                                                    DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                            /// <summary>
                                →           /// x
                                            /// </summary>
                                          int _b; }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)), documentationMode);
    }

    /// <summary>
    /// Verifies that a tab in front of the first line of a comment that spans lines above a member withholds the fix: the class
    /// is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfTheFirstLineOfACommentThatSpansLinesAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →/* c
                                       d */
                                          int _b; }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)));
    }

    /// <summary>
    /// Verifies that a tab in front of a region directive above a member, which moves with the member, withholds the fix: the
    /// class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfARegionDirectiveAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →#region R
                                          int _b;
                                          #endregion
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)));
    }

    /// <summary>
    /// Verifies that a tab in front of a comment line above a member that spans lines withholds the fix, although no line of
    /// the member itself has a tab in front of it: the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task NoFixIsOfferedForATabInFrontOfACommentAboveAMemberThatSpansLines(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →// c
                                          int M(int a,
                                                int b) => a; }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)));
    }

    /// <summary>
    /// Verifies that a tab in front of the later line of a comment that spans lines above a member, which keeps its column,
    /// withholds nothing: the first line moves with the member, six columns to the left, and the later line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixIsOfferedForATabInFrontOfTheLaterLineOfACommentThatSpansLinesAboveAMemberAndKeepsTheTab(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                          /* c
                                →   d */
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /* c
                                 →   d */
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of a line of disabled text above a member, which keeps its column, withholds nothing, and
    /// the line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixIsOfferedForATabInFrontOfDisabledTextAboveAMemberAndKeepsTheTab(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                #if NEVER
                                →int _old;
                                #endif
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                 #if NEVER
                                 →int _old;
                                 #endif
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab on a blank line above a member withholds nothing; the blank line between the two members stays, and
    /// the comment above the member moves with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixIsOfferedForATabOnABlankLineAboveAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a;
                                →
                                          // c
                                          int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;

                                     // c
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab behind a documentation comment written behind the code of the member in front withholds nothing,
    /// because that comment and the trivia behind it are above no member, and the fix lays them out as before
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixIsOfferedForATabInFrontOfAMemberBehindADocumentationCommentWrittenBehindCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { int _a; /// <summary>x</summary>
                                →int _b; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     /// <summary>
                                     /// x
                                     /// </summary>
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of a comment above the reported declaration, which is the declaration's own leading trivia
    /// and above no member, withholds nothing, and the comment keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixIsOfferedForATabInFrontOfACommentAboveTheReportedDeclaration(string endOfLine)
    {
        const string testData = """
                                →// c
                                class {|RH5404:K|} { int _a; }
                                """;
        const string fixedData = """
                                 →// c
                                 class K
                                 {
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies the FMT-CLEAN-011 example of a code fix: the pragma lines above the members lose the whitespace at their end as the
    /// line of the field does, the region directive keeps it, and the fix is offered although it changes that whitespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixRemovesTheWhitespaceAtTheEndOfPragmaLinesAboveMembersAndKeepsItOnARegionLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    #region R···
                                #pragma warning disable CS0169···
                                    int _b;···
                                #pragma warning restore CS0169→
                                    int _c;
                                    #endregion
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     #region R···
                                 #pragma warning disable CS0169
                                     int _b;
                                 #pragma warning restore CS0169
                                     int _c;

                                     #endregion
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that conditional directives, a shebang in a branch the build does not compile, and a comment on an <c>#endif</c>
    /// above a member lose the whitespace at the end of their lines, also where it is part of a directive token's own text, and that
    /// the directive lines above and below the declaration stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration(string endOfLine)
    {
        const string testData = """
                                #pragma warning disable CS0169···
                                class {|RH5404:C|} { int _a;
                                #if NEVER···
                                #:x···
                                #!y···
                                #endif // z···
                                #pragma foo "a···
                                    int _b;
                                }
                                #pragma warning restore CS0169···
                                """;
        const string fixedData = """
                                 #pragma warning disable CS0169···
                                 class C
                                 {
                                     int _a;
                                 #if NEVER
                                 #:x
                                 #!y
                                 #endif // z
                                 #pragma foo "a
                                     int _b;
                                 }
                                 #pragma warning restore CS0169···
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that the directive lines inside the body of a member the fix keeps as written lose the whitespace at their end, as
    /// the member's code lines do, while the spaces between the tokens of its code and between the words of a message stay
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesInsideAMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    void M()
                                    {
                                #pragma warning disable CS0168···
                                        int  x;···
                                #warning a  b···
                                #if NEVER // c···
                                        int y;···
                                #endif→
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     void M()
                                     {
                                 #pragma warning disable CS0168
                                         int  x;
                                 #warning a  b
                                 #if NEVER // c
                                         int y;···
                                 #endif
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is applied when a pragma line above a member ends in an identifier whose last character is
    /// <c>U+FEFF</c>: the identifier stays as written, and the whitespace behind it is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-CLEAN-011")]
    public async Task FixKeepsTheByteOrderMarkOfAnIdentifierAtTheEndOfAPragmaLine(string endOfLine)
    {
        const string byteOrderMark = "\uFEFF";
        const string testData = $$"""
                                  class {|RH5404:C|} { int _a;
                                  #pragma warning disable CS0169{{byteOrderMark}}
                                      int _b;
                                  #pragma warning restore CS0169{{byteOrderMark}}···
                                      int _c;
                                  }
                                  """;
        const string fixedData = $$"""
                                   class C
                                   {
                                       int _a;
                                   #pragma warning disable CS0169{{byteOrderMark}}
                                       int _b;
                                   #pragma warning restore CS0169{{byteOrderMark}}
                                       int _c;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix with every line break of both texts written
    /// as <paramref name="endOfLine"/>, in the given documentation mode
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixWithEndOfLineAndDocumentationMode(string source,
                                                                             string fixedSource,
                                                                             string endOfLine,
                                                                             DocumentationMode documentationMode)
    {
        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class {|#0:A|} { int _a;
                                            // c
                                          int _b; }
                                class {|#1:B|} { int _c;
                                            // d
                                          int _d; }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _a;
                                       // c
                                     int _b;
                                 }
                                 class B
                                 {
                                     int _c;
                                       // d
                                     int _d;
                                 }
                                 """;

        // The comment above the second member of each class moves with that member, six columns to the left (FMT-PIPE-037)
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}