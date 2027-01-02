using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Base class for the tests of the bracketed parameter list of an indexer for a rule that reports a token on a later line than
/// the token in front of it, so what stands in the gap between the two decides whether it reports
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
/// <typeparam name="TCodeFix">Type of the code fix</typeparam>
public abstract class IndexerParameterListGapTestsBase<TAnalyzer, TCodeFix> : IndexerParameterListTestsBase<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    #region Methods

    /// <summary>
    /// Writes an indexer of an interface with the given text in the gap the rule judges and with the token behind it marked
    /// </summary>
    /// <param name="gap">Text of the gap</param>
    /// <returns>The indexer, indented by four columns, with <c>\n</c> as line break</returns>
    protected abstract string WriteIndexerWithGap(string gap);

    /// <summary>
    /// Verifies that a gap that holds only a line break is reported, and that the given gap is not, under LF and CRLF line endings
    /// </summary>
    /// <param name="gap">Text of the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyGapIsNotReported(string gap)
    {
        var reportedSource = $"interface I\n{{\n{WriteIndexerWithGap("\n        ")}\n}}";
        var source = RemoveMarkup($"interface I\n{{\n{WriteIndexerWithGap(gap)}\n}}");

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(reportedSource, endOfLine));
            await Verify(ConvertEndOfLine(source, endOfLine));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that a gap that holds only a line break is reported, and that the same gap with a comment is not, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="gap">Text of the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c\n        ", DisplayName = "End-of-line comment")]
    [DataRow("\n        // c\n        ", DisplayName = "Comment on its own line")]
    [DataRow(" /* c */\n        ", DisplayName = "Delimited comment ending the line")]
    [DataRow("\n        /* c */\n        ", DisplayName = "Delimited comment on its own line")]
    [DataRow("\n        /* c */ ", DisplayName = "Delimited comment in front of the token")]
    [DataRow(" /* c\n        d */ ", DisplayName = "Delimited comment over two lines")]
    [DataRow(" /** c */\n        ", DisplayName = "Delimited documentation comment ending the line")]
    [DataRow("\n        /** c */ ", DisplayName = "Delimited documentation comment in front of the token")]
    [DataRow("\n        /// c\n        ", DisplayName = "Documentation comment on its own line")]
    [Requirement("SHARED-JOIN-001")]
    [Requirement("SHARED-JOIN-004")]
    public async Task GapWithACommentIsNotReported(string gap)
    {
        await VerifyGapIsNotReported(gap);
    }

    /// <summary>
    /// Verifies that a gap that holds only a line break is reported, and that the same gap with a directive or disabled text is not,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="gap">Text of the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#pragma warning disable CS0168\n        ", DisplayName = "Pragma")]
    [DataRow("\n#if DEBUG\n#endif\n        ", DisplayName = "Empty conditional group")]
    [DataRow("\n#if false\n        x\n#endif\n        ", DisplayName = "Disabled text")]
    [Requirement("SHARED-JOIN-001")]
    [Requirement("SHARED-JOIN-004")]
    public async Task GapWithADirectiveOrDisabledTextIsNotReported(string gap)
    {
        await VerifyGapIsNotReported(gap);
    }

    #endregion // Tests
}