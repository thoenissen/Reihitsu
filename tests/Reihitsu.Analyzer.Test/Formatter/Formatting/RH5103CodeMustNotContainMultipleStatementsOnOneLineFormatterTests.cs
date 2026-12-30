using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineFormatterTests : FormatterTestsBase<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter splits multiple statements onto separate lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 void Method()
                                 {
                                     int first = 1; {|#0:int second = 2;|}
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     void Method()
                                     {
                                         int first = 1;
                                         int second = 2;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter clears the diagnostic of a statement on the last line of a predecessor that spans several lines, in a
    /// block and in a switch section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("FMT-BREAK-006")]
    public async Task FormatterSplitsAStatementOffThePredecessorsLastLine()
    {
        const string input = """
                             class C
                             {
                                 void N(int x)
                                 {
                                     M(1,
                                       2); {|#0:M(3, 4);|}
                                     M(5, 6);

                                     switch (x)
                                     {
                                         case 1:
                                             M(7,
                                               8); {|#1:break;|}
                                     }
                                 }

                                 void M(int a, int b)
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         M(1,
                                           2);
                                         M(3, 4);
                                         M(5, 6);

                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     M(7,
                                                       8);
                                                 }
                                                 break;
                                         }
                                     }

                                     void M(int a, int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the formatter clears the diagnostics of top-level statements, also behind one that spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("FMT-BREAK-006")]
    public async Task FormatterSplitsTopLevelStatements()
    {
        const string input = """
                             using System;

                             Console.WriteLine("a"); {|#0:Console.WriteLine("b");|}
                             Console.WriteLine("{0}",
                                               1); {|#1:Console.WriteLine("c");|}
                             """;
        const string fixedData = """
                                 using System;

                                 Console.WriteLine("a");
                                 Console.WriteLine("b");
                                 Console.WriteLine("{0}",
                                                   1);
                                 Console.WriteLine("c");
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              static test => test.TestState.OutputKind = OutputKind.ConsoleApplication,
                              Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a statement behind an empty statement is reported and that the formatter starts a new line for it, which clears the
    /// diagnostic, behind a predecessor on one line and behind one that spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("FMT-BREAK-006")]
    public async Task FormatterSplitsAStatementBehindAnEmptyStatementThatIsReported()
    {
        const string source = """
                              class C
                              {
                                  void N()
                                  {
                                      M(1, 2);; {|RH5103:M(3, 4);|}
                                      M(5,
                                        6);; {|RH5103:M(7, 8);|}
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N()
                                       {
                                           M(1, 2);;
                                           M(3, 4);
                                           M(5,
                                             6);;
                                           M(7, 8);
                                       }

                                       void M(int a, int b)
                                       {
                                       }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    #endregion // Tests
}