using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6003SemicolonsMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var value = 0{|#0: |};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var value = 0;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a statement's semicolon on a line of its own is joined onto the line of the token in front of it, and the
    /// output is analyzer-clean with LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public async Task VerifyJoinedSemicolonStaysAnalyzerClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1
                                            ;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int value = 1;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a semicolon leaves the formatter output analyzer-clean. The
    /// horizontal spacing rewriter exempts the gap in front of such a comment from normalization, so the exemption
    /// must not be wide enough to leave a space this analyzer reports. The condition semicolon of a <c>for</c> header carries the
    /// comment, because a comment in front of the semicolon of a statement or a declaration makes the input unsupported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDocumentationCommentBeforeSemicolonStaysAnalyzerClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private void Method()
                                    {
                                        for (var i = 0; i < 3 /** Trailing note. */; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the space the formatter writes between a label's colon and an empty statement — behind a <c>case</c> label,
    /// a <c>default</c> label with a comment in the gap, and a labeled statement's label — leaves the output analyzer-clean under
    /// LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("RH6003-005")]
    public async Task VerifySpaceBehindALabelsColonInFrontOfAnEmptyStatementStaysAnalyzerClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:; break;
                                            default:/* c */; break;
                                        }

                                        goto L;
                                        L:;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1: ;
                                                 break;

                                             default: /* c */ ;
                                                 break;
                                         }

                                         goto L;
                                         L: ;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the reported space in front of the semicolon of an invocation behind a labeled statement's label is removed
    /// by the formatter, while the space behind the label's colon is written, and the output is analyzer-clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public async Task VerifyFormatterFixesTheSemicolonOfAStatementBehindALabel()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x)
                                    {
                                        goto L;
                                        L:Method(x){|#0: |};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x)
                                     {
                                         goto L;
                                         L: Method(x);
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests
}