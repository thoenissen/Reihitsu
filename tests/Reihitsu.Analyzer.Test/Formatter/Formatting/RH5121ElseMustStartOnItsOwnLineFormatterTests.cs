using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5121ElseMustStartOnItsOwnLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5121ElseMustStartOnItsOwnLineFormatterTests : FormatterTestsBase<RH5121ElseMustStartOnItsOwnLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter gives every reported <c>else</c> a line of its own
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
                                     if (a) { c++; } {|RH5121:else|} if (b)
                                     {
                                         c--;
                                     } {|RH5121:else|} {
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

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}