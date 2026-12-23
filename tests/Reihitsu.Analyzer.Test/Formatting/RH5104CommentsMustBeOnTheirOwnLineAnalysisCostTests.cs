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
/// Regression tests for the time <see cref="RH5104CommentsMustBeOnTheirOwnLineAnalyzer"/> takes to analyze a document. Every test
/// builds one input of a base size and one eight times as large along one axis — the lines of one comment, the number of
/// comments, or the depth of the expression behind a comment — asserts the diagnostics of both, and compares the time their
/// analysis takes, as <see cref="LinearCostVerifier"/> describes. Each input is parsed before it is measured
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests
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
    /// The stack size of the thread that parses an input. Roslyn's parser recurses once per nesting level and reports CS8078
    /// when the stack runs short; how much stack a level takes depends on the JIT tier of the parser's code, and a thread
    /// pool thread has too little for a deep input, so the parse runs on a thread with a stack far larger than
    /// any input needs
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
    /// Verifies that a run of many <c>///</c> lines that starts behind a statement and documents nothing is analyzed in time
    /// proportional to the number of lines
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    public async Task ALongRunOfDocumentationCommentLinesBehindCodeIsAnalyzedInLinearTime(DocumentationMode documentationMode)
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M()
                                                                    {
                                                                        M(); /// first
                                                                {{Repeat(size, static _ => "/// x\n")}}        M();
                                                                    }
                                                                }
                                                                """,
                                               500,
                                               documentationMode,
                                               static _ => 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many statements, each with a <c>///</c> comment behind it that documents nothing, are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    public async Task ManyDocumentationCommentsBehindStatementsAreAnalyzedInLinearTime(DocumentationMode documentationMode)
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M()
                                                                    {
                                                                {{Repeat(size, static _ => "M(); /// x\n")}}    }
                                                                }
                                                                """,
                                               500,
                                               documentationMode,
                                               static size => size).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many <c>/** */</c> comments in front of one declaration on its line are analyzed in time proportional to
    /// their number
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    public async Task ManyDelimitedDocumentationCommentsInFrontOfOneDeclarationAreAnalyzedInLinearTime(DocumentationMode documentationMode)
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    {{Repeat(size, static _ => "/** c */ ")}} int _a;
                                                                    void M() { } /// last
                                                                }
                                                                """,
                                               1000,
                                               documentationMode,
                                               static _ => 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment in front of a deep chain of calls is analyzed in time proportional to the depth
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    public async Task ACommentInFrontOfADeepExpressionIsAnalyzedInLinearTime(DocumentationMode documentationMode)
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    C N()
                                                                    {
                                                                        return /** c */ N(){{Repeat(size, static _ => ".N()")}};
                                                                    }
                                                                }
                                                                """,
                                               400,
                                               documentationMode,
                                               static _ => 1).ConfigureAwait(false);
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
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>The compilation of the parsed source</returns>
    private static CSharpCompilation Parse(string source, string endOfLine, DocumentationMode documentationMode)
    {
        var options = new CSharpParseOptions(LanguageVersion.Latest, documentationMode);
        var text = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", endOfLine, StringComparison.Ordinal);
        SyntaxTree tree = null;
        ExceptionDispatchInfo parseException = null;

        var parser = new Thread(() =>
                                {
                                    try
                                    {
                                        tree = CSharpSyntaxTree.ParseText(text, options);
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
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(new RH5104CommentsMustBeOnTheirOwnLineAnalyzer()),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(compilation.SyntaxTrees.Single(), cancellationToken)
                                                        .ConfigureAwait(false);

        return diagnostics.Select(static diagnostic => diagnostic.Id)
                          .ToList();
    }

    /// <summary>
    /// Asserts that the compilation reports the expected number of RH5104 diagnostics and no other diagnostic. The failure
    /// message names the counts, not the diagnostics, because an input can report thousands of them
    /// </summary>
    /// <param name="compilation">The compilation</param>
    /// <param name="expectedCount">The expected number of RH5104 diagnostics</param>
    /// <param name="message">Message of a failure</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertDiagnosticsAsync(CSharpCompilation compilation,
                                                     int expectedCount,
                                                     string message,
                                                     CancellationToken cancellationToken)
    {
        var diagnosticIds = await AnalyzeAsync(compilation, cancellationToken).ConfigureAwait(false);
        var reportedCount = diagnosticIds.Count(static id => id == RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId);

        Assert.AreEqual(expectedCount, reportedCount, message);
        Assert.IsEmpty(diagnosticIds.Where(static id => id != RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId),
                       $"{message} Another diagnostic was reported.");
    }

    /// <summary>
    /// Asserts, under each line ending, that the input of the base size and the input
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as large report the expected number of RH5104 diagnostics and no
    /// other diagnostic, such as the AD0001 that reports an analyzer exception, and that the analysis of the large input takes
    /// no more than <see cref="MaximumCostRatio"/> times as long as the analysis of the base input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="documentationMode">Documentation mode of the syntax trees</param>
    /// <param name="getExpectedCount">Returns the number of RH5104 diagnostics of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync(Func<int, string> createSource,
                                                        int baseSize,
                                                        DocumentationMode documentationMode,
                                                        Func<int, int> getExpectedCount)
    {
        var cancellationToken = TestContext.CancellationToken;
        var largeSize = baseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(createSource(baseSize), endOfLine, documentationMode);
            var largeInput = Parse(createSource(largeSize), endOfLine, documentationMode);

            await AssertDiagnosticsAsync(baseInput,
                                         getExpectedCount(baseSize),
                                         $"The diagnostics of the base input under {endingName} line endings.",
                                         cancellationToken).ConfigureAwait(false);
            await AssertDiagnosticsAsync(largeInput,
                                         getExpectedCount(largeSize),
                                         $"The diagnostics of the large input under {endingName} line endings.",
                                         cancellationToken).ConfigureAwait(false);

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {baseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "analysis",
                                                              MaximumCostRatio,
                                                              MaximumRounds,
                                                              1,
                                                              false,
                                                              () => AnalyzeAsync(baseInput, cancellationToken),
                                                              () => AnalyzeAsync(largeInput, cancellationToken))
                                    .ConfigureAwait(false);
        }
    }

    #endregion // Methods
}