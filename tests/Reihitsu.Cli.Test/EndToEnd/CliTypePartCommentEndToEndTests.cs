using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for files with a comment in front of a nullable type's <c>?</c>, a pointer type's <c>*</c>, or a type argument
/// list's <c>&lt;</c> (FMT-UNSUP-017): the CLI leaves each file unchanged, reports it with the reason and the line and column of the
/// first comment, and exits with code 2; a file with comments next to these gaps is formatted
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliTypePartCommentEndToEndTests
{
    #region Constants

    /// <summary>
    /// The specification's example, whose first comment starts in line 8, column 22
    /// </summary>
    private const string NullableTypeSource = "using System;\nusing System.Collections.Generic;\n\nclass C\n{\n    unsafe void M(object o)\n    {\n        var a = (int /* c1 */ ?)o;\n        var b = sizeof(int /* c2 */ *);\n        var c = new List /* c3 */ <int>();\n        var d = Array.Empty // c4\n            <int>();\n        var e = typeof(Dictionary /* c5 */ <,>);\n        var f = new List\n#if DEBUG\n            <int>();\n#else\n            <long>();\n#endif\n    }\n}\n";

    /// <summary>
    /// A comment in front of the <c>*</c> of a pointer type, which starts in line 5, column 28
    /// </summary>
    private const string PointerTypeSource = "class C\n{\n    unsafe void M()\n    {\n        var b = sizeof(int /* c2 */ *);\n    }\n}\n";

    /// <summary>
    /// A comment in front of the <c>&lt;</c> of a type argument list, which starts in line 7, column 29
    /// </summary>
    private const string TypeArgumentListSource = "using System;\n\nclass C\n{\n    void M()\n    {\n        var d = Array.Empty // c4\n            <int>();\n    }\n}\n";

    /// <summary>
    /// The specification's example of the other side, formatted
    /// </summary>
    private const string NeighboursSource = "using System.Collections.Generic;\n\nclass C\n{\n    void M(bool b)\n    {\n        var a = new List</* c1 */ int>();\n        var c = typeof(int? /* c2 */);\n        var d = b /* c3 */ ? 1 : 2;\n    }\n}";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a file with a comment in front of a part of a type is left unchanged, is reported with the reason and the line and
    /// column of the first comment, and makes the CLI exit with code 2
    /// </summary>
    /// <param name="source">The file's content</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported one-based line</param>
    /// <param name="column">The reported one-based column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(NullableTypeSource, "a comment or directive in front of the ? of a nullable type", 8, 22, DisplayName = "Nullable type")]
    [DataRow(PointerTypeSource, "a comment or directive in front of the * of a pointer type", 5, 28, DisplayName = "Pointer type")]
    [DataRow(TypeArgumentListSource, "a comment or directive in front of the < of a type argument list", 7, 29, DisplayName = "Type argument list")]
    public async Task CommentInFrontOfAPartOfATypeIsReportedAsUnsupported(string source, string reason, int line, int column)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("g.cs", source);

            var (exitCode, _, error) = await Run([filePath]);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreSequenceEqual(new[] { $"error: {Path.GetFullPath(filePath)}({line},{column}): unsupported syntax: {reason}. The file was left unchanged." },
                                    Lines(error));
            Assert.AreEqual(source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that a formatted file with comments next to these gaps is neither reported nor changed by <c>--check</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task CommentsNextToThePartsOfATypeAreNotReported()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("n.cs", NeighboursSource);

            var (exitCode, _, error) = await Run(["--check", filePath]);

            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.IsEmpty(Lines(error));
            Assert.AreEqual(NeighboursSource, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Runs the CLI with the given arguments and captures its console output
    /// </summary>
    /// <param name="arguments">The command-line arguments</param>
    /// <returns>The exit code, the standard output, and the standard error</returns>
    private static async Task<(int ExitCode, string Output, string Error)> Run(string[] arguments)
    {
        using (var capture = new ConsoleCapture())
        {
            var exitCode = await Program.Main(arguments);

            return (exitCode, capture.StandardOutput, capture.StandardError);
        }
    }

    /// <summary>
    /// Splits console text into its lines, without the empty entry behind the last line break
    /// </summary>
    /// <param name="text">The console text</param>
    /// <returns>The lines</returns>
    private static string[] Lines(string text)
    {
        return text.Split(Environment.NewLine).SkipLast(1).ToArray();
    }

    #endregion // Methods
}