using System.Collections.Generic;
using System.Threading.Tasks;

using Reihitsu.Cli.Abstractions;

namespace Reihitsu.Cli;

/// <summary>
/// Gives what the configuration files say about each selected file, and joins the problems of the <c>.editorconfig</c> and the
/// <c>reihitsu.json</c> files into the lines of one run (CLI-027, CLI-029)
/// </summary>
internal static class FileSettingsLookup
{
    #region Methods

    /// <summary>
    /// Reads the <c>.editorconfig</c> files that apply to the selected files and, unless a maximum line length is given, the
    /// nearest <c>reihitsu.json</c> of each of them (CLI-025)
    /// </summary>
    /// <param name="files">The full paths of the selected files</param>
    /// <param name="maximumLineLength">The value of <c>--max-line-length</c>, or <see langword="null"/> to take the length from the <c>reihitsu.json</c> files</param>
    /// <param name="fileSystem">The file system the configuration files are found and read in</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>
    /// One error line per problem, ordered by the configuration files' full paths, compared ordinally, and within one file by
    /// the positions of its problems, and the settings of each selected file; the settings are empty when there is an error line
    /// </returns>
    internal static async Task<(IReadOnlyList<string> ErrorLines, IReadOnlyDictionary<string, FileSettings> Settings)> CheckAsync(IReadOnlyList<string> files,
                                                                                                                                  int? maximumLineLength,
                                                                                                                                  IFileSystem fileSystem,
                                                                                                                                  CancellationToken cancellationToken)
    {
        var (problems, generatedCode) = await EditorConfigLookup.CheckAsync(files, fileSystem, cancellationToken).ConfigureAwait(false);
        IReadOnlyDictionary<string, int?> lengths = null;

        if (maximumLineLength == null)
        {
            (var configurationProblems, lengths) = await ConfigurationFileLookup.CheckAsync(files, fileSystem, cancellationToken)
                                                                                .ConfigureAwait(false);

            problems = [.. problems, .. configurationProblems];
        }

        var settings = new Dictionary<string, FileSettings>(PathComparison.Comparer);

        if (problems.Count == 0)
        {
            foreach (var file in files)
            {
                settings[file] = new FileSettings(lengths == null ? maximumLineLength : lengths[file], generatedCode[file]);
            }
        }

        // The sort is stable, so the problems of one file keep the order of their positions
        return ([.. problems.OrderBy(problem => problem.FilePath, StringComparer.Ordinal).Select(problem => problem.ErrorLine)], settings);
    }

    #endregion // Methods
}