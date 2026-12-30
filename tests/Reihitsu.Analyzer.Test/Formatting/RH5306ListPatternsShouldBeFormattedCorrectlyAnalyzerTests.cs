using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer, RH5306ListPatternsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a multiline list pattern with multiple inner patterns on one line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-003")]
    [Requirement("RH5306-004")]
    public async Task VerifyDiagnosticAndCodeFixForMultilineListPatternWithMultipleInnerPatternsOnOneLine()
    {
        const string testData = """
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a multiline list pattern with misaligned brackets is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-003")]
    [Requirement("RH5306-004")]
    public async Task VerifyDiagnosticAndCodeFixForMultilineListPatternWithMisalignedBrackets()
    {
        const string testData = """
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line list pattern remains valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    public async Task VerifyNoDiagnosticForSingleLineListPattern()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static bool Method(int[] values)
                                    {
                                        return values is [1, .. var rest];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a correctly formatted multiline list pattern remains valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    public async Task VerifyNoDiagnosticForCorrectlyFormattedMultilineListPattern()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment in front of an inner pattern on its line does not keep the list pattern from being reported,
    /// as a <c>/* */</c> comment there does not, and that no fix is offered, because the fix would split the line of the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-FIX-017")]
    public async Task ListPatternWithADelimitedDocumentationCommentInFrontOfAPatternIsReported()
    {
        const string testCode = """
                                internal class Example
                                {
                                    private static bool Method(int[] values)
                                    {
                                        return values is {|RH5306:[/** doc */ 1,
                                            2]|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that a list pattern with a <c>/** */</c> comment behind the token in front of it is reported, whether or not
    /// documentation comments are parsed, and that no fix is offered, because another rule forbids the comment there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-002")]
    [Requirement("SHARED-FIX-019")]
    public async Task ListPatternBelowADocumentationCommentBehindTheTokenInFrontIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        return v is /** note */
                                                {|RH5306:[1,
                                                 2]|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that a wrapped list pattern whose closing bracket is not in the column of its opening bracket is
    /// reported on the whole list pattern, while a list pattern on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-003")]
    public async Task VerifyWrappedBracketsOutOfColumnAreReportedOnListPattern()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is [1, 2];
                                        var b = v is {|RH5306:[
                                                         1
                                               ]|};

                                        return a;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a wrapped list pattern with an inner pattern on the line of a bracket or of an earlier inner
    /// pattern is reported on the whole list pattern, also when a comment trails the token in front of it, while one
    /// inner pattern per line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-003")]
    public async Task VerifyWrappedInnerPatternsThatShareALineAreReported()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is {|RH5306:[1,
                                                      2]|};
                                        var b = v is {|RH5306:[
                                                         1, .. var rest
                                                     ]|};
                                        var c = v is // note
                                                {|RH5306:[1,
                                                 2]|};
                                        var d = v is [
                                                         1,
                                                         2
                                                     ];

                                        return a;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix puts every inner pattern on its own line one level deeper than the opening bracket and the
    /// closing bracket in the column of the opening bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-004")]
    public async Task VerifyFixLaysOutListPattern()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is {|RH5306:[1, .. var rest
                                                     ]|};

                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int[] v)
                                     {
                                         var a = v is [
                                                          1,
                                                          .. var rest
                                                      ];

                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix puts every inner pattern on its own line one level deeper than the opening bracket and the
    /// closing bracket in the column of the opening bracket, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-004")]
    public async Task VerifyFixLaysOutListPatternWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is {|RH5306:[1, .. var rest
                                                     ]|};

                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int[] v)
                                     {
                                         var a = v is [
                                                          1,
                                                          .. var rest
                                                      ];

                                         return a;
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that a list pattern behind a comment on the line of the <c>is</c> in front of it is reported, and that no fix is
    /// offered, because another rule forbids the comment there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-019")]
    public async Task VerifyNoFixIsOfferedForAListPatternBehindTrailingCommentOfPrecedingToken(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var c = v is // note
                                                {|RH5306:[1,
                                                 2]|};

                                        return c;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a line comment behind an inner pattern on the line of the opening bracket does not keep the list pattern from being
    /// reported, and that no fix is offered, because the fix would split the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyCommentInsideListPatternDoesNotKeepItFromBeingReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is {|RH5306:[1, // note
                                                      2]|};

                                        return a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a wrapped list pattern whose inner pattern spans several lines is reported, and that the fix moves that inner
    /// pattern as one piece
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task VerifyMultiLineInnerPatternDoesNotKeepListPatternFromBeingReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[][] v)
                                    {
                                        var a = v is {|RH5306:[{ Length: 1,
                                                        Rank: 1 }, { Length: 2 },
                                                      { Length: 3 }]|};

                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int[][] v)
                                     {
                                         var a = v is [
                                                          { Length: 1,
                                                            Rank: 1 },
                                                          { Length: 2 },
                                                          { Length: 3 }
                                                      ];

                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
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
                                  private static bool Method(int[] values1, int[] values2)
                                  {
                                      return values1 is [
                                      1,
                                          2
                                      ] && values2 is [
                                          3,
                                      4
                                      ];
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a list pattern whose closing bracket stands behind a comment that starts the bracket's line outside the column of the
    /// opening bracket is reported, and that the fix moves the comment with the bracket
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyClosingBracketBehindMisplacedLeadingCommentIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        return v is {|RH5306:[
                                                        1
                                            /* e */ ]|};
                                    }
                                }
                                """;
        const string fixedData = """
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

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the list pattern from the column its opening bracket keeps, while the misspaced
    /// declaration in front of it stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixLeavesTheCodeInFrontOfTheListPatternAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var  a=v is {|RH5306:[1, .. var rest
                                                    ]|};

                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     bool M(int[] v)
                                     {
                                         var  a=v is [
                                                         1,
                                                         .. var rest
                                                     ];

                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5306-004 example: every inner pattern starts its own line and keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfAnInnerPattern(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is {|RH5306:[>  1, .. var  rest
                                                     ]|};

                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     bool M(int[] v)
                                     {
                                         var a = v is [
                                                          >  1,
                                                          .. var  rest
                                                      ];

                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's code-fix result: the fix formats the list pattern with its designation, so the designation joins
    /// the pattern's closing bracket, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">The line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-067")]
    public async Task VerifyFixJoinsTheDesignationOfTheListPattern(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int[] a)
                                    {
                                        if (a is {|RH5306:[1,
                                            2]
                                            l|})
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int[] a)
                                     {
                                         if (a is [
                                                      1,
                                                      2
                                                  ] l)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the examples of RH5306-001 and RH5306-002: a list pattern out of place with a comment of any kind inside, in front of its
    /// opening bracket on a line of its own, or behind its closing bracket is reported, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5306-001")]
    [Requirement("RH5306-002")]
    public async Task SpecExampleListPatternWithACommentIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int[] v)
                                    {
                                        var a = v is {|RH5306:[
                                            /// first
                                            1,
                                            2
                                        ]|};
                                        var b = v is {|RH5306:[
                                            1, /** one */
                                            2
                                        ]|};
                                        var c = v is
                                                /** own line */
                                                {|RH5306:[1,
                                                 2]|};
                                        var d = v is {|RH5306:[1,
                                                 2]|} /** behind */;
                                        var e = v is {|RH5306:[
                                            // first
                                            1,
                                            2
                                        ]|};

                                        return a;
                                    }
                                }
                                """;

        await VerifyInEveryDocumentationMode(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    private static bool Method(int[] values1, int[] values2)
                                    {
                                        return values1 is {|#0:[
                                        1,
                                            2
                                        ]|} && values2 is {|#1:[
                                            3,
                                        4
                                        ]|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     private static bool Method(int[] values1, int[] values2)
                                     {
                                         return values1 is [
                                                               1,
                                                               2
                                                           ] && values2 is [
                                                                               3,
                                                                               4
                                                                           ];
                                     }
                                 }
                                 """;

        // The two list patterns stand side by side on the lines of one expression, so the fix of the first one moves the second, whose
        // own fix then lays it out from the column its opening bracket has reached, in the same application
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}