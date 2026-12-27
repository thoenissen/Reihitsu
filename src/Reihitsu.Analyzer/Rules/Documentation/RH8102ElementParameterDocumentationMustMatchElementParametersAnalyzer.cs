using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8102: Element parameter documentation must match element parameters
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8102";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze the parameter descriptions of a declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration)
        {
            return;
        }

        var documentationComment = DirectDocumentationSyntaxChecker.GetDocumentationComment(declaration);
        var paramNodes = DirectDocumentationSyntaxChecker.GetDirectTags(documentationComment, "param");

        if (paramNodes.IsEmpty)
        {
            return;
        }

        var declaredNames = DocumentationAnalysisUtilities.GetDescribableParameterNames(declaration);

        foreach (var paramNode in DocumentationAnalysisUtilities.GetMismatchedElements(paramNodes, declaredNames))
        {
            context.ReportDiagnostic(CreateDiagnostic(paramNode.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, DocumentationAnalysisUtilities.DocumentationEntryKinds);
    }

    #endregion // DiagnosticAnalyzer
}