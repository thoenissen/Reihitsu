using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Documentation;

/// <summary>
/// Formatter validation tests for <see cref="RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer"/>
/// </summary>
[TestClass]
public class RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagFormatterTests : FormatterTestsBase<RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter moves multi-line XML element text below the opening tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 /// <remarks>First line
                                 /// Second line
                                 /// </remarks>
                                 void Method()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     /// <remarks>
                                     /// First line
                                     /// Second line
                                     /// </remarks>
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId,
                                                 3,
                                                 9,
                                                 5,
                                                 19,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that comments the formatter leaves as written are neither reported nor changed by the formatter, under
    /// LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8307-002")]
    public async Task VerifyFormatterLeavesCommentsKeptAsWrittenUnchanged()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets A
                                 /// </summary>
                                 /// <remarks>Text
                                 /// more
                                 int A;

                                 /// <summary>
                                 /// Gets B
                                 /// </summary>
                                 /// <remarks>Text
                                 /// more</returns>
                                 int B;

                                 /// <summary>Gets D
                                 /// now</summary>
                                 /// <remarks>Text
                                 int D;

                                 int E; /// <remarks>a
                                 /// b</remarks>
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that an inline element that wraps at the top level of a comment is neither reported nor changed by the
    /// formatter, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8307-002")]
    public async Task VerifyFormatterLeavesTopLevelInlineElementsUnchanged()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets A
                                 /// </summary>
                                 /// <b>Bold
                                 /// text</b>
                                 /// <see cref="C">The
                                 /// </see>
                                 int A;
                             }
                             """;

        await VerifyFormatter(input);
    }

    #endregion // Tests
}