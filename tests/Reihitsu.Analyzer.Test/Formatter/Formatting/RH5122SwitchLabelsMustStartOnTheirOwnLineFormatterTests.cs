using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5122SwitchLabelsMustStartOnTheirOwnLineFormatterTests : FormatterTestsBase<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter gives every reported label a line of its own, behind the opening brace, a label, and
    /// a statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|}
                                                return 1; {|RH5122:case 3:|}
                                                return 3; {|RH5122:default:|}
                                                return 0;
                                        }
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
                                             case 2:
                                                 return 1;
                                             case 3:
                                                 return 3;
                                             default:
                                                 return 0;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}