using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <see cref="CodeFixRunCommand"/> on a fixture with several diagnostics of a shipped rule, where the code fix is
/// withheld for the first diagnostic and offered for a later one
/// </summary>
[TestClass]
public sealed class CodeFixRunCommandSeveralDiagnosticsTests
{
    #region Constants

    /// <summary>
    /// Diagnostic ID of the rule for a constant on the left of a comparison, whose code fix is withheld when a comment stands
    /// inside the comparison
    /// </summary>
    private const string ReadableConditionsDiagnosticId = "RH3005";

    /// <summary>
    /// A type whose first comparison holds a comment between its operands, so RH3005 reports it and withholds the fix, and
    /// whose second comparison RH3005 reports and fixes
    /// </summary>
    private const string WithheldThenFixableSource = "internal class Sample\n"
                                                     + "{\n"
                                                     + "    internal bool First(int value)\n"
                                                     + "    {\n"
                                                     + "        return 5 == /* kept */ value;\n"
                                                     + "    }\n"
                                                     + "\n"
                                                     + "    internal bool Second(int value)\n"
                                                     + "    {\n"
                                                     + "        return 5 == value;\n"
                                                     + "    }\n"
                                                     + "}\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the diagnostics-only listing of the fixture reports both comparisons, so the fixture carries the
    /// withheld diagnostic first and the fixable one second
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DiagnosticsOnlyListsBothComparisonsOfTheWithheldThenFixableFixture()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("mixed.cs", WithheldThenFixableSource);

            // Act
            var (exitCode, output, error) = await RunAsync("--diagnostics-only", ReadableConditionsDiagnosticId, fixture.Path);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("== mixed.cs [LF] == 2 diagnostic(s)", output);
            Assert.Contains("== mixed.cs [CRLF] == 2 diagnostic(s)", output);
            Assert.Contains("mixed.cs(5,18)-(5,20): RH3005:", output);
            Assert.Contains("mixed.cs(10,18)-(10,20): RH3005:", output);
        }
    }

    /// <summary>
    /// Verifies that the fix of the later comparison is applied and shown in the diff under both line endings although the
    /// fix of the first comparison is withheld, and that the first comparison, still reported without a fix, is left as
    /// written and ends the arm as no fix offered at the success exit code
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncAppliesTheFixOfALaterDiagnosticWhenTheFixOfTheFirstIsWithheld()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("mixed.cs", WithheldThenFixableSource);

            // Act
            var (exitCode, output, error) = await RunAsync(ReadableConditionsDiagnosticId, fixture.Path);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("== mixed.cs [LF] == no-fix-offered", output);
            Assert.Contains("== mixed.cs [CRLF] == no-fix-offered", output);

            var lines = output.Replace("\r", string.Empty, StringComparison.Ordinal).Split('\n');

            Assert.AreEqual(2, lines.Count(line => line == "-        return 5 == value;"), output);
            Assert.AreEqual(2, lines.Count(line => line == "+        return value == 5;"), output);
            Assert.DoesNotContain(line => line.StartsWith('-') && line.Contains("/* kept */", StringComparison.Ordinal), lines, output);
            Assert.DoesNotContain(line => line.StartsWith('+') && line.Contains("/* kept */", StringComparison.Ordinal), lines, output);
            Assert.Contains("CODE-FIX RUN: 1 fixture(s) x 2 endings", output);
        }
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