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
/// RH5128: The first constraint should be on the same line as the colon
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5128";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports the first constraint of a constraint clause when a line break separates it from the colon and the gap between
    /// the two holds nothing but whitespace and line breaks (RH5128-001 to RH5128-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnConstraintClause(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var clause = (TypeParameterConstraintClauseSyntax)context.Node;

        if (clause.Constraints.Count == 0)
        {
            return;
        }

        var firstConstraint = clause.Constraints[0];
        var firstToken = firstConstraint.GetFirstToken();

        // The formatter keeps the first constraint below a comment or a directive, so a report there would ask for a layout
        // the formatter decided against (RH5128-002)
        if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(clause.ColonToken, firstToken) == false
            || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(clause.ColonToken, firstToken))
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax (RH5128-005), so the verdict covers the entire
        // tree rather than the analyzed clause
        if (errorVerdicts.ContainsError(clause.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(firstConstraint.GetLocation()));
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