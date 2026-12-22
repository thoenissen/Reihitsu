using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Enumerations;
using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <see cref="FixtureRunner"/> on a fixture that carries several diagnostics of the requested ID, some of which
/// the code fix withholds: a withheld fix for one diagnostic must not hide the fix the provider offers for another
/// </summary>
[TestClass]
public sealed class FixtureRunnerSeveralDiagnosticsTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the fix offered for the second diagnostic is applied when the fix for the first is withheld, and that
    /// the first, still reported without a fix, ends the run as no fix offered after that one iteration
    /// </summary>
    /// <param name="lineEnding">Line ending of the arm</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(FixtureLineEndings.LineFeed)]
    [DataRow(FixtureLineEndings.CarriageReturnLineFeed)]
    public async Task RunAsyncAppliesTheFixOfTheSecondDiagnosticWhenTheFirstIsWithheld(string lineEnding)
    {
        // Act
        var result = await RunAsync(CreateSource("ReportWithheldA", "ReportFixableB"), lineEnding);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoFixOffered, result.Outcome);
        Assert.AreEqual(1, result.Iterations);
        Assert.AreEqual(FixtureLineEndings.Normalize(CreateSource("ReportWithheldA", "FixedFixableB"), lineEnding), result.FinalSource);
        Assert.IsTrue(result.PreservedLineEnding);
    }

    /// <summary>
    /// Verifies that the fix offered for the third diagnostic is applied when the fixes for the first two are withheld
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAsyncAppliesTheFixOfTheThirdDiagnosticWhenTheFirstTwoAreWithheld()
    {
        // Act
        var result = await RunAsync(CreateSource("ReportWithheldA", "ReportWithheldB", "ReportFixableC"), FixtureLineEndings.LineFeed);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoFixOffered, result.Outcome);
        Assert.AreEqual(1, result.Iterations);
        Assert.AreEqual(CreateSource("ReportWithheldA", "ReportWithheldB", "FixedFixableC"), result.FinalSource);
    }

    /// <summary>
    /// Verifies that every fix offered behind a withheld first diagnostic is applied, one per iteration, until only the
    /// withheld diagnostic is left
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAsyncAppliesEveryOfferedFixBehindAWithheldFirstDiagnostic()
    {
        // Act
        var result = await RunAsync(CreateSource("ReportWithheldA", "ReportFixableB", "ReportFixableC"), FixtureLineEndings.LineFeed);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoFixOffered, result.Outcome);
        Assert.AreEqual(2, result.Iterations);
        Assert.AreEqual(CreateSource("ReportWithheldA", "FixedFixableB", "FixedFixableC"), result.FinalSource);
    }

    /// <summary>
    /// Verifies that the offered fixes behind a withheld first diagnostic are taken in source order: with a cap of one
    /// iteration, the earlier offered fix is the one applied and the run stops as not converged
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAsyncAppliesTheEarliestOfferedFixFirst()
    {
        // Act
        var result = await RunAsync(CreateSource("ReportWithheldA", "ReportFixableB", "ReportFixableC"), FixtureLineEndings.LineFeed, 1);

        // Assert
        Assert.AreEqual(FixtureOutcome.NotConverged, result.Outcome);
        Assert.AreEqual(1, result.Iterations);
        Assert.AreEqual(CreateSource("ReportWithheldA", "FixedFixableB", "ReportFixableC"), result.FinalSource);
    }

    /// <summary>
    /// Verifies that the fix of a fixable first diagnostic is applied and that a withheld later diagnostic then ends the run
    /// as no fix offered, so the order of the two does not change the result
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAsyncAppliesTheFixOfTheFirstDiagnosticWhenALaterOneIsWithheld()
    {
        // Act
        var result = await RunAsync(CreateSource("ReportFixableA", "ReportWithheldB"), FixtureLineEndings.LineFeed);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoFixOffered, result.Outcome);
        Assert.AreEqual(1, result.Iterations);
        Assert.AreEqual(CreateSource("FixedFixableA", "ReportWithheldB"), result.FinalSource);
    }

    /// <summary>
    /// Verifies that a fixture whose every diagnostic has its fix withheld is reported as no fix offered without any
    /// iteration, leaving the source unchanged
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAsyncReportsNoFixOfferedWhenEveryDiagnosticIsWithheld()
    {
        // Arrange
        var source = CreateSource("ReportWithheldA", "ReportWithheldB");

        // Act
        var result = await RunAsync(source, FixtureLineEndings.LineFeed);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoFixOffered, result.Outcome);
        Assert.AreEqual(0, result.Iterations);
        Assert.AreEqual(source, result.FinalSource);
    }

    /// <summary>
    /// Verifies that a fixture whose every diagnostic has an offered fix converges, so a fixable diagnostic behind a
    /// fixable first one is still fixed
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task RunAsyncFixesEveryDiagnosticWhenNoneIsWithheld()
    {
        // Act
        var result = await RunAsync(CreateSource("ReportFixableA", "ReportFixableB"), FixtureLineEndings.LineFeed);

        // Assert
        Assert.AreEqual(FixtureOutcome.Fixed, result.Outcome);
        Assert.AreEqual(2, result.Iterations);
        Assert.AreEqual(CreateSource("FixedFixableA", "FixedFixableB"), result.FinalSource);
    }

    /// <summary>
    /// Builds a type with one field per name, in the given order, separated by blank lines
    /// </summary>
    /// <param name="fieldNames">Names of the fields</param>
    /// <returns>The fixture source with line feeds</returns>
    private static string CreateSource(params string[] fieldNames)
    {
        return $"internal class Sample\n{{\n{string.Join("\n", fieldNames.Select(name => $"    private int {name};\n"))}}}\n";
    }

    /// <summary>
    /// Runs the marker analyzer and its selective code fix over a fixture
    /// </summary>
    /// <param name="source">Fixture source</param>
    /// <param name="lineEnding">Line ending of the arm</param>
    /// <param name="maximumIterations">Maximum number of applied actions</param>
    /// <returns>The result of the arm</returns>
    private Task<FixtureRunResult> RunAsync(string source, string lineEnding, int maximumIterations = 10)
    {
        var target = new CodeFixTarget(FakeDiagnostic.Id, [new MarkerReportingFakeAnalyzer()], new MarkerSelectiveFakeCodeFix());

        return FixtureRunner.RunAsync(target,
                                      source,
                                      lineEnding,
                                      maximumIterations,
                                      "Fixture.cs",
                                      LanguageVersion.Latest,
                                      null,
                                      TestContext.CancellationToken);
    }

    #endregion // Methods
}