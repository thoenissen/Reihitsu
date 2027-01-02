using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the timing log of <c>scripts/test.sh</c>: one line per test project it runs, appended to the file the
/// <c>REIHITSU_TIMING_LOG</c> variable names, and nothing written anywhere without that variable
/// </summary>
[TestClass]
public sealed class TestScriptTimingLogTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "test.sh";

    /// <summary>
    /// The totals the console logger prints at normal verbosity for a failing run, in place of the one-line summary
    /// </summary>
    private const string OwnTotals = "Total tests: 9\n     Passed: 6\n     Failed: 2\n    Skipped: 1\n Total time: 0.6149 Seconds";

    /// <summary>
    /// The passed, failed, and skipped counts of <see cref="OwnTotals"/>
    /// </summary>
    private const string OwnCounts = "6,2,1";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The test projects of the default run, which runs two of them at the same time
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
    /// Verifies that a run without the log variable, or with it empty, writes no file into the working directory or the
    /// home directory, and still passes the test result on
    /// </summary>
    /// <param name="logVariable">Value of the log variable; <see langword="null"/> leaves it unset</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public async Task RunWithoutTheLogVariableWritesNoFile(string logVariable)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.Environment[TimingLogFixture.LogVariable] = logVariable;
            fixture.Environment[TimingLogFixture.RoleVariable] = "implementer";

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.Contains(TimingLogFixture.PassedSummary, output);
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.WorkingDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.HomeDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.LogDirectory));
        }
    }

    /// <summary>
    /// Verifies the line of a passing whole-project run: every field in its fixed order, the counts from the test summary,
    /// and an empty role outside a squad run; the test output still reaches the caller
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task WholeProjectRunAppendsOneLineWithTheSummaryCounts()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.Contains(TimingLogFixture.PassedSummary, output);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);

            var line = lines[0];

            line.AssertTiming(before, after);
            Assert.AreEqual("test.sh", line.Values["script"]);
            Assert.AreEqual("Reihitsu.Tooling.Test", line.Values["project"]);
            Assert.AreEqual("Release", line.Values["configuration"]);
            Assert.AreEqual("full", line.Values["scope"]);
            Assert.AreEqual("success", line.Values["result"]);
            Assert.AreEqual("7", line.Values["passed"]);
            Assert.AreEqual("0", line.Values["failed"]);
            Assert.AreEqual("0", line.Values["skipped"]);
            Assert.AreEqual(string.Empty, line.Values["role"]);
        }
    }

    /// <summary>
    /// Verifies that a run with <c>--filter</c> is recorded as focused
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task FilteredRunIsRecordedAsFocused()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash,
                                                              Script,
                                                              ["--project", "tooling", "--filter", "FullyQualifiedName~Sample Name"],
                                                              TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual("focused", lines[0].Values["scope"]);
            Assert.AreEqual("Reihitsu.Tooling.Test", lines[0].Values["project"]);
        }
    }

    /// <summary>
    /// Verifies that the line names the Debug configuration when the run asks for it
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DebugRunIsRecordedWithItsConfiguration()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash,
                                                              Script,
                                                              ["--project", "core", "--configuration", "Debug"],
                                                              TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual("Debug", lines[0].Values["configuration"]);
            Assert.AreEqual("Reihitsu.Core.Test", lines[0].Values["project"]);
        }
    }

    /// <summary>
    /// Verifies that the line names the calling role from the role variable
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunInsideASquadRunRecordsTheRole()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.Environment[TimingLogFixture.RoleVariable] = "validator";

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual("validator", lines[0].Values["role"]);
        }
    }

    /// <summary>
    /// Verifies that a run with failing tests is recorded as a failure with its counts, and that the script still exits
    /// with the test run's exit code
    /// </summary>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    public async Task FailingRunIsRecordedWithItsCountsAndKeepsItsExitCode(int dotnetExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.FailedSummary, dotnetExitCode);

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, output, _) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode);
            Assert.Contains(TimingLogFixture.FailedSummary, output);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);

            var line = lines[0];

            line.AssertTiming(before, after);
            Assert.AreEqual("failure", line.Values["result"]);
            Assert.AreEqual("15", line.Values["passed"]);
            Assert.AreEqual("2", line.Values["failed"]);
            Assert.AreEqual("3", line.Values["skipped"]);
        }
    }

    /// <summary>
    /// Verifies that a run whose every test ended skipped or inconclusive is recorded with the counts of its
    /// <c>Skipped!</c> summary line, not as a run without a summary
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SkippedRunIsRecordedWithItsSummaryCounts()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.SkippedSummary, 0);

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash,
                                                                   Script,
                                                                   [
                                                                       "--project",
                                                                       "tooling",
                                                                       "--filter",
                                                                       "FullyQualifiedName~UsageScriptDurationTests"
                                                                   ],
                                                                   TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.Contains(TimingLogFixture.SkippedSummary, output);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);

            var line = lines[0];

            line.AssertTiming(before, after);
            Assert.AreEqual("success", line.Values["result"]);
            Assert.AreEqual("0", line.Values["passed"]);
            Assert.AreEqual("0", line.Values["failed"]);
            Assert.AreEqual("2", line.Values["skipped"]);
        }
    }

    /// <summary>
    /// Verifies that a summary on a last line without a line feed is read like any other line: its counts are recorded,
    /// the line reaches the caller whole and terminated, nothing of the exit-code bookkeeping leaks into the output, and
    /// the script exits with the test run's exit code
    /// </summary>
    /// <param name="summary">The summary line the test run ends with</param>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <param name="expectedResult">Expected result field</param>
    /// <param name="expectedPassed">Expected passed count</param>
    /// <param name="expectedFailed">Expected failed count</param>
    /// <param name="expectedSkipped">Expected skipped count</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(TimingLogFixture.PassedSummary, 0, "success", "7", "0", "0")]
    [DataRow(TimingLogFixture.FailedSummary, 3, "failure", "15", "2", "3")]
    [DataRow(TimingLogFixture.SkippedSummary, 0, "success", "0", "0", "2")]
    public async Task UnterminatedLastSummaryLineIsRecordedAndPassedThrough(string summary,
                                                                            int dotnetExitCode,
                                                                            string expectedResult,
                                                                            string expectedPassed,
                                                                            string expectedFailed,
                                                                            string expectedSkipped)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult($"Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)\n{summary}", dotnetExitCode);
            fixture.LeaveLastLineUnterminated();

            // Act
            var (exitCode, output, _) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode);
            Assert.Contains($"{summary}\n", output);
            Assert.DoesNotContain("\u001e", output);
            Assert.DoesNotContain("exit=", output);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual(expectedResult, lines[0].Values["result"]);
            Assert.AreEqual(expectedPassed, lines[0].Values["passed"]);
            Assert.AreEqual(expectedFailed, lines[0].Values["failed"]);
            Assert.AreEqual(expectedSkipped, lines[0].Values["skipped"]);
        }
    }

    /// <summary>
    /// Verifies that a run that ends without a test summary, such as a test project that does not compile, is recorded as
    /// a failure with unknown counts, and that the script still exits with the test run's exit code
    /// </summary>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    public async Task RunWithoutASummaryIsRecordedWithUnknownCounts(int dotnetExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult("error CS1002: ; expected", dotnetExitCode);

            // Act
            var (exitCode, _, _) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual("failure", lines[0].Values["result"]);
            Assert.AreEqual("-", lines[0].Values["passed"]);
            Assert.AreEqual("-", lines[0].Values["failed"]);
            Assert.AreEqual("-", lines[0].Values["skipped"]);
        }
    }

    /// <summary>
    /// Verifies that the default run writes one line per test project
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DefaultRunAppendsOneLinePerTestProject()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.AreSequenceEqual(_defaultRunProjects, lines.Select(line => line.Values["project"]).ToArray(), SequenceOrder.InAnyOrder);
            Assert.IsTrue(Array.TrueForAll(lines, line => line.Values["scope"] == "full" && line.Values["result"] == "success"));
        }
    }

    /// <summary>
    /// Verifies that the log is appended to: a line already in the file stays unchanged in front of the new one
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAppendsToAnExistingLog()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();
            var existing = "start=2026-01-01T00:00:00Z\tseconds=5\tscript=build.sh\tproject=Reihitsu.sln\tconfiguration=Release\tscope=-\tresult=success\tpassed=-\tfailed=-\tskipped=-\trole=\n";

            await File.WriteAllTextAsync(log, existing, TestContext.CancellationToken);
            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var content = await File.ReadAllTextAsync(log, TestContext.CancellationToken);

            Assert.StartsWith(existing, content);

            var lines = TimingLogLine.ParseAll(content);

            Assert.HasCount(2, lines);
            Assert.AreEqual("test.sh", lines[1].Values["script"]);
        }
    }

    /// <summary>
    /// Verifies that a relative log path is resolved against the caller's working directory
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RelativeLogPathIsResolvedAgainstTheWorkingDirectory()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            fixture.Environment[TimingLogFixture.LogVariable] = "timing.log";
            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(Path.Combine(fixture.WorkingDirectory, "timing.log"), TestContext.CancellationToken);

            Assert.HasCount(1, lines);
        }
    }

    /// <summary>
    /// Verifies that a log that cannot be appended to is reported on standard error, creates no file, and leaves the
    /// script's exit code the test run's, for a passing and for a failing run
    /// </summary>
    /// <param name="summary">Summary line the test run prints</param>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(TimingLogFixture.PassedSummary, 0)]
    [DataRow(TimingLogFixture.FailedSummary, 3)]
    public async Task UnwritableLogIsReportedAndKeepsTheExitCode(string summary, int dotnetExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableUnwritableLog();

            fixture.SetDotnetResult(summary, dotnetExitCode);

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode, error);
            Assert.Contains(summary, output);
            Assert.Contains(log, error);
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.LogDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.WorkingDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.HomeDirectory));
        }
    }

    /// <summary>
    /// Verifies that the duration covers the time the test run took
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DurationCoversTheTestRun()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);
            fixture.Environment["FAKE_DOTNET_SLEEP"] = "2";

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--project", "tooling"], TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            lines[0].AssertTiming(before, after);
            Assert.IsGreaterThanOrEqualTo(2, int.Parse(lines[0].Values["seconds"], System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    /// <summary>
    /// Verifies that a passing run whose console logger prints a list of tests and totals instead of the summary line does
    /// not record the numbers of a summary line inside a test's display name, also with build output behind the totals
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SummaryInADisplayNameIsNotRecordedForAPassingRun()
    {
        await AssertOwnOrUnknownCountsAsync($"""
                                             Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                                             A total of 1 test files matched the specified pattern.
                                               Passed FirstTest [50 ms]
                                               Passed SecondTest ("{TimingLogFixture.FailedSummary}",3) [61 ms]

                                             Test Run Successful.
                                             Total tests: 2
                                                  Passed: 2
                                              Total time: 5.2220 Seconds

                                             Build succeeded.
                                                 0 Warning(s)
                                                 0 Error(s)
                                             """,
                                            0,
                                            "2,0,0");
    }

    /// <summary>
    /// Verifies that a run without a summary line of its own does not record the numbers of a summary line in a failed
    /// test's captured output, which the console logger indents by one space
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SummaryInCapturedTestOutputIsNotRecorded()
    {
        await AssertOwnOrUnknownCountsAsync($"""
                                             Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                                             A total of 1 test files matched the specified pattern.
                                               Failed FirstTest [7 ms]
                                               Error Message:
                                                Assertion failed.
                                               Stack Trace:
                                                  at FirstTest() in FirstTests.cs:line 8

                                               Standard Output Messages:
                                              first line
                                              {TimingLogFixture.FailedSummary}


                                             {OwnTotals}
                                             """,
                                            1,
                                            OwnCounts);
    }

    /// <summary>
    /// Verifies that a run without a summary line of its own does not record the numbers of a summary line in a failed
    /// test's message of several lines, which the console logger prints without an indentation
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SummaryInAFailureMessageIsNotRecorded()
    {
        await AssertOwnOrUnknownCountsAsync($"""
                                             Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                                             A total of 1 test files matched the specified pattern.
                                               Failed FirstTest [2 ms]
                                               Error Message:
                                                Assertion failed.
                                             {TimingLogFixture.FailedSummary}
                                               Stack Trace:
                                                  at FirstTest() in FirstTests.cs:line 9

                                             {OwnTotals}
                                             """,
                                            1,
                                            OwnCounts);
    }

    /// <summary>
    /// Verifies that a run without a summary line of its own does not record the numbers of a summary line a test writes
    /// to the test host's standard output, which reaches the output without an indentation and outside any test result
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SummaryInTestHostOutputIsNotRecorded()
    {
        await AssertOwnOrUnknownCountsAsync($"""
                                             Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                                             A total of 1 test files matched the specified pattern.
                                             {TimingLogFixture.FailedSummary}
                                               Passed FirstTest [1 ms]

                                             {OwnTotals}
                                             """,
                                            1,
                                            OwnCounts);
    }

    /// <summary>
    /// Verifies that a run that ends with neither a summary line nor totals, because it was killed after a test result, does
    /// not record the numbers of a summary line inside a test's display name
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SummaryInADisplayNameIsNotRecordedForAKilledRun()
    {
        await AssertUnknownCountsForAKilledRunAsync($"""
                                                     Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                                                     A total of 1 test files matched the specified pattern.
                                                       Passed FirstTest [50 ms]
                                                       Passed SecondTest ("{TimingLogFixture.FailedSummary}",3) [61 ms]
                                                     """);
    }

    /// <summary>
    /// Verifies that a run that ends with neither a summary line nor totals, because it was killed after a test result, does
    /// not record the numbers of a summary line in a failed test's captured output, where only one space stands in front
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SummaryInCapturedTestOutputIsNotRecordedForAKilledRun()
    {
        await AssertUnknownCountsForAKilledRunAsync($"""
                                                     Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                                                     A total of 1 test files matched the specified pattern.
                                                       Failed FirstTest [7 ms]
                                                       Error Message:
                                                        Assertion failed.
                                                       Stack Trace:
                                                          at FirstTest() in FirstTests.cs:line 8

                                                       Standard Output Messages:
                                                      first line
                                                      {TimingLogFixture.FailedSummary}
                                                     """);
    }

    /// <summary>
    /// Verifies that the run's own summary line is recorded when a failed test's message holds another one in front of it
    /// and further output of the test platform follows it
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task OwnSummaryBehindASummaryInAFailureMessageIsRecorded()
    {
        // Arrange
        var output = $"""
                      Test run for Reihitsu.Tooling.Test.dll (.NETCoreApp,Version=v11.0)
                      A total of 1 test files matched the specified pattern.
                        Failed FirstTest [2 ms]
                        Error Message:
                         Assertion failed.
                      {TimingLogFixture.FailedSummary}
                        Stack Trace:
                           at FirstTest() in FirstTests.cs:line 9

                      Failed!  - Failed:     4, Passed:     6, Skipped:     1, Total:    11, Duration: 72 ms - Reihitsu.Tooling.Test.dll (net11.0)
                      The test session artifacts were not saved: The user-private temporary directory '/run/user/0' does not exist.
                      """;

        // Act
        var counts = await RunAndReadCountsAsync(output, 1, []);

        // Assert
        Assert.AreEqual("6,4,1", counts);
    }

    /// <summary>
    /// Runs the script with a console logger of normal verbosity and asserts that the logged counts are the run's own or
    /// all unknown
    /// </summary>
    /// <param name="output">Output of the test run</param>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <param name="ownCounts">The run's own passed, failed, and skipped counts, separated by commas</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task AssertOwnOrUnknownCountsAsync(string output, int dotnetExitCode, string ownCounts)
    {
        var counts = await RunAndReadCountsAsync(output, dotnetExitCode, ["--logger", "console;verbosity=normal"]);

        Assert.IsTrue(counts == ownCounts || counts == "-,-,-", $"The logged counts '{counts}' are neither the run's own '{ownCounts}' nor unknown.");
    }

    /// <summary>
    /// Runs the script with a console logger of normal verbosity for a test run that was killed and asserts that every
    /// logged count is unknown, as the run printed no counts of its own
    /// </summary>
    /// <param name="output">Output of the test run up to its end</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task AssertUnknownCountsForAKilledRunAsync(string output)
    {
        var counts = await RunAndReadCountsAsync(output, 137, ["--logger", "console;verbosity=normal"]);

        Assert.AreEqual("-,-,-", counts);
    }

    /// <summary>
    /// Runs the script for one test project and reads the counts of the line it logs
    /// </summary>
    /// <param name="output">Output of the test run</param>
    /// <param name="dotnetExitCode">Exit code of the test run</param>
    /// <param name="extraArguments">Further arguments of the script</param>
    /// <returns>The logged passed, failed, and skipped counts, separated by commas</returns>
    private async Task<string> RunAndReadCountsAsync(string output, int dotnetExitCode, string[] extraArguments)
    {
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();
            var testOutput = output.ReplaceLineEndings("\n");

            fixture.SetDotnetResult(testOutput, dotnetExitCode);

            var (exitCode, scriptOutput, error) = await fixture.RunAsync(bash,
                                                                         Script,
                                                                         ["--project", "tooling", .. extraArguments],
                                                                         TestContext.CancellationToken);

            Assert.AreEqual(dotnetExitCode, exitCode, error);
            Assert.Contains(testOutput, scriptOutput);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);

            return $"{lines[0].Values["passed"]},{lines[0].Values["failed"]},{lines[0].Values["skipped"]}";
        }
    }

    #endregion // Methods
}