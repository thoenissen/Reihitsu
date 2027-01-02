using System;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Analysis context that registers the syntax node actions of an analyzer with the analyzer driver, but passes each call to a
/// recorder instead of the action. Every other kind of action is refused, so no work of an analyzer is left out unnoticed
/// </summary>
internal sealed class SyntaxNodeActionRecordingContext : AnalysisContext
{
    #region Fields

    /// <summary>
    /// The context of the analyzer driver
    /// </summary>
    private readonly AnalysisContext _context;

    /// <summary>
    /// Receives the action and the context of each call
    /// </summary>
    private readonly Action<Action<SyntaxNodeAnalysisContext>, SyntaxNodeAnalysisContext> _record;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The context of the analyzer driver</param>
    /// <param name="record">Receives the action and the context of each call</param>
    internal SyntaxNodeActionRecordingContext(AnalysisContext context, Action<Action<SyntaxNodeAnalysisContext>, SyntaxNodeAnalysisContext> record)
    {
        _context = context;
        _record = record;
    }

    #endregion // Constructor

    #region AnalysisContext

    /// <inheritdoc/>
    public override void ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags analysisMode)
    {
        _context.ConfigureGeneratedCodeAnalysis(analysisMode);
    }

    /// <inheritdoc/>
    public override void EnableConcurrentExecution()
    {
        // The recorder keeps the calls in a list, so the driver must make them one after another
    }

    /// <inheritdoc/>
    public override void RegisterSyntaxNodeAction<TLanguageKindEnum>(Action<SyntaxNodeAnalysisContext> action,
                                                                     params ImmutableArray<TLanguageKindEnum> syntaxKinds)
    {
        _context.RegisterSyntaxNodeAction(context => _record(action, context), syntaxKinds);
    }

    /// <inheritdoc/>
    public override void RegisterCodeBlockAction(Action<CodeBlockAnalysisContext> action)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc/>
    public override void RegisterCodeBlockStartAction<TLanguageKindEnum>(Action<CodeBlockStartAnalysisContext<TLanguageKindEnum>> action)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc/>
    public override void RegisterCompilationAction(Action<CompilationAnalysisContext> action)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc/>
    public override void RegisterCompilationStartAction(Action<CompilationStartAnalysisContext> action)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc/>
    public override void RegisterSemanticModelAction(Action<SemanticModelAnalysisContext> action)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc/>
    public override void RegisterSymbolAction(Action<SymbolAnalysisContext> action, params ImmutableArray<SymbolKind> symbolKinds)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc/>
    public override void RegisterSyntaxTreeAction(Action<SyntaxTreeAnalysisContext> action)
    {
        throw new NotSupportedException();
    }

    #endregion // AnalysisContext
}