using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5106: Closing parenthesis or bracket must be on line of last parameter
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5106";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports a diagnostic when the closing parenthesis or bracket of a parameter list is not on the line on which the last
    /// parameter ends, or, in a list without parameters, on the line of the opening one
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="parameterList">Parameter list</param>
    private void AnalyzeParameterList(SyntaxNodeAnalysisContext context, BaseParameterListSyntax parameterList)
    {
        var closingToken = SyntaxNodeUtilities.GetClosingToken(parameterList);
        var closingLine = closingToken.GetLocation().GetLineSpan().StartLinePosition.Line;
        var expectedLine = parameterList.Parameters.Count > 0
                               ? parameterList.Parameters[parameterList.Parameters.Count - 1].GetLocation().GetLineSpan().EndLinePosition.Line
                               : SyntaxNodeUtilities.GetOpeningToken(parameterList).GetLocation().GetLineSpan().StartLinePosition.Line;

        if (closingLine == expectedLine)
        {
            return;
        }

        // The formatter refuses to pull the closing token onto the last parameter's line when a comment or
        // directive sits in the gap, so flagging that shape would leave a permanent diagnostic.
        if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(closingToken.GetPreviousToken(), closingToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(closingToken.GetLocation()));
    }

    /// <summary>
    /// Analyzes a parameter list
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnParameterList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var parameterList = ParameterListLayoutPolicy.GetCheckedParameterList(context.Node);

        if (parameterList == null)
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax, so the verdict covers the entire tree
        // rather than the analyzed parameter list.
        if (errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        AnalyzeParameterList(context, parameterList);
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnParameterList(nodeContext, errorVerdicts), ParameterListLayoutPolicy.ParameterListKinds);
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