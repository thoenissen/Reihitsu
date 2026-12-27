using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of the bracketed parameter list of an indexer for <see cref="RH5108ParameterListMustFollowDeclarationAnalyzer"/> and <see cref="RH5108ParameterListMustFollowDeclarationCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5108ParameterListMustFollowDeclarationIndexerTests : IndexerParameterListGapTestsBase<RH5108ParameterListMustFollowDeclarationAnalyzer, RH5108ParameterListMustFollowDeclarationCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec examples of an indexer with accessors: a first parameter below the opening bracket is
    /// reported, and the fix puts the list on
    /// one line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-001")]
    [Requirement("RH5108-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task FirstParameterBelowTheOpeningBracketIsReportedAndJoined(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[
                                        {|RH5108:int|} a, int b] { get; set; }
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
    /// Verifies that a list whose first parameter is empty, which parses but does not compile, is not reported, next to a list with
    /// a first parameter in the same place, which is, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5108-002")]
    [Requirement("SHARED-JOIN-004")]
    public async Task EmptyFirstParameterIsNotReported(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[
                                        , int b] { get; set; }

                                    int this[
                                        {|RH5108:long|} a, long b] { get; set; }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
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
    [Requirement("RH5108-004")]
    [Requirement("SHARED-JOIN-004")]
    public async Task CommentOnTheLineOfThisKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this // c
                                        [
                                        {|RH5108:int|} a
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
    [Requirement("RH5108-005")]
    [Requirement("SHARED-JOIN-004")]
    public async Task SyntaxErrorWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[
                                        int a, int b] { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(ConvertEndOfLine(testData, endOfLine));
    }

    #endregion // Tests

    #region IndexerParameterListTestsBase

    /// <inheritdoc/>
    protected override string WriteReportedIndexer(string type, string furtherParameters)
    {
        return $"    int this[\n        {{|RH5108:{type}|}} a,\n        {IndentFurtherLines(furtherParameters, 8)}] {{ get; set; }}";
    }

    #endregion // IndexerParameterListTestsBase

    #region IndexerParameterListGapTestsBase

    /// <inheritdoc/>
    protected override string WriteIndexerWithGap(string gap)
    {
        return $"    int this[{gap}{{|RH5108:int|}} a, int b] {{ get; set; }}";
    }

    #endregion // IndexerParameterListGapTestsBase
}