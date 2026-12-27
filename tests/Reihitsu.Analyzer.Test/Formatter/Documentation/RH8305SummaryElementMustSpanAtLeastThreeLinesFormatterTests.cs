using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Documentation;

/// <summary>
/// Formatter validation tests for <see cref="RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzer"/>
/// </summary>
[TestClass]
public class RH8305SummaryElementMustSpanAtLeastThreeLinesFormatterTests : FormatterTestsBase<RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter expands single-line summary elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 /// <summary>Summary text</summary>
                                 void Method()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     /// <summary>
                                     /// Summary text
                                     /// </summary>
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzer.DiagnosticId, 3, 9, 3, 40, MessageFormat));
    }

    /// <summary>
    /// Verifies that comments the formatter leaves as written are neither reported nor changed by the formatter, under
    /// LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8305-002")]
    public async Task VerifyFormatterLeavesCommentsKeptAsWrittenUnchanged()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>S
                                 int A;

                                 /// <summary>S</returns>
                                 int B;

                                 /// <summary>Gets the value.</summary>
                                 /// <remarks>Text
                                 /// more
                                 int D;

                                 int E; /// <summary>end</summary>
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
    [Requirement("RH8305-002")]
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
    /// Verifies that one-line elements that are no summary, because of their casing, a prefix, or a default namespace, are
    /// neither reported nor changed by the formatter, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8305-002")]
    [Requirement("SHARED-DOC-023")]
    public async Task VerifyFormatterLeavesElementsThatAreNoSummaryUnchanged()
    {
        const string input = """
                             class C
                             {
                                 /// <Summary>Gets the value.</Summary>
                                 int A;

                                 /// <x:summary xmlns:x="urn:x">Gets the value.</x:summary>
                                 int B;

                                 /// <summary xmlns="urn:x">Gets the value.</summary>
                                 int D;
                             }
                             """;

        await VerifyFormatter(input);
    }

    #endregion // Tests
}