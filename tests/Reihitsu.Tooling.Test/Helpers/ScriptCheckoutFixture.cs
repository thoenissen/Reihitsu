using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// A temporary checkout with a copy of the repository's Bash scripts, for tests that measure how long a script waits. The
/// scripts lock the checkout they belong to, so a build of the real one never makes the copies wait
/// </summary>
internal sealed class ScriptCheckoutFixture : IDisposable
{
    #region Fields

    /// <summary>
    /// Temporary directory that is the root of the checkout
    /// </summary>
    private readonly TemporaryDirectoryFixture _root = new();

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
            Directory.CreateDirectory(Path.Combine(_root.Path, directory));

            foreach (var script in Directory.EnumerateFiles(Path.Combine(repositoryRoot, directory), "*.sh"))
            {
                File.Copy(script, Path.Combine(_root.Path, directory, Path.GetFileName(script)));
            }
        }
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Full path of the root of the checkout
    /// </summary>
    internal string RootDirectory => _root.Path;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Makes the checkout a git repository with one empty commit, which the scripts that compare revisions need
    /// </summary>
    /// <param name="cancellationToken">Token that cancels waiting for git</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task CreateCommitAsync(CancellationToken cancellationToken)
    {
        await RunGitAsync(["init", "--quiet"], cancellationToken);
        await RunGitAsync(["commit", "--quiet", "--no-verify", "--allow-empty", "--message", "base"], cancellationToken);
    }

    /// <summary>
    /// Runs git in the checkout, without the configuration of the machine, and fails the test when it does not succeed
    /// </summary>
    /// <param name="arguments">Arguments passed to git</param>
    /// <param name="cancellationToken">Token that cancels waiting for git</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task RunGitAsync(string[] arguments, CancellationToken cancellationToken)
    {
        var environment = new Dictionary<string, string>
                          {
                              ["GIT_CONFIG_GLOBAL"] = "/dev/null",
                              ["GIT_CONFIG_NOSYSTEM"] = "1",
                              ["GIT_AUTHOR_NAME"] = "Fixture",
                              ["GIT_AUTHOR_EMAIL"] = "fixture@example.invalid",
                              ["GIT_COMMITTER_NAME"] = "Fixture",
                              ["GIT_COMMITTER_EMAIL"] = "fixture@example.invalid"
                          };

        var (exitCode, _, error) = await RepositoryScriptRunner.RunProcessAsync(TextOnlyProofFixture.RequireGit(), arguments, _root.Path, environment, cancellationToken);

        Assert.AreEqual(0, exitCode, $"git {string.Join(' ', arguments)} failed: {error}");
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _root.Dispose();
    }

    #endregion // IDisposable
}