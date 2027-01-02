using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of the bracketed parameter list of an indexer for <see cref="RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer"/> and <see cref="RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5109ParametersMustBeOnSameLineOrSeparateLinesIndexerTests : IndexerParameterListTestsBase<RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer, RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec examples of an indexer with accessors: parameters that share a line of a wrapped list are
    /// reported, and the fix puts the list on
    /// one line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-001")]
    [Requirement("RH5109-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task ParametersThatShareALineOfAWrappedListAreReportedAndJoined(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this{|RH5109:[|}int a, int b,
                                             int c] { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this[int a, int b, int c] { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a list whose opening bracket starts a line joins the line break inside a parameter and leaves the
    /// bracket on its line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-001")]
    [Requirement("RH5109-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task FixJoinsAParameterThatSpansLinesFromTheLineOfTheOpeningBracket(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this
                                        {|RH5109:[|}byte a, byte b = byte
                                             .MaxValue] { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this
                                         [byte a, byte b = byte.MaxValue] { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional directive between two parameters does not keep the list from being reported, with and without
    /// the code it holds, and withholds the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-JOIN-004")]
    public async Task DirectiveBetweenParametersIsReportedWithoutAFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this{|RH5109:[|}int a, int b,
                                #if DEBUG
                                             int x,
                                #endif
                                             int c] { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that a comment on the line of the <c>this</c> in front of the list lies outside the list, so the fix lays the list
    /// out, and the opening bracket stays on its line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-JOIN-004")]
    public async Task CommentOnTheLineOfThisKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this // c
                                        {|RH5109:[|}
                                        int a
                                        , int b, int c
                                        ] { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this // c
                                         [int a, int b, int c] { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a syntax error elsewhere in the file keeps the diagnostic and withholds the fix, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-011")]
    [Requirement("SHARED-JOIN-004")]
    public async Task SyntaxErrorWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[int a, int b,
                                             int c] { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(ConvertEndOfLine(testData, endOfLine));
    }

    #endregion // Tests

    #region IndexerParameterListTestsBase

    /// <inheritdoc/>
    protected override string WriteReportedIndexer(string type, string furtherParameters)
    {
        var column = "    int this[".Length + $"{type} a, ".Length;

        return $"    int this{{|RH5109:[|}}{type} a, {IndentFurtherLines(furtherParameters, column)}] {{ get; set; }}";
    }

    #endregion // IndexerParameterListTestsBase
}