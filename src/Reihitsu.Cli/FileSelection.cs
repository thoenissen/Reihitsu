using System.Collections.Generic;

using Reihitsu.Cli.Abstractions;

namespace Reihitsu.Cli;

/// <summary>
/// Owns the rule by which <c>reihitsu-format</c> selects the C# files it formats: no file in a <c>bin</c> or <c>obj</c>
/// directory below a directory argument, compared with the platform's path case sensitivity (CLI-006), and no file with a
/// generated-file name, compared case-insensitively (CLI-007). The trivia-free measurement in <c>Reihitsu.Tooling</c> selects
/// its corpus files by this rule too
/// </summary>
internal static class FileSelection
{
    #region Fields

    /// <summary>
    /// File-name endings by which a file is skipped as generated
    /// </summary>
    private static readonly string[] _generatedFileSuffixes = [".Designer.cs", ".g.cs", ".g.i.cs"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Determines whether a file found below a directory argument lies within a <c>bin</c> or <c>obj</c> directory below that
    /// directory. The directory argument itself is absent from the relative path, so it is never an exclusion, whatever its name
    /// </summary>
    /// <param name="filePath">The full path of the file</param>
    /// <param name="selectionRoot">The full path of the directory argument</param>
    /// <returns><see langword="true"/> if the file is in a build output directory; otherwise, <see langword="false"/></returns>
    internal static bool IsInBuildOutputDirectory(string filePath, string selectionRoot)
    {
        var comparer = PathComparison.Comparer;
        var relativePath = Path.GetRelativePath(selectionRoot, filePath);
        var segments = relativePath.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries);

        // The final segment is the file name; only the directory segments before it are exclusions.
        for (var index = 0; index < segments.Length - 1; index++)
        {
            if (comparer.Equals(segments[index], "bin") || comparer.Equals(segments[index], "obj"))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the specified file is a generated file that should be skipped
    /// </summary>
    /// <param name="filePath">The file path to check</param>
    /// <returns><see langword="true"/> if the file is a generated file; otherwise, <see langword="false"/></returns>
    internal static bool IsGeneratedFile(string filePath)
    {
        return Array.Exists(_generatedFileSuffixes, suffix => filePath.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Collects all C# source files from the paths of a run: a file passed as a path, and every file below a directory passed
    /// as a path that lies in no build output directory
    /// </summary>
    /// <param name="paths">The files and directories passed to the run</param>
    /// <param name="fileSystem">The file system abstraction</param>
    /// <returns>A list of file paths to process</returns>
    internal static List<string> CollectFiles(IEnumerable<string> paths, IFileSystem fileSystem)
    {
        var files = new List<string>();

        // Normalize to full paths and track what has already been added so a file passed both directly and via a
        // parent directory (overlapping inputs) is formatted and counted only once. Path case sensitivity is
        // platform-dependent, so dedupe with the CLI's one path comparer.
        var comparer = PathComparison.Comparer;
        var seen = new HashSet<string>(comparer);

        foreach (var path in paths)
        {
            if (fileSystem.FileExists(path))
            {
                if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    AddFile(fileSystem.GetFullPath(path), files, seen);
                }
            }
            else if (fileSystem.DirectoryExists(path))
            {
                var selectionRoot = fileSystem.GetFullPath(path);
                var directoryFiles = fileSystem.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories);

                foreach (var directoryFile in directoryFiles)
                {
                    var fullPath = fileSystem.GetFullPath(directoryFile);

                    if (IsInBuildOutputDirectory(fullPath, selectionRoot) == false)
                    {
                        AddFile(fullPath, files, seen);
                    }
                }
            }
        }

        return files;
    }

    /// <summary>
    /// Adds a file to the collection if it has not already been added
    /// </summary>
    /// <param name="fullPath">The full path of the file</param>
    /// <param name="files">The collection of files being built</param>
    /// <param name="seen">The set of full paths already added</param>
    private static void AddFile(string fullPath, List<string> files, HashSet<string> seen)
    {
        if (seen.Add(fullPath))
        {
            files.Add(fullPath);
        }
    }

    #endregion // Methods
}