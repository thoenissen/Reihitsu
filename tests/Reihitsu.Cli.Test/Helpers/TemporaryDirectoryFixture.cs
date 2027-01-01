using System.IO;
using System.Text;

namespace Reihitsu.Cli.Test.Helpers;

/// <summary>
/// Creates and cleans up temporary directories below the test directory for test isolation. The directory above each one ends
/// the search for the <c>.editorconfig</c> and <c>reihitsu.json</c> files of a formatted file, so the files of the repository
/// that holds the test directory never apply to a test. The nearest <c>reihitsu.json</c> of a file is therefore one without any
/// setting when the test creates none; a test of a file below no <c>reihitsu.json</c> at all hides the files above the directory
/// with <see cref="RecordingFileSystem.HideConfigurationFilesAbove"/>
/// </summary>
internal sealed class TemporaryDirectoryFixture : IDisposable
{
    #region Fields

    /// <summary>
    /// Full path of the directory that holds the temporary directory and the configuration files that end the search
    /// </summary>
    private readonly string _isolationDirectory;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Full path of the temporary directory
    /// </summary>
    public string Path { get; }

    #endregion // Properties

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporaryDirectoryFixture"/> class
    /// </summary>
    public TemporaryDirectoryFixture()
    {
        _isolationDirectory = System.IO.Path.Combine(AppContext.BaseDirectory, "ReihitsuCliTest", Guid.NewGuid().ToString("N"));

        Path = System.IO.Path.Combine(_isolationDirectory, "files");

        Directory.CreateDirectory(Path);
        File.WriteAllText(System.IO.Path.Combine(_isolationDirectory, ".editorconfig"), "root = true\n");
        File.WriteAllText(System.IO.Path.Combine(_isolationDirectory, "reihitsu.json"), "{}\n");
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Creates a file with the specified content in the temporary directory
    /// </summary>
    /// <param name="relativePath">The relative path within the temporary directory</param>
    /// <param name="content">The file content</param>
    /// <returns>The full path of the created file</returns>
    public string CreateFile(string relativePath, string content)
    {
        return CreateFile(relativePath, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    /// <summary>
    /// Creates a file with the specified content and encoding in the temporary directory
    /// </summary>
    /// <param name="relativePath">The relative path within the temporary directory</param>
    /// <param name="content">The file content</param>
    /// <param name="encoding">The file encoding</param>
    /// <returns>The full path of the created file</returns>
    public string CreateFile(string relativePath, string content, Encoding encoding)
    {
        var fullPath = System.IO.Path.Combine(Path, relativePath);
        var directory = System.IO.Path.GetDirectoryName(fullPath);

        Directory.CreateDirectory(directory);
        File.WriteAllText(fullPath, content, encoding);

        return fullPath;
    }

    /// <summary>
    /// Creates a file with the specified raw bytes in the temporary directory
    /// </summary>
    /// <param name="relativePath">The relative path within the temporary directory</param>
    /// <param name="content">The raw file bytes</param>
    /// <returns>The full path of the created file</returns>
    public string CreateFile(string relativePath, byte[] content)
    {
        var fullPath = System.IO.Path.Combine(Path, relativePath);
        var directory = System.IO.Path.GetDirectoryName(fullPath);

        Directory.CreateDirectory(directory);
        File.WriteAllBytes(fullPath, content);

        return fullPath;
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Directory.Exists(_isolationDirectory))
        {
            Directory.Delete(_isolationDirectory, recursive: true);
        }
    }

    #endregion // IDisposable
}