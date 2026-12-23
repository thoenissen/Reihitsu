using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for files with a comment, a directive, or disabled text behind the keyword of a type declaration or a
/// namespace, a directive behind the <c>using</c> of a using declaration, or a comment in front of the designation of a recursive
/// or list pattern (FMT-UNSUP-017): the CLI leaves each file unchanged, reports it with the reason and the line and column of the
/// first comment, directive, or disabled text, and exits with code 2; a file with comments next to these places is formatted as
/// before
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliDeclarationKeywordAndDesignationCommentEndToEndTests
{
    #region Constants

    /// <summary>
    /// The change doc's example of a block comment behind a class's keyword, which starts in line 3, column 11
    /// </summary>
    private const string TypeKeywordSource = "namespace N\n{\n    class /* c */\n        C\n    {\n    }\n}\n";

    /// <summary>
    /// The change doc's example of an end-of-line comment behind the <c>namespace</c> keyword, which starts in line 1, column 11
    /// </summary>
    private const string NamespaceKeywordSource = "namespace // c\n    N\n{\n    class C;\n}\n";

    /// <summary>
    /// The change doc's example of an end-of-line comment in front of a property pattern's designation, which starts in line 5,
    /// column 22
    /// </summary>
    private const string PatternDesignationSource = "class C\n{\n    void M(object o)\n    {\n        if (o is { } // c\n            r)\n        {\n        }\n    }\n}\n";

    /// <summary>
    /// The change doc's example of a conditional group behind the <c>using</c> of a using declaration, whose <c>#if X</c> starts in
    /// line 6, column 1
    /// </summary>
    private const string UsingDeclarationSource = "class C\n{\n    void M()\n    {\n        using\n#if X\n#endif\n            var w = new System.IO.MemoryStream();\n    }\n}\n";

    /// <summary>
    /// The change doc's example of a region directive behind a class's keyword, whose <c>#endregion</c> starts in line 5, column 1
    /// </summary>
    private const string RegionBehindTypeKeywordSource = "namespace N\n{\n#region R\n    class\n#endregion\n        C\n    {\n        int _f;\n    }\n}\n";

    /// <summary>
    /// The specification's example of the other side: comments in front of a namespace and a type declaration, behind a type's
    /// name, inside a property pattern, behind a designation, and behind the <c>using</c> of a using statement, and a conditional
    /// group there, in a formatted file
    /// </summary>
    private const string NeighboursSource = "// c1\nnamespace N\n{\n    // c2\n    class C<T> // c3\n    {\n        void M(object o)\n        {\n            if (o is { /* c4 */ } r) // c5\n            {\n            }\n\n            using /* c6 */ (var w = new System.IO.MemoryStream())\n            {\n            }\n\n            using\n#if X\n#endif\n                (var v = new System.IO.MemoryStream())\n            {\n            }\n        }\n    }\n}";

    /// <summary>
    /// An end-of-line comment behind the <c>ref</c> of a using alias's <c>ref</c> type, which starts in
    /// line 1, column 15
    /// </summary>
    private const string RefTypeUsingAliasSource = "using R = ref // c\n    int;\n\nclass C;\n";

    /// <summary>
    /// A conditional group with disabled text behind the <c>ref</c> of a <c>ref</c> type in a
    /// <c>typeof</c> expression, whose <c>#if X</c> starts in line 6, column 1
    /// </summary>
    private const string RefTypeTypeofSource = "class C\n{\n    object M()\n    {\n        return typeof(ref\n#if X\n        bogus\n#endif\n            int);\n    }\n}\n";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text inside a <c>ref</c> type that is no
    /// declaration's type
    /// </summary>
    private const string RefTypeReason = "a comment or directive inside a declaration's type";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text behind the keyword of a type declaration
    /// </summary>
    private const string TypeKeywordReason = "a comment or directive between a type declaration's keyword and its name";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text behind the keyword of a namespace
    /// </summary>
    private const string NamespaceKeywordReason = "a comment or directive between namespace and its name";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text in front of the designation of a pattern
    /// </summary>
    private const string PatternDesignationReason = "a comment or directive in front of the designation of a pattern";

    /// <summary>
    /// The reason the formatter gives for a directive or disabled text behind the <c>using</c> of a using declaration
    /// </summary>
    private const string UsingDeclarationReason = "a comment or directive between using and its declaration's type";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the change doc's visible output examples of the new gaps: each file is left unchanged, reported with the reason and
    /// the first comment's or directive's line and column, and the run exits with code 2; a region directive behind a type's
    /// keyword gives the gap's reason, not the one of a region inside a member
    /// </summary>
    /// <param name="source">The file's text</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported line</param>
    /// <param name="column">The reported column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(TypeKeywordSource, TypeKeywordReason, 3, 11, DisplayName = "Block comment behind a class's keyword")]
    [DataRow(NamespaceKeywordSource, NamespaceKeywordReason, 1, 11, DisplayName = "Comment behind the namespace keyword")]
    [DataRow(PatternDesignationSource, PatternDesignationReason, 5, 22, DisplayName = "Comment in front of a property pattern's designation")]
    [DataRow(UsingDeclarationSource, UsingDeclarationReason, 6, 1, DisplayName = "Conditional group behind the using of a using declaration")]
    [DataRow(RegionBehindTypeKeywordSource, TypeKeywordReason, 5, 1, DisplayName = "Region directive behind a class's keyword")]
    public async Task TriviaInANewGapIsReportedAsUnsupported(string source, string reason, int line, int column)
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

    /// <summary>
    /// Verifies the specification's example of the other side: a formatted file with comments next to the new gaps, but outside
    /// them, is neither reported nor changed, and <c>--check</c> exits with code 0
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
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
    /// Verifies that a file with a comment or a conditional group inside a <c>ref</c> type that is no declaration's type is left
    /// unchanged, reported with the reason and the first comment's or directive's line and column, and the run exits with code 2
    /// </summary>
    /// <param name="source">The file's text</param>
    /// <param name="line">The reported line</param>
    /// <param name="column">The reported column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(RefTypeUsingAliasSource, 1, 15, DisplayName = "Comment behind the ref of a using alias's type")]
    [DataRow(RefTypeTypeofSource, 6, 1, DisplayName = "Conditional group behind the ref of a typeof expression's type")]
    public async Task TriviaInsideARefTypeOutsideADeclarationIsReportedAsUnsupported(string source, int line, int column)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("r.cs", source);

            var (exitCode, _, error) = await Run([filePath]);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreSequenceEqual(new[] { $"error: {Path.GetFullPath(filePath)}({line},{column}): unsupported syntax: {RefTypeReason}. The file was left unchanged." },
                                    Lines(error));
            Assert.AreEqual(source, await File.ReadAllTextAsync(filePath, TestContext.CancellationToken));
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

    #endregion // Methods
}