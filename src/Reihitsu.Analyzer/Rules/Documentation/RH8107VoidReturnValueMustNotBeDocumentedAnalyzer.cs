using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8107: Void return value must not be documented
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8107VoidReturnValueMustNotBeDocumentedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8107";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8107VoidReturnValueMustNotBeDocumentedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a declaration with a void return type and reports each of its <c>&lt;returns&gt;</c> elements
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration
            || DocumentationAnalysisUtilities.IsVoidReturnType(declaration) == false)
        {
            return;
        }

        foreach (var returnsNode in DirectDocumentationSyntaxChecker.GetDocumentationComments(declaration)
                                                                    .SelectMany(static comment => DirectDocumentationSyntaxChecker.GetDocumentingTags(comment,
                                                                                                                                                      "returns")))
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