using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <c>scripts/compile-fixture.sh</c> on a fixture nested so deeply that parsing and binding it need more stack than
/// a small thread stack provides: the script reports a result for the fixture, the same report and exit code under every stack
/// size the process is started with, instead of crashing with a stack overflow. The process's stack limit is set with
/// <c>ulimit -s</c>
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class CompileFixtureScriptDeepNestingTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "compile-fixture.sh";

    /// <summary>
    /// File name of the fixture
    /// </summary>
    private const string FixtureName = "Deep.cs";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that compiling a deeply nested fixture, which is valid C#, reports that it compiles, prints the summary, and
    /// exits with success, without a stack overflow, under a stack of one megabyte, of two megabytes, and of eight megabytes,
    /// and that the report is the same under each
    /// </summary>
    /// <param name="nesting">Number of nested parenthesized invocations</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(6400)]
    [DataRow(1600)]
    public async Task CompileReportsADeeplyNestedFixtureTheSameWayUnderEveryStackSize(int nesting)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile(FixtureName, DeeplyNestedFixture.CreateSource(nesting));

            var reports = new List<(int StackKilobytes, int ExitCode, string Report)>();

            foreach (var stackKilobytes in new[] { 1024, 2048, 8192 })
            {
                // Act
                var (exitCode, output, error) = await StackLimitedScriptRunner.RunRepositoryScriptAsync(bash,
                                                                                                        stackKilobytes,
                                                                                                        Script,
                                                                                                        [fixture.Path],
                                                                                                        TestContext.CancellationToken);

                // Assert
                var context = $"Stack {stackKilobytes} KB, exit code {exitCode}.{Environment.NewLine}{output}{error}";
                var lines = CapturedOutput.SplitLines(output);

                Assert.DoesNotContain("Stack overflow", error, context);
                Assert.Contains($"== {FixtureName} == compiles", lines, context);
                Assert.Contains("COMPILE-FIXTURE: 1 fixture(s) — 1 compiled, 0 with errors", lines, context);
                Assert.AreEqual(ExitCodes.Success, exitCode, context);

                reports.Add((stackKilobytes, exitCode, CapturedOutput.FromFirstHeader(output)));
            }

            foreach (var report in reports.Skip(1))
            {
                Assert.AreEqual(reports[0].ExitCode,
                                report.ExitCode,
                                $"Stack {report.StackKilobytes} KB against {reports[0].StackKilobytes} KB: exit codes differ.");
                Assert.AreEqual(reports[0].Report,
                                report.Report,
                                $"Stack {report.StackKilobytes} KB against {reports[0].StackKilobytes} KB: reports differ.");
            }
        }
    }

    #endregion // Methods
}