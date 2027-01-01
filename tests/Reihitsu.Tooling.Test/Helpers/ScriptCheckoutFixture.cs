using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// A temporary checkout with a copy of the repository's Bash scripts, for tests that measure how long a script waits or
/// that decide which files the checkout changes. The scripts lock the checkout they belong to, so a build of the real one
/// never makes the copies wait
/// </summary>
internal sealed class ScriptCheckoutFixture : IDisposable
{
    #region Fields

    /// <summary>
    /// Repository directory that is the root of the checkout
    /// </summary>
    private readonly GitRepositoryFixture _repository = new();

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="ScriptCheckoutFixture"/> class
    /// </summary>
    internal ScriptCheckoutFixture()
    {
        var repositoryRoot = RepositoryPaths.FindRepositoryRoot();

        foreach (var directory in new[] { "scripts", Path.Combine("scripts", "lib") })
        {
            Directory.CreateDirectory(Path.Combine(RootDirectory, directory));

            foreach (var script in Directory.EnumerateFiles(Path.Combine(repositoryRoot, directory), "*.sh"))
            {
                File.Copy(script, Path.Combine(RootDirectory, directory, Path.GetFileName(script)));
            }
        }
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Full path of the root of the checkout
    /// </summary>
    internal string RootDirectory => _repository.RepositoryDirectory;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Makes the checkout a git repository with one empty commit, which the scripts that compare revisions need
    /// </summary>
    /// <param name="cancellationToken">Token that cancels waiting for git</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task CreateCommitAsync(CancellationToken cancellationToken)
    {
        await _repository.RunGitAsync(cancellationToken, "init", "--quiet");
        await _repository.RunGitAsync(cancellationToken, "commit", "--quiet", "--no-verify", "--allow-empty", "--message", "base");
    }

    /// <summary>
    /// Adds empty files to the index of the checkout, so a comparison of <c>HEAD</c> with the working tree lists them
    /// </summary>
    /// <param name="fileNames">Names of the files, created in the root of the checkout</param>
    /// <param name="cancellationToken">Token that cancels waiting for git</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task StageFilesAsync(IEnumerable<string> fileNames, CancellationToken cancellationToken)
    {
        foreach (var fileName in fileNames)
        {
            _repository.WriteFile(fileName, string.Empty);
        }

        await _repository.RunGitAsync(cancellationToken, "add", "--all");
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _repository.Dispose();
    }

    #endregion // IDisposable
}