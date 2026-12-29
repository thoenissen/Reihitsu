using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8101: Element parameters must be documented
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8101ElementParametersMustBeDocumentedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8101";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8101ElementParametersMustBeDocumentedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze a parameter-bearing declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration
            || DocumentationAnalysisUtilities.NeedsDocumentation(declaration) == false)
        {
            return;
        }

        var parameters = DocumentationAnalysisUtilities.GetParameters(declaration);

        if (parameters.IsDefaultOrEmpty
            || DirectDocumentationSyntaxChecker.HasDocumentationComment(declaration) == false
            || PartialTypeDocumentation.IsInMarkedPart(declaration, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        // The parameters of a primary constructor are judged by the documentation of all parts of a partial type, except for
        // the parts in generated code whose XML is malformed
        var expandedDocumentation = PartialTypeDocumentation.GetParameterDocumentation(declaration,
                                                                                       context.SemanticModel,
                                                                                       context.CancellationToken);

        if (XmlDocumentationExpander.HasInheritdoc(expandedDocumentation))
        {
            return;
        }

        var documentedParameterNames = XmlDocumentationExpander.GetDescribedNames(expandedDocumentation, "param");

        // The __arglist of a parameter list is a keyword, which no param element can name
        foreach (var parameter in parameters.Where(parameter => parameter.Identifier.IsKind(SyntaxKind.IdentifierToken)
                                                                && documentedParameterNames.Contains(parameter.Identifier.ValueText) == false))
        {
            context.ReportDiagnostic(CreateDiagnostic(parameter.Identifier.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, DocumentationAnalysisUtilities.ParameterOwnerKinds);
    }

    #endregion // DiagnosticAnalyzer
}