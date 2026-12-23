using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs a Bash script in a process whose stack size is limited with <c>ulimit -s</c>
/// </summary>
internal static class StackLimitedScriptRunner
{
    #region Methods

    /// <summary>
    /// Runs a repository script under a stack limit, from the repository root and with <c>--no-install</c>
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="stackKilobytes">Stack size in kilobytes</param>
    /// <param name="scriptName">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script, in front of <c>--no-install</c></param>
    /// <param name="cancellationToken">Token that cancels waiting for the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal static Task<(int ExitCode, string Output, string Error)> RunRepositoryScriptAsync(string bash,
                                                                                               int stackKilobytes,
                                                                                               string scriptName,
                                                                                               IEnumerable<string> arguments,
                                                                                               CancellationToken cancellationToken)
    {
        return RunAsync(bash,
                        stackKilobytes,
                        Path.Combine(RepositoryPaths.FindRepositoryRoot(), "scripts", scriptName),
                        [.. arguments, "--no-install"],
                        cancellationToken);
    }

    /// <summary>
    /// Runs a script under a stack limit, from the repository root. The script does not start when the limit cannot be set
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="stackKilobytes">Stack size in kilobytes</param>
    /// <param name="scriptPath">Full path of the script</param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal static Task<(int ExitCode, string Output, string Error)> RunAsync(string bash,
                                                                               int stackKilobytes,
                                                                               string scriptPath,
                                                                               IEnumerable<string> arguments,
                                                                               CancellationToken cancellationToken)
    {
        return RepositoryScriptRunner.RunProcessAsync(bash,
                                                      [
                                                          "-c",
                                                          "ulimit -s \"$1\" && shift && exec bash \"$@\"",
                                                          "stack-limit",
                                                          stackKilobytes.ToString(CultureInfo.InvariantCulture),
                                                          scriptPath,
                                                          .. arguments
                                                      ],
                                                      RepositoryPaths.FindRepositoryRoot(),
                                                      new Dictionary<string, string>(),
                                                      cancellationToken);
    }

    #endregion // Methods
}