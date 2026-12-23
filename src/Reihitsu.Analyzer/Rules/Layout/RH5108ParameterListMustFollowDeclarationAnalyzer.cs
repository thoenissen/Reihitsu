using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5108: Parameter list must follow declaration
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5108ParameterListMustFollowDeclarationAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5108";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5108ParameterListMustFollowDeclarationAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports the first parameter of a parameter list in parentheses, whatever the list belongs to, when it starts on a
    /// later line than the opening parenthesis (RH5108-001)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnParameterList(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ParameterListSyntax { Parameters.Count: > 0 } parameterList)
        {
            return;
        }

        var firstParameterFirstToken = parameterList.Parameters[0].GetFirstToken();

        // While code is being typed, the first parameter can hold no token at all, so there is no place in the source to
        // report (SHARED-DIAG-007)
        if (firstParameterFirstToken.IsKind(SyntaxKind.None))
        {
            return;
        }

        if (parameterList.OpenParenToken.GetLocation().GetLineSpan().StartLinePosition.Line
            == firstParameterFirstToken.GetLocation().GetLineSpan().StartLinePosition.Line)
        {
            return;
        }

        // The formatter refuses to pull the first parameter onto the opening parenthesis line when a comment or
        // directive sits in the gap, so flagging that shape would leave a permanent diagnostic.
        if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(parameterList.OpenParenToken, firstParameterFirstToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(firstParameterFirstToken.GetLocation()));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnParameterList, SyntaxKind.ParameterList);
    }

    #endregion // DiagnosticAnalyzer
}