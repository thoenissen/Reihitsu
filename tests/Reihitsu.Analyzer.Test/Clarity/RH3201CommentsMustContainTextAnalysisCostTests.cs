using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Regression tests for the time <see cref="RH3201CommentsMustContainTextAnalyzer"/> takes to analyze many comments in front of
/// one declaration, along the number of comment lines and the number of comments on one line. Each input is parsed before it
/// is measured, so parsing it does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH3201CommentsMustContainTextAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the time of the large input and the time of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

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
        await AssertAnalysisGrowsLinearlyAsync(static size => $"class C\n{{\n{Repeat("/// a\n//\n", size)}/// a\nint _a;\n}}", 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many empty comments on one line, between two lines that hold as many comments, are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task EmptyCommentsOnOneLineAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $"class C\n{{\n{Repeat("/* a */ ", size)}\n{Repeat("/* */ ", size)}\n{Repeat("/* b */ ", size)}\nint _a;\n}}", 0).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Writes a text several times
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="count">Number of times</param>
    /// <returns>The repeated text</returns>
    private static string Repeat(string text, int count)
    {
        return string.Concat(Enumerable.Repeat(text, count));
    }

    /// <summary>
    /// Parses a source and creates a compilation of it
    /// </summary>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending of the parsed text</param>
    /// <returns>The compilation</returns>
    private static CSharpCompilation Parse(string source, string endOfLine)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source.Replace("\n", endOfLine));

        Assert.IsEmpty(syntaxTree.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));

        return CSharpCompilation.Create("Cost", [syntaxTree]);
    }

    /// <summary>
    /// Analyzes the tree of a compilation
    /// </summary>
    /// <param name="compilation">Compilation with one syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The IDs of the reported diagnostics</returns>
    private static async Task<List<string>> AnalyzeAsync(CSharpCompilation compilation, CancellationToken cancellationToken)
    {
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(new RH3201CommentsMustContainTextAnalyzer()),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(compilation.SyntaxTrees.Single(), cancellationToken)
                                                        .ConfigureAwait(false);

        return diagnostics.Select(static diagnostic => diagnostic.Id)
                          .ToList();
    }

    /// <summary>
    /// Asserts, under each line ending, the diagnostics of the base input and of the input
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as large, and that the analysis of the large input takes no more than
    /// <see cref="MaximumCostRatio"/> times as long as the analysis of the base input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size</param>
    /// <param name="expectedCount">The number of RH3201 diagnostics of either input</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync(Func<int, string> createSource, int expectedCount)
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        var cancellationToken = TestContext.CancellationToken;
        var expected = Enumerable.Repeat(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, expectedCount).ToList();

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(createSource(BaseSize), endOfLine);
            var largeInput = Parse(createSource(largeSize), endOfLine);

            Assert.AreSequenceEqual(expected,
                                    await AnalyzeAsync(baseInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the base input under {endingName} line endings.");
            Assert.AreSequenceEqual(expected,
                                    await AnalyzeAsync(largeInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the large input under {endingName} line endings.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {BaseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "analysis",
                                                              MaximumCostRatio,
                                                              MaximumRounds,
                                                              1,
                                                              true,
                                                              () => AnalyzeAsync(baseInput, cancellationToken),
                                                              () => AnalyzeAsync(largeInput, cancellationToken)).ConfigureAwait(false);
        }
    }

    #endregion // Methods
}