using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Regression tests for the time <see cref="RH3201CommentsMustContainTextAnalyzer"/> takes to analyze a file with many
/// comments, along the number of comment lines, the number of comments on one line, and the length of an expression with a
/// documentation comment in front of each link
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH3201CommentsMustContainTextAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The size of the base input
    /// </summary>
    private const int BaseSize = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many empty lines between <c>///</c> lines in front of one declaration are analyzed in time proportional
    /// to their number. Only the last <c>///</c> line documents the declaration, so only the empty line next to it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task EmptyLinesBetweenTripleSlashLinesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH3201CommentsMustContainTextAnalyzer>(TestContext,
                                                                                                           DocumentationMode.Parse,
                                                                                                           BaseSize,
                                                                                                           static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("/// a\n//\n", size)}/// a\nint _a;\n}}",
                                                                                                           static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many empty comments on one line, between two lines that hold as many comments, are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task EmptyCommentsOnOneLineAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH3201CommentsMustContainTextAnalyzer>(TestContext,
                                                                                                           DocumentationMode.Parse,
                                                                                                           BaseSize,
                                                                                                           static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("/* a */ ", size)}\n{AnalysisCostVerifier.Repeat("/* */ ", size)}\n{AnalysisCostVerifier.Repeat("/* b */ ", size)}\nint _a;\n}}",
                                                                                                           static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many empty comments that span two lines, joined by the lines they share, with an empty comment in front of
    /// each and as many behind the last, are analyzed in time proportional to their number. Those behind the last are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task EmptyCommentsBehindJoinedEmptyCommentsOnTwoLinesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH3201CommentsMustContainTextAnalyzer>(TestContext,
                                                                                                           DocumentationMode.Parse,
                                                                                                           BaseSize,
                                                                                                           static size => $"class C\n{{\n// First.\n{AnalysisCostVerifier.Repeat("/* */ /*\n*/ ", size)}{AnalysisCostVerifier.Repeat("/* */ ", size)}\n// Second.\nint _a;\n}}",
                                                                                                           static size => 2 * size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a file with one empty comment and a <c>///</c> line in front of each call of a long chain is analyzed in
    /// time proportional to the number of calls
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task TripleSlashLinesInACallChainAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH3201CommentsMustContainTextAnalyzer>(TestContext,
                                                                                                           DocumentationMode.Parse,
                                                                                                           BaseSize,
                                                                                                           static size => $"class C\n{{\nobject _a = b\n{AnalysisCostVerifier.Repeat("/// a\n.M()\n", size)};\n//\n}}",
                                                                                                           static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a file with one empty comment and a <c>/** */</c> comment in front of each operator of a long sum is analyzed
    /// in time proportional to the number of operands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DelimitedDocumentationCommentsInASumAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH3201CommentsMustContainTextAnalyzer>(TestContext,
                                                                                                           DocumentationMode.Parse,
                                                                                                           BaseSize,
                                                                                                           static size => $"class C\n{{\nobject _a = 1\n{AnalysisCostVerifier.Repeat("/** a */ + 1\n", size)};\n//\n}}",
                                                                                                           static _ => 1)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}