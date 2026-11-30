using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Organization;

/// <summary>
/// RH7105: Declaration keywords must follow order
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH7105DeclarationKeywordsMustFollowOrderAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH7105";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH7105DeclarationKeywordsMustFollowOrderAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Organization)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze the declaration, and for a type declaration the defining parts of its partial constructors, which no
    /// syntax-node action receives on their own (RH7105-001, SHARED-DIAG-004)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        foreach (var judgedDeclaration in DeclarationModifierUtilities.GetDeclarationsJudgedWith(context.Node))
        {
            AnalyzeModifiers(context, judgedDeclaration);
        }
    }

    /// <summary>
    /// Analyze the modifiers of one declaration
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="declaration">Declaration</param>
    private void AnalyzeModifiers(SyntaxNodeAnalysisContext context, SyntaxNode declaration)
    {
        // The modifiers are judged as the analyzed build compiles them; a conditional directive between them does not
        // keep the declaration from being reported, and the fix withholds itself there (RH7105-001, SHARED-DIAG-008)
        var modifiers = DeclarationModifierUtilities.GetModifiers(declaration);

        if (ModifierOrderingUtilities.TryGetRh7105Violation(modifiers, out var diagnosticToken))
        {
            context.ReportDiagnostic(CreateDiagnostic(diagnosticToken.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnDeclaration, ModifierOrderingUtilities.CheckedDeclarationKinds);
    }

    #endregion // DiagnosticAnalyzer
}