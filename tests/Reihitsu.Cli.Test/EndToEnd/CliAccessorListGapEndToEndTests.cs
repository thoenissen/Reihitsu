using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for files with a comment, a directive, or disabled text in front of the opening brace of an accessor list that
/// the line-break phase joins onto its declaration's line (FMT-UNSUP-025): the CLI leaves each file unchanged, reports it with the
/// reason and the line and column of the first comment, directive, or disabled text, and exits with code 2; a file with comments
/// next to that place, or in front of lists the requirement does not refuse, is formatted as before
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliAccessorListGapEndToEndTests
{
    #region Constants

    /// <summary>
    /// The change doc's first example, the issue's: comments in front of the lists of auto accessors of properties and an indexer,
    /// the first of which starts in line 3, column 11
    /// </summary>
    private const string IssueExampleSource = "abstract class C\n{\n    int Q /* q */ { get; set; }\n\n    int R // r\n    { get; set; }\n\n    int S /* s */\n    {\n        get;\n        set;\n    }\n\n    int T /* t */ { get;\n        set; }\n\n    int V /* v */ { get; set; } = 5;\n\n    public abstract int this[int a] /* i */ { get; }\n}\n";

    /// <summary>
    /// The change doc's example of the members of an interface, whose first comment starts in line 3, column 11
    /// </summary>
    private const string InterfaceSource = "interface I\n{\n    int P /* p */ { get; }\n\n    int this[int a] // a\n    {\n        get;\n    }\n}\n";

    /// <summary>
    /// The change doc's example of a conditional group in front of the opening brace, whose <c>#if X</c> starts in line 4, column 1
    /// </summary>
    private const string DirectiveSource = "class C\n{\n    int P\n#if X\n        // x\n#endif\n    {\n        get;\n        set;\n    }\n}\n";

    /// <summary>
    /// The change doc's example of a region directive in front of the opening brace of a list of auto accessors, whose
    /// <c>#region</c> starts in line 4, column 5
    /// </summary>
    private const string RegionAutoListSource = "class C\n{\n    int P\n    #region r\n    #endregion\n    { get; set; }\n}\n";

    /// <summary>
    /// The change doc's example of a region directive in front of the opening brace of a list with an accessor body, whose
    /// <c>#region</c> starts in line 6, column 5
    /// </summary>
    private const string RegionBodiedListSource = "class C\n{\n    private int _r;\n\n    int G\n    #region r\n    #endregion\n    { get { return _r; } }\n}\n";

    /// <summary>
    /// The change doc's example of the neighbours that stay formatted
    /// </summary>
    private const string NeighboursSource = "using System;\n\nclass C\n{\n    private int _r;\n\n    private Action _h;\n\n    // p\n    int P\n    {\n        get; set;\n    }\n\n    int Q\n    { // q\n        get; set;\n    }\n\n    int R { get; set; } // r\n\n    int X /* x */\n    {\n        get; // g\n        set;\n    }\n\n    int B /* b */ { get { return _r; } set { _r = value; } }\n\n    int G /* g */ { get { return _r; } }\n\n    int W /* w */ { [Obsolete] get; set; }\n\n    event Action E /* e */ { add { _h += value; } remove { _h -= value; } }\n}";

    /// <summary>
    /// The change doc's output of the neighbours
    /// </summary>
    private const string NeighboursFormatted = "using System;\n\nclass C\n{\n    private int _r;\n    private Action _h;\n\n    // p\n    int P { get; set; }\n\n    int Q\n    { // q\n        get;\n        set;\n    }\n\n    int R { get; set; } // r\n\n    int X /* x */\n    {\n        get; // g\n        set;\n    }\n\n    int B /* b */\n    {\n        get => _r;\n        set => _r = value;\n    }\n\n    int G /* g */\n    {\n        get => _r;\n    }\n\n    int W /* w */ { [Obsolete] get; set; }\n\n    event Action E /* e */\n    {\n        add\n        {\n            _h += value;\n        }\n        remove\n        {\n            _h -= value;\n        }\n    }\n}";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text in front of the opening brace of an accessor list
    /// </summary>
    private const string AccessorListGapReason = "a comment or directive in front of the { of an accessor list";

    /// <summary>
    /// The reason the formatter gives for a region directive inside a member
    /// </summary>
    private const string RegionInsideMemberReason = "a region directive inside a member";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the visible output examples of FMT-UNSUP-025: files with a comment, a directive, or a region directive in front of
    /// the opening brace of a list of auto accessors are each left unchanged, reported with the reason and the first comment's or
    /// directive's line and column, and the run exits with code 2
    /// </summary>
    /// <param name="source">The file's text</param>
    /// <param name="line">The reported line</param>
    /// <param name="column">The reported column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow(IssueExampleSource, 3, 11, DisplayName = "Issue example")]
    [DataRow(InterfaceSource, 3, 11, DisplayName = "Members of an interface")]
    [DataRow(DirectiveSource, 4, 1, DisplayName = "Conditional group")]
    [DataRow(RegionAutoListSource, 4, 5, DisplayName = "Region directive in front of a list of auto accessors")]
    public async Task TriviaInFrontOfTheOpeningBraceOfAnAccessorListIsReportedAsUnsupported(string source, int line, int column)
    {
        await AssertReportedAsUnsupported(source, AccessorListGapReason, line, column);
    }

    /// <summary>
    /// Verifies the change doc's other side of the region directive: in front of a list with an accessor body, the file is reported
    /// with the reason of a region directive inside a member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [Requirement("FMT-UNSUP-023")]
    public async Task RegionDirectiveInFrontOfABodiedListKeepsTheReasonOfARegionInsideAMember()
    {
        await AssertReportedAsUnsupported(RegionBodiedListSource, RegionInsideMemberReason, 6, 5);
    }

    /// <summary>
    /// Verifies the change doc's example of the neighbours: the file is formatted to the shown output, nothing is reported, and a
    /// <c>--check</c> run on the output exits with code 0
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public async Task NeighboursAreFormatted()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("n.cs", NeighboursSource);

            var (exitCode, _, error) = await Run([filePath]);

            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.IsEmpty(Lines(error));
            Assert.AreEqual(NeighboursFormatted, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));

            var (checkExitCode, _, checkError) = await Run(["--check", filePath]);

            Assert.AreEqual(ExitCodes.Success, checkExitCode);
            Assert.IsEmpty(Lines(checkError));
        }
    }

    /// <summary>
    /// Runs the CLI with the given arguments and captures its exit code and both output streams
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
    /// Splits captured output into its lines, without the empty line behind the last line break
    /// </summary>
    /// <param name="text">The captured output</param>
    /// <returns>The lines</returns>
    private static string[] Lines(string text)
    {
        return text.Split(Environment.NewLine).SkipLast(1).ToArray();
    }

    /// <summary>
    /// Runs the CLI in write mode on a file with the given text and asserts that it exits with code 2, reports exactly one error
    /// line with the file's path, the line, the column, and the reason, and leaves the file unchanged
    /// </summary>
    /// <param name="source">The file's text</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported line</param>
    /// <param name="column">The reported column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous assertion</returns>
    private async Task AssertReportedAsUnsupported(string source, string reason, int line, int column)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("d.cs", source);

            var (exitCode, _, error) = await Run([filePath]);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreSequenceEqual(new[] { $"error: {Path.GetFullPath(filePath)}({line},{column}): unsupported syntax: {reason}. The file was left unchanged." },
                                    Lines(error));
            Assert.AreEqual(source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
        }
    }

    #endregion // Methods
}