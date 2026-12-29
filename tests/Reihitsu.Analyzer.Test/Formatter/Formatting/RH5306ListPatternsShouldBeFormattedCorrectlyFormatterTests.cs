using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5306ListPatternsShouldBeFormattedCorrectlyFormatterTests : FormatterTestsBase<RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter separates multiline list-pattern entries onto individual lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesMultipleEntriesOnSameLineInMultilineListPattern()
    {
        const string input = """
                             internal class Example
                             {
                                 private static bool Method(int[] values)
                                 {
                                     return values is {|#0:[
                                         1, 2,
                                         3
                                               ]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static bool Method(int[] values)
                                     {
                                         return values is [
                                                              1,
                                                              2,
                                                              3
                                                          ];
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter aligns multiline list-pattern brackets
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesMisalignedBracketsInMultilineListPattern()
    {
        const string input = """
                             internal class Example
                             {
                                 private static bool Method(int[] values)
                                 {
                                     return values is {|#0:[
                                         1,
                                         .. var rest
                                               ]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static bool Method(int[] values)
                                     {
                                         return values is [
                                                              1,
                                                              .. var rest
                                                          ];
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a list pattern whose closing bracket stands behind a comment that starts its line in the column of the opening bracket is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyClosingBracketBehindLeadingCommentInBracketColumnIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        return v is [
                                                        1
                                                    /* e */ ];
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter clears the diagnostic of a wrapped list pattern whose elements stand in other columns, whose commas stand on a
    /// later line than their elements, or whose closing bracket stands behind a comment in another column, and that its output is stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterFixesElementsCommasAndCommentsOutOfPlace()
    {
        const string input = """
                             class C
                             {
                                 void M(int[] v)
                                 {
                                     var a = v is {|RH5306:[
                                                    1,
                                                         2
                                                    ]|};
                                     var b = v is {|RH5306:[
                                                      1
                                                      , 2
                                                  ]|};
                                     var c = v is {|RH5306:[
                                                      1,
                                                      2
                                                      ,
                                                  ]|};
                                     var d = v is {|RH5306:[
                                                      // one
                                                      1, 2
                                                    /* end */ ]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int[] v)
                                     {
                                         var a = v is [
                                                          1,
                                                          2
                                                      ];
                                         var b = v is [
                                                          1,
                                                          2
                                                      ];
                                         var c = v is [
                                                          1,
                                                          2,
                                                      ];
                                         var d = v is [
                                                          // one
                                                          1,
                                                          2
                                                      /* end */ ];
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}