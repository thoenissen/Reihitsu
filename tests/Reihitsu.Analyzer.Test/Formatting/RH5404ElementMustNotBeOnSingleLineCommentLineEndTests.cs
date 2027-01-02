using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/>
/// where a line of a comment or of disabled text in or around the declaration ends in whitespace, or in another line break than the
/// document's. In every fixture, <c>·</c> marks a space
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineCommentLineEndTests : BatchCodeFixTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer, RH5404ElementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of the change: the comments inside the class and the one behind its closing brace lose the whitespace at the end
    /// of their line, the comment above the class and the disabled text inside it keep it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-043")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixCleansTheCommentsOfTheClassAndKeepsTheOneAboveItAndTheDisabledText(string endOfLine)
    {
        const string testData = """
                                // zero···
                                class {|RH5404:C|} { int _a;
                                    // one···
                                    int _b;···
                                    int _c; // two···
                                #if NEVER
                                    int _d;···
                                #endif
                                } // three···
                                """;
        const string fixedData = """
                                 // zero···
                                 class C
                                 {
                                     int _a;
                                     // one
                                     int _b;
                                     int _c; // two
                                 #if NEVER
                                     int _d;···
                                 #endif
                                 } // three
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that the comments inside a member the fix keeps as written, and inside the documentation comment above a member, lose the
    /// whitespace at the end of their lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-037")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixCleansTheCommentsInsideAndAboveAMemberItKeeps(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;

                                    /// <summary>
                                    /// One···
                                    ///·
                                    /// Two
                                    /// </summary>
                                    void M()
                                    {
                                        // three···
                                        N( 1,2 ); /* four···
                                                     five */
                                    }
                                    void N(int a, int b) { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;

                                     /// <summary>
                                     /// One
                                     ///
                                     /// Two
                                     /// </summary>
                                     void M()
                                     {
                                         // three
                                         N( 1,2 ); /* four
                                                      five */
                                     }
                                     void N(int a, int b) { }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered although it removes the whitespace at the end of a comment behind code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhereItRemovesTheWhitespaceAtTheEndOfACommentBehindCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    int _b; // one···
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     int _b; // one
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered where it removes the whitespace at the end of the first line of a block comment behind code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhereItRemovesTheWhitespaceAtTheEndOfALineInsideABlockCommentBehindCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    int _b; /* one···
                                               two */
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     int _b; /* one
                                                two */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered where two lines hold the same code and comment and only one of the comments ends in whitespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhereTwoCommentsDifferOnlyInTheWhitespaceAtTheirEnd(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    int _b; // one···
                                    void M()
                                    {
                                        int _b; // one
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     int _b; // one
                                     void M()
                                     {
                                         int _b; // one
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the boundary: whitespace behind the closing <c>*/</c> of a comment is not part of the comment, so
    /// removing it changes the line on which the comment stands with code, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedForWhitespaceBehindABlockCommentBehindCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    int _b; /* one */···
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(testData, endOfLine)));
    }

    /// <summary>
    /// Verifies the example of the change: three CRLF line breaks inside a block comment and three LF outside it are a tie, so the fix writes
    /// CRLF, into the comment as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-PIPE-007")]
    [Requirement("SHARED-FIX-008")]
    public async Task LineBreaksInsideACommentCountForTheLineEndingTheFixWrites()
    {
        const string testData = "class {|RH5404:C|} { int _a;\n    /* a\r\n       b\r\n       c\r\n       d */\n    int _b;\n}";
        const string fixedData = "class C\r\n{\r\n    int _a;\r\n    /* a\r\n       b\r\n       c\r\n       d */\r\n    int _b;\r\n}";

        await VerifyExactCodeFix(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a single CRLF line break inside a block comment of the class becomes LF in a file of LF line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("SHARED-FIX-008")]
    public async Task ForeignLineBreakInsideACommentOfTheClassGetsTheLineEndingOfTheDocument()
    {
        const string testData = "class {|RH5404:C|} { int _a;\n    /* a\r\n       b */\n    int _b;\n}";
        const string fixedData = "class C\n{\n    int _a;\n    /* a\n       b */\n    int _b;\n}";

        await VerifyExactCodeFix(testData, fixedData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class {|#0:A|} { int _a;
                                    int _b; // one···
                                }

                                class {|#1:B|} { int _a;
                                    // two···
                                    int _b;
                                }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _a;
                                     int _b; // one
                                 }

                                 class B
                                 {
                                     int _a;
                                     // two
                                     int _b;
                                 }
                                 """;

        // Each fix removes the whitespace at the end of the comment in its own class
        return new FixAllScenario(ExpandWhitespaceMarkers(testCode),
                                  fixedCode,
                                  Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}