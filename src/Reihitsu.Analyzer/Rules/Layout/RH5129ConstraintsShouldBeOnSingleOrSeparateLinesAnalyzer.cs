using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5129: Constraints should either all be on one line or each on its own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5129";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports the constraints of a constraint clause when they are multi-line and two neighbouring ones share a line
    /// (RH5129-001 to RH5129-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnConstraintClause(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var clause = (TypeParameterConstraintClauseSyntax)context.Node;

        // The constraints alone decide; a line break behind the where keyword, in front of the colon, or behind it does not
        // make them multi-line (RH5129-001)
        if (SeparatedListLineUtilities.HasNeighboursOnOneLine(clause.Constraints) == false
            || SeparatedListLineUtilities.IsMultiLine(clause.Constraints) == false)
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax (RH5129-006), so the verdict covers the entire
        // tree rather than the analyzed clause
        if (errorVerdicts.ContainsError(clause.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(Location.Create(clause.SyntaxTree, clause.Constraints.Span)));
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnConstraintClause(nodeContext, errorVerdicts),
                                         SyntaxKind.TypeParameterConstraintClause);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    #endregion // DiagnosticAnalyzer
}