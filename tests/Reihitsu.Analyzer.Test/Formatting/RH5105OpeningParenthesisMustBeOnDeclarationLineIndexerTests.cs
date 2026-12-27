using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of the bracketed parameter list of an indexer for <see cref="RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer"/> and <see cref="RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5105OpeningParenthesisMustBeOnDeclarationLineIndexerTests : IndexerParameterListGapTestsBase<RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer, RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec examples of an indexer with accessors: an opening bracket below the <c>this</c> is reported, and the fix puts the list on
    /// one line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-001")]
    [Requirement("RH5105-002")]
    [Requirement("RH5105-003")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task OpeningBracketBelowThisIsReportedAndJoined(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this
                                        {|RH5105:[|}int a, int b] { get; set; }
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
    /// Verifies that a parameter that spans lines from the line of the reported opening bracket withholds the fix, also where the
    /// layout would join the line break inside the parameter, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-005")]
    [Requirement("SHARED-JOIN-004")]
    public async Task ParameterThatSpansLinesFromTheLineOfTheOpeningBracketWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this
                                        {|RH5105:[|}int a = 1 +
                                                 2] { get; set; }

                                    int this
                                        {|RH5105:[|}byte a, byte b = byte
                                             .MaxValue] { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the condition that withholds the fix: once no parameter spans lines from the line of the opening
    /// bracket, the fix is offered, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5105-005")]
    [Requirement("SHARED-JOIN-004")]
    [Requirement("SHARED-JOIN-005")]
    public async Task ParametersThatEndOnTheLineOfTheOpeningBracketKeepTheFix(string endOfLine)
    {
        const string testData = """
                                interface I
                                {
                                    int this
                                        {|RH5105:[|}byte a, byte b = byte.MaxValue] { get; set; }
                                }
                                """;
        const string fixedData = """
                                 interface I
                                 {
                                     int this[byte a, byte b = byte.MaxValue] { get; set; }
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
    [Requirement("RH5105-001")]
    [Requirement("SHARED-JOIN-002")]
    [Requirement("SHARED-JOIN-004")]
    public async Task SyntaxErrorKeepsTheListFromBeingReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int this
                                        {|RH5105:[|}int a, int b] { get => 0; }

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
        return $"    int this\n        {{|RH5105:[|}}{type} a,\n        {IndentFurtherLines(furtherParameters, 8)}] {{ get; set; }}";
    }

    #endregion // IndexerParameterListTestsBase

    #region IndexerParameterListGapTestsBase

    /// <inheritdoc/>
    protected override string WriteIndexerWithGap(string gap)
    {
        return $"    int this{gap}{{|RH5105:[|}}int a, int b] {{ get; set; }}";
    }

    #endregion // IndexerParameterListGapTestsBase
}