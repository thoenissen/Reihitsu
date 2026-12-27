using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;

using Reihitsu.Cli.Abstractions;

namespace Reihitsu.Cli;

/// <summary>
/// Finds the <c>.editorconfig</c> files that apply to each selected file, reads each of them once, and gives the value of
/// <c>generated_code</c> they hold for the file (CLI-028, CLI-029). The compiler's own <see cref="AnalyzerConfigSet"/> parses the
/// files, matches the section headers, and merges the values, so the command-line tool reads them as the analyzers do
/// </summary>
internal static class EditorConfigLookup
{
    #region Constants

    /// <summary>
    /// Name of the configuration files
    /// </summary>
    private const string FileName = ".editorconfig";

    /// <summary>
    /// Key of the setting
    /// </summary>
    private const string GeneratedCodeKey = "generated_code";

    /// <summary>
    /// Key <see cref="IsGlobal"/> and <see cref="IsRoot"/> put into a configuration to see where the compiler applies it
    /// </summary>
    private const string ProbeKey = "reihitsu_probe";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Reads the <c>.editorconfig</c> files that apply to every selected file (CLI-028)
    /// </summary>
    /// <param name="files">The full paths of the selected files</param>
    /// <param name="fileSystem">The file system the configuration files are found and read in</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>
    /// One problem per file that cannot be read (CLI-029), and for each selected file the value of <c>generated_code</c>,
    /// <see langword="null"/> when it is absent or neither <c>true</c> nor <c>false</c>
    /// </returns>
    internal static async Task<(IReadOnlyList<ConfigurationFileProblem> Problems, IReadOnlyDictionary<string, bool?> GeneratedCode)> CheckAsync(IReadOnlyList<string> files,
                                                                                                                                                IFileSystem fileSystem,
                                                                                                                                                CancellationToken cancellationToken)
    {
        var problems = new List<ConfigurationFileProblem>();
        var configurationsByDirectory = new Dictionary<string, AnalyzerConfig[]>(PathComparison.Comparer);
        var setByConfigurations = new Dictionary<AnalyzerConfig[], AnalyzerConfigSet>();
        var generatedCode = new Dictionary<string, bool?>(PathComparison.Comparer);

        foreach (var file in files)
        {
            var configurations = await GetConfigurationsAsync(Path.GetDirectoryName(file)).ConfigureAwait(false);

            if (setByConfigurations.TryGetValue(configurations, out var set) == false)
            {
                set = AnalyzerConfigSet.Create(configurations);
                setByConfigurations[configurations] = set;
            }

            generatedCode[file] = configurations.Length > 0
                                  && set.GetOptionsForSourcePath(file).AnalyzerOptions.TryGetValue(GeneratedCodeKey, out var value)
                                  && bool.TryParse(value, out var isGenerated)
                                      ? isGenerated
                                      : null;
        }

        return (problems, generatedCode);

        // Gets the configurations that apply to the files of a directory. Directories to which the same ones apply share one array
        async Task<AnalyzerConfig[]> GetConfigurationsAsync(string directory)
        {
            if (string.IsNullOrEmpty(directory))
            {
                return [];
            }

            if (configurationsByDirectory.TryGetValue(directory, out var configurations))
            {
                return configurations;
            }

            var path = Path.Combine(directory, FileName);
            var text = fileSystem.FileExists(path) ? await ReadAsync(path, fileSystem, problems, cancellationToken).ConfigureAwait(false) : null;

            // A file that cannot be read says nothing about the files above it, so they still apply, as behind a global one
            if (text == null
                || IsGlobal(text, path))
            {
                configurations = await GetConfigurationsAsync(Path.GetDirectoryName(directory)).ConfigureAwait(false);
            }
            else
            {
                var configuration = AnalyzerConfig.Parse(text, path);

                configurations = IsRoot(configuration, directory)
                                     ? [configuration]
                                     : [.. await GetConfigurationsAsync(Path.GetDirectoryName(directory)).ConfigureAwait(false), configuration];
            }

            configurationsByDirectory[directory] = configurations;

            return configurations;
        }
    }

    /// <summary>
    /// Reads a configuration file, or adds the problem that it cannot be read (CLI-029)
    /// </summary>
    /// <param name="path">The full path of the configuration file</param>
    /// <param name="fileSystem">The file system the configuration file is read in</param>
    /// <param name="problems">The problems found so far</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>The text, or <see langword="null"/> when the file cannot be read</returns>
    private static async Task<string> ReadAsync(string path,
                                                IFileSystem fileSystem,
                                                List<ConfigurationFileProblem> problems,
                                                CancellationToken cancellationToken)
    {
        try
        {
            return await fileSystem.ReadTextWithReplacementAsync(path, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            problems.Add(ConfigurationFileProblem.CreateUnreadable(path, ex));

            return null;
        }
    }

    /// <summary>
    /// Determines whether the compiler takes a configuration as a global one, which it does for the key <c>is_global</c> in
    /// front of the first section, whatever its value: a setting put in front of the text is then a global option
    /// </summary>
    /// <param name="text">The text of the configuration file</param>
    /// <param name="path">The full path of the configuration file</param>
    /// <returns><see langword="true"/> when the configuration is global</returns>
    private static bool IsGlobal(string text, string path)
    {
        AnalyzerConfig[] configurations = [AnalyzerConfig.Parse($"{ProbeKey} = true\n{text}", path)];

        return AnalyzerConfigSet.Create(configurations).GlobalConfigOptions.AnalyzerOptions.ContainsKey(ProbeKey);
    }

    /// <summary>
    /// Determines whether the compiler takes a configuration as the root one, for <c>root = true</c> in front of the first
    /// section: a setting for every file in the directory above does then not reach a file beside the configuration
    /// </summary>
    /// <param name="configuration">The configuration, which is not global</param>
    /// <param name="directory">The full path of its directory</param>
    /// <returns><see langword="true"/> when no configuration above applies, because this one is the root or none can lie above it</returns>
    private static bool IsRoot(AnalyzerConfig configuration, string directory)
    {
        var parentDirectory = Path.GetDirectoryName(directory);

        if (parentDirectory == null)
        {
            return true;
        }

        AnalyzerConfig[] configurations = [AnalyzerConfig.Parse($"[*]\n{ProbeKey} = true\n", Path.Combine(parentDirectory, FileName)), configuration];

        return AnalyzerConfigSet.Create(configurations)
                                .GetOptionsForSourcePath(Path.Combine(directory, "Probe.cs"))
                                .AnalyzerOptions
                                .ContainsKey(ProbeKey) == false;
    }

    #endregion // Methods
}