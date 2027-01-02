using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using DeepSourceParser = Reihitsu.Formatter.Test.Helpers.DeepSourceParser;
using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Measures how the time an analyzer takes grows with its input, by the measuring policy of <see cref="LinearCostVerifier"/>,
/// for an analyzer that judges the syntax tree as a whole and for one that judges single nodes of it. Each input is parsed
/// before it is measured, so parsing it does not count. Every run gets a tree and a compilation that no run has read, so what an
/// analyzer or a helper keeps per tree or per symbol is computed in every measured run and not only in the first one
/// </summary>
internal static class AnalysisCostVerifier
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

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Writes a text several times
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="count">Number of times</param>
    /// <returns>The repeated text</returns>
    internal static string Repeat(string text, int count)
    {
        return string.Concat(Enumerable.Repeat(text, count));
    }

    /// <summary>
    /// Asserts, for an analyzer that registers a syntax-tree action, under each line ending, the number of diagnostics of the base input and of the input
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as large, and that the analysis of the large input takes no more than
    /// <see cref="MaximumCostRatio"/> times as long as the analysis of the base input
    /// </summary>
    /// <typeparam name="TAnalyzer">Analyzer that is measured</typeparam>
    /// <param name="testContext">Test context the times are written to</param>
    /// <param name="documentationMode">Whether the compiler parses documentation comments</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <param name="getExpectedCount">Gets the number of diagnostics of an input of the given size</param>
    /// <param name="readsSymbols">
    /// Whether the analyzer reads symbols, so the input is compiled against the framework and the
    /// analysis covers the actions on syntax nodes and symbols as well as those on the syntax tree. Every
    /// analysis then runs on a syntax tree and symbols that no analysis has seen before
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    internal static async Task AssertAnalysisGrowsLinearlyAsync<TAnalyzer>(TestContext testContext,
                                                                           DocumentationMode documentationMode,
                                                                           int baseSize,
                                                                           Func<int, string> createSource,
                                                                           Func<int, int> getExpectedCount,
                                                                           bool readsSymbols = false)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        await AssertAnalysisGrowsLinearlyAsync(testContext,
                                               documentationMode,
                                               baseSize,
                                               createSource,
                                               getExpectedCount,
                                               (parsedTree, cancellationToken) => AnalyzeAsync<TAnalyzer>(parsedTree,
                                                                                                          readsSymbols,
                                                                                                          null,
                                                                                                          readsSymbols
                                                                                                              ? GetAllDiagnosticsAsync
                                                                                                              : GetSyntaxTreeDiagnosticsAsync,
                                                                                                          cancellationToken)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts the same as <see cref="AssertAnalysisGrowsLinearlyAsync{TAnalyzer}(TestContext, DocumentationMode, int, Func{int, string}, Func{int, int}, bool)"/>
    /// for an analyzer that registers a syntax-node action
    /// </summary>
    /// <typeparam name="TAnalyzer">Analyzer that is measured</typeparam>
    /// <param name="testContext">Test context the times are written to</param>
    /// <param name="documentationMode">Whether the compiler parses documentation comments</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <param name="getExpectedCount">Gets the number of diagnostics of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    internal static async Task AssertNodeAnalysisGrowsLinearlyAsync<TAnalyzer>(TestContext testContext,
                                                                               DocumentationMode documentationMode,
                                                                               int baseSize,
                                                                               Func<int, string> createSource,
                                                                               Func<int, int> getExpectedCount)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        await AssertAnalysisGrowsLinearlyAsync(testContext,
                                               documentationMode,
                                               baseSize,
                                               createSource,
                                               getExpectedCount,
                                               (parsedTree, cancellationToken) => AnalyzeAsync<TAnalyzer>(parsedTree,
                                                                                                          false,
                                                                                                          null,
                                                                                                          GetSyntaxNodeDiagnosticsAsync,
                                                                                                          cancellationToken)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts the same as <see cref="AssertAnalysisGrowsLinearlyAsync{TAnalyzer}(TestContext, DocumentationMode, int, Func{int, string}, Func{int, int}, bool)"/>
    /// for an analyzer that reads symbols, in a project that the build marks as a test project
    /// </summary>
    /// <typeparam name="TAnalyzer">Analyzer that is measured</typeparam>
    /// <param name="testContext">Test context the times are written to</param>
    /// <param name="documentationMode">Whether the compiler parses documentation comments</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <param name="getExpectedCount">Gets the number of diagnostics of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    internal static async Task AssertTestProjectAnalysisGrowsLinearlyAsync<TAnalyzer>(TestContext testContext,
                                                                                      DocumentationMode documentationMode,
                                                                                      int baseSize,
                                                                                      Func<int, string> createSource,
                                                                                      Func<int, int> getExpectedCount)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var options = new AnalyzerOptions([], new TestProjectAnalyzerConfigOptionsProvider());

        await AssertAnalysisGrowsLinearlyAsync(testContext,
                                               documentationMode,
                                               baseSize,
                                               createSource,
                                               getExpectedCount,
                                               (parsedTree, cancellationToken) => AnalyzeAsync<TAnalyzer>(parsedTree,
                                                                                                          true,
                                                                                                          options,
                                                                                                          GetAllDiagnosticsAsync,
                                                                                                          cancellationToken)).ConfigureAwait(false);
    }

    /// <summary>
    /// Asserts the number of diagnostics and the growth of the time under each line ending
    /// </summary>
    /// <param name="testContext">Test context the times are written to</param>
    /// <param name="documentationMode">Whether the compiler parses documentation comments</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <param name="getExpectedCount">Gets the number of diagnostics of an input of the given size</param>
    /// <param name="analyze">Analyzes a new tree with the content of a parsed one and gets the number of reported diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertAnalysisGrowsLinearlyAsync(TestContext testContext,
                                                               DocumentationMode documentationMode,
                                                               int baseSize,
                                                               Func<int, string> createSource,
                                                               Func<int, int> getExpectedCount,
                                                               Func<SyntaxTree, CancellationToken, Task<int>> analyze)
    {
        var largeSize = baseSize * LinearCostVerifier.GrowthFactor;
        var cancellationToken = testContext.CancellationToken;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(createSource(baseSize), endOfLine, documentationMode, cancellationToken);
            var largeInput = Parse(createSource(largeSize), endOfLine, documentationMode, cancellationToken);

            Assert.AreEqual(getExpectedCount(baseSize),
                            await analyze(baseInput, cancellationToken).ConfigureAwait(false),
                            $"The number of diagnostics of the base input under {endingName} line endings.");
            Assert.AreEqual(getExpectedCount(largeSize),
                            await analyze(largeInput, cancellationToken).ConfigureAwait(false),
                            $"The number of diagnostics of the large input under {endingName} line endings.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(testContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {baseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "analysis",
                                                              new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                              () => analyze(baseInput, cancellationToken),
                                                              () => analyze(largeInput, cancellationToken))
                                    .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Parses a source by <see cref="DeepSourceParser"/>, because the large input of a caller may nest deeply
    /// </summary>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending of the parsed text</param>
    /// <param name="documentationMode">Whether the compiler parses documentation comments</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree</returns>
    private static SyntaxTree Parse(string source, string endOfLine, DocumentationMode documentationMode, CancellationToken cancellationToken)
    {
        var syntaxTree = DeepSourceParser.Parse(source.Replace("\n", endOfLine),
                                                new CSharpParseOptions(documentationMode: documentationMode),
                                                cancellationToken);

        Assert.IsEmpty(syntaxTree.GetDiagnostics(cancellationToken).Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));

        return syntaxTree;
    }

    /// <summary>
    /// Runs every action of an analyzer
    /// </summary>
    /// <param name="compilationWithAnalyzers">Compilation with the analyzer</param>
    /// <param name="syntaxTree">Syntax tree, the only one of the compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The reported diagnostics</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetAllDiagnosticsAsync(CompilationWithAnalyzers compilationWithAnalyzers,
                                                                                 SyntaxTree syntaxTree,
                                                                                 CancellationToken cancellationToken)
    {
        return await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Runs the syntax-tree actions of an analyzer
    /// </summary>
    /// <param name="compilationWithAnalyzers">Compilation with the analyzer</param>
    /// <param name="syntaxTree">Syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The reported diagnostics</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetSyntaxTreeDiagnosticsAsync(CompilationWithAnalyzers compilationWithAnalyzers,
                                                                                        SyntaxTree syntaxTree,
                                                                                        CancellationToken cancellationToken)
    {
        return await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(syntaxTree, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Runs the syntax-node actions of an analyzer
    /// </summary>
    /// <param name="compilationWithAnalyzers">Compilation with the analyzer</param>
    /// <param name="syntaxTree">Syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The reported diagnostics</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetSyntaxNodeDiagnosticsAsync(CompilationWithAnalyzers compilationWithAnalyzers,
                                                                                        SyntaxTree syntaxTree,
                                                                                        CancellationToken cancellationToken)
    {
        return await compilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilationWithAnalyzers.Compilation.GetSemanticModel(syntaxTree),
                                                                                  null,
                                                                                  cancellationToken)
                                             .ConfigureAwait(false);
    }

    /// <summary>
    /// Analyzes a new tree with the content of a parsed one and asserts that the analyzer reports nothing but its own diagnostic
    /// </summary>
    /// <typeparam name="TAnalyzer">Analyzer that is measured</typeparam>
    /// <param name="parsedTree">Parsed syntax tree, which is not analyzed itself</param>
    /// <param name="withReferences">Whether the compilation references the framework</param>
    /// <param name="options">Options the analyzer reads, or <see langword="null"/> for none</param>
    /// <param name="getDiagnostics">Runs the analyzer on the tree of a compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of reported diagnostics</returns>
    private static async Task<int> AnalyzeAsync<TAnalyzer>(SyntaxTree parsedTree,
                                                           bool withReferences,
                                                           AnalyzerOptions options,
                                                           Func<CompilationWithAnalyzers, SyntaxTree, CancellationToken, Task<ImmutableArray<Diagnostic>>> getDiagnostics,
                                                           CancellationToken cancellationToken)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var analyzer = new TAnalyzer();

        // Unlike WithRootAndOptions, which returns the same tree for the same root and options, this always creates a new tree
        var syntaxTree = CSharpSyntaxTree.Create((CSharpSyntaxNode)await parsedTree.GetRootAsync(cancellationToken).ConfigureAwait(false),
                                                 (CSharpParseOptions)parsedTree.Options);
        var compilationWithAnalyzers = new CompilationWithAnalyzers(CSharpCompilation.Create("Cost",
                                                                                             [syntaxTree],
                                                                                             withReferences ? HostMetadataReferences.Create() : []),
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(analyzer),
                                                                    new CompilationWithAnalyzersOptions(options, null, false, false));
        var diagnostics = await getDiagnostics(compilationWithAnalyzers, syntaxTree, cancellationToken).ConfigureAwait(false);
        var expectedId = analyzer.SupportedDiagnostics.Single().Id;

        Assert.IsTrue(diagnostics.All(diagnostic => diagnostic.Id == expectedId), $"Only {expectedId} may be reported.");

        return diagnostics.Length;
    }

    #endregion // Methods
}