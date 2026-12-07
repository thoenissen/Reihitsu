using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;

using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.SelfHosting.Test.Utilities;

namespace Reihitsu.SelfHosting.Test.Analyzers;

/// <summary>
/// Self-hosting scan that runs every Reihitsu analyzer over the solution's own source code, one test row per analyzer.
/// The scan is a regression safety net: a violation in the repository's own source signals an unintended change in
/// analyzer behavior, or code that does not follow the repository's own rules. Each project is analyzed with the
/// analyzer options the scan gives it: the properties the repository's build gives it and the root <c>reihitsu.json</c>.
/// Every analyzer runs in one shared analysis pass per project, as in a build, so each project is bound once rather than
/// once per analyzer; each row then reports the violations of its own analyzer
/// </summary>
[TestClass]
public sealed class AnalyzerSelfHostingTests
{
    #region Fields

    /// <summary>
    /// Guards <see cref="_violationsByAnalyzer"/>: exactly one row runs the shared pass while concurrent rows wait for it
    /// </summary>
    private static readonly Lock _violationsLock = new();

    /// <summary>
    /// The violations of every analyzer, by analyzer type name, once the shared pass has completed; a pass that fails or
    /// is cancelled leaves it unset, so the next row runs the pass again instead of inheriting the failure
    /// </summary>
    private static IReadOnlyDictionary<string, IReadOnlyList<string>> _violationsByAnalyzer;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// One row per shipped analyzer, named by the analyzer type
    /// </summary>
    public static IEnumerable<string> AnalyzerNames => AnalyzerCatalog.DiscoverAnalyzerTypes()
                                                                      .Select(type => type.Name);

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the analyzer reports no violation on the solution's own source code; a failure lists each
    /// violation with its file, line, rule, and analyzer
    /// </summary>
    /// <param name="analyzerName">Simple name of the analyzer type</param>
    [TestMethod]
    [DynamicData(nameof(AnalyzerNames))]
    public void AnalyzerReportsNoViolationsOnOwnSourceCode(string analyzerName)
    {
        // Act
        var violations = GetViolationsByAnalyzer(TestContext.CancellationToken)[analyzerName];

        // Assert
        if (violations.Count > 0)
        {
            Assert.Fail($"{analyzerName} reported {violations.Count} violation(s):\n{string.Join("\n", violations)}");
        }
    }

    /// <summary>
    /// Gets the violations of every shipped analyzer on the solution's own compilations, running the shared analysis pass
    /// on first use, one pass per compilation
    /// </summary>
    /// <param name="cancellationToken">Cancellation token of the row that runs or waits for the pass</param>
    /// <returns>The violations of every analyzer, by analyzer type name</returns>
    private static IReadOnlyDictionary<string, IReadOnlyList<string>> GetViolationsByAnalyzer(CancellationToken cancellationToken)
    {
        lock (_violationsLock)
        {
            if (_violationsByAnalyzer == null)
            {
                var solution = SelfHostingSolution.Instance;
                var analyzers = AnalyzerCatalog.DiscoverAnalyzerTypes()
                                               .Select(AnalyzerCatalog.CreateAnalyzer)
                                               .ToImmutableArray();

                _violationsByAnalyzer = AnalyzerViolationReport.CollectAll(analyzers,
                                                                           solution.Compilations,
                                                                           compilation => solution.GetAnalyzerOptions(compilation.AssemblyName),
                                                                           solution.SolutionRoot,
                                                                           cancellationToken);
            }

            return _violationsByAnalyzer;
        }
    }

    #endregion // Methods
}