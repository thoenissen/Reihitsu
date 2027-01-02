using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for <c>--max-line-length</c> and for a <c>reihitsu.json</c> next to the formatted files: the option's
/// usage text and argument errors (CLI-002, CLI-025), and real runs that wrap the lines over the maximum line length of each file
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
    /// The input of the FMT-PIPE-040 example, which holds a call line of 81 characters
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
    /// The output of the FMT-PIPE-040 example for a maximum line length its call line does not exceed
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
    /// The output of the FMT-PIPE-040 example for the maximum line length 80
    /// </summary>
    private const string LongLineWrapped = """
                                           class C
                                           {
                                               void M()
                                               {
                                                   var result = Compute(first: 1,
                                                                        second: 2,
                                                                        third: 3,
                                                                        fourth: 4,
                                                                        fifth: 5);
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
    /// Verifies the specification example: a file that is formatted apart from a line of 130 characters needs formatting with
    /// <c>--check --max-line-length 120</c>, and neither with a length the line does not exceed nor without the option
    /// </summary>
    /// <param name="arguments">The options of the run behind <c>--check</c>, separated by spaces, or an empty text for none</param>
    /// <param name="expectedExitCode">The expected exit code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    [Requirement("FMT-PIPE-040")]
    [DataRow("--max-line-length 120", ExitCodes.FormattingNeeded)]
    [DataRow("--max-line-length 0129", ExitCodes.FormattingNeeded)]
    [DataRow("--max-line-length 130", ExitCodes.Success)]
    [DataRow("--max-line-length 2147483647", ExitCodes.Success)]
    [DataRow("", ExitCodes.Success)]
    public async Task CheckReportsAFileWithALineOverTheLength(string arguments, int expectedExitCode)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", CreateSourceWithCallLine(130));
            var options = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var (exitCode, output, error) = await Run(["--check", .. options, tempDir.Path]);

            Assert.AreEqual(expectedExitCode, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(expectedExitCode == ExitCodes.FormattingNeeded, output.Contains(Path.GetFileName(filePath), StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// Verifies that <c>--check</c> reports a file whose only line over the length is a condition of 160 characters, and does not when the
    /// option allows the line
    /// </summary>
    /// <param name="arguments">The arguments behind <c>--check</c>, separated by spaces</param>
    /// <param name="expectedExitCode">The expected exit code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    [Requirement("FMT-BREAK-089")]
    [DataRow("", ExitCodes.FormattingNeeded)]
    [DataRow("--max-line-length 159", ExitCodes.FormattingNeeded)]
    [DataRow("--max-line-length 170", ExitCodes.Success)]
    public async Task CheckReportsAFileWithAConditionOverTheLength(string arguments, int expectedExitCode)
    {
        var name = new string('a', 160 - "        if ( && second)".Length);

        await AssertCheck($"class C\n{{\n    void M()\n    {{\n        if ({name} && second)\n        {{\n        }}\n    }}\n}}",
                          arguments,
                          expectedExitCode);
    }

    /// <summary>
    /// Verifies that <c>--check</c> reports a file with a line break between the elements of a tuple whatever the length is
    /// </summary>
    /// <param name="arguments">The arguments behind <c>--check</c>, separated by spaces</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("")]
    [DataRow("--max-line-length 1")]
    [DataRow("--max-line-length 2147483647")]
    public async Task CheckReportsAFileWithAWrappedTupleAtEveryLength(string arguments)
    {
        await AssertCheck("class C\n{\n    object _x = (1,\n                 2);\n}", arguments, ExitCodes.FormattingNeeded);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-040 example through the CLI: in write mode, the call line of 81 characters stays with the maximum
    /// line length 81, with 150, and without the option, and is wrapped with 80
    /// </summary>
    /// <param name="arguments">The options of the run, separated by spaces, or an empty text for none</param>
    /// <param name="isWrapped">Whether the call is wrapped</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    [Requirement("FMT-PIPE-040")]
    [DataRow("--max-line-length 80", true)]
    [DataRow("--max-line-length 81", false)]
    [DataRow("--max-line-length 150", false)]
    [DataRow("", false)]
    public async Task WriteModeWrapsTheLongLineExampleOverTheLength(string arguments, bool isWrapped)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("C.cs", LongLineSource);
            var options = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var (exitCode, _, error) = await Run([.. options, filePath]);

            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(isWrapped ? LongLineWrapped : LongLineFormatted, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies the configuration files of the CLI-026 example on the real file system: a line of 110 characters stays below a
    /// <c>reihitsu.json</c> with the length 120 and below one without the setting, also in a second directory of the run, and is
    /// wrapped below one with the length 100; the option overrides every file
    /// </summary>
    /// <param name="arguments">The options of the run, separated by spaces, or an empty text for none</param>
    /// <param name="wrappedFiles">The names of the files whose line is wrapped, separated by spaces</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [Requirement("FMT-PIPE-040")]
    [DataRow("", "C.cs")]
    [DataRow("--max-line-length 80", "A.cs B.cs C.cs D.cs")]
    public async Task EachFileIsWrappedAtTheLengthOfItsNearestConfigurationFile(string arguments, string wrappedFiles)
    {
        using (var workDir = new TemporaryDirectoryFixture())
        {
            using (var otherDir = new TemporaryDirectoryFixture())
            {
                var source = CreateSourceWithCallLine(110);
                var files = new[]
                            {
                                workDir.CreateFile(Path.Combine("src", "A.cs"), source),
                                workDir.CreateFile(Path.Combine("src", "legacy", "B.cs"), source),
                                workDir.CreateFile(Path.Combine("tools", "C.cs"), source),
                                otherDir.CreateFile("D.cs", source)
                            };

                workDir.CreateFile("reihitsu.json", """{ "formatting": { "maximumLineLength": 120 } }""");
                workDir.CreateFile(Path.Combine("src", "legacy", "reihitsu.json"),
                                   """{ "naming": { "allowedNamespaceDeclarations": ["Legacy"] } }""");
                workDir.CreateFile(Path.Combine("tools", "reihitsu.json"), """{ "formatting": { "maximumLineLength": 100 } }""");

                var (exitCode, _, error) = await Run([.. arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries), workDir.Path, otherDir.Path]);

                Assert.AreEqual(ExitCodes.Success, exitCode);
                Assert.AreEqual(string.Empty, error);

                foreach (var file in files)
                {
                    var isWrapped = wrappedFiles.Split(' ').Contains(Path.GetFileName(file));
                    var expected = isWrapped ? source.Replace(", second", ",\n             second", StringComparison.Ordinal) : source;

                    Assert.AreEqual(expected,
                                    await File.ReadAllTextAsync(file, TestContext.CancellationToken),
                                    $"The file {Path.GetFileName(file)}.");
                }
            }
        }
    }

    /// <summary>
    /// Runs <c>--check</c> on a directory with one file and asserts the exit code and whether the output names the file
    /// </summary>
    /// <param name="source">The text of the file</param>
    /// <param name="arguments">The arguments behind <c>--check</c>, separated by spaces</param>
    /// <param name="expectedExitCode">The expected exit code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertCheck(string source, string arguments, int expectedExitCode)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", source);

            var (exitCode, output, error) = await Run(["--check", .. arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries), tempDir.Path]);

            Assert.AreEqual(expectedExitCode, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(expectedExitCode == ExitCodes.FormattingNeeded, output.Contains(Path.GetFileName(filePath), StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// Creates a file that is formatted apart from a call whose line has the given length
    /// </summary>
    /// <param name="length">The length of the line</param>
    /// <returns>The text of the file, with LF line endings</returns>
    private static string CreateSourceWithCallLine(int length)
    {
        var name = new string('a', length - "        Call(, second);".Length);

        return $"class C\n{{\n    void M()\n    {{\n        Call({name}, second);\n    }}\n}}";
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