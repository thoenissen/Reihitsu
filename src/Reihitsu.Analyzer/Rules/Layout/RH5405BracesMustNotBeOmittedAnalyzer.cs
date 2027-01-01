using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5405: Braces must not be omitted
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5405BracesMustNotBeOmittedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5405";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5405BracesMustNotBeOmittedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the body of an <c>if</c> or an <c>else</c> is reported: a body without braces on one line. An
    /// <c>if</c> that is the body of an <c>else</c> is not, because the bodies of an <c>else if</c> are decided on their own,
    /// and RH5406 reports a body that spans several lines
    /// </summary>
    /// <param name="body">Body of an <c>if</c> statement or an <c>else</c> clause</param>
    /// <returns><see langword="true"/> if the body is reported; otherwise, <see langword="false"/></returns>
    internal static bool IsReported(StatementSyntax body)
    {
        return body is not BlockSyntax
               && body is not IfStatementSyntax { Parent: ElseClauseSyntax }
               && SyntaxNodeUtilities.IsSingleLine(body);
    }

    /// <summary>
    /// Analyzes an if-statement
    /// </summary>
    /// <param name="context">Context</param>
    private void OnIfStatement(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not IfStatementSyntax ifStatement)
        {
            return;
        }

        AnalyzeBody(context, ifStatement.Statement);

        if (ifStatement.Else is { Statement: { } elseStatement })
        {
            AnalyzeBody(context, elseStatement);
        }
    }

    /// <summary>
    /// Reports a diagnostic on a body that <see cref="IsReported"/> names
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="body">Body of the <c>if</c> statement or of its <c>else</c> clause</param>
    private void AnalyzeBody(SyntaxNodeAnalysisContext context, StatementSyntax body)
    {
        if (IsReported(body))
        {
            context.ReportDiagnostic(CreateDiagnostic(body.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnIfStatement, SyntaxKind.IfStatement);
    }

    #endregion // DiagnosticAnalyzer
}