using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests both sides of each column from which <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider"/>
/// takes a later line of an embedded statement as written from the statement's owner
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLineColumnTests : BatchCodeFixTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that an argument one column left of the body, and one exactly one or two levels right of the <c>do</c>, makes
    /// the fix lay the body out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LineOfADoInAColumnWrittenFromItIsLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:N(c+1,
                                          c);|} while (a);
                                        do {|RH5120:N(c+1,
                                            c);|} while (a);
                                        do {|RH5120:N(c+1,
                                                c);|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             N(c + 1,
                                               c);
                                         while (a);
                                         do
                                             N(c + 1,
                                               c);
                                         while (a);
                                         do
                                             N(c + 1,
                                               c);
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument in the column of the body, one column beside one or two levels right of the <c>do</c>, and
    /// three levels right of it keeps the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LineOfADoInAnotherColumnKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:N(c+1,
                                           c);|} while (a);
                                        do {|RH5120:N(c+1,
                                             c);|} while (a);
                                        do {|RH5120:N(c+1,
                                               c);|} while (a);
                                        do {|RH5120:N(c+1,
                                                 c);|} while (a);
                                        do {|RH5120:N(c+1,
                                                    c);|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             N(c+1,
                                             c);
                                         while (a);
                                         do
                                             N(c+1,
                                               c);
                                         while (a);
                                         do
                                             N(c+1,
                                                 c);
                                         while (a);
                                         do
                                             N(c+1,
                                                   c);
                                         while (a);
                                         do
                                             N(c+1,
                                                      c);
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument that stands under the first one and also two levels right of the <c>do</c> is laid out, while
    /// the same argument one column beside that level, and the same body of a <c>while</c>, keep the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task AlignedLineThatAlsoStandsTwoLevelsRightOfTheDoIsLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        do {|RH5120:Push(c+1,
                                                c);|} while (a);
                                        do {|RH5120:N(c+1,
                                             c);|} while (a);
                                        while (a) {|RH5120:Push(c+1,
                                                       c);|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }

                                    void Push(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         do
                                             Push(c + 1,
                                                  c);
                                         while (a);
                                         do
                                             N(c+1,
                                               c);
                                         while (a);
                                         while (a)
                                             Push(c+1,
                                                  c);
                                     }

                                     void N(int x, int y)
                                     {
                                     }

                                     void Push(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that stands both two levels right of the <c>do</c> and one level right of a body behind two
    /// spaces keeps the code, as does one in no level of either
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LineAWholeNumberOfLevelsRightOfTheBodyKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do  {|RH5120:if (b)
                                                c  --;|} while (a);
                                        do  {|RH5120:N(c+1,
                                               c);|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                                 c  --;
                                         while (a);
                                         do
                                             N(c+1,
                                                c);
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the leftmost later line decides, and not the first one: a last argument one level right of the <c>do</c>
    /// behind a deeper one makes the fix lay the body out, and a last argument in the column of the body behind one in a
    /// level of the <c>do</c> keeps the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LeftmostLaterLineDecidesAndNotTheFirst(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:P(c+1,
                                              c,
                                            c);|} while (a);
                                        do {|RH5120:P(c+1,
                                            c,
                                           c);|} while (a);
                                    }

                                    void P(int x, int y, int z)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             P(c + 1,
                                               c,
                                               c);
                                         while (a);
                                         do
                                             P(c+1,
                                              c,
                                             c);
                                         while (a);
                                     }

                                     void P(int x, int y, int z)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument one or two levels right of a <c>do</c> behind a label is laid out, and that one in the
    /// column of the body keeps the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LinesOfADoBehindALabelAreMeasuredFromTheDo(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        K: do {|RH5120:N(c+1,
                                               c);|} while (a);
                                        L: do {|RH5120:N(c+1,
                                                   c);|} while (a);
                                        O: do {|RH5120:N(c+1,
                                              c);|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         K: do
                                             N(c + 1,
                                               c);
                                         while (a);
                                         L: do
                                             N(c + 1,
                                               c);
                                         while (a);
                                         O: do
                                             N(c+1,
                                             c);
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument two levels right of a <c>do</c> behind another statement is laid out, and that one in the
    /// column of the body, which is two levels right of the start of the line, keeps the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LinesOfADoBehindAStatementAreMeasuredFromTheDo(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        c++; do {|RH5120:N(c+1,
                                                     c);|} while (a);
                                        c++; do {|RH5120:N(c+1,
                                                c);|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         c++; do
                                                  N(c + 1,
                                                    c);
                                              while (a);
                                         c++; do
                                                  N(c+1,
                                                  c);
                                              while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies for a <c>lock</c> and a <c>using</c> with a short header that braces left of the body are laid out and that
    /// braces in its column keep the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task BracesBehindAShortHeaderAreMeasuredFromTheBody(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(bool b, int c, object o, IDisposable d)
                                    {
                                        lock(o) {|RH5120:if (b)
                                            {
                                                c  --;
                                            }|}
                                        lock(o) {|RH5120:if (b)
                                                {
                                                    c  --;
                                                }|}
                                        using(d) {|RH5120:if (b)
                                                {
                                                    c  --;
                                                }|}
                                        using(d) {|RH5120:if (b)
                                                 {
                                                     c  --;
                                                 }|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, int c, object o, IDisposable d)
                                     {
                                         lock(o)
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         lock(o)
                                             if (b)
                                             {
                                                 c  --;
                                             }
                                         using(d)
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         using(d)
                                             if (b)
                                             {
                                                 c  --;
                                             }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line left of the body, which moves with it, makes the fix lay the body out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task CommentLineOfTheBodyCounts(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:if (b)
                                           {
                                        // x
                                               c  --;
                                           }|} while (a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 // x
                                                 c--;
                                             }
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line, a directive line, and a comment line in column 0, none of which moves with the body, do
    /// not count
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task BlankLineDirectiveAndCommentInColumnZeroDoNotCount(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:if (b)
                                           {
                                               c  --;

                                #pragma warning disable CS0168
                                // x
                                               c  ++;
                                           }|} while (a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 c  --;

                                 #pragma warning disable CS0168
                                 // x
                                                 c  ++;
                                             }
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that only the later lines of the body are judged from the body: a header with a line one level right of its
    /// owner keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    [Requirement("RH5120-009")]
    public async Task LaterLineOfTheHeaderOneLevelRightOfTheOwnerKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while ( a
                                            &&b) {|RH5120:c  --;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         while ( a
                                             &&b)
                                             c  --;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|#0:N(c+1,
                                            c);|} while (a);
                                        do {|#1:N(c+1,
                                             c);|} while (b);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             N(c + 1,
                                               c);
                                         while (a);
                                         do
                                             N(c+1,
                                               c);
                                         while (b);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}