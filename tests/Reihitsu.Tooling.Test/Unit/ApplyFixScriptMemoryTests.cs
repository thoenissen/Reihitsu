using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the memory <c>scripts/apply-fix.sh</c> needs for a sweep: it does not add up over the fixtures, so a sweep of
/// many small fixtures runs next to a build or a test run. Each test measures the largest resident memory of the script's
/// app alone, which neither the machine's load nor its memory size raises
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class ApplyFixScriptMemoryTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "apply-fix.sh";

    /// <summary>
    /// Assembly name of the script's app
    /// </summary>
    private const string ApplicationName = "Reihitsu.ApplyFix";

    /// <summary>
    /// Diagnostic ID of the rule for combined field declarations, whose code fix splits them
    /// </summary>
    private const string CombinedFieldsDiagnosticId = "RH7101";

    /// <summary>
    /// The largest peak memory of a sweep in megabytes. It lies above what a sweep of one fixture needs in either mode when
    /// nothing is released (285 MB and 655 MB), and at about a quarter of what the sweeps below need when every analyzed project stays
    /// in memory until the end (more than 3 GB each)
    /// </summary>
    private const long MaximumPeakMegabytes = 768;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the peak memory of a diagnostics-only sweep stays below the limit. Each of the 40 arms analyzes one
    /// project
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DiagnosticsOnlySweepDoesNotAddUpMemoryOverItsFixtures()
    {
        await VerifyPeakMemoryAsync(20,
                                    ["--diagnostics-only"],
                                    "DIAGNOSTICS RUN: 20 fixture(s) x 2 endings — 40 diagnostic(s), 0 no-diagnostic, 0 analyzer-failure, 0 parse-error");
    }

    /// <summary>
    /// Verifies that the peak memory of a code-fix sweep stays below the limit. Each of the 12 arms analyzes or compiles one
    /// project four times: the fixture is compiled and analyzed, and so is the fix result
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CodeFixSweepDoesNotAddUpMemoryOverItsFixtures()
    {
        await VerifyPeakMemoryAsync(6,
                                    [],
                                    "CODE-FIX RUN: 6 fixture(s) x 2 endings — 12 fixed, 0 no-fix-offered, 0 no-diagnostic, 0 not-converged, 0 no-progress, 0 analyzer-failure, 0 parse-error, 0 invalid-result, 0 line-ending-drift");
    }

    /// <summary>
    /// Runs a sweep over fixtures with one combined field declaration each and asserts that it completed and that the peak
    /// memory of its app stays below <see cref="MaximumPeakMegabytes"/>
    /// </summary>
    /// <param name="fixtureCount">Number of fixtures</param>
    /// <param name="modeArguments">Arguments that select the mode</param>
    /// <param name="expectedSummary">The summary line of the complete sweep</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    private async Task VerifyPeakMemoryAsync(int fixtureCount, string[] modeArguments, string expectedSummary)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            for (var index = 0; index < fixtureCount; index++)
            {
                fixture.CreateFile($"Sample{index}.cs", $"internal class Sample{index}\n{{\n    private int _first, _second;\n}}\n");
            }

            // Act
            var (exitCode, output, error, peakMegabytes) = await PeakMemoryScriptRunner.RunAsync(bash,
                                                                                                 Script,
                                                                                                 ApplicationName,
                                                                                                 fixture.Path,
                                                                                                 [
                                                                                                     .. modeArguments,
                                                                                                     CombinedFieldsDiagnosticId,
                                                                                                     fixture.Path
                                                                                                 ],
                                                                                                 TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains(expectedSummary, CapturedOutput.SplitLines(output));
            Assert.IsGreaterThan(0L, peakMegabytes, $"No running process of {ApplicationName} was found, so nothing was measured.");

            TestContext.WriteLine($"Peak memory: {peakMegabytes} MB");

            Assert.IsLessThan(MaximumPeakMegabytes, peakMegabytes, $"Peak memory of {ApplicationName} in megabytes over {fixtureCount} fixtures.");
        }
    }

    #endregion // Methods
}