using System.Collections.Immutable;

using Microsoft.CodeAnalysis;

using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// The diagnostics one fixture produced under one line-ending arm in the diagnostics-only mode
/// </summary>
public sealed class FixtureDiagnosticsResult
{
    #region Properties

    /// <summary>
    /// How the fixture ended: <see cref="FixtureOutcome.Reported"/>, <see cref="FixtureOutcome.NoDiagnostic"/>,
    /// <see cref="FixtureOutcome.AnalyzerFailure"/>, or <see cref="FixtureOutcome.ParseError"/>
    /// </summary>
    public FixtureOutcome Outcome { get; }

    /// <summary>
    /// The diagnostics of the requested ID in source order, located under the fixture's path; empty unless the outcome is
    /// <see cref="FixtureOutcome.Reported"/>
    /// </summary>
    public ImmutableArray<Diagnostic> Diagnostics { get; }

    #endregion // Properties

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="FixtureDiagnosticsResult"/> class
    /// </summary>
    /// <param name="outcome">How the fixture ended</param>
    /// <param name="diagnostics">The diagnostics of the requested ID in source order</param>
    public FixtureDiagnosticsResult(FixtureOutcome outcome, ImmutableArray<Diagnostic> diagnostics)
    {
        Outcome = outcome;
        Diagnostics = diagnostics;
    }

    #endregion // Constructor
}