using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of the bracketed parameter list of an indexer for <see cref="RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer"/> and <see cref="RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5107CommaMustBeOnSameLineAsPreviousParameterIndexerTests : IndexerParameterListGapTestsBase<RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer, RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec examples of an indexer with accessors: a comma below its parameter is reported, and the fix puts the list on
    /// one line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task CommaBelowItsParameterIsReportedAndJoined(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[int a
                                             {|RH5107:,|} int b] { get; set; }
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
    /// Verifies the spec example of the layout: a list with a blank line and a list with a line break inside a parameter get one
    /// line, and a list with a parameter that still spans lines gets one parameter per line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    [Requirement("SHARED-JOIN-005")]
    public async Task SpecExampleFixPutsTheListOnOneLineWhereNoParameterSpansLines(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[int a
                                             {|RH5107:,|} int b,

                                             int c] { get; set; }

                                    int this[long
                                                 a
                                             {|RH5107:,|} long b] { get; set; }

                                    int this[byte a
                                             {|RH5107:,|} int b = 1 +
                                                       2] { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this[int a, int b, int c] { get; set; }

                                     int this[long a, long b] { get; set; }

                                     int this[byte a,
                                              int b = 1 +
                                                      2] { get; set; }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that every comma of one list is reported, and that one application of the fix and one Fix All correct them
    /// together, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task OneFixCorrectsEveryCommaOfTheList(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this[int a
                                             {|RH5107:,|} int b
                                             {|RH5107:,|} int c] { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this[int a, int b, int c] { get; set; }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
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
    [Requirement("RH5107-004")]
    [Requirement("SHARED-JOIN-004")]
    public async Task CommentOnTheLineOfThisKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this // c
                                        [
                                        int a
                                        {|RH5107:,|} int b, int c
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
                                    int this[int a
                                             , int b] { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(ConvertEndOfLine(testData, endOfLine));
    }

    #endregion // Tests

    #region IndexerParameterListTestsBase

    /// <inheritdoc/>
    protected override string WriteReportedIndexer(string type, string furtherParameters)
    {
        return $"    int this[{type} a\n             {{|RH5107:,|}} {IndentFurtherLines(furtherParameters, 15)}] {{ get; set; }}";
    }

    #endregion // IndexerParameterListTestsBase

    #region IndexerParameterListGapTestsBase

    /// <inheritdoc/>
    protected override string WriteIndexerWithGap(string gap)
    {
        return $"    int this[int a{gap}{{|RH5107:,|}} int b] {{ get; set; }}";
    }

    #endregion // IndexerParameterListGapTestsBase
}