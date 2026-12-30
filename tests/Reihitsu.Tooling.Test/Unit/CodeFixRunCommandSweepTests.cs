using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for what <see cref="CodeFixRunCommand"/> reports for a directory of several fixtures in both modes: the order of the
/// arms, the result of each arm next to arms with another result, the exit code, and that no fixture sees another one
/// </summary>
[TestClass]
public sealed class CodeFixRunCommandSweepTests
{
    #region Constants

    /// <summary>
    /// Diagnostic ID of the rule for combined field declarations, whose code fix splits them
    /// </summary>
    private const string CombinedFieldsDiagnosticId = "RH7101";

    /// <summary>
    /// A type carrying one combined field declaration. RH7101 reports <c>_second</c> at line 3, columns 25 to 32
    /// </summary>
    private const string CombinedFieldSource = "internal class Sample\n{\n    private int _first, _second;\n}\n";

    /// <summary>
    /// A type carrying two combined field declarations. RH7101 reports <c>_b</c> and <c>_d</c> at lines 3 and 5, columns 21
    /// to 23
    /// </summary>
    private const string TwoCombinedFieldsSource = "internal class Sample\n{\n    private int _a, _b;\n\n    private int _c, _d;\n}\n";

    /// <summary>
    /// A type carrying a single declarator, which RH7101 never reports
    /// </summary>
    private const string SingleDeclaratorSource = "internal class Sample\n{\n    private int _first;\n}\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the whole listing of a diagnostics-only sweep: the fixtures in ordinal path order, each under LF and then
    /// under CRLF, every arm with its own diagnostics, also behind a fixture that does not parse, and the exit code that
    /// fixture causes
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DiagnosticsOnlyReportsEveryArmInOrdinalPathOrder()
    {
        // Arrange
        using (var fixture = CreateMixedFixtures())
        {
            // Act
            var (exitCode, output, error) = await RunAsync("--diagnostics-only", CombinedFieldsDiagnosticId, fixture.Path);

            // Assert
            var message = new RH7101DoNotCombineFieldsAnalyzer().SupportedDiagnostics
                                                                .Single(descriptor => descriptor.Id == CombinedFieldsDiagnosticId)
                                                                .MessageFormat
                                                                .ToString(CultureInfo.InvariantCulture);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreSequenceEqual(new[]
                                    {
                                        "RH7101 -> RH7101DoNotCombineFieldsAnalyzer",
                                        string.Empty,
                                        "== B.cs [LF] == 1 diagnostic(s)",
                                        $"B.cs(3,25)-(3,32): RH7101: {message}",
                                        "== B.cs [CRLF] == 1 diagnostic(s)",
                                        $"B.cs(3,25)-(3,32): RH7101: {message}",
                                        "== a.cs [LF] == no-diagnostic",
                                        "== a.cs [CRLF] == no-diagnostic",
                                        "== nested/broken.cs [LF] == parse-error",
                                        "== nested/broken.cs [CRLF] == parse-error",
                                        "== z.cs [LF] == 2 diagnostic(s)",
                                        $"z.cs(3,21)-(3,23): RH7101: {message}",
                                        $"z.cs(5,21)-(5,23): RH7101: {message}",
                                        "== z.cs [CRLF] == 2 diagnostic(s)",
                                        $"z.cs(3,21)-(3,23): RH7101: {message}",
                                        $"z.cs(5,21)-(5,23): RH7101: {message}",
                                        string.Empty,
                                        "DIAGNOSTICS RUN: 4 fixture(s) x 2 endings — 6 diagnostic(s), 2 no-diagnostic, 0 analyzer-failure, 2 parse-error",
                                        string.Empty
                                    },
                                    CapturedOutput.SplitLines(output));
        }
    }

    /// <summary>
    /// Verifies the arm headers and the summary of a code-fix sweep: the fixtures in ordinal path order, each under LF and
    /// then under CRLF, every arm with its own result, also behind a fixture that does not parse, and the exit code that
    /// fixture causes
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CodeFixRunReportsEveryArmInOrdinalPathOrder()
    {
        // Arrange
        using (var fixture = CreateMixedFixtures())
        {
            // Act
            var (exitCode, output, error) = await RunAsync(CombinedFieldsDiagnosticId, fixture.Path);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreSequenceEqual(new[]
                                    {
                                        "== B.cs [LF] == fixed (1 action(s), 1 iteration(s))",
                                        "== B.cs [CRLF] == fixed (1 action(s), 1 iteration(s))",
                                        "== a.cs [LF] == no-diagnostic",
                                        "== a.cs [CRLF] == no-diagnostic",
                                        "== nested/broken.cs [LF] == parse-error",
                                        "== nested/broken.cs [CRLF] == parse-error",
                                        "== z.cs [LF] == fixed (1 action(s), 2 iteration(s))",
                                        "== z.cs [CRLF] == fixed (1 action(s), 2 iteration(s))",
                                        "CODE-FIX RUN: 4 fixture(s) x 2 endings — 4 fixed, 0 no-fix-offered, 2 no-diagnostic, 0 not-converged, 0 no-progress, 0 analyzer-failure, 2 parse-error, 0 invalid-result, 0 line-ending-drift"
                                    },
                                    CapturedOutput.SplitLines(output)
                                                  .Where(line => line.StartsWith("== ", StringComparison.Ordinal)
                                                                 || line.StartsWith("CODE-FIX RUN: ", StringComparison.Ordinal)));
        }
    }

    /// <summary>
    /// Verifies that a fixture is the only document of its project: the rename of the file-name rule, which is withheld where
    /// a sibling document already has the new name, is applied although another fixture of the sweep has that name
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CodeFixRunDoesNotShowAFixtureTheOtherFixtures()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Mismatch.cs", "internal class Sample\n{\n}\n");
            fixture.CreateFile("Sample.cs", "internal class Sample\n{\n}\n");

            // Act
            var (exitCode, output, error) = await RunAsync("RH4001", fixture.Path);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(2, lines.Count(line => line == "Document renamed: Mismatch.cs -> Sample.cs"));
            Assert.Contains("== Sample.cs [LF] == no-diagnostic", lines);
            Assert.Contains("== Sample.cs [CRLF] == no-diagnostic", lines);
        }
    }

    /// <summary>
    /// Creates four fixtures with different results, in another order than the ordinal one. The upper-case name sorts first
    /// only ordinally
    /// </summary>
    /// <returns>The fixture directory</returns>
    private static TemporaryDirectoryFixture CreateMixedFixtures()
    {
        var fixture = new TemporaryDirectoryFixture();

        fixture.CreateFile("z.cs", TwoCombinedFieldsSource);
        fixture.CreateFile("nested/broken.cs", "internal class Sample\n{\n");
        fixture.CreateFile("a.cs", SingleDeclaratorSource);
        fixture.CreateFile("B.cs", CombinedFieldSource);

        return fixture;
    }

    /// <summary>
    /// Runs the command and captures its streams
    /// </summary>
    /// <param name="arguments">Command arguments</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(params string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await CodeFixRunCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}