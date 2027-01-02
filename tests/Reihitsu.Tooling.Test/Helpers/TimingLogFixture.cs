using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs <c>scripts/test.sh</c> or <c>scripts/build.sh</c> against a stand-in <c>dotnet</c>, in a temporary working
/// directory and home directory, so a test observes the timing log the script writes without building or testing anything
/// </summary>
internal sealed class TimingLogFixture : IDisposable
{
    #region Constants

    /// <summary>
    /// The variable that names the timing log; without it, or with it empty, no line is written
    /// </summary>
    internal const string LogVariable = "REIHITSU_TIMING_LOG";

    /// <summary>
    /// The variable that names the calling squad role
    /// </summary>
    internal const string RoleVariable = "SQUAD_ROLE";

    /// <summary>
    /// The summary line <c>dotnet test</c> prints at minimal verbosity for a passing test project
    /// </summary>
    internal const string PassedSummary = "Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 87 ms - Reihitsu.Tooling.Test.dll (net11.0)";

    /// <summary>
    /// The summary line <c>dotnet test</c> prints at minimal verbosity for a test project with failing and skipped tests
    /// </summary>
    internal const string FailedSummary = "Failed!  - Failed:     2, Passed:    15, Skipped:     3, Total:    20, Duration: 1 s - Reihitsu.Tooling.Test.dll (net11.0)";

    /// <summary>
    /// The summary line <c>dotnet test</c> prints at minimal verbosity for a test project whose every run test ended
    /// skipped or inconclusive, verbatim from a real run: one space in front of the dash
    /// </summary>
    internal const string SkippedSummary = "Skipped! - Failed:     0, Passed:     0, Skipped:     2, Total:     2, Duration: 61 ms - Reihitsu.Tooling.Test.dll (net11.0)";

    /// <summary>
    /// Separates two arguments of one recorded invocation of the stand-in <c>dotnet</c>
    /// </summary>
    private const char ArgumentSeparator = '\u001f';

    /// <summary>
    /// The stand-in <c>dotnet</c>: it reports a .NET 11 SDK, a <c>build</c> of a <c>.csproj</c>, which <c>scripts/test.sh</c>
    /// may run in front of <c>dotnet test</c>, succeeds without a record or an output, and for every other command it appends its arguments as one
    /// line, in one write because two projects can run at the same time, to the file <c>FAKE_DOTNET_ARGUMENTS</c> names when that variable is set, and appends the name of the
    /// <c>.csproj</c> argument, without its extension, to the file <c>FAKE_DOTNET_CALLS</c> names; when that project is
    /// listed as <c>name=code</c> in <c>FAKE_DOTNET_FAILING_PROJECTS</c>, it prints a failing test summary and exits with
    /// that code; otherwise it optionally sleeps, prints the text of <c>FAKE_DOTNET_OUTPUT</c> followed by a line feed
    /// unless <c>FAKE_DOTNET_UNTERMINATED</c> is set, and exits with <c>FAKE_DOTNET_EXIT</c>
    /// </summary>
    private const string FakeDotnetScript = "#!/usr/bin/env bash\n"
                                            + "case \"${1:-}\" in\n"
                                            + "    --list-sdks) echo \"11.0.100 [/fake/sdk]\"; exit 0 ;;\n"
                                            + "    --version) echo \"11.0.100\"; exit 0 ;;\n"
                                            + "esac\n"
                                            + "if [[ \"${1:-}\" == \"build\" && \" $* \" == *\".csproj \"* ]]; then exit 0; fi\n"
                                            + "if [[ -n \"${FAKE_DOTNET_ARGUMENTS:-}\" ]]; then printf -v fake_arguments '%s\\037' \"$@\"; printf '%s\\n' \"$fake_arguments\" >> \"$FAKE_DOTNET_ARGUMENTS\"; fi\n"
                                            + "fake_project=\"\"\n"
                                            + "for fake_argument in \"$@\"; do\n"
                                            + "    case \"$fake_argument\" in *.csproj) fake_project=\"$(basename \"$fake_argument\" .csproj)\" ;; esac\n"
                                            + "done\n"
                                            + "if [[ -n \"${FAKE_DOTNET_CALLS:-}\" && -n \"$fake_project\" ]]; then printf '%s\\n' \"$fake_project\" >> \"$FAKE_DOTNET_CALLS\"; fi\n"
                                            + "for fake_failing in ${FAKE_DOTNET_FAILING_PROJECTS:-}; do\n"
                                            + "    if [[ -n \"$fake_project\" && \"${fake_failing%%=*}\" == \"$fake_project\" ]]; then\n"
                                            + "        printf 'Failed!  - Failed:     1, Passed:     4, Skipped:     0, Total:     5, Duration: 1 s - %s.dll (net11.0)\\n' \"$fake_project\"\n"
                                            + "        exit \"${fake_failing#*=}\"\n"
                                            + "    fi\n"
                                            + "done\n"
                                            + "if [[ -n \"${FAKE_DOTNET_SLEEP:-}\" ]]; then sleep \"$FAKE_DOTNET_SLEEP\"; fi\n"
                                            + "if [[ -n \"${FAKE_DOTNET_OUTPUT:-}\" ]]; then printf '%s' \"$FAKE_DOTNET_OUTPUT\"; fi\n"
                                            + "if [[ -n \"${FAKE_DOTNET_OUTPUT:-}\" && -z \"${FAKE_DOTNET_UNTERMINATED:-}\" ]]; then printf '\\n'; fi\n"
                                            + "exit \"${FAKE_DOTNET_EXIT:-0}\"\n";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Temporary root holding the stand-in, the working directory, and the home directory
    /// </summary>
    private readonly TemporaryDirectoryFixture _root = new();

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TimingLogFixture"/> class
    /// </summary>
    internal TimingLogFixture()
    {
        var dotnet = _root.CreateFile(Path.Combine("bin", "dotnet"), FakeDotnetScript);

        if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
        {
            File.SetUnixFileMode(dotnet, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        BinDirectory = Path.GetDirectoryName(dotnet);
        WorkingDirectory = System.IO.Path.Combine(_root.Path, "work");
        HomeDirectory = System.IO.Path.Combine(_root.Path, "home");
        LogDirectory = System.IO.Path.Combine(_root.Path, "logs");

        Directory.CreateDirectory(WorkingDirectory);
        Directory.CreateDirectory(HomeDirectory);
        Directory.CreateDirectory(LogDirectory);

        Environment = new Dictionary<string, string>
                      {
                          ["PATH"] = $"{BinDirectory}{System.IO.Path.PathSeparator}{System.Environment.GetEnvironmentVariable("PATH")}",
                          ["HOME"] = HomeDirectory,
                          ["XDG_STATE_HOME"] = System.IO.Path.Combine(HomeDirectory, ".local", "state"),
                          ["XDG_CACHE_HOME"] = System.IO.Path.Combine(HomeDirectory, ".cache"),
                          ["XDG_DATA_HOME"] = System.IO.Path.Combine(HomeDirectory, ".local", "share"),
                          ["TMPDIR"] = HomeDirectory,
                          [LogVariable] = null,
                          [RoleVariable] = null,
                          ["FAKE_DOTNET_OUTPUT"] = null,
                          ["FAKE_DOTNET_EXIT"] = null,
                          ["FAKE_DOTNET_UNTERMINATED"] = null,
                          ["FAKE_DOTNET_SLEEP"] = null,
                          ["FAKE_DOTNET_ARGUMENTS"] = null,
                          ["FAKE_DOTNET_CALLS"] = null,
                          ["FAKE_DOTNET_FAILING_PROJECTS"] = null
                      };
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Directory holding the stand-in <c>dotnet</c>
    /// </summary>
    internal string BinDirectory { get; }

    /// <summary>
    /// Working directory the script is started in
    /// </summary>
    internal string WorkingDirectory { get; }

    /// <summary>
    /// Home directory the script sees, also its temporary and XDG directories
    /// </summary>
    internal string HomeDirectory { get; }

    /// <summary>
    /// Directory for a timing log a test names
    /// </summary>
    internal string LogDirectory { get; }

    /// <summary>
    /// Environment of the script; a <see langword="null"/> value removes the inherited variable
    /// </summary>
    internal Dictionary<string, string> Environment { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Lists every file below a directory, relative to it
    /// </summary>
    /// <param name="directory">Directory to list</param>
    /// <returns>Relative paths of every file</returns>
    internal static string[] ListFiles(string directory)
    {
        return Directory.GetFiles(directory, "*", SearchOption.AllDirectories)
                        .Select(path => System.IO.Path.GetRelativePath(directory, path))
                        .ToArray();
    }

    /// <summary>
    /// Reads the invocations the stand-in <c>dotnet</c> recorded, in the order it was called
    /// </summary>
    /// <param name="path">File <see cref="RecordDotnetArguments"/> returned</param>
    /// <param name="cancellationToken">Token that cancels the read</param>
    /// <returns>The arguments of every invocation; none when the stand-in was never called</returns>
    internal static async Task<string[][]> ReadDotnetInvocationsAsync(string path, CancellationToken cancellationToken)
    {
        if (File.Exists(path) == false)
        {
            return [];
        }

        var lines = await File.ReadAllLinesAsync(path, cancellationToken);

        return lines.Where(line => line.Length > 0)
                    .Select(line => line.TrimEnd(ArgumentSeparator).Split(ArgumentSeparator))
                    .ToArray();
    }

    /// <summary>
    /// Reads the test projects the stand-in <c>dotnet</c> ran, in run order
    /// </summary>
    /// <param name="path">The file <see cref="RecordTestProjectRuns"/> returned</param>
    /// <returns>The project names; empty when no project ran</returns>
    internal static string[] ReadTestProjectRuns(string path)
    {
        return File.Exists(path)
                   ? File.ReadAllLines(path)
                   : [];
    }

    /// <summary>
    /// Points the timing log at a file in <see cref="LogDirectory"/>
    /// </summary>
    /// <returns>The full path of the timing log</returns>
    internal string EnableLog()
    {
        var path = System.IO.Path.Combine(LogDirectory, "timing.log");

        Environment[LogVariable] = path;

        return path;
    }

    /// <summary>
    /// Points the timing log at a file in a directory that does not exist, so no line can be appended
    /// </summary>
    /// <returns>The full path of the timing log</returns>
    internal string EnableUnwritableLog()
    {
        var path = System.IO.Path.Combine(LogDirectory, "missing", "timing.log");

        Environment[LogVariable] = path;

        return path;
    }

    /// <summary>
    /// Makes the stand-in <c>dotnet</c> record the arguments of every build or test command into a file in
    /// <see cref="LogDirectory"/>, one line per invocation
    /// </summary>
    /// <returns>The full path of the file holding the recorded invocations</returns>
    internal string RecordDotnetArguments()
    {
        var path = System.IO.Path.Combine(LogDirectory, "dotnet-arguments.txt");

        Environment["FAKE_DOTNET_ARGUMENTS"] = path;

        return path;
    }

    /// <summary>
    /// Sets what the stand-in <c>dotnet</c> prints and the exit code it returns for a build or test command
    /// </summary>
    /// <param name="output">Text printed to standard output, or <see langword="null"/> for none</param>
    /// <param name="exitCode">Exit code</param>
    internal void SetDotnetResult(string output, int exitCode)
    {
        Environment["FAKE_DOTNET_OUTPUT"] = output;
        Environment["FAKE_DOTNET_EXIT"] = exitCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Makes the stand-in <c>dotnet</c> fail the given test projects: each prints a failing test summary naming its
    /// assembly and exits with its code, while every other project prints and exits as <see cref="SetDotnetResult"/> says
    /// </summary>
    /// <param name="failingProjects">Test project names without <c>.csproj</c>, each with the exit code of its run</param>
    internal void FailProjects(params (string Project, int ExitCode)[] failingProjects)
    {
        Environment["FAKE_DOTNET_FAILING_PROJECTS"] = string.Join(" ",
                                                                  failingProjects.Select(entry => string.Create(System.Globalization.CultureInfo.InvariantCulture,
                                                                                                                $"{entry.Project}={entry.ExitCode}")));
    }

    /// <summary>
    /// Makes the stand-in <c>dotnet</c> record the test project of every run, one name per line, in a file outside the
    /// working, home, and log directories
    /// </summary>
    /// <returns>The full path of the file</returns>
    internal string RecordTestProjectRuns()
    {
        var path = System.IO.Path.Combine(_root.Path, "dotnet-calls.txt");

        Environment["FAKE_DOTNET_CALLS"] = path;

        return path;
    }

    /// <summary>
    /// Makes the stand-in <c>dotnet</c> end its output without a line feed after the last line
    /// </summary>
    internal void LeaveLastLineUnterminated()
    {
        Environment["FAKE_DOTNET_UNTERMINATED"] = "1";
    }

    /// <summary>
    /// Runs a repository script in <see cref="WorkingDirectory"/> with <see cref="Environment"/>
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="scriptName">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal Task<(int ExitCode, string Output, string Error)> RunAsync(string bash,
                                                                        string scriptName,
                                                                        string[] arguments,
                                                                        CancellationToken cancellationToken)
    {
        return RepositoryScriptRunner.RunAsync(bash, scriptName, arguments, WorkingDirectory, Environment, cancellationToken);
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