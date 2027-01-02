using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6008ClosingSquareBracketsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzer, RH6008ClosingSquareBracketsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    [Requirement("RH6008-002")]
    [Requirement("RH6008-003")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0{|#0: |}];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int[] values = [0];
                                         _ = values[0];
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the space in front of a closing square bracket is not reported behind a block comment on the same line,
    /// because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingBracketBehindSameLineCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0 /* keep me */ ];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyClosingBracketBehindSameLineCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingBracketBehindSameLineCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0 /* keep me */ ];
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a closing bracket on a continuation line does not produce a diagnostic for the whitespace between a
    /// block comment and the bracket, because the token before the bracket ends on another line and the whitespace
    /// touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyContinuationLineClosingBracketWithPrecedingCommentDoesNotProduceDiagnostic()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0
                                            /* keep */ ];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyContinuationLineClosingBracketWithPrecedingCommentDoesNotProduceDiagnostic"/>
    /// with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyContinuationLineClosingBracketWithPrecedingCommentDoesNotProduceDiagnosticCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[0
                                            /* keep */ ];
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a space in front of a closing square bracket is reported when a form feed stands between it and the code
    /// on its line, because no comment touches the whitespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifySpaceBehindAFormFeedInFrontOfAClosingBracketIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int[] v)
                                    {
                                        var x = v[0¤{|RH6008: |}];
                                    }
                                }
                                """;

        await Verify(testData.Replace('¤', '\f'));
    }

    /// <summary>
    /// Verifies that multi-line collection expressions do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    public async Task VerifyCollectionExpressionsDoNotProduceDiagnostics()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        List<int> values =
                                        [
                                            1,
                                            2,
                                            3,
                                        ];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that whitespace before the closing bracket of a rank specifier, a collection expression, and an array
    /// creation is reported once per bracket and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    [Requirement("RH6008-002")]
    [Requirement("RH6008-003")]
    public async Task VerifyWhitespaceBeforeOtherClosingSquareBracketsIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method()\n"
                                + "    {\n"
                                + "        int[,{|#0: |}] g = null;\n"
                                + "        int[] e = [1, 2{|#1:  |}];\n"
                                + "        var y = new int[2{|#2: |}];\n"
                                + "    }\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    void Method()\n"
                                 + "    {\n"
                                 + "        int[,] g = null;\n"
                                 + "        int[] e = [1, 2];\n"
                                 + "        var y = new int[2];\n"
                                 + "    }\n"
                                 + "}";

        await Verify(testData, fixedData, Diagnostics(RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the closing bracket of an attribute list and a closing bracket that starts its line, also after a
    /// trailing comment, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6008-001")]
    public async Task VerifyAttributeListAndClosingBracketStartingItsLineAreNotReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    [Obsolete ]
                                    void Method(int[] arr)
                                    {
                                        var w = arr[0
                                            ];
                                        var v = arr[0 // note
                                            ];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] first = [0];
                                        int[] second = [0];
                                        _ = first[0{|#0: |}];
                                        _ = second[0{|#1: |}];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int[] first = [0];
                                         int[] second = [0];
                                         _ = first[0];
                                         _ = second[0];
                                     }
                                 }
                                 """;

        // Two element-access brackets sit on adjacent lines with no blank line between them; each fix only
        // removes its own leading whitespace run, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}