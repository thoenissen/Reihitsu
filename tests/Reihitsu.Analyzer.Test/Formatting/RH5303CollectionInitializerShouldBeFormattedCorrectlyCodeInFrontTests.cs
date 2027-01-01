using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzer"/> and
/// <see cref="RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider"/>: a brace, an element, or an
/// expression of a complex element has to be the first code on its line
/// </summary>
[TestClass]
public class RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeInFrontTests : BatchCodeFixTestsBase<RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzer, RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that an element and a closing brace in their columns behind the last line of an element are reported, the element on
    /// itself and the brace on the object creation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5303-001")]
    [Requirement("RH5303-002")]
    [Requirement("RH5303-004")]
    [Requirement("RH5303-005")]
    [Requirement("SHARED-INIT-001")]
    public async Task AnElementAndAClosingBraceBehindTheLastLineOfAnElementAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var a = new List<int>
                                                {
                                                    int.Parse(
                                        "1"),       {|RH5303:2|}
                                                };
                                        var b = {|RH5303:new List<int>
                                                {
                                                    int.Parse(
                                        "1")    }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         var a = new List<int>
                                                 {
                                                     int.Parse("1"),
                                                     2
                                                 };
                                         var b = new List<int>
                                                 {
                                                     int.Parse("1")
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that an element behind a comma at the start of its line is reported in every comma-first layout, also in the element
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5303-002")]
    [Requirement("RH5303-005")]
    [Requirement("SHARED-INIT-001")]
    public async Task ElementsBehindACommaAtTheStartOfTheirLineAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var a = new List<int>
                                                {
                                                    1
                                                    , {|RH5303:2|}
                                                };
                                        var b = new List<int>
                                                {
                                                      {|RH5303:1|}
                                                    , {|RH5303:2|}
                                                };
                                        var c = new List<int>
                                                {
                                                    1
                                                  , {|RH5303:2|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         var a = new List<int>
                                                 {
                                                     1,
                                                     2
                                                 };
                                         var b = new List<int>
                                                 {
                                                     1,
                                                     2
                                                 };
                                         var c = new List<int>
                                                 {
                                                     1,
                                                     2
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that a closing brace in its column behind a misplaced element or expression is reported on the object creation or the
    /// complex element, and the element or expression is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5303-002")]
    [Requirement("RH5303-004")]
    [Requirement("RH5303-005")]
    public async Task AClosingBraceBehindAMisplacedElementIsReportedOnTheCodeAroundIt(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var b = {|RH5303:new List<int>
                                                {
                                                    1,
                                          2     }|};
                                        var c = new Dictionary<int, int>
                                                {
                                                    {|RH5303:{
                                              3,4   }|}
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         var b = new List<int>
                                                 {
                                                     1,
                                                     2
                                                 };
                                         var c = new Dictionary<int, int>
                                                 {
                                                     {
                                                         3,
                                                         4
                                                     }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that an expression of a wrapped complex element in its column behind the last line of the expression in front of it,
    /// or behind a comma, is reported on that expression
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5303-003")]
    [Requirement("RH5303-004")]
    [Requirement("RH5303-005")]
    public async Task ExpressionsOfAComplexElementBehindOtherCodeAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    {
                                                        int.Parse(
                                        "1"),           {|RH5303:2|}
                                                    },
                                                    {
                                                        3
                                                      , {|RH5303:4|}
                                                    }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         var d = new Dictionary<int, int>
                                                 {
                                                     {
                                                         int.Parse("1"),
                                                         2
                                                     },
                                                     {
                                                         3,
                                                         4
                                                     }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that the closing brace of a wrapped complex element in its column behind the last line of an expression is reported on
    /// the complex element, and an expression in its column behind the opening brace on that expression
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-INIT-002")]
    [Requirement("RH5303-003")]
    [Requirement("RH5303-004")]
    [Requirement("RH5303-005")]
    public async Task BracesAndTheFirstExpressionOfAComplexElementBehindOtherCodeAreReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    {|RH5303:{
                                                        1,
                                                        int.Parse(
                                        "2")        }|},
                                                    {   {|RH5303:3|},
                                                        4
                                                    }
                                                };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         var d = new Dictionary<int, int>
                                                 {
                                                     {
                                                         1,
                                                         int.Parse("2")
                                                     },
                                                     {
                                                         3,
                                                         4
                                                     }
                                                 };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 2);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var a = new List<int>
                                                {
                                                    int.Parse(
                                        "1"),       {|#0:2|}
                                                };
                                        var b = {|#1:new List<int>
                                                {
                                                    int.Parse(
                                        "1")    }|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         var a = new List<int>
                                                 {
                                                     int.Parse("1"),
                                                     2
                                                 };
                                         var b = new List<int>
                                                 {
                                                     int.Parse("1")
                                                 };
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}