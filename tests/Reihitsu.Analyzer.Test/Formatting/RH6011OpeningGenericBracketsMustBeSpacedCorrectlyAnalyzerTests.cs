using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6011OpeningGenericBracketsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer, RH6011OpeningGenericBracketsMustBeSpacedCorrectlyCodeFixProvider>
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
    [Requirement("RH6011-001")]
    [Requirement("RH6011-003")]
    [Requirement("RH6011-004")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = new List{|#0: |}<int>();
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

        await Verify(testData, fixedData, Diagnostics(RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a space before the opening generic bracket of a type parameter list is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("RH6011-004")]
    public async Task VerifyTypeParameterListIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0: |}<T>(T value)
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

        await Verify(testData, fixedData, Diagnostics(RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tab before an opening generic bracket is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("RH6011-004")]
    public async Task VerifyTabBeforeOpeningGenericBracketIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List{|#0:	|}<int> Method() => new();
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 internal class TestClass
                                 {
                                     List<int> Method() => new();
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an opening generic bracket on a continuation line does not produce a diagnostic with LF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    public async Task VerifyContinuationLineOpeningGenericBracketDoesNotProduceDiagnostic()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List
                                        <int> Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an opening generic bracket on a continuation line does not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    public async Task VerifyContinuationLineOpeningGenericBracketDoesNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List
                                        <int> Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that disabled text and a directive inside the gap before a continuation-line opening generic bracket do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineOpeningGenericBracketDoNotProduceDiagnostic()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List
                                #if false
                                    disabled text
                                #endif
                                        <int> Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that disabled text and a directive inside the gap before a continuation-line opening generic bracket do not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineOpeningGenericBracketDoNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List
                                #if false
                                    disabled text
                                #endif
                                        <int> Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the space in front of an opening generic bracket is not reported behind a block comment that starts the
    /// line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningGenericBracketBehindLineStartingCommentIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List
                                        /* keep */ <int> Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyOpeningGenericBracketBehindLineStartingCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningGenericBracketBehindLineStartingCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List
                                        /* keep */ <int> Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the space in front of an opening generic bracket of a type parameter list is not reported behind a
    /// block comment that starts the line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningGenericBracketOfTypeParameterListBehindLineStartingCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                        /* keep */ <T>(T value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyOpeningGenericBracketOfTypeParameterListBehindLineStartingCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningGenericBracketOfTypeParameterListBehindLineStartingCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method
                                        /* keep */ <T>(T value)
                                    {
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the space in front of an opening generic bracket is not reported behind a block comment on the same
    /// line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningGenericBracketBehindSameLineCommentIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List /* Keep. */ <int> Method() => new();
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyOpeningGenericBracketBehindSameLineCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOpeningGenericBracketBehindSameLineCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                using System.Collections.Generic;
                                internal class TestClass
                                {
                                    List /* Keep. */ <int> Method() => new();
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a space in front of an opening generic bracket is reported when a form feed stands between it and the code
    /// on its line, because no comment touches the whitespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifySpaceBehindAFormFeedInFrontOfAnOpeningGenericBracketIsReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(List¤{|RH6011: |}<int> a)
                                    {
                                    }
                                }
                                """;

        await Verify(testData.Replace('¤', '\f'));
    }

    /// <summary>
    /// Verifies that a space before a generic type argument list inside a documentation-comment cref is not
    /// flagged, because the formatter never rewrites inside a cref and node-kind dispatch reaches structured
    /// trivia that the previous tree walk never saw
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-002")]
    public async Task VerifySpaceBeforeGenericArgumentListInsideCrefIsIgnored()
    {
        const string testData = """
                                using System.Collections.Generic;

                                /// <summary>
                                /// See <see cref="List {T}"/>.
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
    /// Verifies that whitespace before the opening bracket of a class type parameter list and of a method type
    /// argument list is reported once per bracket and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6011-001")]
    [Requirement("RH6011-003")]
    [Requirement("RH6011-004")]
    public async Task VerifyClassTypeParameterListAndMethodTypeArgumentListAreDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass{|#0: |}<T>
                                {
                                    void Method<TValue>(List<int> values)
                                    {
                                        Method{|#1: |}<int>(null);
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class TestClass<T>
                                 {
                                     void Method<TValue>(List<int> values)
                                     {
                                         Method<int>(null);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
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
                                    List{|#0: |}<int> First() => new();
                                    List{|#1:	|}<string> Second() => new();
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
                                  Diagnostics(RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}