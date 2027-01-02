using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs <c>scripts/test.sh</c> in a checkout of its own against a stand-in <c>dotnet</c> that records when the build and the
/// test run of every project start and end, and that can hold the tests of one project, so a test observes which projects
/// run next to each other without building or testing anything and without measuring time
/// </summary>
internal sealed class TestLaneFixture : IDisposable
{
    #region Constants

    /// <summary>
    /// What the build of a broken project prints
    /// </summary>
    internal const string BuildError = "error STANDIN0003: stand-in build error";

    /// <summary>
    /// Number of failed tests in the summary of a failing project
    /// </summary>
    internal const string FailedCount = "3";

    /// <summary>
    /// The stand-in <c>dotnet</c>. A test run prints its first and its last line on both streams and then its summary; the
    /// number of passed tests is the length of the project's name, so the summaries of two projects differ. With
    /// <c>--no-build</c>, a broken project runs from a former build, as the real one does when its output still exists. A held
    /// project waits in a process of its own, which outlives an ended stand-in, as a test host is a process of its own. Tests
    /// that ignore <c>SIGTERM</c> do so from before their recorded start, in every process they consist of
    /// </summary>
    private const string DotnetScript = """
                                        #!/usr/bin/env bash
                                        case "${1:-}" in
                                            --list-sdks) echo "11.0.100 [/stand-in/sdk]"; exit 0 ;;
                                            --version) echo "11.0.100"; exit 0 ;;
                                            build|test) : ;;
                                            *) exit 0 ;;
                                        esac

                                        project=""
                                        builds=1

                                        for argument in "$@"; do
                                            case "$argument" in
                                                --) break ;;
                                                --no-build) builds=0 ;;
                                                *.csproj|*.sln) project="$(basename "${argument%.*}")" ;;
                                            esac
                                        done

                                        record()
                                        {
                                            printf '%s %s %s\n' "$1" "$project" "$(date -u +%s)" >> "$LANE_STATE/events"
                                        }

                                        await_release()
                                        {
                                            ( while [[ -d "$LANE_STATE" && ! -e "$LANE_STATE/released" && ! -e "$LANE_STATE/released-$project" ]]; do sleep 0.05; done )
                                        }

                                        if [[ "$builds" -eq 1 ]]; then
                                            record build-start
                                            sleep "${LANE_BUILD_SECONDS:-0.05}"
                                            if [[ "${LANE_HOLD_BUILD:-}" == "$project" ]]; then await_release; fi
                                            record build-end

                                            if [[ -n "${LANE_BROKEN:-}" && ( "$project" == "$LANE_BROKEN" || "$project" == "Reihitsu" ) ]]; then
                                                echo "$LANE_BROKEN.cs(1,1): $LANE_BUILD_ERROR"

                                                exit 1
                                            fi
                                        fi

                                        if [[ "$1" == "build" ]]; then exit 0; fi

                                        if [[ -n "${LANE_IGNORE_TERM:-}" ]]; then trap '' TERM; fi

                                        record test-start
                                        echo "first line of $project"
                                        echo "first error line of $project" >&2

                                        if [[ " ${LANE_HOLD:-} " == *" $project "* ]]; then
                                            await_release
                                        fi

                                        sleep "${LANE_TEST_SECONDS:-0}"

                                        if [[ -n "${LANE_LONG_OUTPUT:-}" ]]; then seq -f "line %.0f of $project" 1 10000; fi

                                        echo "last line of $project"
                                        echo "last error line of $project" >&2

                                        status=0

                                        for failing in ${LANE_FAILING:-}; do
                                            if [[ "${failing%%=*}" == "$project" ]]; then status="${failing#*=}"; fi
                                        done

                                        if [[ -n "${VSTEST_ARTIFACTS_BASE_DIRECTORY:-}" && ! -d "$VSTEST_ARTIFACTS_BASE_DIRECTORY" ]]; then
                                            echo "stand-in dotnet: the test artifacts directory was removed while $project ran." >&2
                                            status=99
                                        fi

                                        if [[ "$status" -eq 0 ]]; then
                                            echo "Passed!  - Failed:     0, Passed:    ${#project}, Skipped:     0, Total:    ${#project}, Duration: 1 s - $project.dll (net11.0)"
                                        else
                                            echo "Failed!  - Failed:     $LANE_FAILED_COUNT, Passed:    ${#project}, Skipped:     0, Total:    99, Duration: 1 s - $project.dll (net11.0)"
                                        fi

                                        printf '%s' "${LANE_LAST_TEXT:-}"
                                        printf '%s' "${LANE_LAST_TEXT:-}" >&2

                                        record test-end

                                        exit "$status"

                                        """;

    /// <summary>
    /// Records the process ID of the shell and becomes the command of its arguments, which so keeps that ID
    /// </summary>
    private const string RecordProcessScript = """printf '%s\n' "$$" > "$LANE_STATE/script"; exec "$@" """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The longest time the projects next to a held one may take, far above the time the stand-in needs for them
    /// </summary>
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(40);

    /// <summary>
    /// The longest time the processes of a stopped script may take to end
    /// </summary>
    private static readonly TimeSpan _endPatience = TimeSpan.FromSeconds(15);

    /// <summary>
    /// Temporary root holding the stand-in, its state, the log, and the temporary directory of the script
    /// </summary>
    private readonly TemporaryDirectoryFixture _root = new();

    /// <summary>
    /// Checkout whose script runs, so a build of the repository never makes the script wait
    /// </summary>
    private readonly ScriptCheckoutFixture _checkout = new();

    /// <summary>
    /// Environment of the script; a <see langword="null"/> value removes the inherited variable
    /// </summary>
    private readonly Dictionary<string, string> _environment;

    /// <summary>
    /// Directory the stand-in records its state in. Every process of the script inherits its path in its environment, and
    /// no other process does, so the path identifies them
    /// </summary>
    private readonly string _stateDirectory;

    /// <summary>
    /// Path of the file the stand-in records its events in
    /// </summary>
    private readonly string _eventPath;

    /// <summary>
    /// The script whose standard output a test closes, or <see langword="null"/>
    /// </summary>
    private ScriptOutputReader _reader;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TestLaneFixture"/> class
    /// </summary>
    internal TestLaneFixture()
    {
        var dotnet = _root.CreateFile(Path.Combine("bin", "dotnet"), DotnetScript.ReplaceLineEndings("\n"));

        if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
        {
            File.SetUnixFileMode(dotnet, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        _stateDirectory = Path.Combine(_root.Path, "state");
        TemporaryDirectory = Path.Combine(_root.Path, "tmp");
        LogPath = Path.Combine(_root.Path, "timing.log");
        _eventPath = Path.Combine(_stateDirectory, "events");

        Directory.CreateDirectory(_stateDirectory);
        Directory.CreateDirectory(TemporaryDirectory);

        _environment = new Dictionary<string, string>
                       {
                           ["PATH"] = $"{Path.GetDirectoryName(dotnet)}{Path.PathSeparator}{Environment.GetEnvironmentVariable("PATH")}",
                           ["TMPDIR"] = TemporaryDirectory,
                           ["VSTEST_ARTIFACTS_BASE_DIRECTORY"] = null,
                           [TimingLogFixture.LogVariable] = null,
                           [TimingLogFixture.RoleVariable] = null,
                           ["LANE_STATE"] = _stateDirectory,
                           ["LANE_BUILD_ERROR"] = BuildError,
                           ["LANE_FAILED_COUNT"] = FailedCount
                       };
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Temporary directory the script sees
    /// </summary>
    internal string TemporaryDirectory { get; }

    /// <summary>
    /// Path of the timing log, written once <see cref="EnableLog"/> was called
    /// </summary>
    internal string LogPath { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Turns the timing log on
    /// </summary>
    internal void EnableLog()
    {
        _environment[TimingLogFixture.LogVariable] = LogPath;
    }

    /// <summary>
    /// Holds the tests of some projects between their first and their last line until <see cref="Release"/> is called or the
    /// fixture is disposed
    /// </summary>
    /// <param name="projects">Names of the projects</param>
    internal void HoldTestsOf(params string[] projects)
    {
        _environment["LANE_HOLD"] = string.Join(' ', projects);
    }

    /// <summary>
    /// Holds the build of one project until the project is released
    /// </summary>
    /// <param name="project">Name of the project</param>
    internal void HoldBuildOf(string project)
    {
        _environment["LANE_HOLD_BUILD"] = project;
    }

    /// <summary>
    /// Lets everything that is held continue
    /// </summary>
    internal void Release()
    {
        _root.CreateFile("state/released", string.Empty);
    }

    /// <summary>
    /// Lets some projects continue, or not be held when they have not started yet, while the others stay held
    /// </summary>
    /// <param name="projects">Names of the projects</param>
    internal void ReleaseProjects(params string[] projects)
    {
        foreach (var project in projects)
        {
            _root.CreateFile($"state/released-{project}", string.Empty);
        }
    }

    /// <summary>
    /// Makes the tests of every project ignore <c>SIGTERM</c>
    /// </summary>
    internal void IgnoreTerminationInTests()
    {
        _environment["LANE_IGNORE_TERM"] = "1";
    }

    /// <summary>
    /// Makes the tests of every project print more than a pipe and a reader's buffer hold, so the output of a project is never
    /// written as a whole when the reader stops in the middle of it
    /// </summary>
    internal void PrintLongOutput()
    {
        _environment["LANE_LONG_OUTPUT"] = "1";
    }

    /// <summary>
    /// Makes the tests of every project end their output on both streams with a text, to which nothing is added
    /// </summary>
    /// <param name="text">The text</param>
    internal void EndOutputWith(string text)
    {
        _environment["LANE_LAST_TEXT"] = text;
    }

    /// <summary>
    /// Sets how long the tests of every project take, so the runs of two projects started at once overlap
    /// </summary>
    /// <param name="seconds">Duration in seconds</param>
    internal void SetTestDuration(double seconds)
    {
        _environment["LANE_TEST_SECONDS"] = seconds.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sets how long every build takes
    /// </summary>
    /// <param name="seconds">Duration in seconds</param>
    internal void SetBuildDuration(double seconds)
    {
        _environment["LANE_BUILD_SECONDS"] = seconds.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Makes the tests of some projects fail
    /// </summary>
    /// <param name="failingProjects">Names of the projects, each with the exit code of its test run</param>
    internal void FailTestsOf(params (string Project, int ExitCode)[] failingProjects)
    {
        _environment["LANE_FAILING"] = string.Join(' ',
                                                   failingProjects.Select(entry => string.Create(CultureInfo.InvariantCulture,
                                                                                                 $"{entry.Project}={entry.ExitCode}")));
    }

    /// <summary>
    /// Makes one project, and so the solution, not compile
    /// </summary>
    /// <param name="project">Name of the project</param>
    internal void BreakBuildOf(string project)
    {
        _environment["LANE_BROKEN"] = project;
    }

    /// <summary>
    /// Reads the events recorded so far
    /// </summary>
    /// <returns>The events in the order they happened</returns>
    internal TestRunEvent[] ReadEvents()
    {
        return TestRunEvent.ReadAll(_eventPath);
    }

    /// <summary>
    /// Waits until the tests of every given project have ended, or until the script has, and fails the test when that takes
    /// longer than <see cref="_patience"/>
    /// </summary>
    /// <param name="run">The running script</param>
    /// <param name="projects">Names of the projects</param>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal Task WaitUntilTestsEndedAsync(Task run, string[] projects, CancellationToken cancellationToken)
    {
        return WaitUntilRecordedAsync(run, TestRunEvent.TestEnd, projects, cancellationToken);
    }

    /// <summary>
    /// Waits until the tests of every given project have started, or until the script has ended, and fails the test when
    /// that takes longer than <see cref="_patience"/>
    /// </summary>
    /// <param name="run">The running script</param>
    /// <param name="projects">Names of the projects</param>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal Task WaitUntilTestsStartedAsync(Task run, string[] projects, CancellationToken cancellationToken)
    {
        return WaitUntilRecordedAsync(run, TestRunEvent.TestStart, projects, cancellationToken);
    }

    /// <summary>
    /// Runs <c>test.sh</c>
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script and ends it</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal Task<(int ExitCode, string Output, string Error)> RunAsync(string bash, string[] arguments, CancellationToken cancellationToken)
    {
        return RepositoryScriptRunner.RunProcessAsync(bash,
                                                      [Path.Combine(_checkout.RootDirectory, "scripts", "test.sh"), .. arguments],
                                                      _root.Path,
                                                      _environment,
                                                      cancellationToken);
    }

    /// <summary>
    /// Runs <c>test.sh</c> as a terminal starts it: as the leader of a process group of its own, so a signal can reach the
    /// whole group without reaching the test host, and with no signal that ends it ignored. A script inherits an ignored signal
    /// from a test host that runs in the background, and Bash cannot trap one
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script and ends it</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal Task<(int ExitCode, string Output, string Error)> RunInOwnProcessGroupAsync(string bash, CancellationToken cancellationToken)
    {
        return RepositoryScriptRunner.RunProcessAsync(RequireLinuxTool("setsid"),
                                                      [
                                                          "env",
                                                          "--default-signal=HUP,INT,TERM",
                                                          bash,
                                                          "-c",
                                                          RecordProcessScript,
                                                          "bash",
                                                          bash,
                                                          Path.Combine(_checkout.RootDirectory, "scripts", "test.sh")
                                                      ],
                                                      _root.Path,
                                                      _environment,
                                                      cancellationToken);
    }

    /// <summary>
    /// Starts <c>test.sh</c> with its standard output connected to a reader that can close it early, as <c>head</c> does
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="brokenPipeIgnored">Whether the script inherits <c>SIGPIPE</c> ignored, or at its default</param>
    /// <returns>The reader, which the fixture disposes</returns>
    internal ScriptOutputReader StartWithReader(string bash, bool brokenPipeIgnored)
    {
        _reader = new ScriptOutputReader(RepositoryScriptRunner.CreateStartInfo(RequireLinuxTool("setsid"),
                                                                                [
                                                                                    "env",
                                                                                    "--default-signal=HUP,INT,TERM",
                                                                                    brokenPipeIgnored
                                                                                        ? "--ignore-signal=PIPE"
                                                                                        : "--default-signal=PIPE",
                                                                                    bash,
                                                                                    Path.Combine(_checkout.RootDirectory, "scripts", "test.sh")
                                                                                ],
                                                                                _root.Path,
                                                                                _environment));

        return _reader;
    }

    /// <summary>
    /// Runs <c>test.sh</c> in the foreground of a terminal that stops a background process which writes to it
    /// (<c>stty tostop</c>)
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script and ends it</param>
    /// <returns>The exit code and what the terminal showed of both streams, and the error text of the terminal itself</returns>
    internal Task<(int ExitCode, string Output, string Error)> RunOnStoppingTerminalAsync(string bash, CancellationToken cancellationToken)
    {
        // The terminal runs a command line, so the path of the script reaches it in a variable
        _environment["LANE_SCRIPT"] = Path.Combine(_checkout.RootDirectory, "scripts", "test.sh");

        return RepositoryScriptRunner.RunProcessAsync(bash,
                                                      [
                                                          "-c",
                                                          "exec \"$@\" < /dev/null",
                                                          "bash",
                                                          RequireLinuxTool("script"),
                                                          "--quiet",
                                                          "--return",
                                                          "--command",
                                                          "stty tostop && exec bash \"$LANE_SCRIPT\"",
                                                          "/dev/null"
                                                      ],
                                                      _root.Path,
                                                      _environment,
                                                      cancellationToken);
    }

    /// <summary>
    /// Sends a signal to the script that <see cref="RunInOwnProcessGroupAsync"/> started
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="signal">Name of the signal without its prefix</param>
    /// <param name="toGroup">Whether the signal reaches the whole process group, as one from the keyboard does, or the script alone</param>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task SignalScriptAsync(string bash, string signal, bool toGroup, CancellationToken cancellationToken)
    {
        var processId = (await File.ReadAllTextAsync(Path.Combine(_stateDirectory, "script"), cancellationToken)).Trim();
        var (exitCode, _, error) = await RepositoryScriptRunner.RunProcessAsync(bash,
                                                                                [
                                                                                    "-c",
                                                                                    """kill -s "$1" -- "$2" """,
                                                                                    "bash",
                                                                                    signal,
                                                                                    toGroup ? $"-{processId}" : processId
                                                                                ],
                                                                                _root.Path,
                                                                                new Dictionary<string, string>(),
                                                                                cancellationToken);

        Assert.AreEqual(0, exitCode, error);
    }

    /// <summary>
    /// Waits until the script and every process it started have ended, and fails the test when that takes longer than
    /// <see cref="_endPatience"/>
    /// </summary>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task WaitUntilProcessesEndedAsync(CancellationToken cancellationToken)
    {
        var waiting = Stopwatch.StartNew();

        while (FindProcesses() is { Length: > 0 } processIds)
        {
            Assert.IsLessThan(_endPatience,
                              waiting.Elapsed,
                              $"These processes of the script still run: {string.Join("; ", processIds.Select(Describe))}");

            await Task.Delay(TimeSpan.FromMilliseconds(20), cancellationToken);
        }
    }

    /// <summary>
    /// Returns a tool the test starts the script with, or ends the test as inconclusive where the tool or the process list of
    /// Linux is missing
    /// </summary>
    /// <param name="name">Name of the tool</param>
    /// <returns>The full path of the tool</returns>
    private static string RequireLinuxTool(string name)
    {
        var tool = RepositoryScriptRunner.FindExecutable(name);

        if (OperatingSystem.IsLinux() == false || tool == null)
        {
            Assert.Inconclusive($"The test needs {name} and the process list of Linux.");
        }

        return tool;
    }

    /// <summary>
    /// Describes a process by its ID and its command line
    /// </summary>
    /// <param name="processId">ID of the process</param>
    /// <returns>The description</returns>
    private static string Describe(int processId)
    {
        return $"{processId} {ReadProcessFile(processId, "cmdline").Replace('\0', ' ')}";
    }

    /// <summary>
    /// Reads a file that Linux keeps about a process
    /// </summary>
    /// <param name="processId">ID of the process</param>
    /// <param name="name">Name of the file</param>
    /// <returns>The content, empty when the process has ended or belongs to another user</returns>
    private static string ReadProcessFile(int processId, string name)
    {
        try
        {
            return File.ReadAllText($"/proc/{processId}/{name}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Waits until an event of one kind was recorded for every given project, or until the script has ended, and fails the
    /// test when that takes longer than <see cref="_patience"/>
    /// </summary>
    /// <param name="run">The running script</param>
    /// <param name="kind">Kind of the event</param>
    /// <param name="projects">Names of the projects</param>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task WaitUntilRecordedAsync(Task run, string kind, string[] projects, CancellationToken cancellationToken)
    {
        var waiting = Stopwatch.StartNew();
        var missing = projects;

        while (run.IsCompleted == false
               && missing.Length > 0)
        {
            Assert.IsLessThan(_patience, waiting.Elapsed, $"No {kind} in time: {string.Join(", ", missing)}");

            await Task.Delay(TimeSpan.FromMilliseconds(20), cancellationToken);

            missing = projects.Except(ReadEvents().Where(entry => entry.Kind == kind).Select(entry => entry.Project))
                              .ToArray();
        }
    }

    /// <summary>
    /// Finds the running processes of the script by the state directory in their environment
    /// </summary>
    /// <returns>The process IDs, always empty on a system other than Linux</returns>
    private int[] FindProcesses()
    {
        if (OperatingSystem.IsLinux() == false)
        {
            return [];
        }

        var marker = $"LANE_STATE={_stateDirectory}";

        return Directory.EnumerateDirectories("/proc")
                        .Select(directory => int.TryParse(Path.GetFileName(directory),
                                                          NumberStyles.None,
                                                          CultureInfo.InvariantCulture,
                                                          out var processId)
                                                 ? processId
                                                 : 0)
                        .Where(processId => processId > 0
                                            && ReadProcessFile(processId, "environ").Split('\0').Contains(marker, StringComparer.Ordinal))
                        .ToArray();
    }

    /// <summary>
    /// Ends every process of the script that still runs, so none outlives a failed test
    /// </summary>
    private void EndProcesses()
    {
        var waiting = Stopwatch.StartNew();

        while (waiting.Elapsed < _endPatience
               && FindProcesses() is { Length: > 0 } processIds)
        {
            foreach (var processId in processIds)
            {
                try
                {
                    using (var process = Process.GetProcessById(processId))
                    {
                        process.Kill();
                    }
                }
                catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
                {
                    // The process ended since the list was read
                }
            }

            Thread.Sleep(TimeSpan.FromMilliseconds(20));
        }
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        EndProcesses();

        _reader?.Dispose();
        _checkout.Dispose();
        _root.Dispose();
    }

    #endregion // IDisposable
}