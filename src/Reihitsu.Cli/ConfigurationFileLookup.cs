using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Data;
using Reihitsu.Cli.Abstractions;

namespace Reihitsu.Cli;

/// <summary>
/// Finds the configuration file nearest to each selected file, checks each such file once by RH0001's rules, and gives the
/// maximum line length it holds for each selected file (CLI-026, CLI-027)
/// </summary>
internal static class ConfigurationFileLookup
{
    #region Methods

    /// <summary>
    /// Reads and checks the nearest configuration file of every selected file. When RH0001 reports a problem in one of them, or
    /// one cannot be read, the result holds each problem, ordered by the configuration files' full paths, compared
    /// ordinally, and within one file by the positions of its problems (CLI-027); otherwise it holds the maximum line length
    /// of each selected file (CLI-026)
    /// </summary>
    /// <param name="files">The full paths of the selected files</param>
    /// <param name="fileSystem">The file system the configuration files are found and read in</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>
    /// The problems, empty when no configuration file has a problem, and the maximum line length of each selected file,
    /// <see langword="null"/> where its nearest configuration file holds no length or it has none; the lengths are empty when
    /// there is a problem
    /// </returns>
    public static async Task<(IReadOnlyList<ConfigurationFileProblem> Problems, IReadOnlyDictionary<string, int?> Lengths)> CheckAsync(IReadOnlyList<string> files,
                                                                                                                                       IFileSystem fileSystem,
                                                                                                                                       CancellationToken cancellationToken)
    {
        var nearestByDirectory = new Dictionary<string, string>(PathComparison.Comparer);
        var nearestByFile = new Dictionary<string, string>(PathComparison.Comparer);

        foreach (var file in files)
        {
            nearestByFile[file] = FindNearest(Path.GetDirectoryName(file), fileSystem, nearestByDirectory);
        }

        var configurationPaths = nearestByFile.Values
                                              .Where(path => path != null)
                                              .Distinct(PathComparison.Comparer)
                                              .OrderBy(path => path, StringComparer.Ordinal)
                                              .ToList();
        var problems = new List<ConfigurationFileProblem>();
        var lengthByConfigurationPath = new Dictionary<string, int?>(PathComparison.Comparer);

        foreach (var configurationPath in configurationPaths)
        {
            string content;

            try
            {
                content = (await fileSystem.ReadFileAsync(configurationPath, cancellationToken).ConfigureAwait(false)).Content;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                problems.Add(ConfigurationFileProblem.CreateUnreadable(configurationPath, ex));

                continue;
            }

            var result = ConfigurationManager.LoadConfiguration(SourceText.From(content));

            problems.AddRange(result.Errors
                                    .OrderBy(error => error.Span.Start)
                                    .Select(error => new ConfigurationFileProblem(configurationPath, error.Message)));

            lengthByConfigurationPath[configurationPath] = result.Configuration?.Formatting?.MaximumLineLength;
        }

        if (problems.Count > 0)
        {
            return (problems, new Dictionary<string, int?>());
        }

        var lengths = new Dictionary<string, int?>(PathComparison.Comparer);

        foreach (var (file, configurationPath) in nearestByFile)
        {
            lengths[file] = configurationPath == null ? null : lengthByConfigurationPath[configurationPath];
        }

        return (problems, lengths);
    }

    /// <summary>
    /// Finds the configuration file nearest to a directory: the first file named exactly <c>reihitsu.json</c> in the
    /// directory or in a directory above it, up to the root of the file system, along the path as it is written; a directory
    /// with that name is passed over (CLI-026)
    /// </summary>
    /// <param name="directory">The full path of the directory</param>
    /// <param name="fileSystem">The file system</param>
    /// <param name="nearestByDirectory">The configuration file found for each directory searched so far, <see langword="null"/> for none</param>
    /// <returns>The full path of the configuration file, or <see langword="null"/> when there is none</returns>
    private static string FindNearest(string directory, IFileSystem fileSystem, Dictionary<string, string> nearestByDirectory)
    {
        var searched = new List<string>();
        string nearest = null;

        for (var current = directory; current != null; current = Path.GetDirectoryName(current))
        {
            if (nearestByDirectory.TryGetValue(current, out nearest))
            {
                break;
            }

            searched.Add(current);

            var candidate = Path.Combine(current, ConfigurationManager.ConfigurationFileName);

            if (fileSystem.FileExists(candidate))
            {
                nearest = candidate;

                break;
            }
        }

        foreach (var searchedDirectory in searched)
        {
            nearestByDirectory[searchedDirectory] = nearest;
        }

        return nearest;
    }

    #endregion // Methods
}