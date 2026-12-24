using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of the bracketed parameter list of an indexer for <see cref="RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer"/> and <see cref="RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5106ClosingParenthesisMustBeOnLineOfLastArgumentIndexerTests : IndexerParameterListGapTestsBase<RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer, RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec examples of an indexer with accessors: a closing bracket below the last parameter is
    /// reported, and the fix puts the list on
    /// one line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-001")]
    [Requirement("RH5106-002")]
    [Requirement("RH5106-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task ClosingBracketBelowTheLastParameterIsReportedAndJoined(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[int a, int b
                                        {|RH5106:]|} { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this[int a, int b] { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example of a list whose parameters stand on lines of their own: the fix puts the whole list on one line,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-003")]
    [Requirement("SHARED-JOIN-005")]
    public async Task ListWithOneParameterPerLineIsPutOnOneLine(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[short a,
                                             short b
                                        {|RH5106:]|} { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this[short a, short b] { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing bracket of a list without parameters, which parses but does not compile, is reported below the
    /// opening bracket and joined to it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-001")]
    [Requirement("RH5106-003")]
    [Requirement("SHARED-JOIN-004")]
    public async Task ClosingBracketOfAListWithoutParametersIsReportedAndJoined(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int this[
                                        {|RH5106:]|} { get => 0; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int this[] { get => 0; }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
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
    [Requirement("RH5106-004")]
    [Requirement("SHARED-JOIN-004")]
    public async Task CommentOnTheLineOfThisKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this // c
                                        [
                                        int a
                                        , int b, int c
                                        {|RH5106:]|} { get; set; }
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
    /// Verifies that the list is reported in a file without a syntax error and not reported in the same file with one elsewhere,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5106-001")]
    [Requirement("SHARED-JOIN-002")]
    [Requirement("SHARED-JOIN-004")]
    public async Task SyntaxErrorKeepsTheListFromBeingReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int this[int a, int b
                                        {|RH5106:]|} { get => 0; }

                                    int _x = 1;
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
        await Verify(ConvertEndOfLine(RemoveMarkup(testData).Replace("_x = 1;", "_x = ;"), endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Tests

    #region IndexerParameterListTestsBase

    /// <inheritdoc/>
    protected override string WriteReportedIndexer(string type, string furtherParameters)
    {
        return $"    int this[{type} a,\n             {IndentFurtherLines(furtherParameters, 13)}\n        {{|RH5106:]|}} {{ get; set; }}";
    }

    #endregion // IndexerParameterListTestsBase

    #region IndexerParameterListGapTestsBase

    /// <inheritdoc/>
    protected override string WriteIndexerWithGap(string gap)
    {
        return $"    int this[int a, int b{gap}{{|RH5106:]|}} {{ get; set; }}";
    }

    #endregion // IndexerParameterListGapTestsBase
}