using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// Runs the code-fix surface over a single fixture under a single line ending, collects the diagnostics of a single fixture
/// under a single line ending without a code fix, and compiles a single fixture on its own, without an analyzer or a code fix
/// </summary>
public static class FixtureRunner
{
    #region Constants

    /// <summary>
    /// The diagnostic ID Roslyn reports when an analyzer throws instead of completing
    /// </summary>
    private const string AnalyzerFailureDiagnosticId = "AD0001";

    /// <summary>
    /// Global analyzer-config content that disables both tree-level arms of Roslyn's own generated-code
    /// heuristic: the file-name pattern (<c>*.g.cs</c>, <c>*.designer.cs</c>, …) and the leading
    /// <c>&lt;auto-generated&gt;</c> comment. Every fixture is now named after its real on-disk path (see
    /// <see cref="CreateDocument"/>), and without this override a fixture matching either signal would be
    /// silently skipped by every rule that opts out of generated-code analysis — exactly the "silently skipped
    /// fixture is indistinguishable from a fixture that reports nothing" failure this runner exists to avoid.
    /// It does not reach Roslyn's separate, symbol-level <c>[GeneratedCode]</c>-attribute check, which is
    /// independent of the tree and was already unaffected by fixture naming before this override existed
    /// </summary>
    private const string DisableGeneratedCodeHeuristicConfig = "is_global = true\ngenerated_code = false\n";

    /// <summary>
    /// Placeholder path for the analyzer-config document. Roslyn requires an absolute path to parse an
    /// analyzer-config document, but a global config applies to every tree in the project regardless of location,
    /// so the path itself carries no meaning beyond satisfying that requirement
    /// </summary>
    private const string AnalyzerConfigPath = "/fixture-project/.globalconfig";

    /// <summary>
    /// File name by which the analyzers recognize the Reihitsu configuration file among a project's additional files, and the
    /// path a diagnostic located in that file names. The analyzer assembly keeps its own constant internal
    /// </summary>
    private const string ConfigurationFileName = "reihitsu.json";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Analyzes the fixture and applies the resolved code fix in a project without a Reihitsu configuration file;
    /// <see cref="RunWithConfigurationAsync"/> states how the run proceeds
    /// </summary>
    /// <param name="target">Analyzer and code fix provider the diagnostic ID resolved to</param>
    /// <param name="source">Fixture source</param>
    /// <param name="lineEnding">Line ending the fixture is normalized to before it is analyzed</param>
    /// <param name="maximumIterations">Maximum number of code actions applied before the run is abandoned</param>
    /// <param name="fixturePath">The fixture's on-disk relative path, forward-slash separated</param>
    /// <param name="languageVersion">C# language version of every parse and compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The observations of this fixture and line-ending arm</returns>
    public static Task<FixtureRunResult> RunAsync(CodeFixTarget target,
                                                  string source,
                                                  string lineEnding,
                                                  int maximumIterations,
                                                  string fixturePath,
                                                  LanguageVersion languageVersion,
                                                  CancellationToken cancellationToken = default)
    {
        return RunWithConfigurationAsync(target, source, lineEnding, maximumIterations, fixturePath, languageVersion, null, cancellationToken);
    }

    /// <summary>
    /// Analyzes the fixture and applies the resolved code fix until the diagnostic is no longer reported or the
    /// iteration cap is reached. Convergence is decided by the diagnostic disappearing, not by two consecutive
    /// passes producing the same text: a fixture carrying several occurrences legitimately changes on every
    /// iteration while still converging. A fix that replaces the analyzed document's identity (for example a
    /// rename) is followed into the next iteration under its new path, and counts as progress on its own even
    /// when the text is unchanged, so a rename-only fix converges instead of being mistaken for an ineffective one. Each
    /// iteration fixes the first diagnostic in source order the provider offers an action for, so a diagnostic whose fix is
    /// withheld does not hide a later one, and the run ends as <see cref="FixtureOutcome.NoFixOffered"/> once only
    /// diagnostics without an offered action are left
    /// </summary>
    /// <param name="target">Analyzer and code fix provider the diagnostic ID resolved to</param>
    /// <param name="source">Fixture source</param>
    /// <param name="lineEnding">Line ending the fixture is normalized to before it is analyzed</param>
    /// <param name="maximumIterations">Maximum number of code actions applied before the run is abandoned</param>
    /// <param name="fixturePath">
    /// The fixture's on-disk relative path, forward-slash separated. Used both as the
    /// document identity the first iteration analyzes and to identify the fixture in tooling-failure messages
    /// </param>
    /// <param name="languageVersion">
    /// C# language version of every parse and compilation: the check whether the fixture parses, the project in which the analyzer
    /// reports and the code fix runs, and the compile check of each fix result
    /// </param>
    /// <param name="configurationText">Text of the Reihitsu configuration file the project carries as an additional file, or <see langword="null"/> for a project without one</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The observations of this fixture and line-ending arm</returns>
    public static async Task<FixtureRunResult> RunWithConfigurationAsync(CodeFixTarget target,
                                                                         string source,
                                                                         string lineEnding,
                                                                         int maximumIterations,
                                                                         string fixturePath,
                                                                         LanguageVersion languageVersion,
                                                                         string configurationText,
                                                                         CancellationToken cancellationToken = default)
    {
        var normalized = FixtureLineEndings.Normalize(source, lineEnding);

        if (HasSyntaxErrors(normalized, languageVersion, cancellationToken))
        {
            return Create(FixtureOutcome.ParseError, 0, 0, normalized, normalized, lineEnding, fixturePath);
        }

        var originalErrors = await GetCompileErrorsAsync(normalized, fixturePath, languageVersion, cancellationToken).ConfigureAwait(false);
        var state = (Current: normalized, DocumentPath: fixturePath, Iterations: 0, RegisteredActions: 0);

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var iteration = await RunIterationAsync(target,
                                                    normalized,
                                                    lineEnding,
                                                    maximumIterations,
                                                    fixturePath,
                                                    languageVersion,
                                                    configurationText,
                                                    state,
                                                    cancellationToken).ConfigureAwait(false);

            if (iteration.TerminalResult != null)
            {
                return iteration.TerminalResult;
            }

            state.RegisteredActions = iteration.RegisteredActions;
            state.Iterations++;

            var madeProgress = string.Equals(iteration.AppliedSource, state.Current, StringComparison.Ordinal) == false
                               || string.Equals(iteration.AppliedDocumentPath, state.DocumentPath, StringComparison.Ordinal) == false;

            if (madeProgress == false)
            {
                // The action produced no textual or document-identity change, so another iteration would repeat
                // it forever. This is reported apart from the cap: an ineffective fix is a defect in the rule, a
                // cap is not.
                return Create(FixtureOutcome.NoProgress,
                              state.Iterations,
                              state.RegisteredActions,
                              normalized,
                              state.Current,
                              lineEnding,
                              state.DocumentPath);
            }

            state.Current = iteration.AppliedSource;
            state.DocumentPath = iteration.AppliedDocumentPath;

            // A fix result is invalid when it parses or compiles worse than the fixture: it carries an error ID the fixture
            // did not have. The fixture parses, so every parse error of the result counts as new. Messages are not compared,
            // because a rename rewrites the symbol names they show, so an ID the fixture already had never counts as new
            var resultErrors = await GetCompileErrorsAsync(state.Current, state.DocumentPath, languageVersion, cancellationToken).ConfigureAwait(false);

            if (resultErrors.IsSubsetOf(originalErrors) == false)
            {
                return Create(FixtureOutcome.InvalidResult,
                              state.Iterations,
                              state.RegisteredActions,
                              normalized,
                              state.Current,
                              lineEnding,
                              state.DocumentPath);
            }
        }
    }

    /// <summary>
    /// Collects every diagnostic of the requested ID in a project without a Reihitsu configuration file;
    /// <see cref="CollectDiagnosticsWithConfigurationAsync"/> states how the fixture is analyzed
    /// </summary>
    /// <param name="analyzers">Analyzers that report the diagnostic</param>
    /// <param name="diagnosticId">Diagnostic ID to collect</param>
    /// <param name="source">Fixture source</param>
    /// <param name="lineEnding">Line ending the fixture is normalized to before it is analyzed</param>
    /// <param name="fixturePath">The fixture's on-disk relative path, forward-slash separated</param>
    /// <param name="languageVersion">C# language version of the parse check and of the project the analyzers report in</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The outcome of this fixture and line-ending arm and the diagnostics of the requested ID in source order</returns>
    public static Task<FixtureDiagnosticsResult> CollectDiagnosticsAsync(ImmutableArray<DiagnosticAnalyzer> analyzers,
                                                                         string diagnosticId,
                                                                         string source,
                                                                         string lineEnding,
                                                                         string fixturePath,
                                                                         LanguageVersion languageVersion,
                                                                         CancellationToken cancellationToken = default)
    {
        return CollectDiagnosticsWithConfigurationAsync(analyzers, diagnosticId, source, lineEnding, fixturePath, languageVersion, null, cancellationToken);
    }

    /// <summary>
    /// Analyzes the fixture once and collects every diagnostic of the requested ID, without a code fix provider, in the same
    /// ad-hoc project and under the same parse check the code-fix run uses. An analyzer that threw (AD0001) makes the
    /// fixture an analyzer failure rather than a fixture without a diagnostic, and a fixture that does not parse is a parse
    /// error before any analyzer runs
    /// </summary>
    /// <param name="analyzers">Analyzers that report the diagnostic</param>
    /// <param name="diagnosticId">Diagnostic ID to collect</param>
    /// <param name="source">Fixture source</param>
    /// <param name="lineEnding">Line ending the fixture is normalized to before it is analyzed</param>
    /// <param name="fixturePath">The fixture's on-disk relative path, forward-slash separated, which every diagnostic located in the fixture names</param>
    /// <param name="languageVersion">C# language version of the parse check and of the project the analyzers report in</param>
    /// <param name="configurationText">Text of the Reihitsu configuration file the project carries as an additional file, or <see langword="null"/> for a project without one</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The outcome of this fixture and line-ending arm and the diagnostics of the requested ID in source order</returns>
    public static async Task<FixtureDiagnosticsResult> CollectDiagnosticsWithConfigurationAsync(ImmutableArray<DiagnosticAnalyzer> analyzers,
                                                                                                string diagnosticId,
                                                                                                string source,
                                                                                                string lineEnding,
                                                                                                string fixturePath,
                                                                                                LanguageVersion languageVersion,
                                                                                                string configurationText,
                                                                                                CancellationToken cancellationToken = default)
    {
        var normalized = FixtureLineEndings.Normalize(source, lineEnding);

        if (HasSyntaxErrors(normalized, languageVersion, cancellationToken))
        {
            return new FixtureDiagnosticsResult(FixtureOutcome.ParseError, []);
        }

        using (var workspace = new AdhocWorkspace())
        {
            var (document, _, _) = CreateDocument(workspace, normalized, fixturePath, languageVersion, configurationText);

            var reported = await AnalyzeAsync(document, analyzers, diagnosticId, cancellationToken).ConfigureAwait(false);

            if (reported.Any(diagnostic => diagnostic.Id == AnalyzerFailureDiagnosticId))
            {
                return new FixtureDiagnosticsResult(FixtureOutcome.AnalyzerFailure, []);
            }

            var diagnostics = SelectDiagnostics(reported, diagnosticId);

            return new FixtureDiagnosticsResult(diagnostics.IsEmpty ? FixtureOutcome.NoDiagnostic : FixtureOutcome.Reported, diagnostics);
        }
    }

    /// <summary>
    /// Determines whether the provided source contains syntax errors
    /// </summary>
    /// <param name="source">Source to parse</param>
    /// <param name="languageVersion">C# language version the source is parsed for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when the source does not parse cleanly; otherwise, <see langword="false"/></returns>
    public static bool HasSyntaxErrors(string source, LanguageVersion languageVersion, CancellationToken cancellationToken = default)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source,
                                                    new CSharpParseOptions(languageVersion),
                                                    cancellationToken: cancellationToken);

        return syntaxTree.GetDiagnostics(cancellationToken).Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Compiles the source as a library in the ad-hoc project the analyzer and the code fix run in and returns its errors,
    /// parse errors included, in source order. A library needs no entry point, so a fixture of type declarations compiles,
    /// and a fixture of top-level statements reports CS8805. Warnings and other lower severities are left out
    /// </summary>
    /// <param name="source">Source to compile</param>
    /// <param name="documentPath">Forward-slash separated document path the source is compiled under, which every error location names</param>
    /// <param name="languageVersion">C# language version of the project's parse options</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The compile errors, ordered by their position in the source</returns>
    public static Task<ImmutableArray<Diagnostic>> GetLibraryCompileErrorsAsync(string source,
                                                                                string documentPath,
                                                                                LanguageVersion languageVersion,
                                                                                CancellationToken cancellationToken = default)
    {
        return GetErrorDiagnosticsAsync(source, documentPath, languageVersion, OutputKind.DynamicallyLinkedLibrary, cancellationToken);
    }

    /// <summary>
    /// Compiles the source in the same ad-hoc project the analyzer and the code fix run in and collects the IDs of its
    /// errors, parse errors included. The project keeps the workspace's default output kind, so the comparison of a fix
    /// result with its fixture sees the same project the analyzer reported in
    /// </summary>
    /// <param name="source">Source to compile</param>
    /// <param name="documentPath">Forward-slash separated document path the source is compiled under</param>
    /// <param name="languageVersion">C# language version of the project's parse options</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The IDs of the compile errors, compared ordinally</returns>
    private static async Task<ImmutableHashSet<string>> GetCompileErrorsAsync(string source,
                                                                              string documentPath,
                                                                              LanguageVersion languageVersion,
                                                                              CancellationToken cancellationToken)
    {
        var errors = await GetErrorDiagnosticsAsync(source, documentPath, languageVersion, null, cancellationToken).ConfigureAwait(false);

        return errors.Select(diagnostic => diagnostic.Id)
                     .ToImmutableHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Compiles the source in the ad-hoc project <see cref="CreateDocument"/> creates and returns its errors, parse errors
    /// included, ordered by their position in the source
    /// </summary>
    /// <param name="source">Source to compile</param>
    /// <param name="documentPath">Forward-slash separated document path the source is compiled under</param>
    /// <param name="languageVersion">C# language version of the project's parse options</param>
    /// <param name="outputKind">Output kind of the compilation, or <see langword="null"/> to keep the project's default</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The compile errors</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetErrorDiagnosticsAsync(string source,
                                                                                   string documentPath,
                                                                                   LanguageVersion languageVersion,
                                                                                   OutputKind? outputKind,
                                                                                   CancellationToken cancellationToken)
    {
        using (var workspace = new AdhocWorkspace())
        {
            // The configuration file is read by analyzers and code fixes only, never by the compiler
            var (document, _, _) = CreateDocument(workspace, source, documentPath, languageVersion, null);

            var project = document.Project;

            if (outputKind is { } kind)
            {
                project = project.WithCompilationOptions(project.CompilationOptions.WithOutputKind(kind));
            }

            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile the fixture document.");

            return [
                       .. compilation.GetDiagnostics(cancellationToken)
                                     .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                                     .OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)
                                     .ThenBy(diagnostic => diagnostic.Id, StringComparer.Ordinal)
                   ];
        }
    }

    /// <summary>
    /// Analyzes one iteration and either returns a terminal result or the source and document path produced by
    /// the first code action offered. The diagnostics are asked for actions in source order, and the first one the provider
    /// offers an action for is fixed, so a withheld fix of an earlier diagnostic does not hide the fix of a later one; the
    /// iteration ends as <see cref="FixtureOutcome.NoFixOffered"/> only when the provider offers no action for any of them
    /// </summary>
    /// <param name="target">Resolved analyzer and code fix target</param>
    /// <param name="normalized">Original normalized fixture source</param>
    /// <param name="lineEnding">Requested fixture line ending</param>
    /// <param name="maximumIterations">Maximum number of code actions</param>
    /// <param name="fixturePath">
    /// The fixture's on-disk relative path, used to identify the fixture in
    /// tooling-failure messages
    /// </param>
    /// <param name="languageVersion">C# language version of the project the fixture is analyzed and fixed in</param>
    /// <param name="configurationText">Text of the Reihitsu configuration file the project carries as an additional file, or <see langword="null"/> for a project without one</param>
    /// <param name="state">Current source, document path, iteration count, and first action count</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A terminal result or the source, document path, and action count for the next iteration</returns>
    private static async Task<(FixtureRunResult TerminalResult, string AppliedSource, string AppliedDocumentPath, int RegisteredActions)> RunIterationAsync(CodeFixTarget target,
                                                                                                                                                            string normalized,
                                                                                                                                                            string lineEnding,
                                                                                                                                                            int maximumIterations,
                                                                                                                                                            string fixturePath,
                                                                                                                                                            LanguageVersion languageVersion,
                                                                                                                                                            string configurationText,
                                                                                                                                                            (string Current, string DocumentPath, int Iterations, int RegisteredActions) state,
                                                                                                                                                            CancellationToken cancellationToken)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var (document, documentId, projectId) = CreateDocument(workspace, state.Current, state.DocumentPath, languageVersion, configurationText);

            var reported = await AnalyzeAsync(document, target.Analyzers, target.DiagnosticId, cancellationToken).ConfigureAwait(false);

            if (reported.Any(diagnostic => diagnostic.Id == AnalyzerFailureDiagnosticId))
            {
                return (Create(FixtureOutcome.AnalyzerFailure,
                               state.Iterations,
                               state.RegisteredActions,
                               normalized,
                               state.Current,
                               lineEnding,
                               state.DocumentPath),
                        null,
                        null,
                        state.RegisteredActions);
            }

            var diagnostics = SelectDiagnostics(reported, target.DiagnosticId);
            var terminalResult = GetDiagnosticTerminalResult(diagnostics,
                                                             normalized,
                                                             lineEnding,
                                                             maximumIterations,
                                                             state);

            if (terminalResult != null)
            {
                return (terminalResult, null, null, state.RegisteredActions);
            }

            var actions = await RegisterFirstOfferedActionsAsync(document, target, diagnostics, cancellationToken).ConfigureAwait(false);

            if (actions.Count == 0)
            {
                return (Create(FixtureOutcome.NoFixOffered,
                               state.Iterations,
                               state.RegisteredActions,
                               normalized,
                               state.Current,
                               lineEnding,
                               state.DocumentPath),
                        null,
                        null,
                        state.RegisteredActions);
            }

            var registeredActions = state.Iterations == 0 ? actions.Count : state.RegisteredActions;
            var applied = await ApplyAsync(actions[0], documentId, projectId, fixturePath, lineEnding, state.DocumentPath, cancellationToken).ConfigureAwait(false);

            return (null, applied.Source, applied.DocumentPath, registeredActions);
        }
    }

    /// <summary>
    /// Resolves terminal states determined solely by the reported diagnostics and iteration count
    /// </summary>
    /// <param name="diagnostics">Target diagnostics reported for the current source</param>
    /// <param name="normalized">Original normalized fixture source</param>
    /// <param name="lineEnding">Requested fixture line ending</param>
    /// <param name="maximumIterations">Maximum number of code actions</param>
    /// <param name="state">Current source, document path, iteration count, and first action count</param>
    /// <returns>The terminal result, or <see langword="null"/> when a code action may be applied</returns>
    private static FixtureRunResult GetDiagnosticTerminalResult(ImmutableArray<Diagnostic> diagnostics,
                                                                string normalized,
                                                                string lineEnding,
                                                                int maximumIterations,
                                                                (string Current, string DocumentPath, int Iterations, int RegisteredActions) state)
    {
        if (diagnostics.IsEmpty)
        {
            return Create(state.Iterations == 0 ? FixtureOutcome.NoDiagnostic : FixtureOutcome.Fixed,
                          state.Iterations,
                          state.RegisteredActions,
                          normalized,
                          state.Current,
                          lineEnding,
                          state.DocumentPath);
        }

        return state.Iterations >= maximumIterations
                   ? Create(FixtureOutcome.NotConverged,
                            state.Iterations,
                            state.RegisteredActions,
                            normalized,
                            state.Current,
                            lineEnding,
                            state.DocumentPath)
                   : null;
    }

    /// <summary>
    /// Builds the result of a fixture run and records whether the line ending survived the fix
    /// </summary>
    /// <param name="outcome">How the fixture ended</param>
    /// <param name="iterations">Number of times a code action was applied</param>
    /// <param name="registeredActions">Number of code actions registered for the first fixed diagnostic</param>
    /// <param name="originalSource">Source the fixture was analyzed from</param>
    /// <param name="finalSource">Source after the last applied code action</param>
    /// <param name="lineEnding">Line ending the arm requested</param>
    /// <param name="finalDocumentPath">The document path the fixture was last analyzed under</param>
    /// <returns>The fixture run result</returns>
    private static FixtureRunResult Create(FixtureOutcome outcome,
                                           int iterations,
                                           int registeredActions,
                                           string originalSource,
                                           string finalSource,
                                           string lineEnding,
                                           string finalDocumentPath)
    {
        return new FixtureRunResult(outcome,
                                    iterations,
                                    registeredActions,
                                    originalSource,
                                    finalSource,
                                    FixtureLineEndings.UsesOnly(finalSource, lineEnding),
                                    finalDocumentPath);
    }

    /// <summary>
    /// Selects the diagnostics of the requested ID from everything the analyzers reported, in source order of their start;
    /// diagnostics starting at the same position keep the order the analyzers reported them in
    /// </summary>
    /// <param name="reported">Every diagnostic the analyzers reported</param>
    /// <param name="diagnosticId">Diagnostic ID to select</param>
    /// <returns>The diagnostics of the ID in source order</returns>
    private static ImmutableArray<Diagnostic> SelectDiagnostics(ImmutableArray<Diagnostic> reported, string diagnosticId)
    {
        return [
                   .. reported.Where(diagnostic => diagnostic.Id == diagnosticId)
                              .OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)
               ];
    }

    /// <summary>
    /// Runs the analyzers over the document and returns every diagnostic they produced, unfiltered.
    /// Filtering to the resolved ID is the caller's job, because Roslyn reports an analyzer that threw as an
    /// AD0001 diagnostic — dropping it here would make a crashed analyzer look like a fixture that reports nothing.
    /// The requested ID is turned on as a warning before the analysis, so a rule whose descriptor is disabled by default
    /// is reported like every other rule instead of being dropped by the compilation and read as a fixture that reports
    /// nothing. A fixture's own <c>#pragma warning disable</c> or
    /// <c>[SuppressMessage]</c> still suppresses it, as in a project that turns the rule on
    /// </summary>
    /// <param name="document">Document to analyze</param>
    /// <param name="analyzers">Analyzers the diagnostic ID resolved to</param>
    /// <param name="diagnosticId">Diagnostic ID the run requested, which is turned on for the analysis</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Every diagnostic the analyzers reported</returns>
    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Document document,
                                                                       ImmutableArray<DiagnosticAnalyzer> analyzers,
                                                                       string diagnosticId,
                                                                       CancellationToken cancellationToken)
    {
        var compilation = await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false)
                              ?? throw new InvalidOperationException("Failed to compile the fixture document.");
        var options = compilation.Options.WithSpecificDiagnosticOptions(compilation.Options.SpecificDiagnosticOptions.SetItem(diagnosticId, ReportDiagnostic.Warn));

        compilation = compilation.WithOptions(options);

        // The overload accepting a CancellationToken here is obsolete (CS0618); GetAnalyzerDiagnosticsAsync below is
        // where Roslyn now expects cancellation to be observed
#pragma warning disable S8949 // The CancellationToken parameter on this WithAnalyzers overload is obsolete
        var diagnostics = await compilation.WithAnalyzers(analyzers, document.Project.AnalyzerOptions)
                                           .GetAnalyzerDiagnosticsAsync(cancellationToken)
                                           .ConfigureAwait(false);
#pragma warning restore S8949

        return diagnostics;
    }

    /// <summary>
    /// Asks the provider for code actions on each diagnostic in turn and returns the actions of the first diagnostic it
    /// registers any for
    /// </summary>
    /// <param name="document">Document the diagnostics were reported on</param>
    /// <param name="target">Analyzer and code fix provider the diagnostic ID resolved to</param>
    /// <param name="diagnostics">Diagnostics to offer a fix for, in source order</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The code actions of the first diagnostic with any, or an empty list when the provider offers none for any diagnostic</returns>
    private static async Task<List<CodeAction>> RegisterFirstOfferedActionsAsync(Document document,
                                                                                 CodeFixTarget target,
                                                                                 ImmutableArray<Diagnostic> diagnostics,
                                                                                 CancellationToken cancellationToken)
    {
        foreach (var diagnostic in diagnostics)
        {
            var actions = await RegisterActionsAsync(document, target, diagnostic, cancellationToken).ConfigureAwait(false);

            if (actions.Count > 0)
            {
                return actions;
            }
        }

        return [];
    }

    /// <summary>
    /// Collects the code actions the provider registers for the provided diagnostic
    /// </summary>
    /// <param name="document">Document the diagnostic was reported on</param>
    /// <param name="target">Analyzer and code fix provider the diagnostic ID resolved to</param>
    /// <param name="diagnostic">Diagnostic to offer a fix for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The registered code actions</returns>
    private static async Task<List<CodeAction>> RegisterActionsAsync(Document document,
                                                                     CodeFixTarget target,
                                                                     Diagnostic diagnostic,
                                                                     CancellationToken cancellationToken)
    {
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), cancellationToken);

        await target.CodeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        return actions;
    }

    /// <summary>
    /// Applies a code action and returns the resulting document text and path. A code fix that replaces the
    /// document's identity (for example a rename) removes the original <see cref="DocumentId"/> rather than
    /// changing its text, so the fixture project's remaining document is resolved as a fallback instead of
    /// treating that shape as a tooling failure
    /// </summary>
    /// <param name="action">Code action to apply</param>
    /// <param name="documentId">Identifier of the document the action changes</param>
    /// <param name="projectId">
    /// Identifier of the fixture project, used to find a replacement document when the
    /// original identifier no longer resolves
    /// </param>
    /// <param name="fixturePath">
    /// The fixture's on-disk relative path, named in the failure message when the
    /// applied solution carries no single resolvable fixture document
    /// </param>
    /// <param name="lineEnding">Requested fixture line ending, named in the failure message</param>
    /// <param name="currentDocumentPath">The document path the action was applied to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The source text and document path after the action was applied</returns>
    private static async Task<(string Source, string DocumentPath)> ApplyAsync(CodeAction action,
                                                                               DocumentId documentId,
                                                                               ProjectId projectId,
                                                                               string fixturePath,
                                                                               string lineEnding,
                                                                               string currentDocumentPath,
                                                                               CancellationToken cancellationToken)
    {
        var operations = await action.GetOperationsAsync(cancellationToken).ConfigureAwait(false);
        var applyChanges = operations.OfType<ApplyChangesOperation>().FirstOrDefault()
                               ?? throw new InvalidOperationException("The code action registered no document change.");
        var changedDocument = applyChanges.ChangedSolution.GetDocument(documentId);
        var documentPath = currentDocumentPath;

        if (changedDocument == null)
        {
            var documents = applyChanges.ChangedSolution.GetProject(projectId)?.Documents.ToImmutableArray() ?? [];

            if (documents.Length != 1)
            {
                throw new InvalidOperationException($"Failed to resolve the fixture document for '{fixturePath}' [{FixtureLineEndings.GetName(lineEnding)}]: "
                                                    + $"expected exactly one document after the code action but found {documents.Length}.");
            }

            changedDocument = documents[0];
            documentPath = BuildDocumentPath(changedDocument);
        }

        var text = await changedDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return (text.ToString(), documentPath);
    }

    /// <summary>
    /// Builds a forward-slash separated document path from a document's folders and name
    /// </summary>
    /// <param name="document">Document to describe</param>
    /// <returns>The document's folders and name joined with <c>/</c></returns>
    private static string BuildDocumentPath(Document document)
    {
        return document.Folders.Count == 0 ? document.Name : string.Join('/', document.Folders.Append(document.Name));
    }

    /// <summary>
    /// Creates an ad-hoc document for the fixture source, named after the fixture's own document path so that
    /// analyzers reading the document's file name (such as RH4001) observe the fixture's real identity instead of
    /// a constant. The project also carries a global analyzer config that disables both tree-level arms of
    /// Roslyn's generated-code heuristic (file name and leading comment — see
    /// <see cref="DisableGeneratedCodeHeuristicConfig"/>), so a fixture that looks generated by either signal is
    /// still analyzed like every other fixture. The project parses with the requested language version, which the analyzer
    /// and the formatter inside the code fix read. Every fixture is the project's only document, so a code fix that
    /// inspects sibling documents (RH4001's own collision guard, for example) never observes another fixture.
    /// The configuration text becomes the project's only additional file, named as the analyzers recognize the Reihitsu
    /// configuration file, which the analyzers and the code fixes read from there.
    /// References come from the running host rather than from a package restore, so the runner needs no network
    /// access
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">Fixture source</param>
    /// <param name="documentPath">Forward-slash separated document path the fixture is currently analyzed under</param>
    /// <param name="languageVersion">C# language version of the project's parse options</param>
    /// <param name="configurationText">Text of the Reihitsu configuration file the project carries as an additional file, or <see langword="null"/> for a project without one</param>
    /// <returns>The created document, its identifier, and its project's identifier</returns>
    private static (Document Document, DocumentId DocumentId, ProjectId ProjectId) CreateDocument(AdhocWorkspace workspace, string source, string documentPath, LanguageVersion languageVersion, string configurationText)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var configId = DocumentId.CreateNewId(projectId);

        // A private copy of the host reference set that the test helper HostMetadataReferences owns: this production tool under src/ must
        // not reference a test project, so it keeps its own copy with the same policy of skipping empty entries
        var trustedPlatformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
        var references = (trustedPlatformAssemblies?.Split(Path.PathSeparator) ?? []).Where(path => string.IsNullOrEmpty(path) == false)
                                                                                     .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path));
        var separatorIndex = documentPath.LastIndexOf('/');
        var name = separatorIndex < 0 ? documentPath : documentPath[(separatorIndex + 1)..];
        var folders = separatorIndex < 0 ? (ImmutableArray<string>)[] : [.. documentPath[..separatorIndex].Split('/')];
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               VersionStamp.Create(),
                                                               "FixtureProject",
                                                               "FixtureProject",
                                                               LanguageNames.CSharp,
                                                               parseOptions: new CSharpParseOptions(languageVersion),
                                                               metadataReferences: references))
                                .AddDocument(documentId, name, SourceText.From(source), folders, documentPath)
                                .AddAnalyzerConfigDocument(configId, ".globalconfig", SourceText.From(DisableGeneratedCodeHeuristicConfig), filePath: AnalyzerConfigPath);

        if (configurationText != null)
        {
            solution = solution.AddAdditionalDocument(DocumentId.CreateNewId(projectId), ConfigurationFileName, SourceText.From(configurationText), filePath: ConfigurationFileName);
        }

        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create the fixture document.");

        return (document, documentId, projectId);
    }

    #endregion // Methods
}