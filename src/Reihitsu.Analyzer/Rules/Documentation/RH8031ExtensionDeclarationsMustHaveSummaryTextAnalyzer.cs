using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8031: Extension declarations must have summary text
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8031ExtensionDeclarationsMustHaveSummaryTextAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8031";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8031ExtensionDeclarationsMustHaveSummaryTextAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze an extension declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ExtensionBlockDeclarationSyntax declaration)
        {
            return;
        }

        var documentation = ExtensionDocumentation.Get(declaration, context.SemanticModel, context.CancellationToken);
        var summaryNode = DirectDocumentationSyntaxChecker.GetDirectTags(declaration, "summary").FirstOrDefault();

        // Malformed documentation is reported on the keyword only, whatever its summary holds
        if (summaryNode != null
            && documentation.Documentation != null
            && DocumentationAnalysisUtilities.IsEmpty(summaryNode))
        {
            context.ReportDiagnostic(CreateDiagnostic(summaryNode.GetLocation()));
        }
        else if (documentation.IsDocumented == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(declaration.Keyword.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, SyntaxKind.ExtensionBlockDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}