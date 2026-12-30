using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer"/>
/// </summary>
[TestClass]
public class RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedFormatterTests : FormatterTestsBase<RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter collapses multi-line expression-bodied properties
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value
                                     => 42;|}
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value => 42;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the expression-bodied property the formatter produces from a get-only accessor list is single-lined
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterProducesSingleLinedPropertyFromGetOnlyAccessorList()
    {
        const string input = """
                             internal class Example
                             {
                                 internal int Value
                                 {
                                     get
                                     {
                                         return 42;
                                     }
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value => 42;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter joins every line break of a wrapped head the rule reports, so its output is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5401-001")]
    [Requirement("SHARED-JOIN-003")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterJoinsAWrappedHead()
    {
        const string input = """
                             unsafe class C
                             {
                                 {|RH5401:int
                                     A => 1;|}

                                 {|RH5401:(int X,
                                  int Y) B => (1, 2);|}

                                 {|RH5401:int[
                                     ] D => null;|}

                                 {|RH5401:delegate*
                                     <int, void> E => null;|}
                             }
                             """;
        const string fixedData = """
                                 unsafe class C
                                 {
                                     int A => 1;

                                     (int X, int Y) B => (1, 2);

                                     int[] D => null;

                                     delegate*<int, void> E => null;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that the formatter puts the first clause of a query behind the arrow of a reported property and every other clause on its
    /// own line, and that the rule does not report the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    public async Task VerifyFormatterGivesAQueryOneClausePerLineBehindTheArrow()
    {
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 private int[] _all;

                                 {|RH5401:IEnumerable<int> P
                                     => from x in _all where x > 0 select x;|}
                             }
                             """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     private int[] _all;

                                     IEnumerable<int> P => from x in _all
                                                           where x > 0
                                                           select x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}