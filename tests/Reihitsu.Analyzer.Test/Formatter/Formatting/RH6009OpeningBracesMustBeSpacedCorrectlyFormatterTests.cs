using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6009OpeningBracesMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Property{|#0:{|} get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Property { get; set; }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the opening brace of an array initializer in an interpolation hole is reported, and that the
    /// formatter writes a space in front of it and clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    public async Task VerifyFormatterFixesArrayInitializerBraceInAHole()
    {
        const string testData = """
                                class C
                                {
                                    string s = $"{new int[]{|#0:{|} 1 }.Length}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = $"{new int[] { 1 }.Length}";
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the opening brace of a property pattern glued to a comment behind an opening bracket is reported, and that the
    /// formatter writes a space in front of it and clears the diagnostic
    /// </summary>
    /// <param name="before">The text in front of the comment</param>
    /// <param name="after">The text behind the property pattern</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("RH6009-001")]
    [DataRow("(", ")", DisplayName = "Behind the parenthesis of a pattern")]
    [DataRow("[", ", ..]", DisplayName = "Behind the bracket of a list pattern")]
    public async Task VerifyFormatterSeparatesThePropertyPatternBraceFromACommentBehindABracket(string before, string after)
    {
        var testData = $$"""
                         class C
                         {
                             bool M(object[] o)
                             {
                                 return o is {{before}}/* c */{|#0:{|} }{{after}};
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              bool M(object[] o)
                              {
                                  return o is {{before}}/* c */ { }{{after}};
                              }
                          }
                          """;

        await VerifyFormatter(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests
}