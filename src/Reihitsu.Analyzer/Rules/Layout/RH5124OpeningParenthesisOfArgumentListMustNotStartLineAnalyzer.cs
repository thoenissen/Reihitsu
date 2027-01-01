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
/// RH5124: Opening parenthesis of an argument list must not start a line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5124";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports the opening parenthesis of an argument list or an attribute argument list when a line break outside the text
    /// of a comment separates it from the token in front of it, whatever else the gap holds (RH5124-001, RH5124-002)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnArgumentList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var openingToken = context.Node is AttributeArgumentListSyntax attributeArgumentList
                               ? attributeArgumentList.OpenParenToken
                               : ((ArgumentListSyntax)context.Node).OpenParenToken;

        if (AttachedPartGapUtilities.OpensArgumentList(openingToken) == false
            || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(openingToken), openingToken) == false)
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax (SHARED-JOIN-002), so the verdict covers the
        // entire tree rather than the analyzed argument list.
        if (errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(openingToken.GetLocation()));
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnArgumentList(nodeContext, errorVerdicts),
                                         SyntaxKind.ArgumentList,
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