using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Base class for the tests of the bracketed parameter list of an indexer, which the rules about the line breaks of a parameter
/// list check where the indexer has no expression body. The fixtures are shared by the rules: they mark the diagnostics of every
/// rule, and each test verifies the marks of the rule under test and that the rule reports nothing at the marks of the others
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
/// <typeparam name="TCodeFix">Type of the code fix</typeparam>
public abstract class IndexerParameterListTestsBase<TAnalyzer, TCodeFix> : BatchCodeFixTestsBase<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    #region Constants

    /// <summary>
    /// Fixture with lists the formatter keeps on several lines or lays out around a comment, and lists whose fix is withheld
    /// </summary>
    private const string ListsWithoutAFix = """
                                            interface I
                                            {
                                                int this[int a
                                                         {|RH5107:,|} int b, // second
                                                         int c] { get; set; }

                                                int this[long a, // first
                                                         long b
                                                    {|RH5106:]|} { get; set; }

                                                int this
                                                    {|RH5105:[|}short a, /* second */ short b] { get; set; }

                                                int this[
                                                    {|RH5108:byte|} a, /* second */ byte b] { get; set; }

                                                int this{|RH5109:[|}uint a, uint b, // second
                                                         uint c] { get; set; }

                                                int this
                                                    {|RH5105:[|}int a = 1 +
                                                             2] { get; set; }
                                            }
                                            """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Matches the mark of a token and the rules that report it
    /// </summary>
    private static readonly Regex _mark = new(@"\{\|(?<rules>[RH0-9,]+):(?<token>[^|]+)\|\}", RegexOptions.None, Regex.InfiniteMatchTimeout);

    #endregion // Fields

    #region Properties

    /// <summary>
    /// ID of the rule under test
    /// </summary>
    private static string RuleId => new TAnalyzer().SupportedDiagnostics[0].Id;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Indents the lines behind the first one, apart from blank lines
    /// </summary>
    /// <param name="text">Text whose first line stands in the given column</param>
    /// <param name="column">Column to indent by</param>
    /// <returns>The indented text</returns>
    protected static string IndentFurtherLines(string text, int column)
    {
        var lines = text.Split('\n');

        return string.Join("\n", lines.Select((line, index) => index == 0 || line.Length == 0 ? line : new string(' ', column) + line));
    }

    /// <summary>
    /// Writes an indexer of an interface whose parameter list the rule under test reports, with its diagnostic marked. The
    /// first parameter stands on one line, and the fix puts the opening bracket on the line of the <c>this</c>
    /// </summary>
    /// <param name="type">Type of the first parameter, whose name is <c>a</c></param>
    /// <param name="furtherParameters">The parameters behind the first one, which hold a line break</param>
    /// <returns>The indexer, indented by four columns, with <c>\n</c> as line break</returns>
    protected abstract string WriteReportedIndexer(string type, string furtherParameters);

    /// <summary>
    /// Removes the marks of every rule but the one under test. A mark names one rule or, for a token several rules report,
    /// every one of them, such as <c>{|RH5105,RH5109:[|}</c>
    /// </summary>
    /// <param name="source">Source with the marks of every rule</param>
    /// <returns>The source with the marks of the rule under test</returns>
    private static string KeepOwnMarks(string source)
    {
        return _mark.Replace(source,
                             match => match.Groups["rules"].Value.Split(',').Contains(RuleId)
                                          ? $"{{|{RuleId}:{match.Groups["token"].Value}|}}"
                                          : match.Groups["token"].Value);
    }

    /// <summary>
    /// Wraps an indexer in an interface
    /// </summary>
    /// <param name="indexers">The indexers</param>
    /// <returns>The source</returns>
    private static string WriteInterface(params string[] indexers)
    {
        return $"interface I\n{{\n{string.Join("\n\n", indexers)}\n}}";
    }

    /// <summary>
    /// Verifies that no fix is offered for the marked diagnostics of a list, and that a list without one for the rule is not
    /// reported, under LF and CRLF line endings and with and without the conditional code
    /// </summary>
    /// <param name="list">The parameter list and the gap in front of it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyListWithholdsTheFix(string list)
    {
        var source = KeepOwnMarks(WriteInterface($"    int this{list} {{ get; set; }}"));

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

            if (source.Contains("{|"))
            {
                await VerifyNoCodeFixIsOffered(sourceWithEndOfLine, DocumentationMode.Parse);
                await VerifyNoCodeFixIsOffered(sourceWithEndOfLine, DocumentationMode.Parse, "DEBUG");
            }
            else
            {
                await Verify(sourceWithEndOfLine);
                await VerifyWithPreprocessorSymbols(sourceWithEndOfLine, "DEBUG");
            }
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the spec examples of which lists are checked: each rule reports its own mistake in the list of an indexer with
    /// accessors, and neither the same lists of an indexer with an expression body nor a list with one parameter per line, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-JOIN-004")]
    public async Task ListIsReportedUnlessTheIndexerHasAnExpressionBody(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[int a
                                             {|RH5107:,|} int b] { get; set; }

                                    int this[long a, long b
                                        {|RH5106:]|} { get; set; }

                                    int this
                                        {|RH5105:[|}short a, short b] { get; set; }

                                    int this[
                                        {|RH5108:byte|} a, byte b] { get; set; }

                                    int this{|RH5109:[|}uint a, uint b,
                                             uint c] { get; set; }
                                }

                                interface J
                                {
                                    int this[int a,
                                             int b] { get; set; }
                                }

                                class C
                                {
                                    int this[int a
                                             , int b] => a;

                                    int this[long a, long b
                                        ] => 0;

                                    int this
                                        [short a, short b] => 0;

                                    int this[
                                        byte a, byte b] => 0;

                                    int this[uint a, uint b,
                                             uint c] => 0;
                                }
                                """;

        await Verify(ConvertEndOfLine(KeepOwnMarks(testData), endOfLine));
    }

    /// <summary>
    /// Verifies that an accessor with an expression body or a block body is no expression body of the indexer, so the list is
    /// reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="accessors">Accessors of every indexer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{ get => 0; }", DisplayName = "Expression body")]
    [DataRow("{ get { return 0; } }", DisplayName = "Block body")]
    [DataRow("\n    {\n        get => 0;\n        set\n        {\n        }\n    }", DisplayName = "Several lines")]
    [Requirement("SHARED-JOIN-004")]
    public async Task ListIsReportedForEveryFormOfAccessor(string accessors)
    {
        const string indexers = """
                                class C
                                {
                                    int this[int a
                                             {|RH5107:,|} int b] @ACC@

                                    int this[long a, long b
                                        {|RH5106:]|} @ACC@

                                    int this
                                        {|RH5105:[|}short a, short b] @ACC@

                                    int this[
                                        {|RH5108:byte|} a, byte b] @ACC@

                                    int this{|RH5109:[|}uint a, uint b,
                                             uint c] @ACC@
                                }
                                """;

        var testData = KeepOwnMarks(indexers.Replace("\r\n", "\n").Replace("@ACC@", accessors));

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testData, endOfLine));
        }
    }

    /// <summary>
    /// Verifies a list with one parameter, also one that spans lines, and a list without parameters, which parses but does not
    /// compile: only the brackets and the first parameter can be reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-JOIN-004")]
    public async Task ListWithFewerThanTwoParametersIsReportedForItsBrackets(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this
                                        {|RH5105:[|}int a] { get; set; }

                                    int this[
                                        {|RH5108:long|} a] { get; set; }

                                    int this[short a
                                        {|RH5106:]|} { get; set; }

                                    int this[byte a = byte
                                                 .MaxValue] { get; set; }
                                }

                                class C
                                {
                                    int this
                                        {|RH5105:[|}
                                        {|RH5106:]|} { get => 0; }
                                }
                                """;

        await Verify(ConvertEndOfLine(KeepOwnMarks(testData), endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the diagnostics and the fix, applied one by one and by one Fix All, on lists that hold the mistake of every rule, in
    /// every kind of type, for an explicit interface implementation, an abstract, a nested, a partial, and an extension indexer. The
    /// implementing part of the partial indexer has an expression body and is not reported. Only the fix of the opening bracket moves
    /// that bracket. Under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task ListWithEveryMistakeIsLaidOutInEveryKindOfContainer(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get; set; }
                                }

                                class C : I
                                {
                                    int I.this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get => 0; set { } }

                                    public int this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get => 0; }
                                }

                                struct S
                                {
                                    public int this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get => 0; }
                                }

                                record R
                                {
                                    public int this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get => 0; }

                                    class N
                                    {
                                        public int this
                                            {|RH5105,RH5109:[|}
                                            {|RH5108:int|} a
                                            {|RH5107:,|} int b, int c
                                            {|RH5106:]|} { get => 0; }
                                    }
                                }

                                abstract class A
                                {
                                    public abstract int this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get; set; }
                                }

                                partial class P
                                {
                                    public partial int this
                                        {|RH5105,RH5109:[|}
                                        {|RH5108:int|} a
                                        {|RH5107:,|} int b, int c
                                        {|RH5106:]|} { get; }

                                    public partial int this
                                        [int a
                                        , int b, int c
                                        ] => 0;
                                }

                                static class E
                                {
                                    extension(string text)
                                    {
                                        public int this
                                            {|RH5105,RH5109:[|}
                                            {|RH5108:int|} a
                                            {|RH5107:,|} int b, int c
                                            {|RH5106:]|} { get => 0; }
                                    }
                                }
                                """;

        const string mistakes = "\n@{|RH5105,RH5109:[|}\n@{|RH5108:int|} a\n@{|RH5107:,|} int b, int c\n@{|RH5106:]|}";

        var fixedList = RuleId == "RH5105" ? "[int a, int b, int c]" : "\n@[int a, int b, int c]";
        var source = testData.Replace("\r\n", "\n");
        var fixedSource = source;

        foreach (var indentation in new[] { new string(' ', 8), new string(' ', 12) })
        {
            fixedSource = fixedSource.Replace(mistakes.Replace("@", indentation), fixedList.Replace("@", indentation));
        }

        Assert.DoesNotContain("{|", fixedSource, "Every marked list must be replaced.");

        await VerifyFixAllInOneIterationWithEndOfLine(KeepOwnMarks(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins a line break inside a parameter and a blank line between two parameters and puts the list on one
    /// line, as formatting does, under LF and CRLF line endings
    /// </summary>
    /// <param name="furtherParameters">The parameters behind the first one</param>
    /// <param name="joinedParameters">The same parameters on one line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("byte b = byte\n             .MaxValue", "byte b = byte.MaxValue", DisplayName = "Member access")]
    [DataRow("(int X,\n int Y) b", "(int X, int Y) b", DisplayName = "Tuple type")]
    [DataRow("int\nb = 1", "int b = 1", DisplayName = "Type and name")]
    [DataRow("int[\n    ] b", "int[] b", DisplayName = "Array rank specifier")]
    [DataRow("int\nb,\n\nint c", "int b, int c", DisplayName = "Blank line between two parameters")]
    [Requirement("SHARED-JOIN-005")]
    public async Task LineBreakInsideAParameterThatTheLayoutJoinsGivesOneLine(string furtherParameters, string joinedParameters)
    {
        var source = WriteInterface(WriteReportedIndexer("int", furtherParameters));
        var fixedSource = WriteInterface($"    int this[int a, {joinedParameters}] {{ get; set; }}");

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);

            AssertFormattingChangesNothing(ConvertEndOfLine(fixedSource, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a parameter that still spans lines keeps its code, moves as one piece, and gives the list one parameter per
    /// line, where a blank line between two parameters stays, under LF and CRLF line endings
    /// </summary>
    /// <param name="furtherParameters">The parameters behind the first one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int b = 1 +\n        2", DisplayName = "Operator chain")]
    [DataRow("string b = \"\"\"\n             x\n           \"\"\"", DisplayName = "Raw string")]
    [DataRow("int b = 1 +\n        2,\n\nint c = 0", DisplayName = "Blank line between two parameters")]
    [Requirement("SHARED-JOIN-005")]
    public async Task ParameterThatStillSpansLinesGivesOneParameterPerLine(string furtherParameters)
    {
        var source = WriteInterface(WriteReportedIndexer("int", furtherParameters));
        var fixedSource = WriteInterface($"    int this[int a,\n             {IndentFurtherLines(furtherParameters, 13)}] {{ get; set; }}");

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a verbatim string that spans lines gives the list one parameter per line and keeps its content, whose second
    /// line is not moved, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-JOIN-005")]
    public async Task VerbatimStringThatSpansLinesKeepsItsContent(string endOfLine)
    {
        const string furtherParameters = "string b = @\"x¶y\"";

        var source = WriteInterface(WriteReportedIndexer("int", furtherParameters)).Replace("¶", "\n");
        var fixedSource = WriteInterface($"    int this[int a,\n             {furtherParameters}] {{ get; set; }}").Replace("¶", "\n");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example of lists that are reported and for which no fix is offered, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task SpecExampleListWithACommentOrAParameterThatSpansLinesIsReportedWithoutAFix(string endOfLine)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(KeepOwnMarks(ListsWithoutAFix), endOfLine));
    }

    /// <summary>
    /// Verifies that formatting the lists for which no fix is offered leaves no diagnostic of the rule, also where the formatter
    /// keeps a list on several lines, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-JOIN-004")]
    public async Task FormattedListsWithoutAFixAreNotReported(string endOfLine)
    {
        const string formattedData = """
                                     interface I
                                     {
                                         int this[int a,
                                                  int b, // second
                                                  int c] { get; set; }

                                         int this[long a, // first
                                                  long b] { get; set; }

                                         int this[short a, /* second */ short b] { get; set; }

                                         int this[byte a, /* second */ byte b] { get; set; }

                                         int this[uint a,
                                                  uint b, // second
                                                  uint c] { get; set; }

                                         int this[int a = 1
                                                          + 2] { get; set; }
                                     }
                                     """;

        var source = ConvertEndOfLine(KeepOwnMarks(ListsWithoutAFix), endOfLine);
        var formattedSource = ConvertEndOfLine(formattedData, endOfLine);

        await Verify(source);

        Assert.AreEqual(formattedSource, Format(RemoveMarkup(source)));

        AssertFormattingChangesNothing(formattedSource);

        await Verify(formattedSource);
    }

    /// <summary>
    /// Verifies that a comment between or inside the parameters of the list withholds the fix of every diagnostic that is still
    /// reported, and that the rule that judges the gap it stands in reports nothing, under LF and CRLF line endings and with and
    /// without the conditional code
    /// </summary>
    /// <param name="list">The parameter list and the gap in front of it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c, // c\n        int d\n        {|RH5106:]|}", DisplayName = "End-of-line comment behind a comma")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c, /* c */ int d\n        {|RH5106:]|}", DisplayName = "Delimited comment between two parameters")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c, /** c */ int d\n        {|RH5106:]|}", DisplayName = "Delimited documentation comment between two parameters")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c,\n        /// c\n        int d\n        {|RH5106:]|}", DisplayName = "Documentation comment on its own line")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c /* c */, int d\n        {|RH5106:]|}", DisplayName = "Delimited comment in front of a comma")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c, int /* c */ d\n        {|RH5106:]|}", DisplayName = "Delimited comment inside a parameter")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a // c\n        , int b, int c, int d\n        {|RH5106:]|}", DisplayName = "Comment in front of the first comma")]
    [Requirement("SHARED-JOIN-001")]
    [Requirement("SHARED-JOIN-004")]
    public async Task CommentAmongTheParametersWithholdsTheFix(string list)
    {
        await VerifyListWithholdsTheFix(list);
    }

    /// <summary>
    /// Verifies that a comment next to a bracket of the list withholds the fix of every diagnostic that is still reported, and that
    /// the rule that judges the gap it stands in reports nothing, under LF and CRLF line endings and with and without the
    /// conditional code
    /// </summary>
    /// <param name="list">The parameter list and the gap in front of it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n        // c\n        {|RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c, int d\n        {|RH5106:]|}", DisplayName = "Comment on its own line in front of the opening bracket")]
    [DataRow("\n        {|RH5105,RH5109:[|} // c\n        int a\n        {|RH5107:,|} int b, int c, int d\n        {|RH5106:]|}", DisplayName = "Comment behind the opening bracket")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c, int d // c\n        ]", DisplayName = "Comment in front of the closing bracket")]
    [Requirement("SHARED-JOIN-001")]
    [Requirement("SHARED-JOIN-004")]
    public async Task CommentNextToABracketOfTheListWithholdsTheFix(string list)
    {
        await VerifyListWithholdsTheFix(list);
    }

    /// <summary>
    /// Verifies that a directive or disabled text between the parameters of the list withholds the fix of every diagnostic that is
    /// still reported, and that the rule that judges the gap it stands in reports nothing, under LF and CRLF line endings and with
    /// and without the conditional code
    /// </summary>
    /// <param name="list">The parameter list and the gap in front of it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c,\n#pragma warning disable CS0168\n        int d\n        {|RH5106:]|}", DisplayName = "Pragma between two parameters")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c,\n#if DEBUG\n        int x,\n#endif\n        int d\n        {|RH5106:]|}", DisplayName = "Conditional code between two parameters")]
    [DataRow("\n        {|RH5105,RH5109:[|}\n        {|RH5108:int|} a\n        {|RH5107:,|} int b, int c,\n#if DEBUG\n#endif\n        int d\n        {|RH5106:]|}", DisplayName = "Empty conditional group between two parameters")]
    [Requirement("SHARED-JOIN-001")]
    [Requirement("SHARED-JOIN-004")]
    public async Task DirectiveAmongTheParametersWithholdsTheFix(string list)
    {
        await VerifyListWithholdsTheFix(list);
    }

    /// <summary>
    /// Verifies that a comment above the declaration and one below the line of the closing bracket lie outside the list, so the fix
    /// is offered and leaves them where they are, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task CommentsAroundTheListKeepTheFix(string endOfLine)
    {
        var source = WriteInterface("    // c\n" + WriteReportedIndexer("int", "int\nb").Replace(" { get;", "\n        /* d */\n        { get;"));
        var fixedSource = WriteInterface("    // c\n    int this[int a, int b]\n        /* d */\n        { get; set; }");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        var ownMark = $"{{|{RuleId}:";

        return new FixAllScenario(WriteInterface(WriteReportedIndexer("int", "int\nb").Replace(ownMark, "{|#0:"),
                                                 WriteReportedIndexer("long", "long\nb").Replace(ownMark, "{|#1:"),
                                                 WriteReportedIndexer("short", "short\nb").Replace(ownMark, "{|#2:")),
                                  WriteInterface("    int this[int a, int b] { get; set; }",
                                                 "    int this[long a, long b] { get; set; }",
                                                 "    int this[short a, short b] { get; set; }"),
                                  Diagnostics(RuleId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}