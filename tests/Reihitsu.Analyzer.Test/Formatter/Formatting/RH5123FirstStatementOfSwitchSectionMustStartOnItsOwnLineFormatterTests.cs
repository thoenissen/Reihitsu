using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineFormatterTests : FormatterTestsBase<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter gives every reported statement a line of its own, a statement behind an empty one
    /// and a block included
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
                                        switch (x)
                                        {
                                            case 1: {|RH5123:return 1;|}
                                            case 2: ; {|RH5123:break;|}
                                            case 3: {|RH5123:y++;|} break;
                                        }

                                        switch (y)
                                        {
                                            case 1: {|RH5123:{
                                                return 2;
                                            }|}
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
                                                 return 1;
                                             case 2: ;
                                                 break;

                                             case 3:
                                                 y++;
                                                 break;
                                         }

                                         switch (y)
                                         {
                                             case 1:
                                                 {
                                                     return 2;
                                                 }
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that an empty statement behind a label is neither reported nor moved by the formatter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH5123-002")]
    public async Task VerifyFormatterKeepsAnEmptyFirstStatement()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: ;
                                                break;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    #endregion // Tests
}