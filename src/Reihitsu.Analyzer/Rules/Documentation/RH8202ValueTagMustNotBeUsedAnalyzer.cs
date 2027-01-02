using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8202: The &lt;value&gt; tag must not be used
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8202ValueTagMustNotBeUsedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8202";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="RH8202ValueTagMustNotBeUsedAnalyzer"/> class
    /// </summary>
    public RH8202ValueTagMustNotBeUsedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a declaration and reports each of its <c>&lt;value&gt;</c> elements
    /// </summary>
    /// <param name="context">Analysis context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration)
        {
            return;
        }

        foreach (var valueNode in DirectDocumentationSyntaxChecker.GetDocumentationComments(declaration)
                                                                  .SelectMany(static comment => DirectDocumentationSyntaxChecker.GetDocumentingTags(comment,
                                                                                                                                                    "value")))
        {
            context.ReportDiagnostic(CreateDiagnostic(valueNode.GetLocation()));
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