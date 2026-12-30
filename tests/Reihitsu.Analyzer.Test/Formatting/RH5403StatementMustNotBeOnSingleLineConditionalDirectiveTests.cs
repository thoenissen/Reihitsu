using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/>
/// where a conditional directive stands behind the statement the fix lays out. A line of the <c>else</c> body starts left of the statement,
/// so the fix lays that body out instead of keeping it (FMT-PIPE-035)
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineConditionalDirectiveTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the bodies behind the last block of the statement stay unbraced in front of an <c>#if</c> whose code
    /// the build compiles, where no disabled text stands behind the statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-PIPE-024")]
    public async Task FixKeepsTheBodiesInFrontOfACompiledGroupBehindTheStatementUnbraced(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int[] xs)
                                    {
                                        if (a) {|RH5403:{|} M(a, xs); }
                                        else
                                            foreach (var x in xs)
                                      if (x > 0)
                                          M(a, xs);
                                #if !X
                                        a = xs.Length > 0;
                                #endif
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int[] xs)
                                     {
                                         if (a)
                                         {
                                             M(a, xs);
                                         }
                                         else
                                             foreach (var x in xs)
                                                 if (x > 0)
                                                 {
                                                     M(a, xs);
                                                 }
                                 #if !X
                                         a = xs.Length > 0;
                                 #endif
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the bodies behind the last block of the statement stay unbraced when they end in an <c>if</c> without
    /// <c>else</c> and disabled text stands behind the statement, outside the code the fix formats. A line of the <c>else</c> body
    /// starts left of the statement, so the fix lays that body out instead of keeping it (FMT-PIPE-035)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-PIPE-024")]
    public async Task FixKeepsTheBodiesInFrontOfDisabledTextBehindTheStatementUnbraced(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int[] xs)
                                    {
                                        if (a) {|RH5403:{|} M(a, xs); }
                                        else
                                            foreach (var x in xs)
                                      if (x > 0)
                                          M(a, xs);
                                #if X
                                      else
                                          a = false;
                                #endif
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int[] xs)
                                     {
                                         if (a)
                                         {
                                             M(a, xs);
                                         }
                                         else
                                             foreach (var x in xs)
                                                 if (x > 0)
                                                 {
                                                     M(a, xs);
                                                 }
                                 #if X
                                       else
                                           a = false;
                                 #endif
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the bodies behind the last block of the statement are braced when the disabled text behind the statement is
    /// the other branch of a group that starts in front of it, because no build holds both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-PIPE-024")]
    public async Task FixBracesTheBodiesOfAStatementInOneBranchOfAGroupThatStartsInFrontOfIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int[] xs)
                                    {
                                #if !X
                                        if (a) {|RH5403:{|} M(a, xs); }
                                        else
                                            foreach (var x in xs)
                                      if (x > 0)
                                          M(a, xs);
                                #else
                                        M(a, xs);
                                #endif
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int[] xs)
                                     {
                                 #if !X
                                         if (a)
                                         {
                                             M(a, xs);
                                         }
                                         else
                                         {
                                             foreach (var x in xs)
                                             {
                                                 if (x > 0)
                                                 {
                                                     M(a, xs);
                                                 }
                                             }
                                         }
                                 #else
                                         M(a, xs);
                                 #endif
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
                                class C
                                {
                                    void M(bool a, int[] xs)
                                    {
                                        if (a) {|#0:{|} M(a, xs); }
                                        else
                                            foreach (var x in xs)
                                      if (x > 0)
                                          M(a, xs);
                                #if !X
                                        a = xs.Length > 0;
                                #endif

                                #if !X
                                        if (a) {|#1:{|} M(a, xs); }
                                        else
                                            foreach (var x in xs)
                                      if (x > 0)
                                          M(a, xs);
                                #else
                                        M(a, xs);
                                #endif
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int[] xs)
                                     {
                                         if (a)
                                         {
                                             M(a, xs);
                                         }
                                         else
                                             foreach (var x in xs)
                                                 if (x > 0)
                                                 {
                                                     M(a, xs);
                                                 }
                                 #if !X
                                         a = xs.Length > 0;
                                 #endif

                                 #if !X
                                         if (a)
                                         {
                                             M(a, xs);
                                         }
                                         else
                                         {
                                             foreach (var x in xs)
                                             {
                                                 if (x > 0)
                                                 {
                                                     M(a, xs);
                                                 }
                                             }
                                         }
                                 #else
                                         M(a, xs);
                                 #endif
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}