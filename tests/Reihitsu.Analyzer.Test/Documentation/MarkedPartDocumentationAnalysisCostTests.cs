using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression test for the time a documentation rule takes to find out for every member of a type whether it lies in a part marked as
/// generated code, measured as <see cref="AnalysisCostVerifier"/> states
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class MarkedPartDocumentationAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of attributes and the number of members of the base input. In a much smaller input, the other work of the analysis
    /// hides a time that grows with the product of both numbers
    /// </summary>
    private const int BaseSize = 3000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets a type with a part marked as generated code, which has as many members as other attributes in front of the mark, and a
    /// hand-written part with one member. Every member lacks the description of its parameter
    /// </summary>
    /// <param name="size">Number of attributes and of members of the marked part</param>
    /// <returns>The source</returns>
    private static string GetMarkedPart(int size)
    {
        var members = string.Concat(Enumerable.Range(0, size)
                                              .Select(static number => $"/// <summary>Text</summary>\nvoid M{number}(int a) {{ }}\n"));

        return $$"""
                 [System.AttributeUsage(System.AttributeTargets.Class, AllowMultiple = true)]
                 class MarkAttribute : System.Attribute { }

                 {{AnalysisCostVerifier.Repeat("[Mark]\n", size)}}[System.CodeDom.Compiler.GeneratedCode("Tool", "1.0")]
                 partial class C
                 {
                 {{members}}}

                 partial class C
                 {
                 /// <summary>Text</summary>
                 void HandWritten(int a) { }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that the members of a marked part with as many attributes as members are analyzed in time proportional to their number,
    /// and that only the member of the hand-written part is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task MembersOfMarkedPartWithManyAttributesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH8101ElementParametersMustBeDocumentedAnalyzer>(TestContext,
                                                                                                                     DocumentationMode.Parse,
                                                                                                                     BaseSize,
                                                                                                                     GetMarkedPart,
                                                                                                                     static _ => 1,
                                                                                                                     readsSymbols: true);
    }

    #endregion // Tests
}