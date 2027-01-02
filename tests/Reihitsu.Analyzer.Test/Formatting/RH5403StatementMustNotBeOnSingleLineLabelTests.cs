using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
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
                                        L: if (a > 0) {|RH5403:{|} a--; M(a); }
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
                                             M(a);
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
    /// one Fix All application lays out every reported block. The source marks four diagnostics in three targets: the fix of the
    /// <c>if</c> lays out its <c>else</c> as well, so three single fixes correct them all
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

        await VerifyFixAllAndSingleFixesWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 example of a comment between the label's colon and the statement: they stay on one line, and
    /// the braces stand under the label; the block starts on the next line, so the fix does not change the line of the comment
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
                                        K: /* k */ if (a)
                                            {|RH5403:{|} c++; }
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
    /// Verifies the FMT-PIPE-041 and RH5403-003 case of a comment that begins behind the label's colon and ends on the line of the
    /// <c>if</c>, in front of it: the line of the <c>if</c> begins inside that comment, so the fix is withheld, while the
    /// diagnostic stays. A comment that ends on the colon's line is fixed
    /// (<see cref="FixOfAnIfBehindALabelAndACommentPutsTheBracesUnderTheLabel"/>), and so is a comment that ends on a line of its
    /// own (<see cref="FixOfAnIfBelowAMultiLineCommentThatEndsOnALineOfItsOwnBehindALabelPutsTheBracesUnderTheIf"/>)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task NoFixIsOfferedForAnIfBehindAMultiLineCommentThatBeginsBehindTheLabelsColon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int c)
                                  {
                                      L: /* a
                                         b */ if (a) {|RH5403:{|} c++; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 and RH5403-003 case of a further label between the end of a comment that spans lines from the
    /// first label's colon and the <c>if</c>: the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task NoFixIsOfferedForAnIfBehindAFurtherLabelBehindAMultiLineCommentThatBeginsBehindTheColon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int c)
                                  {
                                      A: /* x
                                         y */ B: if (a) {|RH5403:{|} c++; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 and RH5403-003 case of a comment that spans lines and ends on the label's line, in front of the
    /// label: the line of the label and the <c>if</c> begins inside that comment, so the fix is withheld, while the diagnostic
    /// stays. A comment that ends on a line of its own in front of the label is fixed
    /// (<see cref="FixOfAnIfBehindALabelBelowAMultiLineCommentThatEndsOnALineOfItsOwnPutsTheBracesUnderTheLabel"/>)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task NoFixIsOfferedForAnIfBehindALabelBehindAMultiLineCommentThatEndsOnTheLabelsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int c)
                                  {
                                      /* a
                                         b */ L: if (a) {|RH5403:{|} c++; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the FMT-PIPE-041 and RH5403-003 case for a comment of every kind in front of the label: a <c>/** */</c> comment
    /// that spans lines and ends on the label's line withholds the fix too, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task NoFixIsOfferedForAnIfBehindALabelBehindAMultiLineDocumentationCommentThatEndsOnTheLabelsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int c)
                                  {
                                      /** a
                                          b */ L: if (a) {|RH5403:{|} c++; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the FMT-PIPE-041 and RH5403-003 cause in front of the label: a comment that spans lines and
    /// ends on a line of its own leaves the label at the start of the next line, so the fix is offered and puts the braces under
    /// the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnIfBehindALabelBelowAMultiLineCommentThatEndsOnALineOfItsOwnPutsTheBracesUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        /* a
                                           b */
                                        L: if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         /* a
                                            b */
                                         L: if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the FMT-PIPE-041 and RH5403-003 cause behind the label's colon: a comment that spans lines
    /// from the colon and ends on a line of its own leaves the <c>if</c> at the start of the next line, so the fix is offered and
    /// puts the braces under the <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnIfBelowAMultiLineCommentThatEndsOnALineOfItsOwnBehindALabelPutsTheBracesUnderTheIf(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        L: /* a
                                           b */
                                        if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         L: /* a
                                            b */
                                         if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5403-003 example of a comment on one line in front of the label: the label stands behind the comment, so
    /// the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task NoFixIsOfferedForAnIfBehindALabelBehindACommentOnTheLabelsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, int c)
                                  {
                                      goto L;
                                      /* a */ L: if (a) {|RH5403:{|} c++; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5403-003 example of a comment behind the first label on the line, between two labels: the fix is offered
    /// and puts the braces under the first label, and formatting the result changes nothing; the block starts on the next line,
    /// so the fix does not change the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnIfBehindACommentBetweenTwoLabelsPutsTheBracesUnderTheFirstLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        goto B;
                                        A: /* x */ B: if (a)
                                            {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         goto B;
                                         A: /* x */ B: if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5403-003 case of a comment that ends on the label's line with a statement between it and the label: the
    /// comment does not stand in the gap directly in front of the label, so the fix is offered and puts the braces under the
    /// label; the block starts on the next line, so the fix does not change the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnIfBehindALabelBehindACommentAndAStatementPutsTheBracesUnderTheLabel(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        goto L;
                                        /* x */ c++; L: if (a)
                                            {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         goto L;
                                         /* x */ c++; L: if (a)
                                                      {
                                                          c++;
                                                      }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5403-003 example of a comment and a statement in front of the label, with the block on their line: the
    /// fix would change a line that the comment shares with code, so none is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentOnTheLineOfTheBlockWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void N(bool a, int c)
                                  {
                                      goto L;
                                      /* x */ c++; L: if (a) {|RH5403:{|} c++; }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the other side of the RH5403-003 cause below a label on a line of its own: a comment that begins below the
    /// label and ends in front of the <c>if</c> stands in front of no label on its line, so the fix is offered, and formatting
    /// the result changes nothing; the block starts on the next line, so the fix does not change the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnIfBehindACommentBelowALabelOnALineOfItsOwnIsOffered(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        goto L;
                                        L:
                                        /* a */ if (a)
                                            {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         goto L;
                                         L:
                                         /* a */ if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All leaves the statement whose fix FMT-PIPE-041 and RH5403-003 withhold, a <c>while</c> behind a label
    /// behind a comment that spans lines and ends on the label's line, and fixes the <c>if</c> behind a label next to it: the
    /// withheld diagnostic stays reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-041")]
    [Requirement("RH5403-003")]
    public async Task FixAllLeavesTheStatementBehindAMultiLineCommentThatEndsOnTheLabelsLineAndFixesItsNeighbour(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        /* a
                                           b */ W: while (a) {|RH5403:{|} a = false; }
                                        K: if (a) {|RH5403:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         /* a
                                            b */ W: while (a) {|RH5403:{|} a = false; }
                                         K: if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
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
    /// Verifies that the fix of an <c>if</c> with an <c>else if</c> behind another statement and a label puts every brace and the
    /// <c>else</c> under the label: the one fix of the <c>if</c> lays out the whole chain, so it also corrects the diagnostic of
    /// the <c>else if</c>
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

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered when a comment stands on the line in front of the label of an <c>if</c> inside an
    /// interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    public async Task NoFixIsOfferedForAnIfBehindALabelBehindACommentInsideAnInterpolatedString()
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int F(Func<int> f) => f();

                                  string M() => $"""
                                      {F(() =>
                                      {
                                          var a = 0;

                                          /* a */ L: if (a > 0) {|RH5403:{|} a++; }

                                          return a;
                                      })}
                                      """;
                              }
                              """";

        await VerifyNoCodeFixIsOffered(source);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics marked in the source, that one Fix All application and the single fixes applied one after
    /// another both give the expected text, and that applying the given number of single fixes to the raw text, each time to
    /// the result of the previous fix, gives exactly the expected text, line endings included. Used where one fix corrects
    /// several marked diagnostics, so there are fewer single fixes than diagnostics
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="numberOfSingleFixes">Number of single fixes that correct every diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAllAndSingleFixesWithEndOfLine(string source, string fixedSource, string endOfLine, int numberOfSingleFixes)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(sourceWithEndOfLine, fixedSourceWithEndOfLine, test => test.NumberOfFixAllIterations = 1);

        var currentSource = RemoveMarkup(sourceWithEndOfLine);

        for (var fixIndex = 0; fixIndex < numberOfSingleFixes; fixIndex++)
        {
            currentSource = await ApplyCodeFixAsync(currentSource).ConfigureAwait(false);
        }

        Assert.AreEqual(fixedSourceWithEndOfLine, currentSource);
    }

    #endregion // Methods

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