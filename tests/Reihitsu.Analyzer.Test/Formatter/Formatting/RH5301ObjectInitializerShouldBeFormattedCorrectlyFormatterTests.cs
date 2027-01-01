using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyFormatterTests : FormatterTestsBase<RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter aligns object initializer braces and members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method()
                                 {
                                     var value = new Example
                                     {
                                     Name = "Test"
                                     };
                                 }

                                 internal string Name { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         Name = "Test"
                                                     };
                                     }

                                     internal string Name { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId,
                                                 5,
                                                 21,
                                                 8,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter aligns target-typed object initializer braces and members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesTargetTypedViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method()
                                 {
                                     Example value = new()
                                     {
                                     Name = "Test"
                                     };
                                 }

                                 internal string Name { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Example value = new()
                                                         {
                                                             Name = "Test"
                                                         };
                                     }

                                     internal string Name { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId,
                                                 5,
                                                 25,
                                                 8,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that comment-prefixed object initializer anchors remain analyzer-clean and formatter-stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsCommentPrefixedInitializerStable()
    {
        const string source = """
                              internal class Example
                              {
                                  internal int Value { get; set; }

                                  private static void Method()
                                  {
                                      var value = new Example
                                                  /* Keep open. */ {
                                                      /* Keep value. */ Value = 1
                                                  /* Keep close. */ };
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the formatter aligns the braces of an object creation whose <c>new</c> stands behind a comment that leads its
    /// line to <c>new</c>, where the analyzer measures it, and clears the diagnostic. The line follows the opening parenthesis of a
    /// parenthesized expression, because a comment behind an assignment operator makes the input unsupported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("FMT-INDENT-022")]
    [Requirement("FMT-INDENT-030")]
    public async Task VerifyFormatterAlignsObjectCreationToNewBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             internal class P
                             {
                                 public int X { get; set; }
                             }

                             internal class Example
                             {
                                 private static void Method()
                                 {
                                     _ = (

                                         /* c */ {|#0:new P
                                         {
                                             X = 2
                                         }|});
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class P
                                 {
                                     public int X { get; set; }
                                 }

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         _ = (

                                             /* c */ new P
                                                     {
                                                         X = 2
                                                     });
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: a member behind two comments, the first of which starts its line in the member column, is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyMemberBehindTwoLeadingCommentsInMemberColumnIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    /* a */ /* b */ P = 1,
                                                    Q = 2
                                                };
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that a closing brace behind two comments, the first of which starts its line in the column of <c>new</c>, is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-001")]
    public async Task VerifyClosingBraceBehindTwoLeadingCommentsInBraceColumnIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    P = 1
                                                /* a */ /* b */ };
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that a member behind the end of a comment that started on an earlier line in the member column, followed by a
    /// further comment, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyMemberBehindCommentTailAndFurtherCommentIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    int Q { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    /* a
                                                     */ /* b */ P = 1,
                                                    Q = 2
                                                };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member below a line of its own that holds two comments, the first of which starts the line outside the expected column is reported, and that the formatter moves the line's first comment into the expected column, so its output is clean and stable under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyMemberBelowLineOfTwoMisplacedCommentsIsFixed()
    {
        const string input = """
                             class C
                             {
                                 int P { get; set; }
                                 int Q { get; set; }

                                 void M()
                                 {
                                     var c = new C
                                             {
                                         /* a */ /* b */
                                                 {|#0:P = 1|},
                                                 Q = 2
                                             };
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }

                                     int Q { get; set; }

                                     void M()
                                     {
                                         var c = new C
                                                 {
                                                     /* a */ /* b */
                                                     P = 1,
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a member behind a further comment that starts on an earlier line behind a comment outside the expected
    /// column and ends on its line is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyMemberBehindFurtherCommentWhoseLineStartsOutsideExpectedColumnIsReported()
    {
        const string input = """
                             class C
                             {
                                 int P { get; set; }
                                 int Q { get; set; }

                                 void M()
                                 {
                                     var c = new C
                                             {
                                                 P = 1,
                                         /* a */ /* b
                                         */ {|#0:Q = 2|}
                                             };
                                 }
                             }
                             """;

        await Verify(input, Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: a further comment behind the comment that starts an earlier line is not checked, also when it
    /// ends on the member's line, so the initializer is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task VerifyFurtherCommentsBehindCommentsThatStartEarlierLinesAreNotChecked()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }

                                    int Q { get; set; }

                                    int R { get; set; }

                                    void M()
                                    {
                                        var c = new C
                                                {
                                                    /* a */ /* b */
                                                    P = 1,
                                                    /* c */ /* d
                                            */ Q = 2,
                                                    R = 3
                                                };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that assigned initializers of each kind as the formatter lays them out, with comments among them, are not reported
    /// and stay as they are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterKeepsLaidOutAssignedInitializersStable()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }

                                    int Q { get; set; }

                                    C Inner { get; set; }

                                    List<int> Items { get; } = new();

                                    Dictionary<string, int> Headers { get; } = new();

                                    Dictionary<int, C> Map { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    Items = {
                                                            },
                                                    Inner = { // why
                                                                P = 1, // one

                                                                // own
                                                                /* front */ Q = 2
                                                            },
                                                    Headers = {
                                                                  ["a"] = 1
                                                              },
                                                    /* lead */ Map = {
                                                                         [0] = {
                                                                                   P = int.Parse("1")
                                                                               }
                                                                     }
                                                };
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter lays out an assigned initializer with a misplaced brace and one with a misplaced member, so that
    /// neither is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterFixesAssignedInitializers()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    int P { get; set; }

                                    int Q { get; set; }

                                    C Inner { get; set; }

                                    Dictionary<string, int> Headers { get; } = new();

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    {|RH5301:Inner = { P = 1,
                                                              Q = 2 }|},
                                                    Headers = {
                                                                  ["a"] = 1
                                                                , {|RH5301:["b"] = 2|}
                                                              }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int P { get; set; }

                                     int Q { get; set; }

                                     C Inner { get; set; }

                                     Dictionary<string, int> Headers { get; } = new();

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     Inner = {
                                                                 P = 1,
                                                                 Q = 2
                                                             },
                                                     Headers = {
                                                                   ["a"] = 1,
                                                                   ["b"] = 2
                                                               }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}