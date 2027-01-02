using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs a repository Bash script under <c>scripts/</c>, or another executable, as a separate process, with a controlled
/// environment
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
    /// Locates the <c>dotnet</c> host: the host the test run names, otherwise the one on <c>PATH</c>
    /// </summary>
    /// <returns>The full path of <c>dotnet</c></returns>
    internal static string FindDotnet()
    {
        var hostPath = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");

        if (string.IsNullOrEmpty(hostPath) == false
            && File.Exists(hostPath))
        {
            return hostPath;
        }

        var dotnet = FindExecutable(OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");

        Assert.IsNotNull(dotnet, "dotnet is neither named by DOTNET_HOST_PATH nor on PATH.");

        return dotnet;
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
    internal static Task<(int ExitCode, string Output, string Error)> RunAsync(string bash,
                                                                               string scriptName,
                                                                               IEnumerable<string> arguments,
                                                                               string workingDirectory,
                                                                               IReadOnlyDictionary<string, string> environment,
                                                                               CancellationToken cancellationToken)
    {
        return RunProcessAsync(bash,
                               [Path.Combine(RepositoryPaths.FindRepositoryRoot(), "scripts", scriptName), .. arguments],
                               workingDirectory,
                               environment,
                               cancellationToken);
    }

    /// <summary>
    /// Runs an executable and captures its exit code and both streams. A canceled run ends the executable together with the
    /// processes it started
    /// </summary>
    /// <param name="executable">Full path of the executable</param>
    /// <param name="arguments">Arguments passed to the executable</param>
    /// <param name="workingDirectory">Working directory the executable is started in</param>
    /// <param name="environment">Environment variables to set; a <see langword="null"/> value removes the variable</param>
    /// <param name="cancellationToken">Token that cancels waiting for the executable</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal static async Task<(int ExitCode, string Output, string Error)> RunProcessAsync(string executable,
                                                                                            IEnumerable<string> arguments,
                                                                                            string workingDirectory,
                                                                                            IReadOnlyDictionary<string, string> environment,
                                                                                            CancellationToken cancellationToken)
    {
        using (var process = new Process
                             {
                                 StartInfo = CreateStartInfo(executable, arguments, workingDirectory, environment)
                             })
        {
            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

            try
            {
                await process.WaitForExitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);

                throw;
            }

            return (process.ExitCode, await outputTask, await errorTask);
        }
    }

    /// <summary>
    /// Describes how to start an executable with both streams redirected
    /// </summary>
    /// <param name="executable">Full path of the executable</param>
    /// <param name="arguments">Arguments passed to the executable</param>
    /// <param name="workingDirectory">Working directory the executable is started in</param>
    /// <param name="environment">Environment variables to set; a <see langword="null"/> value removes the variable</param>
    /// <returns>The description</returns>
    internal static ProcessStartInfo CreateStartInfo(string executable,
                                                     IEnumerable<string> arguments,
                                                     string workingDirectory,
                                                     IReadOnlyDictionary<string, string> environment)
    {
        var startInfo = new ProcessStartInfo(executable)
                        {
                            WorkingDirectory = workingDirectory,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false
                        };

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

        return startInfo;
    }

    #endregion // Methods
}