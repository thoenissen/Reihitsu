using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Reihitsu.ArchitectureTests.Helpers;

/// <summary>
/// Finds the references that the repository's permanent files make to a file in one folder below <c>squad/</c> whose
/// files are deleted later, such as the notes or the deferred register. The scan reads the text files with a scanned
/// extension and skips the folder itself, whose files may name each other, the documents that
/// <see cref="TemporaryDocuments"/> reports, version control, and build output
/// </summary>
internal static class SquadFolderReferences
{
    #region Constants

    /// <summary>
    /// Version-control directory the scan never enters, next to the build output that
    /// <see cref="BuildOutputDirectories"/> decides
    /// </summary>
    private const string VersionControlDirectory = ".git";

    /// <summary>
    /// Extensions of the text files the scan reads
    /// </summary>
    private static readonly string[] _scannedExtensions = [".md", ".cs", ".sh", ".yml", ".yaml", ".json", ".txt", ".props", ".targets", ".csproj"];

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Scans every text file under <paramref name="root"/> outside the folder <c>squad/&lt;folderName&gt;/</c> and
    /// outside the temporary documents for references to a Markdown file in a folder named
    /// <paramref name="folderName"/>, by repository path or by relative path. A placeholder such as
    /// <c>&lt;slug&gt;</c> does not start with a name character and is not matched
    /// </summary>
    /// <param name="root">Directory to scan</param>
    /// <param name="folderName">Name of the folder segment below <c>squad/</c></param>
    /// <param name="isReportedName">Decides from the referenced file name whether a reference is a finding</param>
    /// <returns>One <c>path:line: reference</c> entry per reported reference, with the path relative to <paramref name="root"/></returns>
    internal static List<string> Find(string root, string folderName, Func<string, bool> isReportedName)
    {
        var folder = $"squad/{folderName}/";
        var referencePattern = new Regex($@"(?<![A-Za-z0-9_.-]){Regex.Escape(folderName)}/(?<name>[A-Za-z0-9][A-Za-z0-9._-]*\.md)");
        var findings = new List<string>();

        foreach (var filePath in EnumerateScannedFiles(root))
        {
            var relativePath = Path.GetRelativePath(root, filePath).Replace('\\', '/');

            if (relativePath.StartsWith(folder, StringComparison.Ordinal)
                || TemporaryDocuments.IsTemporary(relativePath))
            {
                continue;
            }

            var lines = File.ReadAllLines(filePath);

            for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                foreach (Match match in referencePattern.Matches(lines[lineIndex]))
                {
                    if (isReportedName(match.Groups["name"].Value))
                    {
                        findings.Add($"{relativePath}:{lineIndex + 1}: {match.Value}");
                    }
                }
            }
        }

        return findings;
    }

    /// <summary>
    /// Enumerates the text files with a scanned extension below <paramref name="directory"/>, skipping version
    /// control and build output
    /// </summary>
    /// <param name="directory">Directory to enumerate</param>
    /// <returns>The full paths of the files to scan</returns>
    private static IEnumerable<string> EnumerateScannedFiles(string directory)
    {
        foreach (var filePath in Directory.EnumerateFiles(directory))
        {
            if (_scannedExtensions.Contains(Path.GetExtension(filePath), StringComparer.OrdinalIgnoreCase))
            {
                yield return filePath;
            }
        }

        foreach (var subdirectory in Directory.EnumerateDirectories(directory))
        {
            var directoryName = Path.GetFileName(subdirectory);

            if (string.Equals(directoryName, VersionControlDirectory, StringComparison.OrdinalIgnoreCase)
                || BuildOutputDirectories.IsBuildOutputDirectoryName(directoryName))
            {
                continue;
            }

            foreach (var filePath in EnumerateScannedFiles(subdirectory))
            {
                yield return filePath;
            }
        }
    }

    #endregion // Methods
}