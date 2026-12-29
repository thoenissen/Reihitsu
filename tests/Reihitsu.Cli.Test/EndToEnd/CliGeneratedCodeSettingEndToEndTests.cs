using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for the effect of the <c>generated_code</c> setting of an <c>.editorconfig</c>: it decides before the name and
/// the header whether a file is generated (SHARED-GEN-003, CLI-007), and a file declared not generated is processed like any other
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliGeneratedCodeSettingEndToEndTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies every cell of the CLI-028 table of values: <c>true</c> and <c>false</c>, in any casing, decide alone; an absent
    /// or empty setting and any other value leave the decision to the name and the header
    /// </summary>
    /// <param name="fileName">The name of the C# file</param>
    /// <param name="header">The first line, or an empty text</param>
    /// <param name="content">The kind of the content</param>
    /// <param name="whenFalse">The outcome for <c>false</c></param>
    /// <param name="otherwise">The outcome without a deciding value; for <c>true</c>, the file is always generated</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [Requirement("CLI-007")]
    [Requirement("CLI-008")]
    [Requirement("SHARED-GEN-003")]
    [DataRow("Model.cs", "", "unformatted", SingleFileCheck.NotFormatted, SingleFileCheck.NotFormatted, DisplayName = "Ordinary")]
    [DataRow("Model.cs", SingleFileCheck.Marker, "unformatted", SingleFileCheck.NotFormatted, SingleFileCheck.Generated, DisplayName = "Marked")]
    [DataRow("Model.g.cs", "", "unformatted", SingleFileCheck.NotFormatted, SingleFileCheck.Generated, DisplayName = "Generated name")]
    [DataRow("Model.cs", "", "syntax-error", SingleFileCheck.SyntaxErrors, SingleFileCheck.SyntaxErrors, DisplayName = "Ordinary with a syntax error")]
    [DataRow("Model.g.cs", "", "syntax-error", SingleFileCheck.SyntaxErrors, SingleFileCheck.Generated, DisplayName = "Generated name with a syntax error")]
    public async Task SettingDecidesBeforeNameAndHeader(string fileName,
                                                        string header,
                                                        string content,
                                                        string whenFalse,
                                                        string otherwise)
    {
        var outcomes = new (string Setting, string Outcome)[]
                       {
                           ("generated_code = false", whenFalse),
                           ("generated_code = False", whenFalse),
                           ("generated_code = true", SingleFileCheck.Generated),
                           ("generated_code = TRUE", SingleFileCheck.Generated),
                           ("Generated_Code = true", SingleFileCheck.Generated),
                           ("generated_code = maybe", otherwise),
                           ("generated_code =", otherwise),
                           ("indent_size = 4", otherwise)
                       };

        foreach (var (setting, outcome) in outcomes)
        {
            using (var tempDir = new TemporaryDirectoryFixture())
            {
                var filePath = tempDir.CreateFile(Path.Combine("src", fileName), SingleFileCheck.CreateContent(content, header));

                tempDir.CreateFile(Path.Combine("src", ".editorconfig"), $"[*.cs]\n{setting}\n");

                TestContext.WriteLine(setting);

                await SingleFileCheck.AssertOutcome(filePath, outcome);
            }
        }
    }

    /// <summary>
    /// Verifies that a file declared not generated is processed like any other file, whatever it holds, although its name or its
    /// header marks it as generated
    /// </summary>
    /// <param name="content">The kind of the content</param>
    /// <param name="outcome">The outcome</param>
    /// <param name="options">The options, or an empty text for none</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-003")]
    [Requirement("FMT-PIPE-006")]
    [DataRow("syntax-error", SingleFileCheck.SyntaxErrors, "", DisplayName = "Syntax error")]
    [DataRow("not-decodable", SingleFileCheck.CouldNotDecode, "", DisplayName = "Invalid bytes")]
    [DataRow("hidden-code", SingleFileCheck.HiddenCode, "", DisplayName = "Hidden code")]
    [DataRow("unsupported", SingleFileCheck.Unsupported, "", DisplayName = "Unsupported syntax")]
    [DataRow("formatted", SingleFileCheck.NotFormatted, "--utf8-bom", DisplayName = "Other encoding")]
    public async Task FileDeclaredNotGeneratedIsProcessedLikeAnyOther(string content, string outcome, string options)
    {
        foreach (var (fileName, header) in new[]
                                           {
                                               ("Model.cs", SingleFileCheck.Marker),
                                               ("Model.g.cs", string.Empty),
                                               ("Model.g.cs", SingleFileCheck.Marker)
                                           })
        {
            using (var tempDir = new TemporaryDirectoryFixture())
            {
                var filePath = tempDir.CreateFile(fileName, SingleFileCheck.CreateContent(content, header));

                tempDir.CreateFile(".editorconfig", "[*.cs]\ngenerated_code = false\n");

                TestContext.WriteLine($"{fileName} {header}");

                await SingleFileCheck.AssertOutcome(filePath, outcome, Options(options));
            }
        }
    }

    /// <summary>
    /// Verifies that a file declared generated is skipped as generated whatever it holds, although neither its name nor its
    /// header marks it
    /// </summary>
    /// <param name="content">The kind of the content</param>
    /// <param name="options">The options, or an empty text for none</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-003")]
    [DataRow("syntax-error", "", DisplayName = "Syntax error")]
    [DataRow("not-decodable", "", DisplayName = "Invalid bytes")]
    [DataRow("hidden-code", "", DisplayName = "Hidden code")]
    [DataRow("unsupported", "", DisplayName = "Unsupported syntax")]
    [DataRow("formatted", "--utf8-bom", DisplayName = "Other encoding")]
    public async Task FileDeclaredGeneratedIsSkippedWhateverItHolds(string content, string options)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.CreateContent(content, string.Empty));

            tempDir.CreateFile(".editorconfig", "[*.cs]\ngenerated_code = true\n");

            await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.Generated, Options(options));
        }
    }

    /// <summary>
    /// Verifies the CLI-028 example of a write run: a marked file declared not generated is written formatted below its marker,
    /// under LF and CRLF, and a second run changes nothing
    /// </summary>
    /// <param name="endOfLine">The line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [Requirement("FMT-PIPE-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task WriteRunFormatsAMarkedFileDeclaredNotGenerated(string endOfLine)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var source = (SingleFileCheck.Marker + SingleFileCheck.UnformattedSource).Replace("\n", endOfLine, StringComparison.Ordinal);
            var expected = (SingleFileCheck.Marker + SingleFileCheck.FormattedSource).Replace("\n", endOfLine, StringComparison.Ordinal);
            var filePath = tempDir.CreateFile("Model.cs", source);

            tempDir.CreateFile(".editorconfig", "[*.cs]\ngenerated_code = false\n");

            var first = await SingleFileCheck.Run("--verbose", filePath);

            Assert.AreEqual(expected, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
            Assert.AreEqual(ExitCodes.Success, first.ExitCode);
            Assert.StartsWith($"Formatted: {filePath}{Environment.NewLine}", first.Output);

            var second = await SingleFileCheck.Run("--verbose", filePath);

            Assert.AreEqual(expected, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
            Assert.StartsWith($"Unchanged: {filePath}{Environment.NewLine}", second.Output);
        }
    }

    /// <summary>
    /// Verifies that a write run leaves an ordinary file declared generated unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("CLI-028")]
    public async Task WriteRunLeavesAnOrdinaryFileDeclaredGeneratedUnchanged()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", "[*.cs]\ngenerated_code = true\n");

            var (exitCode, output, error) = await SingleFileCheck.Run(filePath);

            Assert.AreEqual(SingleFileCheck.UnformattedSource, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual($"{Environment.NewLine}Formatted 0 of 0 file(s).{Environment.NewLine}Skipped 1 generated file(s).{Environment.NewLine}",
                            output);
        }
    }

    /// <summary>
    /// Verifies that <c>--dry-run</c> shows the diff of a marked file declared not generated, and that <c>--max-line-length</c>
    /// does not switch the setting off
    /// </summary>
    /// <param name="options">The options</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("CLI-028")]
    [DataRow("--dry-run")]
    [DataRow("--dry-run --max-line-length 100")]
    public async Task DryRunShowsTheDiffOfAMarkedFileDeclaredNotGenerated(string options)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var source = SingleFileCheck.Marker + SingleFileCheck.UnformattedSource;
            var filePath = tempDir.CreateFile("Model.cs", source);

            tempDir.CreateFile(".editorconfig", "[*.cs]\ngenerated_code = false\n");

            var (exitCode, output, error) = await SingleFileCheck.Run([.. Options(options), filePath]);

            Assert.AreEqual(ExitCodes.FormattingNeeded, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("-class C{ int x; }", output);
            Assert.Contains("1 of 1 file(s) would be formatted.", output);
            Assert.AreEqual(source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that every file of one run is decided by the <c>.editorconfig</c> files of its own directory, and that files of one
    /// directory are decided by the section that matches each
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("CLI-028")]
    public async Task EachFileOfARunIsDecidedByItsOwnSettings()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var generated = tempDir.CreateFile(Path.Combine("a", "Model.cs"), SingleFileCheck.UnformattedSource);
            var marked = tempDir.CreateFile(Path.Combine("b", "Model.cs"), SingleFileCheck.Marker + SingleFileCheck.UnformattedSource);
            var other = tempDir.CreateFile(Path.Combine("b", "Other.cs"), SingleFileCheck.Marker + SingleFileCheck.UnformattedSource);
            var ordinary = tempDir.CreateFile(Path.Combine("c", "Model.cs"), SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(Path.Combine("a", ".editorconfig"), "[*.cs]\ngenerated_code = true\n");
            tempDir.CreateFile(Path.Combine("b", ".editorconfig"), "[Model.cs]\ngenerated_code = false\n");

            var (exitCode, output, error) = await SingleFileCheck.Run("--check", "--verbose", generated, marked, other, ordinary);

            Assert.AreEqual(ExitCodes.FormattingNeeded, exitCode);
            Assert.AreEqual(string.Empty, error);
            Assert.AreSequenceEqual(new[]
                                    {
                                        $"Skipped (generated): {generated}",
                                        $"Not formatted: {marked}",
                                        $"Skipped (generated): {other}",
                                        $"Not formatted: {ordinary}",
                                        string.Empty,
                                        "2 of 2 file(s) need formatting.",
                                        "Skipped 2 generated file(s).",
                                        string.Empty
                                    },
                                    output.Split(Environment.NewLine));
        }
    }

    /// <summary>
    /// Splits the options of a data row
    /// </summary>
    /// <param name="options">The options, separated by spaces, or an empty text for none</param>
    /// <returns>The options</returns>
    private static string[] Options(string options)
    {
        return options.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    #endregion // Methods
}