using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5130: Comma must be on same line as previous constraint
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5130";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports every comma of a constraint clause that a line break outside the text of a comment separates from the
    /// constraint in front of it, whatever else the gap holds (RH5130-001 to RH5130-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnConstraintClause(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var constraints = ((TypeParameterConstraintClauseSyntax)context.Node).Constraints;

        for (var commaIndex = 0; commaIndex < constraints.SeparatorCount; commaIndex++)
        {
            var comma = constraints.GetSeparator(commaIndex);

            if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(constraints[commaIndex].GetLastToken(), comma) == false)
            {
                continue;
            }

            // The rule withholds itself for a whole file with malformed syntax (RH5130-005), so the verdict covers the entire
            // tree rather than the analyzed clause
            if (errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken))
            {
                return;
            }

            context.ReportDiagnostic(CreateDiagnostic(comma.GetLocation()));
        }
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