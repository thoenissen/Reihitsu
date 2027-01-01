using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5121: An else must start on its own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5121ElseMustStartOnItsOwnLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5121";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5121ElseMustStartOnItsOwnLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes an <c>else</c> clause. Its keyword is reported when it stands on the line of the closing brace of the block in
    /// front of it (RH5121-001), unless it stands inside an interpolation that cannot hold a line break (RH5121-006)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnElseClause(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is ElseClauseSyntax { Parent: IfStatementSyntax { Statement: BlockSyntax block } } elseClause
            && SyntaxTokenPositionUtilities.GetLine(block.CloseBraceToken) == SyntaxTokenPositionUtilities.GetLine(elseClause.ElseKeyword)
            && StringInterpolationUtilities.IsInsideSingleLineInterpolation(elseClause) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(elseClause.ElseKeyword.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnElseClause, SyntaxKind.ElseClause);
    }

    #endregion // DiagnosticAnalyzer
}