using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Regression tests for the time the rules that report comments in a position take, on many documentation comments in front of
/// one token that starts no declaration. The rules share <see cref="Reihitsu.Analyzer.Base.CommentPositionAnalyzerBase"/>, so
/// one rule per input stands for all of them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class CommentPositionAnalyzerBaseCostTests
{
    #region Constants

    /// <summary>
    /// The size of the base input
    /// </summary>
    private const int BaseSize = 2000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many <c>/** */</c> comments in an argument list are analyzed in time proportional to their number when
    /// documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DelimitedDocumentationCommentsInAnArgumentListAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             BaseSize,
                                                                                                                             static size => $"class C\n{{\nobject _a = M(\n{AnalysisCostVerifier.Repeat("/** a */\n", size)}1);\n}}",
                                                                                                                             static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many <c>///</c> lines in an argument list are analyzed in time proportional to their number when
    /// documentation comments are not parsed, so that each line is a comment of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task TripleSlashLinesInAnArgumentListAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.None,
                                                                                                                             BaseSize,
                                                                                                                             static size => $"class C\n{{\nobject _a = M(\n{AnalysisCostVerifier.Repeat("/// a\n", size)}1);\n}}",
                                                                                                                             static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many <c>///</c> lines between a statement header and its body are analyzed in time proportional to their
    /// number when documentation comments are not parsed, so that each line is a comment of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task TripleSlashLinesInFrontOfAStatementAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5036CommentsMustNotBePlacedBetweenStatementHeaderAndBodyAnalyzer>(TestContext,
                                                                                                                                        DocumentationMode.None,
                                                                                                                                        BaseSize,
                                                                                                                                        static size => $"class C\n{{\nvoid M(bool a)\n{{\nif (a)\n{AnalysisCostVerifier.Repeat("/// a\n", size)}M(a);\n}}\n}}",
                                                                                                                                        static size => size)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}