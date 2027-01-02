using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end test for a file with code behind the closing line of a comment that spans several lines (FMT-UNSUP-026): the CLI
/// leaves the file unchanged, reports it with the reason and the line and column of the comment, and exits with code 2
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliCommentClosingLineEndToEndTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the CLI reports the comment of the specification example, which starts in line 5, column 15, and leaves the file
    /// unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-026")]
    public async Task CodeBehindTheClosingLineOfACommentIsReportedAsUnsupported()
    {
        const string source = "class C\n{\n    void M(int a)\n    {\n        M(1); /* a\n                 b */ M(2);\n    }\n}\n";

        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("d.cs", source);

            using (var capture = new ConsoleCapture())
            {
                var exitCode = await Program.Main([filePath]);

                Assert.AreEqual(ExitCodes.Error, exitCode);
                Assert.AreSequenceEqual(new[] { $"error: {Path.GetFullPath(filePath)}(5,15): unsupported syntax: code behind the closing line of a comment that spans several lines. The file was left unchanged." },
                                        capture.StandardError.Split(Environment.NewLine).SkipLast(1).ToArray());
            }

            Assert.AreEqual(source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    #endregion // Methods
}