using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Verifying analyzer and code fixers
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
public abstract class AnalyzerTestsBase<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    #region Properties

    /// <summary>
    /// The message format that the analyzer under test publishes for its rule, the text its diagnostics are reported
    /// with
    /// </summary>
    protected static string MessageFormat => ((DiagnosticAnalyzerBase)(DiagnosticAnalyzer)new TAnalyzer()).MessageFormat;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates a <see cref="DiagnosticResult"/> representing an expected diagnostic for the <em>single</em>
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <returns>A <see cref="DiagnosticResult"/> initialized using the single descriptor supported by the analyzer</returns>
    protected static DiagnosticResult Diagnostic(string diagnosticId)
    {
        return CSharpAnalyzerVerifier<TAnalyzer, DefaultVerifier>.Diagnostic(diagnosticId);
    }

    /// <summary>
    /// Creation of multiple diagnostics with <see cref="DiagnosticLocationOptions.InterpretAsMarkupKey"/>
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="message">Message</param>
    /// <param name="count">Count</param>
    /// <returns>Diagnostics</returns>
    protected static DiagnosticResult[] Diagnostics(string diagnosticId, string message, int count = 1)
    {
        return Diagnostics(diagnosticId, _ => message, count);
    }

    /// <summary>
    /// Creation of multiple diagnostics with <see cref="DiagnosticLocationOptions.InterpretAsMarkupKey"/>
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="messageProvider">Message provider</param>
    /// <param name="count">Count</param>
    /// <returns>Diagnostics</returns>
    protected static DiagnosticResult[] Diagnostics(string diagnosticId, Func<int, string> messageProvider, int count = 1)
    {
        var diagnostics = new DiagnosticResult[count];

        for (var index = 0; index < count; index++)
        {
            diagnostics[index] = Diagnostic(diagnosticId).WithLocation(index, DiagnosticLocationOptions.InterpretAsMarkupKey)
                                                         .WithMessage(messageProvider(index));
        }

        return diagnostics;
    }

    /// <summary>
    /// Replaces the whitespace markers that spec examples use with the characters they stand for: <c>→</c> marks a
    /// tab and <c>·</c> a space, so whitespace at the end of a line stays visible in the test source
    /// </summary>
    /// <param name="text">Text with whitespace markers</param>
    /// <returns>The text with tabs and spaces in place of the markers</returns>
    protected static string ExpandWhitespaceMarkers(string text)
    {
        return text.Replace('→', '\t')
                   .Replace('·', ' ');
    }

    /// <summary>
    /// Verifies the analyzer produces the specified diagnostics for the given source text
    /// </summary>
    /// <param name="source">The source text to test, which may include markup syntax</param>
    /// <param name="expected">The expected diagnostics. These diagnostics are in addition to any diagnostics defined in markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task Verify(string source, params DiagnosticResult[] expected)
    {
        await Verify(source, null, expected);
    }

    /// <summary>
    /// Verifies the analyzer produces the specified diagnostics for the given source text
    /// </summary>
    /// <param name="source">The source text to test, which may include markup syntax</param>
    /// <param name="onConfigure">Additional configuration of the test</param>
    /// <param name="expected">The expected diagnostics. These diagnostics are in addition to any diagnostics defined in markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task Verify(string source, Action<CSharpAnalyzerVerifierTest<TAnalyzer>> onConfigure, params DiagnosticResult[] expected)
    {
        var test = new CSharpAnalyzerVerifierTest<TAnalyzer>
                   {
                       TestCode = source,
                       ReferenceAssemblies = TestReferenceAssemblies.Value
                   };

        if (expected != null)
        {
            test.ExpectedDiagnostics.AddRange(expected);
        }

        onConfigure?.Invoke(test);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>
    /// Verifies that another analyzer reports nothing on a source
    /// </summary>
    /// <typeparam name="TOther">The other analyzer</typeparam>
    /// <param name="source">The source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyIsCleanAsync<TOther>(string source)
        where TOther : DiagnosticAnalyzer, new()
    {
        var test = new CSharpAnalyzerVerifierTest<TOther>
                   {
                       TestCode = source,
                       ReferenceAssemblies = TestReferenceAssemblies.Value
                   };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>
    /// Verifies the analyzer reports exactly the diagnostics marked in the source when the source is parsed with the given
    /// preprocessor symbols defined, which selects the build configuration the analyzer judges
    /// </summary>
    /// <param name="source">The source text to test, which may include markup syntax</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyWithPreprocessorSymbols(string source, params string[] preprocessorSymbols)
    {
        await Verify(source,
                     test => test.SolutionTransforms.Add((solution,
                                                          projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                            ? solution.WithProjectParseOptions(projectId,
                                                                                                               parseOptions.WithPreprocessorSymbols(preprocessorSymbols))
                                                                            : solution));
    }

    /// <summary>
    /// Verifies that exactly the diagnostics marked in the source are reported in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyInEveryDocumentationMode(string source)
    {
        await VerifyInDocumentationModes(source, DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose);
    }

    /// <summary>
    /// Verifies that exactly the diagnostics marked in the source are reported in the documentation modes that parse documentation
    /// comments, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyInParsingDocumentationModes(string source)
    {
        await VerifyInDocumentationModes(source, DocumentationMode.Parse, DocumentationMode.Diagnose);
    }

    /// <summary>
    /// Applies <see cref="DocumentationMode.None"/> to the test project parse options
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    protected static Solution ApplyDocumentationModeNoneToTestProject(Solution solution, ProjectId projectId)
    {
        var project = solution.GetProject(projectId);

        if (project?.ParseOptions is CSharpParseOptions parseOptions)
        {
            solution = solution.WithProjectParseOptions(projectId, parseOptions.WithDocumentationMode(DocumentationMode.None));
        }

        return solution;
    }

    /// <summary>
    /// Applies the given documentation mode to the test project parse options
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <param name="documentationMode">Documentation mode</param>
    /// <returns>Solution</returns>
    protected static Solution ApplyDocumentationModeToTestProject(Solution solution, ProjectId projectId, DocumentationMode documentationMode)
    {
        return solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                   ? solution.WithProjectParseOptions(projectId, parseOptions.WithDocumentationMode(documentationMode))
                   : solution;
    }

    /// <summary>
    /// Applies <see cref="DocumentationMode.Parse"/> to the test project parse options
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    protected static Solution ApplyDocumentationModeParseToTestProject(Solution solution, ProjectId projectId)
    {
        var project = solution.GetProject(projectId);

        if (project?.ParseOptions is CSharpParseOptions parseOptions)
        {
            solution = solution.WithProjectParseOptions(projectId, parseOptions.WithDocumentationMode(DocumentationMode.Parse));
        }

        return solution;
    }

    /// <summary>
    /// Creates a transform that lets the test project resolve the files that <c>&lt;include&gt;</c> elements of
    /// documentation comments name, from the given contents instead of from disk
    /// </summary>
    /// <param name="path">Path the <c>&lt;include&gt;</c> element names</param>
    /// <param name="content">Content of the file</param>
    /// <returns>Transform to add to the test's solution transforms</returns>
    protected static Func<Solution, ProjectId, Solution> CreateIncludedDocumentationTransform(string path, string content)
    {
        var resolver = new InMemoryXmlReferenceResolver(new Dictionary<string, string>
                                                        {
                                                            [path] = content
                                                        });

        return (solution, projectId) => solution.GetProject(projectId)?.CompilationOptions is CompilationOptions compilationOptions
                                            ? solution.WithProjectCompilationOptions(projectId, compilationOptions.WithXmlReferenceResolver(resolver))
                                            : solution;
    }

    /// <summary>
    /// Enables unsafe code for the test project, so sources using <see langword="unsafe"/> or
    /// <see langword="fixed"/> compile
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    protected static Solution ApplyAllowUnsafeToTestProject(Solution solution, ProjectId projectId)
    {
        return solution.GetProject(projectId)?.CompilationOptions is CSharpCompilationOptions compilationOptions
                   ? solution.WithProjectCompilationOptions(projectId, compilationOptions.WithAllowUnsafe(true))
                   : solution;
    }

    /// <summary>
    /// Creates a transform that compiles the test project with the given language version
    /// </summary>
    /// <param name="languageVersion">Language version</param>
    /// <returns>Transform to add to the test's solution transforms</returns>
    protected static Func<Solution, ProjectId, Solution> CreateLanguageVersionTransform(LanguageVersion languageVersion)
    {
        return (solution, projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                            ? solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion))
                                            : solution;
    }

    /// <summary>
    /// Verifies that exactly the diagnostics marked in the source are reported in each of the documentation modes, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="documentationModes">The documentation modes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInDocumentationModes(string source, params DocumentationMode[] documentationModes)
    {
        foreach (var documentationMode in documentationModes)
        {
            foreach (var endOfLine in new[] { "\n", "\r\n" })
            {
                await Verify(source.Replace("\r\n", "\n").Replace("\n", endOfLine),
                             test => test.SolutionTransforms.Add((solution,
                                                                  projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                    projectId,
                                                                                                                    documentationMode)));
            }
        }
    }

    #endregion // Methods
}