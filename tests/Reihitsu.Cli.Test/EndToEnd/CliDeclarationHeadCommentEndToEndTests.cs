using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for files with a comment, a directive, or disabled text in a declaration's head (FMT-UNSUP-017) or inside a
/// declaration's type (FMT-UNSUP-024): the CLI leaves each file unchanged, reports it with the reason and the line and column of
/// the first comment, directive, or disabled text, and exits with code 2; a file with comments next to these places is formatted
/// as before
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliDeclarationHeadCommentEndToEndTests
{
    #region Constants

    /// <summary>
    /// The issue's example of the change doc's first visible output change: a property whose name an end-of-line comment keeps
    /// below its type, which starts in line 3, column 16
    /// </summary>
    private const string TypeNameIssueExampleSource = "class C\n{\n    public int // c\n        Q\n    {\n        get;\n        set;\n    } =\n        5;\n}\n";

    /// <summary>
    /// The change doc's example of directives and disabled text between the type and the name of a property and of a local, whose
    /// first <c>#if X</c> starts in line 4, column 1
    /// </summary>
    private const string TypeNameDirectiveSource = "class C\n{\n    public int\n#if X\n        // x\n#endif\n        P { get; set; }\n\n    void M()\n    {\n        int\n#if X\n#endif\n            x = 1;\n    }\n}\n";

    /// <summary>
    /// The change doc's example of a block comment between a property's type and its name on one line, which starts in line 3,
    /// column 16
    /// </summary>
    private const string TypeNameOneLineSource = "class C\n{\n    public int /* c */ P { get; set; }\n}\n";

    /// <summary>
    /// The change doc's example of comments between the type and the name of every other declaration kind, the first of which
    /// starts in line 6, column 16
    /// </summary>
    private const string TypeNameEveryKindSource = "using System;\nusing System.Linq;\n\nclass C\n{\n    public int // c\n        Get()\n    {\n        return 1;\n    }\n\n    int // c\n        this[int i] => i;\n\n    void M(int[] xs, object o)\n    {\n        foreach (var // c\n            z in xs)\n        {\n        }\n\n        try\n        {\n        }\n        catch (Exception // c\n            e)\n        {\n        }\n\n        if (o is int // c\n            i)\n        {\n        }\n\n        N(out int /* c */ w);\n        var q = from int // c\n                    y in xs\n                select y;\n    }\n\n    void N(out int a) => a = 1;\n}\n";

    /// <summary>
    /// The change doc's example of comments and directives behind the keyword of a declaration head, the first of which starts in
    /// line 5, column 30
    /// </summary>
    private const string HeadKeywordSource = "using System;\n\nclass C\n{\n    public static C operator // c\n        -(C a) => a;\n\n    public static implicit /* c */ operator int(C c) => 0;\n\n    public event\n#if X\n#endif\n        Action E;\n}\n\ndelegate // c\n    int D();\n";

    /// <summary>
    /// The change doc's example of comments inside a declaration's type and between <c>this</c> and the <c>[</c> of an indexer, the
    /// first of which starts in line 5, column 21
    /// </summary>
    private const string TypeAndIndexerSource = "using System.Collections.Generic;\n\nclass C\n{\n    public List<int // c\n        > T { get; set; }\n\n    public (int, // c\n        int) U { get; set; }\n\n    int this /* c */\n        [byte a] => a;\n}\n";

    /// <summary>
    /// The change doc's example of the indexer alone, whose comment between <c>this</c> and the <c>[</c> starts in line 5, column 14
    /// </summary>
    private const string IndexerAloneSource = "using System.Collections.Generic;\n\nclass C\n{\n    int this /* c */\n        [byte a] => a;\n}\n";

    /// <summary>
    /// The change doc's example of comments inside a parameter's type, a lambda's return type, and a conversion operator's type, the
    /// first of which starts in line 6, column 21
    /// </summary>
    private const string ParameterLambdaConversionTypeSource = "using System;\nusing System.Collections.Generic;\n\nclass C\n{\n    void M(List<int // c\n        > a)\n    {\n        Func<List<int>> f = List<int // c\n            > () => null;\n    }\n\n    public static implicit operator List<int // c\n        >(C c) => null;\n}\n";

    /// <summary>
    /// The change doc's example of a comment inside an explicit interface specifier's name, which starts in line 5, column 26
    /// </summary>
    private const string ExplicitInterfaceNameSource = "using System.Collections.Generic;\n\nclass C : IComparer<string>\n{\n    int IComparer<string // c\n        >.Compare(string a, string b) => 0;\n}\n";

    /// <summary>
    /// The change doc's example of comments in front of the <c>(</c> of the parameter list of every owner, the first of which starts
    /// in line 5, column 7
    /// </summary>
    private const string ParameterListParenthesisSource = "using System;\n\nclass C\n{\n    C /* c */ (int a)\n    {\n    }\n\n    int Get // c\n        (int a) => a;\n\n    public static implicit operator int /* c */ (C c) => 0;\n\n    void M()\n    {\n        int Local /* c */ (int b) => b;\n        Func<int, int> f = delegate /* c */ (int x) { return x; };\n        Func<int, int> g = int // c\n            (int x) => x;\n    }\n}\n\ndelegate int D /* c */ (int a);\n\nrecord R /* c */ (int A);\n";

    /// <summary>
    /// The change doc's example of a region directive inside a property's type, whose <c>#region</c> starts in line 6, column 1
    /// </summary>
    private const string RegionInsideTypeSource = "using System.Collections.Generic;\n\nclass C\n{\n    public List<\n#region Element\n        int\n#endregion\n        > P { get; set; }\n}\n";

    /// <summary>
    /// The change doc's example of a region directive between a property's type and its name, whose <c>#region</c> starts in line 4,
    /// column 1
    /// </summary>
    private const string RegionBetweenTypeAndNameSource = "class C\n{\n    public int\n#region Name\n#endregion\n        P { get; set; }\n}\n";

    /// <summary>
    /// The change doc's example of the neighbours that stay formatted: comments in front of a declaration, behind its line, inside a
    /// base type and a constraint's type, between a parameter's type and its name, in front of a lambda, inside the type of an
    /// object creation, a <c>typeof</c>, and a cast, and behind the <c>(</c> of a parameter list, in a formatted file
    /// </summary>
    private const string NeighboursSource = "using System;\nusing System.Collections.Generic;\n\nclass C : List<int /* c1 */>\n{\n    // c2\n    public int P { get; set; } // c3\n\n    void M<T>(int /* c4 */ a, Func<int, int> f)\n        where T : IComparable<int /* c5 */>\n    {\n        Use(/* c6 */ (int x) => x);\n\n        var b = new List<int /* c7 */>();\n        var t = typeof(List<int /* c8 */>);\n        var d = (List<int /* c9 */>)null;\n    }\n\n    void N(/* c10 */ int a)\n    {\n    }\n\n    void Use(Func<int, int> f)\n    {\n    }\n}";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text between a declaration's type and its name
    /// </summary>
    private const string TypeNameReason = "a comment or directive between a declaration's type and its name";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text behind the keyword of a declaration head
    /// </summary>
    private const string HeadKeywordReason = "a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text between an indexer's <c>this</c> and its
    /// <c>[</c>
    /// </summary>
    private const string IndexerBracketReason = "a comment or directive between this and the [ of an indexer";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text in front of the <c>(</c> of a parameter list
    /// </summary>
    private const string ParameterListParenthesisReason = "a comment or directive in front of the ( of a parameter list";

    /// <summary>
    /// The reason the formatter gives for a comment, a directive, or disabled text inside a declaration's type
    /// </summary>
    private const string DeclarationTypeReason = "a comment or directive inside a declaration's type";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the visible output examples of the gaps FMT-UNSUP-017 adds: files with a comment, a directive, or disabled text
    /// between a declaration's type and its name, behind the keyword of a declaration head, between an indexer's <c>this</c> and
    /// its <c>[</c>, and in front of the <c>(</c> of a parameter list are each left unchanged, reported with the reason and the
    /// first comment's or directive's line and column, and the run exits with code 2
    /// </summary>
    /// <param name="source">The file's text</param>
    /// <param name="reason">The reported reason</param>
    /// <param name="line">The reported line</param>
    /// <param name="column">The reported column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(TypeNameIssueExampleSource, TypeNameReason, 3, 16, DisplayName = "Issue example")]
    [DataRow(TypeNameDirectiveSource, TypeNameReason, 4, 1, DisplayName = "Directives between the type and the name")]
    [DataRow(TypeNameOneLineSource, TypeNameReason, 3, 16, DisplayName = "Block comment between the type and the name on one line")]
    [DataRow(TypeNameEveryKindSource, TypeNameReason, 6, 16, DisplayName = "Comments between the type and the name of every other declaration kind")]
    [DataRow(HeadKeywordSource, HeadKeywordReason, 5, 30, DisplayName = "Comments and directives behind the keyword of a declaration head")]
    [DataRow(IndexerAloneSource, IndexerBracketReason, 5, 14, DisplayName = "Comment between this and the bracket of an indexer")]
    [DataRow(ParameterListParenthesisSource, ParameterListParenthesisReason, 5, 7, DisplayName = "Comments in front of the parenthesis of every parameter list")]
    [DataRow(RegionBetweenTypeAndNameSource, TypeNameReason, 4, 1, DisplayName = "Region directive between the type and the name")]
    public async Task TriviaInAGapOfADeclarationHeadIsReportedAsUnsupported(string source, string reason, int line, int column)
    {
        await AssertReportedAsUnsupported(source, reason, line, column);
    }

    /// <summary>
    /// Verifies the visible output examples of FMT-UNSUP-024: files with a comment or a directive inside a declaration's type, a
    /// parameter's type, a lambda's return type, a conversion operator's type, and an explicit interface specifier's name are each
    /// left unchanged, reported with the reason and the first comment's or directive's line and column, and the run exits with
    /// code 2; a region directive inside a declaration's type gives this reason, not the one of a region inside a member
    /// </summary>
    /// <param name="source">The file's text</param>
    /// <param name="line">The reported line</param>
    /// <param name="column">The reported column</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(TypeAndIndexerSource, 5, 21, DisplayName = "Comments inside the types of properties beside an indexer")]
    [DataRow(ParameterLambdaConversionTypeSource, 6, 21, DisplayName = "Comments inside a parameter's, a lambda's, and a conversion operator's type")]
    [DataRow(ExplicitInterfaceNameSource, 5, 26, DisplayName = "Comment inside an explicit interface specifier's name")]
    [DataRow(RegionInsideTypeSource, 6, 1, DisplayName = "Region directive inside a property's type")]
    public async Task TriviaInsideADeclarationsTypeIsReportedAsUnsupported(string source, int line, int column)
    {
        await AssertReportedAsUnsupported(source, DeclarationTypeReason, line, column);
    }

    /// <summary>
    /// Verifies the change doc's example of the neighbours: a formatted file with comments next to the declared places, but
    /// outside them, is neither reported nor changed, and <c>--check</c> exits with code 0
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-UNSUP-024")]
    public async Task CommentsNextToTheDeclaredPlacesAreNotReported()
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