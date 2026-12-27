using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/>
/// where comment lines stand above a statement the fix lays out
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineLinesAboveStatementsTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a comment above a statement of the else block, which the fix lays out as a part, keeps its text and moves
    /// with the statement, which does not move, so the comment keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixMovesACommentAboveAStatementOfTheOtherBlockWithTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool b, int x)
                                    {
                                        if (b) {|RH5403:{|} x++; }
                                        else
                                        {
                                                // c
                                            x--;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool b, int x)
                                     {
                                         if (b)
                                         {
                                             x++;
                                         }
                                         else
                                         {
                                                 // c
                                             x--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment above the else keyword, which starts the part between the two blocks, stays with that part and
    /// keeps its column, while the gap in front of it is laid out with a blank line, and that a comment above a statement of the
    /// else block stays with that statement and keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixKeepsACommentAboveTheElseWithTheElseAndMovesACommentAboveAStatementOfTheElseBlockWithTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool b, int x)
                                    {
                                        if (b) {|RH5403:{|} x++; }
                                            // c
                                        else
                                        {
                                                // d
                                            x--;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool b, int x)
                                     {
                                         if (b)
                                         {
                                             x++;
                                         }

                                             // c
                                         else
                                         {
                                                 // d
                                             x--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind a statement of the else block is no line above the next statement: the fix
    /// leaves it behind the statement in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("FMT-DOC-014")]
    public async Task FixKeepsADocumentationCommentThatDocumentsNothingBehindTheStatementInFrontOfIt()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool b, int x)
                                    {
                                        if (b) {|RH5403:{|} x++; }
                                        else
                                        {
                                            x--; /// c
                                            x++;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool b, int x)
                                     {
                                         if (b)
                                         {
                                             x++;
                                         }
                                         else
                                         {
                                             x--; /// c
                                             x++;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool b, int x)
                                    {
                                        if (b) {|#0:{|} x++; }
                                        else
                                        {
                                                // c
                                            x--;
                                        }
                                        if (b) {|#1:{|} x++; }
                                        else
                                        {
                                                // d
                                            x--;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool b, int x)
                                     {
                                         if (b)
                                         {
                                             x++;
                                         }
                                         else
                                         {
                                                 // c
                                             x--;
                                         }
                                         if (b)
                                         {
                                             x++;
                                         }
                                         else
                                         {
                                                 // d
                                             x--;
                                         }
                                     }
                                 }
                                 """;

        // The comment above the statement of each else block stays with that statement, which keeps its column (FMT-PIPE-037)
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}