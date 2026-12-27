using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/> takes
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH6025CommentsMustNotTouchCodeCostTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a list with a comment that touches every element is analyzed in time proportional to its length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentsInAListAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH6025CommentsMustNotTouchCodeAnalyzer>(TestContext,
                                                                                                            DocumentationMode.Parse,
                                                                                                            2000,
                                                                                                            static size => $"class C\n{{\nobject _a = M({AnalysisCostVerifier.Repeat("1/* c */,\n", size)}1);\n}}",
                                                                                                            static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an operator chain, which nests one level deeper per operand, with a comment that touches every operand
    /// is analyzed in time proportional to its length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentsInALeftNestedChainAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH6025CommentsMustNotTouchCodeAnalyzer>(TestContext,
                                                                                                            DocumentationMode.Parse,
                                                                                                            500,
                                                                                                            static size => $"class C\n{{\nobject _a = {AnalysisCostVerifier.Repeat("-/* c */ a +\n", size)}a;/* d */\n}}",
                                                                                                            static size => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many documentation comments that ordinary comments detach from the declaration behind them are analyzed
    /// in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DetachedDocumentationCommentsInFrontOfADeclarationAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH6025CommentsMustNotTouchCodeAnalyzer>(TestContext,
                                                                                                            DocumentationMode.Parse,
                                                                                                            2000,
                                                                                                            static size => $"class C\n{{/* c */\n{AnalysisCostVerifier.Repeat("/** a */\n// n\n", size)}int _a;\n}}",
                                                                                                            static size => 1)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}