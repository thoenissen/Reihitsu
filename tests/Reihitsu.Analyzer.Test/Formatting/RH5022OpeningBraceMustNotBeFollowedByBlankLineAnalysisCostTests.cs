using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer"/> takes to find the lines that
/// opening braces end. Every test builds one input of a base size and one eight times as large, whose opening braces stand at a
/// depth that grows with the size, asserts the diagnostics of both, and compares the time their analysis takes as
/// <see cref="LinearCostVerifier"/> states. Each input is parsed before it is measured, so parsing it does not count, and on a
/// thread of its own whose stack is large enough for the deepest input. A time in proportion to the size gives a ratio of about
/// eight, a time with its square about sixty-four, and the bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalysisCostTests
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
    /// The stack size of the thread that parses an input, since Roslyn's parser recurses once per nesting level
    /// </summary>
    private const int ParserStackSize = 64 * 1024 * 1024;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a call chain with an object initializer in every argument list is analyzed in time proportional to the
    /// number of calls. The braces stand inside their line, and the first call is the deepest node
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task BracesAlongOneCallChainAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {

                                                                    C F(C c) => c;

                                                                    void M(C c)
                                                                    {
                                                                        c{{Repeat(size, static _ => "\n            .F(new C { })")}};
                                                                    }
                                                                }
                                                                """,
                                               1000).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an <c>else if</c> chain whose blocks stand on one line is analyzed in time proportional to the number of
    /// branches
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task BracesAlongAnElseIfChainAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {

                                                                    void M(int a)
                                                                    {
                                                                        if (a == 0) { a++; }{{Repeat(size, static _ => "\n        else if (a == 1) { a++; }")}}
                                                                    }
                                                                }
                                                                """,
                                               400).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that blocks nested in each other, each with a statement behind its opening brace, are
    /// analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task BracesOfNestedBlocksAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {

                                                                    void M(int a)
                                                                    {
                                                                        {{Repeat(size, static _ => "{ a++;\n")}}{{Repeat(size, static _ => "}\n")}}
                                                                    }
                                                                }
                                                                """,
                                               400).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Repeats a text built from the index of each repetition
    /// </summary>
    /// <param name="count">The number of repetitions</param>
    /// <param name="createText">Creates the text of one repetition from its index</param>
    /// <returns>The concatenated text</returns>
    private static string Repeat(int count, Func<int, string> createText)
    {
        return string.Concat(Enumerable.Range(0, count).Select(createText));
    }

    /// <summary>
    /// Parses the source of an input with the given line ending, on a thread with a stack of <see cref="ParserStackSize"/>, and
    /// asserts that it parses without a syntax error
    /// </summary>
    /// <param name="source">The source, with any line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The compilation of the parsed source</returns>
    private static CSharpCompilation Parse(string source, string endOfLine)
    {
        var text = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", endOfLine, StringComparison.Ordinal);
        SyntaxTree tree = null;
        ExceptionDispatchInfo parseException = null;

        var parser = new Thread(() =>
                                {
                                    try
                                    {
                                        tree = CSharpSyntaxTree.ParseText(text);
                                    }
                                    catch (Exception exception)
                                    {
                                        parseException = ExceptionDispatchInfo.Capture(exception);
                                    }
                                },
                                ParserStackSize);

        parser.Start();
        parser.Join();
        parseException?.Throw();

        var errors = tree.GetDiagnostics()
                         .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                         .ToList();

        Assert.IsEmpty(errors, $"The input must parse without a syntax error: {string.Join("; ", errors.Take(3))}.");

        return CSharpCompilation.Create("Test", [tree]);
    }

    /// <summary>
    /// Analyzes the syntax tree of the compilation and returns the identifiers of the reported diagnostics, analyzer
    /// exceptions included
    /// </summary>
    /// <param name="compilation">The compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The identifiers of the diagnostics</returns>
    private static async Task<List<string>> AnalyzeAsync(CSharpCompilation compilation, CancellationToken cancellationToken)
    {
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(new RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer()),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(compilation.SyntaxTrees.Single(), cancellationToken)
                                                        .ConfigureAwait(false);

        return diagnostics.Select(static diagnostic => diagnostic.Id)
                          .ToList();
    }

    /// <summary>
    /// Asserts, under each line ending, that the input of the base size and the input
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as large report the blank line below the brace of the class and
    /// nothing else, such as the AD0001 that reports an analyzer exception, and that the analysis of the large input takes no
    /// more than <see cref="MaximumCostRatio"/> times as long as the analysis of the base input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync(Func<int, string> createSource, int baseSize)
    {
        var cancellationToken = TestContext.CancellationToken;
        var largeSize = baseSize * LinearCostVerifier.GrowthFactor;
        var expected = new List<string>
                       {
                           RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId
                       };

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(createSource(baseSize), endOfLine);
            var largeInput = Parse(createSource(largeSize), endOfLine);

            Assert.AreSequenceEqual(expected,
                                    await AnalyzeAsync(baseInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the base input under {endingName} line endings.");
            Assert.AreSequenceEqual(expected,
                                    await AnalyzeAsync(largeInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the large input under {endingName} line endings.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {baseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "analysis",
                                                              MaximumCostRatio,
                                                              MaximumRounds,
                                                              1,
                                                              true,
                                                              () => AnalyzeAsync(baseInput, cancellationToken),
                                                              () => AnalyzeAsync(largeInput, cancellationToken))
                                    .ConfigureAwait(false);
        }
    }

    #endregion // Methods
}