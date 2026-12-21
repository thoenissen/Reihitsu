using System.Text;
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
            fixture.CreateFile(FixtureName, CreateNestedSource(nesting));

            var reports = new List<(int StackKilobytes, int ExitCode, string Report)>();

            foreach (var stackKilobytes in new[] { 1024, 2048, 8192 })
            {
                // Act
                var (exitCode, output, error) = await RunScriptAsync(bash, stackKilobytes, [fixture.Path]);

                // Assert
                var context = $"Stack {stackKilobytes} KB, exit code {exitCode}.{Environment.NewLine}{output}{error}";
                var lines = SplitLines(output);

                Assert.DoesNotContain("Stack overflow", error, context);
                Assert.Contains($"== {FixtureName} == compiles", lines, context);
                Assert.Contains("COMPILE-FIXTURE: 1 fixture(s) — 1 compiled, 0 with errors", lines, context);
                Assert.AreEqual(ExitCodes.Success, exitCode, context);

                reports.Add((stackKilobytes, exitCode, ExtractReport(output)));
            }

            foreach (var report in reports.Skip(1))
            {
                Assert.AreEqual(reports[0].ExitCode, report.ExitCode, $"Stack {report.StackKilobytes} KB against {reports[0].StackKilobytes} KB: exit codes differ.");
                Assert.AreEqual(reports[0].Report, report.Report, $"Stack {report.StackKilobytes} KB against {reports[0].StackKilobytes} KB: reports differ.");
            }
        }
    }

    /// <summary>
    /// Builds the fixture: a method body that declares a <see langword="dynamic"/> local and nests that many parenthesized
    /// additions, each invoked with one argument, around it
    /// </summary>
    /// <param name="nesting">Number of nested parenthesized invocations</param>
    /// <returns>The fixture source</returns>
    private static string CreateNestedSource(int nesting)
    {
        var builder = new StringBuilder();

        builder.Append("class C\n{\n    void M()\n    {\n        dynamic a = 0;\n        var s = ");
        builder.Append('(', nesting);
        builder.Append('a');

        for (var index = 0; index < nesting; index++)
        {
            builder.Append(" + 1)(0)");
        }

        builder.Append(";\n    }\n}\n");

        return builder.ToString();
    }

    /// <summary>
    /// Returns the lines of a report from the first fixture header on, the summary line included
    /// </summary>
    /// <param name="output">Standard output of the run</param>
    /// <returns>The report</returns>
    private static string ExtractReport(string output)
    {
        return string.Join("\n", SplitLines(output).SkipWhile(line => line.StartsWith("== ", StringComparison.Ordinal) == false));
    }

    /// <summary>
    /// Splits text into lines on either line ending
    /// </summary>
    /// <param name="text">Text to split</param>
    /// <returns>The lines</returns>
    private static List<string> SplitLines(string text)
    {
        return [.. text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n')];
    }

    /// <summary>
    /// Runs the script in a Bash process whose stack size is limited to the given size, with <c>--no-install</c>
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="stackKilobytes">Stack size in kilobytes</param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunScriptAsync(string bash, int stackKilobytes, IEnumerable<string> arguments)
    {
        var repositoryRoot = RepositoryPaths.FindRepositoryRoot();
        var script = System.IO.Path.Combine(repositoryRoot, "scripts", Script);

        return await RepositoryScriptRunner.RunProcessAsync(bash,
                                                            ["-c", "ulimit -s \"$1\" && shift && exec bash \"$@\"", "compile-fixture-stack", stackKilobytes.ToString(System.Globalization.CultureInfo.InvariantCulture), script, .. arguments, "--no-install"],
                                                            repositoryRoot,
                                                            new Dictionary<string, string>(),
                                                            TestContext.CancellationToken);
    }

    #endregion // Methods
}