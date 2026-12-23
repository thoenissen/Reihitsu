using System.Collections.Immutable;
using System.Globalization;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Cli;
using Reihitsu.Cli.Diagnostics;
using Reihitsu.Formatter.Utilities;
using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// Runs the code-fix surface of one diagnostic ID over a directory of fixtures, under both line endings, or with
/// <c>--diagnostics-only</c> lists the diagnostics of the ID each fixture produces without applying a fix, and owns the
/// fixture selection that it shares with <c>CompileFixtureCommand</c>
/// </summary>
public static class CodeFixRunCommand
{
    #region Constants

    /// <summary>
    /// Maximum number of code actions applied per fixture when the caller provides no override
    /// </summary>
    private const int DefaultMaximumIterations = 10;

    /// <summary>
    /// Option that names the Reihitsu configuration file of every fixture's project
    /// </summary>
    private const string ConfigurationOptionName = "--config";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Line-ending variants exercised for every fixture
    /// </summary>
    private static readonly string[] _lineEndings = [FixtureLineEndings.LineFeed, FixtureLineEndings.CarriageReturnLineFeed];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Executes the repository-only code-fix fixture run, or the diagnostics-only listing when <c>--diagnostics-only</c> is given
    /// </summary>
    /// <param name="args">Command arguments</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Exit code 0 when every fixture reached a supported end state, 1 when a fixture never stopped reporting the
    /// diagnostic, or 2 when the command could not run; the diagnostics-only listing returns only 0 or 2
    /// </returns>
    public static async Task<int> ExecuteAsync(string[] args,
                                               TextWriter output,
                                               TextWriter error,
                                               CancellationToken cancellationToken = default)
    {
        if (TryParseArguments(args, out var diagnosticId, out var directory, out var options, out var showHelp, out var parseError) == false)
        {
            await error.WriteLineAsync($"apply-fix: {parseError}", cancellationToken).ConfigureAwait(false);
            PrintUsage(error);

            return ExitCodes.Error;
        }

        if (showHelp)
        {
            PrintUsage(output);

            return ExitCodes.Success;
        }

        if (options.ExceedingLanguageVersion != null)
        {
            var newestVersion = options.LanguageVersion.ToDisplayString();

            await error.WriteLineAsync($"apply-fix: Warning: C# language version '{options.ExceedingLanguageVersion}' is newer than the newest supported version {newestVersion}; formatting for {newestVersion}.",
                                       cancellationToken)
                       .ConfigureAwait(false);
        }

        try
        {
            return await ExecuteCoreAsync(diagnosticId, directory, options, output, error, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            await error.WriteLineAsync("apply-fix: operation canceled.", CancellationToken.None).ConfigureAwait(false);

            return ExitCodes.Error;
        }
        catch (Exception exception)
        {
            await error.WriteLineAsync($"apply-fix: {exception.Message}", CancellationToken.None).ConfigureAwait(false);

            return ExitCodes.Error;
        }
    }

    /// <summary>
    /// Selects the fixtures below a directory: every C# file, nested directories included, in ordinal order of the full
    /// path, each with its forward-slash path relative to the directory as its display path. This is the one statement of
    /// which files of a directory are fixtures for every command in this assembly. Every C# file counts as a fixture:
    /// unlike a project tree, a fixture directory has no generated files to skip, and silently skipping one would be
    /// indistinguishable from a fixture that reports nothing or compiles
    /// </summary>
    /// <param name="fullDirectory">Absolute fixture directory</param>
    /// <returns>The fixtures in ordinal path order, each with its full path and its display path; empty when the directory holds no C# file</returns>
    internal static List<(string FullPath, string DisplayPath)> GetDirectoryFixtures(string fullDirectory)
    {
        return Directory.EnumerateFiles(fullDirectory, "*.cs", SearchOption.AllDirectories)
                        .OrderBy(fixture => fixture, StringComparer.Ordinal)
                        .Select(fixture => (fixture, Path.GetRelativePath(fullDirectory, fixture).Replace('\\', '/')))
                        .ToList();
    }

    /// <summary>
    /// Validates the fixture directory and the configuration file, which both modes share, and executes every line-ending arm
    /// of the selected mode
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID whose code fix is exercised or whose diagnostics are listed</param>
    /// <param name="directory">Fixture directory</param>
    /// <param name="options">Maximum number of code actions per fixture arm, resolved C# language version of every parse and compilation, the requested version the resolved one replaced, which the caller has already warned about and this method does not read, the selected mode, and the path of the configuration file or <see langword="null"/></param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The fixture command exit code</returns>
    private static async Task<int> ExecuteCoreAsync(string diagnosticId,
                                                    string directory,
                                                    (int MaximumIterations, LanguageVersion LanguageVersion, string ExceedingLanguageVersion, bool DiagnosticsOnly, string ConfigurationPath) options,
                                                    TextWriter output,
                                                    TextWriter error,
                                                    CancellationToken cancellationToken)
    {
        var fullDirectory = Path.GetFullPath(directory);

        if (Directory.Exists(fullDirectory) == false)
        {
            await error.WriteLineAsync($"apply-fix: fixture directory not found: {directory}", cancellationToken).ConfigureAwait(false);

            return ExitCodes.Error;
        }

        var fixtures = GetDirectoryFixtures(fullDirectory);

        if (fixtures.Count == 0)
        {
            await error.WriteLineAsync($"apply-fix: no C# fixture found under {fullDirectory}", cancellationToken).ConfigureAwait(false);

            return ExitCodes.Error;
        }

        // A missing file is an error, because every rule that needs it would otherwise read as a fixture that does not reproduce
        if (options.ConfigurationPath != null && File.Exists(options.ConfigurationPath) == false)
        {
            await error.WriteLineAsync($"apply-fix: configuration file not found: {options.ConfigurationPath}", cancellationToken)
                       .ConfigureAwait(false);

            return ExitCodes.Error;
        }

        var configurationText = options.ConfigurationPath == null
                                    ? null
                                    : await File.ReadAllTextAsync(options.ConfigurationPath, cancellationToken).ConfigureAwait(false);

        return options.DiagnosticsOnly
                   ? await ExecuteDiagnosticsAsync(diagnosticId,
                                                   fixtures,
                                                   options.LanguageVersion,
                                                   configurationText,
                                                   output,
                                                   error,
                                                   cancellationToken).ConfigureAwait(false)
                   : await ExecuteCodeFixAsync(diagnosticId,
                                               fixtures,
                                               options.MaximumIterations,
                                               options.LanguageVersion,
                                               configurationText,
                                               output,
                                               error,
                                               cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Resolves the analyzers and the code fix provider of the diagnostic ID and runs the code fix over every fixture arm
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID whose code fix is exercised</param>
    /// <param name="fixtures">Fixtures, each with its full path and its display path</param>
    /// <param name="maximumIterations">Maximum number of code actions per fixture arm</param>
    /// <param name="languageVersion">Resolved C# language version of every parse and compilation</param>
    /// <param name="configurationText">Text of the Reihitsu configuration file of every fixture's project, or <see langword="null"/> for none</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The fixture command exit code</returns>
    private static async Task<int> ExecuteCodeFixAsync(string diagnosticId,
                                                       IReadOnlyCollection<(string FullPath, string DisplayPath)> fixtures,
                                                       int maximumIterations,
                                                       LanguageVersion languageVersion,
                                                       string configurationText,
                                                       TextWriter output,
                                                       TextWriter error,
                                                       CancellationToken cancellationToken)
    {
        if (CodeFixTargetResolver.TryResolve(diagnosticId, out var target, out var resolveError) == false)
        {
            await error.WriteLineAsync($"apply-fix: {resolveError}", cancellationToken).ConfigureAwait(false);

            return ExitCodes.Error;
        }

        await output.WriteLineAsync($"{diagnosticId} -> {target.CodeFixProvider.GetType().Name} / {GetAnalyzerNames(target.Analyzers)}",
                                    cancellationToken)
                    .ConfigureAwait(false);
        await output.WriteLineAsync(cancellationToken).ConfigureAwait(false);

        var results = await RunFixturesAsync(fixtures,
                                             target,
                                             maximumIterations,
                                             languageVersion,
                                             configurationText,
                                             output,
                                             cancellationToken).ConfigureAwait(false);

        WriteSummary(output, fixtures.Count, results.Counters, results.LineEndingDrifts);

        return GetExitCode(results.Counters);
    }

    /// <summary>
    /// Resolves the analyzers of the diagnostic ID, which needs no code fix provider, and lists the diagnostics of every
    /// fixture arm without applying a fix
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID whose diagnostics are listed</param>
    /// <param name="fixtures">Fixtures, each with its full path and its display path</param>
    /// <param name="languageVersion">Resolved C# language version of every parse and compilation</param>
    /// <param name="configurationText">Text of the Reihitsu configuration file of every fixture's project, or <see langword="null"/> for none</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The fixture command exit code: 0, or 2 when a fixture did not parse or an analyzer threw</returns>
    private static async Task<int> ExecuteDiagnosticsAsync(string diagnosticId,
                                                           IReadOnlyCollection<(string FullPath, string DisplayPath)> fixtures,
                                                           LanguageVersion languageVersion,
                                                           string configurationText,
                                                           TextWriter output,
                                                           TextWriter error,
                                                           CancellationToken cancellationToken)
    {
        if (CodeFixTargetResolver.TryResolveAnalyzers(diagnosticId, out var analyzers, out var resolveError) == false)
        {
            await error.WriteLineAsync($"apply-fix: {resolveError}", cancellationToken).ConfigureAwait(false);

            return ExitCodes.Error;
        }

        await output.WriteLineAsync($"{diagnosticId} -> {GetAnalyzerNames(analyzers)}", cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync(cancellationToken).ConfigureAwait(false);

        var counters = new Dictionary<FixtureOutcome, int>();
        var diagnosticCount = 0;

        foreach (var (fixturePath, displayPath) in fixtures)
        {
            var source = await File.ReadAllTextAsync(fixturePath, cancellationToken).ConfigureAwait(false);

            foreach (var lineEnding in _lineEndings)
            {
                var result = await FixtureRunner.CollectDiagnosticsAsync(analyzers,
                                                                         diagnosticId,
                                                                         source,
                                                                         lineEnding,
                                                                         displayPath,
                                                                         languageVersion,
                                                                         configurationText,
                                                                         cancellationToken)
                                                .ConfigureAwait(false);

                counters[result.Outcome] = counters.GetValueOrDefault(result.Outcome) + 1;
                diagnosticCount += result.Diagnostics.Length;

                WriteDiagnosticsReport(output, displayPath, lineEnding, result);
            }
        }

        WriteDiagnosticsSummary(output, fixtures.Count, diagnosticCount, counters);

        return GetExitCode(counters);
    }

    /// <summary>
    /// Joins the type names of the resolved analyzers in ordinal order
    /// </summary>
    /// <param name="analyzers">Resolved analyzers</param>
    /// <returns>The comma-separated analyzer type names</returns>
    private static string GetAnalyzerNames(ImmutableArray<DiagnosticAnalyzer> analyzers)
    {
        return string.Join(", ", analyzers.Select(analyzer => analyzer.GetType().Name).OrderBy(name => name, StringComparer.Ordinal));
    }

    /// <summary>
    /// Writes the header of one diagnostics-only fixture arm and, when the analyzers reported the diagnostic, one line per
    /// diagnostic in source order
    /// </summary>
    /// <param name="output">Standard output writer</param>
    /// <param name="displayPath">Fixture path relative to the fixture directory</param>
    /// <param name="lineEnding">Line ending of this arm</param>
    /// <param name="result">Result of this arm</param>
    private static void WriteDiagnosticsReport(TextWriter output, string displayPath, string lineEnding, FixtureDiagnosticsResult result)
    {
        var status = result.Outcome switch
                     {
                         FixtureOutcome.Reported => $"{result.Diagnostics.Length} diagnostic(s)",
                         FixtureOutcome.NoDiagnostic => "no-diagnostic",
                         FixtureOutcome.AnalyzerFailure => "analyzer-failure",
                         FixtureOutcome.ParseError => "parse-error",
                         _ => result.Outcome.ToString()
                     };

        output.WriteLine($"== {displayPath} [{FixtureLineEndings.GetName(lineEnding)}] == {status}");

        foreach (var diagnostic in result.Diagnostics)
        {
            output.WriteLine(FormatDiagnostic(displayPath, diagnostic));
        }
    }

    /// <summary>
    /// Renders one diagnostic as <c>path(startLine,startColumn)-(endLine,endColumn): id: message</c>. Lines and columns are
    /// 1-based, and the end column is exclusive: it names the position one past the last character of the span. The path is
    /// the fixture's, except for a diagnostic located in an additional file, which names that file as the analyzers know it
    /// </summary>
    /// <param name="displayPath">Fixture path relative to the fixture directory</param>
    /// <param name="diagnostic">Diagnostic to render</param>
    /// <returns>The rendered diagnostic</returns>
    private static string FormatDiagnostic(string displayPath, Diagnostic diagnostic)
    {
        var span = diagnostic.Location.GetLineSpan();
        var start = span.StartLinePosition;
        var end = span.EndLinePosition;
        var path = diagnostic.Location.Kind == LocationKind.ExternalFile ? span.Path : displayPath;

        return $"{path}({start.Line + 1},{start.Character + 1})-({end.Line + 1},{end.Character + 1}): {diagnostic.Id}: {diagnostic.GetMessage(CultureInfo.InvariantCulture)}";
    }

    /// <summary>
    /// Writes the aggregate diagnostics-only summary
    /// </summary>
    /// <param name="output">Standard output writer</param>
    /// <param name="fixtureCount">Number of fixture files</param>
    /// <param name="diagnosticCount">Number of diagnostics listed over every arm</param>
    /// <param name="counters">Outcome counters of the arms</param>
    private static void WriteDiagnosticsSummary(TextWriter output,
                                                int fixtureCount,
                                                int diagnosticCount,
                                                IReadOnlyDictionary<FixtureOutcome, int> counters)
    {
        var summary = string.Join(", ",
                                  $"{diagnosticCount} diagnostic(s)",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.NoDiagnostic)} no-diagnostic",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.AnalyzerFailure)} analyzer-failure",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.ParseError)} parse-error");

        output.WriteLine();
        output.WriteLine($"DIAGNOSTICS RUN: {fixtureCount} fixture(s) x 2 endings — {summary}");
    }

    /// <summary>
    /// Runs every fixture with both supported line endings
    /// </summary>
    /// <param name="fixtures">Fixtures, each with its full path and its display path</param>
    /// <param name="target">Resolved analyzer and code fix target</param>
    /// <param name="maximumIterations">Maximum code actions per fixture arm</param>
    /// <param name="languageVersion">Resolved C# language version of every parse and compilation</param>
    /// <param name="configurationText">Text of the Reihitsu configuration file of every fixture's project, or <see langword="null"/> for none</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Outcome counters and line-ending drift count</returns>
    private static async Task<(Dictionary<FixtureOutcome, int> Counters, int LineEndingDrifts)> RunFixturesAsync(IReadOnlyCollection<(string FullPath, string DisplayPath)> fixtures,
                                                                                                                 CodeFixTarget target,
                                                                                                                 int maximumIterations,
                                                                                                                 LanguageVersion languageVersion,
                                                                                                                 string configurationText,
                                                                                                                 TextWriter output,
                                                                                                                 CancellationToken cancellationToken)
    {
        var counters = new Dictionary<FixtureOutcome, int>();
        var lineEndingDrifts = 0;

        foreach (var (fixturePath, displayPath) in fixtures)
        {
            var source = await File.ReadAllTextAsync(fixturePath, cancellationToken).ConfigureAwait(false);

            foreach (var lineEnding in _lineEndings)
            {
                var result = await FixtureRunner.RunAsync(target,
                                                          source,
                                                          lineEnding,
                                                          maximumIterations,
                                                          displayPath,
                                                          languageVersion,
                                                          configurationText,
                                                          cancellationToken)
                                                .ConfigureAwait(false);

                counters[result.Outcome] = counters.GetValueOrDefault(result.Outcome) + 1;
                lineEndingDrifts += result.PreservedLineEnding ? 0 : 1;

                WriteFixtureReport(output, displayPath, lineEnding, result);
            }
        }

        return (counters, lineEndingDrifts);
    }

    /// <summary>
    /// Writes the aggregate fixture run summary
    /// </summary>
    /// <param name="output">Standard output writer</param>
    /// <param name="fixtureCount">Number of fixture files</param>
    /// <param name="counters">Outcome counters</param>
    /// <param name="lineEndingDrifts">Number of arms that changed line-ending style</param>
    private static void WriteSummary(TextWriter output,
                                     int fixtureCount,
                                     IReadOnlyDictionary<FixtureOutcome, int> counters,
                                     int lineEndingDrifts)
    {
        var summary = string.Join(", ",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.Fixed)} fixed",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.NoFixOffered)} no-fix-offered",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.NoDiagnostic)} no-diagnostic",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.NotConverged)} not-converged",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.NoProgress)} no-progress",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.AnalyzerFailure)} analyzer-failure",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.ParseError)} parse-error",
                                  $"{counters.GetValueOrDefault(FixtureOutcome.InvalidResult)} invalid-result",
                                  $"{lineEndingDrifts} line-ending-drift");

        output.WriteLine();
        output.WriteLine($"CODE-FIX RUN: {fixtureCount} fixture(s) x 2 endings — {summary}");
    }

    /// <summary>
    /// Maps aggregate fixture outcomes to the command exit code
    /// </summary>
    /// <param name="counters">Outcome counters</param>
    /// <returns>The fixture command exit code</returns>
    private static int GetExitCode(IReadOnlyDictionary<FixtureOutcome, int> counters)
    {
        // An analyzer that threw observed nothing about the rule, so it is a failure to run rather than a
        // fixture result — reporting it as anything else would let a crash read as "does not reproduce".
        if (counters.GetValueOrDefault(FixtureOutcome.ParseError) > 0
            || counters.GetValueOrDefault(FixtureOutcome.InvalidResult) > 0
            || counters.GetValueOrDefault(FixtureOutcome.AnalyzerFailure) > 0)
        {
            return ExitCodes.Error;
        }

        return counters.GetValueOrDefault(FixtureOutcome.NotConverged) > 0
               || counters.GetValueOrDefault(FixtureOutcome.NoProgress) > 0
                   ? ExitCodes.NotConverged
                   : ExitCodes.Success;
    }

    /// <summary>
    /// Writes the header, the optional line-ending note, the optional document-rename note, and the diff of one
    /// fixture arm. The header always names the fixture's on-disk path — never the document a replacing code fix
    /// renamed it to — so a rename is visible only through the dedicated note
    /// </summary>
    /// <param name="output">Standard output writer</param>
    /// <param name="displayPath">Fixture path relative to the fixture directory</param>
    /// <param name="lineEnding">Line ending of this arm</param>
    /// <param name="result">Result of this arm</param>
    private static void WriteFixtureReport(TextWriter output, string displayPath, string lineEnding, FixtureRunResult result)
    {
        var drift = result.PreservedLineEnding ? string.Empty : " [line-ending-drift]";

        output.WriteLine($"== {displayPath} [{FixtureLineEndings.GetName(lineEnding)}] == {DescribeOutcome(result)}{drift}");

        if (result.PreservedLineEnding == false)
        {
            output.WriteLine($"Line endings: {FixtureLineEndings.Describe(result.FinalSource)}");
        }

        if (string.Equals(result.FinalDocumentPath, displayPath, StringComparison.Ordinal) == false)
        {
            output.WriteLine($"Document renamed: {displayPath} -> {result.FinalDocumentPath}");
        }

        var diff = UnifiedDiffWriter.Generate(displayPath, result.OriginalSource, result.FinalSource);

        if (diff.Length > 0)
        {
            output.Write(diff);
        }
    }

    /// <summary>
    /// Renders the status token of a fixture arm
    /// </summary>
    /// <param name="result">Result to describe</param>
    /// <returns>The status token</returns>
    private static string DescribeOutcome(FixtureRunResult result)
    {
        return result.Outcome switch
               {
                   FixtureOutcome.NoDiagnostic => "no-diagnostic",
                   FixtureOutcome.NoFixOffered => "no-fix-offered",
                   FixtureOutcome.Fixed => $"fixed ({result.RegisteredActions} action(s), {result.Iterations} iteration(s))",
                   FixtureOutcome.NotConverged => $"not-converged ({result.Iterations} iteration(s))",
                   FixtureOutcome.NoProgress => $"no-progress ({result.Iterations} iteration(s))",
                   FixtureOutcome.AnalyzerFailure => "analyzer-failure",
                   FixtureOutcome.ParseError => "parse-error",
                   FixtureOutcome.InvalidResult => $"invalid-result ({result.Iterations} iteration(s))",
                   _ => result.Outcome.ToString()
               };
    }

    /// <summary>
    /// Prints command usage
    /// </summary>
    /// <param name="writer">Writer that receives the usage text</param>
    private static void PrintUsage(TextWriter writer)
    {
        writer.WriteLine("usage: apply-fix <diagnostic-id> <fixture-directory> [--max-iterations <positive-integer>] [--lang-version <version>] [--config <file>]");
        writer.WriteLine("       apply-fix --diagnostics-only <diagnostic-id> <fixture-directory> [--lang-version <version>] [--config <file>]");
        writer.WriteLine("       apply-fix --help");
    }

    /// <summary>
    /// Parses the command arguments
    /// </summary>
    /// <param name="args">Arguments to parse</param>
    /// <param name="diagnosticId">Diagnostic ID whose code-fix surface is exercised</param>
    /// <param name="directory">Directory holding the fixtures</param>
    /// <param name="options">
    /// Maximum number of code actions applied per fixture, the resolved C# language version (the newest supported one without
    /// <c>--lang-version</c>), the option's value when it names a version newer than that, whether
    /// <c>--diagnostics-only</c> selects the diagnostics-only mode, and the path <c>--config</c> names, or
    /// <see langword="null"/> without the option
    /// </param>
    /// <param name="showHelp">Whether usage should be printed</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the arguments are valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseArguments(string[] args,
                                          out string diagnosticId,
                                          out string directory,
                                          out (int MaximumIterations, LanguageVersion LanguageVersion, string ExceedingLanguageVersion, bool DiagnosticsOnly, string ConfigurationPath) options,
                                          out bool showHelp,
                                          out string error)
    {
        diagnosticId = null;
        directory = null;
        options = (DefaultMaximumIterations, LanguageVersionResolver.MaxSupportedLanguageVersion, null, false, null);
        showHelp = false;
        error = null;

        var positions = (DiagnosticId: (string)null, Directory: (string)null);
        var state = (IterationsSpecified: false, LanguageVersionSpecified: false, PositionalOnly: false, ShowHelp: false);

        var argumentIndex = 0;

        while (argumentIndex < args.Length)
        {
            var argument = args[argumentIndex++];

            if (TryParseArgument(args, ref argumentIndex, argument, ref positions, ref options, ref state, out error) == false)
            {
                return false;
            }
        }

        diagnosticId = positions.DiagnosticId;
        directory = positions.Directory;
        showHelp = state.ShowHelp;

        if (showHelp)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(diagnosticId) || string.IsNullOrWhiteSpace(directory))
        {
            error = "expected one diagnostic ID and one fixture directory.";

            return false;
        }

        // The diagnostics-only mode applies no fix, so an iteration limit would silently do nothing there.
        if (options.DiagnosticsOnly && state.IterationsSpecified)
        {
            error = "--max-iterations does not apply to --diagnostics-only.";

            return false;
        }

        return true;
    }

    /// <summary>
    /// Parses one code-fix fixture command argument
    /// </summary>
    /// <param name="args">Complete argument array</param>
    /// <param name="argumentIndex">Index of the next unread argument</param>
    /// <param name="argument">Current argument</param>
    /// <param name="positions">Parsed diagnostic ID and fixture directory</param>
    /// <param name="options">Parsed iteration limit, language version, mode, and configuration path</param>
    /// <param name="state">Mutable option parsing state</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the argument is valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseArgument(string[] args,
                                         ref int argumentIndex,
                                         string argument,
                                         ref (string DiagnosticId, string Directory) positions,
                                         ref (int MaximumIterations, LanguageVersion LanguageVersion, string ExceedingLanguageVersion, bool DiagnosticsOnly, string ConfigurationPath) options,
                                         ref (bool IterationsSpecified, bool LanguageVersionSpecified, bool PositionalOnly, bool ShowHelp) state,
                                         out string error)
    {
        error = null;

        if (state.PositionalOnly || argument.StartsWith('-') == false)
        {
            return TryAddPosition(argument, ref positions, out error);
        }

        if (argument is "--help" or "-h")
        {
            state.ShowHelp = true;

            return true;
        }

        if (argument == "--")
        {
            state.PositionalOnly = true;

            return true;
        }

        if (argument == "--max-iterations")
        {
            return TryParseMaximumIterations(args, ref argumentIndex, ref options.MaximumIterations, ref state, out error);
        }

        if (argument == "--diagnostics-only")
        {
            return TryParseDiagnosticsOnly(ref options.DiagnosticsOnly, out error);
        }

        if (argument == ConfigurationOptionName)
        {
            return TryParseConfigurationPath(args, ref argumentIndex, ref options.ConfigurationPath, out error);
        }

        if (argument == LanguageVersionValue.OptionName)
        {
            if (ToolLanguageVersionOption.TryParse(args,
                                                   ref argumentIndex,
                                                   ref state.LanguageVersionSpecified,
                                                   out var languageVersion,
                                                   out error) == false)
            {
                return false;
            }

            options.LanguageVersion = languageVersion.Resolved;
            options.ExceedingLanguageVersion = languageVersion.ExceedingValue;

            return true;
        }

        error = $"unknown argument '{argument}'.";

        return false;
    }

    /// <summary>
    /// Parses the <c>--diagnostics-only</c> option, which selects the diagnostics-only mode and may be given once
    /// </summary>
    /// <param name="diagnosticsOnly">Whether the option was already given; set once it is parsed</param>
    /// <param name="error">Argument error when the option is repeated</param>
    /// <returns><see langword="true"/> when the option is valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseDiagnosticsOnly(ref bool diagnosticsOnly, out string error)
    {
        error = null;

        if (diagnosticsOnly)
        {
            error = "--diagnostics-only may only be specified once.";

            return false;
        }

        diagnosticsOnly = true;

        return true;
    }

    /// <summary>
    /// Parses the value of the <c>--config</c> option, which may be given once and is always the argument behind it. Whether
    /// the file exists is checked before the fixtures run, not here
    /// </summary>
    /// <param name="args">Complete argument array</param>
    /// <param name="argumentIndex">Index of the option value</param>
    /// <param name="configurationPath">Path of the configuration file; not <see langword="null"/> when the option was already given</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the option is valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseConfigurationPath(string[] args, ref int argumentIndex, ref string configurationPath, out string error)
    {
        error = null;

        if (configurationPath != null)
        {
            error = $"{ConfigurationOptionName} may only be specified once.";

            return false;
        }

        if (argumentIndex >= args.Length)
        {
            error = $"missing value for {ConfigurationOptionName}.";

            return false;
        }

        configurationPath = args[argumentIndex++];

        return true;
    }

    /// <summary>
    /// Parses the value of the <c>--max-iterations</c> option
    /// </summary>
    /// <param name="args">Complete argument array</param>
    /// <param name="argumentIndex">Index of the option value</param>
    /// <param name="maximumIterations">Parsed iteration limit</param>
    /// <param name="state">Mutable option parsing state</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the option is valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseMaximumIterations(string[] args,
                                                  ref int argumentIndex,
                                                  ref int maximumIterations,
                                                  ref (bool IterationsSpecified, bool LanguageVersionSpecified, bool PositionalOnly, bool ShowHelp) state,
                                                  out string error)
    {
        error = null;

        if (state.IterationsSpecified)
        {
            error = "--max-iterations may only be specified once.";

            return false;
        }

        if (argumentIndex >= args.Length
            || int.TryParse(args[argumentIndex++], out maximumIterations) == false
            || maximumIterations <= 0)
        {
            error = "--max-iterations requires a positive integer.";

            return false;
        }

        state.IterationsSpecified = true;

        return true;
    }

    /// <summary>
    /// Adds one positional argument to the next available slot
    /// </summary>
    /// <param name="argument">Positional argument</param>
    /// <param name="positions">Parsed diagnostic ID and fixture directory</param>
    /// <param name="error">Argument error when no slot remains</param>
    /// <returns><see langword="true"/> when the argument was added; otherwise, <see langword="false"/></returns>
    private static bool TryAddPosition(string argument,
                                       ref (string DiagnosticId, string Directory) positions,
                                       out string error)
    {
        error = null;

        if (positions.DiagnosticId == null)
        {
            positions.DiagnosticId = argument;

            return true;
        }

        if (positions.Directory == null)
        {
            positions.Directory = argument;

            return true;
        }

        error = "expected exactly one diagnostic ID and one fixture directory.";

        return false;
    }

    #endregion // Methods
}