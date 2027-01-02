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
    /// <c>--no-build</c>, a broken project runs from a former build, as the real one does when its output still exists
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

                                        if [[ "$builds" -eq 1 ]]; then
                                            record build-start
                                            sleep 0.05
                                            record build-end

                                            if [[ -n "${LANE_BROKEN:-}" && ( "$project" == "$LANE_BROKEN" || "$project" == "Reihitsu" ) ]]; then
                                                echo "$LANE_BROKEN.cs(1,1): $LANE_BUILD_ERROR"

                                                exit 1
                                            fi
                                        fi

                                        if [[ "$1" == "build" ]]; then exit 0; fi

                                        record test-start
                                        echo "first line of $project"
                                        echo "first error line of $project" >&2

                                        if [[ "${LANE_HOLD:-}" == "$project" ]]; then
                                            while [[ -d "$LANE_STATE" && ! -e "$LANE_STATE/released" ]]; do sleep 0.05; done
                                        fi

                                        sleep "${LANE_TEST_SECONDS:-0}"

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

                                        record test-end

                                        exit "$status"

                                        """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The longest time the projects next to a held one may take, far above the time the stand-in needs for them
    /// </summary>
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(40);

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
    /// Path of the file the stand-in records its events in
    /// </summary>
    private readonly string _eventPath;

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

        var stateDirectory = Path.Combine(_root.Path, "state");

        TemporaryDirectory = Path.Combine(_root.Path, "tmp");
        LogPath = Path.Combine(_root.Path, "timing.log");
        _eventPath = Path.Combine(stateDirectory, "events");

        Directory.CreateDirectory(stateDirectory);
        Directory.CreateDirectory(TemporaryDirectory);

        _environment = new Dictionary<string, string>
                       {
                           ["PATH"] = $"{Path.GetDirectoryName(dotnet)}{Path.PathSeparator}{Environment.GetEnvironmentVariable("PATH")}",
                           ["TMPDIR"] = TemporaryDirectory,
                           ["VSTEST_ARTIFACTS_BASE_DIRECTORY"] = null,
                           [TimingLogFixture.LogVariable] = null,
                           [TimingLogFixture.RoleVariable] = null,
                           ["LANE_STATE"] = stateDirectory,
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
    /// Holds the tests of one project between its first and its last line until <see cref="Release"/> is called or the
    /// fixture is disposed
    /// </summary>
    /// <param name="project">Name of the project</param>
    internal void HoldTestsOf(string project)
    {
        _environment["LANE_HOLD"] = project;
    }

    /// <summary>
    /// Lets the held tests continue
    /// </summary>
    internal void Release()
    {
        _root.CreateFile("state/released", string.Empty);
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
    internal async Task WaitUntilTestsEndedAsync(Task run, string[] projects, CancellationToken cancellationToken)
    {
        var waiting = Stopwatch.StartNew();
        var missing = projects;

        while (run.IsCompleted == false
               && missing.Length > 0)
        {
            Assert.IsLessThan(_patience, waiting.Elapsed, $"These projects did not end while another one was held: {string.Join(", ", missing)}");

            await Task.Delay(TimeSpan.FromMilliseconds(20), cancellationToken);

            missing = projects.Except(ReadEvents().Where(entry => entry.Kind == TestRunEvent.TestEnd).Select(entry => entry.Project))
                              .ToArray();
        }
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

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _checkout.Dispose();
        _root.Dispose();
    }

    #endregion // IDisposable
}