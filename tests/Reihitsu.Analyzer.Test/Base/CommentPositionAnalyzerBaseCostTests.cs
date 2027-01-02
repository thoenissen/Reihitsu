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

    /// <summary>
    /// The nesting depth of the base input, low enough that the parser reads the large input
    /// </summary>
    private const int NestingDepth = 100;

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

    /// <summary>
    /// Verifies that a comment in front of the last link of a long chain, whose anchor stands at the chain's start, is analyzed
    /// in time proportional to the number of links
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentBehindALongChainIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             BaseSize,
                                                                                                                             static size => $"class C\n{{\nobject _a = M(a{AnalysisCostVerifier.Repeat("\n.B", size)}\n/* c */.B);\n}}",
                                                                                                                             static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a comment in front of the last of many conditional accesses, each nested in the one before, is analyzed in
    /// time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentBehindALongChainOfConditionalAccessesIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             NestingDepth,
                                                                                                                             static size => $"class C\n{{\nobject _a = M(a{AnalysisCostVerifier.Repeat("\n?.B", size)}\n/* c */?.B);\n}}",
                                                                                                                             static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a comment in front of the element of each of many array rows is analyzed in time proportional to the
    /// number of rows
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentsInManyArrayRowsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             BaseSize,
                                                                                                                             static size => $"class C\n{{\nobject _a = M(new int[,] {{ {AnalysisCostVerifier.Repeat("{ /* c */ 1 },\n", size)} }});\n}}",
                                                                                                                             static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a comment inside the innermost of many patterns nested in each other is analyzed in time proportional to
    /// the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentInNestedPatternsIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             NestingDepth,
                                                                                                                             static size => $"class C\n{{\nobject _a = M(a is {AnalysisCostVerifier.Repeat("{ B: ", size)}/* c */ 1{AnalysisCostVerifier.Repeat(" }", size)});\n}}",
                                                                                                                             static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a comment inside the innermost of many array creations nested in each other is analyzed in time
    /// proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CommentInNestedArrayCreationsIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             NestingDepth,
                                                                                                                             static size => $"class C\n{{\nobject _a = M({AnalysisCostVerifier.Repeat("new object[] { ", size)}/* c */ 1{AnalysisCostVerifier.Repeat(" }", size)});\n}}",
                                                                                                                             static _ => 0)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}