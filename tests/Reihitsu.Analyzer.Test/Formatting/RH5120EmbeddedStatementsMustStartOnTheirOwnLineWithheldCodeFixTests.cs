using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests where <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider"/> offers no fix, next to the
/// inputs at the other side of each condition
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineWithheldCodeFixTests : BatchCodeFixTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no fix is offered when a comment stands in front of the body or behind it on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForACommentOnTheLineOfTheBody(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        while (a) /* x */ {|RH5120:c--;|}
                                        while (a) {|RH5120:c--;|} // y
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered behind a label with a comment in front of it, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-006")]
    public async Task FixIsWithheldBehindALabelWithACommentInFrontOfIt(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool a, int c) => $"""
                                        {F(() =>
                                        {
                                            if (a) goto L;
                                            /* x */ L: while (a) {|RH5120:c--;|}
                                            return c;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is offered for the same statement without the comment, from the column of the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-006")]
    public async Task FixIsOfferedBehindALabelWithoutAComment(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool a, int c) => $"""
                                        {F(() =>
                                        {
                                            if (a) goto L;
                                            L: while (a) {|RH5120:c--;|}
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

                                     string M(bool a, int c) => $"""
                                         {F(() =>
                                         {
                                             if (a) goto L;
                                             L: while (a)
                                                 c--;
                                             return c;
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered in a body of an <c>if</c> or an <c>else</c> that RH5405 reports on the line of its
    /// header, in a block that RH5403 reports, and in a body of a lambda or a method that RH5417 reports
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-008")]
    public async Task FixIsWithheldInsideCodeReportedForStandingOnOneLine(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a) while (b) {|RH5120:c--;|}
                                        if (a)
                                        {
                                            c++;
                                        }
                                        else while (b) {|RH5120:c--;|}
                                        while (a) { while (b) {|RH5120:c--;|} }
                                        Action f = () => { while (a) {|RH5120:c--;|} };
                                    }

                                    void N(bool a, int c) { while (a) {|RH5120:c--;|} }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered in the body on one line of a constructor, an accessor, a local function, and an
    /// anonymous method, which RH5417 reports
    /// </summary>
    /// <param name="code">The code with the reported construct</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("C(bool a) { while (a) {|RH5120:_c--;|} }")]
    [DataRow("int P { get { lock (this) {|RH5120:_c--;|} return _c; } }")]
    [DataRow("void M(bool a) => _c = F(() => { while (a) {|RH5120:_c--;|} return _c; });\n    int F(Func<int> f) => f();")]
    [DataRow("Action M() => delegate { lock (this) {|RH5120:_c--;|} };")]
    [Requirement("RH5120-008")]
    public async Task FixIsWithheldInsideEveryFunctionBodyOnOneLine(string code)
    {
        const string template = """
                                using System;

                                class C
                                {
                                    int _c;

                                    @@
                                }
                                """;

        await VerifyNoCodeFixIsOffered(template.Replace("@@", code));
    }

    /// <summary>
    /// Verifies that no fix is offered when the reported block or body encloses the owner at a greater depth
    /// </summary>
    /// <param name="code">The code with the reported construct</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("if (a) while (b) {|RH5120:while (a) {|RH5120:c--;|}|}")]
    [DataRow("while (a) { { while (b) {|RH5120:c--;|} } }")]
    [DataRow("do { try { while (b) {|RH5120:c--;|} } finally { c++; } } while (a);")]
    [DataRow("if (a)\n        {\n            c++;\n        }\n        else if (b) while (a) {|RH5120:c--;|}")]
    [Requirement("RH5120-008")]
    public async Task FixIsWithheldAtAnyDepthInsideCodeReportedForStandingOnOneLine(string code)
    {
        const string template = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        @@
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(template.Replace("@@", code));
    }

    /// <summary>
    /// Verifies that no fix is offered in a body on one line that starts on the line on which the header of its <c>if</c> ends,
    /// when the header spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-008")]
    public async Task FixIsWithheldBehindAHeaderThatSpansLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a
                                            && b) while (b) {|RH5120:c--;|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered in a block on one line for which RH5403 is turned off
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-008")]
    public async Task FixIsWithheldWhereTheOtherRuleIsTurnedOff(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                #pragma warning disable RH5403
                                        while (a) { while (b) {|RH5120:c--;|} }
                                #pragma warning restore RH5403
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is offered in a body of an <c>if</c> below its header and in the block of a <c>try</c> on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-008")]
    public async Task FixIsOfferedBelowTheHeaderOfAnIfAndInsideATryBlockOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                            while (b) {|RH5120:c--;|}
                                        try { while (a) {|RH5120:c--;|} } finally { c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         if (a)
                                             while (b)
                                                 c--;
                                         try { while (a)
                                                   c--; } finally { c++; }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered in a block that is a statement of its own and in a <c>checked</c> block, both on one
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-008")]
    public async Task FixIsOfferedInsideABlockOnOneLineThatNoRuleReports(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        { while (a) {|RH5120:c--;|} }
                                        checked { while (a) {|RH5120:c--;|} }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         { while (a)
                                               c--; }
                                         checked { while (a)
                                                       c--; }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered in a body on the line of its <c>if</c> that spans lines, which RH5405 does not report
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-008")]
    public async Task FixIsOfferedInABodyOfAnIfThatSpansLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a) while (b) {|RH5120:N(c,
                                                           c);|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         if (a) while (b)
                                                    N(c,
                                                      c);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered when the owner holds a shape the formatter refuses, a comment in front of a comma on a
    /// later line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixIsWithheldForSyntaxTheFormatterDoesNotSupport(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:N(c
                                                    // x
                                                    , c);|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    #endregion // Tests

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
                                            while (b) {|#0:c--;|}
                                        try { while (a) {|#1:c--;|} } finally { c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         if (a)
                                             while (b)
                                                 c--;
                                         try { while (a)
                                                   c--; } finally { c++; }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}