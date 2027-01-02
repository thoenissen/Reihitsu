using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Creates a temporary git repository with one base commit and one head commit, and runs the text-only proof
/// <c>scripts/proof/verify-text-only.cs</c> over the range between them
/// </summary>
internal sealed class TextOnlyProofFixture : IDisposable
{
    #region Fields

    /// <summary>
    /// Repository the proof runs over
    /// </summary>
    private readonly GitRepositoryFixture _repository = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Commits every path with a base content, changes the content of every path, commits again, and runs the proof
    /// from the first commit to the second
    /// </summary>
    /// <param name="paths">Repository-relative paths, with forward slashes, that the head commit modifies</param>
    /// <param name="cancellationToken">Token that cancels waiting for a process</param>
    /// <returns>The exit code and the captured output and error text of the proof</returns>
    internal async Task<(int ExitCode, string Output, string Error)> RunProofOverModifiedPathsAsync(IReadOnlyList<string> paths,
                                                                                                    CancellationToken cancellationToken)
    {
        await _repository.RunGitAsync(cancellationToken, "init", "--quiet");

        foreach (var path in paths)
        {
            _repository.WriteFile(path, "base\n");
        }

        await _repository.RunGitAsync(cancellationToken, "add", "--all");
        await _repository.RunGitAsync(cancellationToken, "commit", "--quiet", "--no-verify", "--message", "base");

        var baseRevision = (await _repository.RunGitAsync(cancellationToken, "rev-parse", "HEAD")).Trim();

        foreach (var path in paths)
        {
            _repository.WriteFile(path, "head\n");
        }

        await _repository.RunGitAsync(cancellationToken, "add", "--all");
        await _repository.RunGitAsync(cancellationToken, "commit", "--quiet", "--no-verify", "--message", "head");

        var proof = Path.Combine(RepositoryPaths.FindRepositoryRoot(), "scripts", "proof", "verify-text-only.cs");

        return await RepositoryScriptRunner.RunProcessAsync(RepositoryScriptRunner.FindDotnet(),
                                                            [
                                                                "run",
                                                                proof,
                                                                "--",
                                                                "--repository",
                                                                _repository.RepositoryDirectory,
                                                                "--base",
                                                                baseRevision,
                                                                "--head",
                                                                "HEAD"
                                                            ],
                                                            _repository.RepositoryDirectory,
                                                            _repository.Environment,
                                                            cancellationToken);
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