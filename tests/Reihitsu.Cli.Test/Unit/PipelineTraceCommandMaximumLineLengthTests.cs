using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Diagnostics;
using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.Unit;

/// <summary>
/// Tests for the maximum line length of <see cref="PipelineTraceCommand"/>: it comes from <c>--max-line-length</c>, or else from the
/// <c>reihitsu.json</c> nearest to the file, and is 150 when that file does not hold the setting, as in <c>reihitsu-format</c>
/// </summary>
[TestClass]
public sealed class PipelineTraceCommandMaximumLineLengthTests
{
    #region Constants

    /// <summary>
    /// A formatted file whose longest line, a call in a switch section, has 81 characters. Wrapping the call makes the section span
    /// several lines, so the switch-brace phase writes braces when the phases run again
    /// </summary>
    private const string Source = "class C\n{\n    void M(int kind)\n    {\n        switch (kind)\n        {\n            case 1:\n                Register(\"012345678901234567890123456789012345678\", kind, first);\n                break;\n        }\n    }\n}";

    /// <summary>
    /// The line the trace writes when the file is stable as written
    /// </summary>
    private const string Unchanged = "Stable after pass 1 (0 phase changes observed).";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the trace wraps the line at the length of the option, runs the phases again within the pass, and is stable
    /// behind it, and that it takes the length from the option before the nearest configuration file, and 150 when neither gives one
    /// </summary>
    /// <param name="configurationLength">The length in the nearest configuration file, or <see langword="null"/> for one without the setting</param>
    /// <param name="length">The value of the option, or <see langword="null"/> for no option</param>
    /// <param name="isWrapped">Whether the line is wrapped</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(null, "80", true)]
    [DataRow(null, "81", false)]
    [DataRow(null, null, false)]
    [DataRow(80, null, true)]
    [DataRow(81, null, false)]
    [DataRow(80, "81", false)]
    [DataRow(81, "80", true)]
    public async Task ExecuteAsyncWrapsAtTheLengthReihitsuFormatTakes(int? configurationLength, string length, bool isWrapped)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var filePath = fixture.CreateFile(Path.Combine("src", "A.cs"), Source);

            if (configurationLength != null)
            {
                fixture.CreateFile("reihitsu.json", $"{{ \"formatting\": {{ \"maximumLineLength\": {configurationLength} }} }}");
            }

            string[] arguments = length == null ? [filePath] : [filePath, "--max-line-length", length];

            // Act
            var (exitCode, output, error) = await RunAsync(arguments);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.AreEqual(string.Empty, error);

            if (isWrapped)
            {
                Assert.Contains("== Pass 1: SwitchCaseBracePhase ==", output);
                Assert.Contains("Stable after pass 2 (0 phase changes observed).", output);
            }
            else
            {
                Assert.Contains(Unchanged, output);
            }

            Assert.AreEqual(Source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that a value <c>reihitsu-format</c> does not accept, a missing value, and a configuration file with a problem are
    /// argument errors: the trace names the cause, exits with 2, and traces nothing
    /// </summary>
    /// <param name="option">The options behind the file, separated by spaces, or an empty text for none</param>
    /// <param name="configuration">The text of the configuration file next to the traced file, or <see langword="null"/> for none there</param>
    /// <param name="cause">What the error names</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("--max-line-length 0", null, "'0'")]
    [DataRow("--max-line-length wide", null, "'wide'")]
    [DataRow("--max-line-length", null, "--max-line-length")]
    [DataRow("", """{ "formatting": { "maximumLineLength": 0 } }""", "reihitsu.json")]
    public async Task ExecuteAsyncRejectsALengthReihitsuFormatRejects(string option, string configuration, string cause)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var filePath = fixture.CreateFile("A.cs", Source);

            if (configuration != null)
            {
                fixture.CreateFile("reihitsu.json", configuration);
            }

            // Act
            var (exitCode, output, error) = await RunAsync([filePath, .. option.Split(' ', StringSplitOptions.RemoveEmptyEntries)]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.StartsWith("trace: ", error);
            Assert.Contains(cause, error);
            Assert.DoesNotContain("unknown argument", error);
            Assert.DoesNotContain("Pass 1", output);
        }
    }

    /// <summary>
    /// Runs the command and captures what it writes
    /// </summary>
    /// <param name="arguments">The arguments</param>
    /// <returns>The exit code, the standard output, and the standard error</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        using (var output = new StringWriter())
        {
            using (var error = new StringWriter())
            {
                var exitCode = await PipelineTraceCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

                return (exitCode, output.ToString(), error.ToString());
            }
        }
    }

    #endregion // Methods
}