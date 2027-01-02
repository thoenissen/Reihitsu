using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5127: Attribute arguments should either all be on one line or each on its own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5127";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports an attribute argument list that is multi-line and in which two neighbouring arguments share a line (RH5127-001
    /// to RH5127-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnAttributeArgumentList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var argumentList = (AttributeArgumentListSyntax)context.Node;
        var arguments = argumentList.Arguments;

        if (SeparatedListLineUtilities.HasNeighboursOnOneLine(arguments) == false)
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax (RH5127-006), so the verdict covers the entire
        // tree rather than the analyzed argument list. Attribute argument lists nest in each other only in a file that does
        // not compile; where that file has malformed syntax, asking first also keeps the arguments of nested lists from being
        // walked once per level
        if (errorVerdicts.ContainsError(argumentList.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        if (SeparatedListLineUtilities.IsMultiLine(arguments))
        {
            context.ReportDiagnostic(CreateDiagnostic(argumentList.GetLocation()));
        }
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnAttributeArgumentList(nodeContext, errorVerdicts),
                                         SyntaxKind.AttributeArgumentList);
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