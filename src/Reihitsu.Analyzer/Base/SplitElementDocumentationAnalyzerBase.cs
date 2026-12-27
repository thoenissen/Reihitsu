using System.Collections.Immutable;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Shared base class for the split declaration documentation analyzers
/// </summary>
public abstract class SplitElementDocumentationAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Fields

    /// <summary>
    /// Accessibility group enforced by the derived analyzer
    /// </summary>
    private readonly DocumentationAccessibilityGroup _accessibilityGroup;

    /// <summary>
    /// Syntax kinds handled by the derived analyzer
    /// </summary>
    private readonly ImmutableArray<SyntaxKind> _syntaxKinds;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="SplitElementDocumentationAnalyzerBase"/> class
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="accessibilityGroup">Accessibility group</param>
    /// <param name="syntaxKinds">Syntax kinds to analyze</param>
    protected SplitElementDocumentationAnalyzerBase(string diagnosticId,
                                                    DocumentationAccessibilityGroup accessibilityGroup,
                                                    params SyntaxKind[] syntaxKinds)
        : base(diagnosticId, DiagnosticCategory.Documentation)
    {
        _accessibilityGroup = accessibilityGroup;
        _syntaxKinds = [.. syntaxKinds];
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a declaration
    /// </summary>
    /// <param name="context">Analysis context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration
            || DocumentationAnalysisUtilities.NeedsDocumentation(declaration) == false
            || DocumentationAnalysisUtilities.IsUnjudgedUnion(declaration, context.SemanticModel, context.CancellationToken)
            || DocumentationAnalysisUtilities.MatchesAccessibilityGroup(declaration,
                                                                        _accessibilityGroup,
                                                                        context.SemanticModel,
                                                                        context.CancellationToken) == false
            || DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        // An undocumented partial type is reported on one of its parts only (SHARED-DOC-025)
        if (PartialTypeDocumentation.Get(declaration, context.SemanticModel, context.CancellationToken) is { } partialType
            && PartialMemberUtilities.IsSameDeclaration(partialType.PartWithoutSummary, declaration) == false)
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(DocumentationAnalysisUtilities.GetDiagnosticLocation(declaration)));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, _syntaxKinds);
    }

    #endregion // DiagnosticAnalyzer
}