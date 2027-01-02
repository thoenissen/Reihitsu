using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider"/> in a project whose
/// <c>reihitsu.json</c> sets a maximum line length that a line of the fixed method exceeds: the fix knows no maximum line length
/// </summary>
[TestClass]
public class RH3202ExpressionStyleMethodsShouldNotBeUsedMaximumLineLengthTests : BatchCodeFixTestsBase<RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer, RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the SHARED-FIX-014 example: the fix leaves a call on one line that is longer than the maximum line length of the
    /// project's <c>reihitsu.json</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-014")]
    public async Task VerifyFixLeavesALineOverTheConfiguredMaximumLineLengthOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(dynamic registry, dynamic module) {|RH3202:=> registry.Register(module.Name, module.Owner, module.Kind, module.Orders)|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(dynamic registry, dynamic module)
                                     {
                                         return registry.Register(module.Name, module.Owner, module.Kind, module.Orders);
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", """{ "formatting": { "maximumLineLength": 80 } }""")));
    }

    /// <summary>
    /// Verifies that the fix joins the orderings of an <c>orderby</c> clause, also of one that formatting wraps because of its length:
    /// the fix knows no maximum line length
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-014")]
    [Requirement("FMT-BREAK-075")]
    public async Task VerifyFixJoinsTheOrderingsOfAClauseWhateverItsLength(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    object GetOrdered(List<string> names, List<string> others) {|RH3202:=> from name in names
                                                                                                  orderby name.Length,
                                                                                                          others.Count(x => x + x == name),
                                                                                                          name.Trim()
                                                                                                  select name|};

                                    object GetSorted(List<string> names) {|RH3202:=> from name in names
                                                                            orderby name.Length,
                                                                                    name.Trim()
                                                                            select name|};
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     object GetOrdered(List<string> names, List<string> others)
                                     {
                                         return from name in names
                                                orderby name.Length, others.Count(x => x + x == name), name.Trim()
                                                select name;
                                     }

                                     object GetSorted(List<string> names)
                                     {
                                         return from name in names
                                                orderby name.Length, name.Trim()
                                                select name;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", """{ "formatting": { "maximumLineLength": 80 } }""")));
    }

    /// <summary>
    /// Verifies the change doc's example: the fix joins a <c>for</c> header that formatting broke because of its length, and gives every
    /// part of a header that cannot stand on one line a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-014")]
    [Requirement("FMT-BREAK-099")]
    public async Task VerifyFixLaysOutForHeadersWithoutAMaximumLineLength(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(dynamic text, Func<Func<int>, int> create) {|RH3202:=> Run(() =>
                                                                                             {
                                                                                                 for (var line = text.GetLine(text.Start, 0);
                                                                                                      line.IsActive;
                                                                                                      line = text.GetLine(line, 1))
                                                                                                 {
                                                                                                 }

                                                                                                 for (var index = create(() => { return 1; }); index < 9; index++)
                                                                                                 {
                                                                                                 }
                                                                                             })|};

                                    void Run(Action action)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(dynamic text, Func<Func<int>, int> create)
                                     {
                                         Run(() =>
                                             {
                                                 for (var line = text.GetLine(text.Start, 0); line.IsActive; line = text.GetLine(line, 1))
                                                 {
                                                 }

                                                 for (var index = create(() =>
                                                                         {
                                                                             return 1;
                                                                         });
                                                      index < 9;
                                                      index++)
                                                 {
                                                 }
                                             });
                                     }

                                     void Run(Action action)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", """{ "formatting": { "maximumLineLength": 80 } }""")));
    }

    /// <summary>
    /// Verifies that the fix joins a tuple and leaves the argument list around it on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-063")]
    public async Task VerifyFixJoinsATuple(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int Sum(int first, int second, int third)
                                    {
                                        return first;
                                    }

                                    int Get((int, int) pair) {|RH3202:=> Sum(1, 2, (pair.Item1,
                                                                           pair.Item2).Item1)|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int Sum(int first, int second, int third)
                                     {
                                         return first;
                                     }

                                     int Get((int, int) pair)
                                     {
                                         return Sum(1, 2, (pair.Item1, pair.Item2).Item1);
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int M(dynamic registry, dynamic module) {|#0:=> registry.Register(module.Name, module.Owner, module.Kind, module.Orders)|};

                                    int N(dynamic registry, dynamic module) {|#1:=> registry.Remove(module.Name, module.Owner, module.Kind, module.Orders)|};
                                }
                                """;
        const string resultData = """
                                  class C
                                  {
                                      int M(dynamic registry, dynamic module)
                                      {
                                          return registry.Register(module.Name, module.Owner, module.Kind, module.Orders);
                                      }

                                      int N(dynamic registry, dynamic module)
                                      {
                                          return registry.Remove(module.Name, module.Owner, module.Kind, module.Orders);
                                      }
                                  }
                                  """;

        // Verifies that Fix All leaves both calls, each longer than the configured maximum line length, on one line
        return new FixAllScenario(testData.Replace("\r\n", "\n"),
                                  resultData.Replace("\r\n", "\n"),
                                  Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config =>
                                         {
                                             config.NumberOfFixAllIterations = 1;
                                             config.TestState.AdditionalFiles.Add(("reihitsu.json", """{ "formatting": { "maximumLineLength": 80 } }"""));
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}