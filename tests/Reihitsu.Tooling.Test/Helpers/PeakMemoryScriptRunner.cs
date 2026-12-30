using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs a repository script and measures the peak memory of the one process that is the script's app, without the script's
/// shell, its build, and every other process of the machine
/// </summary>
internal static class PeakMemoryScriptRunner
{
    #region Constants

    /// <summary>
    /// Directory in which Linux describes every running process
    /// </summary>
    private const string ProcessDirectory = "/proc";

    /// <summary>
    /// Prefix of the line of a process's status file that holds the largest resident memory the process ever had, in
    /// kilobytes
    /// </summary>
    private const string PeakMemoryPrefix = "VmHWM:";

    /// <summary>
    /// Time between two reads of the app's peak memory. The kernel keeps the peak, so a read misses only what the app adds
    /// between the last read and its end
    /// </summary>
    private const int SampleMilliseconds = 25;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Environment of the script. The generation 0 budget is fixed, because the runtime otherwise derives it from the
    /// processor's cache size and the machine's memory, and a machine with a small budget collects so often that it hides
    /// part of what a sweep keeps alive. The glibc setting <c>scripts/test.sh</c> gives a test host is removed, because a
    /// caller of the script does not have it. The build uses no server and no reusable node, so no process that outlives the
    /// script keeps this environment
    /// </summary>
    private static readonly Dictionary<string, string> _environment = new()
                                                                      {
                                                                          ["DOTNET_GCgen0size"] = "0x10000000",
                                                                          ["DOTNET_gcServer"] = "0",
                                                                          ["GLIBC_TUNABLES"] = null,
                                                                          ["UseSharedCompilation"] = "false",
                                                                          ["MSBUILDDISABLENODEREUSE"] = "1"
                                                                      };

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Runs a repository script from the repository root with <c>--no-install</c> and measures the peak memory of its app, or
    /// ends the test as inconclusive where the system does not describe its processes under <c>/proc</c>
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="scriptName">Script file name under <c>scripts/</c></param>
    /// <param name="applicationName">Assembly name of the script's app</param>
    /// <param name="uniqueArgument">The argument that tells the app of this run from the app of another run</param>
    /// <param name="arguments">Arguments passed to the script, <paramref name="uniqueArgument"/> included</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script</param>
    /// <returns>The exit code, the captured output and error text, and the app's peak resident memory in megabytes, 0 when the app was never seen</returns>
    internal static async Task<(int ExitCode, string Output, string Error, long PeakMegabytes)> RunAsync(string bash,
                                                                                                         string scriptName,
                                                                                                         string applicationName,
                                                                                                         string uniqueArgument,
                                                                                                         IEnumerable<string> arguments,
                                                                                                         CancellationToken cancellationToken)
    {
        if (OperatingSystem.IsLinux() == false)
        {
            Assert.Inconclusive("The peak memory of a process is read from /proc, which only Linux provides.");
        }

        var run = RepositoryScriptRunner.RunAsync(bash,
                                                  scriptName,
                                                  [.. arguments, "--no-install"],
                                                  RepositoryPaths.FindRepositoryRoot(),
                                                  _environment,
                                                  cancellationToken);
        string applicationDirectory = null;
        var peakKilobytes = 0L;

        while (run.IsCompleted == false)
        {
            applicationDirectory ??= FindProcessDirectory(applicationName, uniqueArgument);

            if (applicationDirectory != null)
            {
                peakKilobytes = Math.Max(peakKilobytes, ReadPeakKilobytes(applicationDirectory));
            }

            await Task.WhenAny(run, Task.Delay(SampleMilliseconds, CancellationToken.None));
        }

        var (exitCode, output, error) = await run;

        return (exitCode, output, error, peakKilobytes / 1024);
    }

    /// <summary>
    /// Finds the running process of an app: one of its arguments, the executable included, names the app's assembly, with or
    /// without an extension, and another one is the unique argument. The <c>dotnet run</c> process that starts the app names
    /// the app's source file instead
    /// </summary>
    /// <param name="applicationName">Assembly name of the app</param>
    /// <param name="uniqueArgument">The argument that tells the app of this run from the app of another run</param>
    /// <returns>The process's directory under <c>/proc</c>, or <see langword="null"/> while the app does not run</returns>
    private static string FindProcessDirectory(string applicationName, string uniqueArgument)
    {
        return Directory.EnumerateDirectories(ProcessDirectory)
                        .Where(directory => int.TryParse(Path.GetFileName(directory), NumberStyles.None, CultureInfo.InvariantCulture, out _))
                        .FirstOrDefault(directory =>
                                        {
                                            var arguments = ReadProcessFile(directory, "cmdline").Split('\0');

                                            return arguments.Contains(uniqueArgument, StringComparer.Ordinal)
                                                   && Array.Exists(arguments,
                                                                   argument => Path.GetFileName(argument) == applicationName
                                                                               || Path.GetFileName(argument) == $"{applicationName}.dll");
                                        });
    }

    /// <summary>
    /// Reads the largest resident memory a process ever had
    /// </summary>
    /// <param name="directory">The process's directory under <c>/proc</c></param>
    /// <returns>The peak in kilobytes, or 0 when the process has ended</returns>
    private static long ReadPeakKilobytes(string directory)
    {
        var line = Array.Find(CapturedOutput.SplitLines(ReadProcessFile(directory, "status")),
                              candidate => candidate.StartsWith(PeakMemoryPrefix, StringComparison.Ordinal));

        return line == null
                   ? 0
                   : long.Parse(line[PeakMemoryPrefix.Length..].Replace("kB", string.Empty, StringComparison.Ordinal),
                                NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
                                CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Reads a file that describes a process
    /// </summary>
    /// <param name="directory">The process's directory under <c>/proc</c></param>
    /// <param name="fileName">Name of the file</param>
    /// <returns>The file's text, or an empty text when the process has ended or belongs to another user</returns>
    private static string ReadProcessFile(string directory, string fileName)
    {
        try
        {
            return File.ReadAllText(Path.Combine(directory, fileName));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return string.Empty;
        }
    }

    #endregion // Methods
}