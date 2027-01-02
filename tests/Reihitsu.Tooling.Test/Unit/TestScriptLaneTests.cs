using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the two lanes of the default run of <c>scripts/test.sh</c>: the analyzer tests run in one lane while the other
/// projects run one after another in the second, the tooling tests first, over builds that ended before. Whatever lane ends
/// first, the run has one report, one exit code, the output of every project in one piece, and one timing line per project.
/// A test shows that two projects run at the same time by holding one of them until the others have ended
/// </summary>
[TestClass]
public sealed class TestScriptLaneTests
{
    #region Constants

    /// <summary>
    /// The longest time a test may take in milliseconds, far above the time the script needs when nothing waits for the held
    /// project
    /// </summary>
    private const int PatienceMilliseconds = 60000;

    /// <summary>
    /// The project of the first lane
    /// </summary>
    private const string AnalyzerProject = "Reihitsu.Analyzer.Test";

    /// <summary>
    /// The project the second lane starts with
    /// </summary>
    private const string ToolingProject = "Reihitsu.Tooling.Test";

    /// <summary>
    /// A project of the second lane that stands in front of the tooling tests in the order of the selection
    /// </summary>
    private const string FormatterProject = "Reihitsu.Formatter.Test";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The test projects of the default run, in the order of its selection, which decides the order of the failure report and
    /// the exit code
    /// </summary>
    private static readonly string[] _defaultRunProjects = [
                                                               AnalyzerProject,
                                                               FormatterProject,
                                                               "Reihitsu.Core.Test",
                                                               "Reihitsu.Cli.Test",
                                                               "Reihitsu.ArchitectureTests",
                                                               ToolingProject,
                                                               "Reihitsu.Playground.Test"
                                                           ];

    /// <summary>
    /// The projects of the second lane
    /// </summary>
    private static readonly string[] _secondLaneProjects = _defaultRunProjects.Where(project => project != AnalyzerProject)
                                                                              .ToArray();

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that every other project of the default run runs to its end while the analyzer tests still run, however the
    /// default run is selected and narrowed
    /// </summary>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow(new string[0])]
    [DataRow(new[] { "--project", "all" })]
    [DataRow(new[] { "--no-build" })]
    [DataRow(new[] { "--filter", "FullyQualifiedName~Sample" })]
    public async Task DefaultRunRunsEveryOtherProjectWhileTheAnalyzerTestsRun(string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.HoldTestsOf(AnalyzerProject);

            // Act
            var run = fixture.RunAsync(bash, arguments, TestContext.CancellationToken);

            await fixture.WaitUntilTestsEndedAsync(run, _secondLaneProjects, TestContext.CancellationToken);

            var ended = ProjectsOf(fixture.ReadEvents(), TestRunEvent.TestEnd);

            fixture.Release();

            var (exitCode, output, error) = await run;

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");
            Assert.AreSequenceEqual(_secondLaneProjects, ended, SequenceOrder.InAnyOrder);
            Assert.AreSequenceEqual(_defaultRunProjects, ProjectsOf(fixture.ReadEvents(), TestRunEvent.TestEnd), SequenceOrder.InAnyOrder);
        }
    }

    /// <summary>
    /// Verifies that the second lane runs one project after another and starts with the tooling tests, so that never more
    /// than two projects run at the same time
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task SecondLaneRunsOneProjectAfterAnotherAndTheToolingTestsFirst()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.SetTestDuration(0.2);

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");

            var laneEvents = TestEventsOf(fixture).Where(entry => entry.Project != AnalyzerProject)
                                                  .ToArray();

            AssertOneAfterAnother(laneEvents);
            Assert.AreEqual(ToolingProject, laneEvents[0].Project);
            Assert.AreSequenceEqual(_secondLaneProjects, ProjectsOf(laneEvents, TestRunEvent.TestStart), SequenceOrder.InAnyOrder);
        }
    }

    /// <summary>
    /// Verifies that every build of the default run ends before the first test starts, so no build replaces a file the tests
    /// of the other lane use, and that no two of its builds run at the same time
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task DefaultRunEndsEveryBuildBeforeTheFirstTest()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");

            var events = fixture.ReadEvents();
            var buildEvents = events.TakeWhile(entry => entry.Kind is TestRunEvent.BuildStart or TestRunEvent.BuildEnd)
                                    .ToArray();

            Assert.IsNotEmpty(buildEvents);
            AssertOneAfterAnother(buildEvents);
            Assert.DoesNotContain(TestRunEvent.BuildStart, events.Skip(buildEvents.Length).Select(entry => entry.Kind).ToArray());
        }
    }

    /// <summary>
    /// Verifies that the cost selection, which also holds the analyzer tests and a second project, still runs one project
    /// after the other: its tests measure time and need an otherwise idle machine
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task CostSelectionRunsOneProjectAfterTheOther()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.SetTestDuration(0.5);

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, ["--project", "cost"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");

            var events = TestEventsOf(fixture);

            AssertOneAfterAnother(events);
            Assert.AreSequenceEqual([AnalyzerProject, FormatterProject], ProjectsOf(events, TestRunEvent.TestStart));
        }
    }

    /// <summary>
    /// Verifies that the output of every project stays in one piece when the other lane runs to its end between two lines of
    /// the analyzer tests: on standard output behind the one heading of its project, and on standard error, where no project
    /// loses a line
    /// </summary>
    /// <param name="logEnabled">Whether the timing log is on, with which the script reads the output line by line</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow(false)]
    [DataRow(true)]
    public async Task DefaultRunKeepsTheOutputOfEveryProjectTogether(bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            // Act
            var (exitCode, output, error) = await RunWithTheAnalyzerTestsEndingLastAsync(fixture, bash);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");

            var outputLines = CapturedOutput.SplitLines(output);
            var errorLines = CapturedOutput.SplitLines(error);

            Assert.HasCount(_defaultRunProjects.Length, outputLines.Where(line => line.StartsWith("==> ", StringComparison.Ordinal)).ToArray());

            foreach (var project in _defaultRunProjects)
            {
                var section = outputLines.SkipWhile(line => line != $"==> tests/{project}/{project}.csproj")
                                         .Skip(1)
                                         .TakeWhile(line => line.StartsWith("==> ", StringComparison.Ordinal) == false)
                                         .Where(line => line.Length > 0)
                                         .ToArray();

                Assert.HasCount(3, section, output);
                Assert.AreEqual($"first line of {project}", section[0]);
                Assert.AreEqual($"last line of {project}", section[1]);
                Assert.Contains($" - {project}.dll ", section[2]);

                var errorLine = Array.IndexOf(errorLines, $"first error line of {project}");

                Assert.IsGreaterThanOrEqualTo(0, errorLine, error);
                Assert.AreEqual($"last error line of {project}", errorLines[errorLine + 1], error);
            }
        }
    }

    /// <summary>
    /// Verifies that the first failing project in the order of the selection decides the exit code and that the one report
    /// at the end names the failing projects of both lanes in that order, although the tooling tests end first and the
    /// analyzer tests last
    /// </summary>
    /// <param name="analyzerExitCode">Exit code of the analyzer tests</param>
    /// <param name="expectedExitCode">Exit code of the first failing project</param>
    /// <param name="expectedReport">The expected report, its lines separated by <c>|</c></param>
    /// <param name="logEnabled">Whether the timing log is on</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow(3, 3, "test.sh: 3 of 7 test project(s) failed:|  Reihitsu.Analyzer.Test|  Reihitsu.Formatter.Test|  Reihitsu.Tooling.Test|", false)]
    [DataRow(3, 3, "test.sh: 3 of 7 test project(s) failed:|  Reihitsu.Analyzer.Test|  Reihitsu.Formatter.Test|  Reihitsu.Tooling.Test|", true)]
    [DataRow(0, 4, "test.sh: 2 of 7 test project(s) failed:|  Reihitsu.Formatter.Test|  Reihitsu.Tooling.Test|", false)]
    [DataRow(0, 4, "test.sh: 2 of 7 test project(s) failed:|  Reihitsu.Formatter.Test|  Reihitsu.Tooling.Test|", true)]
    public async Task DefaultRunReportsTheFailuresInTheOrderOfTheSelection(int analyzerExitCode,
                                                                           int expectedExitCode,
                                                                           string expectedReport,
                                                                           bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            fixture.FailTestsOf((AnalyzerProject, analyzerExitCode), (FormatterProject, 4), (ToolingProject, 5));

            // Act
            var (exitCode, output, error) = await RunWithTheAnalyzerTestsEndingLastAsync(fixture, bash);

            // Assert
            Assert.AreEqual(expectedExitCode, exitCode, $"{output}{error}");
            Assert.EndsWith(expectedReport.Replace('|', '\n'), error);
            Assert.AreSequenceEqual(_defaultRunProjects, ProjectsOf(fixture.ReadEvents(), TestRunEvent.TestEnd), SequenceOrder.InAnyOrder);
        }
    }

    /// <summary>
    /// Verifies that a project of either lane that does not compile is the one project the default run reports as failed, that
    /// its tests do not run from a former build, and that every other project still runs
    /// </summary>
    /// <param name="brokenProject">The project that does not compile</param>
    /// <param name="logEnabled">Whether the timing log is on</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow(AnalyzerProject, false)]
    [DataRow(AnalyzerProject, true)]
    [DataRow(ToolingProject, false)]
    [DataRow(ToolingProject, true)]
    public async Task DefaultRunReportsAProjectThatDoesNotCompileAndRunsTheOthers(string brokenProject, bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            fixture.BreakBuildOf(brokenProject);

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(1, exitCode, $"{output}{error}");
            Assert.Contains(TestLaneFixture.BuildError, $"{output}{error}");
            Assert.EndsWith($"test.sh: 1 of 7 test project(s) failed:\n  {brokenProject}\n", error);
            Assert.AreSequenceEqual(_defaultRunProjects.Where(project => project != brokenProject).ToArray(),
                                    ProjectsOf(fixture.ReadEvents(), TestRunEvent.TestEnd),
                                    SequenceOrder.InAnyOrder);

            if (logEnabled)
            {
                var lines = await TimingLogLine.ReadAllAsync(fixture.LogPath, TestContext.CancellationToken);

                Assert.AreSequenceEqual(_defaultRunProjects, lines.Select(line => line.Values["project"]).ToArray(), SequenceOrder.InAnyOrder);

                foreach (var line in lines)
                {
                    var broken = line.Values["project"] == brokenProject;

                    Assert.AreEqual(broken ? "failure" : "success", line.Values["result"], line.Values["project"]);
                    Assert.AreEqual(broken ? "-" : "0", line.Values["failed"], line.Values["project"]);
                }
            }
        }
    }

    /// <summary>
    /// Verifies that the timing log holds one whole line per project with the counts and the result of that project, and that
    /// the time of a project in the second lane does not reach into the project behind it, although the analyzer tests end
    /// seconds later
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task DefaultRunLogsEveryProjectWithItsOwnCountsAndTime()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.EnableLog();
            fixture.FailTestsOf((ToolingProject, 5));

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, output, error) = await RunWithTheAnalyzerTestsEndingLastAsync(fixture, bash);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(5, exitCode, $"{output}{error}");

            var lines = await TimingLogLine.ReadAllAsync(fixture.LogPath, TestContext.CancellationToken);

            Assert.AreSequenceEqual(_defaultRunProjects, lines.Select(line => line.Values["project"]).ToArray(), SequenceOrder.InAnyOrder);

            foreach (var line in lines)
            {
                var project = line.Values["project"];
                var failed = project == ToolingProject;

                line.AssertTiming(before, after);
                Assert.AreEqual(failed ? "failure" : "success", line.Values["result"], project);
                Assert.AreEqual(failed ? TestLaneFixture.FailedCount : "0", line.Values["failed"], project);
                Assert.AreEqual(project.Length.ToString(CultureInfo.InvariantCulture), line.Values["passed"], project);
            }

            var laneStarts = TestEventsOf(fixture).Where(entry => entry.Kind == TestRunEvent.TestStart && entry.Project != AnalyzerProject)
                                                  .ToArray();

            for (var index = 0; index < laneStarts.Length - 1; index++)
            {
                var line = Array.Find(lines, candidate => candidate.Values["project"] == laneStarts[index].Project);

                Assert.IsLessThanOrEqualTo(laneStarts[index + 1].Time, EndOf(line), laneStarts[index].Project);
            }
        }
    }

    /// <summary>
    /// Verifies that the default run leaves nothing in the temporary directory, whether it passes or fails
    /// </summary>
    /// <param name="exitCode">Exit code of the analyzer tests</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow(0)]
    [DataRow(3)]
    public async Task DefaultRunLeavesNoTemporaryFile(int exitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.EnableLog();
            fixture.FailTestsOf((AnalyzerProject, exitCode));

            // Act
            var (actualExitCode, output, error) = await fixture.RunAsync(bash, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(exitCode, actualExitCode, $"{output}{error}");
            Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.TemporaryDirectory));
        }
    }

    /// <summary>
    /// Verifies that the time of a timing line covers the tests of its project and none of the builds, which all end before
    /// the first test
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task DefaultRunLogsTheTimeOfTheTestsWithoutTheBuilds()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.EnableLog();

            // More than a second, so the start of a build always lies in an earlier second than its end
            fixture.SetBuildDuration(1.1);

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");

            var events = fixture.ReadEvents();
            var lastBuildEnd = events.Where(entry => entry.Kind == TestRunEvent.BuildEnd)
                                     .Max(entry => entry.Time);
            var lines = await TimingLogLine.ReadAllAsync(fixture.LogPath, TestContext.CancellationToken);

            Assert.HasCount(_defaultRunProjects.Length, lines);

            foreach (var line in lines)
            {
                Assert.IsGreaterThanOrEqualTo(lastBuildEnd, StartOf(line), line.Values["project"]);
                AssertCoversItsTests(line, events);
            }
        }
    }

    /// <summary>
    /// Verifies that the timing lines stand in the order the projects finish, not in the order of the selection, and that
    /// each covers the tests of its project
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task DefaultRunLogsTheProjectsInTheOrderTheyFinish()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TestLaneFixture())
        {
            fixture.EnableLog();

            // Act
            var (exitCode, output, error) = await RunWithTheAnalyzerTestsEndingLastAsync(fixture, bash);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");

            var events = fixture.ReadEvents();
            var lines = await TimingLogLine.ReadAllAsync(fixture.LogPath, TestContext.CancellationToken);

            Assert.AreSequenceEqual(ProjectsOf(events, TestRunEvent.TestEnd), lines.Select(line => line.Values["project"]).ToArray());

            foreach (var line in lines)
            {
                AssertCoversItsTests(line, events);
            }
        }
    }

    /// <summary>
    /// Verifies that a default run that is interrupted or terminated while both lanes run tests does not pass, ends every
    /// process of both lanes, starts no further project, and leaves no temporary file
    /// </summary>
    /// <param name="signal">Name of the signal</param>
    /// <param name="toGroup">Whether the signal reaches the process group of the script, as one from the keyboard does, or the script alone</param>
    /// <param name="logEnabled">Whether the timing log is on, with which the script reads the output line by line</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow("INT", true, false)]
    [DataRow("INT", true, true)]
    [DataRow("INT", false, false)]
    [DataRow("INT", false, true)]
    [DataRow("TERM", false, false)]
    [DataRow("TERM", false, true)]
    public async Task StoppedDefaultRunLeavesNoProcessAndNoTemporaryFile(string signal, bool toGroup, bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();
        string[] heldProjects = [AnalyzerProject, ToolingProject];

        using (var fixture = new TestLaneFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            fixture.HoldTestsOf(heldProjects);

            var run = fixture.RunInOwnProcessGroupAsync(bash, TestContext.CancellationToken);

            await fixture.WaitUntilTestsStartedAsync(run, heldProjects, TestContext.CancellationToken);

            // Act
            await fixture.SignalScriptAsync(bash, signal, toGroup, TestContext.CancellationToken);
            await fixture.WaitUntilProcessesEndedAsync(TestContext.CancellationToken);

            var (exitCode, output, error) = await run;

            // Assert
            Assert.AreNotEqual(0, exitCode, $"{output}{error}");
            Assert.AreSequenceEqual(heldProjects, ProjectsOf(fixture.ReadEvents(), TestRunEvent.TestStart), SequenceOrder.InAnyOrder);
            Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.TemporaryDirectory));
        }
    }

    /// <summary>
    /// Asserts that a timing line starts no later than the tests of its project and ends no earlier
    /// </summary>
    /// <param name="line">The line</param>
    /// <param name="events">Events in the order they happened</param>
    private static void AssertCoversItsTests(TimingLogLine line, TestRunEvent[] events)
    {
        var project = line.Values["project"];
        var start = Array.Find(events, entry => entry.Kind == TestRunEvent.TestStart && entry.Project == project);
        var end = Array.Find(events, entry => entry.Kind == TestRunEvent.TestEnd && entry.Project == project);

        Assert.IsLessThanOrEqualTo(start.Time, StartOf(line), project);
        Assert.IsGreaterThanOrEqualTo(end.Time, EndOf(line), project);
    }

    /// <summary>
    /// Asserts that every start is followed by the end of the same project before the next start
    /// </summary>
    /// <param name="events">Starts and ends in the order they happened</param>
    private static void AssertOneAfterAnother(TestRunEvent[] events)
    {
        var order = string.Join(", ", events.Select(entry => $"{entry.Kind} {entry.Project}"));

        Assert.AreEqual(0, events.Length % 2, order);

        foreach (var pair in events.Chunk(2))
        {
            Assert.IsTrue(pair[0].Kind is TestRunEvent.BuildStart or TestRunEvent.TestStart, order);
            Assert.IsTrue(pair[1].Kind is TestRunEvent.BuildEnd or TestRunEvent.TestEnd, order);
            Assert.AreEqual(pair[0].Project, pair[1].Project, order);
        }
    }

    /// <summary>
    /// Returns the starts and ends of test runs
    /// </summary>
    /// <param name="fixture">Fixture the script ran against</param>
    /// <returns>The events in the order they happened</returns>
    private static TestRunEvent[] TestEventsOf(TestLaneFixture fixture)
    {
        return fixture.ReadEvents()
                      .Where(entry => entry.Kind is TestRunEvent.TestStart or TestRunEvent.TestEnd)
                      .ToArray();
    }

    /// <summary>
    /// Returns the projects of the events of one kind
    /// </summary>
    /// <param name="events">Events in the order they happened</param>
    /// <param name="kind">Kind of the events to return</param>
    /// <returns>The project names in the order of their events</returns>
    private static string[] ProjectsOf(TestRunEvent[] events, string kind)
    {
        return events.Where(entry => entry.Kind == kind)
                     .Select(entry => entry.Project)
                     .ToArray();
    }

    /// <summary>
    /// Returns the start a timing line records
    /// </summary>
    /// <param name="line">The line</param>
    /// <returns>The start in whole seconds since the epoch</returns>
    private static long StartOf(TimingLogLine line)
    {
        return DateTimeOffset.Parse(line.Values["start"], CultureInfo.InvariantCulture).ToUnixTimeSeconds();
    }

    /// <summary>
    /// Returns the end a timing line records: its start plus its duration
    /// </summary>
    /// <param name="line">The line</param>
    /// <returns>The end in whole seconds since the epoch</returns>
    private static long EndOf(TimingLogLine line)
    {
        return StartOf(line) + long.Parse(line.Values["seconds"], CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Runs the default run and holds the analyzer tests until the clock shows a later second than the end of every other
    /// project
    /// </summary>
    /// <param name="fixture">Fixture the script runs against</param>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunWithTheAnalyzerTestsEndingLastAsync(TestLaneFixture fixture, string bash)
    {
        fixture.HoldTestsOf(AnalyzerProject);

        var run = fixture.RunAsync(bash, [], TestContext.CancellationToken);

        await fixture.WaitUntilTestsEndedAsync(run, _secondLaneProjects, TestContext.CancellationToken);

        var lastEnd = fixture.ReadEvents()
                             .Max(entry => entry.Time);

        while (DateTimeOffset.UtcNow.ToUnixTimeSeconds() <= lastEnd)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(20), TestContext.CancellationToken);
        }

        fixture.Release();

        return await run;
    }

    #endregion // Methods
}