using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time <see cref="RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer"/>
/// takes to analyze one documentation comment with many reported elements next to each other and nested in each other, by the
/// measuring policy of <see cref="LinearCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of elements next to each other of the base input
    /// </summary>
    private const int BaseLength = 250;

    /// <summary>
    /// The nesting depth of the base input. <see cref="AnalysisCostVerifier"/> parses the large input on a thread with a stack
    /// of its own, because the parser needs more stack for it than a test thread has on every platform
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
    /// Verifies that many reported elements next to each other in one element are analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ElementsNextToEachOtherAreAnalyzedInLinearTime()
    {
        await VerifyLinearTimeAsync(BaseLength,
                                    static size => $"/// <remarks>\n{AnalysisCostVerifier.Repeat("/// <para>a\n/// b</para>\n", size)}/// </remarks>\n").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested elements, each of them reported, are analyzed in time proportional to their depth, although the
    /// elements around an element decide whether it is reported: the outermost one declares the default namespace that makes
    /// the others no inline elements, and none of them is a code element. The others have the name of an inline element,
    /// so that their namespace decides whether they are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedElementsAreAnalyzedInLinearTime()
    {
        await VerifyLinearTimeAsync(BaseDepth,
                                    static size => $"/// <remarks xmlns=\"urn:x\">\n/// {AnalysisCostVerifier.Repeat("<b>", size)}a\n/// b{AnalysisCostVerifier.Repeat("</b>", size)}\n/// </remarks>\n").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the analysis of a comment in front of a field takes time proportional to the number of its elements and
    /// reports every one of them except the one around them all
    /// </summary>
    /// <param name="baseSize">The number of reported elements of the base input</param>
    /// <param name="createComment">Creates the comment with the given number of reported elements</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyLinearTimeAsync(int baseSize, Func<int, string> createComment)
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer>(TestContext,
                                                                                                                                            DocumentationMode.Parse,
                                                                                                                                            baseSize,
                                                                                                                                            size => $"class C\n{{\n{createComment(size)}int _a;\n}}",
                                                                                                                                            static size => size,
                                                                                                                                            true)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}