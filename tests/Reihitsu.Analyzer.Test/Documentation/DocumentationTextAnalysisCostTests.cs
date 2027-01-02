using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time the rules that ask an element for text take to analyze deeply nested markup, many summaries, and
/// many include elements, measured as <see cref="AnalysisCostVerifier"/> states
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class DocumentationTextAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The nesting depth and the number of summaries of the base input
    /// </summary>
    private const int BaseSize = 1000;

    /// <summary>
    /// The nesting depth of the base input on an extension declaration, where the analyzer reads the XML the compiler writes. At a
    /// much smaller depth, the other work of the analysis hides a reading time that grows with the square of the depth
    /// </summary>
    private const int BaseExtensionDepth = 1000;

    /// <summary>
    /// The number of include elements of the base input, each of which the compiler looks up
    /// </summary>
    private const int BaseIncludeCount = 100;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a summary of elements nested in each other without text is analyzed in time proportional to their depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedElementsWithoutTextAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8030ElementDocumentationMustHaveSummaryTextAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseSize,
                                                                                                                               static size => $"/// <summary>{AnalysisCostVerifier.Repeat("<c>", size)}{AnalysisCostVerifier.Repeat("</c>", size)}</summary>\nclass C {{ }}",
                                                                                                                               static _ => 1);
    }

    /// <summary>
    /// Verifies that a summary of an extension declaration with elements nested in each other without text is analyzed in time
    /// proportional to their depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedElementsWithoutTextOnExtensionDeclarationAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8031ExtensionDeclarationsMustHaveSummaryTextAnalyzer>(TestContext,
                                                                                                                                DocumentationMode.Parse,
                                                                                                                                BaseExtensionDepth,
                                                                                                                                static size => $"static class C\n{{\n/// <summary>{AnalysisCostVerifier.Repeat("<c>", size)}{AnalysisCostVerifier.Repeat("</c>", size)}</summary>\nextension(string value) {{ }}\n}}",
                                                                                                                                static _ => 1);
    }

    /// <summary>
    /// Verifies that many summaries without text on one declaration are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManySummariesWithoutTextAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8030ElementDocumentationMustHaveSummaryTextAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseSize,
                                                                                                                               static size => $"{AnalysisCostVerifier.Repeat("/// <summary></summary>\n", size)}class C {{ }}",
                                                                                                                               static size => size);
    }

    /// <summary>
    /// Verifies that many include elements on one declaration are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyIncludeElementsOfOneDeclarationAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8030ElementDocumentationMustHaveSummaryTextAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseIncludeCount,
                                                                                                                               static size => $"{AnalysisCostVerifier.Repeat("/// <include file='missing.xml' path='doc/*'/>\n", size)}class C {{ }}",
                                                                                                                               static _ => 0);
    }

    /// <summary>
    /// Verifies that many include elements in one summary are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyIncludeElementsOfOneSummaryAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8030ElementDocumentationMustHaveSummaryTextAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseIncludeCount,
                                                                                                                               static size => $"/// <summary>\n{AnalysisCostVerifier.Repeat("/// <include file='missing.xml' path='doc/*'/>\n", size)}/// </summary>\nclass C {{ }}",
                                                                                                                               static _ => 1);
    }

    /// <summary>
    /// Verifies that many descriptions of one method that each hold an include element are analyzed in time proportional to their
    /// number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyDescriptionsWithIncludeElementAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8104ElementParameterDocumentationMustHaveTextAnalyzer>(TestContext,
                                                                                                                                 DocumentationMode.Parse,
                                                                                                                                 BaseIncludeCount,
                                                                                                                                 static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("/// <param name=\"a\"><include file='missing.xml' path='doc/*'/></param>\n", size)}void M(int a) {{ }}\n}}",
                                                                                                                                 static size => size);
    }

    /// <summary>
    /// Verifies that many declarations that each have an include element in their summary are analyzed in time proportional to their
    /// number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyDeclarationsWithIncludeElementAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8030ElementDocumentationMustHaveSummaryTextAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseIncludeCount,
                                                                                                                               static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("/// <summary><include file='missing.xml' path='doc/*'/></summary>\nint this[int a] => 0;\n", size)}}}",
                                                                                                                               static size => size);
    }

    #endregion // Tests
}