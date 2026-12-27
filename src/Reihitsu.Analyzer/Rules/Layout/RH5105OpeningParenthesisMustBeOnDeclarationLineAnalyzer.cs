using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5105: Opening parenthesis or bracket must be on declaration line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5105";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports a diagnostic when the opening parenthesis or bracket of a parameter list is not on the same line as the preceding declaration token
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="parameterList">Parameter list to inspect</param>
    private void CheckParameterList(SyntaxNodeAnalysisContext context, BaseParameterListSyntax parameterList)
    {
        var openingToken = SyntaxNodeUtilities.GetOpeningToken(parameterList);
        var previousToken = openingToken.GetPreviousToken();

        if (previousToken.GetLocation().GetLineSpan().StartLinePosition.Line == openingToken.GetLocation().GetLineSpan().StartLinePosition.Line)
        {
            return;
        }

        // The formatter refuses to pull the opening token onto the declaration line when a comment or
        // directive sits in the gap, so flagging that shape would leave a permanent diagnostic.
        if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, openingToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(openingToken.GetLocation()));
    }

    /// <summary>
    /// Analyzes a parameter list
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnParameterList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var parameterList = ParameterListLayoutPolicy.GetCheckedParameterList(context.Node);

        // A parenthesized lambda has no name in front of its parameter list, so its opening parenthesis starts the
        // expression and is placed by the code around it (RH5105-001)
        if (parameterList == null
            || parameterList.Parent is ParenthesizedLambdaExpressionSyntax)
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax, so the verdict covers the entire tree
        // rather than the analyzed parameter list.
        if (errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        CheckParameterList(context, parameterList);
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