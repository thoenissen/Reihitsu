using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8109: Generic type parameter documentation must match type parameters
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8109";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze the type parameter descriptions of a declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration)
        {
            return;
        }

        var documentationComment = DirectDocumentationSyntaxChecker.GetDocumentationComment(declaration);
        var typeParameterNodes = DirectDocumentationSyntaxChecker.GetDirectTags(documentationComment, "typeparam");

        if (typeParameterNodes.IsEmpty)
        {
            return;
        }

        var declaredNames = DocumentationAnalysisUtilities.GetTypeParameters(declaration)
                                                          .Select(obj => obj.Identifier.ValueText)
                                                          .ToImmutableArray();

        foreach (var typeParameterNode in DocumentationAnalysisUtilities.GetMismatchedElements(typeParameterNodes, declaredNames))
        {
            context.ReportDiagnostic(CreateDiagnostic(typeParameterNode.GetLocation()));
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