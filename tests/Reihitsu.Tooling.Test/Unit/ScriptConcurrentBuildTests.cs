using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for scripts that run at the same time in one checkout: their builds take turns, because they write the same files,
/// and a script waits for nothing but a running build. The scripts run against a stand-in <c>dotnet</c>, so these tests build
/// nothing, and from a checkout of their own, so a build of the repository, which can take longer than
/// <see cref="_patience"/>, does not make them wait
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class ScriptConcurrentBuildTests : IDisposable
{
    #region Constants

    /// <summary>
    /// What a failing build prints
    /// </summary>
    private const string BuildError = "/stand-in/App.cs(1,1): error STANDIN0002: stand-in build error";

    /// <summary>
    /// Duration of a build in seconds, long enough that builds of scripts started at once overlap unless they take turns
    /// </summary>
    private const double BuildSeconds = 0.5;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The longest time a script may take, far above the time it needs with the few short builds it may wait for
    /// </summary>
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(60);

    /// <summary>
    /// The checkout all scripts of a test run from, so they share its build lock
    /// </summary>
    private ScriptCheckoutFixture _checkout;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates the checkout of the test
    /// </summary>
    /// <returns>A task representing the asynchronous operation</returns>
    [TestInitialize]
    public async Task CreateCheckout()
    {
        RepositoryScriptRunner.RequireBash();

        _checkout = new ScriptCheckoutFixture();

        await _checkout.CreateCommitAsync(TestContext.CancellationToken);
    }

    /// <summary>
    /// Verifies that two runs of a script and, where both build projects under <c>src/</c>, a run of <c>trace.sh</c> that start
    /// at once all succeed and print the same standard output as a run on its own
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="buildsProjects">Whether the script builds projects under <c>src/</c>, which <c>trace.sh</c> builds too</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("trace.sh", new[] { "Traced.cs" }, true)]
    [DataRow("format.sh", new[] { ".", "--check" }, true)]
    [DataRow("compile-fixture.sh", new[] { "." }, true)]
    [DataRow("apply-fix.sh", new[] { "RH0000", "." }, true)]
    [DataRow("trivia-free.sh", new[] { "." }, true)]
    [DataRow("lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" }, true)]
    [DataRow("build.sh", new string[0], true)]
    [DataRow("test.sh", new[] { "--project", "core" }, true)]
    [DataRow("benchmark.sh", new string[0], false)]
    [DataRow("verify-text-only.sh", new[] { "--base", "HEAD", "--head", "HEAD" }, false)]
    public async Task ScriptsStartedAtOnceSucceed(string script, string[] arguments, bool buildsProjects)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var plainFixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
            {
                fixture.SetBuildDuration(BuildSeconds);

                var (_, plainOutput, _) = await RunWithinPatienceAsync(plainFixture, bash, script, arguments);

                // Act
                var runs = new List<Task<(int ExitCode, string Output, string Error)>>
                           {
                               RunWithinPatienceAsync(fixture, bash, script, arguments),
                               RunWithinPatienceAsync(fixture, bash, script, arguments)
                           };

                if (buildsProjects)
                {
                    runs.Add(RunWithinPatienceAsync(fixture, bash, "trace.sh", ["Traced.cs"]));
                }

                var results = await Task.WhenAll(runs);

                // Assert
                foreach (var (exitCode, output, error) in results)
                {
                    Assert.AreEqual(0, exitCode, $"{output}{error}");
                }

                Assert.AreEqual(plainOutput, results[0].Output);
                Assert.AreEqual(plainOutput, results[1].Output);
            }
        }
    }

    /// <summary>
    /// Verifies that a script finishes while the app, or the test run, of another script is still running: only builds take
    /// turns. A test that <c>test.sh</c> runs starts scripts itself, so a script that waited for the test run would never end
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c> whose app keeps running</param>
    /// <param name="arguments">Arguments passed to that script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("trace.sh", new[] { "Traced.cs" })]
    [DataRow("format.sh", new[] { ".", "--check" })]
    [DataRow("test.sh", new[] { "--project", "core" })]
    public async Task ScriptDoesNotWaitForTheRunningAppOfAnother(string script, string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var runningFixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            runningFixture.HoldApp();

            var running = RunWithinPatienceAsync(runningFixture, bash, script, arguments);

            await WaitUntilHeldAsync(runningFixture);

            // Act
            await AssertTraceSucceedsWithoutWaitingAsync(bash);

            // Assert
            Assert.IsFalse(running.IsCompleted);

            runningFixture.Release();

            var (exitCode, output, error) = await running;

            Assert.AreEqual(0, exitCode, $"{output}{error}");
        }
    }

    /// <summary>
    /// Verifies that a script does not wait for a process that the build of a finished script left running, as the build
    /// servers of the SDK are
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c> whose build leaves a process running</param>
    /// <param name="arguments">Arguments passed to that script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("trace.sh", new[] { "Traced.cs" })]
    [DataRow("build.sh", new string[0])]
    [DataRow("test.sh", new[] { "--project", "core" })]
    public async Task ScriptDoesNotWaitForAProcessAFinishedBuildLeft(string script, string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var finishedFixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            finishedFixture.LeaveProcessRunningAfterBuild();

            var (exitCode, output, error) = await RunWithinPatienceAsync(finishedFixture, bash, script, arguments);

            Assert.AreEqual(0, exitCode, $"{output}{error}");

            // Act and assert
            await AssertTraceSucceedsWithoutWaitingAsync(bash);
        }
    }

    /// <summary>
    /// Verifies that a script that was killed during its build, with every process it started, does not block a later script
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ScriptDoesNotWaitForAKilledBuild()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var killedFixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            using (var kill = CancellationTokenSource.CreateLinkedTokenSource(TestContext.CancellationToken))
            {
                killedFixture.HoldBuild();

                var killed = killedFixture.RunAsync(bash, "trace.sh", ["Traced.cs"], kill.Token);

                await WaitUntilHeldAsync(killedFixture);
                await kill.CancelAsync();
                await Assert.ThrowsAsync<OperationCanceledException>(() => killed);

                // Act and assert
                await AssertTraceSucceedsWithoutWaitingAsync(bash);
            }
        }
    }

    /// <summary>
    /// Verifies that a script succeeds where <c>flock</c> does not exist, as on macOS
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("trace.sh", new[] { "Traced.cs" })]
    [DataRow("build.sh", new string[0])]
    [DataRow("test.sh", new[] { "--project", "core" })]
    public async Task ScriptSucceedsWithoutFlock(string script, string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var plainFixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
            {
                fixture.HideExecutable("flock");

                var (_, plainOutput, _) = await RunWithinPatienceAsync(plainFixture, bash, script, arguments);

                // Act
                var (exitCode, output, error) = await RunWithinPatienceAsync(fixture, bash, script, arguments);

                // Assert
                Assert.AreEqual(0, exitCode, $"{output}{error}");
                Assert.AreEqual(plainOutput, output);
            }
        }
    }

    /// <summary>
    /// Verifies that the builds of the default run of <c>test.sh</c>, which runs the tests of two projects at the same time,
    /// take turns with each other also where <c>flock</c> does not exist
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DefaultTestRunBuildsOneAfterAnotherWithoutFlock()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            fixture.HideExecutable("flock");
            fixture.SetBuildDuration(BuildSeconds);

            // Act
            var (exitCode, output, error) = await RunWithinPatienceAsync(fixture, bash, "test.sh", []);

            // Assert
            Assert.AreEqual(0, exitCode, $"{output}{error}");
        }
    }

    /// <summary>
    /// Verifies that the builds of the default run of <c>test.sh</c> take turns with the builds of another default run that
    /// starts at the same time
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DefaultTestRunsStartedAtOnceSucceed()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            fixture.SetBuildDuration(BuildSeconds);

            // Act
            var results = await Task.WhenAll(RunWithinPatienceAsync(fixture, bash, "test.sh", []),
                                             RunWithinPatienceAsync(fixture, bash, "test.sh", []));

            // Assert
            foreach (var (exitCode, output, error) in results)
            {
                Assert.AreEqual(0, exitCode, $"{output}{error}");
            }
        }
    }

    /// <summary>
    /// Verifies that a test project whose build fails counts as failed, that its tests do not run, and that the build of the
    /// next project is still tried
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task TestScriptReportsEveryProjectWhoseBuildFails()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            fixture.SetBuildResult(BuildError, 1);

            // Act
            var (exitCode, output, error) = await RunWithinPatienceAsync(fixture, bash, "test.sh", ["--project", "cost"]);

            // Assert
            Assert.AreEqual(1, exitCode, $"{output}{error}");
            Assert.Contains(BuildError, $"{output}{error}");
            Assert.Contains("test.sh: 2 of 2 test project(s) failed:", error);
            Assert.DoesNotContain(StandInDotnetFixture.AppReport, output);
        }
    }

    /// <summary>
    /// Verifies that the configuration and an MSBuild property the caller names reach every build of <c>test.sh</c>
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task TestScriptBuildsWithTheConfigurationAndThePropertiesOfTheCaller()
    {
        // Act
        var buildingCalls = await GetBuildingCallsOfTestScriptAsync("--configuration", "Debug", "-p:Sample=1");

        // Assert
        Assert.IsNotEmpty(buildingCalls);

        foreach (var call in buildingCalls)
        {
            Assert.Contains(" Debug ", call);
            Assert.Contains("-p:Sample=1", call);
        }
    }

    /// <summary>
    /// Verifies that <c>test.sh</c> builds nothing when the caller passes <c>--no-build</c>
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task TestScriptDoesNotBuildWhenTheCallerPassesNoBuild()
    {
        // Act
        var buildingCalls = await GetBuildingCallsOfTestScriptAsync("--no-build");

        // Assert
        Assert.IsEmpty(buildingCalls);
    }

    /// <summary>
    /// Verifies that an option of the test run alone that takes a value, with that value behind it or attached to it, reaches
    /// the test run of <c>test.sh</c> but not the build, which would fail on it, and that the MSBuild property next to it
    /// still reaches both
    /// </summary>
    /// <param name="arguments">Arguments passed to the script, <c>-p:Sample=1</c> the only one the build takes</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(new[] { "--settings", "a.runsettings", "--environment", "A=1", "--logger", "trx", "--diag", "a.log", "--collect", "coverage", "-p:Sample=1" })]
    [DataRow(new[] { "-s", "a.runsettings", "-e", "A=1", "-l", "trx", "-d", "a.log", "-p:Sample=1" })]
    [DataRow(new[] { "--results-directory", "results", "--test-adapter-path", "adapters", "-p:Sample=1" })]
    [DataRow(new[] { "--blame-crash-dump-type", "mini", "--blame-hang-dump-type", "mini", "--blame-hang-timeout", "5min", "-p:Sample=1" })]
    [DataRow(new[] { "--settings:a.runsettings", "--environment=A=1", "--logger:trx", "--diag=a.log", "--collect:coverage", "-p:Sample=1" })]
    [DataRow(new[] { "-s:a.runsettings", "-e=A=1", "-l:trx", "-d=a.log", "-p:Sample=1" })]
    [DataRow(new[] { "--results-directory:results", "--test-adapter-path=adapters", "--blame-hang-timeout:5min", "--filter=Name~A", "-p:Sample=1" })]
    public async Task TestScriptKeepsTheOptionsWithAValueFromTheBuild(string[] arguments)
    {
        await AssertTestRunOptionsDoNotReachTheBuildAsync(arguments);
    }

    /// <summary>
    /// Verifies that an option of the test run alone that takes no value or an optional one, and everything behind <c>--</c>,
    /// reaches the test run of <c>test.sh</c> but not the build, which would fail on it, and that the MSBuild property next to
    /// it still reaches both
    /// </summary>
    /// <param name="arguments">Arguments passed to the script, <c>-p:Sample=1</c> the only one the build takes</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(new[] { "--blame", "--blame-crash", "--blame-crash-collect-always", "--blame-hang", "-p:Sample=1" })]
    [DataRow(new[] { "--list-tests", "json", "-t", "text", "-p:Sample=1" })]
    [DataRow(new[] { "--list-tests:json", "-t=text", "-p:Sample=1" })]
    [DataRow(new[] { "--list-tests", "-p:Sample=1", "-t" })]
    [DataRow(new[] { "-p:Sample=1", "--", "RunConfiguration.MaxCpuCount=1", "-p:Other=1" })]
    public async Task TestScriptKeepsTheOptionsWithoutARequiredValueFromTheBuild(string[] arguments)
    {
        await AssertTestRunOptionsDoNotReachTheBuildAsync(arguments);
    }

    /// <summary>
    /// Runs <c>test.sh</c> with options of the test run alone and asserts that they reach the test run but not the build, and
    /// that the MSBuild property next to them reaches both
    /// </summary>
    /// <param name="arguments">Arguments passed to the script, <c>-p:Sample=1</c> the only one the build takes</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task AssertTestRunOptionsDoNotReachTheBuildAsync(string[] arguments)
    {
        // Act
        var calls = await GetCallsOfTestScriptAsync(arguments);

        // Assert
        Assert.HasCount(2, calls);
        Assert.StartsWith("build ", calls[0]);
        Assert.EndsWith(" --verbosity minimal -p:Sample=1", calls[0]);
        Assert.StartsWith("test ", calls[1]);
        Assert.Contains($" {string.Join(' ', arguments)}", calls[1]);
    }

    /// <summary>
    /// Runs <c>trace.sh</c> with stand-ins of its own and verifies that it succeeds within the time of a script that waits for
    /// nothing
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task AssertTraceSucceedsWithoutWaitingAsync(string bash)
    {
        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            var (exitCode, output, error) = await RunWithinPatienceAsync(fixture, bash, "trace.sh", ["Traced.cs"]);

            Assert.AreEqual(0, exitCode, $"{output}{error}");
            Assert.Contains(StandInDotnetFixture.AppReport, output);
        }
    }

    /// <summary>
    /// Runs a script and ends it, with a failure of the test, when it takes longer than <see cref="_patience"/>
    /// </summary>
    /// <param name="fixture">Fixture the script runs against</param>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunWithinPatienceAsync(StandInDotnetFixture fixture,
                                                                                           string bash,
                                                                                           string script,
                                                                                           string[] arguments)
    {
        using (var limit = CancellationTokenSource.CreateLinkedTokenSource(TestContext.CancellationToken))
        {
            limit.CancelAfter(_patience);

            var run = fixture.RunAsync(bash, script, arguments, limit.Token);

            await Task.WhenAny(run);

            TestContext.CancellationToken.ThrowIfCancellationRequested();

            Assert.IsFalse(run.IsCanceled, $"{script} still waited after {_patience.TotalSeconds} seconds.");

            return await run;
        }
    }

    /// <summary>
    /// Waits until the build or the app of a fixture is held, no longer than a script that has nothing to wait for may take
    /// </summary>
    /// <param name="fixture">Fixture whose build or app is held</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task WaitUntilHeldAsync(StandInDotnetFixture fixture)
    {
        using (var limit = CancellationTokenSource.CreateLinkedTokenSource(TestContext.CancellationToken))
        {
            limit.CancelAfter(_patience);

            await fixture.WaitUntilHeldAsync(limit.Token);
        }
    }

    /// <summary>
    /// Runs <c>test.sh</c> for one project and returns the <c>dotnet</c> calls that build: <c>dotnet build</c>, and
    /// <c>dotnet test</c> without <c>--no-build</c>
    /// </summary>
    /// <param name="arguments">Arguments passed to the script behind the project</param>
    /// <returns>The calls, their arguments separated by spaces</returns>
    private async Task<List<string>> GetBuildingCallsOfTestScriptAsync(params string[] arguments)
    {
        var calls = await GetCallsOfTestScriptAsync(arguments);

        return calls.Where(call => call.StartsWith("build ", StringComparison.Ordinal)
                                   || (call.StartsWith("test ", StringComparison.Ordinal)
                                       && call.Contains(" --no-build", StringComparison.Ordinal) == false))
                    .ToList();
    }

    /// <summary>
    /// Runs <c>test.sh</c> for one project and returns every <c>dotnet</c> call apart from the queries for its version
    /// </summary>
    /// <param name="arguments">Arguments passed to the script behind the project</param>
    /// <returns>The calls in their order, their arguments separated by spaces</returns>
    private async Task<string[]> GetCallsOfTestScriptAsync(string[] arguments)
    {
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, _checkout))
        {
            var (exitCode, output, error) = await RunWithinPatienceAsync(fixture, bash, "test.sh", ["--project", "core", .. arguments]);

            Assert.AreEqual(0, exitCode, $"{output}{error}");

            return fixture.ReadCalls().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        }
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _checkout?.Dispose();
    }

    #endregion // IDisposable
}