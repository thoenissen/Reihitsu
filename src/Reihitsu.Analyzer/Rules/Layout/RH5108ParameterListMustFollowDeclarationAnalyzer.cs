using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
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
    /// Reports the first parameter of a parameter list in parentheses, whatever the list belongs to, or of the bracketed list
    /// of an indexer without an expression body (SHARED-JOIN-004), when it starts on a later line than the opening
    /// parenthesis or bracket (RH5108-001)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnParameterList(SyntaxNodeAnalysisContext context)
    {
        var parameterList = ParameterListLayoutPolicy.GetCheckedParameterList(context.Node);

        if (parameterList == null
            || parameterList.Parameters.Count == 0)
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

        var openingToken = SyntaxNodeUtilities.GetOpeningToken(parameterList);

        if (openingToken.GetLocation().GetLineSpan().StartLinePosition.Line
            == firstParameterFirstToken.GetLocation().GetLineSpan().StartLinePosition.Line)
        {
            return;
        }

        // The formatter refuses to pull the first parameter onto the line of the opening token when a comment or
        // directive sits in the gap, so flagging that shape would leave a permanent diagnostic.
        if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(openingToken, firstParameterFirstToken))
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

        context.RegisterSyntaxNodeAction(OnParameterList, ParameterListLayoutPolicy.ParameterListKinds);
    }

    #endregion // DiagnosticAnalyzer
}