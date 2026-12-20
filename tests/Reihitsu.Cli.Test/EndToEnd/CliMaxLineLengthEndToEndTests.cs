using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for <c>--max-line-length</c> and for a <c>reihitsu.json</c> next to the formatted files: the option's
/// usage text and argument errors (CLI-002, CLI-025), and real runs whose output does not depend on the maximum line length
/// (CLI-025, CLI-026, FMT-PIPE-040)
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliMaxLineLengthEndToEndTests
{
    #region Constants

    /// <summary>
    /// A file with an unformatted field
    /// </summary>
    private const string UnformattedSource = "class A\n{\n    int  x;\n}\n";

    /// <summary>
    /// A file that needs no formatting
    /// </summary>
    private const string FormattedSource = "class A\n{\n    int x;\n}";

    /// <summary>
    /// The input of the FMT-PIPE-040 example, whose call line of 81 characters stays unchanged for every maximum line length
    /// </summary>
    private const string LongLineSource = """
                                          class C
                                          {
                                              void M()
                                              {
                                                  var result = Compute(first: 1, second: 2, third: 3, fourth: 4, fifth: 5);
                                              }

                                              int Compute(int first, int second, int third, int fourth, int fifth) => first;
                                          }
                                          """;

    /// <summary>
    /// The output of the FMT-PIPE-040 example
    /// </summary>
    private const string LongLineFormatted = """
                                             class C
                                             {
                                                 void M()
                                                 {
                                                     var result = Compute(first: 1, second: 2, third: 3, fourth: 4, fifth: 5);
                                                 }

                                                 int Compute(int first, int second, int third, int fourth, int fifth)
                                                 {
                                                     return first;
                                                 }
                                             }
                                             """;

    /// <summary>
    /// The first usage line of the option
    /// </summary>
    private const string UsageOptionLine = "  --max-line-length <length>";

    /// <summary>
    /// The second usage line of the option
    /// </summary>
    private const string UsageDescriptionLine = "               Maximum line length (default: formatting.maximumLineLength of the nearest reihitsu.json, or 150)";

    /// <summary>
    /// The first line of the usage text
    /// </summary>
    private const string UsageFirstLine = "reihitsu-format [options] [--] [<paths>...]";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the help lists the option with the two usage lines of the specification, directly after the two lines of
    /// <c>--max-parallelism</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    public async Task HelpListsMaxLineLengthAfterMaxParallelism()
    {
        var (exitCode, output, _) = await Run(["--help"]);

        var lines = Lines(output);
        var optionIndex = lines.IndexOf(UsageOptionLine);
        var parallelismIndex = lines.IndexOf("  --max-parallelism <count>");

        Assert.AreEqual(ExitCodes.Success, exitCode);
        Assert.IsGreaterThanOrEqualTo(0, optionIndex);
        Assert.AreEqual(UsageDescriptionLine, lines[optionIndex + 1]);
        Assert.AreEqual(parallelismIndex + 2, optionIndex);
    }

    /// <summary>
    /// Verifies the specification example: an invalid length writes the invalid-value error and the usage text to standard
    /// error, exits with code 2, and touches no file
    /// </summary>
    /// <param name="value">The value given to the option</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-002")]
    [Requirement("CLI-025")]
    [DataRow("0")]
    [DataRow("-1")]
    [DataRow("+120")]
    [DataRow(" 120")]
    [DataRow("wide")]
    [DataRow("120.5")]
    [DataRow("2147483648")]
    public async Task InvalidLengthFailsBeforeAnyFileIsRead(string value)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", UnformattedSource);

            var (exitCode, output, error) = await Run(["--max-line-length", value, filePath]);

            var errorLines = Lines(error);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, output);
            Assert.AreEqual($"Invalid value for --max-line-length: '{value}'. Expected a whole number of 1 or more.", errorLines[0]);
            Assert.AreEqual(UsageFirstLine, errorLines[1]);
            Assert.AreEqual(UnformattedSource, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies the specification example: <c>--max-line-length</c> as the last argument writes the missing-value error and
    /// the usage text to standard error and exits with code 2
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-002")]
    public async Task MissingLengthFailsWithMissingValueError()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", UnformattedSource);

            var (exitCode, output, error) = await Run(["--check", filePath, "--max-line-length"]);

            var errorLines = Lines(error);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, output);
            Assert.AreEqual("Missing value for --max-line-length.", errorLines[0]);
            Assert.AreEqual(UsageFirstLine, errorLines[1]);
        }
    }

    /// <summary>
    /// Verifies that an invalid length takes precedence over <c>--help</c> and <c>--version</c>
    /// </summary>
    /// <param name="flag">The help or version flag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-002")]
    [DataRow("--help")]
    [DataRow("--version")]
    public async Task InvalidLengthTakesPrecedenceOverHelpAndVersion(string flag)
    {
        var (exitCode, output, error) = await Run(["--max-line-length", "wide", flag]);

        Assert.AreEqual(ExitCodes.Error, exitCode);
        Assert.AreEqual(string.Empty, output);
        Assert.AreEqual("Invalid value for --max-line-length: 'wide'. Expected a whole number of 1 or more.", Lines(error)[0]);
    }

    /// <summary>
    /// Verifies the specification example: <c>--check --max-line-length 120</c> writes what the run without the option writes,
    /// with the same exit code, for every accepted length, also the smallest one
    /// </summary>
    /// <param name="length">The length given to the option</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    [Requirement("FMT-PIPE-040")]
    [DataRow("120")]
    [DataRow("1")]
    [DataRow("0120")]
    [DataRow("2147483647")]
    public async Task CheckWithLengthWritesWhatCheckWithoutLengthWrites(string length)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile("A.cs", UnformattedSource);
            tempDir.CreateFile("C.cs", LongLineSource);
            tempDir.CreateFile("F.cs", FormattedSource);

            var (withoutExitCode, withoutOutput, withoutError) = await Run(["--check", "--verbose", tempDir.Path]);
            var (exitCode, output, error) = await Run(["--check", "--verbose", "--max-line-length", length, tempDir.Path]);

            Assert.AreEqual(ExitCodes.FormattingNeeded, withoutExitCode);
            Assert.AreEqual(withoutExitCode, exitCode);
            Assert.AreEqual(withoutOutput, output);
            Assert.AreEqual(string.Empty, withoutError);
            Assert.AreEqual(withoutError, error);
        }
    }

    /// <summary>
    /// Verifies the FMT-PIPE-040 example through the CLI: in write mode, the file is formatted to the same output with the
    /// maximum line length 40, with 150, and without the option, and the line of 81 characters stays unchanged
    /// </summary>
    /// <param name="arguments">The options of the run, separated by spaces, or an empty text for none</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    [Requirement("FMT-PIPE-040")]
    [DataRow("--max-line-length 40")]
    [DataRow("--max-line-length 150")]
    [DataRow("")]
    public async Task WriteModeFormatsLongLineExampleToTheSameOutputForEveryLength(string arguments)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("C.cs", LongLineSource);
            var options = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var (exitCode, _, error) = await Run([.. options, filePath]);

            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(LongLineFormatted, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies the CLI-026 example on the real file system with configuration files that RH0001 reports no problem in: the
    /// run over files below a <c>reihitsu.json</c> with a <c>formatting</c> section, below one without it, and below none,
    /// writes what the same run writes without any <c>reihitsu.json</c>, nothing on standard error, and the same exit code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [Requirement("FMT-PIPE-040")]
    public async Task CheckBelowValidConfigurationFilesWritesWhatCheckWithoutThemWrites()
    {
        using (var withDir = new TemporaryDirectoryFixture())
            using (var withoutDir = new TemporaryDirectoryFixture())
            {
                foreach (var directory in new[] { withDir, withoutDir })
                {
                    directory.CreateFile(Path.Combine("src", "A.cs"), UnformattedSource);
                    directory.CreateFile(Path.Combine("src", "legacy", "B.cs"), LongLineSource);
                    directory.CreateFile(Path.Combine("tools", "C.cs"), FormattedSource);
                }

                withDir.CreateFile("reihitsu.json", """{ "formatting": { "maximumLineLength": 40 } }""");
                withDir.CreateFile(Path.Combine("src", "legacy", "reihitsu.json"), """{ "naming": { "allowedNamespaceDeclarations": ["Legacy"] } }""");
                withDir.CreateFile(Path.Combine("tools", "reihitsu.json"), """{ "formatting": { "maximumLineLength": 100 } }""");

                var (withoutExitCode, withoutOutput, withoutError) = await Run(["--check", "--verbose", withoutDir.Path]);
                var (exitCode, output, error) = await Run(["--check", "--verbose", withDir.Path]);

                Assert.AreEqual(ExitCodes.FormattingNeeded, withoutExitCode);
                Assert.AreEqual(withoutExitCode, exitCode);
                Assert.AreEqual(withoutOutput.Replace(withoutDir.Path, "<root>", StringComparison.Ordinal), output.Replace(withDir.Path, "<root>", StringComparison.Ordinal));
                Assert.AreEqual(string.Empty, withoutError);
                Assert.AreEqual(string.Empty, error);
            }
    }

    /// <summary>
    /// Runs the CLI and captures its exit code and console output
    /// </summary>
    /// <param name="arguments">The command-line arguments</param>
    /// <returns>The exit code, standard output, and standard error</returns>
    private static async Task<(int ExitCode, string Output, string Error)> Run(string[] arguments)
    {
        using (var capture = new ConsoleCapture())
        {
            var exitCode = await Program.Main(arguments);

            return (exitCode, capture.StandardOutput, capture.StandardError);
        }
    }

    /// <summary>
    /// Splits console output into its lines, without the line break that ends the last one
    /// </summary>
    /// <param name="text">The console output</param>
    /// <returns>The lines</returns>
    private static System.Collections.Generic.List<string> Lines(string text)
    {
        var lines = text.Split(Environment.NewLine).ToList();

        if (lines.Count > 0 && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return lines;
    }

    #endregion // Methods
}