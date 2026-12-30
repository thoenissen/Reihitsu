using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5305CollectionExpressionsShouldBeFormattedCorrectlyFormatterTests : FormatterTestsBase<RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter separates multiline collection expression elements onto individual lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesMultipleElementsOnSameLineInMultilineCollectionExpression()
    {
        const string input = """
                             internal class Example
                             {
                                 private static void Method()
                                 {
                                     int[] values = {|#0:[
                                         1, 2,
                                         3
                                               ]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         int[] values = [
                                                            1,
                                                            2,
                                                            3
                                                        ];
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter fixes collection expression layout in return statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesCollectionExpressionInReturnStatement()
    {
        const string input = """
                             internal class Example
                             {
                                 private static int[] Method()
                                 {
                                     return {|#0:[
                                         1, 2,
                                         3
                                               ]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static int[] Method()
                                     {
                                         return [
                                                    1,
                                                    2,
                                                    3
                                                ];
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter aligns the elements and the closing bracket of a collection expression whose opening bracket
    /// stands behind a comment that leads its line to that bracket, where the analyzer measures it, and clears the diagnostic. The line follows the opening parenthesis of a
    /// parenthesized expression, because a comment behind an assignment operator makes the input unsupported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("FMT-INDENT-025")]
    [Requirement("FMT-INDENT-030")]
    public async Task VerifyFormatterAlignsCollectionExpressionToItsBracketBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             using System.Collections.Generic;

                             internal class Example
                             {
                                 private static void Method(List<int> values)
                                 {
                                     values = (

                                         /* c */ {|#0:[
                                             1,
                                             2
                                         ]|});
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static void Method(List<int> values)
                                     {
                                         values = (

                                             /* c */ [
                                                         1,
                                                         2
                                                     ]);
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a collection expression whose closing bracket stands behind a comment that starts its line in the column of the opening bracket is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyClosingBracketBehindLeadingCommentInBracketColumnIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] b = [
                                                      1
                                                  /* end */ ];
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter lays out a collection expression whose only line break stands between the type and the
    /// designation of an <c>out</c> argument one element per line, so the analyzer no longer reports it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public async Task VerifyFormatterLaysOutCollectionExpressionWrappedOnlyBetweenTheTypeAndTheDesignationOfAnOutArgument()
    {
        const string input = """
                             internal class Example
                             {
                                 private static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 private static void Method()
                                 {
                                     int[] values = {|#0:[Ov(out int
                                         z), 2]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static int Ov(out int v)
                                     {
                                         v = 1;

                                         return v;
                                     }

                                     private static void Method()
                                     {
                                         int[] values = [
                                                            Ov(out int z),
                                                            2
                                                        ];
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter clears the diagnostic of a wrapped collection expression whose elements stand in other columns, whose commas stand on a
    /// later line than their elements, or whose closing bracket stands behind a comment in another column, and that its output is stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterFixesElementsCommasAndCommentsOutOfPlace()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int[] a = {|RH5305:[
                                                 1,
                                                      2
                                                 ]|};
                                     int[] b = {|RH5305:[
                                                   1
                                                   , 2
                                               ]|};
                                     int[] c = {|RH5305:[
                                                   1,
                                                   2
                                                   ,
                                               ]|};
                                     int[] d = {|RH5305:[
                                                   // one
                                                   1, 2
                                                 /* end */ ]|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int[] a = [
                                                       1,
                                                       2
                                                   ];
                                         int[] b = [
                                                       1,
                                                       2
                                                   ];
                                         int[] c = [
                                                       1,
                                                       2,
                                                   ];
                                         int[] d = [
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