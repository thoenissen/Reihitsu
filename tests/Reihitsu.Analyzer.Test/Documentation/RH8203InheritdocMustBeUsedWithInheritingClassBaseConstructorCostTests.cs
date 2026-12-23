using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for the time RH8203 takes to compare one constructor with the constructors of its base type. The comparison is measured
/// without the analysis around it, because binding the source would take most of the time
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the time of the large input and the time of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds
    /// </summary>
    private const int MaximumRounds = 7;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies a constructor is compared with many base constructors in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyBaseConstructorsAreComparedInLinearTime()
    {
        await AssertComparisonGrowsLinearlyAsync(500,
                                                 50,
                                                 static size =>
                                                        {
                                                            var enums = Join(size, static index => $"public enum E{index} {{ }}\n");
                                                            var constructors = Join(size, static index => $"protected B(E{index} value) {{ }}\n");

                                                            return CreateSource(enums, "protected B() { }\n" + constructors, $"E{size - 1} value");
                                                        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a constructor with many parameters is compared in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyParametersAreComparedInLinearTime()
    {
        await AssertComparisonGrowsLinearlyAsync(500,
                                                 50,
                                                 static size =>
                                                        {
                                                            var parameters = string.Join(", ",
                                                                                         Enumerable.Range(0, size)
                                                                                                   .Select(static index => $"ref int p{index}"));

                                                            return CreateSource(string.Empty,
                                                                                $"protected B() {{ }}\nprotected B({parameters}) {{ }}\n",
                                                                                parameters);
                                                        }).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a deeply nested parameter type that differs only in a way the compiler ignores, at its deepest level, matches and
    /// is compared in time proportional to its depth
    /// </summary>
    /// <param name="prefix">Text in front of the nested type at every level</param>
    /// <param name="suffix">Text behind the nested type at every level</param>
    /// <param name="baseInnerType">Innermost type of the base constructor</param>
    /// <param name="derivedInnerType">Innermost type of the derived constructor</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("G<", ">", "object", "object")]
    [DataRow("G<", ">", "object", "dynamic")]
    [DataRow("(", ", int)", "(int A, int B)", "(int C, int D)")]
    [DataRow("delegate*<", ", void>", "delegate*<ref int, void>", "delegate*<in int, void>")]
    public async Task DeeplyNestedParameterTypeIsComparedInLinearTime(string prefix, string suffix, string baseInnerType, string derivedInnerType)
    {
        await AssertComparisonGrowsLinearlyAsync(25,
                                                 400,
                                                 size =>
                                                 {
                                                     var opening = AnalysisCostVerifier.Repeat(prefix, size);
                                                     var closing = AnalysisCostVerifier.Repeat(suffix, size);

                                                     return CreateSource("public class G<T> { }\n",
                                                                         $"protected B() {{ }}\nprotected B({opening}{baseInnerType}{closing} value) {{ }}\n",
                                                                         $"{opening}{derivedInnerType}{closing} value");
                                                 }).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Writes a text for every index below the given count
    /// </summary>
    /// <param name="count">Number of texts</param>
    /// <param name="createText">Creates the text of an index</param>
    /// <returns>The joined texts</returns>
    private static string Join(int count, Func<int, string> createText)
    {
        return Enumerable.Range(0, count)
                         .Aggregate(new StringBuilder(), (builder, index) => builder.Append(createText(index)))
                         .ToString();
    }

    /// <summary>
    /// Creates the source of a base type and of a derived type with one constructor
    /// </summary>
    /// <param name="types">Further types</param>
    /// <param name="baseConstructors">Constructors of the base type</param>
    /// <param name="derivedParameters">Parameters of the derived constructor</param>
    /// <returns>The source</returns>
    private static string CreateSource(string types, string baseConstructors, string derivedParameters)
    {
        return $"{types}public unsafe class B\n{{\n{baseConstructors}}}\npublic unsafe class D : B\n{{\npublic D({derivedParameters}) {{ }}\n}}\n";
    }

    /// <summary>
    /// Asserts that the derived constructor matches a base constructor on the base input and on the large one, and that the
    /// comparison takes time in proportion to the size
    /// </summary>
    /// <param name="baseSize">Size of the base input</param>
    /// <param name="largeRepetitions">Number of comparisons on the large input in one sample</param>
    /// <param name="createSource">Creates the source of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertComparisonGrowsLinearlyAsync(int baseSize, int largeRepetitions, Func<int, string> createSource)
    {
        var compareBase = await CreateComparisonAsync(createSource(baseSize)).ConfigureAwait(false);
        var compareLarge = await CreateComparisonAsync(createSource(baseSize * LinearCostVerifier.GrowthFactor)).ConfigureAwait(false);

        Assert.IsTrue(compareBase(), "The constructor of the base input must match.");
        Assert.IsTrue(compareLarge(), "The constructor of the large input must match.");

        await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                          "LF",
                                                          $"Comparing constructors of size {baseSize} and {baseSize * LinearCostVerifier.GrowthFactor} must take time in proportion to the size",
                                                          "comparison",
                                                          MaximumCostRatio,
                                                          MaximumRounds,
                                                          largeRepetitions,
                                                          true,
                                                          () => Task.FromResult(compareBase()),
                                                          () => Task.FromResult(compareLarge()))
                                .ConfigureAwait(false);
    }

    /// <summary>
    /// Compiles a source and creates the comparison of the constructor of its last type
    /// </summary>
    /// <param name="source">Source</param>
    /// <returns>The comparison, which returns whether the constructor matches one of the base type</returns>
    private async Task<Func<bool>> CreateComparisonAsync(string source)
    {
        var cancellationToken = TestContext.CancellationToken;
        var references = await TestReferenceAssemblies.Value.ResolveAsync(LanguageNames.CSharp, cancellationToken).ConfigureAwait(false);
        var syntaxTree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest), cancellationToken: cancellationToken);
        var compilation = CSharpCompilation.Create("Cost",
                                                   [syntaxTree],
                                                   references,
                                                   new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));

        Assert.IsEmpty(compilation.GetDiagnostics(cancellationToken).Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));

        var semanticModel = compilation.GetSemanticModel(syntaxTree);
        var root = await syntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var constructor = root.DescendantNodes()
                              .OfType<ConstructorDeclarationSyntax>()
                              .Last();

        return () => DocumentationAnalysisUtilities.CanInheritDocumentation(constructor, semanticModel, CancellationToken.None);
    }

    #endregion // Methods
}