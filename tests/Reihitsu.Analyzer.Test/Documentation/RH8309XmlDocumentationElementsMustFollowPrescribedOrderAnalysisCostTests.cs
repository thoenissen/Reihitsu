using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time <see cref="RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer"/> takes to
/// analyze many documentation comments in front of one declaration, by the measuring policy of
/// <see cref="LinearCostVerifier"/>. Each input is parsed before it is measured, so parsing it does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the time of the large input and the time of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of documentation comments of the base input
    /// </summary>
    private const int BaseSize = 2000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many documentation comments in front of one declaration are analyzed in time proportional to their
    /// number. Each of them documents the declaration and is reported
    /// </summary>
    /// <param name="comment">Documentation comment, with an element out of order, that is repeated</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <remarks>R</remarks> <summary>E</summary>\n\n")]
    [DataRow("/** <remarks>R</remarks> <summary>E</summary> */\n")]
    public async Task DocumentationCommentsInFrontOfOneDeclarationAreAnalyzedInLinearTime(string comment)
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(comment, BaseSize, endOfLine);
            var largeInput = Parse(comment, largeSize, endOfLine);

            Assert.AreEqual(BaseSize, await AnalyzeAsync(baseInput).ConfigureAwait(false));
            Assert.AreEqual(largeSize, await AnalyzeAsync(largeInput).ConfigureAwait(false));

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing {BaseSize} and {largeSize} documentation comments under {endingName} line endings must take time in proportion to their number",
                                                              "analysis",
                                                              MaximumCostRatio,
                                                              MaximumRounds,
                                                              1,
                                                              true,
                                                              () => AnalyzeAsync(baseInput),
                                                              () => AnalyzeAsync(largeInput))
                                    .ConfigureAwait(false);
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Parses a field with many documentation comments in front of it and creates a compilation of it
    /// </summary>
    /// <param name="comment">Documentation comment with LF line endings, its last line break included</param>
    /// <param name="size">Number of documentation comments</param>
    /// <param name="endOfLine">Line ending of the parsed text</param>
    /// <returns>The compilation</returns>
    private static CSharpCompilation Parse(string comment, int size, string endOfLine)
    {
        var source = $"class C\n{{\n{AnalysisCostVerifier.Repeat(comment, size)}int _a;\n}}".Replace("\n", endOfLine);
        var syntaxTree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(documentationMode: DocumentationMode.Parse));

        Assert.IsEmpty(syntaxTree.GetDiagnostics());

        return CSharpCompilation.Create("Cost", [syntaxTree]);
    }

    /// <summary>
    /// Runs the analyzer over a compilation. Every kind of analyzer action runs in this one analysis, while each assertion of
    /// <see cref="AnalysisCostVerifier"/> runs either the syntax-tree actions or those that need a semantic model
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <returns>The number of reported diagnostics</returns>
    private static async Task<int> AnalyzeAsync(CSharpCompilation compilation)
    {
        var analyzer = new RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(analyzer),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);

        Assert.IsTrue(diagnostics.All(static diagnostic => diagnostic.Id
                                                           == RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId),
                      "Only the measured rule may report.");

        return diagnostics.Length;
    }

    #endregion // Methods
}