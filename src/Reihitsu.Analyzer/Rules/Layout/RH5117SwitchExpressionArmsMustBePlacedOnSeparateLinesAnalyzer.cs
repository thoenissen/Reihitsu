using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5117: Switch expression arms must be placed on separate lines
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5117";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports each arm of a switch expression that starts on the line on which the arm in front of it ends (RH5117-001). An
    /// arm inside an interpolation that cannot hold a line break is not reported, because it cannot start its own line there
    /// (RH5117-002)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSwitchExpression(SyntaxNodeAnalysisContext context)
    {
        var switchExpression = (SwitchExpressionSyntax)context.Node;

        if (StringInterpolationUtilities.IsInsideSingleLineInterpolation(switchExpression))
        {
            return;
        }

        int? previousEndLine = null;

        foreach (var arm in switchExpression.Arms)
        {
            var location = arm.GetLocation();
            var lineSpan = location.GetLineSpan();

            if (lineSpan.StartLinePosition.Line == previousEndLine)
            {
                context.ReportDiagnostic(CreateDiagnostic(location));
            }

            previousEndLine = lineSpan.EndLinePosition.Line;
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnSwitchExpression, SyntaxKind.SwitchExpression);
    }

    #endregion // DiagnosticAnalyzer
}