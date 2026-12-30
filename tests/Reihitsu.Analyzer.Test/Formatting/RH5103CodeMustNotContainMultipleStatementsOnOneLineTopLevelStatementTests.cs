using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer"/> and <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider"/> for the top-level statements of a file
/// </summary>
[TestClass]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineTopLevelStatementTests : BatchCodeFixTestsBase<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer, RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5103-001 example for top-level statements: a statement is reported on the line on which the top-level statement in
    /// front of it ends, and neither the first one behind a using directive nor one behind a leading empty statement is
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    public async Task SpecExampleTopLevelStatementOnThePredecessorsLastLineIsReported(string endOfLine)
    {
        const string source = """
                              using System; Console.WriteLine("a");
                              Console.WriteLine("b"); {|RH5103:Console.WriteLine("c");|}
                              Console.WriteLine("{0}",
                                                1); {|RH5103:Console.WriteLine("d");|}
                              Console.WriteLine("e");
                              ; Console.WriteLine("f");
                              """;

        await VerifyTopLevelDiagnostics(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5103-003 example for top-level statements: each reported statement moves to the first column of a line of its own,
    /// also behind an indented statement, which keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-003")]
    public async Task SpecExampleTopLevelStatementIsMovedToTheFirstColumn(string endOfLine)
    {
        const string source = """
                              using System;

                              Console.WriteLine("a"); {|RH5103:Console.WriteLine("b");|}
                              Console.WriteLine("{0}",
                                                1); {|RH5103:Console.WriteLine("c");|}
                                Console.WriteLine("d"); {|RH5103:Console.WriteLine("e");|}
                              """;
        const string fixedSource = """
                                   using System;

                                   Console.WriteLine("a");
                                   Console.WriteLine("b");
                                   Console.WriteLine("{0}",
                                                     1);
                                   Console.WriteLine("c");
                                     Console.WriteLine("d");
                                   Console.WriteLine("e");
                                   """;

        await VerifyTopLevelCodeFixes(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5103-004 example for top-level statements: a comment or an empty statement in front of the statement leaves it
    /// reported without a fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-004")]
    public async Task SpecExampleCommentOrEmptyStatementInFrontOfATopLevelStatementWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              using System;

                              Console.WriteLine("a"); /* next */ {|RH5103:Console.WriteLine("b");|}
                              Console.WriteLine("c"); ; {|RH5103:Console.WriteLine("d");|}
                              Console.WriteLine("{0}",
                                                1); ; {|RH5103:Console.WriteLine("e");|}
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> and a <c>/** */</c> comment and several empty statements behind a top-level statement, also one that
    /// spans several lines, leave the next one reported without a fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-004")]
    public async Task CommentOrSeveralEmptyStatementsBehindATopLevelPredecessorThatSpansLinesWithholdTheFix(string endOfLine)
    {
        const string source = """
                              using System;

                              Console.WriteLine("{0}",
                                                1); /* c */ {|RH5103:Console.WriteLine("a");|}
                              Console.WriteLine("b"); /** c */ {|RH5103:Console.WriteLine("c");|}
                              Console.WriteLine("d"); ;; {|RH5103:Console.WriteLine("e");|}
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that every top-level statement behind the first one on its line is reported and moved, where blocks and local functions
    /// are the reported statement and the predecessor, on one line and over several
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-002")]
    [Requirement("RH5103-003")]
    public async Task BlocksAndLocalFunctionsAreTopLevelStatementsAsPredecessorAndAsReportedStatement(string endOfLine)
    {
        const string source = """
                              using System;

                              Console.WriteLine("a"); {|RH5103:{ }|} {|RH5103:Console.WriteLine("b");|}
                              void F() { } {|RH5103:void G() { }|} {|RH5103:F();|}
                              {
                                  G();
                              } {|RH5103:void H()
                              {
                              }|} {|RH5103:H();|}
                              """;
        const string fixedSource = """
                                   using System;

                                   Console.WriteLine("a");
                                   { }
                                   Console.WriteLine("b");
                                   void F() { }
                                   void G() { }
                                   F();
                                   {
                                       G();
                                   }
                                   void H()
                                   {
                                   }
                                   H();
                                   """;

        await VerifyTopLevelCodeFixes(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the statements of a block among the top-level statements and of a type behind them are compared and moved within
    /// their own list, next to a top-level statement that moves to the first column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-003")]
    public async Task StatementsInsideTopLevelStatementsAndTypesKeepTheColumnOfTheirOwnList(string endOfLine)
    {
        const string source = """
                              C.M(); {|RH5103:C.M();|}
                              {
                                  C.M(); {|RH5103:C.M();|}
                              }

                              class C
                              {
                                  internal static void M()
                                  {
                                  }

                                  void N()
                                  {
                                      M(); {|RH5103:M();|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   C.M();
                                   C.M();
                                   {
                                       C.M();
                                       C.M();
                                   }

                                   class C
                                   {
                                       internal static void M()
                                       {
                                       }

                                       void N()
                                       {
                                           M();
                                           M();
                                       }
                                   }
                                   """;

        await VerifyTopLevelCodeFixes(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the first top-level statement is not reported behind an attribute list of the assembly, that a statement on a line of
    /// its own is not, and that a type on the line of the last top-level statement, which is no statement, is not either
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    public async Task CodeInFrontOfTheFirstTopLevelStatementAndATypeBehindTheLastOneAreNotReported(string endOfLine)
    {
        const string source = """
                              [assembly: System.CLSCompliant(false)] System.Console.WriteLine("a");
                              System.Console.WriteLine("{0}",
                                                       1);
                              System.Console.WriteLine("b"); class C { }
                              """;

        await VerifyTopLevelDiagnostics(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the statement on the last line of its predecessor in a lambda's block is reported without a fix when the block opens on
    /// the line on which the predecessor starts, also when the lambda belongs to a top-level statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-005")]
    public async Task NoFixInALambdaBlockOfATopLevelStatementWhoseBraceIsOnTheLineOnWhichThePredecessorStarts(string endOfLine)
    {
        const string source = """
                              using System;

                              Action f = () => { Console.WriteLine("{0}",
                                                                   1); {|RH5103:Console.WriteLine("d");|} };
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the diagnostics marked in top-level statements, which are compiled as a console application
    /// </summary>
    /// <param name="source">Top-level statements with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTopLevelDiagnostics(string source)
    {
        await Verify(source, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the diagnostics marked in top-level statements, that one Fix All application corrects them, and that the single fixes,
    /// applied to the raw text one after another in document order, return exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">Top-level statements with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTopLevelCodeFixes(string source, string fixedSource, string endOfLine)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     static test =>
                            {
                                test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                test.NumberOfFixAllIterations = 1;
                            });

        var currentSource = RemoveMarkup(sourceWithEndOfLine);
        var diagnosticCount = source.Split("{|RH5103:").Length - 1;

        for (var fixIndex = 0; fixIndex < diagnosticCount; fixIndex++)
        {
            currentSource = await ApplyCodeFixAsync(currentSource).ConfigureAwait(false);
        }

        Assert.AreEqual(fixedSourceWithEndOfLine, currentSource);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System;

                                Console.WriteLine("a"); {|#0:Console.WriteLine("{0}",
                                                  1);|} {|#1:Console.WriteLine("b");|}
                                """;
        const string fixedData = """
                                 using System;

                                 Console.WriteLine("a");
                                 Console.WriteLine("{0}",
                                                   1);
                                 Console.WriteLine("b");
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config =>
                                         {
                                             config.TestState.OutputKind = OutputKind.ConsoleApplication;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}