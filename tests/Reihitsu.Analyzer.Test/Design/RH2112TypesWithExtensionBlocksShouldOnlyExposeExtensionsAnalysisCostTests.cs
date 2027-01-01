using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Tests for the time <see cref="RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer"/> takes to analyze a class with an extension block and many members, by the
/// measuring policy of <see cref="LinearCostVerifier"/>
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of members of the base input
    /// </summary>
    private const int BaseLength = 4000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many members next to one extension block are analyzed in time proportional to their number, in one
    /// part of the class and spread over ten. The number of parts stays the same for every size, because the time the
    /// compiler itself takes for a class grows with the square of the number of its parts
    /// </summary>
    /// <param name="partCount">Number of parts the members are spread over</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(1, DisplayName = "One part besides the block")]
    [DataRow(10, DisplayName = "Ten parts besides the block")]
    public async Task MembersNextToAnExtensionBlockAreAnalyzedInLinearTime(int partCount)
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer>(TestContext,
                                                                                                                                      DocumentationMode.Parse,
                                                                                                                                      BaseLength,
                                                                                                                                      size => CreateSource(size,
                                                                                                                                                           partCount),
                                                                                                                                      static size => size,
                                                                                                                                      true)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a class with the given number of members, spread evenly over its parts, and with one extension block in a
    /// part of its own
    /// </summary>
    /// <param name="count">Number of members</param>
    /// <param name="partCount">Number of parts the members are spread over</param>
    /// <returns>The source</returns>
    private static string CreateSource(int count, int partCount)
    {
        var parts = Enumerable.Range(0, count)
                              .Chunk(count / partCount)
                              .Select(static indices => CreatePart(string.Concat(indices.Select(static index => $"    public const int C{index} = 1;\n"))));

        return string.Concat(parts) + CreatePart("    extension(string value)\n    {\n    }\n");
    }

    /// <summary>
    /// Creates one part of the class
    /// </summary>
    /// <param name="members">Members of the part</param>
    /// <returns>The part</returns>
    private static string CreatePart(string members)
    {
        return $"public static partial class E\n{{\n{members}}}\n\n";
    }

    #endregion // Methods
}