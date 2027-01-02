using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer"/> and
/// <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider"/>: a brace or a member has to be the
/// first code on its line
/// </summary>
[TestClass]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeInFrontTests : BatchCodeFixTestsBase<RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer, RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a closing brace in its column behind the last line of a member is reported, in an object creation and in an
    /// assigned initializer, and that the fix puts it on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-INIT-001")]
    public async Task AClosingBraceBehindTheLastLineOfAMemberIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C
                                                {
                                                    P = int.Parse(
                                        "1")    }|};
                                        var b = new C
                                                {
                                                    {|RH5301:Inner = {
                                                                P = int.Parse(
                                        "1")                }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     P = int.Parse("1")
                                                 };
                                         var b = new C
                                                 {
                                                     Inner = {
                                                                 P = int.Parse("1")
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a member of an object creation in the member column behind the opening brace is reported on the member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-INIT-001")]
    public async Task AMemberInItsColumnBehindTheOpeningBraceIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {   {|RH5301:P = 1|},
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
                                         var a = new C
                                                 {
                                                     P = 1,
                                                     Q = 2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a member behind a comma at the start of its line is reported in every comma-first layout, also in the member
    /// column, and that the fix moves the comma behind the member in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-004")]
    [Requirement("SHARED-INIT-001")]
    public async Task MembersBehindACommaAtTheStartOfTheirLineAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    P = 1
                                                    , {|RH5301:Q = 2|}
                                                };
                                        var b = new C
                                                {
                                                      {|RH5301:P = 1|}
                                                    , {|RH5301:Q = 2|}
                                                };
                                        var c = new C
                                                {
                                                    P = 1
                                                  , {|RH5301:Q = 2|}
                                                };
                                        var d = new C
                                                {
                                                    Inner = {
                                                                P = 1
                                                              , {|RH5301:Q = 2|}
                                                            }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     P = 1,
                                                     Q = 2
                                                 };
                                         var b = new C
                                                 {
                                                     P = 1,
                                                     Q = 2
                                                 };
                                         var c = new C
                                                 {
                                                     P = 1,
                                                     Q = 2
                                                 };
                                         var d = new C
                                                 {
                                                     Inner = {
                                                                 P = 1,
                                                                 Q = 2
                                                             }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that a member in its column behind a comma is reported without a fix when a comment ends the line above the comma,
    /// because the formatter refuses that code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-002")]
    [Requirement("SHARED-FIX-010")]
    public async Task AMemberBehindACommaBelowALineCommentIsReportedWithoutFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    P = 1 // one
                                                  , {|RH5301:Q = 2|}
                                                };
                                        var b = new C
                                                {
                                                    Inner = {
                                                                P = 1 // one
                                                              , {|RH5301:Q = 2|}
                                                            }
                                                };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a member, a closing brace, and an opening brace of an object creation that stand in their columns behind the
    /// last line of other code are reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-004")]
    public async Task AMemberAndABraceInTheirColumnsBehindOtherCodeAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    C()
                                    {
                                    }

                                    C(int p)
                                    {
                                    }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    P = int.Parse(
                                        "1"),       {|RH5301:Q = 2|}
                                                };
                                        var b = {|RH5301:new C
                                                {
                                                    P = int.Parse(
                                        "1")    }|};
                                        var c = {|RH5301:new C(int.Parse(
                                        "1"))   {
                                                    P = 1
                                                }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }

                                     C()
                                     {
                                     }

                                     C(int p)
                                     {
                                     }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     P = int.Parse("1"),
                                                     Q = 2
                                                 };
                                         var b = new C
                                                 {
                                                     P = int.Parse("1")
                                                 };
                                         var c = new C(int.Parse("1"))
                                                 {
                                                     P = 1
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that a member with only the end of a comment that started behind the comma above in front of it is the first code
    /// on its line, so its column decides
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-002")]
    public async Task AMemberBehindOnlyTheEndOfACommentIsJudgedByItsColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }

                                    void M()
                                    {
                                        var a = new C
                                                {
                                                    P = 1, /* one
                                                two */  {|RH5301:Q = 2|}
                                                };
                                        var b = new C
                                                {
                                                    P = 1, /* one
                                            two */  Q = 2
                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a closing brace and a member in their columns behind the last line of a verbatim string are reported, and that
    /// the fix keeps the string
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-INIT-001")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-004")]
    public async Task AMemberAndAClosingBraceBehindTheLastLineOfAVerbatimStringAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    string S { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C
                                                {
                                                    S = @"a
                                  b"            }|};
                                        var b = new C
                                                {
                                                    S = @"a
                                  b",               {|RH5301:P = 1|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     string S { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     S = @"a
                                   b"
                                                 };
                                         var b = new C
                                                 {
                                                     S = @"a
                                   b",
                                                     P = 1
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a closing brace in the column of new behind a misplaced member is reported on the object creation, and the
    /// member is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5301-001")]
    [Requirement("RH5301-002")]
    [Requirement("RH5301-003")]
    [Requirement("RH5301-004")]
    public async Task AClosingBraceBehindAMisplacedMemberIsReportedOnTheObjectCreation(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    int Q { get; set; }
                                    C Inner { get; set; }

                                    void M()
                                    {
                                        var a = {|RH5301:new C
                                                {
                                          P = 1 }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     int Q { get; set; }
                                     C Inner { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     P = 1
                                                 };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int P { get; set; }
                                    string S { get; set; }

                                    void M()
                                    {
                                        var a = {|#0:new C
                                                {
                                                    S = @"a
                                  b"            }|};
                                        var b = new C
                                                {
                                                    S = @"a
                                  b",               {|#1:P = 1|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; set; }
                                     string S { get; set; }

                                     void M()
                                     {
                                         var a = new C
                                                 {
                                                     S = @"a
                                   b"
                                                 };
                                         var b = new C
                                                 {
                                                     S = @"a
                                   b",
                                                     P = 1
                                                 };
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}