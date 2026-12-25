using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider"/> on the blank lines and comments in front of the
/// moved <c>break</c>, and on the comments that span several lines and withhold the fix
/// </summary>
[TestClass]
public class RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests : BatchCodeFixTestsBase<RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer, RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Placeholder for a line that holds only spaces and a tab, which the tests replace with that whitespace
    /// </summary>
    private const string WhitespaceLinePlaceholder = "WHITESPACE_LINE";

    /// <summary>
    /// Whitespace of a blank line that holds spaces
    /// </summary>
    private const string WhitespaceLine = "        ";

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the specification example: the fix removes one blank line, and two blank lines, in front of the break, so
    /// the break stands directly below the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixRemovesOneOrSeveralBlankLinesInFrontOfTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();


                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix removes a blank line behind the opening brace of a block that holds only
    /// the break, and the empty block stays
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixRemovesBlankLineBehindOpeningBraceWhenTheBreakIsTheOnlyStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                 }
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment that no blank line separates from the break moves with it, a comment
    /// above a blank line stays in the block, and the run of blank lines that ends with the last blank line is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixSplitsCommentsInFrontOfTheBreakAtTheLastBlankLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    // leave the section
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    // about A

                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A();

                                                    // first

                                                    // second
                                                    {|RH7501:break|}; // done
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 // leave the section
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                     // about A
                                                 }
                                                 break;

                                             case 3:
                                                 {
                                                     A();

                                                     // first
                                                 }
                                                 // second
                                                 break; // done
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a documentation comment of either form and a comment that spans several lines,
    /// each above a blank line, stay in the block whole and do not withhold the fix in any documentation mode, and the blank
    /// line is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock(string endOfLine,
                                                                                                  DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /// about A

                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    /* about
                                                       A */

                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    /** about A */

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                     /// about A
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                     /* about
                                                        A */
                                                 }
                                                 break;

                                             case 3:
                                                 {
                                                     A();
                                                     /** about A */
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example: a comment that spans several lines and would move with the break, above it or
    /// behind it on its line, withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenACommentThatSpansSeveralLinesWouldMoveWithTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    /* leave
                                                       the section */
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /* leave
                                                              the section */
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a blank line in front of the break that holds spaces counts as blank and is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixRemovesBlankLineThatHoldsSpaces(string endOfLine)
    {
        var testCode = """
                       class C
                       {
                           void M(int x)
                           {
                               switch (x)
                               {
                                   case 1:
                                       {
                                           A();
                       WHITESPACE_LINE
                                           {|RH7501:break|};
                                       }
                               }
                           }

                           void A()
                           {
                           }
                       }
                       """;

        var fixedCode = """
                        class C
                        {
                            void M(int x)
                            {
                                switch (x)
                                {
                                    case 1:
                                        {
                                            A();
                                        }
                                        break;
                                }
                            }

                            void A()
                            {
                            }
                        }
                        """;

        testCode = testCode.Replace(WhitespaceLinePlaceholder, WhitespaceLine);
        fixedCode = fixedCode.Replace(WhitespaceLinePlaceholder, WhitespaceLine);

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line holding spaces in front of a comment that stays in the block is kept as
    /// written, while the last blank line in front of the break is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsTheWhitespaceOfABlankLineThatStaysInTheBlock(string endOfLine)
    {
        var testCode = """
                       class C
                       {
                           void M(int x)
                           {
                               switch (x)
                               {
                                   case 1:
                                       {
                                           A();
                       WHITESPACE_LINE
                                           // first

                                           {|RH7501:break|};
                                       }
                               }
                           }

                           void A()
                           {
                           }
                       }
                       """;

        var fixedCode = """
                        class C
                        {
                            void M(int x)
                            {
                                switch (x)
                                {
                                    case 1:
                                        {
                                            A();
                        WHITESPACE_LINE
                                            // first
                                        }
                                        break;
                                }
                            }

                            void A()
                            {
                            }
                        }
                        """;

        testCode = testCode.Replace(WhitespaceLinePlaceholder, WhitespaceLine);
        fixedCode = fixedCode.Replace(WhitespaceLinePlaceholder, WhitespaceLine);

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix removes the blank line in front of a break that a comment precedes on its line, and moves the
    /// comment with the break
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixRemovesBlankLineInFrontOfACommentOnTheBreaksLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    /* exit */ {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 /* exit */ break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty line inside a comment that spans several lines is not a blank line, so the comment would move
    /// with the break whole and the fix is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenACommentWithAnEmptyLineInsideItWouldMoveWithTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /* a

                                                       b */
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a documentation comment that a blank line separates from the break stays in the block, does not
    /// withhold the fix in any documentation mode, and the blank line is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsDocumentationCommentAboveABlankLineInTheBlock(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /// note

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                     /// note
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the comments in front of a break that is the block's only statement are split at the last blank line:
    /// a comment directly above the break moves, and a comment above the blank line stays in the block
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixSplitsCommentsInFrontOfABreakThatIsTheOnlyStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {

                                                    // leave the section
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    // nothing to do

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                 }
                                                 // leave the section
                                                 break;

                                             case 2:
                                                 {
                                                     // nothing to do
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that stays in the block stands in front of a comment between the break and the closing
    /// brace, in the order they were written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsTheOrderOfAStayingCommentAndACommentBehindTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    // about A

                                                    {|RH7501:break|};
                                                    // after
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                     // about A
                                                     // after
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix removes only the blank line in front of the break and keeps a blank line between the break and
    /// the closing brace in the block
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsBlankLineBetweenTheBreakAndTheClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    {|RH7501:break|};

                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();

                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix removes only the blank line in front of the break, and keeps the blank line between the
    /// statements in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsBlankLinesBetweenEarlierStatements(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    A();

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();

                                                     A();
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the statement in front of the break, and behind the block's opening brace, stays on
    /// its line, and the blank line in front of the break is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsTheEndOfLineCommentOfTheTokenInFrontOfTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A(); // a

                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                { // open

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A(); // a
                                                 }
                                                 break;

                                             case 2:
                                                 { // open
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that starts on the line of the statement in front of the break and spans several lines stays
    /// behind that statement and does not withhold the fix, with and without a blank line in front of the break
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsAMultiLineCommentBehindTheTokenInFrontOfTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A(); /* about
                                                            A */
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A(); /* about
                                                            A */

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A(); /* about
                                                             A */
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A(); /* about
                                                             A */
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that spans several lines between the break keyword and its semicolon withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenACommentInsideTheBreakStatementSpansSeveralLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    {|RH7501:break|} /* leave
                                                             the section */;
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a delimited comment of one line moves with the break, and that a comment of one line directly above
    /// the break moves while a comment that spans several lines above the last blank line stays in the block
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixMovesOneLineCommentsWhetherOrNotAMultiLineCommentStaysAboveThem(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    /* leave the section */
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    /* about
                                                       A */

                                                    // leave the section
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 /* leave the section */
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                     /* about
                                                        A */
                                                 }
                                                 // leave the section
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment that spans several lines and would move with the break withholds the
    /// fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADelimitedDocumentationCommentThatSpansSeveralLinesWouldMoveWithTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    /** leave
                                                        the section */
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a pragma pair around the break withholds the fix also when a blank line stands in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenAPragmaPairFollowsABlankLineInFrontOfTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                #pragma warning disable CS0162
                                                    {|RH7501:break|};
                                #pragma warning restore CS0162
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that two documentation comment lines that would move with the break withhold the fix in every
    /// documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenTwoDocumentationCommentLinesWouldMoveWithTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /// leave
                                                    /// the section
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that the fix removes the blank line in front of the break of a section block and of a nested switch's
    /// section block, and converges for both
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixRemovesBlankLinesInFrontOfBreaksOfNestedSwitchSections(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    switch (x)
                                                    {
                                                        case 2:
                                                            {
                                                                A();

                                                                {|RH7501:break|};
                                                            }
                                                    }

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     switch (x)
                                                     {
                                                         case 2:
                                                             {
                                                                 A();
                                                             }
                                                             break;
                                                     }
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix removes the blank line in front of a labeled break it moves behind the block
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixRemovesBlankLineInFrontOfALabeledBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[] items, int x)
                                    {
                                        outer: foreach (var item in items)
                                        {
                                            switch (x)
                                            {
                                                case 1:
                                                    {
                                                        A();

                                                        {|RH7501:break|} outer;
                                                    }
                                            }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int[] items, int x)
                                     {
                                         outer: foreach (var item in items)
                                         {
                                             switch (x)
                                             {
                                                 case 1:
                                                     {
                                                         A();
                                                     }
                                                     break outer;
                                             }
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a documentation comment above the break, behind the statement in front of it,
    /// inside the break statement, or behind it on its line withholds the fix in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADocumentationCommentStandsAtTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /// leave the section
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A(); /// about A
                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|} /// leave the section
                                                    ;
                                                }

                                            case 4:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /// done
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment that would move with the break withholds the fix also when a blank line stands
    /// in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADocumentationCommentBelowABlankLineWouldMoveWithTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    /// leave the section
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment behind the statement in front of the break withholds the fix also when a blank
    /// line separates that statement's line from the break, whether or not a comment moves with the break
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADocumentationCommentStandsBehindTheStatementInFrontOfABlankLineAndTheBreak(string endOfLine,
                                                                                                               DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A(); /// about A

                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A(); /// about A

                                                    // leave the section
                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A(); /** about A */

                                                    {|RH7501:break|};
                                                }

                                            case 4:
                                                {
                                                    A(); /** about A */

                                                    // leave the section
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment behind the opening brace of a block that holds only the break withholds the
    /// fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADocumentationCommentStandsBehindTheOpeningBraceOfABlockThatHoldsOnlyTheBreak(string endOfLine,
                                                                                                                 DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                { /// leave the section
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that documentation comment lines behind the break keyword, of which the second stands in front of the
    /// semicolon, withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenDocumentationCommentLinesStandInsideTheBreakStatement(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|} /// leave
                                                    /// the section
                                                    ;
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that documentation comment lines behind the break statement, of which the second stands in front of the
    /// closing brace, withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenDocumentationCommentLinesFollowTheBreakStatement(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /// leave
                                                    /// the section
                                                }

                                            case 2:
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a comment of four slashes is no documentation comment: it moves with the break in every documentation
    /// mode, and the blank line in front of it is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixMovesACommentOfFourSlashesWithTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    //// leave the section
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 //// leave the section
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example: the empty comment <c>/**/</c> is not a documentation comment and does not withhold
    /// the fix in any documentation mode; behind the break it moves with it, and behind the statement in front of the break it
    /// stays with that statement
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixMovesBreakAtAnEmptyDelimitedComment(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /**/
                                                }

                                            case 2:
                                                {
                                                    A(); /**/
                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 break; /**/

                                             case 2:
                                                 {
                                                     A(); /**/
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example: a delimited documentation comment above the break, behind the statement in front of
    /// it, behind the opening brace of a block that holds only the break, in front of the break on its line, inside the break
    /// statement, or behind it on its line, on one line or on several, withholds the fix in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADelimitedDocumentationCommentStandsAtTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /** leave the section */
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A(); /** about A */
                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                { /** nothing to do */
                                                    {|RH7501:break|};
                                                }

                                            case 4:
                                                {
                                                    A();
                                                    /** exit */ {|RH7501:break|};
                                                }

                                            case 5:
                                                {
                                                    A();
                                                    {|RH7501:break|} /** exit */;
                                                }

                                            case 6:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /** done */
                                                }

                                            case 7:
                                                {
                                                    A(); /** about
                                                            A */
                                                    {|RH7501:break|};
                                                }

                                            case 8:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /** done
                                                              here */
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a delimited comment that starts with three stars is no documentation comment, also when it ends with one:
    /// above the break and behind it on its line, it moves with the break in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyCodeFixMovesADelimitedCommentThatStartsWithThreeStarsWithTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /*** leave the section */
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /*** done */
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 /*** leave the section */
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                 }
                                                 break; /*** done */
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example: a comment that starts with three stars moves with the break from above it and from
    /// behind it, and stays behind the block's closing brace, while a delimited documentation comment behind the break withholds
    /// the fix, in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifySpecificationExampleOfThreeStarCommentsNextToADelimitedDocumentationComment(string endOfLine,
                                                                                                        DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /*** leave the section ***/
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /*** done ***/
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /*** after the block ***/

                                            case 4:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /** done */
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 /*** leave the section ***/
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                 }
                                                 break; /*** done ***/

                                             case 3:
                                                 {
                                                     A();
                                                 } /*** after the block ***/
                                                 break;

                                             case 4:
                                                 {
                                                     A();
                                                     {|RH7501:break|}; /** done */
                                                 }
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                  projectId,
                                                                                                                  documentationMode));
                     });
    }

    /// <summary>
    /// Verifies that a comment that starts with three stars does not withhold the fix at any other place at the break: in front
    /// of the break on its line and inside the break statement it moves, and behind the token in front of the break it stays, as
    /// do comments of nothing but stars, in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixMovesBreakAtAThreeStarCommentAtEveryPlace(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /*** exit ***/ {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|} /*** exit ***/;
                                                }

                                            case 3:
                                                {
                                                    A(); /*** about A ***/
                                                    {|RH7501:break|};
                                                }

                                            case 4:
                                                { /*** nothing to do ***/
                                                    {|RH7501:break|};
                                                }

                                            case 5:
                                                {
                                                    A(); /***/
                                                    {|RH7501:break|}; /****/
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 /*** exit ***/ break;

                                             case 2:
                                                 {
                                                     A();
                                                 }
                                                 break /*** exit ***/;

                                             case 3:
                                                 {
                                                     A(); /*** about A ***/
                                                 }
                                                 break;

                                             case 4:
                                                 { /*** nothing to do ***/
                                                 }
                                                 break;

                                             case 5:
                                                 {
                                                     A(); /***/
                                                 }
                                                 break; /****/
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts with three stars and spans several lines keeps its text and does not withhold the fix
    /// where it does not move: behind the token in front of the break, behind the block's closing brace, and above a blank line,
    /// in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsAThreeStarCommentThatSpansSeveralLinesAndDoesNotMove(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A(); /*** about
                                                            A ***/
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /*** after
                                                     the block ***/

                                            case 3:
                                                {
                                                    A();
                                                    /*** about
                                                         A ***/

                                                    {|RH7501:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A(); /*** about
                                                             A ***/
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                 } /*** after
                                                      the block ***/
                                                 break;

                                             case 3:
                                                 {
                                                     A();
                                                     /*** about
                                                          A ***/
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts with three stars and spans several lines withholds the fix where it would move with
    /// the break, as every comment that spans several lines does, in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenAThreeStarCommentThatSpansSeveralLinesWouldMoveWithTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /*** leave
                                                         the section ***/
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    /*** leave
                                                         the section ***/ {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|} /*** leave
                                                              the section ***/;
                                                }

                                            case 4:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /*** leave
                                                               the section ***/
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment next to a comment that starts with three stars still withholds the fix, in every
    /// documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADocumentationCommentStandsNextToAThreeStarCommentAtTheBreak(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    /*** leave ***/
                                                    /// the section
                                                    {|RH7501:break|};
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    /** leave */
                                                    /*** the section ***/
                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|}; /*** leave ***/ /** the section */
                                                }

                                            case 4:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /*** after ***/ /** the block */
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the block's closing brace that is not a documentation comment,
    /// on one line or on several, does not withhold the fix; it stays behind the brace, and the break starts on the line
    /// below the comment's last line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsANonDocumentationCommentBehindTheClosingBraceOfTheBlock(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } // after the block

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /* after the block */

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /**/

                                            case 4:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /* after
                                                     the block */
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 } // after the block
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                 } /* after the block */
                                                 break;

                                             case 3:
                                                 {
                                                     A();
                                                 } /**/
                                                 break;

                                             case 4:
                                                 {
                                                     A();
                                                 } /* after
                                                      the block */
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment of four slashes behind the block's closing brace is no documentation comment: it stays behind
    /// the brace in every documentation mode, and the break starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixKeepsACommentOfFourSlashesBehindTheClosingBraceOfTheBlock(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } //// after the block
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 } //// after the block
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example, case 1: a delimited documentation comment behind the block's closing brace on the
    /// brace's line withholds the fix in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADelimitedDocumentationCommentStandsBehindTheClosingBraceOfTheBlock(string endOfLine,
                                                                                                       DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /** after the block */

                                            case 2:
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example, case 2: a single-line documentation comment behind the block's closing brace on
    /// the brace's line withholds the fix in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenASingleLineDocumentationCommentStandsBehindTheClosingBraceOfTheBlock(string endOfLine,
                                                                                                        DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /// after the block

                                            case 2:
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example, case 3: a delimited documentation comment that starts behind the block's closing
    /// brace and spans several lines withholds the fix in every documentation mode
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenADelimitedDocumentationCommentThatSpansSeveralLinesStandsBehindTheClosingBraceOfTheBlock(string endOfLine,
                                                                                                                            DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /** after
                                                      the block */

                                            case 2:
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example, case 4: the next section's case label behind the block's closing brace on the
    /// brace's line withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenTheNextCaseLabelStandsBehindTheClosingBraceOfTheBlock(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } case 2:
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example, case 5: a token behind a comment that starts on the block's closing brace's line
    /// and spans several lines, with no line end between the comment and the token, withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenATokenFollowsAMultiLineCommentBehindTheClosingBraceOfTheBlock(string endOfLine,
                                                                                                 DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } /* after
                                                     the block */ case 2:
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example, case 6: the switch's closing brace behind the block's closing brace on the brace's
    /// line withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenTheClosingBraceOfTheSwitchStandsBehindTheClosingBraceOfTheBlock(string endOfLine,
                                                                                                   DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                } }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix, with every line break of both texts
    /// written as <paramref name="endOfLine"/> and the syntax trees parsed in the given documentation mode
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="documentationMode">Documentation mode of the parse</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixWithDocumentationMode(string source,
                                                                 string fixedSource,
                                                                 string endOfLine,
                                                                 DocumentationMode documentationMode)
    {
        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.SolutionTransforms.Add((solution,
                                                          projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                            ? solution.WithProjectParseOptions(projectId,
                                                                                                               parseOptions.WithDocumentationMode(documentationMode))
                                                                            : solution));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();

                                                    {|#0:break|};
                                                }

                                            case 2:
                                                {
                                                    A();

                                                    {|#1:break|};
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        // Each section's fix replaces only its own section, so the batch fixer removes the blank line in front of both
        // breaks in one pass
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}