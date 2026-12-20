using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Creates a temporary git repository with one base commit and one head commit, and runs the text-only proof
/// <c>scripts/proof/verify-text-only.cs</c> over the range between them
/// </summary>
internal sealed class TextOnlyProofFixture : IDisposable
{
    #region Fields

    /// <summary>
    /// Temporary root holding the repository and the empty git configuration
    /// </summary>
    private readonly TemporaryDirectoryFixture _root = new();

    /// <summary>
    /// Environment of every git and proof process: an empty global configuration and no system configuration, so a
    /// signing or hook setting of the machine never reaches the fixture repository
    /// </summary>
    private readonly Dictionary<string, string> _environment;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TextOnlyProofFixture"/> class
    /// </summary>
    internal TextOnlyProofFixture()
    {
        var globalConfiguration = _root.CreateFile("gitconfig", string.Empty);

        RepositoryDirectory = Path.Combine(_root.Path, "repository");

        Directory.CreateDirectory(RepositoryDirectory);

        _environment = new Dictionary<string, string>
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
    /// Working tree of the fixture repository
    /// </summary>
    internal string RepositoryDirectory { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Returns the git executable, or ends the test as inconclusive where none is available
    /// </summary>
    /// <returns>The full path of git</returns>
    internal static string RequireGit()
    {
        var git = RepositoryScriptRunner.FindExecutable(OperatingSystem.IsWindows() ? "git.exe" : "git");

        if (git == null)
        {
            Assert.Inconclusive("git is not available in this environment.");
        }

        return git;
    }

    /// <summary>
    /// Commits every path with a base content, changes the content of every path, commits again, and runs the proof
    /// from the first commit to the second
    /// </summary>
    /// <param name="git">Full path of git</param>
    /// <param name="paths">Repository-relative paths, with forward slashes, that the head commit modifies</param>
    /// <param name="cancellationToken">Token that cancels waiting for a process</param>
    /// <returns>The exit code and the captured output and error text of the proof</returns>
    internal async Task<(int ExitCode, string Output, string Error)> RunProofOverModifiedPathsAsync(string git, IReadOnlyList<string> paths, CancellationToken cancellationToken)
    {
        await RunGitAsync(git, cancellationToken, "init", "--quiet");

        foreach (var path in paths)
        {
            _root.CreateFile(Path.Combine("repository", path), "base\n");
        }

        await RunGitAsync(git, cancellationToken, "add", "--all");
        await RunGitAsync(git, cancellationToken, "commit", "--quiet", "--no-verify", "--message", "base");

        var baseRevision = (await RunGitAsync(git, cancellationToken, "rev-parse", "HEAD")).Trim();

        foreach (var path in paths)
        {
            _root.CreateFile(Path.Combine("repository", path), "head\n");
        }

        await RunGitAsync(git, cancellationToken, "add", "--all");
        await RunGitAsync(git, cancellationToken, "commit", "--quiet", "--no-verify", "--message", "head");

        var proof = Path.Combine(RepositoryPaths.FindRepositoryRoot(), "scripts", "proof", "verify-text-only.cs");

        return await RunAsync(FindDotnet(), ["run", proof, "--", "--repository", RepositoryDirectory, "--base", baseRevision, "--head", "HEAD"], cancellationToken);
    }

    /// <summary>
    /// Locates the <c>dotnet</c> host that runs the proof: the host the test run names, otherwise the one on <c>PATH</c>
    /// </summary>
    /// <returns>The full path of <c>dotnet</c></returns>
    private static string FindDotnet()
    {
        var hostPath = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");

        if (string.IsNullOrEmpty(hostPath) == false
            && File.Exists(hostPath))
        {
            return hostPath;
        }

        var dotnet = RepositoryScriptRunner.FindExecutable(OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");

        Assert.IsNotNull(dotnet, "dotnet is neither named by DOTNET_HOST_PATH nor on PATH.");

        return dotnet;
    }

    /// <summary>
    /// Runs git in the fixture repository and fails the test when it does not succeed
    /// </summary>
    /// <param name="git">Full path of git</param>
    /// <param name="cancellationToken">Token that cancels waiting for git</param>
    /// <param name="arguments">Arguments passed to git</param>
    /// <returns>The standard output of git</returns>
    private async Task<string> RunGitAsync(string git, CancellationToken cancellationToken, params string[] arguments)
    {
        var (exitCode, output, error) = await RunAsync(git, arguments, cancellationToken);

        Assert.AreEqual(0, exitCode, $"git {string.Join(' ', arguments)} failed: {error}");

        return output;
    }

    /// <summary>
    /// Runs a process in the fixture repository with the fixture environment and captures its exit code and both streams
    /// </summary>
    /// <param name="executable">Full path of the executable</param>
    /// <param name="arguments">Arguments passed to the executable</param>
    /// <param name="cancellationToken">Token that cancels waiting for the process</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string executable, IEnumerable<string> arguments, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo(executable)
                        {
                            WorkingDirectory = RepositoryDirectory,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false
                        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        foreach (var (name, value) in _environment)
        {
            startInfo.Environment[name] = value;
        }

        using (var process = new Process
                             {
                                 StartInfo = startInfo
                             })
        {
            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

            await process.WaitForExitAsync(cancellationToken);

            return (process.ExitCode, await outputTask, await errorTask);
        }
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