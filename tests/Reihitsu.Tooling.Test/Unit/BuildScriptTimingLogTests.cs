using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the timing log of <c>scripts/build.sh</c>: one line per build, appended to the file the
/// <c>REIHITSU_TIMING_LOG</c> variable names, and nothing written anywhere without that variable
/// </summary>
[TestClass]
public sealed class BuildScriptTimingLogTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "build.sh";

    /// <summary>
    /// Output of the stand-in build
    /// </summary>
    private const string BuildOutput = "Build succeeded.";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a build without the log variable, or with it empty, writes no file into the working directory or the
    /// home directory
    /// </summary>
    /// <param name="logVariable">Value of the log variable; <see langword="null"/> leaves it unset</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public async Task BuildWithoutTheLogVariableWritesNoFile(string logVariable)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            fixture.SetDotnetResult(BuildOutput, 0);
            fixture.Environment[TimingLogFixture.LogVariable] = logVariable;
            fixture.Environment[TimingLogFixture.RoleVariable] = "implementer";

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.Contains(BuildOutput, output);
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.WorkingDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.HomeDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.LogDirectory));
        }
    }

    /// <summary>
    /// Verifies the line of a successful build: every field in its fixed order, the solution as its project, no scope and
    /// no counts, and an empty role outside a squad run; the build output still reaches the caller
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task SuccessfulBuildAppendsOneLine()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(BuildOutput, 0);

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, output, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.Contains(BuildOutput, output);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);

            var line = lines[0];

            line.AssertTiming(before, after);
            Assert.AreEqual("build.sh", line.Values["script"]);
            Assert.AreEqual("Reihitsu.sln", line.Values["project"]);
            Assert.AreEqual("Release", line.Values["configuration"]);
            Assert.AreEqual("-", line.Values["scope"]);
            Assert.AreEqual("success", line.Values["result"]);
            Assert.AreEqual("-", line.Values["passed"]);
            Assert.AreEqual("-", line.Values["failed"]);
            Assert.AreEqual("-", line.Values["skipped"]);
            Assert.AreEqual(string.Empty, line.Values["role"]);
        }
    }

    /// <summary>
    /// Verifies that a failed build is recorded as a failure and that the script still exits with the build's exit code
    /// </summary>
    /// <param name="dotnetExitCode">Exit code of the build</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    public async Task FailedBuildIsRecordedAndKeepsItsExitCode(int dotnetExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult("error CS1002: ; expected", dotnetExitCode);

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, _, _) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);

            lines[0].AssertTiming(before, after);
            Assert.AreEqual("failure", lines[0].Values["result"]);
        }
    }

    /// <summary>
    /// Verifies that a log that cannot be appended to is reported on standard error, creates no file, and leaves the
    /// script's exit code the build's, for a successful and for a failed build
    /// </summary>
    /// <param name="output">Output of the build</param>
    /// <param name="dotnetExitCode">Exit code of the build</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(BuildOutput, 0)]
    [DataRow("error CS1002: ; expected", 3)]
    public async Task UnwritableLogIsReportedAndKeepsTheExitCode(string output, int dotnetExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableUnwritableLog();

            fixture.SetDotnetResult(output, dotnetExitCode);

            // Act
            var (exitCode, standardOutput, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(dotnetExitCode, exitCode, error);
            Assert.Contains(output, standardOutput);
            Assert.Contains(log, error);
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.LogDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.WorkingDirectory));
            Assert.IsEmpty(TimingLogFixture.ListFiles(fixture.HomeDirectory));
        }
    }

    /// <summary>
    /// Verifies that the line names the Debug configuration when the build asks for it
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DebugBuildIsRecordedWithItsConfiguration()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(BuildOutput, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--configuration", "Debug"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual("Debug", lines[0].Values["configuration"]);
        }
    }

    /// <summary>
    /// Verifies that the line names the calling role from the role variable
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task BuildInsideASquadRunRecordsTheRole()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(BuildOutput, 0);
            fixture.Environment[TimingLogFixture.RoleVariable] = "implementer";

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            Assert.AreEqual("implementer", lines[0].Values["role"]);
        }
    }

    /// <summary>
    /// Verifies that the duration covers the time the build took
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DurationCoversTheBuild()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(BuildOutput, 0);
            fixture.Environment["FAKE_DOTNET_SLEEP"] = "2";

            var before = DateTimeOffset.UtcNow;

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, [], TestContext.CancellationToken);

            var after = DateTimeOffset.UtcNow;

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.HasCount(1, lines);
            lines[0].AssertTiming(before, after);
            Assert.IsGreaterThanOrEqualTo(2, int.Parse(lines[0].Values["seconds"], System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    #endregion // Methods
}