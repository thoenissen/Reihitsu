using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for how <c>scripts/test.sh</c> handles a failing test project: it runs every selected project, reports every
/// failing project on standard error at the end, and exits with the exit code of the first failing project, with the
/// timing log on and off
/// </summary>
[TestClass]
public sealed class TestScriptFailureReportTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "test.sh";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The test projects of the default run, in the order of its selection, which decides the first failing one
    /// </summary>
    private static readonly string[] _defaultRunProjects = [
                                                               "Reihitsu.Analyzer.Test",
                                                               "Reihitsu.Formatter.Test",
                                                               "Reihitsu.Core.Test",
                                                               "Reihitsu.Cli.Test",
                                                               "Reihitsu.ArchitectureTests",
                                                               "Reihitsu.Tooling.Test",
                                                               "Reihitsu.Playground.Test"
                                                           ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that one failing project of the default run — the first, one in the middle, or the last — does not stop
    /// the run: every project runs, the failing project is reported on standard error and no passing project
    /// is, and the script exits with the failing project's exit code
    /// </summary>
    /// <param name="failingProject">The project whose run fails</param>
    /// <param name="failingExitCode">Exit code of the failing run</param>
    /// <param name="logEnabled">Whether the timing log is on</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("Reihitsu.Analyzer.Test", 3, false)]
    [DataRow("Reihitsu.Analyzer.Test", 3, true)]
    [DataRow("Reihitsu.Formatter.Test", 1, false)]
    [DataRow("Reihitsu.Formatter.Test", 1, true)]
    [DataRow("Reihitsu.Playground.Test", 4, false)]
    [DataRow("Reihitsu.Playground.Test", 4, true)]
    public async Task DefaultRunContinuesAfterAFailingProjectAndReportsIt(string failingProject, int failingExitCode, bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            var calls = fixture.RecordTestProjectRuns();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.FailProjects((failingProject, failingExitCode));

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(failingExitCode, exitCode, error);
            Assert.AreSequenceEqual(_defaultRunProjects, TimingLogFixture.ReadTestProjectRuns(calls), SequenceOrder.InAnyOrder);
            Assert.Contains(failingProject, error);

            foreach (var passingProject in _defaultRunProjects.Where(project => project != failingProject))
            {
                Assert.DoesNotContain(passingProject, error);
            }
        }
    }

    /// <summary>
    /// Verifies that several failing projects of the default run are all reported on standard error, that every project
    /// still runs, and that the script exits with the exit code of the first failing project in the order of the selection, whichever of
    /// the codes is larger
    /// </summary>
    /// <param name="firstExitCode">Exit code of the first failing project, the analyzer tests</param>
    /// <param name="secondExitCode">Exit code of the second failing project, the CLI tests</param>
    /// <param name="logEnabled">Whether the timing log is on</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(3, 5, false)]
    [DataRow(3, 5, true)]
    [DataRow(5, 3, false)]
    [DataRow(5, 3, true)]
    public async Task DefaultRunReportsEveryFailingProjectAndExitsWithTheFirstFailure(int firstExitCode, int secondExitCode, bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            var calls = fixture.RecordTestProjectRuns();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.FailProjects(("Reihitsu.Analyzer.Test", firstExitCode), ("Reihitsu.Cli.Test", secondExitCode));

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(firstExitCode, exitCode, error);
            Assert.AreSequenceEqual(_defaultRunProjects, TimingLogFixture.ReadTestProjectRuns(calls), SequenceOrder.InAnyOrder);
            Assert.Contains("Reihitsu.Analyzer.Test", error);
            Assert.Contains("Reihitsu.Cli.Test", error);

            foreach (var passingProject in _defaultRunProjects.Where(project => project != "Reihitsu.Analyzer.Test"
                                                                                && project != "Reihitsu.Cli.Test"))
            {
                Assert.DoesNotContain(passingProject, error);
            }
        }
    }

    /// <summary>
    /// Verifies that the timing log of a default run with a failing project holds one line for every project,
    /// with the failing project recorded as a failure with its counts and every other project as a success
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DefaultRunWithAFailingProjectLogsEveryProject()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.FailProjects(("Reihitsu.Formatter.Test", 1));

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(1, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.AreSequenceEqual(_defaultRunProjects, lines.Select(line => line.Values["project"]).ToArray(), SequenceOrder.InAnyOrder);

            foreach (var line in lines)
            {
                var failed = line.Values["project"] == "Reihitsu.Formatter.Test";

                Assert.AreEqual(failed ? "failure" : "success", line.Values["result"], line.Values["project"]);
                Assert.AreEqual(failed ? "1" : "0", line.Values["failed"], line.Values["project"]);
                Assert.AreEqual(failed ? "4" : "7", line.Values["passed"], line.Values["project"]);
                Assert.AreEqual("full", line.Values["scope"], line.Values["project"]);
            }
        }
    }

    /// <summary>
    /// Verifies that a default run whose every project passes runs every project, exits with 0, and reports no project
    /// on standard error
    /// </summary>
    /// <param name="logEnabled">Whether the timing log is on</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task DefaultRunWithEveryProjectPassingReportsNoFailure(bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            var calls = fixture.RecordTestProjectRuns();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.AreSequenceEqual(_defaultRunProjects, TimingLogFixture.ReadTestProjectRuns(calls), SequenceOrder.InAnyOrder);

            foreach (var project in _defaultRunProjects)
            {
                Assert.DoesNotContain(project, error);
            }
        }
    }

    /// <summary>
    /// Verifies that a failing single-project run exits with the test run's exit code and reports the project on
    /// standard error, with the timing log on and off
    /// </summary>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <param name="logEnabled">Whether the timing log is on</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(1, true)]
    [DataRow(3, false)]
    [DataRow(3, true)]
    public async Task FailingSingleProjectRunKeepsItsExitCodeAndReportsTheProject(int dotnetExitCode, bool logEnabled)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            if (logEnabled)
            {
                fixture.EnableLog();
            }

            var calls = fixture.RecordTestProjectRuns();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.FailProjects(("Reihitsu.Tooling.Test", dotnetExitCode));

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode, error);
            Assert.AreSequenceEqual(new[] { "Reihitsu.Tooling.Test" }, TimingLogFixture.ReadTestProjectRuns(calls));
            Assert.Contains("Reihitsu.Tooling.Test", error);
        }
    }

    #endregion // Methods
}