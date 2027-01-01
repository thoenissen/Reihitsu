using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5123: The first statement of a switch section must start on its own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5123";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a switch section. Its first statement that is not an empty statement is reported when it starts on the line of
    /// the colon of the section's last label (RH5123-001, RH5123-002), unless it stands inside an interpolation that cannot
    /// hold a line break (RH5123-007)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSwitchSection(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is SwitchSectionSyntax { Labels.Count: > 0 } section
            && section.Statements.FirstOrDefault(static statement => statement is not EmptyStatementSyntax) is { } firstStatement
            && SyntaxTokenPositionUtilities.GetLine(section.Labels.Last().ColonToken)
               == SyntaxTokenPositionUtilities.GetLine(firstStatement.GetFirstToken())
            && StringInterpolationUtilities.IsInsideSingleLineInterpolation(section) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(firstStatement.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnSwitchSection, SyntaxKind.SwitchSection);
    }

    #endregion // DiagnosticAnalyzer
}