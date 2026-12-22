using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the streams of the scripts that start an app: standard output carries what the app prints there and nothing
/// else, and the output of a build and of an SDK installation is on standard error. The scripts run against a stand-in
/// <c>dotnet</c>, so these tests build nothing; <see cref="ScriptBuildWarningTests"/> runs the scripts with real builds
/// </summary>
[TestClass]
public sealed class ScriptOutputStreamTests
{
    #region Constants

    /// <summary>
    /// What a build with a warning prints
    /// </summary>
    private const string BuildWarning = "/stand-in/App.cs(1,1): warning STANDIN0001: stand-in build warning";

    /// <summary>
    /// What a failing build prints
    /// </summary>
    private const string BuildError = "/stand-in/App.cs(1,1): error STANDIN0002: stand-in build error";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a script whose build reports a warning prints the same standard output and exits with the same code as
    /// one whose build reports none, and that the warning is on standard error
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="appExitCode">Exit code of the app</param>
    /// <param name="expectedExitCode">Exit code of the script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("apply-fix.sh", new[] { "RH0000", "." }, 11, 1)]
    [DataRow("compile-fixture.sh", new[] { "." }, 11, 1)]
    [DataRow("trivia-free.sh", new[] { "." }, 0, 0)]
    [DataRow("lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" }, 13, 3)]
    [DataRow("format.sh", new[] { ".", "--check" }, 1, 1)]
    [DataRow("benchmark.sh", new string[0], 0, 0)]
    [DataRow("verify-text-only.sh", new[] { "--base", "HEAD", "--head", "HEAD" }, 1, 1)]
    public async Task BuildWarningIsOnStandardErrorOnly(string script, string[] arguments, int appExitCode, int expectedExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var plainFixture = new StandInDotnetFixture(isSdkInstalled: true))
        {
            using (var fixture = new StandInDotnetFixture(isSdkInstalled: true))
            {
                plainFixture.SetAppExitCode(appExitCode);
                fixture.SetAppExitCode(appExitCode);
                fixture.SetBuildResult(BuildWarning, 0);

                // Act
                var (plainExitCode, plainOutput, plainError) = await plainFixture.RunAsync(bash, script, arguments, TestContext.CancellationToken);
                var (exitCode, output, error) = await fixture.RunAsync(bash, script, arguments, TestContext.CancellationToken);

                // Assert
                Assert.AreEqual(expectedExitCode, plainExitCode, plainError);
                Assert.Contains(StandInDotnetFixture.AppReport, plainOutput);
                Assert.AreEqual(plainOutput, output);
                Assert.AreEqual(expectedExitCode, exitCode, error);
                Assert.Contains(BuildWarning, error);
            }
        }
    }

    /// <summary>
    /// Verifies that a script whose build fails exits with the code for a command that could not run, names the build error on
    /// standard error, and prints nothing on standard output, since there is no report
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("apply-fix.sh", new[] { "RH0000", "." })]
    [DataRow("compile-fixture.sh", new[] { "." })]
    [DataRow("trivia-free.sh", new[] { "." })]
    [DataRow("lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" })]
    [DataRow("benchmark.sh", new string[0])]
    [DataRow("verify-text-only.sh", new[] { "--base", "HEAD", "--head", "HEAD" })]
    public async Task BuildErrorIsOnStandardErrorOnly(string script, string[] arguments)
    {
        // Act
        var (exitCode, output, error) = await RunWithFailingBuildAsync(script, arguments);

        // Assert
        Assert.AreEqual(2, exitCode, error);
        Assert.AreEqual(string.Empty, output);
        Assert.Contains(BuildError, error);
    }

    /// <summary>
    /// Verifies that <c>format.sh</c> fails when its build fails, names the build error on standard error, and prints nothing on
    /// standard output. The script documents no exit code of its own for this case
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task FormatScriptReportsABuildErrorOnStandardErrorOnly()
    {
        // Act
        var (exitCode, output, error) = await RunWithFailingBuildAsync("format.sh", [".", "--check"]);

        // Assert
        Assert.AreNotEqual(0, exitCode, error);
        Assert.AreEqual(string.Empty, output);
        Assert.Contains(BuildError, error);
    }

    /// <summary>
    /// Verifies that the lane check passes the text-only proof one exclusion per wording path of the classifier, and none for a
    /// line the build of the classifier prints
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task LaneCheckExcludesOnlyWordingPathsWhenTheBuildWarns()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true))
        {
            fixture.SetBuildResult(BuildWarning, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, "lane-check.sh", ["tooling", "--base", "HEAD", "--head", "HEAD"], TestContext.CancellationToken);

            var calls = fixture.ReadCalls();

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.Contains($"--exclude {StandInDotnetFixture.WordingPath}", calls);
            Assert.DoesNotContain(BuildWarning, calls);
        }
    }

    /// <summary>
    /// Verifies that a script that has to install the SDK prints the same standard output as one that finds it, and that the
    /// output of the installer and the message announcing it are on standard error
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("apply-fix.sh", new[] { "RH0000", "." })]
    [DataRow("compile-fixture.sh", new[] { "." })]
    [DataRow("trivia-free.sh", new[] { "." })]
    [DataRow("lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" })]
    [DataRow("format.sh", new[] { ".", "--check" })]
    [DataRow("benchmark.sh", new string[0])]
    [DataRow("verify-text-only.sh", new[] { "--base", "HEAD", "--head", "HEAD" })]
    [DataRow("trace.sh", new[] { "Traced.cs" })]
    public async Task SdkInstallationIsOnStandardErrorOnly(string script, string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var plainFixture = new StandInDotnetFixture(isSdkInstalled: true))
        {
            using (var fixture = new StandInDotnetFixture(isSdkInstalled: false))
            {
                // Act
                var (plainExitCode, plainOutput, plainError) = await plainFixture.RunAsync(bash, script, arguments, TestContext.CancellationToken);
                var (exitCode, output, error) = await fixture.RunAsync(bash, script, arguments, TestContext.CancellationToken);

                // Assert
                Assert.AreEqual(0, plainExitCode, plainError);
                Assert.Contains(StandInDotnetFixture.AppReport, plainOutput);
                Assert.AreEqual(0, exitCode, error);
                Assert.AreEqual(plainOutput, output);
                Assert.Contains(StandInDotnetFixture.InstallerOutput, error);
                Assert.Contains("installing channel", error);
            }
        }
    }

    /// <summary>
    /// Runs a script whose build fails
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunWithFailingBuildAsync(string script, string[] arguments)
    {
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true))
        {
            fixture.SetBuildResult(BuildError, 1);

            return await fixture.RunAsync(bash, script, arguments, TestContext.CancellationToken);
        }
    }

    #endregion // Methods
}