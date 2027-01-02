using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5103: Code must not contain multiple statements on one line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5103";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes the statements of one list: a statement that starts on the line on which the closest preceding statement
    /// ends is reported, where empty statements are skipped (RH5103-001). The statements of a block or switch section
    /// inside an interpolation that cannot hold a line break are not reported, because they cannot be placed on separate
    /// lines there (RH5103-006)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="statements">Statements to inspect</param>
    private void AnalyzeStatements(SyntaxNodeAnalysisContext context, IEnumerable<StatementSyntax> statements)
    {
        if (StringInterpolationUtilities.IsInsideSingleLineInterpolation(context.Node))
        {
            return;
        }

        StatementSyntax previousStatement = null;

        foreach (var currentStatement in statements)
        {
            if (currentStatement is EmptyStatementSyntax)
            {
                continue;
            }

            if (previousStatement != null
                && previousStatement.GetLocation().GetLineSpan().EndLinePosition.Line
                   == currentStatement.GetLocation().GetLineSpan().StartLinePosition.Line)
            {
                context.ReportDiagnostic(CreateDiagnostic(currentStatement.GetLocation()));
            }

            previousStatement = currentStatement;
        }
    }

    /// <summary>
    /// Analyzes a block node for multiple statements on one line
    /// </summary>
    /// <param name="context">Context</param>
    private void OnBlock(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is BlockSyntax block)
        {
            AnalyzeStatements(context, block.Statements);
        }
    }

    /// <summary>
    /// Analyzes a switch section node for multiple statements on one line
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSwitchSection(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is SwitchSectionSyntax switchSection)
        {
            AnalyzeStatements(context, switchSection.Statements);
        }
    }

    /// <summary>
    /// Analyzes the top-level statements of a file for multiple statements on one line
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationUnit(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is CompilationUnitSyntax compilationUnit)
        {
            AnalyzeStatements(context,
                              compilationUnit.Members.OfType<GlobalStatementSyntax>()
                                                     .Select(static globalStatement => globalStatement.Statement));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnBlock, SyntaxKind.Block);
        context.RegisterSyntaxNodeAction(OnSwitchSection, SyntaxKind.SwitchSection);
        context.RegisterSyntaxNodeAction(OnCompilationUnit, SyntaxKind.CompilationUnit);
    }

    #endregion // DiagnosticAnalyzer
}