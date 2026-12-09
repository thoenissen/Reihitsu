using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineAnalyzerTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-001")]
    [Requirement("RH5403-002")]
    [Requirement("RH5403-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true) {|#0:{|} return; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         if (true)
                                         {
                                             return;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the inserted line breaks match the document's detected CRLF end-of-line sequence instead of
    /// <see cref="System.Environment.NewLine"/>, so the fix does not introduce mixed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyInsertedLineBreaksUseDetectedCarriageReturnLineFeedEndOfLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true) { return; }
                                    }
                                }
                                """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.DoesNotContain("\n", fixedSource.Replace("\r\n", string.Empty));
    }

    /// <summary>
    /// Verifies that the complete shared statement-parent family reports populated single-line bodies
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLOCK-001")]
    [Requirement("RH5403-001")]
    [Requirement("RH5403-002")]
    public async Task VerifyAdditionalStatementParentsAreDetected()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    unsafe void Method((int, int)[] values, IDisposable disposable, int[] buffer)
                                    {
                                        foreach (var (first, second) in values) {|#0:{|} return; }
                                        using (disposable) {|#1:{|} return; }
                                        lock (this) {|#2:{|} return; }
                                        fixed (int* item = buffer) {|#3:{|} return; }
                                        do {|#4:{|} return; } while (false);
                                    }
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject),
                     Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that empty covered bodies and populated catch bodies remain outside RH5403
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLOCK-001")]
    [Requirement("RH5403-001")]
    public async Task VerifyEmptyCoveredBodyAndCatchAreExcluded()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        do { } while (false);

                                        try
                                        {
                                        }
                                        catch { return; }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single-line block nested in a lambda body is detected, so the rule reaches blocks that are
    /// not direct descendants of a member declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLOCK-001")]
    public async Task VerifySingleLineBlockInsideLambdaBodyIsDetected()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Action action = () =>
                                                        {
                                                            if (true) {|#0:{|} return; }
                                                        };
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line block nested in a local function is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLOCK-001")]
    public async Task VerifySingleLineBlockInsideLocalFunctionIsDetected()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        void Local()
                                        {
                                            if (true) {|#0:{|} return; }
                                        }

                                        Local();
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a block of an if or else statement holding statements on one line is reported on its opening
    /// brace, while an empty block on one line and a lambda body are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-001")]
    [Requirement("RH5403-002")]
    public async Task VerifyBlockWithStatementsOnOneLineIsReportedOnBrace()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a) {|RH5403:{|} M(a); }
                                        else {|RH5403:{|} M(a); M(a); }
                                        while (a) { }
                                        System.Action f = () => { M(a); };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the blocks of while and for statements holding a statement on one line are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLOCK-001")]
    [Requirement("RH5403-001")]
    public async Task VerifyWhileAndForBlocksOnOneLineAreReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        while (a) {|RH5403:{|} M(a); }
                                        for (var i = 0; i < 1; i++) {|RH5403:{|} M(a); }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a nested block, checked and unchecked blocks, a block in a switch section, and a method body on
    /// one line are not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLOCK-001")]
    public async Task VerifyBlocksOutsideControlFlowStatementsAreNotChecked()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        { M(a); }
                                        checked { M(a); }
                                        unchecked { M(a); }
                                        switch (a)
                                        {
                                            case 1: { M(a); break; }
                                        }
                                    }

                                    void N(int a) { M(a); }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix lays out the if statement that owns the reported block with each brace and each statement
    /// on its own line, including the block of its else clause
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    public async Task VerifyFixLaysOutIfStatementWithItsElse()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a) {|RH5403:{|} M(a); }
                                        else {|RH5403:{|} M(a); M(a); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         if (a)
                                         {
                                             M(a);
                                         }
                                         else
                                         {
                                             M(a);
                                             M(a);
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix lays out the if statement that owns the reported block with each brace and each statement
    /// on its own line, including the block of its else clause, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    public async Task VerifyFixLaysOutIfStatementWithItsElseWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a) {|RH5403:{|} M(a); }
                                        else {|RH5403:{|} M(a); M(a); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         if (a)
                                         {
                                             M(a);
                                         }
                                         else
                                         {
                                             M(a);
                                             M(a);
                                         }
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that the fix of a one-line loop body that holds a switch statement keeps the switch statement as written, on
    /// one line, because it is a statement of the block, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixOfABodyHoldingASwitchKeepsTheSwitchStatementAsWritten()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in xs) {|RH5403:{|} switch (x) { case 1: continue; case 2: return; } }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in xs)
                                         {
                                             switch (x) { case 1: continue; case 2: return; }
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that a refused comment in the else block withholds the fix for the single-lined if block: the fix
    /// formats the whole if statement, which the formatter refuses, although the reported block holds no refused shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedWhenTheOwningStatementHoldsACommentTheFormatterRefuses()
    {
        const string source = """
                              internal class C
                              {
                                  private void M(bool a)
                                  {
                                      if (a) {|RH5403:{|} M(a); }
                                      else
                                      {
                                          int /* c */ y = 1;
                                      }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class TestClass
                              {
                                  void Method()
                                  {
                                      if (true) { if (true) { return; } }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies the spec example: no blank line is inserted above a comment that leads the statement whose block the
    /// fix lays out, where formatting the document would insert one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a = 1;
                                        // c
                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a = 1;
                                         // c
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no blank line is inserted above the statement whose block the fix lays out when it directly
    /// follows another statement, where formatting the document would insert one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveStatementBehindAnotherStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a = 1;
                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a = 1;
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no blank line is inserted above the statement whose block the fix lays out when it follows another
    /// statement of a switch section, and that the statement behind it keeps its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveStatementBehindAnotherStatementOfASwitchSection(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                a = 2;
                                                if (a > 0) {|RH5403:{|} a++; }
                                                break;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         switch (a)
                                         {
                                             case 1:
                                                 a = 2;
                                                 if (a > 0)
                                                 {
                                                     a++;
                                                 }
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment above the statement whose block the fix lays out keeps its column when it stands in
    /// another column than the statement, and that the blank line above it stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsTheColumnOfACommentInAnotherColumnThanTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a = 1;

                                      // c
                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a = 1;

                                       // c
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional block directly above the statement whose block the fix lays out stays as written,
    /// with no blank line inserted above or below it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsADirectiveDirectlyAboveTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a = 1;
                                #if DEBUG
                                        a = 2;
                                #endif
                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a = 1;
                                 #if DEBUG
                                         a = 2;
                                 #endif
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the one blank line above a comment that leads the statement whose block the fix lays out stays one
    /// blank line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsOneBlankLineAboveTheCommentThatLeadsTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a = 1;

                                        // c
                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a = 1;

                                         // c
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line between the opening brace of the method body and the statement whose block the fix
    /// lays out stays, where formatting the document would remove it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsTheBlankLineBetweenTheOpeningBraceAndTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {

                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {

                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that two blank lines above the statement whose block the fix lays out stay, where formatting the
    /// document would collapse them into one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsTwoBlankLinesAboveTheStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a = 1;


                                        if (a > 0) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a = 1;


                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a statement indented with two tabs keeps the tabs in front of it and lays out the block
    /// from column 2, each tab counted as one column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixOfAStatementIndentedWithTabsKeepsTheTabsAndCountsEachAsOneColumn(string endOfLine)
    {
        const string testData = "class C\n{\n    void M(int a)\n    {\n\t\tif (a > 0) {|RH5403:{|} a++; }\n    }\n}";
        const string fixedData = "class C\n{\n    void M(int a)\n    {\n\t\tif (a > 0)\n  {\n      a++;\n  }\n    }\n}";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies a block whose statements share its line inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while a block whose statements share its line that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-004")]
    public async Task BlockInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b) => $"a {F(() => { if (b) { return 1; } return 0; })} b";

                                    string Q(bool b) => $@"x {$"a {F(() => { if (b) { return 1; } return 0; })} b"} y";

                                    int N(bool b)
                                    {
                                        if (b) {|RH5403:{|} return $"{1}".Length; }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a block whose statements share its line inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-004")]
    public async Task BlockInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b) => $"a {F(() => { if (b) {|RH5403:{|} return 1; } return 0; })} b";

                                    string Q(bool b) => $@"x {$"a {F(() => { if (b) {|RH5403:{|} return 1; } return 0; })} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a block whose statements share its line inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-004")]
    public async Task BlockInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b) => $@"a {F(() => { if (b) {|RH5403:{|} return 1; } return 0; })} b";

                                    string P(bool b) => @$"a {F(() => { if (b) {|RH5403:{|} return 1; } return 0; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the change example: the fix formats the statement that holds the reported block, and the gaps of its header the
    /// formatter joins — a <c>foreach</c> statement's <c>in</c>, a relational pattern's value, and a statement's <c>;</c> — are
    /// joined in its result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BREAK-049")]
    [Requirement("FMT-BREAK-051")]
    public async Task VerifyFixJoinsTheNewGapsOfTheStatementsHeader()
    {
        const string testData = """
                                class C
                                {
                                    void M(int[] xs, object o, int i)
                                    {
                                        foreach (var x
                                            in xs) {|#0:{|} M(xs, o, x); }

                                        if (o is >
                                            1) {|#1:{|} M(xs, o, -i); }

                                        do {|#2:{|} i--; } while (i > 0)
                                            ;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int[] xs, object o, int i)
                                     {
                                         foreach (var x in xs)
                                         {
                                             M(xs, o, x);
                                         }

                                         if (o is > 1)
                                         {
                                             M(xs, o, -i);
                                         }

                                         do
                                         {
                                             i--;
                                         }
                                         while (i > 0);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the change example: a comment in front of the <c>;</c> of a <c>do</c> statement withholds the fix, because the
    /// formatter refuses the statement it would format, while the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheSemicolonOfADoStatement()
    {
        const string source = """
                              class C
                              {
                                  void M(int i)
                                  {
                                      do {|RH5403:{|} i--; } while (i > 0) /* c */ ;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix formats the header of a <c>foreach</c> statement it lays out as the formatter does: an <c>in</c>
    /// written directly behind a deconstruction gets one space in front of it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("FMT-SPACE-029")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixWritesTheSpaceInFrontOfTheInOfAForEachBehindADeconstruction(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M((int, int)[] ps)
                                    {
                                        foreach (var (c, d)in ps) {|RH5403:{|} M(ps); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M((int, int)[] ps)
                                     {
                                         foreach (var (c, d) in ps)
                                         {
                                             M(ps);
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix keeps the code of a statement that holds a query, so a <c>select</c> written directly in front
    /// of an opening parenthesis stays as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsASelectWrittenDirectlyInFrontOfPunctuation(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(bool b, int[] xs)
                                    {
                                        if (b) {|RH5403:{|} var a = from x in xs select(x, x); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(bool b, int[] xs)
                                     {
                                         if (b)
                                         {
                                             var a = from x in xs select(x, x);
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix keeps the code of a statement that holds a query, so a <c>select</c> clause written directly
    /// behind the <c>)</c> of the <c>where</c> clause in front stays as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAQueryClauseWrittenDirectlyBehindPunctuation(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(bool b, int[] xs)
                                    {
                                        if (b) {|RH5403:{|} var a = from x in xs where (x > 0)select x; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(bool b, int[] xs)
                                     {
                                         if (b)
                                         {
                                             var a = from x in xs where (x > 0)select x;
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example for RH5403: the statements of the block keep their own code, and no blank line is
    /// inserted between them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("RH5403-003")]
    public async Task FixKeepsTheCodeOfTheStatementsOfTheBlock(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} int  y = a; a++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             int  y = a;
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example of a nested construct for RH5403: one application of the fix to the outer block keeps
    /// the nested statement, whose block stays reported, and fixing every diagnostic lays out both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("RH5403-003")]
    public async Task FixOfTheOuterBlockKeepsANestedReportedBlock(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} if (a > 1) {|RH5403:{|} a++; } }
                                    }
                                }
                                """;
        const string fixedByOuterData = """
                                        class C
                                        {
                                            void M(int a)
                                            {
                                                if (a > 0)
                                                {
                                                    if (a > 1) {|RH5403:{|} a++; }
                                                }
                                            }
                                        }
                                        """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             if (a > 1)
                                             {
                                                 a++;
                                             }
                                         }
                                     }
                                 }
                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => root.DescendantNodes().OfType<BlockSyntax>().First(block => block.Parent is IfStatementSyntax).OpenBraceToken.GetLocation());

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5403-003 example: a statement that spans lines in the block of the <c>else</c> moves as one piece with its
    /// first token
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAStatementThatSpansLinesInTheBlockOfTheElseAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                                N(1,
                                                    2);
                                        }
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             N(1,
                                                 2);
                                         }
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break formatting would join inside a statement of the block of the <c>else</c> is joined, and that
    /// the rest of the statement keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAStatementAndKeepsTheRestOfItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, string s)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                            a = s
                                                .Length+1;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, string s)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             a = s.Length+1;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the blank lines between two statements of a block of the statement stay as written, where formatting the
    /// document would collapse them to one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheBlankLinesBetweenTwoStatements(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                            a++;


                                            a--;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             a++;


                                             a--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts inside a comment that spans lines keeps its column while the statement that holds the
    /// comment moves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfALineInsideACommentThatSpansLinesInAMovedStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                                N(1, /* x
                                   y */ 2);
                                        }
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             N(1, /* x
                                    y */ 2);
                                         }
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between two statements keeps its place and gets no blank line above it, and
    /// that an end-of-line comment behind a statement stays behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixInsertsNoBlankLineAboveACommentBetweenTwoStatements(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                            a++; // c
                                            /* d */
                                            a--;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             a++; // c
                                             /* d */
                                             a--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the directive lines between two statements keep their place and that the statement between them keeps its
    /// code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("RH5403-003")]
    public async Task FixKeepsTheCodeOfAStatementBetweenTwoPragmaDirectives(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                            a++;
                                #pragma warning disable CS0219
                                            int  b = 1;
                                #pragma warning restore CS0219
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             a++;
                                 #pragma warning disable CS0219
                                             int  b = 1;
                                 #pragma warning restore CS0219
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line breaks behind the question mark and the colon of a conditional expression in a statement of the
    /// reported block are kept where they are written, although the line-break phase moves them in front of those tokens
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, int b, int c)
                                    {
                                        if (a) {|RH5403:{|} b++; } else {
                                            var r = a ?
                                                b :
                                                c;
                                            return r;
                                        }
                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, int b, int c)
                                     {
                                         if (a)
                                         {
                                             b++;
                                         }
                                         else
                                         {
                                             var r = a ?
                                                 b :
                                                 c;
                                             return r;
                                         }
                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line breaks behind a binary operator and behind a pattern combinator in a statement of the reported
    /// block are kept where they are written, although the line-break phase moves them to the start of the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindABinaryOperatorAndAPatternCombinatorInAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, int b, int c)
                                    {
                                        if (a) {|RH5403:{|} b++; } else {
                                            var u = b +
                                                c;
                                            var x = b is > 0 and
                                                < 9;
                                            return x ? u : 0;
                                        }
                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, int b, int c)
                                     {
                                         if (a)
                                         {
                                             b++;
                                         }
                                         else
                                         {
                                             var u = b +
                                                 c;
                                             var x = b is > 0 and
                                                 < 9;
                                             return x ? u : 0;
                                         }
                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line breaks behind the dots of a member access chain and behind <c>is</c> in the statements of the
    /// reported block are joined, as the line-break phase joins them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsTheLineBreaksBehindTheDotsOfAChainAndBehindIsInTheStatements(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    bool M(object o, int i, string s, bool a)
                                    {
                                        if (a) {|RH5403:{|} i++; } else {
                                            var t = s.
                                                Trim().
                                                ToUpper().
                                                Length;
                                            var p = o is
                                                string;
                                            var q = i is
                                                > 0;
                                            var w = o is
                                                string v && v.Length > t;
                                            return p && q && w;
                                        }
                                        return false;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     bool M(object o, int i, string s, bool a)
                                     {
                                         if (a)
                                         {
                                             i++;
                                         }
                                         else
                                         {
                                             var t = s.Trim().ToUpper().Length;
                                             var p = o is string;
                                             var q = i is > 0;
                                             var w = o is string v && v.Length > t;
                                             return p && q && w;
                                         }
                                         return false;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the content and closing-quote lines of a raw string literal in a statement that keeps its column keep their
    /// columns, also where they do not stand in the column of the opening quotes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLinesOfARawStringInAStatementThatKeepsItsColumn(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                            var s = """
                                                text
                                                """;
                                            return s;
                                        }
                                        return "";
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             var s = """
                                                 text
                                                 """;
                                             return s;
                                         }
                                         return "";
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the content and closing-quote lines of a raw string literal in a statement that moves six columns to the
    /// right move by those six columns, also where they do not stand in the column of the opening quotes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheLinesOfARawStringByTheShiftOfItsStatement(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else {
                                      var s = """
                                          text
                                          """;
                                      return s;
                                        }
                                        return "";
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             var s = """
                                                 text
                                                 """;
                                             return s;
                                         }
                                         return "";
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line of a directive written indented inside a statement that moves keeps its column, while the
    /// statement's code lines move with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfAnIndentedDirectiveInsideAStatementThatMoves(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; }
                                        else {
                                          if (b)
                                          {
                                              #pragma warning disable CS0168
                                              a += 2;
                                          }
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, bool b)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             if (b)
                                             {
                                               #pragma warning disable CS0168
                                                 a += 2;
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the conditional directives in column 0 and the disabled text inside a statement that moves keep their
    /// columns, while the statement's code lines, the active branch included, move with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnsOfDirectivesInColumnZeroAndOfDisabledTextInsideAStatementThatMoves(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; }
                                        else {
                                          if (b)
                                          {
                                #if NEVER
                                              a += 2;
                                #else
                                              a += 3;
                                #endif
                                          }
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, bool b)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             if (b)
                                             {
                                 #if NEVER
                                               a += 2;
                                 #else
                                                 a += 3;
                                 #endif
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment lines inside a statement that moves move with it, one in the column of the code and one
    /// written right of it, so each keeps its column relative to the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheCommentLinesInsideAStatementWithIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; }
                                        else {
                                          if (b)
                                          {
                                              // aligned note
                                              a += 2;
                                                  // off note
                                              a += 3;
                                          }
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, bool b)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             if (b)
                                             {
                                                 // aligned note
                                                 a += 2;
                                                     // off note
                                                 a += 3;
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of a directive line inside a statement that moves does not withhold the fix, because the
    /// directive line keeps its column, and that the line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixIsOfferedForATabInFrontOfADirectiveLineInsideAStatementThatMovesAndKeepsTheTab(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; }
                                        else {
                                          if (b)
                                          {
                                →#pragma warning disable CS0168
                                              a += 2;
                                          }
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, bool b)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else
                                         {
                                             if (b)
                                             {
                                 →#pragma warning disable CS0168
                                                 a += 2;
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block in which the chain layout moves the line break behind a <c>?.</c> link
    /// in front of the <c>?</c>, across two tokens, is laid out as formatting lays it out, while the next statement keeps its
    /// code and the blank line in front of it is the formatter's
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAStatementWhoseLineBreakBehindAConditionalAccessLinkMovesAsTheFormatterDoes(string endOfLine)
    {
        const string testData = """
                                using System.Linq;

                                class C
                                {
                                    object M(bool b, string[] l)
                                    {
                                        if (b) {|RH5403:{|} b = !b; } else {
                                            var r = l
                                                .Where(x => x != null)
                                                .FirstOrDefault()?.
                                                ToString();
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Linq;

                                 class C
                                 {
                                     object M(bool b, string[] l)
                                     {
                                         if (b)
                                         {
                                             b = !b;
                                         }
                                         else
                                         {
                                             var r = l.Where(x => x != null)
                                                      .FirstOrDefault()
                                                      ?.ToString();

                                             return  r;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block in which the chain layout moves the line break behind a <c>!.</c> link
    /// in front of the <c>!</c>, across two tokens, is laid out as formatting lays it out, while the next statement keeps its
    /// code and the blank line in front of it is the formatter's
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAStatementWhoseLineBreakBehindANullForgivingLinkMovesAsTheFormatterDoes(string endOfLine)
    {
        const string testData = """
                                #nullable enable
                                using System.Linq;

                                class C
                                {
                                    object M(bool b, string?[] l)
                                    {
                                        if (b) {|RH5403:{|} b = !b; } else {
                                            var r = l
                                                .Where(x => x != null)
                                                .FirstOrDefault()!.
                                                ToString();
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 #nullable enable
                                 using System.Linq;

                                 class C
                                 {
                                     object M(bool b, string?[] l)
                                     {
                                         if (b)
                                         {
                                             b = !b;
                                         }
                                         else
                                         {
                                             var r = l.Where(x => x != null)
                                                      .FirstOrDefault()
                                                      !.ToString();

                                             return  r;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block keeps the line break behind the <c>.</c> of a chain link, which the
    /// chain layout moves across the single token <c>.</c>, while the joined link moves behind the chain's first token and the
    /// link under it stays under it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreakBehindTheDotOfAChainLinkInAStatement(string endOfLine)
    {
        const string testData = """
                                using System.Linq;

                                class C
                                {
                                    object M(bool b, string[] l)
                                    {
                                        if (b) {|RH5403:{|} b = !b; } else {
                                            var r = l
                                                .Where(x => x != null)
                                                .FirstOrDefault().
                                                ToString();
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Linq;

                                 class C
                                 {
                                     object M(bool b, string[] l)
                                     {
                                         if (b)
                                         {
                                             b = !b;
                                         }
                                         else
                                         {
                                             var r = l.Where(x => x != null)
                                                      .FirstOrDefault().
                                                 ToString();
                                             return  r;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in column 0 inside a hole of a raw string literal keeps column 0 while every other line of
    /// the raw string moves with the statement that holds it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsAColumnZeroCommentLineInAHoleOfARawStringInAStatementThatMoves(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    static string F(int s) => "";

                                    string N(bool b, int y)
                                    {
                                        if (b) { b = !b; } else {
                                        var s = $$"""
                                            a{{F(
                                // c
                                            y)}}b
                                            """;
                                        return  s;
                                        }

                                        return "";
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     static string F(int s) => "";

                                     string N(bool b, int y)
                                     {
                                         if (b)
                                         {
                                             b = !b;
                                         }
                                         else
                                         {
                                             var s = $$"""
                                                 a{{F(
                                 // c
                                                 y)}}b
                                                 """;
                                             return  s;
                                         }

                                         return "";
                                     }
                                 }
                                 """";

        var source = ConvertEndOfLine(testData, endOfLine);
        var expected = ConvertEndOfLine(fixedData, endOfLine);

        // "$$" is the caret marker of the test markup, so the source carries no markup and the location is given as a span
        await Verify(source,
                     expected,
                     static test =>
                            {
                                test.TestState.MarkupHandling = MarkupMode.None;
                                test.FixedState.MarkupHandling = MarkupMode.None;
                            },
                     Diagnostic(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId).WithSpan(7, 16, 7, 17).WithMessage(MessageFormat));

        Assert.AreEqual(expected, await ApplyCodeFixAsync(source));
    }

    /// <summary>
    /// Verifies that a statement of the reported block keeps the line breaks behind two binary operators, which the
    /// operator layout moves across the single operator token, also where an operand of two or more tokens stands between
    /// the two moved line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindBinaryOperatorsWithAMultiTokenOperandBetweenThemInAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, string s, int c)
                                    {
                                        if (a) {|RH5403:{|} c++; } else {
                                            var r = s.Length +
                                                s.Length +
                                                c;
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, string s, int c)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             var r = s.Length +
                                                 s.Length +
                                                 c;
                                             return  r;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block keeps the line breaks behind two pattern combinators, which the
    /// operator layout moves across the single combinator token, also where a pattern of two or more tokens stands between
    /// the two moved line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindPatternCombinatorsWithAMultiTokenPatternBetweenThemInAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    bool M(bool a, object o, int c)
                                    {
                                        if (a) {|RH5403:{|} c++; } else {
                                            var r = o is int or
                                                System.String or
                                                long;
                                            return  r;
                                        }

                                        return false;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     bool M(bool a, object o, int c)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             var r = o is int or
                                                 System.String or
                                                 long;
                                             return  r;
                                         }

                                         return false;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block keeps the line breaks in front of two commas that start their lines,
    /// which the list layout moves across the single comma token, also where an argument of two or more tokens stands
    /// between the two moved line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksInFrontOfLeadingCommasWithAMultiTokenArgumentBetweenThemInAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int F(int x, int y, int z) => x;

                                    int M(bool a, string s, int c)
                                    {
                                        if (a) {|RH5403:{|} c++; } else {
                                            var r = F(s.Length
                                                , s.Length
                                                , c);
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int F(int x, int y, int z) => x;

                                     int M(bool a, string s, int c)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             var r = F(s.Length
                                                 , s.Length
                                                 , c);
                                             return  r;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block keeps the line breaks behind the <c>?</c> and the <c>:</c> of a
    /// conditional expression, which the conditional layout moves across the single token, also where a branch of two or
    /// more tokens stands between the two moved line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindTheTokensOfAConditionalWithAMultiTokenBranchBetweenThemInAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(bool a, string s, int c)
                                    {
                                        if (a) {|RH5403:{|} c++; } else {
                                            var r = a ?
                                                s.Length :
                                                c;
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(bool a, string s, int c)
                                     {
                                         if (a)
                                         {
                                             c++;
                                         }
                                         else
                                         {
                                             var r = a ?
                                                 s.Length :
                                                 c;
                                             return  r;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement of the reported block in which the chain layout moves the line break behind a <c>!?.</c>
    /// link in front of the link, across three tokens, is laid out as formatting lays it out, while the next statement keeps
    /// its code and the blank line in front of it is the formatter's
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAStatementWhoseLineBreakBehindANullForgivingConditionalAccessLinkMovesAsTheFormatterDoes(string endOfLine)
    {
        const string testData = """
                                #nullable enable
                                using System.Linq;

                                class C
                                {
                                    object? M(bool b, string?[]? l)
                                    {
                                        if (b) {|RH5403:{|} b = !b; } else {
                                            var r = l!
                                                .Where(x => x != null)
                                                .FirstOrDefault()!?.
                                                ToString();
                                            return  r;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 #nullable enable
                                 using System.Linq;

                                 class C
                                 {
                                     object? M(bool b, string?[]? l)
                                     {
                                         if (b)
                                         {
                                             b = !b;
                                         }
                                         else
                                         {
                                             var r = l!.Where(x => x != null)
                                                      .FirstOrDefault()
                                                      !?.ToString();

                                             return  r;
                                         }

                                         return 0;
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
        const string testCode = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true) {|#0:{|} if (true) {|#1:{|} return; } }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         if (true)
                                         {
                                             if (true)
                                             {
                                                 return;
                                             }
                                         }
                                     }
                                 }
                                 """;

        // The inner if statement is a statement of the outer block, so the outer fix keeps it as written and its block stays
        // reported; one Fix All application still has to lay out both blocks, as applying the two fixes one after the
        // other does
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}