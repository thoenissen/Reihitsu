using System;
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
    /// The violations of every analyzer, by analyzer type name, collected on first use by one shared analysis pass;
    /// <see cref="LazyThreadSafetyMode.ExecutionAndPublication"/> lets exactly one row run the pass while concurrent rows
    /// wait for its result, and a failure of the pass is rethrown to every row
    /// </summary>
    private static readonly Lazy<IReadOnlyDictionary<string, IReadOnlyList<string>>> _violationsByAnalyzer = new(CollectAllViolations, LazyThreadSafetyMode.ExecutionAndPublication);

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
        var violations = _violationsByAnalyzer.Value[analyzerName];

        // Assert
        if (violations.Count > 0)
        {
            Assert.Fail($"{analyzerName} reported {violations.Count} violation(s):\n{string.Join("\n", violations)}");
        }
    }

    /// <summary>
    /// Runs every shipped analyzer over the solution's own compilations in one analysis pass per compilation
    /// </summary>
    /// <returns>The violations of every analyzer, by analyzer type name</returns>
    private static IReadOnlyDictionary<string, IReadOnlyList<string>> CollectAllViolations()
    {
        var solution = SelfHostingSolution.Instance;
        var analyzers = AnalyzerCatalog.DiscoverAnalyzerTypes()
                                       .Select(type => AnalyzerCatalog.CreateAnalyzer(type.Name))
                                       .ToImmutableArray();

        return AnalyzerViolationReport.CollectAll(analyzers,
                                                  solution.Compilations,
                                                  compilation => solution.GetAnalyzerOptions(compilation.AssemblyName),
                                                  solution.SolutionRoot,
                                                  CancellationToken.None);
    }

    #endregion // Methods
}