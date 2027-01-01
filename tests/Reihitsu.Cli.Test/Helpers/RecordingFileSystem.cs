using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Reihitsu.Cli.Abstractions;

namespace Reihitsu.Cli.Test.Helpers;

/// <summary>
/// A file system that works on the real file system, records every path it reads and writes, can make the read of chosen
/// paths fail, and can hide the configuration files above a directory
/// </summary>
internal sealed class RecordingFileSystem : IFileSystem
{
    #region Fields

    /// <summary>
    /// The real file system
    /// </summary>
    private readonly DefaultFileSystem _inner = new();

    /// <summary>
    /// The paths whose read fails, with the exception the read throws
    /// </summary>
    private readonly ConcurrentDictionary<string, Exception> _failingReads = new(StringComparer.Ordinal);

    /// <summary>
    /// The paths at which no file exists for the run, whatever the real file system holds
    /// </summary>
    private readonly HashSet<string> _hiddenFiles = [with(StringComparer.Ordinal)];

    /// <summary>
    /// The paths read through <see cref="ReadFileAsync"/> and <see cref="ReadTextWithReplacementAsync"/>, in the order of the reads
    /// </summary>
    private readonly ConcurrentQueue<string> _fileReads = new();

    /// <summary>
    /// The paths read through <see cref="ReadSourceHeaderAsync"/>, in the order of the reads
    /// </summary>
    private readonly ConcurrentQueue<string> _headerReads = new();

    /// <summary>
    /// The paths written, in the order of the writes
    /// </summary>
    private readonly ConcurrentQueue<string> _writes = new();

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The paths read through <see cref="ReadFileAsync"/> and <see cref="ReadTextWithReplacementAsync"/>, in the order of the reads
    /// </summary>
    public IReadOnlyList<string> FileReads => [.. _fileReads];

    /// <summary>
    /// The paths read through <see cref="ReadSourceHeaderAsync"/>, in the order of the reads
    /// </summary>
    public IReadOnlyList<string> HeaderReads => [.. _headerReads];

    /// <summary>
    /// The paths written, in the order of the writes
    /// </summary>
    public IReadOnlyList<string> Writes => [.. _writes];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Makes every read of a path, through any reading member, throw an exception
    /// </summary>
    /// <param name="path">The full path</param>
    /// <param name="exception">The exception the read throws</param>
    public void FailReadsOf(string path, Exception exception)
    {
        _failingReads[path] = exception;
    }

    /// <summary>
    /// Hides the <c>reihitsu.json</c> of every directory above a directory, up to the root of the file system, so that a file
    /// below the directory can have no configuration file above it, which the real file system cannot offer below the test
    /// directory of a repository with such a file. To be called before the run
    /// </summary>
    /// <param name="directory">The full path of the directory, whose own files stay visible</param>
    public void HideConfigurationFilesAbove(string directory)
    {
        for (var current = Path.GetDirectoryName(directory); current != null; current = Path.GetDirectoryName(current))
        {
            _hiddenFiles.Add(Path.Combine(current, "reihitsu.json"));
        }
    }

    /// <summary>
    /// Gets every path read, through any reading member, whose file name ends
    /// with <c>.cs</c>
    /// </summary>
    /// <returns>The paths</returns>
    public IReadOnlyList<string> GetSourceFileReads()
    {
        return [.. FileReads.Concat(HeaderReads).Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))];
    }

    /// <summary>
    /// Gets every path read through any reading member whose file name is
    /// <c>reihitsu.json</c>
    /// </summary>
    /// <returns>The paths</returns>
    public IReadOnlyList<string> GetConfigurationFileReads()
    {
        return [.. FileReads.Concat(HeaderReads).Where(path => string.Equals(Path.GetFileName(path), "reihitsu.json", StringComparison.Ordinal))];
    }

    /// <summary>
    /// Throws the exception chosen for a path, if any
    /// </summary>
    /// <param name="path">The path</param>
    private void ThrowIfFailing(string path)
    {
        if (_failingReads.TryGetValue(path, out var exception))
        {
            throw exception;
        }
    }

    #endregion // Methods

    #region IFileSystem

    /// <inheritdoc/>
    public bool FileExists(string path)
    {
        return _hiddenFiles.Contains(path) == false && _inner.FileExists(path);
    }

    /// <inheritdoc/>
    public bool DirectoryExists(string path)
    {
        return _inner.DirectoryExists(path);
    }

    /// <inheritdoc/>
    public Task<FileReadResult> ReadFileAsync(string path, CancellationToken cancellationToken)
    {
        _fileReads.Enqueue(path);

        ThrowIfFailing(path);

        return _inner.ReadFileAsync(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<string> ReadSourceHeaderAsync(string path, CancellationToken cancellationToken)
    {
        _headerReads.Enqueue(path);

        ThrowIfFailing(path);

        return _inner.ReadSourceHeaderAsync(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<string> ReadTextWithReplacementAsync(string path, CancellationToken cancellationToken)
    {
        _fileReads.Enqueue(path);

        ThrowIfFailing(path);

        return _inner.ReadTextWithReplacementAsync(path, cancellationToken);
    }

    /// <inheritdoc/>
    public Task WriteAllTextAsync(string path, string content, Encoding encoding)
    {
        _writes.Enqueue(path);

        return _inner.WriteAllTextAsync(path, content, encoding);
    }

    /// <inheritdoc/>
    public IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption searchOption)
    {
        return _inner.EnumerateFiles(path, searchPattern, searchOption);
    }

    /// <inheritdoc/>
    public string GetFullPath(string path)
    {
        return _inner.GetFullPath(path);
    }

    #endregion // IFileSystem
}