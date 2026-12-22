using System.Collections.Immutable;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Enumerations;
using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <see cref="FixtureRunner.CollectDiagnosticsAsync"/>, which analyzes one fixture under one line ending for the
/// diagnostics-only mode without a code fix provider
/// </summary>
[TestClass]
public sealed class FixtureRunnerDiagnosticsTests
{
    #region Constants

    /// <summary>
    /// A fixture that parses and that the text-reporting analyzer reports
    /// </summary>
    private const string ReportedSource = "internal class Sample\n{\n}\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that an analyzer that throws is reported as an analyzer failure, never as a fixture without a diagnostic
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CollectDiagnosticsAsyncReportsAnalyzerFailure()
    {
        // Act
        var result = await CollectAsync(new ThrowingFakeAnalyzer(), FakeDiagnostic.Id, ReportedSource);

        // Assert
        Assert.AreEqual(FixtureOutcome.AnalyzerFailure, result.Outcome);
        Assert.IsEmpty(result.Diagnostics);
    }

    /// <summary>
    /// Verifies that the diagnostics of the requested ID are returned under the fixture's own path, and the outcome is not a
    /// failure
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CollectDiagnosticsAsyncReturnsTheRequestedDiagnosticUnderTheFixturePath()
    {
        // Act
        var result = await CollectAsync(new TextReportingFakeAnalyzer(_ => true), FakeDiagnostic.Id, ReportedSource);

        // Assert
        Assert.AreNotEqual(FixtureOutcome.AnalyzerFailure, result.Outcome);
        Assert.AreNotEqual(FixtureOutcome.ParseError, result.Outcome);
        Assert.AreNotEqual(FixtureOutcome.NoDiagnostic, result.Outcome);
        Assert.HasCount(1, result.Diagnostics);
        Assert.AreEqual(FakeDiagnostic.Id, result.Diagnostics[0].Id);
        Assert.AreEqual("nested/Fixture.cs", result.Diagnostics[0].Location.GetLineSpan().Path);
    }

    /// <summary>
    /// Verifies that a diagnostic of another ID, which an analyzer of the set reports, is filtered out, so the fixture reads
    /// as no-diagnostic
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CollectDiagnosticsAsyncFiltersOtherDiagnosticIds()
    {
        // Act
        var result = await CollectAsync(new TextReportingFakeAnalyzer(_ => true), "RH9997", ReportedSource);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoDiagnostic, result.Outcome);
        Assert.IsEmpty(result.Diagnostics);
    }

    /// <summary>
    /// Verifies that a fixture the analyzer does not report reads as no-diagnostic
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CollectDiagnosticsAsyncReportsNoDiagnostic()
    {
        // Act
        var result = await CollectAsync(new TextReportingFakeAnalyzer(_ => false), FakeDiagnostic.Id, ReportedSource);

        // Assert
        Assert.AreEqual(FixtureOutcome.NoDiagnostic, result.Outcome);
        Assert.IsEmpty(result.Diagnostics);
    }

    /// <summary>
    /// Verifies that a fixture that does not parse is a parse error even when the analyzer would report it
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CollectDiagnosticsAsyncReportsParseError()
    {
        // Act
        var result = await CollectAsync(new TextReportingFakeAnalyzer(_ => true), FakeDiagnostic.Id, "internal class Sample\n{\n");

        // Assert
        Assert.AreEqual(FixtureOutcome.ParseError, result.Outcome);
        Assert.IsEmpty(result.Diagnostics);
    }

    /// <summary>
    /// Collects the diagnostics of one fixture under line feed
    /// </summary>
    /// <param name="analyzer">Analyzer to run</param>
    /// <param name="diagnosticId">Diagnostic ID to collect</param>
    /// <param name="source">Fixture source</param>
    /// <returns>The result of the fixture</returns>
    private async Task<FixtureDiagnosticsResult> CollectAsync(DiagnosticAnalyzer analyzer, string diagnosticId, string source)
    {
        return await FixtureRunner.CollectDiagnosticsAsync(ImmutableArray.Create(analyzer),
                                                           diagnosticId,
                                                           source,
                                                           FixtureLineEndings.LineFeed,
                                                           "nested/Fixture.cs",
                                                           LanguageVersion.Latest,
                                                           null,
                                                           TestContext.CancellationToken);
    }

    #endregion // Methods
}