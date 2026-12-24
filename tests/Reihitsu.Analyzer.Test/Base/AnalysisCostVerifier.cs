using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Measures how the time an analyzer takes grows with its input, by the measuring policy of <see cref="LinearCostVerifier"/>.
/// Each input is parsed before it is measured, so parsing it does not count. An analyzer that reads symbols gets a new syntax
/// tree for every analysis, so what it keeps per tree or per symbol is collected within the measured time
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
    /// Asserts, under each line ending, the number of diagnostics of the base input and of the input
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
        var largeSize = baseSize * LinearCostVerifier.GrowthFactor;
        var cancellationToken = testContext.CancellationToken;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(createSource(baseSize), endOfLine, documentationMode, readsSymbols);
            var largeInput = Parse(createSource(largeSize), endOfLine, documentationMode, readsSymbols);

            Assert.AreEqual(getExpectedCount(baseSize),
                            await AnalyzeAsync<TAnalyzer>(baseInput, readsSymbols, cancellationToken).ConfigureAwait(false),
                            $"The number of diagnostics of the base input under {endingName} line endings.");
            Assert.AreEqual(getExpectedCount(largeSize),
                            await AnalyzeAsync<TAnalyzer>(largeInput, readsSymbols, cancellationToken).ConfigureAwait(false),
                            $"The number of diagnostics of the large input under {endingName} line endings.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(testContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {baseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "analysis",
                                                              MaximumCostRatio,
                                                              MaximumRounds,
                                                              1,
                                                              true,
                                                              () => AnalyzeAsync<TAnalyzer>(baseInput, readsSymbols, cancellationToken),
                                                              () => AnalyzeAsync<TAnalyzer>(largeInput, readsSymbols, cancellationToken))
                                    .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Parses a source and creates a compilation of it
    /// </summary>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending of the parsed text</param>
    /// <param name="documentationMode">Whether the compiler parses documentation comments</param>
    /// <param name="withReferences">Whether the compilation references the framework</param>
    /// <returns>The compilation</returns>
    private static CSharpCompilation Parse(string source, string endOfLine, DocumentationMode documentationMode, bool withReferences)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source.Replace("\n", endOfLine), new CSharpParseOptions(documentationMode: documentationMode));

        Assert.IsEmpty(syntaxTree.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));

        return CSharpCompilation.Create("Cost", [syntaxTree], withReferences ? HostMetadataReferences.Create() : []);
    }

    /// <summary>
    /// Creates a compilation with a copy of the syntax tree. The copy is another tree with other symbols, so nothing an
    /// analyzer has stored for the original applies to it. It shares the parsed text, so creating it does not parse again
    /// </summary>
    /// <param name="compilation">Compilation with one syntax tree</param>
    /// <returns>The compilation with the copy</returns>
    private static CSharpCompilation ReplaceTreeWithCopy(CSharpCompilation compilation)
    {
        var syntaxTree = compilation.SyntaxTrees.Single();
        var copy = syntaxTree.WithFilePath("Copy.cs");

        Assert.AreNotSame(syntaxTree, copy);

        return compilation.ReplaceSyntaxTree(syntaxTree, copy);
    }

    /// <summary>
    /// Analyzes the tree of a compilation and asserts that the analyzer reports nothing but its own diagnostic
    /// </summary>
    /// <typeparam name="TAnalyzer">Analyzer that is measured</typeparam>
    /// <param name="compilation">Compilation with one syntax tree</param>
    /// <param name="readsSymbols">Whether the actions on syntax nodes and symbols run as well</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of reported diagnostics</returns>
    private static async Task<int> AnalyzeAsync<TAnalyzer>(CSharpCompilation compilation, bool readsSymbols, CancellationToken cancellationToken)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        if (readsSymbols)
        {
            compilation = ReplaceTreeWithCopy(compilation);
        }

        var analyzer = new TAnalyzer();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(analyzer),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = readsSymbols
                              ? await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(false)
                              : await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(compilation.SyntaxTrees.Single(), cancellationToken)
                                                              .ConfigureAwait(false);
        var expectedId = analyzer.SupportedDiagnostics.Single().Id;

        Assert.IsTrue(diagnostics.All(diagnostic => diagnostic.Id == expectedId), $"Only {expectedId} may be reported.");

        return diagnostics.Length;
    }

    #endregion // Methods
}