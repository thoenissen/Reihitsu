using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5107: Comma must be on same line as previous parameter
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5107";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a parameter list
    /// </summary>
    /// <param name="context">Context</param>
    private void OnParameterList(SyntaxNodeAnalysisContext context)
    {
        var parameterList = ParameterListLayoutPolicy.GetCheckedParameterList(context.Node);

        if (parameterList == null)
        {
            return;
        }

        var parameters = parameterList.Parameters;

        for (var index = 0; index < parameters.SeparatorCount; index++)
        {
            var comma = parameters.GetSeparator(index);
            var previousParameter = parameters[index];

            if (comma.GetLocation().GetLineSpan().StartLinePosition.Line == previousParameter.GetLocation().GetLineSpan().EndLinePosition.Line)
            {
                continue;
            }

            // The formatter refuses to hoist the comma onto the previous parameter's line when a comment or
            // directive sits in the gap, so flagging that shape would leave a permanent diagnostic.
            if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousParameter.GetLastToken(), comma))
            {
                continue;
            }

            context.ReportDiagnostic(CreateDiagnostic(comma.GetLocation()));
        }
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