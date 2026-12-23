using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8106: Element return value documentation must have text
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8106ElementReturnValueDocumentationMustHaveTextAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8106";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8106ElementReturnValueDocumentationMustHaveTextAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze a declaration with a return value
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        // The returns elements of a void member have to be removed, not filled in, so RH8107 alone judges them
        if (context.Node is not MemberDeclarationSyntax declaration
            || DocumentationAnalysisUtilities.IsVoidReturnType(declaration))
        {
            return;
        }

        var documentationComment = DirectDocumentationSyntaxChecker.GetDocumentationComment(declaration);

        if (documentationComment == null)
        {
            return;
        }

        // Each top-level returns element is judged on its own, whatever its position among the others
        foreach (var returnsNode in DirectDocumentationSyntaxChecker.GetDirectTags(documentationComment, "returns")
                                                                    .Where(DocumentationAnalysisUtilities.IsEmpty))
        {
            context.ReportDiagnostic(CreateDiagnostic(returnsNode.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, DocumentationAnalysisUtilities.ReturnValueOwnerKinds);
    }

    #endregion // DiagnosticAnalyzer
}