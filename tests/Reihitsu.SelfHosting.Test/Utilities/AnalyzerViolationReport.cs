using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Reihitsu.SelfHosting.Test.Utilities;

/// <summary>
/// Runs one analyzer over a set of compilations and renders each source diagnostic it reports as one line naming the
/// file, the line, the rule, and the analyzer
/// </summary>
internal static class AnalyzerViolationReport
{
    #region Methods

    /// <summary>
    /// Runs the analyzer over every compilation without analyzer options and collects its violations
    /// </summary>
    /// <param name="analyzer">The analyzer to run</param>
    /// <param name="compilations">The compilations to analyze</param>
    /// <param name="solutionRoot">Root that the reported file paths are made relative to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>One line per violation, ordered by file and then by position, in the form <c>path:line [ID] (Analyzer) message</c></returns>
    internal static IReadOnlyList<string> Collect(DiagnosticAnalyzer analyzer,
                                                  IEnumerable<CSharpCompilation> compilations,
                                                  string solutionRoot,
                                                  CancellationToken cancellationToken)
    {
        return Collect(analyzer, compilations, _ => null, solutionRoot, cancellationToken);
    }

    /// <summary>
    /// Runs the analyzer over every compilation, each with the analyzer options given for it, and collects its violations
    /// </summary>
    /// <param name="analyzer">The analyzer to run</param>
    /// <param name="compilations">The compilations to analyze</param>
    /// <param name="getOptions">Gives the analyzer options of a compilation, or <see langword="null"/> for none</param>
    /// <param name="solutionRoot">Root that the reported file paths are made relative to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>One line per violation, ordered by file and then by position, in the form <c>path:line [ID] (Analyzer) message</c></returns>
    internal static IReadOnlyList<string> Collect(DiagnosticAnalyzer analyzer,
                                                  IEnumerable<CSharpCompilation> compilations,
                                                  Func<CSharpCompilation, AnalyzerOptions> getOptions,
                                                  string solutionRoot,
                                                  CancellationToken cancellationToken)
    {
        var analyzerName = analyzer.GetType().Name;
        var diagnostics = new List<Diagnostic>();

        foreach (var compilation in compilations)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var compilationWithAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create(analyzer), getOptions(compilation));

            diagnostics.AddRange(compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken)
                                                         .GetAwaiter()
                                                         .GetResult()
                                                         .Where(diagnostic => diagnostic.Location.SourceTree != null));
        }

        return Render(diagnostics, analyzerName, solutionRoot);
    }

    /// <summary>
    /// Runs every given analyzer over every compilation in one analysis pass per compilation, each with the analyzer
    /// options given for it, and collects the violations of each analyzer; one pass binds each compilation once for all
    /// analyzers instead of once per analyzer. A diagnostic suppressed in source, such as by <c>#pragma warning disable</c>,
    /// is not a violation, as it is not for <see cref="CompilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(CancellationToken)"/>
    /// </summary>
    /// <param name="analyzers">The analyzers to run</param>
    /// <param name="compilations">The compilations to analyze</param>
    /// <param name="getOptions">Gives the analyzer options of a compilation, or <see langword="null"/> for none</param>
    /// <param name="solutionRoot">Root that the reported file paths are made relative to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The violations of each analyzer, by analyzer type name, each list in the form <see cref="Collect(DiagnosticAnalyzer, IEnumerable{CSharpCompilation}, Func{CSharpCompilation, AnalyzerOptions}, string, CancellationToken)"/> returns</returns>
    internal static IReadOnlyDictionary<string, IReadOnlyList<string>> CollectAll(ImmutableArray<DiagnosticAnalyzer> analyzers,
                                                                                  IEnumerable<CSharpCompilation> compilations,
                                                                                  Func<CSharpCompilation, AnalyzerOptions> getOptions,
                                                                                  string solutionRoot,
                                                                                  CancellationToken cancellationToken)
    {
        var diagnosticsByAnalyzer = analyzers.ToDictionary(analyzer => analyzer, _ => new List<Diagnostic>());

        foreach (var compilation in compilations)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var options = new CompilationWithAnalyzersOptions(getOptions(compilation), null, true, false);
            var result = compilation.WithAnalyzers(analyzers, options)
                                    .GetAnalysisResultAsync(cancellationToken)
                                    .GetAwaiter()
                                    .GetResult();

            foreach (var analyzer in analyzers)
            {
                diagnosticsByAnalyzer[analyzer].AddRange(result.GetAllDiagnostics(analyzer)
                                                               .Where(diagnostic => diagnostic.Location.SourceTree != null
                                                                                    && diagnostic.IsSuppressed == false));
            }
        }

        return diagnosticsByAnalyzer.ToDictionary(pair => pair.Key.GetType().Name,
                                                  pair => (IReadOnlyList<string>)Render(pair.Value, pair.Key.GetType().Name, solutionRoot),
                                                  StringComparer.Ordinal);
    }

    /// <summary>
    /// Orders diagnostics by file and position and renders each as a report line
    /// </summary>
    /// <param name="diagnostics">Diagnostics with a source location</param>
    /// <param name="analyzerName">Name of the analyzer that reported them</param>
    /// <param name="solutionRoot">Root that the file paths are made relative to</param>
    /// <returns>The report lines</returns>
    private static List<string> Render(IEnumerable<Diagnostic> diagnostics, string analyzerName, string solutionRoot)
    {
        return diagnostics.OrderBy(diagnostic => diagnostic.Location.SourceTree.FilePath, StringComparer.OrdinalIgnoreCase)
                          .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
                          .Select(diagnostic => Describe(diagnostic, analyzerName, solutionRoot))
                          .ToList();
    }

    /// <summary>
    /// Renders one diagnostic as a report line
    /// </summary>
    /// <param name="diagnostic">Diagnostic with a source location</param>
    /// <param name="analyzerName">Name of the analyzer that reported it</param>
    /// <param name="solutionRoot">Root that the file path is made relative to</param>
    /// <returns>The report line</returns>
    private static string Describe(Diagnostic diagnostic, string analyzerName, string solutionRoot)
    {
        var relativePath = Path.GetRelativePath(solutionRoot, diagnostic.Location.SourceTree.FilePath);
        var lineNumber = diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;

        return $"{relativePath}:{lineNumber} [{diagnostic.Id}] ({analyzerName}) {diagnostic.GetMessage()}";
    }

    #endregion // Methods
}