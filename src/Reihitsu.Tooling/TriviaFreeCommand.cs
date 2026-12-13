using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;

using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Utilities;
using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// Measures how completely the formatter decides the gaps between tokens by itself: every C# file of a corpus is formatted
/// once without its comments and once from its tokens alone, and the report gives the pass rate, the differing gaps, and the
/// accepted gaps
/// </summary>
public static class TriviaFreeCommand
{
    #region Constants

    /// <summary>
    /// The local corpus measured when no corpus is given, relative to the repository root
    /// </summary>
    private const string DefaultLocalCorpus = "src/";

    /// <summary>
    /// The remote corpus measured when no corpus is given
    /// </summary>
    private const string DefaultRemoteCorpus = "https://github.com/thoenissen/Scruffy";

    /// <summary>
    /// File the repository root holds, by which the default local corpus is found from the current directory
    /// </summary>
    private const string RepositoryMarkerFile = "Reihitsu.sln";

    /// <summary>
    /// Number of files the report names for one gap class or one status
    /// </summary>
    private const int ListedFileCount = 5;

    /// <summary>
    /// Prefix of every message on standard error
    /// </summary>
    private const string MessagePrefix = "trivia-free: ";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// File-name endings by which the command-line tool skips a file as generated
    /// </summary>
    private static readonly string[] _generatedFileSuffixes = [".Designer.cs", ".g.cs", ".g.i.cs"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Executes the trivia-free measurement
    /// </summary>
    /// <param name="args">Command arguments: corpus directories and clone URLs, <c>--help</c>, and <c>--</c></param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Exit code 0 when the measurement ran, whatever its pass rate, or 2 when the command could not run: an argument error, a
    /// missing corpus, a corpus without a C# file, or a clone URL that cannot be cloned
    /// </returns>
    public static async Task<int> ExecuteAsync(string[] args,
                                               TextWriter output,
                                               TextWriter error,
                                               CancellationToken cancellationToken = default)
    {
        if (TryParseArguments(args, out var corpora, out var showHelp, out var parseError) == false)
        {
            await error.WriteLineAsync($"{MessagePrefix}{parseError}".AsMemory(), cancellationToken).ConfigureAwait(false);
            PrintUsage(error);

            return ExitCodes.Error;
        }

        if (showHelp)
        {
            PrintUsage(output);

            return ExitCodes.Success;
        }

        if (corpora.Count == 0)
        {
            corpora = [(DefaultLocalCorpus, ResolveDefaultLocalCorpus()), (DefaultRemoteCorpus, DefaultRemoteCorpus)];
        }

        var clones = new List<string>();

        try
        {
            return await ExecuteCoreAsync(corpora, clones, output, error, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            await error.WriteLineAsync($"{MessagePrefix}operation canceled.".AsMemory(), CancellationToken.None).ConfigureAwait(false);

            return ExitCodes.Error;
        }
        catch (Exception exception)
        {
            await error.WriteLineAsync($"{MessagePrefix}{exception.Message}".AsMemory(), CancellationToken.None).ConfigureAwait(false);

            return ExitCodes.Error;
        }
        finally
        {
            foreach (var clone in clones)
            {
                DeleteClone(clone);
            }
        }
    }

    /// <summary>
    /// Checks every corpus, clones the remote ones, then measures each and writes the report and the total
    /// </summary>
    /// <param name="corpora">Every corpus by the name the report gives it and its directory path or clone URL</param>
    /// <param name="clones">Receives the directory of every clone, which the caller deletes</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="error">Standard error writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The exit code</returns>
    private static async Task<int> ExecuteCoreAsync(List<(string Name, string Location)> corpora,
                                                    List<string> clones,
                                                    TextWriter output,
                                                    TextWriter error,
                                                    CancellationToken cancellationToken)
    {
        // Every corpus is checked, and every clone made, before anything is measured
        foreach (var (name, location) in corpora)
        {
            if (IsCloneUrl(location) == false && Directory.Exists(location) == false)
            {
                await error.WriteLineAsync($"{MessagePrefix}corpus not found: {name}".AsMemory(), cancellationToken).ConfigureAwait(false);

                return ExitCodes.Error;
            }
        }

        var selections = new List<(string Name, string Commit, string Root, List<string> Files)>();

        foreach (var (name, location) in corpora)
        {
            var root = location;
            string commit = null;

            if (IsCloneUrl(location))
            {
                var clone = await CloneAsync(location, clones, cancellationToken).ConfigureAwait(false);

                if (clone.ErrorMessage != null)
                {
                    await error.WriteLineAsync($"{MessagePrefix}could not clone {location}: {clone.ErrorMessage}".AsMemory(), cancellationToken).ConfigureAwait(false);

                    return ExitCodes.Error;
                }

                root = clone.Directory;
                commit = clone.Commit;
            }

            root = Path.GetFullPath(root);

            var files = SelectFiles(root);

            if (files.Count == 0)
            {
                await error.WriteLineAsync($"{MessagePrefix}no C# file found under {name}".AsMemory(), cancellationToken).ConfigureAwait(false);

                return ExitCodes.Error;
            }

            selections.Add((name, commit, root, files));
        }

        var options = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersionResolver.MaxSupportedLanguageVersion);
        var measured = 0;
        var passed = 0;
        var accepted = 0;

        foreach (var (name, commit, root, files) in selections)
        {
            var results = Measure(root, files, options, cancellationToken);

            measured += results.Count(result => result.IsMeasured);
            passed += results.Count(result => result.Status == TriviaFreeFileStatus.Passed);
            accepted += results.Sum(result => result.Differences.Count(difference => difference.IsAccepted));

            await WriteCorpusReportAsync(name, commit, results, output, cancellationToken).ConfigureAwait(false);
        }

        await output.WriteLineAsync($"TRIVIA-FREE: {passed} / {measured} passed ({FormatRate(passed, measured)}), {accepted} accepted gaps".AsMemory(), cancellationToken).ConfigureAwait(false);

        return ExitCodes.Success;
    }

    /// <summary>
    /// Selects the C# files of a corpus the command-line tool would format from a directory argument: below the root, outside a
    /// <c>bin</c> or <c>obj</c> directory below it, and without a generated-file name (<c>.Designer.cs</c>, <c>.g.cs</c>,
    /// <c>.g.i.cs</c>). The tool's own checks are internal to <c>Reihitsu.Cli</c>, so these restate them
    /// </summary>
    /// <param name="root">Full path of the corpus</param>
    /// <returns>The full paths of the files, ordered by their path</returns>
    private static List<string> SelectFiles(string root)
    {
        var comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        return Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
                        .Where(file => IsInBuildOutputDirectory(Path.GetRelativePath(root, file), comparer) == false
                                       && _generatedFileSuffixes.Any(suffix => file.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) == false)
                        .Order(StringComparer.Ordinal)
                        .ToList();
    }

    /// <summary>
    /// Determines whether a file lies in a <c>bin</c> or <c>obj</c> directory below the corpus root
    /// </summary>
    /// <param name="relativePath">Path of the file relative to the corpus root</param>
    /// <param name="comparer">The platform's path comparer</param>
    /// <returns><see langword="true"/> when it does; otherwise, <see langword="false"/></returns>
    private static bool IsInBuildOutputDirectory(string relativePath, StringComparer comparer)
    {
        var segments = relativePath.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries);

        return segments.SkipLast(1).Any(segment => comparer.Equals(segment, "bin") || comparer.Equals(segment, "obj"));
    }

    /// <summary>
    /// Measures the files of a corpus, several at the same time
    /// </summary>
    /// <param name="root">Full path of the corpus</param>
    /// <param name="files">Full paths of the files</param>
    /// <param name="options">Parse options of the command-line tool</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The results in the order of the files</returns>
    private static TriviaFreeFileResult[] Measure(string root, List<string> files, CSharpParseOptions options, CancellationToken cancellationToken)
    {
        var results = new TriviaFreeFileResult[files.Count];
        var parallelOptions = new ParallelOptions
                              {
                                  CancellationToken = cancellationToken,
                                  MaxDegreeOfParallelism = Environment.ProcessorCount
                              };

        Parallel.For(0,
                     files.Count,
                     parallelOptions,
                     index =>
                     {
                         var path = Path.GetRelativePath(root, files[index]).Replace('\\', '/');

                         try
                         {
                             results[index] = TriviaFreeMeasurement.Measure(File.ReadAllText(files[index]), path, options, cancellationToken);
                         }
                         catch (OperationCanceledException)
                         {
                             throw;
                         }
                         catch (Exception exception)
                         {
                             results[index] = new TriviaFreeFileResult(path, TriviaFreeFileStatus.MeasurementError, $"{exception.GetType().Name}: {exception.Message}", []);
                         }
                     });

        return results;
    }

    /// <summary>
    /// Writes the report of one corpus: the counts, the files not measured or not formatted with their reason, the differing
    /// gaps per class, and the accepted gaps per class
    /// </summary>
    /// <param name="name">Name of the corpus</param>
    /// <param name="commit">Commit of a cloned corpus; otherwise, <see langword="null"/></param>
    /// <param name="results">Results of its files</param>
    /// <param name="output">Standard output writer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private static async Task WriteCorpusReportAsync(string name, string commit, TriviaFreeFileResult[] results, TextWriter output, CancellationToken cancellationToken)
    {
        var measured = results.Count(result => result.IsMeasured);
        var passed = Count(results, TriviaFreeFileStatus.Passed);
        var lines = new List<string>
                    {
                        commit == null ? $"== {name} ==" : $"== {name} ({commit}) ==",
                        $"files: {results.Length}",
                        $"skipped as generated: {Count(results, TriviaFreeFileStatus.SkippedGenerated)}",
                        $"skipped for syntax errors: {Count(results, TriviaFreeFileStatus.SkippedSyntaxErrors)}",
                        $"skipped for hidden code: {Count(results, TriviaFreeFileStatus.SkippedHiddenCode)}"
                    };

        AddFileList(lines, "excluded for directives", results, TriviaFreeFileStatus.ExcludedForDirectives, int.MaxValue);
        AddFileList(lines, "not measured, comment removal failed", results, TriviaFreeFileStatus.CommentRemovalFailed, int.MaxValue);
        AddFileList(lines, "not measured, measurement error", results, TriviaFreeFileStatus.MeasurementError, int.MaxValue);

        lines.Add($"measured: {measured}");
        lines.Add($"passed: {passed} / {measured} ({FormatRate(passed, measured)})");

        AddFileList(lines, "refused as unsupported", results, TriviaFreeFileStatus.Unsupported, int.MaxValue);
        AddFileList(lines, "formatter errors", results, TriviaFreeFileStatus.FormatterError, int.MaxValue);
        AddFileList(lines, "minifier failures", results, TriviaFreeFileStatus.MinifierFailed, int.MaxValue);
        AddFileList(lines, "invalid output", results, TriviaFreeFileStatus.InvalidOutput, int.MaxValue);
        AddGapClasses(lines, "differing gap classes", results, false);
        AddGapClasses(lines, "accepted gap classes", results, true);

        lines.Add(string.Empty);

        foreach (var line in lines)
        {
            await output.WriteLineAsync(line.AsMemory(), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Adds the count of the files with one status and, up to a limit, their paths with their detail
    /// </summary>
    /// <param name="lines">The report lines</param>
    /// <param name="label">Label of the count</param>
    /// <param name="results">Results of the corpus</param>
    /// <param name="status">The status</param>
    /// <param name="limit">Number of files named at most</param>
    private static void AddFileList(List<string> lines, string label, TriviaFreeFileResult[] results, TriviaFreeFileStatus status, int limit)
    {
        var files = results.Where(result => result.Status == status).ToList();

        lines.Add($"{label}: {files.Count}");

        foreach (var file in files.Take(limit))
        {
            lines.Add(file.Detail == null ? $"  {file.Path}" : $"  {file.Path} ({file.Detail})");
        }
    }

    /// <summary>
    /// Adds either the differing gaps that are not accepted or the accepted ones, grouped into classes by the kind of the
    /// difference and the kind of the node that owns the gap, the most frequent first: per class the number of occurrences
    /// and files, the first files, and one example
    /// </summary>
    /// <param name="lines">The report lines</param>
    /// <param name="label">Label of the number of classes</param>
    /// <param name="results">Results of the corpus</param>
    /// <param name="isAccepted">Whether the accepted gaps are added rather than the ones that are not accepted</param>
    private static void AddGapClasses(List<string> lines, string label, TriviaFreeFileResult[] results, bool isAccepted)
    {
        var classes = results.SelectMany(result => result.Differences.Where(difference => difference.IsAccepted == isAccepted)
                                                                     .Select(difference => (result.Path, Difference: difference)))
                             .GroupBy(occurrence => $"{GetKindName(occurrence.Difference.Kind)} in {occurrence.Difference.OwnerKind}", StringComparer.Ordinal)
                             .OrderByDescending(group => group.Count())
                             .ThenBy(group => group.Key, StringComparer.Ordinal)
                             .ToList();

        lines.Add($"{label}: {classes.Count}");

        foreach (var gapClass in classes)
        {
            var files = gapClass.Select(occurrence => occurrence.Path).Distinct(StringComparer.Ordinal).ToList();

            lines.Add($"  {gapClass.Key}: {gapClass.Count()} occurrence(s) in {files.Count} file(s)");

            foreach (var file in files.Take(ListedFileCount))
            {
                lines.Add($"    {file}");
            }

            if (files.Count > ListedFileCount)
            {
                lines.Add($"    … and {files.Count - ListedFileCount} more");
            }

            // The shortest example that still shows some context reads best
            var example = gapClass.OrderBy(occurrence => occurrence.Difference.TriviaFreeExample.Length < 25 ? 1 : 0)
                                  .ThenBy(occurrence => occurrence.Difference.TriviaFreeExample.Length)
                                  .ThenBy(occurrence => occurrence.Path, StringComparer.Ordinal)
                                  .First();

            lines.Add($"    example: {example.Path}, line {example.Difference.Line}");
            AddExample(lines, "trivia-free input", example.Difference.TriviaFreeExample);
            AddExample(lines, "formatted from it", example.Difference.TriviaFreeFormattedExample);
            AddExample(lines, "formatted as written", example.Difference.WrittenFormattedExample);
        }
    }

    /// <summary>
    /// Adds one fragment of an example, indented below its label
    /// </summary>
    /// <param name="lines">The report lines</param>
    /// <param name="label">Label of the fragment</param>
    /// <param name="fragment">The fragment, with line feeds only</param>
    private static void AddExample(List<string> lines, string label, string fragment)
    {
        lines.Add($"      {label}:");

        foreach (var line in fragment.Split('\n'))
        {
            lines.Add(line.Length == 0 ? string.Empty : $"        {line}");
        }
    }

    /// <summary>
    /// Gets the name the report gives a gap kind
    /// </summary>
    /// <param name="kind">The gap kind</param>
    /// <returns>The name</returns>
    private static string GetKindName(TriviaFreeGapKind kind)
    {
        return kind switch
               {
                   TriviaFreeGapKind.BreakMissing => "break-missing",
                   TriviaFreeGapKind.BreakExtra => "break-extra",
                   TriviaFreeGapKind.BlankMissing => "blank-missing",
                   TriviaFreeGapKind.BlankExtra => "blank-extra",
                   TriviaFreeGapKind.Indent => "indent",
                   TriviaFreeGapKind.Space => "space",
                   _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
               };
    }

    /// <summary>
    /// Counts the files with one status
    /// </summary>
    /// <param name="results">Results of the corpus</param>
    /// <param name="status">The status</param>
    /// <returns>The count</returns>
    private static int Count(TriviaFreeFileResult[] results, TriviaFreeFileStatus status)
    {
        return results.Count(result => result.Status == status);
    }

    /// <summary>
    /// Formats a pass rate with one decimal and a period, whatever the current culture
    /// </summary>
    /// <param name="passed">Number of passed files</param>
    /// <param name="measured">Number of measured files</param>
    /// <returns>The rate, or a note when no file was measured</returns>
    private static string FormatRate(int passed, int measured)
    {
        if (measured == 0)
        {
            return "no file measured";
        }

        return (100.0 * passed / measured).ToString("0.0", CultureInfo.InvariantCulture) + " %";
    }

    /// <summary>
    /// Determines whether a corpus argument is a clone URL rather than a directory path
    /// </summary>
    /// <param name="location">The corpus argument</param>
    /// <returns><see langword="true"/> when it names a URL scheme; otherwise, <see langword="false"/></returns>
    private static bool IsCloneUrl(string location)
    {
        return location.Contains("://", StringComparison.Ordinal);
    }

    /// <summary>
    /// Finds the default local corpus: <see cref="DefaultLocalCorpus"/> below the nearest directory, from the current one
    /// upward, that holds <see cref="RepositoryMarkerFile"/>, or below the current directory when none does
    /// </summary>
    /// <returns>The directory path</returns>
    private static string ResolveDefaultLocalCorpus()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, RepositoryMarkerFile)))
            {
                return Path.Combine(directory.FullName, DefaultLocalCorpus);
            }

            directory = directory.Parent;
        }

        return DefaultLocalCorpus;
    }

    /// <summary>
    /// Clones the newest commit of a repository into a new temporary directory
    /// </summary>
    /// <param name="url">The clone URL</param>
    /// <param name="clones">Receives the temporary directory, which the caller deletes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The directory and the commit of the clone, or the reason it failed</returns>
    private static async Task<(string Directory, string Commit, string ErrorMessage)> CloneAsync(string url, List<string> clones, CancellationToken cancellationToken)
    {
        var directory = Path.Combine(Path.GetTempPath(), "reihitsu-trivia-free-" + Guid.NewGuid().ToString("N"));

        clones.Add(directory);

        var clone = await RunGitAsync(Path.GetTempPath(), ["clone", "--depth", "1", "--quiet", "--", url, directory], cancellationToken).ConfigureAwait(false);

        if (clone.ExitCode != 0)
        {
            return (null, null, clone.Error);
        }

        var commit = await RunGitAsync(directory, ["rev-parse", "--short=12", "HEAD"], cancellationToken).ConfigureAwait(false);

        return (directory, commit.ExitCode == 0 ? commit.Output : null, null);
    }

    /// <summary>
    /// Resolves the absolute path of the git executable from the directories of the PATH variable
    /// </summary>
    /// <returns>The absolute path of git, or the plain command name when PATH holds no git executable</returns>
    private static string ResolveGitExecutable()
    {
        var executableName = OperatingSystem.IsWindows() ? "git.exe" : "git";

        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = Path.Combine(directory, executableName);

            if (File.Exists(candidate))
            {
                return Path.GetFullPath(candidate);
            }
        }

        return executableName;
    }

    /// <summary>
    /// Runs git
    /// </summary>
    /// <param name="workingDirectory">Working directory git is started in</param>
    /// <param name="arguments">Arguments passed to git</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The exit code, the trimmed standard output, and the last line of standard error or why git did not start</returns>
    private static async Task<(int ExitCode, string Output, string Error)> RunGitAsync(string workingDirectory, string[] arguments, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo(ResolveGitExecutable())
                        {
                            WorkingDirectory = workingDirectory,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false
                        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        try
        {
            using (var process = Process.Start(startInfo))
            {
                var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
                var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);

                var standardOutput = await outputTask.ConfigureAwait(false);
                var standardError = await errorTask.ConfigureAwait(false);
                var lastErrorLine = standardError.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).LastOrDefault();

                return (process.ExitCode, standardOutput.Trim(), lastErrorLine ?? $"git exited with code {process.ExitCode}");
            }
        }
        catch (System.ComponentModel.Win32Exception exception)
        {
            return (-1, string.Empty, $"git could not be started: {exception.Message}");
        }
    }

    /// <summary>
    /// Deletes a clone, after clearing the read-only attribute git gives its object files on some platforms
    /// </summary>
    /// <param name="directory">The clone directory</param>
    private static void DeleteClone(string directory)
    {
        if (Directory.Exists(directory) == false)
        {
            return;
        }

        try
        {
            foreach (var file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(directory, true);
        }
        catch (IOException)
        {
            // A clone left behind in the temporary directory does not change the measurement
        }
        catch (UnauthorizedAccessException)
        {
            // A clone left behind in the temporary directory does not change the measurement
        }
    }

    /// <summary>
    /// Prints command usage
    /// </summary>
    /// <param name="writer">Writer that receives the usage text</param>
    private static void PrintUsage(TextWriter writer)
    {
        writer.WriteLine("usage: trivia-free [<corpus-directory-or-clone-url> ...]");
        writer.WriteLine("       trivia-free --help");
        writer.WriteLine($"       without a corpus, measures {DefaultLocalCorpus} of this repository and {DefaultRemoteCorpus}");
    }

    /// <summary>
    /// Parses the command arguments
    /// </summary>
    /// <param name="args">Arguments to parse</param>
    /// <param name="corpora">Every corpus by the name the report gives it, as given, and its directory path or clone URL</param>
    /// <param name="showHelp">Whether usage should be printed</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the arguments are valid; otherwise, <see langword="false"/></returns>
    private static bool TryParseArguments(string[] args, out List<(string Name, string Location)> corpora, out bool showHelp, out string error)
    {
        corpora = [];
        showHelp = false;
        error = null;

        var isPositionalOnly = false;

        foreach (var argument in args)
        {
            if (isPositionalOnly == false)
            {
                if (argument is "--help" or "-h")
                {
                    showHelp = true;

                    continue;
                }

                if (argument == "--")
                {
                    isPositionalOnly = true;

                    continue;
                }

                if (argument.StartsWith('-'))
                {
                    error = $"unknown argument '{argument}'.";

                    return false;
                }
            }

            corpora.Add((argument, argument));
        }

        return true;
    }

    #endregion // Methods
}