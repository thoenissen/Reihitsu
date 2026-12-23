using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzer, RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                [System.Obsolete]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("RH6014-002")]
    [Requirement("RH6014-003")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                [System.Obsolete{|#0: |}]
                                internal class TestClass
                                {
                                }
                                """;
        const string fixedData = """
                                 [System.Obsolete]
                                 internal class TestClass
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tab before a closing attribute bracket is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("RH6014-003")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyTabBeforeClosingAttributeBracketIsDetectedAndFixed()
    {
        const string testData = """
                                [System.Obsolete{|#0:	|}]
                                internal class TestClass
                                {
                                }
                                """;
        const string fixedData = """
                                 [System.Obsolete]
                                 internal class TestClass
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the space in front of a closing attribute bracket is not reported behind a block comment on the same
    /// line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingAttributeBracketBehindSameLineCommentIsNotReported()
    {
        const string testData = """
                                [System.Obsolete /* Keep. */ ]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyClosingAttributeBracketBehindSameLineCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingAttributeBracketBehindSameLineCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                [System.Obsolete /* Keep. */ ]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the space in front of a closing attribute bracket is not reported behind a block comment that starts
    /// the line, because the whitespace touches the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingAttributeBracketBehindLineStartingCommentIsNotReported()
    {
        const string testData = """
                                [System.Obsolete
                                    /* keep */ ]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyClosingAttributeBracketBehindLineStartingCommentIsNotReported"/> with the source normalized to CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyClosingAttributeBracketBehindLineStartingCommentIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                [System.Obsolete
                                    /* keep */ ]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a closing attribute bracket on a continuation line does not produce a diagnostic with LF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    public async Task VerifyContinuationLineClosingAttributeBracketDoesNotProduceDiagnostic()
    {
        const string testData = """
                                [
                                    System.Obsolete
                                    ]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a closing attribute bracket on a continuation line does not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    public async Task VerifyContinuationLineClosingAttributeBracketDoesNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                [
                                    System.Obsolete
                                    ]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that disabled text and a directive inside the gap before a continuation-line closing attribute bracket do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineClosingAttributeBracketDoNotProduceDiagnostic()
    {
        const string testData = """
                                [System.Obsolete
                                #if false
                                disabled text
                                #endif
                                    ]
                                internal class TestClass;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that disabled text and a directive inside the gap before a continuation-line closing attribute bracket do not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineClosingAttributeBracketDoNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                [System.Obsolete
                                #if false
                                disabled text
                                #endif
                                    ]
                                internal class TestClass;
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that whitespace before a closing attribute bracket on the line of the token before it is reported once
    /// per bracket on every attribute target, and that a bracket that starts its line is not reported, also after a
    /// comment, a directive, or disabled text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("RH6014-002")]
    public async Task VerifyWhitespaceBeforeSameLineClosingAttributeBracketIsReportedOnEveryAttributeTarget()
    {
        const string testData = """
                                using System;
                                using System.Runtime.InteropServices;

                                [Obsolete{|RH6014: |}]
                                class C
                                {
                                    [Obsolete{|RH6014:→|}]
                                    [return: MarshalAs(UnmanagedType.I4){|RH6014:  |}]
                                    int M([In{|RH6014: |}] int a)
                                    {
                                        return a;
                                    }

                                    [Obsolete
                                        ]
                                    void O()
                                    {
                                    }

                                    [Obsolete // note
                                        ]
                                    void P()
                                    {
                                    }

                                    [Obsolete
                                #if DEBUG
                                #endif
                                        ]
                                    void Q()
                                    {
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Repeats <see cref="VerifyWhitespaceBeforeSameLineClosingAttributeBracketIsReportedOnEveryAttributeTarget"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-001")]
    [Requirement("RH6014-002")]
    public async Task VerifyWhitespaceBeforeSameLineClosingAttributeBracketIsReportedOnEveryAttributeTargetCarriageReturnLineFeed()
    {
        const string testData = """
                                using System;
                                using System.Runtime.InteropServices;

                                [Obsolete{|RH6014: |}]
                                class C
                                {
                                    [Obsolete{|RH6014:→|}]
                                    [return: MarshalAs(UnmanagedType.I4){|RH6014:  |}]
                                    int M([In{|RH6014: |}] int a)
                                    {
                                        return a;
                                    }

                                    [Obsolete
                                        ]
                                    void O()
                                    {
                                    }

                                    [Obsolete // note
                                        ]
                                    void P()
                                    {
                                    }

                                    [Obsolete
                                #if DEBUG
                                #endif
                                        ]
                                    void Q()
                                    {
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(testData)));
    }

    /// <summary>
    /// Verifies that the fix deletes spaces and a tab before a closing attribute bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6014-003")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyFixDeletesWhitespaceBeforeClosingAttributeBracket()
    {
        const string testData = """
                                using System;
                                using System.Runtime.InteropServices;

                                [Obsolete{|RH6014: |}]
                                class C
                                {
                                    [Obsolete{|RH6014:→|}]
                                    int M([In{|RH6014: |}] int a)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Runtime.InteropServices;

                                 [Obsolete]
                                 class C
                                 {
                                     [Obsolete]
                                     int M([In] int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData), fixedData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                [System.Obsolete{|#0: |}]
                                [System.CLSCompliant(true){|#1:	|}]
                                internal class TestClass
                                {
                                }
                                """;
        const string fixedData = """
                                 [System.Obsolete]
                                 [System.CLSCompliant(true)]
                                 internal class TestClass
                                 {
                                 }
                                 """;

        // Verifies that Fix All removes multiple same-line whitespace runs in one iteration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}