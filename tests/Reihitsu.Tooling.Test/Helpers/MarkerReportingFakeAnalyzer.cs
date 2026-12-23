using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// An analyzer that reports the fake diagnostic once for every identifier of the fixture that starts with
/// <see cref="Marker"/>, on that identifier, so one fixture carries as many diagnostics as it has marked identifiers
/// </summary>
internal sealed class MarkerReportingFakeAnalyzer : DiagnosticAnalyzer
{
    #region Constants

    /// <summary>
    /// Prefix of every identifier the analyzer reports
    /// </summary>
    public const string Marker = "Report";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Reports the fake diagnostic on every identifier that starts with <see cref="Marker"/>
    /// </summary>
    /// <param name="context">Syntax-tree analysis context</param>
    private void AnalyzeSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);

        foreach (var token in root.DescendantTokens())
        {
            if (token.ValueText.StartsWith(Marker, StringComparison.Ordinal))
            {
                context.ReportDiagnostic(Diagnostic.Create(SupportedDiagnostics[0],
                                                           Location.Create(context.Tree, TextSpan.FromBounds(token.SpanStart, token.Span.End))));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [
                                                                                     new DiagnosticDescriptor(FakeDiagnostic.Id,
                                                                                                              "Title",
                                                                                                              "Message",
                                                                                                              "Testing",
                                                                                                              DiagnosticSeverity.Warning,
                                                                                                              isEnabledByDefault: true)
                                                                                 ];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxTreeAction(AnalyzeSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}