using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Base class for the tests that the formatter's output is not reported by the rules that ask for a blank line behind a part of the
/// header of a file or a namespace
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
public abstract class HeaderElementBlankLineFormatterTestsBase<TAnalyzer> : FormatterTestsBase<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    #region Properties

    /// <summary>
    /// The text of an element the rule under test checks
    /// </summary>
    protected abstract string Element { get; }

    /// <summary>
    /// ID of the rule under test
    /// </summary>
    private static string RuleId => new TAnalyzer().SupportedDiagnostics[0].Id;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the element is reported in front of the given gap, that the formatter gives the element in front of the formatted
    /// gap, on which nothing is reported, and that a second pass changes nothing, under LF and CRLF. No reference provides the alias of
    /// an extern alias directive, so compiler diagnostics are not compared
    /// </summary>
    /// <param name="gap">Text behind the element</param>
    /// <param name="formattedGap">Text the formatter gives behind the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected async Task VerifyFormatterSeparatesTheElement(string gap, string formattedGap)
    {
        await VerifyFormatter($"{{|{RuleId}:{Element}|}}{gap}",
                              $"{Element}{formattedGap}",
                              test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that the formatter inserts every blank line whose absence the rule reports, next to comments, directives, and
    /// region directives
    /// </summary>
    /// <param name="gap">Text behind the element</param>
    /// <param name="formattedGap">Text the formatter gives behind the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\nclass C;", "\n\nclass C;")]
    [DataRow(" // note\n// about C\nclass C;", " // note\n\n// about C\nclass C;")]
    [DataRow(" /* a\nb */ // c\nclass C;", " /* a\nb */ // c\n\nclass C;")]
    [DataRow("\n#pragma warning disable CS0169\n\n// about C\nclass C;", "\n\n#pragma warning disable CS0169\n\n// about C\nclass C;")]
    [DataRow("\n#pragma warning disable CS0169\nclass C;", "\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("\n#pragma warning restore CS0105\nclass C;", "\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("\n#pragma warning restore CS0105\n#pragma warning disable CS0169\nclass C;", "\n#pragma warning restore CS0105\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("\n#region R\n\nclass C;\n\n#endregion // R", "\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("\n#pragma warning restore CS0105\n#region R\nclass C;\n\n#endregion // R", "\n#pragma warning restore CS0105\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow(" /// <summary>\n/// C\n/// </summary>\nclass C;", "\n\n/// <summary>\n/// C\n/// </summary>\nclass C;")]
    [Requirement("SHARED-DIAG-010")]
    public async Task FormattedElementIsNotReported(string gap, string formattedGap)
    {
        await VerifyFormatterSeparatesTheElement(gap, formattedGap);
    }

    #endregion // Tests
}