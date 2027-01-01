using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineFormatterTests : FormatterTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter gives every reported statement a line of its own, inside braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int c, int[] xs)
                                 {
                                     while (a) {|RH5120:if (c > 0) { c--; }|}
                                     do {|RH5120:c--;|} while (a);
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                         {
                                             if (c > 0)
                                             {
                                                 c--;
                                             }
                                         }

                                         do
                                         {
                                             c--;
                                         }
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}