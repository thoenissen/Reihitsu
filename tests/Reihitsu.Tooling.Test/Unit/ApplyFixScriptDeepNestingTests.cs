using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <c>scripts/apply-fix.sh</c> on a fixture nested so deeply that parsing it needs more stack than a small thread
/// stack provides: the runner gives every arm a classification and an exit code of its own, and the same classification
/// under every stack size the process is started with, instead of crashing or answering differently from one run to the next.
/// The process's stack limit is set with <c>ulimit -s</c>; the main thread keeps it, while the runtime's threads, which would
/// otherwise get it too, run with the fixed stack size the script's project settings give them
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class ApplyFixScriptDeepNestingTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "apply-fix.sh";

    /// <summary>
    /// Diagnostic ID of the rule for unnecessary parentheses
    /// </summary>
    private const string UnnecessaryParenthesesDiagnosticId = "RH3002";

    /// <summary>
    /// File name of the fixture
    /// </summary>
    private const string FixtureName = "Deep.cs";

    /// <summary>
    /// The prefix of the line that ends a diagnostics-only listing
    /// </summary>
    private const string DiagnosticsSummaryPrefix = "DIAGNOSTICS RUN: ";

    /// <summary>
    /// The prefix of the line that ends a code-fix run
    /// </summary>
    private const string CodeFixSummaryPrefix = "CODE-FIX RUN: ";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the diagnostics-only listing of a deeply nested fixture classifies both arms, the same way, with an exit
    /// code that matches the classification, and gives the same listing and exit code under a stack of one megabyte, of two
    /// megabytes, and of eight megabytes
    /// </summary>
    /// <param name="nesting">Number of nested parenthesized invocations</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(6400)]
    [DataRow(1600)]
    public async Task DiagnosticsOnlyClassifiesADeeplyNestedFixtureTheSameWayUnderEveryStackSize(int nesting)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile(FixtureName, CreateNestedSource(nesting));

            var listings = new List<(int StackKilobytes, int ExitCode, string Listing)>();

            foreach (var stackKilobytes in new[] { 1024, 2048, 8192 })
            {
                // Act
                var (exitCode, output, error) = await RunScriptAsync(bash, stackKilobytes, ["--diagnostics-only", UnnecessaryParenthesesDiagnosticId, fixture.Path]);

                // Assert
                var status = AssertClassifiedArms(stackKilobytes, exitCode, output, error, DiagnosticsSummaryPrefix);

                Assert.AreEqual(status == "parse-error" ? ExitCodes.Error : ExitCodes.Success,
                                exitCode,
                                $"Stack {stackKilobytes} KB: the exit code does not match the classification '{status}'.{Environment.NewLine}{output}{error}");

                listings.Add((stackKilobytes, exitCode, ExtractListing(output)));
            }

            foreach (var listing in listings.Skip(1))
            {
                Assert.AreEqual(listings[0].ExitCode, listing.ExitCode, $"Stack {listing.StackKilobytes} KB against {listings[0].StackKilobytes} KB: exit codes differ.");
                Assert.AreEqual(listings[0].Listing, listing.Listing, $"Stack {listing.StackKilobytes} KB against {listings[0].StackKilobytes} KB: listings differ.");
            }
        }
    }

    /// <summary>
    /// Verifies that the code-fix run of the most deeply nested fixture under a stack of one megabyte classifies both arms,
    /// the same way, with an exit code that matches the classification
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CodeFixRunClassifiesADeeplyNestedFixtureUnderASmallStack()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile(FixtureName, CreateNestedSource(6400));

            // Act
            var (exitCode, output, error) = await RunScriptAsync(bash, 1024, [UnnecessaryParenthesesDiagnosticId, fixture.Path]);

            // Assert
            var status = AssertClassifiedArms(1024, exitCode, output, error, CodeFixSummaryPrefix);
            var expectedExitCode = status switch
                                   {
                                       "parse-error" => ExitCodes.Error,
                                       _ when status.StartsWith("invalid-result", StringComparison.Ordinal) => ExitCodes.Error,
                                       "analyzer-failure" => ExitCodes.Error,
                                       _ when status.StartsWith("not-converged", StringComparison.Ordinal) => ExitCodes.NotConverged,
                                       _ when status.StartsWith("no-progress", StringComparison.Ordinal) => ExitCodes.NotConverged,
                                       _ => ExitCodes.Success
                                   };

            Assert.AreEqual(expectedExitCode, exitCode, $"The exit code does not match the classification '{status}'.{Environment.NewLine}{output}{error}");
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
    /// Asserts that the run printed a classification for the LF and the CRLF arm of the fixture, the same for both, and its
    /// summary line, and that no stack overflow ended the process
    /// </summary>
    /// <param name="stackKilobytes">Stack size of the run in kilobytes</param>
    /// <param name="exitCode">Exit code of the run</param>
    /// <param name="output">Standard output of the run</param>
    /// <param name="error">Standard error of the run</param>
    /// <param name="summaryPrefix">Prefix of the summary line the mode prints</param>
    /// <returns>The classification of both arms</returns>
    private static string AssertClassifiedArms(int stackKilobytes, int exitCode, string output, string error, string summaryPrefix)
    {
        var context = $"Stack {stackKilobytes} KB, exit code {exitCode}.{Environment.NewLine}{output}{error}";
        var lines = SplitLines(output);
        var lineFeedArm = lines.SingleOrDefault(line => line.StartsWith($"== {FixtureName} [LF] == ", StringComparison.Ordinal));
        var carriageReturnLineFeedArm = lines.SingleOrDefault(line => line.StartsWith($"== {FixtureName} [CRLF] == ", StringComparison.Ordinal));

        Assert.DoesNotContain("Stack overflow", error, context);
        Assert.IsNotNull(lineFeedArm, context);
        Assert.IsNotNull(carriageReturnLineFeedArm, context);
        Assert.Contains(line => line.StartsWith(summaryPrefix, StringComparison.Ordinal), lines, context);

        var lineFeedStatus = lineFeedArm[$"== {FixtureName} [LF] == ".Length..];
        var carriageReturnLineFeedStatus = carriageReturnLineFeedArm[$"== {FixtureName} [CRLF] == ".Length..];

        Assert.AreEqual(lineFeedStatus, carriageReturnLineFeedStatus, context);

        return lineFeedStatus;
    }

    /// <summary>
    /// Returns the lines of a diagnostics-only listing from the first arm header on, the summary line included
    /// </summary>
    /// <param name="output">Standard output of the run</param>
    /// <returns>The listing</returns>
    private static string ExtractListing(string output)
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
                                                            ["-c", "ulimit -s \"$1\" && shift && exec bash \"$@\"", "apply-fix-stack", stackKilobytes.ToString(System.Globalization.CultureInfo.InvariantCulture), script, .. arguments, "--no-install"],
                                                            repositoryRoot,
                                                            new Dictionary<string, string>(),
                                                            TestContext.CancellationToken);
    }

    #endregion // Methods
}