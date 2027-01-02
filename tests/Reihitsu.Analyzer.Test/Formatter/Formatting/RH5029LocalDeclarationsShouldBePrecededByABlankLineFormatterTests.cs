using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5029LocalDeclarationsShouldBePrecededByABlankLineFormatterTests : FormatterTestsBase<RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter inserts a blank line before a local declaration after an expression statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterInsertsBlankLineBeforeLocalDeclaration()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method()
                                 {
                                     Consume();
                                     var value = GetValue();
                                 }

                                 private string GetValue()
                                 {
                                     return string.Empty;
                                 }

                                 private void Consume()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Consume();

                                         var value = GetValue();
                                     }

                                     private string GetValue()
                                     {
                                         return string.Empty;
                                     }

                                     private void Consume()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId,
                                                 6,
                                                 9,
                                                 6,
                                                 12,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter leaves a local declaration at the beginning of a block untouched
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterLeavesLocalDeclarationAtStartOfBlockUntouched()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method()
                                 {
                                     var value = GetValue();

                                     Consume(value);
                                 }

                                 private string GetValue()
                                 {
                                     return string.Empty;
                                 }

                                 private void Consume(string value)
                                 {
                                 }
                             }
                             """;

        await VerifyFormatterLeavesCodeUnchanged(input);
    }

    /// <summary>
    /// Verifies that the formatter leaves consecutive local declarations untouched
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterLeavesConsecutiveLocalDeclarationsUntouched()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method()
                                 {
                                     Consume();

                                     var first = GetValue();
                                     var second = GetValue();

                                     Consume(first + second);
                                 }

                                 private string GetValue()
                                 {
                                     return string.Empty;
                                 }

                                 private void Consume()
                                 {
                                 }

                                 private void Consume(string value)
                                 {
                                 }
                             }
                             """;

        await VerifyFormatterLeavesCodeUnchanged(input);
    }

    /// <summary>
    /// Verifies that the formatter inserts the blank line in front of a deconstruction declaration behind an expression
    /// statement, of the <c>var (…)</c> form and of the tuple form, and none between it and the local declaration behind it,
    /// so its output is clean for the analyzer under LF and CRLF and stable on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyFormatterInsertsBlankLineBeforeDeconstructionDeclaration()
    {
        const string input = """
                             class C
                             {
                                 void M(int a, int f, (int, int) t)
                                 {
                                     a++;
                                     var (b, c) = t;
                                     var d = b + c;
                                     a++;
                                     (var h, f) = t;
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t)
                                     {
                                         a++;

                                         var (b, c) = t;
                                         var d = b + c;

                                         a++;

                                         (var h, f) = t;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId,
                                                 6,
                                                 9,
                                                 6,
                                                 12,
                                                 MessageFormat),
                              ExpectedDiagnostic(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId,
                                                 9,
                                                 9,
                                                 9,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies the formatter leaves already compliant code unchanged
    /// </summary>
    /// <param name="source">Source code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFormatterLeavesCodeUnchanged(string source)
    {
        await Verify(source);

        var tree = CSharpSyntaxTree.ParseText(source);
        var context = new FormattingContext(Environment.NewLine);
        var formatted = FormattingPipeline.Execute(await tree.GetRootAsync(), context, CancellationToken.None).Output.ToFullString();

        Assert.AreEqual(source, formatted, "Formatter output should keep compliant code unchanged.");

        await Verify(formatted);
    }

    #endregion // Tests
}