using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time <see cref="RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer"/> takes to
/// decide which of many documentation comments in front of one declaration document it, measured as
/// <see cref="AnalysisCostVerifier"/> states
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of comments of the base input
    /// </summary>
    private const int BaseSize = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many comments with XML, separated by blank lines, that document one declaration are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyDocumentationCommentsOfOneDeclarationAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer>(TestContext,
                                                                                                                                         DocumentationMode.Parse,
                                                                                                                                         BaseSize,
                                                                                                                                         static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("/// <c>a</c>\n\n", size)}int _a;\n}}",
                                                                                                                                         static _ => 0);
    }

    #endregion // Tests
}