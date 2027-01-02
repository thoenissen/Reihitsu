using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5603FileMustNotEndWithANewlineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5603FileMustNotEndWithANewlineFormatterTests : FormatterTestsBase<RH5603FileMustNotEndWithANewlineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter removes trailing newlines at the end of a file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 public int Bar { get; set; }
                             }
                             
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, 4, 2, 5, 1, MessageFormat));
    }

    /// <summary>
    /// Verifies that a trailing whitespace-only line belongs to the reported line breaks, and that the formatter removes
    /// the whole tail and clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    public async Task VerifyFormatterRemovesATailWithAWhitespaceOnlyLine()
    {
        const string input = """
                             internal class Example
                             {
                                 public int Bar { get; set; }
                             }
                             ···

                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(input),
                              fixedData,
                              ExpectedDiagnostic(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, 4, 2, 6, 1, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter removes the line breaks behind a directive or a documentation comment that ends the file and
    /// clears the diagnostic, in a file with code and in one without
    /// </summary>
    /// <param name="content">The formatted text up to the last non-whitespace character</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-002")]
    [DataRow("class C\n{\n    int _x;\n}\n#if NEVER\nint ignored;\n#endif", DisplayName = "End of disabled text")]
    [DataRow("class C\n{\n    int _x;\n}\n\n#pragma warning restore CS1591 // end", DisplayName = "Directive with a comment")]
    [DataRow("class C\n{\n    int _x;\n}\n\n/// x", DisplayName = "Documentation comment")]
    [DataRow("class C\n{\n    int _x;\n}\n\n/// <summary", DisplayName = "Documentation comment with a tag that is not closed")]
    [DataRow("#pragma warning disable CS1591", DisplayName = "Directive without code")]
    [DataRow("#if NEVER\nint ignored;\n#endif", DisplayName = "Disabled text without code")]
    [DataRow("/// x", DisplayName = "Documentation comment without code")]
    public async Task VerifyFormatterRemovesTheLineBreaksBehindADirectiveOrADocumentationComment(string content)
    {
        var fixedData = content.Replace("\n", Environment.NewLine, StringComparison.Ordinal);

        foreach (var tail in new[] { Environment.NewLine, Environment.NewLine + Environment.NewLine })
        {
            await VerifyFormatter($"{fixedData}{{|#0:{tail}|}}",
                                  fixedData,
                                  Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
        }
    }

    #endregion // Tests
}