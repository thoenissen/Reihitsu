using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time <see cref="RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer"/> takes to analyze many
/// elements next to each other, many documentation comments in front of one declaration, and deeply nested elements, by the
/// measuring policy of <see cref="LinearCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of elements next to each other, and of documentation comments, of the base input
    /// </summary>
    private const int BaseLength = 1000;

    /// <summary>
    /// The nesting depth of the base input. <see cref="AnalysisCostVerifier"/> parses the large input on a thread with a stack
    /// of its own, because the parser needs more stack for it than a test thread has on every platform
    /// </summary>
    private const int BaseDepth = 500;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many elements in one documentation comment, and many documentation comments in front of one declaration,
    /// are analyzed in time proportional to their number. Each of them is reported
    /// </summary>
    /// <param name="comment">Documentation line, with one element in another casing, that is repeated</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <Remarks>R</Remarks>\n", DisplayName = "Elements")]
    [DataRow("/// <See/>\n", DisplayName = "Empty elements")]
    [DataRow("/// <Remarks>R</Remarks>\n\n", DisplayName = "Comments")]
    [DataRow("/** <Remarks>R</Remarks> */\n", DisplayName = "Delimited comments")]
    public async Task ElementsNextToEachOtherAreAnalyzedInLinearTime(string comment)
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer>(TestContext,
                                                                                                                       DocumentationMode.Parse,
                                                                                                                       BaseLength,
                                                                                                                       size => $"class C\n{{\n{AnalysisCostVerifier.Repeat(comment, size)}int _a;\n}}",
                                                                                                                       static size => size,
                                                                                                                       true)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested elements are analyzed in time proportional to their depth, although the elements around an element
    /// decide whether it is reported
    /// </summary>
    /// <param name="startTag">Start tag of every element</param>
    /// <param name="endTag">End tag of every element</param>
    /// <param name="isReported">Whether every element is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<Para>", "</Para>", true, DisplayName = "Reported elements")]
    [DataRow("<para>", "</para>", false, DisplayName = "Elements in lower case")]
    public async Task NestedElementsAreAnalyzedInLinearTime(string startTag, string endTag, bool isReported)
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer>(TestContext,
                                                                                                                       DocumentationMode.Parse,
                                                                                                                       BaseDepth,
                                                                                                                       size => $"class C\n{{\n/// {AnalysisCostVerifier.Repeat(startTag, size)}x{AnalysisCostVerifier.Repeat(endTag, size)}\nint _a;\n}}",
                                                                                                                       size => isReported ? size : 0,
                                                                                                                       true)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}