using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Tooling;

/// <summary>
/// Compiles a fixture file, or every fixture below a directory, each in its own ad-hoc project, and prints the compiler
/// errors of each
/// </summary>
public static class CompileFixtureCommand
{
    #region Methods

    /// <summary>
    /// Executes the repository-only fixture compile
    /// </summary>
    /// <param name="args">Command arguments</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Exit code 0 when every fixture compiles, 1 when a fixture has a compile error, or 2 when the command could not run
    /// </returns>
    public static async Task<int> ExecuteAsync(string[] args,
                                               TextWriter output,
                                               TextWriter error,
                                               CancellationToken cancellationToken = default)
    {
        if (TryParseArguments(args, out var path, out var options, out var showHelp, out var parseError) == false)
        {
            await error.WriteLineAsync($"compile-fixture: {parseError}", cancellationToken).ConfigureAwait(false);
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

            await error.WriteLineAsync($"compile-fixture: Warning: C# language version '{options.ExceedingLanguageVersion}' is newer than the newest supported version {newestVersion}; compiling for {newestVersion}.", cancellationToken).ConfigureAwait(false);
        }

        try
        {
            return await ExecuteCoreAsync(path, options.LanguageVersion, output, error, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            await error.WriteLineAsync("compile-fixture: operation canceled.", CancellationToken.None).ConfigureAwait(false);

            return ExitCodes.Error;
        }
        catch (Exception exception)
        {
            await error.WriteLineAsync($"compile-fixture: {exception.Message}", CancellationToken.None).ConfigureAwait(false);

            return ExitCodes.Error;
        }
    }

    /// <summary>
    /// Selects the fixtures the path names, compiles each, and writes the report and the summary
    /// </summary>
    /// <param name="path">Fixture file or directory, as given</param>
    /// <param name="languageVersion">Resolved C# language version of every compilation</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The fixture compile exit code</returns>
    private static async Task<int> ExecuteCoreAsync(string path,
                                                    LanguageVersion languageVersion,
                                                    TextWriter output,
                                                    TextWriter error,
                                                    CancellationToken cancellationToken)
    {
        var fullPath = Path.GetFullPath(path);
        List<(string FullPath, string DisplayPath)> fixtures;

        if (File.Exists(fullPath))
        {
            fixtures = [(fullPath, Path.GetFileName(fullPath))];
        }
        else if (Directory.Exists(fullPath))
        {
            // Every C# file counts as a fixture, as in the code-fix fixture runner: silently skipping one would read
            // as a fixture that compiles.
            fixtures = Directory.EnumerateFiles(fullPath, "*.cs", SearchOption.AllDirectories)
                                .OrderBy(fixture => fixture, StringComparer.Ordinal)
                                .Select(fixture => (fixture, Path.GetRelativePath(fullPath, fixture).Replace('\\', '/')))
                                .ToList();

            if (fixtures.Count == 0)
            {
                await error.WriteLineAsync($"compile-fixture: no C# fixture found under {fullPath}", cancellationToken).ConfigureAwait(false);

                return ExitCodes.Error;
            }
        }
        else
        {
            await error.WriteLineAsync($"compile-fixture: fixture not found: {path}", cancellationToken).ConfigureAwait(false);

            return ExitCodes.Error;
        }

        var withErrors = 0;

        foreach (var (fixturePath, displayPath) in fixtures)
        {
            var source = await File.ReadAllTextAsync(fixturePath, cancellationToken).ConfigureAwait(false);
            var errors = await FixtureRunner.GetLibraryCompileErrorsAsync(source, displayPath, languageVersion, cancellationToken).ConfigureAwait(false);

            if (errors.IsEmpty)
            {
                await output.WriteLineAsync($"== {displayPath} == compiles".AsMemory(), cancellationToken).ConfigureAwait(false);

                continue;
            }

            withErrors++;

            await output.WriteLineAsync($"== {displayPath} == {errors.Length} error(s)".AsMemory(), cancellationToken).ConfigureAwait(false);

            foreach (var diagnostic in errors)
            {
                await output.WriteLineAsync(diagnostic.ToString().AsMemory(), cancellationToken).ConfigureAwait(false);
            }
        }

        await output.WriteLineAsync(ReadOnlyMemory<char>.Empty, cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync($"COMPILE-FIXTURE: {fixtures.Count} fixture(s) — {fixtures.Count - withErrors} compiled, {withErrors} with errors".AsMemory(), cancellationToken).ConfigureAwait(false);

        return withErrors > 0 ? ExitCodes.CompileErrors : ExitCodes.Success;
    }

    /// <summary>
    /// Prints command usage
    /// </summary>
    /// <param name="writer">Writer that receives the usage text</param>
    private static void PrintUsage(TextWriter writer)
    {
        writer.WriteLine("usage: compile-fixture <fixture-file-or-directory> [--lang-version <version>]");
        writer.WriteLine("       compile-fixture --help");
    }

    /// <summary>
    /// Parses the command arguments
    /// </summary>
    /// <param name="args">Arguments to parse</param>
    /// <param name="path">Fixture file or directory</param>
    /// <param name="options">
    /// The resolved C# language version (the newest supported one without <c>--lang-version</c>) and the option's value when it
    /// names a version newer than that
    /// </param>
    /// <param name="showHelp">Whether usage should be printed</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the arguments are valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseArguments(string[] args,
                                          out string path,
                                          out (LanguageVersion LanguageVersion, string ExceedingLanguageVersion) options,
                                          out bool showHelp,
                                          out string error)
    {
        path = null;
        options = (LanguageVersionResolver.MaxSupportedLanguageVersion, null);
        showHelp = false;
        error = null;

        var state = (LanguageVersionSpecified: false, PositionalOnly: false, ShowHelp: false);
        var argumentIndex = 0;

        while (argumentIndex < args.Length)
        {
            var argument = args[argumentIndex++];

            if (TryParseArgument(args, ref argumentIndex, argument, ref path, ref options, ref state, out error) == false)
            {
                return false;
            }
        }

        showHelp = state.ShowHelp;

        if (showHelp)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            error = "expected one fixture file or directory.";

            return false;
        }

        return true;
    }

    /// <summary>
    /// Parses one fixture compile argument
    /// </summary>
    /// <param name="args">Complete argument array</param>
    /// <param name="argumentIndex">Index of the next unread argument</param>
    /// <param name="argument">Current argument</param>
    /// <param name="path">Parsed fixture file or directory</param>
    /// <param name="options">Parsed language version</param>
    /// <param name="state">Mutable option parsing state</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the argument is valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseArgument(string[] args,
                                         ref int argumentIndex,
                                         string argument,
                                         ref string path,
                                         ref (LanguageVersion LanguageVersion, string ExceedingLanguageVersion) options,
                                         ref (bool LanguageVersionSpecified, bool PositionalOnly, bool ShowHelp) state,
                                         out string error)
    {
        error = null;

        if (state.PositionalOnly == false && (argument is "--help" or "-h"))
        {
            state.ShowHelp = true;

            return true;
        }

        if (state.PositionalOnly == false && argument == "--")
        {
            state.PositionalOnly = true;

            return true;
        }

        if (state.PositionalOnly == false && argument == "--lang-version")
        {
            return TryParseLanguageVersion(args, ref argumentIndex, ref options, ref state.LanguageVersionSpecified, out error);
        }

        if (state.PositionalOnly == false && argument.StartsWith('-'))
        {
            error = $"unknown argument '{argument}'.";

            return false;
        }

        if (path != null)
        {
            error = "expected exactly one fixture file or directory.";

            return false;
        }

        path = argument;

        return true;
    }

    /// <summary>
    /// Parses the value of the <c>--lang-version</c> option, which is always the argument behind it, and resolves it as
    /// <c>reihitsu-format</c> does
    /// </summary>
    /// <param name="args">Complete argument array</param>
    /// <param name="argumentIndex">Index of the option value</param>
    /// <param name="options">Parsed options that receive the resolved language version and the value when it names a version newer than the newest supported one</param>
    /// <param name="specified">Whether the option was already given; set once it is parsed</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the option is valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseLanguageVersion(string[] args,
                                                ref int argumentIndex,
                                                ref (LanguageVersion LanguageVersion, string ExceedingLanguageVersion) options,
                                                ref bool specified,
                                                out string error)
    {
        error = null;

        if (specified)
        {
            error = "--lang-version may only be specified once.";

            return false;
        }

        // LanguageVersionFacts.TryParse would accept a missing value as the default version, which is why it never sees one.
        if (argumentIndex >= args.Length)
        {
            error = "missing value for --lang-version.";

            return false;
        }

        var value = args[argumentIndex++];

        if (LanguageVersionFacts.TryParse(value, out var requestedVersion) == false)
        {
            error = $"invalid value for --lang-version: '{value}'. Expected a C# language version such as 12, 12.0, latest, or preview.";

            return false;
        }

        options.LanguageVersion = LanguageVersionResolver.Resolve(requestedVersion);
        options.ExceedingLanguageVersion = LanguageVersionResolver.ExceedsMaximum(requestedVersion) ? value : null;
        specified = true;

        return true;
    }

    #endregion // Methods
}