using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests where <see cref="RH5121ElseMustStartOnItsOwnLineCodeFixProvider"/> puts the <c>else</c>, and where it offers no
/// fix
/// </summary>
[TestClass]
public class RH5121ElseMustStartOnItsOwnLineCodeFixTests : BatchCodeFixTestsBase<RH5121ElseMustStartOnItsOwnLineAnalyzer, RH5121ElseMustStartOnItsOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix moves only the <c>else</c>: the code behind it stays on its line, and every other line stays as
    /// written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-003")]
    public async Task OnlyTheElseMoves(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|} if (b)
                                        {
                                            c--;
                                        } {|RH5121:else|} {
                                            c = 0;
                                        }
                                        if (a) {
                                            c++;
                                        } {|RH5121:else|} c--;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else if (b)
                                         {
                                             c--;
                                         }
                                         else {
                                             c = 0;
                                         }
                                         if (a) {
                                             c++;
                                         }
                                         else c--;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the later line of a wrapped condition behind the <c>else</c> stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-003")]
    public async Task LaterLinesOfTheConditionBehindTheElseStay(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|} if (b
                                                   && c > 0)
                                        {
                                            c--;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else if (b
                                                    && c > 0)
                                         {
                                             c--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the column of the <c>else</c> behind a block on one line and behind a closing brace that does not start its
    /// line: that of the first <c>if</c> of the chain, or of its label, and in a chain that of the brace that starts the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-004")]
    public async Task ElseStandsUnderItsIfBehindABlockOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a) { c++; } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        L: if (a) { c++; } {|RH5121:else|} { c--; }
                                        while (b) if (a) { c++; } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        c++; if (a) { c++; } {|RH5121:else|} { c--; }
                                        if (a)
                                            c++; else if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        if (a) {
                                            c++; } {|RH5121:else|} {
                                            c--; }
                                        if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        if (a) goto L;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         if (a) { c++; }
                                         else if (b) { c--; }
                                         else { c = 0; }
                                         L: if (a) { c++; }
                                         else { c--; }
                                         while (b) if (a) { c++; }
                                                   else if (b) { c--; }
                                                   else { c = 0; }
                                         c++; if (a) { c++; }
                                              else { c--; }
                                         if (a)
                                             c++; else if (b) { c--; }
                                         else { c = 0; }
                                         if (a) {
                                             c++; }
                                         else {
                                             c--; }
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else if (b) { c--; }
                                         else { c = 0; }
                                         if (a) goto L;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the <c>else</c> stands under the closing brace that starts its line, also in another column than its
    /// <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-004")]
    public async Task ElseStandsUnderTheClosingBraceThatStartsItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while (b) if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|}
                                        {
                                            c--;
                                        }
                                        if (a)
                                            {
                                                c++;
                                            } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        while (b) if (a) { c++; } {|RH5121:else|} if (c > 0)
                                        {
                                            c--;
                                        } {|RH5121:else|} { c = 0; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         while (b) if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             c--;
                                         }
                                         if (a)
                                             {
                                                 c++;
                                             }
                                             else if (b) { c--; }
                                             else { c = 0; }
                                         while (b) if (a) { c++; }
                                                   else if (c > 0)
                                         {
                                             c--;
                                         }
                                         else { c = 0; }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that fixing the last <c>else</c> first gives the same columns as fixing the first one first, behind blocks on
    /// one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-004")]
    public async Task LastElseFixedFirstStandsUnderItsIf(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a) { c++; } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        L: if (a) { c++; } {|RH5121:else|} { c--; }
                                        while (b) if (a) { c++; } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        c++; if (a) { c++; } {|RH5121:else|} { c--; }
                                        if (a)
                                            c++; else if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        if (a) {
                                            c++; } {|RH5121:else|} {
                                            c--; }
                                        if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        if (a) goto L;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         if (a) { c++; }
                                         else if (b) { c--; }
                                         else { c = 0; }
                                         L: if (a) { c++; }
                                         else { c--; }
                                         while (b) if (a) { c++; }
                                                   else if (b) { c--; }
                                                   else { c = 0; }
                                         c++; if (a) { c++; }
                                              else { c--; }
                                         if (a)
                                             c++; else if (b) { c--; }
                                         else { c = 0; }
                                         if (a) {
                                             c++; }
                                         else {
                                             c--; }
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else if (b) { c--; }
                                         else { c = 0; }
                                         if (a) goto L;
                                     }
                                 }
                                 """;

        var source = RemoveMarkup(ConvertEndOfLine(testData, endOfLine));
        var fixes = Enumerable.Range(0, 10)
                              .Reverse()
                              .Select(static index => (Func<SyntaxNode, Location>)(root => GetElseLocation(root, index)))
                              .ToArray();

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine),
                        await ApplyCodeFixesAtInOrderAsync(source, RH5121ElseMustStartOnItsOwnLineAnalyzer.DiagnosticId, fixes));
    }

    /// <summary>
    /// Verifies that fixing the last <c>else</c> first gives the same columns as fixing the first one first, behind closing
    /// braces that start their line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-004")]
    public async Task LastElseFixedFirstStandsUnderTheClosingBrace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while (b) if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|}
                                        {
                                            c--;
                                        }
                                        if (a)
                                            {
                                                c++;
                                            } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        while (b) if (a) { c++; } {|RH5121:else|} if (c > 0)
                                        {
                                            c--;
                                        } {|RH5121:else|} { c = 0; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         while (b) if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             c--;
                                         }
                                         if (a)
                                             {
                                                 c++;
                                             }
                                             else if (b) { c--; }
                                             else { c = 0; }
                                         while (b) if (a) { c++; }
                                                   else if (c > 0)
                                         {
                                             c--;
                                         }
                                         else { c = 0; }
                                     }
                                 }
                                 """;

        var source = RemoveMarkup(ConvertEndOfLine(testData, endOfLine));
        var fixes = Enumerable.Range(0, 5)
                              .Reverse()
                              .Select(static index => (Func<SyntaxNode, Location>)(root => GetElseLocation(root, index)))
                              .ToArray();

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine),
                        await ApplyCodeFixesAtInOrderAsync(source, RH5121ElseMustStartOnItsOwnLineAnalyzer.DiagnosticId, fixes));
    }

    /// <summary>
    /// Verifies that the <c>else</c> takes the column of the <c>else</c> that starts the line of the <c>if</c> in front, also
    /// when that is not the column of the first <c>if</c>, and that a wrapped condition does not change the column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-004")]
    public async Task ElseOfAChainStandsUnderTheElseThatStartsTheLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        }
                                          else if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        if (a
                                            && b) { c++; } {|RH5121:else|} { c--; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                           else if (b) { c--; }
                                           else { c = 0; }
                                         if (a
                                             && b) { c++; }
                                         else { c--; }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the first of two labels on the line gives the column, and that a label on a line of its own and a
    /// <c>case</c> label give none
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-004")]
    public async Task OnlyALabelOnTheLineOfTheIfGivesTheColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        K: L: if (a) { c++; } {|RH5121:else|} { c--; }
                                        O:
                                            if (a) { c++; } {|RH5121:else|} { c--; }
                                        switch (c)
                                        {
                                            case 1: if (a) { c++; } {|RH5121:else|} { c--; } break;
                                        }
                                        if (a) goto K;
                                        if (b) goto L;
                                        goto O;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         K: L: if (a) { c++; }
                                         else { c--; }
                                         O:
                                             if (a) { c++; }
                                             else { c--; }
                                         switch (c)
                                         {
                                             case 1: if (a) { c++; }
                                                     else { c--; } break;
                                         }
                                         if (a) goto K;
                                         if (b) goto L;
                                         goto O;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for a comment between the closing brace and the <c>else</c>, and for one in front of the
    /// label that gives the column, also in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-005")]
    public async Task FixIsWithheldForACommentInFrontOfTheElse(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    void M(bool a, int c)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } /* x */ {|RH5121:else|}
                                        {
                                            c--;
                                        }
                                    }

                                    string N(bool a, int c) => $"""
                                        {F(() =>
                                        {
                                            if (a) { c++; } /* x */ {|RH5121:else|} { c--; }
                                            return c;
                                        })}
                                        """;

                                    string O(bool a, int c) => $"""
                                        {F(() =>
                                        {
                                            if (a) goto L;
                                            /* x */ L: if (a) { c++; } {|RH5121:else|} { c--; }
                                            return c;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is offered for the statements in an interpolated string that spans lines without the comments
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-005")]
    public async Task FixIsOfferedWithoutTheComment(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N(bool a, int c) => $"""
                                        {F(() =>
                                        {
                                            if (a) { c++; } {|RH5121:else|} { c--; }
                                            return c;
                                        })}
                                        """;

                                    string O(bool a, int c) => $"""
                                        {F(() =>
                                        {
                                            if (a) goto L;
                                            L: if (a) { c++; } {|RH5121:else|} { c--; }
                                            return c;
                                        })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N(bool a, int c) => $"""
                                         {F(() =>
                                         {
                                             if (a) { c++; }
                                             else { c--; }
                                             return c;
                                         })}
                                         """;

                                     string O(bool a, int c) => $"""
                                         {F(() =>
                                         {
                                             if (a) goto L;
                                             L: if (a) { c++; }
                                             else { c--; }
                                             return c;
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered when a comment stands behind the <c>else</c> on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForACommentBehindTheElse(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } {|RH5121:else|} // x
                                        {
                                            c--;
                                        }
                                        if (b)
                                        {
                                            c++;
                                        } {|RH5121:else|} { // x
                                            c--;
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered in a block that RH5403 reports, in a body of an <c>if</c> that RH5405 reports on the
    /// line of its header, and in a method body that RH5417 reports
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-007")]
    public async Task FixIsWithheldInsideCodeReportedForStandingOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while (a) { if (b) { c++; } {|RH5121:else|} { c--; } }
                                        if (a) if (b) { c++; } {|RH5121:else|} { c--; }
                                    }

                                    void N(bool a, int c) { if (a) { c++; } {|RH5121:else|} { c--; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the <c>if</c> that starts the chain decides for every <c>else</c> of it, in a body of an <c>else</c> and
    /// at a greater depth
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-007")]
    public async Task FixOfALaterElseIsWithheldWhereTheStartOfItsChainStandsInReportedCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        }
                                        else while (b) if (a) { c++; } {|RH5121:else|} if (b) { c--; } {|RH5121:else|} { c = 0; }
                                        while (a) { { if (b) { c++; } {|RH5121:else|} { c--; } } }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is offered in a body of an <c>if</c> below its header
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-007")]
    public async Task FixIsOfferedBelowTheHeaderOfTheOuterIf(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                            if (b) { c++; } {|RH5121:else|} { c--; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         if (a)
                                             if (b) { c++; }
                                             else { c--; }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered in a block that is a statement of its own and in the block of a <c>try</c>, both on one
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5121-007")]
    public async Task FixIsOfferedInsideABlockOnOneLineThatNoRuleReports(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        { if (a) { c++; } {|RH5121:else|} { c--; } }
                                        try { if (a) { c++; } {|RH5121:else|} { c--; } } finally { c = 0; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         { if (a) { c++; }
                                           else { c--; } }
                                         try { if (a) { c++; }
                                               else { c--; } } finally { c = 0; }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the location of an <c>else</c> behind a block
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="index">Index among the <c>else</c> keywords behind a block, in document order</param>
    /// <returns>The location of the keyword</returns>
    private static Location GetElseLocation(SyntaxNode root, int index)
    {
        return root.DescendantNodes()
                   .OfType<ElseClauseSyntax>()
                   .Where(static elseClause => elseClause.Parent is IfStatementSyntax { Statement: BlockSyntax })
                   .Select(static elseClause => elseClause.ElseKeyword)
                   .OrderBy(static keyword => keyword.SpanStart)
                   .ElementAt(index)
                   .GetLocation();
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        } {|#0:else|} if (b)
                                        {
                                            c--;
                                        } {|#1:else|}
                                        {
                                            c = 0;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else if (b)
                                         {
                                             c--;
                                         }
                                         else
                                         {
                                             c = 0;
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData, fixedData, Diagnostics(RH5121ElseMustStartOnItsOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}