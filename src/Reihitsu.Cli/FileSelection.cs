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
        return _generatedFileSuffixes.Any(suffix => filePath.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
    }

    #endregion // Methods
}