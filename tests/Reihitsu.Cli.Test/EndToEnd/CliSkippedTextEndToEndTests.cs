using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for files with text the parser skips (FMT-UNSUP-027): the CLI reports a file in which the compiler gives only a warning as
/// unsupported, skips one with a syntax error, and formats one in which the text belongs to a directive
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliSkippedTextEndToEndTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the CLI reports the text of the specification example, which starts in line 3, column 1, leaves the file unchanged, and exits with
    /// code 2, when it checks the file and when it formats it
    /// </summary>
    /// <param name="arguments">The arguments in front of the path</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow(new string[0], DisplayName = "Write mode")]
    [DataRow(new[] { "--check" }, DisplayName = "Check mode")]
    public async Task SkippedTextIsReportedAsUnsupported(string[] arguments)
    {
        const string source = "using System;\n#pragma foo\n)\nclass C;\n";

        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("a.cs", source);

            using (var capture = new ConsoleCapture())
            {
                var exitCode = await Program.Main([.. arguments, filePath]);

                Assert.AreEqual(ExitCodes.Error, exitCode);
                Assert.AreSequenceEqual(new[] { $"error: {Path.GetFullPath(filePath)}(3,1): unsupported syntax: text the parser skips. The file was left unchanged." },
                                        capture.StandardError.Split(Environment.NewLine).SkipLast(1).ToArray());
            }

            Assert.AreEqual(source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies the other side: a file in which the compiler reports an error about the text is skipped for the syntax error, unchanged and without an
    /// error line, and one in which the text belongs to a directive is formatted; both exit with code 0
    /// </summary>
    /// <param name="source">The source text</param>
    /// <param name="expected">The text of the file afterwards</param>
    /// <param name="summary">A line of the summary</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("using System;\n)\nclass C;\n", "using System;\n)\nclass C;\n", "Skipped 1 file(s) with syntax errors.", DisplayName = "Syntax error")]
    [DataRow("using System;\n#pragma foo )\nclass C;\n", "using System;\n\n#pragma foo )\nclass C;", "Formatted 1 of 1 file(s).", DisplayName = "Words of a directive")]
    public async Task SyntaxErrorAndWordsOfADirectiveAreNotReportedAsUnsupported(string source, string expected, string summary)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("a.cs", source);

            using (var capture = new ConsoleCapture())
            {
                var exitCode = await Program.Main([filePath]);

                Assert.AreEqual(ExitCodes.Success, exitCode);
                Assert.AreEqual(string.Empty, capture.StandardError);
                Assert.Contains(summary, capture.StandardOutput);
            }

            Assert.AreEqual(expected, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    #endregion // Methods
}