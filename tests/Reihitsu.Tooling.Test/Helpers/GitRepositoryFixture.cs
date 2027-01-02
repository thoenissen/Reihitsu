using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// A temporary directory for a git repository, and the git calls in it, which never see the git configuration of the
/// machine
/// </summary>
internal sealed class GitRepositoryFixture : IDisposable
{
    #region Constants

    /// <summary>
    /// Name of the repository directory below the temporary root
    /// </summary>
    private const string RepositoryDirectoryName = "repository";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Temporary root holding the repository and the empty git configuration
    /// </summary>
    private readonly TemporaryDirectoryFixture _root = new();

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="GitRepositoryFixture"/> class
    /// </summary>
    internal GitRepositoryFixture()
    {
        var globalConfiguration = _root.CreateFile("gitconfig", string.Empty);

        RepositoryDirectory = Path.Combine(_root.Path, RepositoryDirectoryName);

        Directory.CreateDirectory(RepositoryDirectory);

        Environment = new Dictionary<string, string>
                      {
                          ["GIT_CONFIG_GLOBAL"] = globalConfiguration,
                          ["GIT_CONFIG_NOSYSTEM"] = "1",
                          ["GIT_AUTHOR_NAME"] = "Fixture",
                          ["GIT_AUTHOR_EMAIL"] = "fixture@example.invalid",
                          ["GIT_COMMITTER_NAME"] = "Fixture",
                          ["GIT_COMMITTER_EMAIL"] = "fixture@example.invalid"
                      };
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Working tree of the repository
    /// </summary>
    internal string RepositoryDirectory { get; }

    /// <summary>
    /// Environment of every process that runs git in the repository: an empty global configuration and no system
    /// configuration, so a signing or hook setting of the machine never reaches it
    /// </summary>
    internal IReadOnlyDictionary<string, string> Environment { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates or replaces a file in the working tree
    /// </summary>
    /// <param name="relativePath">Repository-relative path of the file</param>
    /// <param name="content">Content of the file</param>
    internal void WriteFile(string relativePath, string content)
    {
        _root.CreateFile(Path.Combine(RepositoryDirectoryName, relativePath), content);
    }

    /// <summary>
    /// Runs git in the repository and fails the test when it does not succeed, or ends the test as inconclusive where no
    /// git is available
    /// </summary>
    /// <param name="cancellationToken">Token that cancels waiting for git</param>
    /// <param name="arguments">Arguments passed to git</param>
    /// <returns>The standard output of git</returns>
    internal async Task<string> RunGitAsync(CancellationToken cancellationToken, params string[] arguments)
    {
        var git = RepositoryScriptRunner.FindExecutable(OperatingSystem.IsWindows() ? "git.exe" : "git");

        if (git == null)
        {
            Assert.Inconclusive("git is not available in this environment.");
        }

        var (exitCode, output, error) = await RepositoryScriptRunner.RunProcessAsync(git,
                                                                                     arguments,
                                                                                     RepositoryDirectory,
                                                                                     Environment,
                                                                                     cancellationToken);

        Assert.AreEqual(0, exitCode, $"git {string.Join(' ', arguments)} failed: {error}");

        return output;
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        // git writes its object files read-only, which blocks a recursive delete on Windows
        if (Directory.Exists(RepositoryDirectory))
        {
            foreach (var file in Directory.GetFiles(RepositoryDirectory, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }
        }

        _root.Dispose();
    }

    #endregion // IDisposable
}