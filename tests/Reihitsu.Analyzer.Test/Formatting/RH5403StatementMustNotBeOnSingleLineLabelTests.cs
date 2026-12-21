using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/>
/// that verify the fix lays out a statement behind a label from the first label on its line
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineLabelTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5403-003 and FMT-PIPE-041 case of an <c>if</c> behind a label: its braces stand under the label, and
    /// formatting the result changes nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-036")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixOfAnIfBehindALabelPutsTheBracesUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        L: if (a > 0) {|RH5403:{|} a--; goto L; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         L: if (a > 0)
                                         {
                                             a--;
                                             goto L;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5403-003 and FMT-PIPE-041 label example: the braces and the <c>else</c> of an <c>if</c>, the braces and the
    /// <c>while</c> of a <c>do</c>, and the braces of an <c>if</c> behind two labels stand under the first label on the line, and
    /// one Fix All application lays out every reported block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task FixOfStatementsBehindLabelsPutsTheBracesUnderTheFirstLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        L: if (a) {|RH5403:{|} c++; } else {|RH5403:{|} c--; }
                                        D: do {|RH5403:{|} a = false; } while (a);
                                        A: B: if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         L: if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             c--;
                                         }
                                         D: do
                                         {
                                             a = false;
                                         }
                                         while (a);
                                         A: B: if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 example of a comment between the label's colon and the statement: they stay on one line, and the
    /// braces stand under the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixOfAnIfBehindALabelAndACommentPutsTheBracesUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        K: /* k */ if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         K: /* k */ if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 and RH5403-003 example of the other side of the line start: behind a <c>case</c> label and behind
    /// another statement, the braces stand under the first label on the line, in columns 20 and 13
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnIfBehindACaseLabelOrAStatementAndALabelPutsTheBracesUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        switch (c)
                                        {
                                            case 1: K: if (a) {|RH5403:{|} c++; }
                                                break;
                                        }

                                        c++; J: if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         switch (c)
                                         {
                                             case 1: K: if (a)
                                                     {
                                                         c++;
                                                     }
                                                 break;
                                         }

                                         c++; J: if (a)
                                              {
                                                  c++;
                                              }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 condition of the colon's line on the side of an <c>if</c> behind the last line of a multi-line
    /// comment that began behind the colon: its braces stand under its <c>if</c> keyword
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixOfAnIfBehindAMultiLineCommentBehindALabelPutsTheBracesUnderTheIf(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        L: /* a
                                           b */ if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         L: /* a
                                            b */ if (a)
                                                 {
                                                     c++;
                                                 }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the column of the first label on the line counts each tab in front of the label as one column: two tabs put
    /// the braces behind two spaces and the body behind six
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixOfAnIfBehindALabelIndentedWithTabsCountsEachTabInFrontOfTheLabelAsOneColumn(string endOfLine)
    {
        const string testData = "class C\n{\n\tvoid M(bool a, int c)\n\t{\n\t\tL: if (a) {|RH5403:{|} c++; }\n\t}\n}";
        const string fixedData = "class C\n{\n\tvoid M(bool a, int c)\n\t{\n\t\tL: if (a)\n  {\n      c++;\n  }\n\t}\n}";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the statement behind a label is laid out from the label whatever its kind: the braces of a <c>while</c>, a
    /// <c>lock</c>, and a <c>for</c> behind labels stand under their labels
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixOfALoopOrALockBehindALabelPutsTheBracesUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        L: while (a) {|RH5403:{|} a = false; }
                                        K: lock (this) {|RH5403:{|} c++; }
                                        J: for (; a;) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         L: while (a)
                                         {
                                             a = false;
                                         }
                                         K: lock (this)
                                         {
                                             c++;
                                         }
                                         J: for (; a;)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fixes of an <c>if</c> and its <c>else if</c> behind another statement and a label put every brace and the
    /// <c>else</c> under the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixOfAnIfWithAnElseIfBehindALabelPutsEveryBraceUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        c++; L: if (a) {|RH5403:{|} c++; } else if (b) {|RH5403:{|} c--; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         c++; L: if (a)
                                              {
                                                  c++;
                                              }
                                              else if (b)
                                              {
                                                  c--;
                                              }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        L: if (a) {|#0:{|} c++; } else {|#1:{|} c--; }
                                        D: do {|#2:{|} a = false; } while (a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         L: if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             c--;
                                         }
                                         D: do
                                         {
                                             a = false;
                                         }
                                         while (a);
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}