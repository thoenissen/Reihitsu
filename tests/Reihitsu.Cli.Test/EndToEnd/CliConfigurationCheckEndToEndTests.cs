using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for the check of the configuration files before a run (CLI-027): a nearest <c>reihitsu.json</c> in which
/// RH0001 reports a problem, or that cannot be read, stops the run with one error line per problem and exit code 2, and
/// <c>--max-line-length</c> lets the run go on without reading it
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliConfigurationCheckEndToEndTests
{
    #region Constants

    /// <summary>
    /// A file that needs no formatting
    /// </summary>
    private const string FormattedSource = "class A\n{\n    int x;\n}";

    /// <summary>
    /// A file with an unformatted field
    /// </summary>
    private const string UnformattedSource = "class A\n{\n    int  x;\n}\n";

    /// <summary>
    /// The summary line of a <c>--check</c> run over one file that needs no formatting
    /// </summary>
    private const string CleanCheckSummary = "0 of 1 file(s) need formatting.";

    /// <summary>
    /// RH0001's description of a <c>formatting.maximumLineLength</c> value it does not accept
    /// </summary>
    private const string InvalidLengthProblem = "The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.";

    /// <summary>
    /// RH0001's description of an invalid JSON syntax
    /// </summary>
    private const string InvalidJsonProblem = "The configuration file contains invalid JSON syntax.";

    /// <summary>
    /// RH0001's description of an empty or whitespace-only file
    /// </summary>
    private const string EmptyProblem = "The configuration file must not be empty or whitespace-only.";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The rows of the CLI-027 example whose configuration file RH0001 reports a problem in, and further problems in other
    /// sections and in an occurrence RH0001-009 ignores: the text of the configuration file, and RH0001's descriptions of its
    /// problems in the order of their positions, separated by line feeds
    /// </summary>
    public static IEnumerable<object[]> ProblemRows
    {
        get
        {
            yield return ["""{ "formatting": { "maximumLineLength": 120 }, "naming": 1 }""", "The 'naming' section must be a JSON object."];
            yield return ["""{ "Formatting": { "maximumLineLength": 120 } }""", "Unknown configuration section 'Formatting'."];
            yield return ["""{ "formatting": { "maximumLineLength": 0 } }""", InvalidLengthProblem];
            yield return ["""{ "formatting": 150 }""", "The 'formatting' section must be a JSON object."];
            yield return ["""{ "formatting": { "maximumLineWidth": 120 } }""", "Unknown configuration setting 'formatting.maximumLineWidth'."];
            yield return [
                             """{ "formatting": { "maximumLineLength": 120, "maximumLineLength": 0 } }""",
                             "The 'formatting.maximumLineLength' setting appears more than once."
                         ];
            yield return [
                             """{ "formatting": { "maximumLineLength": 0, "maximumLineLength": 120 } }""",
                             InvalidLengthProblem + "\n" + "The 'formatting.maximumLineLength' setting appears more than once."
                         ];
            yield return [
                             """{ "formatting": { }, "formatting": { "maximumLineLength": 120 } }""",
                             "The 'formatting' section appears more than once."
                         ];
            yield return ["""{ "formatting": { }, "formatting": { "maximumLineLength": 0 } }""", "The 'formatting' section appears more than once."];
            yield return ["""[ ]""", "The configuration root must be a JSON object."];
            yield return [string.Empty, EmptyProblem];
            yield return [" \n\t\n", EmptyProblem];
            yield return ["""{ } junk""", InvalidJsonProblem];
            yield return [
                             """{ "formatting": { "maximumLineLength": 120 }, "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }""",
                             InvalidJsonProblem
                         ];
            yield return [
                             """{ "design": { "maximumMethodLines": 0 } }""",
                             "The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647."
                         ];
            yield return ["""{ "naming": { "x": 1 } }""", "Unknown configuration setting 'naming.x'."];
            yield return ["""{ "layout": 1 }""", "Unknown configuration section 'layout'."];
        }
    }

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the rows of the CLI-027 example: <c>--check</c> over a file whose nearest configuration file holds a problem
    /// writes one error line per problem, in the order of the problems in the file, nothing on standard output, and exits with
    /// code 2; a problem inside an occurrence that RH0001-009 ignores writes no line
    /// </summary>
    /// <param name="configuration">Text of the configuration file</param>
    /// <param name="problems">RH0001's descriptions of the problems, separated by line feeds</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-027")]
    [Requirement("CLI-017")]
    [DynamicData(nameof(ProblemRows))]
    public async Task ConfigurationFileWithAProblemStopsTheCheckRun(string configuration, string problems)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "A.cs"), FormattedSource);

            var configurationPath = tempDir.CreateFile(Path.Combine("src", "reihitsu.json"), configuration);

            var (exitCode, output, error) = await Run(["--check", Path.Combine(tempDir.Path, "src")]);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, output);
            Assert.AreSequenceEqual(problems.Split('\n').Select(problem => $"Error: {configurationPath}: {problem}").ToList(), Lines(error));
        }
    }

    /// <summary>
    /// Verifies the CLI-027 example that with <c>--max-line-length 100</c>, every row whose configuration file holds a problem
    /// writes the summary of a run that needs no formatting, nothing on standard error, and exits with code 0
    /// </summary>
    /// <param name="configuration">Text of the configuration file</param>
    /// <param name="problems">RH0001's descriptions of the problems, which the run must not write</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-027")]
    [Requirement("CLI-025")]
    [DynamicData(nameof(ProblemRows))]
    public async Task MaxLineLengthLetsTheCheckRunGoOnBelowAConfigurationFileWithAProblem(string configuration, string problems)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "A.cs"), FormattedSource);
            tempDir.CreateFile(Path.Combine("src", "reihitsu.json"), configuration);

            var (exitCode, output, error) = await Run(["--check", "--max-line-length", "100", Path.Combine(tempDir.Path, "src")]);

            Assert.AreEqual(ExitCodes.Success, exitCode, problems);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(CleanCheckSummary, Lines(output)[^1]);
        }
    }

    /// <summary>
    /// Verifies the first row of the CLI-027 example: without a configuration file, with a valid one, and with a valid one after
    /// a UTF-8 byte order mark, the run writes nothing on standard error, the summary of a run that needs no formatting, and
    /// exits with code 0
    /// </summary>
    /// <param name="kind">The configuration file: <c>absent</c>, <c>valid</c>, or <c>valid-bom</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-027")]
    [DataRow("absent")]
    [DataRow("valid")]
    [DataRow("valid-bom")]
    public async Task AbsentOrValidConfigurationFileLetsTheCheckRunGoOn(string kind)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "A.cs"), FormattedSource);

            if (kind != "absent")
            {
                tempDir.CreateFile(Path.Combine("src", "reihitsu.json"),
                                   """{ "formatting": { "maximumLineLength": 120 } }""",
                                   new UTF8Encoding(encoderShouldEmitUTF8Identifier: kind == "valid-bom"));
            }

            var (exitCode, output, error) = await Run(["--check", Path.Combine(tempDir.Path, "src")]);

            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(CleanCheckSummary, Lines(output)[^1]);
        }
    }

    /// <summary>
    /// Verifies the CLI-027 row of a configuration file whose bytes are not valid in its encoding, which is taken from its byte
    /// order mark (CLI-026): bytes that are not valid UTF-8 without a byte order mark, and an unpaired surrogate after a UTF-16
    /// byte order mark, stop the run with the line that names the system's message of the failure
    /// </summary>
    /// <param name="encodingName">The encoding of the file: <c>utf-8</c> or <c>utf-16</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-027")]
    [Requirement("CLI-026")]
    [DataRow("utf-8")]
    [DataRow("utf-16")]
    public async Task ConfigurationFileWithBytesNotValidInItsEncodingStopsTheRun(string encodingName)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            byte[] bytes;
            string message;

            if (encodingName == "utf-8")
            {
                bytes = [.. Encoding.ASCII.GetBytes("{ \"layout\": \""), 0xC3, 0x28, .. Encoding.ASCII.GetBytes("\" }")];
                message = GetDecodingMessage(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), bytes, 0);
            }
            else
            {
                bytes = [0xFF, 0xFE, .. Encoding.Unicode.GetBytes("{ \""), 0x00, 0xD8, .. Encoding.Unicode.GetBytes("\": 1 }")];
                message = GetDecodingMessage(new UnicodeEncoding(bigEndian: false, byteOrderMark: false, throwOnInvalidBytes: true), bytes, 2);
            }

            var sourcePath = tempDir.CreateFile(Path.Combine("src", "A.cs"), UnformattedSource);
            var configurationPath = tempDir.CreateFile(Path.Combine("src", "reihitsu.json"), bytes);

            var (exitCode, output, error) = await Run([Path.Combine(tempDir.Path, "src")]);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, output);
            Assert.AreSequenceEqual(new[] { $"Error: {configurationPath}: the file could not be read ({message})." }, Lines(error));
            Assert.AreEqual(UnformattedSource, await File.ReadAllTextAsync(sourcePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies the CLI-027 example of two configuration files with problems: the write run over <c>b</c> and then <c>a</c>
    /// writes the line of <c>a/reihitsu.json</c> before the line of <c>b/reihitsu.json</c>, exits with code 2, and writes no
    /// file below either directory
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-027")]
    public async Task ProblemsOfTwoConfigurationFilesAreWrittenInPathOrder()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var aSource = tempDir.CreateFile(Path.Combine("a", "A.cs"), UnformattedSource);
            var bSource = tempDir.CreateFile(Path.Combine("b", "B.cs"), UnformattedSource);
            var aConfiguration = tempDir.CreateFile(Path.Combine("a", "reihitsu.json"), """{ "formatting": 0 }""");
            var bConfiguration = tempDir.CreateFile(Path.Combine("b", "reihitsu.json"), """{ "layout": 1 }""");

            var (exitCode, output, error) = await Run([Path.Combine(tempDir.Path, "b"), Path.Combine(tempDir.Path, "a")]);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(string.Empty, output);
            Assert.AreSequenceEqual(new[]
                                    {
                                        $"Error: {aConfiguration}: The 'formatting' section must be a JSON object.",
                                        $"Error: {bConfiguration}: Unknown configuration section 'layout'."
                                    },
                                    Lines(error));
            Assert.AreEqual(UnformattedSource, await File.ReadAllTextAsync(aSource, TestContext.CancellationToken));
            Assert.AreEqual(UnformattedSource, await File.ReadAllTextAsync(bSource, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Gets the message of the failure to decode bytes with a strict encoding
    /// </summary>
    /// <param name="encoding">The strict encoding</param>
    /// <param name="bytes">The bytes</param>
    /// <param name="offset">The number of bytes of the byte order mark in front of the text</param>
    /// <returns>The message</returns>
    private static string GetDecodingMessage(Encoding encoding, byte[] bytes, int offset)
    {
        try
        {
            encoding.GetString(bytes, offset, bytes.Length - offset);
        }
        catch (DecoderFallbackException exception)
        {
            return exception.Message;
        }

        throw new AssertFailedException("The bytes must not be valid in the encoding.");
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
    private static List<string> Lines(string text)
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