using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesFormatterTests : FormatterTestsBase<RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears the diagnostics of arms that share a line, also behind a comment, which stays on the line
    /// of the arm in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    [Requirement("FMT-BREAK-060")]
    public async Task VerifyFormatterPutsEachArmOnALineOfItsOwn()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     return x switch { 1 => 10, /* two */ {|#0:2 => 20|}, {|#1:_ => 0|} };
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         return x switch
                                                {
                                                    1 => 10, /* two */
                                                    2 => 20,
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that arms on lines of their own are not reported and stay as written, also below a comment line and behind a multi-
    /// line arm
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    [Requirement("FMT-BREAK-060")]
    public async Task VerifyFormatterKeepsArmsOnLinesOfTheirOwn()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => x switch
                                                        {
                                                            2 => 3,
                                                            _ => 4
                                                        },

                                                   // two
                                                   2 => 20, // twenty
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    #endregion // Tests
}