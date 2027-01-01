using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests the fixes of <see cref="RH5405BracesMustNotBeOmittedCodeFixProvider"/> for bodies whose fixes change neighboring text: bodies
/// with a <c>switch</c> label behind them whose column another fix can change, and bodies that end at the same token
/// </summary>
[TestClass]
public class RH5405BracesMustNotBeOmittedNeighboringFixTests : BatchCodeFixTestsBase<RH5405BracesMustNotBeOmittedAnalyzer, RH5405BracesMustNotBeOmittedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix of a body is withheld when the label behind it would take its column from the line of a
    /// <c>{</c> that starts with a label of an outer <c>switch</c>, in front of the fixes for the other bodies and behind them,
    /// and that Fix All and the single fixes correct every other body
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixIsWithheldForALabelBehindTheBodyWhoseColumnAnotherFixCanChange(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                if (b) {|RH5405:return 1;|}
                                                else {|RH5405:return 2;|} case 2: switch (y) { case 5:
                                                if (b) {|RH5405:return 5;|}
                                                else {|RH5405:return 6;|} case 6:
                                                return 7; }
                                                return 0;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 if (b)
                                                 {
                                                     return 1;
                                                 }
                                                 else
                                                 {
                                                     return 2;
                                                 }
                                             case 2: switch (y) { case 5:
                                                 if (b)
                                                 {
                                                     return 5;
                                                 }
                                                 else {|RH5405:return 6;|} case 6:
                                                 return 7; }
                                                 return 0;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that the fix of a body is withheld when the label behind it would take its column from the line of a
    /// <c>{</c> that starts inside a lambda of the governing expression, which the fix of a body in that lambda moves away
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixIsWithheldForALabelBehindTheBodyInASwitchBehindALambdaInItsHeader(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    int M(bool b)
                                    {
                                        switch (F(() => {
                                            if (b)
                                                    {|RH5405:return 1;|} return 2; })) { case 1:
                                                if (b) {|RH5405:return 3;|}
                                                else {|RH5405:return 4;|} case 2:
                                                return 5;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     int M(bool b)
                                     {
                                         switch (F(() => {
                                             if (b)
                                             {
                                                     return 1;
                                             }
                                             return 2; })) { case 1:
                                                 if (b)
                                                 {
                                                     return 3;
                                                 }
                                                 else {|RH5405:return 4;|} case 2:
                                                 return 5;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that the fix of a body with a label behind it is withheld whatever stands in front of the <c>switch</c>
    /// keyword or the <c>{</c> on the line of the <c>{</c>, also when the label above starts its line behind a comment only
    /// </summary>
    /// <param name="header">The <c>switch</c> statement in front of its first statement, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("b = !b; switch (x) { case 1:", DisplayName = "earlier statement")]
    [DataRow("{ } switch (x) { case 1:", DisplayName = "block")]
    [DataRow("while (b) switch (x) { case 1:", DisplayName = "loop header")]
    [DataRow("/* c */ switch (x) { case 1:", DisplayName = "comment in front of the keyword")]
    [DataRow("switch (x)\n        /* c */ { case 1:", DisplayName = "comment in front of the brace")]
    [DataRow("switch (x\n                + y) { case 1:", DisplayName = "later line of the header")]
    [DataRow("b = !b; switch (x) {\n            /* c */ case 1:", DisplayName = "label above behind a comment")]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsWithheldForALabelBehindTheBodyWhenOtherCodeStartsTheLineOfTheBrace(string header)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        HEADER
                                                while (true)
                                                    if (b) {|RH5405:return 1;|} case 2:
                                                return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData.Replace("HEADER", header, StringComparison.Ordinal), endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a label behind the body keeps the fix when a label above it starts its line, although the line of the
    /// <c>{</c> starts with other code, and when that line starts with the <c>{</c> itself
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("RH5122-004")]
    public async Task FixIsOfferedForALabelBehindTheBodyWhoseColumnNoOtherFixCanChange(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool b)
                                    {
                                        b = !b; switch (x) { case 1:
                                                return 1;
                                            case 2:
                                                if (b) {|RH5405:return 2;|}
                                                else {|RH5405:return 3;|} case 3:
                                                return 4;
                                        }

                                        switch (x)
                                        { case 1:
                                                if (b) {|RH5405:return 2;|}
                                                else {|RH5405:return 3;|} case 3:
                                                return 4;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool b)
                                     {
                                         b = !b; switch (x) { case 1:
                                                 return 1;
                                             case 2:
                                                 if (b)
                                                 {
                                                     return 2;
                                                 }
                                                 else
                                                 {
                                                     return 3;
                                                 }
                                             case 3:
                                                 return 4;
                                         }

                                         switch (x)
                                         { case 1:
                                                 if (b)
                                                 {
                                                     return 2;
                                                 }
                                                 else
                                                 {
                                                     return 3;
                                                 }
                                             case 3:
                                                 return 4;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the start of the line of the <c>{</c> withholds the fix only for a label behind the body, not for a
    /// statement there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-BRACE-003")]
    public async Task FixIsOfferedForAStatementBehindTheBodyInASwitchBehindOtherCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool b)
                                    {
                                        b = !b; switch (x) { case 1:
                                                if (b) {|RH5405:return 1;|} return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool b)
                                     {
                                         b = !b; switch (x) { case 1:
                                                 if (b)
                                                 {
                                                     return 1;
                                                 }
                                                 return 2;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All writes the closing brace of each of two bodies that end at the same token when both braces
    /// stand in one column, so that their text is the same
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllWrapsBodiesThatEndAtOneTokenInTheSameColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool a, bool b)
                                    {
                                        if (a)
                                        {|RH5405:if (b) {|RH5405:return 1;|}|}

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool a, bool b)
                                     {
                                         if (a)
                                         {
                                         if (b)
                                         {
                                             return 1;
                                         }
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All writes the closing braces of two bodies that end at the same token from the inner one to the
    /// outer one when they stand in different columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllWrapsBodiesThatEndAtOneTokenInDifferentColumns(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5405:if (b) {|RH5405:return 1;|}|}

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             if (b)
                                             {
                                                 return 1;
                                             }
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All writes a statement behind two bodies that end at the same token once, below both closing
    /// braces and in the column of the outer one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllMovesAStatementBehindBodiesThatEndAtOneTokenOnce(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool a, bool b)
                                    {
                                        if (a)
                                            {|RH5405:if (b) {|RH5405:return 1;|}|} x++;

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             if (b)
                                             {
                                                 return 1;
                                             }
                                         }
                                         x++;

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All writes a label behind two bodies that end at the same token once, below both closing braces
    /// and in the column of the labels
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-BRACE-002")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    [Requirement("RH5122-004")]
    public async Task FixAllMovesALabelBehindBodiesThatEndAtOneTokenOnce(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool a, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                while (true)
                                                    if (a)
                                                        {|RH5405:if (b) {|RH5405:return 1;|}|} case 2:
                                                return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool a, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 while (true)
                                                     if (a)
                                                     {
                                                         if (b)
                                                         {
                                                             return 1;
                                                         }
                                                     }
                                             case 2:
                                                 return 2;
                                         }

                                         return 0;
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
        const string testData = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        if (a)
                                            {|#0:return 1;|}
                                        else
                                            {|#1:return 2;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             return 1;
                                         }
                                         else
                                         {
                                             return 2;
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5405BracesMustNotBeOmittedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}