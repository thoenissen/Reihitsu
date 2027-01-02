using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time <see cref="RH8107VoidReturnValueMustNotBeDocumentedAnalyzer"/> and
/// <see cref="RH8202ValueTagMustNotBeUsedAnalyzer"/>, which report every element of one kind, take to analyze a
/// documentation comment with many of them, measured as <see cref="AnalysisCostVerifier"/> states
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class DocumentationElementRemovalRulesAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of elements of the base input that stand one behind another
    /// </summary>
    private const int BaseLength = 1000;

    /// <summary>
    /// The nesting depth of the base input, deep enough that a walk to the top of the comment for every element shows
    /// </summary>
    private const int BaseDepth = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many <c>returns</c> elements in one comment are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyReturnsElementsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8107VoidReturnValueMustNotBeDocumentedAnalyzer>(TestContext,
                                                                                                                          DocumentationMode.Parse,
                                                                                                                          BaseLength,
                                                                                                                          static size => CreateListSource("returns",
                                                                                                                                                          size),
                                                                                                                          static size => size);
    }

    /// <summary>
    /// Verifies that <c>returns</c> elements nested in each other are analyzed in time proportional to their depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedReturnsElementsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8107VoidReturnValueMustNotBeDocumentedAnalyzer>(TestContext,
                                                                                                                          DocumentationMode.Parse,
                                                                                                                          BaseDepth,
                                                                                                                          static size => CreateNestedSource("returns",
                                                                                                                                                            size),
                                                                                                                          static size => size);
    }

    /// <summary>
    /// Verifies that many <c>value</c> elements in one comment are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyValueElementsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8202ValueTagMustNotBeUsedAnalyzer>(TestContext,
                                                                                                             DocumentationMode.Parse,
                                                                                                             BaseLength,
                                                                                                             static size => CreateListSource("value",
                                                                                                                                             size),
                                                                                                             static size => size);
    }

    /// <summary>
    /// Verifies that <c>value</c> elements nested in each other are analyzed in time proportional to their depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedValueElementsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8202ValueTagMustNotBeUsedAnalyzer>(TestContext,
                                                                                                             DocumentationMode.Parse,
                                                                                                             BaseDepth,
                                                                                                             static size => CreateNestedSource("value",
                                                                                                                                               size),
                                                                                                             static size => size);
    }

    /// <summary>
    /// Verifies that the elements of many documentation comments on one method are analyzed in time proportional to the number of the
    /// comments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-027")]
    public async Task ReturnsElementsOfManyCommentsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH8107VoidReturnValueMustNotBeDocumentedAnalyzer>(TestContext,
                                                                                                                          DocumentationMode.Parse,
                                                                                                                          BaseLength,
                                                                                                                          static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("/// <returns>A</returns>\n\n", size)}void M() {{ }}\n}}",
                                                                                                                          static size => size);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a method whose comment holds many elements, each on a line of its own
    /// </summary>
    /// <param name="tagName">Tag name</param>
    /// <param name="size">Number of elements</param>
    /// <returns>The source</returns>
    private static string CreateListSource(string tagName, int size)
    {
        return $"class C\n{{\n{AnalysisCostVerifier.Repeat($"/// <{tagName}>A</{tagName}>\n", size)}void M() {{ }}\n}}";
    }

    /// <summary>
    /// Creates a method whose comment holds elements nested in each other
    /// </summary>
    /// <param name="tagName">Tag name</param>
    /// <param name="size">Nesting depth</param>
    /// <returns>The source</returns>
    private static string CreateNestedSource(string tagName, int size)
    {
        return $"class C\n{{\n/// {AnalysisCostVerifier.Repeat($"<{tagName}>", size)}{AnalysisCostVerifier.Repeat($"</{tagName}>", size)}\nvoid M() {{ }}\n}}";
    }

    #endregion // Methods
}