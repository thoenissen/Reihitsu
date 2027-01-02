using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for files with a comment, a directive, or disabled text in a gap that FMT-BREAK-009 or FMT-BREAK-070 to
/// FMT-BREAK-072 joins (FMT-UNSUP-017): the CLI leaves each file unchanged, reports it with the reason and the line and column of
/// the first comment, directive, or disabled text, and exits with code 2; a file with comments next to these gaps is formatted
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliTokenAloneGapEndToEndTests
{
    #region Constants

    /// <summary>
    /// The change doc's example: comment between the keywords of a yield statement, which starts in line 7, column 15
    /// </summary>
    private const string YieldSource = "using System.Collections.Generic;\n\nclass C\n{\n    IEnumerable<int> M()\n    {\n        yield // c\n            return 1;\n        yield /* c */ break;\n    }\n}\n";

    /// <summary>
    /// The change doc's example: comment next to the .. of a range, which starts in line 5, column 19
    /// </summary>
    private const string RangeSource = "class C\n{\n    void M(int[] xs)\n    {\n        var r = 1 /* c */ ..2;\n        var s = 1.. // c\n            2;\n        int[] t = [.. /* c */ xs];\n    }\n}\n";

    /// <summary>
    /// The change doc's example: comment in front of the semicolon of a using directive, which starts in line 1, column 14
    /// </summary>
    private const string DeclarationSemicolonSource = "using System // c\n    ;\n\nabstract class C\n{\n    public abstract void M() // c\n        ;\n\n    public abstract void O() /* c */;\n\n    public int P => 1 /* c */;\n\n    public int Q\n    {\n        get => 1 /* c */;\n    }\n}\n\ndelegate void D() // c\n    ;\n";

    /// <summary>
    /// The change doc's example: comment in front of the semicolon of an accessor without a body, which starts in line 3, column 17
    /// </summary>
    private const string AccessorSemicolonSource = "class C\n{\n    int P { get /* c */; set; }\n\n    int Q { get; } = 5 /* c */;\n}\n";

    /// <summary>
    /// The change doc's example: comment in front of the name of an extern alias, which starts in line 1, column 14
    /// </summary>
    private const string ExternAliasNameSource = "extern alias /* c */ Foo;\n\nclass C;\n";

    /// <summary>
    /// The change doc's example: comment in front of the name of a using directive, which starts in line 1, column 7
    /// </summary>
    private const string UsingNameSource = "using // c\nSystem.Text;\n\nclass C;\n";

    /// <summary>
    /// The change doc's example: comment in front of the name of a using static directive, which starts in line 1, column 14
    /// </summary>
    private const string UsingStaticNameSource = "using static /* c */ System.Math;\n\nclass C;\n";

    /// <summary>
    /// The change doc's example: comment in front of the label of a goto statement, which starts in line 5, column 14
    /// </summary>
    private const string GotoLabelSource = "class C\n{\n    void N()\n    {\n        goto /* c */ L;\n    L:\n        return;\n    }\n}\n";

    /// <summary>
    /// The change doc's example: comment in front of the value of a goto case statement, which starts in line 8, column 27
    /// </summary>
    private const string GotoCaseValueSource = "class C\n{\n    void N(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                goto case /* c */ 2;\n            case 2:\n                break;\n        }\n    }\n}\n";

    /// <summary>
    /// The change doc's example: comment in front of the name of a using unsafe alias, which starts in line 1, column 14
    /// </summary>
    private const string UnsafeAliasNameSource = "using unsafe /* c */ P = int*;\n\nclass C;\n";

    /// <summary>
    /// The change doc's example: comment behind the .. of a spread element, which starts in line 5, column 20
    /// </summary>
    private const string SpreadSource = "class C\n{\n    int[] M(int[] xs)\n    {\n        return [.. /* c */ xs];\n    }\n}\n";

    /// <summary>
    /// The change doc's example: comment in front of the semicolon of a local function without a body, which starts in line 5, column 32
    /// </summary>
    private const string LocalFunctionSemicolonSource = "class C\n{\n    void M()\n    {\n        static extern void X() /* c */;\n    }\n}\n";

    /// <summary>
    /// The specification's example of the other side, formatted: comments in front of a spread's <c>..</c> behind the list's
    /// comma, inside a range's operand, behind a range, behind a <c>goto</c> statement, and behind a declaration's <c>;</c>
    /// </summary>
    private const string NeighboursSource = "using System;\n\nclass C\n{\n    void M(int[] xs, int a, int b, int c)\n    {\n        int[] g = [1, /* c1 */ .. xs];\n        Range r = (a /* c2 */ + b)..c;\n        Range s = a..b; // c3\n\n        goto L; // c4\n        L:\n        return;\n    }\n\n    public abstract void N(); // c5\n}";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the keywords of a <c>yield</c> or a <c>goto</c> statement
    /// </summary>
    private const string StatementHeadReason = "a comment or directive between the keywords of yield return, yield break, goto case, or goto default";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of a <c>goto</c>'s label or value
    /// </summary>
    private const string GotoTargetReason = "a comment or directive in front of the label or the value of a goto statement";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the keywords of a directive's head
    /// </summary>
    private const string DirectiveHeadReason = "a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of a directive's name
    /// </summary>
    private const string DirectiveNameReason = "a comment or directive in front of the name of an extern alias or a using directive";

    /// <summary>
    /// The reason the formatter gives for a comment or directive next to a range's <c>..</c>
    /// </summary>
    private const string RangeReason = "a comment or directive next to the .. of a range";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>..</c> of a spread element or a slice pattern
    /// </summary>
    private const string SpreadOrSliceReason = "a comment or directive behind the .. of a spread element or a slice pattern";

    /// <summary>
    /// The reason the formatter gives for a comment in front of the <c>;</c> of a declaration or a directive
    /// </summary>
    private const string DeclarationSemicolonReason = "a comment in front of the ; of a declaration or a directive";

    /// <summary>
    /// The reason the formatter gives for a comment in front of the <c>;</c> of a statement
    /// </summary>
    private const string StatementSemicolonReason = "a comment in front of the ; of a statement";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a file with a comment in a newly refused gap of an extern alias, a using directive, or an accessor is
    /// left unchanged, is reported with the reason and the line and column of the first comment, and makes the CLI exit with
    /// code 2
    /// </summary>
    /// <param name="source">The file's content</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported one-based line</param>
    /// <param name="column">The reported one-based column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DeclarationSemicolonSource, DeclarationSemicolonReason, 1, 14, DisplayName = "Comment in front of the semicolon of a using directive")]
    [DataRow(AccessorSemicolonSource, DeclarationSemicolonReason, 3, 17, DisplayName = "Comment in front of the semicolon of an accessor without a body")]
    [DataRow(ExternAliasNameSource, DirectiveNameReason, 1, 14, DisplayName = "Comment in front of the name of an extern alias")]
    [DataRow(UsingNameSource, DirectiveNameReason, 1, 7, DisplayName = "Comment in front of the name of a using directive")]
    [DataRow(UsingStaticNameSource, DirectiveNameReason, 1, 14, DisplayName = "Comment in front of the name of a using static directive")]
    [DataRow(UnsafeAliasNameSource, DirectiveHeadReason, 1, 14, DisplayName = "Comment in front of the name of a using unsafe alias")]
    public async Task CommentInANewGapOfADirectiveOrDeclarationIsReportedAsUnsupported(string source, string reason, int line, int column)
    {
        await AssertCommentIsReportedAsUnsupported(source, reason, line, column);
    }

    /// <summary>
    /// Verifies that a file with a comment in a newly refused gap of a statement, a range, or a spread element is left
    /// unchanged, is reported with the reason and the line and column of the first comment, and makes the CLI exit with code 2
    /// </summary>
    /// <param name="source">The file's content</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported one-based line</param>
    /// <param name="column">The reported one-based column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(YieldSource, StatementHeadReason, 7, 15, DisplayName = "Comment between the keywords of a yield statement")]
    [DataRow(RangeSource, RangeReason, 5, 19, DisplayName = "Comment next to the .. of a range")]
    [DataRow(GotoLabelSource, GotoTargetReason, 5, 14, DisplayName = "Comment in front of the label of a goto statement")]
    [DataRow(GotoCaseValueSource, GotoTargetReason, 8, 27, DisplayName = "Comment in front of the value of a goto case statement")]
    [DataRow(SpreadSource, SpreadOrSliceReason, 5, 20, DisplayName = "Comment behind the .. of a spread element")]
    [DataRow(LocalFunctionSemicolonSource, StatementSemicolonReason, 5, 32, DisplayName = "Comment in front of the semicolon of a local function without a body")]
    public async Task CommentInANewGapOfAStatementOrExpressionIsReportedAsUnsupported(string source, string reason, int line, int column)
    {
        await AssertCommentIsReportedAsUnsupported(source, reason, line, column);
    }

    /// <summary>
    /// Verifies that a formatted file with comments next to the new gaps is neither reported nor changed by <c>--check</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task CommentsNextToTheNewGapsAreNotReported()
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

    /// <summary>
    /// Asserts that a file with a comment in a refused gap is left unchanged, is reported with the reason and the line and
    /// column of the first comment, and makes the CLI exit with code 2
    /// </summary>
    /// <param name="source">The file's content</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported one-based line</param>
    /// <param name="column">The reported one-based column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertCommentIsReportedAsUnsupported(string source, string reason, int line, int column)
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

    #endregion // Methods
}