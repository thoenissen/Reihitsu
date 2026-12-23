using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6012ClosingGenericBracketsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer, RH6012ClosingGenericBracketsMustBeSpacedCorrectlyCodeFixProvider>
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
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = new List<int>();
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
    [Requirement("RH6012-001")]
    [Requirement("RH6012-003")]
    [Requirement("RH6012-004")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = new List<int{|#0: |}>();
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         _ = new List<int>();
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a space before the closing generic bracket of a type parameter list is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("RH6012-004")]
    public async Task VerifyTypeParameterListIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method<T{|#0: |}>(T value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method<T>(T value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tab before a closing generic bracket is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("RH6012-004")]
    public async Task VerifyTabBeforeClosingGenericBracketIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int{|#0:	|}> Method() => new();
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 internal class TestClass
                                 {
                                     List<int> Method() => new();
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the space in front of a closing generic bracket is not reported behind a block comment on the same
    /// line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingGenericBracketBehindSameLineCommentIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int /* Keep. */ > Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyClosingGenericBracketBehindSameLineCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingGenericBracketBehindSameLineCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int /* Keep. */ > Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a space in front of a closing generic bracket is reported when a form feed stands between it and the code
    /// on its line, because no comment touches the whitespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifySpaceBehindAFormFeedInFrontOfAClosingGenericBracketIsReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(List<int¤{|RH6012: |}> a)
                                    {
                                    }
                                }
                                """;

        await Verify(testData.Replace('¤', '\f'));
    }

    /// <summary>
    /// Verifies that the space in front of a closing generic bracket is not reported behind a block comment that starts the
    /// line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingGenericBracketBehindLineStartingCommentIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int
                                        /* keep */ > Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyClosingGenericBracketBehindLineStartingCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingGenericBracketBehindLineStartingCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int
                                        /* keep */ > Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a closing generic bracket on a continuation line does not produce a diagnostic with LF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    public async Task VerifyContinuationLineClosingGenericBracketDoesNotProduceDiagnostic()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int
                                        > Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a closing generic bracket on a continuation line does not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    public async Task VerifyContinuationLineClosingGenericBracketDoesNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int
                                        > Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that disabled text and a directive inside the gap before a continuation-line closing generic bracket do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineClosingGenericBracketDoNotProduceDiagnostic()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int
                                #if false
                                    disabled text
                                #endif
                                        > Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that disabled text and a directive inside the gap before a continuation-line closing generic bracket do not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineClosingGenericBracketDoNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int
                                #if false
                                    disabled text
                                #endif
                                        > Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a space before a closing generic bracket inside a documentation-comment cref is not
    /// flagged, because the formatter never rewrites inside a cref and node-kind dispatch reaches structured
    /// trivia that the previous tree walk never saw
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-002")]
    public async Task VerifySpaceBeforeClosingGenericBracketInsideCrefIsIgnored()
    {
        const string testData = """
                                using System.Collections.Generic;

                                /// <summary>
                                /// See <see cref="List{T }"/>.
                                /// </summary>
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = new List<int>();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that whitespace before the closing bracket of a nested type argument list and of an unbound generic
    /// type is reported once per bracket and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6012-001")]
    [Requirement("RH6012-003")]
    [Requirement("RH6012-004")]
    public async Task VerifyNestedAndUnboundGenericClosingBracketsAreDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method(List<List<int>{|#0: |}> values)
                                    {
                                        var type = typeof(Dictionary<,{|#1: |}>);
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class TestClass
                                 {
                                     void Method(List<List<int>> values)
                                     {
                                         var type = typeof(Dictionary<,>);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List<int{|#0: |}> First() => new();
                                    List<string{|#1:	|}> Second() => new();
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 internal class TestClass
                                 {
                                     List<int> First() => new();
                                     List<string> Second() => new();
                                 }
                                 """;

        // Verifies that Fix All removes multiple same-line whitespace runs in one iteration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}