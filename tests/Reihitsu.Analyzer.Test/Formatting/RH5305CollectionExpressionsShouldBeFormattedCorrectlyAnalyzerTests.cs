using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5305CollectionExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a multiline collection expression with multiple elements on one line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-003")]
    [Requirement("RH5305-004")]
    public async Task VerifyDiagnosticAndCodeFixForMultilineCollectionExpressionWithMultipleElementsOnOneLine()
    {
        const string testData = """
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a multiline collection expression with misaligned brackets is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-003")]
    [Requirement("RH5305-004")]
    public async Task VerifyDiagnosticForMultilineCollectionExpressionWithMisalignedBrackets()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        int[] values = {|#0:[
                                            1,
                                            2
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
                                                            2
                                                        ];
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line collection expression remains valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    public async Task VerifyNoDiagnosticForSingleLineCollectionExpression()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        int[] values = [1, 2, 3];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a correctly formatted multiline collection expression remains valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-002")]
    public async Task VerifyNoDiagnosticForCorrectlyFormattedMultilineCollectionExpression()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        int[] values = [
                                                           1,
                                                           2
                                                       ];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that list patterns are not analyzed by this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForListPattern()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static bool Method(int[] values)
                                    {
                                        return values is [1, 2, 3];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that list patterns with slice variants are not analyzed by this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForListPatternWithSliceVariant()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static bool Method(int[] values)
                                    {
                                        return values is [1,
                                                         .. var rest];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that nested list patterns are not analyzed by this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForNestedListPattern()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static bool Method(int[][] values)
                                    {
                                        return values is [[1,
                                                         2], [3, 4]];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a wrapped collection expression whose closing bracket is not in the column of its opening bracket
    /// is reported on the whole collection expression, while a collection expression on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-003")]
    public async Task VerifyWrappedBracketsOutOfColumnAreReportedOnCollectionExpression()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] a = [1, 2];
                                        int[] b = {|RH5305:[
                                                      1
                                            ]|};
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a wrapped collection expression whose closing bracket is one column to the right of its opening
    /// bracket is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    public async Task VerifyWrappedClosingBracketOneColumnRightIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] a = {|RH5305:[
                                                      1
                                                   ]|};
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a wrapped collection expression with an element on the line of a bracket or of an earlier element
    /// is reported on the whole collection expression, while one element per line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-003")]
    public async Task VerifyWrappedElementsThatShareALineAreReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[] v)
                                    {
                                        int[] a = {|RH5305:[1,
                                                   2]|};
                                        int[] b = {|RH5305:[
                                                      .. v,
                                                      3 ]|};
                                        int[] c = [
                                                      1,
                                                      2
                                                  ];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix joins a spread element's <c>..</c> and its expression, as the formatter joins them, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-SPACE-044")]
    public async Task VerifyFixJoinsTheOperatorOfASpreadElementAndItsExpression(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        int[] g = {|RH5305:[1, ..
                                            xs]|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         int[] g = [
                                                       1,
                                                       .. xs
                                                   ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for a collection expression whose spread element holds a comment behind its
    /// <c>..</c>, because the formatter refuses the shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyNoFixIsOfferedForACommentBehindTheOperatorOfASpreadElement()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        int[] g = {|RH5305:[1, .. /* c */ xs,
                                                   2]|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that the fix puts every element on its own line one level deeper than the opening bracket and the closing
    /// bracket in the column of the opening bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    public async Task VerifyFixLaysOutCollectionExpression()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] a = {|RH5305:[1,
                                                   2]|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int[] a = [
                                                       1,
                                                       2
                                                   ];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix puts every element on its own line one level deeper than the opening bracket and the closing
    /// bracket in the column of the opening bracket, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    public async Task VerifyFixLaysOutCollectionExpressionWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] a = {|RH5305:[1,
                                                   2]|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int[] a = [
                                                       1,
                                                       2
                                                   ];
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class Example
                              {
                                  private static void Method()
                                  {
                                      int[][] values = [
                                      [
                                          1,
                                              2
                                      ],
                                          [
                                      3,
                                          4
                                      ]
                                          ];
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a collection expression whose closing bracket stands behind a comment that starts the bracket's line outside the
    /// column of the opening bracket is reported, and that the fix moves the comment with the bracket
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-001")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyClosingBracketBehindMisplacedLeadingCommentIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] b = {|RH5305:[
                                                      1
                                        /* end */ ]|};
                                    }
                                }
                                """;
        const string fixedData = """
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

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the collection expression from the column its opening bracket keeps, while the
    /// misspaced declaration in front of it stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixLeavesTheCodeInFrontOfTheCollectionExpressionAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int[]  a={|RH5305:[1,
                                                   2]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int[]  a=[
                                                      1,
                                                      2
                                                  ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a reported collection expression that is an element of a reported collection expression is laid
    /// out with the outer one, and that Fix All corrects both in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllCorrectsAReportedCollectionExpressionInsideAReportedCollectionExpressionInOneApplication()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int[][] a = {|RH5305:[{|RH5305:[1,
                                            2]|},
                                            [3]]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int[][] a = [
                                                         [
                                                             1,
                                                             2
                                                         ],
                                                         [3]
                                                     ];
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, static config => config.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that the fix of a wrapped collection expression that starts with a <c>with (…)</c> element places the element on
    /// the first line after the opening bracket and keeps the element's code, the space between <c>with</c> and its argument
    /// list included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixKeepsTheCodeOfAWithElement()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        List<string> x = {|#0:[with (4),
                                            "a"]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         List<string> x = [
                                                              with (4),
                                                              "a"
                                                          ];
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the with element example of RH5305-002: a with element counts as an element, so a wrapped collection
    /// expression whose with element shares a line with another element is reported, and the exploded and the single-
    /// line forms are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-002")]
    public async Task WithElementCountsAsAnElement()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        HashSet<string> a = {|RH5305:[with(StringComparer.Ordinal), "a",
                                                              "b"]|};
                                        HashSet<string> b = [
                                                                with(StringComparer.Ordinal),
                                                                "a",
                                                                "b"
                                                            ];
                                        HashSet<string> c = [with(StringComparer.Ordinal), "a", "b"];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix of a collection expression whose <c>with(…)</c> element's argument list stands on the line below
    /// <c>with</c> joins the argument list onto <c>with</c> and puts every element on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-039")]
    public async Task VerifyFixJoinsWithElementArgumentListBelowWith(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        List<int> a = {|RH5305:[with
                                        (4), 1, 2]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         List<int> a = [
                                                           with(4),
                                                           1,
                                                           2
                                                       ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that fixing two collection expressions in one document, each with a <c>with(…)</c> element whose argument list
    /// stands on the line below <c>with</c>, joins both argument lists
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-039")]
    public async Task VerifyFixJoinsWithElementArgumentListsOfTwoCollectionExpressions(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        List<int> a = {|RH5305:[with
                                        (4), 1, 2]|};
                                        HashSet<int> b = {|RH5305:[with
                                        (8), 3, 4]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         List<int> a = [
                                                           with(4),
                                                           1,
                                                           2
                                                       ];
                                         HashSet<int> b = [
                                                              with(8),
                                                              3,
                                                              4
                                                          ];
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of a collection expression whose first element is preceded by a comment leaves no blank line
    /// between the opening bracket and the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    public async Task VerifyFixLeavesNoBlankLineAboveTheFirstCommentOfTheCollectionExpression()
    {
        const string testCode = """
                                class C
                                {
                                    int[] _a = {|RH5305:[
                                        // first
                                        1, 2]|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int[] _a = [
                                                    // first
                                                    1,
                                                    2
                                                ];
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the change example: the fix lays out a collection expression one element per line, and a lambda element whose
    /// body stood on the next line gets the body behind its arrow
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsTheBodyOfALambdaElementBehindItsArrow(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int>[] f = [() =>
                                            1, () => 2];
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          Func<int>[] f = [
                                                              () => 1,
                                                              () => 2
                                                          ];
                                      }
                                  }
                                  """;

        var actual = await ApplyCodeFixAsync(ConvertEndOfLine(testData, endOfLine));

        Assert.AreEqual(ConvertEndOfLine(resultData, endOfLine), actual);
    }

    /// <summary>
    /// Verifies that no fix is offered for a collection expression behind a comment behind a property initializer's <c>=</c>, although
    /// the collection expression the fix would format holds neither the <c>=</c> nor the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-019")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACollectionExpressionBehindACommentedPropertyInitializerEquals(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int[] L { get; } =
                                        // a
                                        {|RH5305:[1,
                                        2]|};
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a collection expression that holds a region directive is reported, and that no code fix is offered, because
    /// the formatter refuses a region directive inside a member, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-023")]
    public async Task VerifyNoFixIsOfferedForACollectionExpressionThatHoldsARegion()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a = {|RH5305:[
                                          #region R
                                          1,
                                          #endregion
                                          2
                                          ]|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies that the fix lays out a collection expression whose only line break stands between the type and the
    /// designation of an <c>out</c> argument one element per line, with the type and the designation joined inside the element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5305-004")]
    public async Task VerifyFixLaysOutACollectionExpressionWrappedOnlyBetweenTheTypeAndTheDesignationOfAnOutArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        int[] a = {|RH5305:[Ov(out int
                                            z), 2]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int Ov(out int v)
                                     {
                                         v = 1;

                                         return v;
                                     }

                                     void M()
                                     {
                                         int[] a = [
                                                       Ov(out int z),
                                                       2
                                                   ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All lays out two collection expressions of one document, each wrapped only between the type and the
    /// designation of an <c>out</c> argument, one element per line in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5305-004")]
    public async Task VerifyFixAllLaysOutCollectionExpressionsWrappedOnlyBetweenTheTypeAndTheDesignationOfAnOutArgument()
    {
        const string testData = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        int[] a = {|RH5305:[Ov(out int
                                            z), 2]|};
                                        int[] b = {|RH5305:[3, Ov(out var
                                            y), 4]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int Ov(out int v)
                                     {
                                         v = 1;

                                         return v;
                                     }

                                     void M()
                                     {
                                         int[] a = [
                                                       Ov(out int z),
                                                       2
                                                   ];
                                         int[] b = [
                                                       3,
                                                       Ov(out var y),
                                                       4
                                                   ];
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, static config => config.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that the fix, which formats the collection expression, leaves the argument list of an element on one line when
    /// the list's only line break split a member access inside the first argument
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-061")]
    public async Task VerifyFixLeavesTheArgumentListOfAnElementOnOneLineWhenAnArgumentSplitAMemberAccess(string endOfLine)
    {
        const string testCode = """
                                class E
                                {
                                    public int B;
                                }

                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a;
                                    }

                                    void N(E e, int y)
                                    {
                                        int[] a = {|RH5305:[M(e.
                                            B, y),
                                            1]|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class E
                                 {
                                     public int B;
                                 }

                                 class C
                                 {
                                     int M(int a, int b)
                                     {
                                         return a;
                                     }

                                     void N(E e, int y)
                                     {
                                         int[] a = [
                                                       M(e.B, y),
                                                       1
                                                   ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5305-004 example: every element starts its own line and keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfAnElement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int[] a = {|RH5305:[1+2,
                                                   2]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int[] a = [
                                                       1+2,
                                                       2
                                                   ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5305-004 example: a line break formatting would join inside an element is joined, and the rest of that
    /// element and the other element keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAnElementAndKeepsTheRestOfItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(string s)
                                    {
                                        int[] a = {|RH5305:[s
                                            .Length, 1+2]|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(string s)
                                     {
                                         int[] a = [
                                                       s.Length,
                                                       1+2
                                                   ];
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example for RH5305: the element 2 moves thirteen columns to the right, and the comment above
    /// it moves with it; the blank line in front of the comment, between the comma and the element, is the formatter's
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-037")]
    public async Task FixMovesACommentAboveAnElementWithTheElement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int[] M() => {|RH5305:[1,
                                            // c
                                        2]|};
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int[] M() => [
                                                      1,

                                                          // c
                                                      2
                                                  ];
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an element is laid out as formatting lays it out where the target's line starts in column 0 and the
    /// lines of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              class C {
                              string[] _x = {|RH5305:[ "abcdef", """
                              →→a
                              →→  b
                              →→""" ]|}; }
                              """";
        const string fixedSource = """"
                                   class C {
                                   string[] _x = [
                                                     "abcdef",
                                                     """
                                                     a
                                                       b
                                                     """
                                                 ]; }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which keeps the code of the lambda and moves it as one piece, leaves the lines of the inactive
    /// directives in its body as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfAnElementNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int>[] a = {|RH5305:[x =>
                                                              {
                                                                  int y = x;


                                {{KeptDirectiveLines.InsideAString}}


                                                                  return y;
                                                              }, null]|};
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     using System;

                                     class C
                                     {
                                         void M()
                                         {
                                             Func<int, int>[] a = [
                                                                      x =>
                                                                      {
                                                                          int y = x;


                                     {{KeptDirectiveLines.InsideAString}}


                                                                          return y;
                                                                      },
                                                                      null
                                                                  ];
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        int[][] values = {|#0:[
                                        {|#1:[
                                            1,
                                                2
                                        ]|},
                                            {|#2:[
                                        3,
                                            4
                                        ]|}
                                            ]|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         int[][] values = [
                                                              [
                                                                  1,
                                                                  2
                                                              ],
                                                              [
                                                                  3,
                                                                  4
                                                              ]
                                                          ];
                                     }
                                 }
                                 """;

        // The fix of the outer collection expression moves each inner one as one piece. Both inner ones stay reported after it, the
        // first for the column of its second element and the second for its closing bracket and its elements, and each is laid out
        // by its own fix in the same application
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}