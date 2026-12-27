using System;
using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Runs an analyzer that registers syntax node actions only, and records each call the analyzer driver makes, so that a cost
/// test can repeat the analyzer's own work without the work of the driver
/// </summary>
/// <typeparam name="TAnalyzer">Analyzer that is recorded</typeparam>
internal sealed class SyntaxNodeActionRecorder<TAnalyzer> : DiagnosticAnalyzer
    where TAnalyzer : DiagnosticAnalyzer, new()
{
    #region Fields

    /// <summary>
    /// The recorded analyzer
    /// </summary>
    private readonly TAnalyzer _analyzer = new();

    /// <summary>
    /// The calls of the analyzer's actions, in the order the driver made them
    /// </summary>
    private readonly List<(Action<SyntaxNodeAnalysisContext> Action, SyntaxNodeAnalysisContext Context)> _calls = [];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The number of recorded calls
    /// </summary>
    internal int CallCount => _calls.Count;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Repeats every recorded call
    /// </summary>
    internal void Replay()
    {
        foreach (var (action, context) in _calls)
        {
            action(context);
        }
    }

    /// <summary>
    /// Records a call and makes it
    /// </summary>
    /// <param name="action">Action of the analyzer</param>
    /// <param name="context">Context the driver passes</param>
    private void Record(Action<SyntaxNodeAnalysisContext> action, SyntaxNodeAnalysisContext context)
    {
        _calls.Add((action, context));

        action(context);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => _analyzer.SupportedDiagnostics;

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        _analyzer.Initialize(new SyntaxNodeActionRecordingContext(context, Record));
    }

    #endregion // DiagnosticAnalyzer
}