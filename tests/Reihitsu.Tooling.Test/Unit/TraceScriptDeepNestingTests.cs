using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <c>scripts/trace.sh</c> on a file nested so deeply that parsing and formatting it need more stack than a small
/// thread stack provides: the trace prints its per-pass report to the end and exits with the code that report states, the same
/// report and exit code under every stack size the process is started with, instead of crashing with a stack overflow or
/// running short of stack in a phase. The process's stack limit is set with <c>ulimit -s</c>
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class TraceScriptDeepNestingTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "trace.sh";

    /// <summary>
    /// File name of the fixture
    /// </summary>
    private const string FixtureName = "Deep.cs";

    /// <summary>
    /// The line that starts the report of the first pass
    /// </summary>
    private const string FirstPassHeader = "Pass 1";

    /// <summary>
    /// The prefix of the closing line of a trace that ended stable
    /// </summary>
    private const string StableSummaryPrefix = "Stable after pass ";

    /// <summary>
    /// The closing line of a one-pass trace that did not end stable
    /// </summary>
    private const string NotStableSummary = "Not stable after 1 pass(es).";

    /// <summary>
    /// Exit code of the script for a trace that ended stable
    /// </summary>
    private const int StableExitCode = 0;

    /// <summary>
    /// Exit code of the script for a trace that did not end stable within its passes
    /// </summary>
    private const int NotStableExitCode = 1;

    /// <summary>
    /// Number of characters of the output and the error text a failure message quotes
    /// </summary>
    private const int MessageLength = 2000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that tracing one pass of a deeply nested file, which is valid C#, prints the report of the pass and its closing
    /// line, exits with the code that closing line states, and reports no stack overflow and no shortage of stack, under a
    /// stack of one megabyte, of two megabytes, and of eight megabytes, and that the report and the exit code are the same
    /// under each
    /// </summary>
    /// <param name="nesting">Number of nested parenthesized invocations</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(6400)]
    [DataRow(1600)]
    public async Task TraceReportsADeeplyNestedFileTheSameWayUnderEveryStackSize(int nesting)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile(FixtureName, DeeplyNestedFixture.CreateSource(nesting));

            var filePath = System.IO.Path.Combine(fixture.Path, FixtureName);
            var reports = new List<(int StackKilobytes, int ExitCode, string Report)>();

            foreach (var stackKilobytes in new[] { 1024, 2048, 8192 })
            {
                // Act
                var (exitCode, output, error) = await StackLimitedScriptRunner.RunRepositoryScriptAsync(bash,
                                                                                                        stackKilobytes,
                                                                                                        Script,
                                                                                                        [filePath, "--passes", "1"],
                                                                                                        TestContext.CancellationToken);

                // Assert
                var context = $"Stack {stackKilobytes} KB, exit code {exitCode}.{Environment.NewLine}{Truncate(output)}{Truncate(error)}";
                var lines = CapturedOutput.SplitLines(output).Where(line => line.Length > 0).ToList();

                Assert.DoesNotContain("Stack overflow", error, context);
                Assert.DoesNotContain("Insufficient stack", error, context);
                Assert.Contains(FirstPassHeader, lines, context);

                var summary = lines[^1];
                var stable = summary.StartsWith(StableSummaryPrefix, StringComparison.Ordinal);

                Assert.IsTrue(stable || summary == NotStableSummary, $"The report does not end with a closing line. {context}");
                Assert.AreEqual(stable ? StableExitCode : NotStableExitCode,
                                exitCode,
                                $"The exit code does not match the closing line '{summary}'. {context}");

                reports.Add((stackKilobytes, exitCode, output));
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

    /// <summary>
    /// Shortens text for a failure message, since the report of a deeply nested file holds lines of many thousand characters
    /// </summary>
    /// <param name="text">Text to shorten</param>
    /// <returns>The first characters of the text</returns>
    private static string Truncate(string text)
    {
        return text.Length <= MessageLength ? text : text[..MessageLength] + "...";
    }

    #endregion // Methods
}