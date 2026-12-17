using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs a repository Bash script under <c>scripts/</c> as a separate process, with a controlled environment
/// </summary>
internal static class RepositoryScriptRunner
{
    #region Methods

    /// <summary>
    /// Locates an executable on the current <c>PATH</c>
    /// </summary>
    /// <param name="name">Executable name without a platform-specific extension</param>
    /// <returns>The full path of the executable, or <see langword="null"/> when it cannot be found</returns>
    internal static string FindExecutable(string name)
    {
        var pathVariable = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;

        foreach (var directory in pathVariable.Split(Path.PathSeparator))
        {
            if (string.IsNullOrEmpty(directory))
            {
                continue;
            }

            var candidate = Path.Combine(directory, name);

            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the repository root from the test output directory
    /// </summary>
    /// <returns>Absolute repository-root path</returns>
    internal static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Reihitsu.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the Reihitsu repository root.");
    }

    /// <summary>
    /// Returns the Bash executable, or ends the test as inconclusive where none is available
    /// </summary>
    /// <returns>The full path of Bash</returns>
    internal static string RequireBash()
    {
        if (OperatingSystem.IsWindows() || FindExecutable("bash") is not { } bash)
        {
            Assert.Inconclusive("bash is not available in this environment.");

            return null;
        }

        return bash;
    }

    /// <summary>
    /// Runs a repository script through Bash and captures its exit code and both streams
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="scriptName">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="workingDirectory">Working directory the script is started in</param>
    /// <param name="environment">Environment variables to set; a <see langword="null"/> value removes the variable</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal static async Task<(int ExitCode, string Output, string Error)> RunAsync(string bash, string scriptName, IEnumerable<string> arguments, string workingDirectory, IReadOnlyDictionary<string, string> environment, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo(bash)
                        {
                            WorkingDirectory = workingDirectory,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false
                        };

        startInfo.ArgumentList.Add(Path.Combine(FindRepositoryRoot(), "scripts", scriptName));

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        foreach (var (name, value) in environment)
        {
            if (value == null)
            {
                startInfo.Environment.Remove(name);
            }
            else
            {
                startInfo.Environment[name] = value;
            }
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
}