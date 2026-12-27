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
    /// Verifies that the formatter keeps the text of comments on lines of their own that document nothing, and that the rule reports nothing on
    /// the output
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8307-002")]
    [Requirement("FMT-DOC-003")]
    [Requirement("SHARED-DIAG-010")]
    public async Task TextOfACommentThatDocumentsNothingStaysAndIsNotReported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;

                                     ///w
                                     a--;

                                     ///<summary>Local.</summary>
                                     a++;

                                     /// <summary>One.</summary><remarks>Two
                                     /// three</remarks>
                                     a--;
                                 }

                                 [Obsolete]

                                 /// <summary>Behind the attribute list.</summary>
                                 void A()
                                 {
                                 }

                                 /// <summary>
                                 /// Documents _b.
                                 /// </summary>
                                 int _b;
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

    /// <summary>
    /// Verifies that the formatter lays out a top-level inline tag in another casing and a summary in a default namespace, so that
    /// neither is reported any more, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8307-001")]
    [Requirement("SHARED-DOC-023")]
    public async Task VerifyFormatterLaysOutElementsThatAreNoDocumentationElements()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Value
                                 /// </summary>
                                 /// <EM>Top
                                 /// level</EM>
                                 int A;

                                 /// <summary xmlns="urn:x">Only line.
                                 /// </summary>
                                 int B;
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>
                                     /// Value
                                     /// </summary>
                                     /// <EM>
                                     /// Top
                                     /// level
                                     /// </EM>
                                     int A;

                                     /// <summary xmlns="urn:x">Only line.</summary>
                                     int B;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId,
                                                 6,
                                                 9,
                                                 7,
                                                 19,
                                                 MessageFormat),
                              ExpectedDiagnostic(RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId,
                                                 10,
                                                 9,
                                                 11,
                                                 19,
                                                 MessageFormat));
    }

    #endregion // Tests
}