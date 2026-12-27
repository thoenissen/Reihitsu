using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Base class for analyzers that validate region descriptions. A name that a grouping rule prescribes is never reported
/// </summary>
public abstract class RegionDescriptionAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="category">Category</param>
    private protected RegionDescriptionAnalyzerBase(string diagnosticId, DiagnosticCategory category)
        : base(diagnosticId, category)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the specified description violates the rule
    /// </summary>
    /// <param name="description">Description to inspect</param>
    /// <returns><see langword="true"/> if the description violates the rule</returns>
    protected abstract bool IsInvalidDescription(string description);

    /// <summary>
    /// Reports a directive whose description violates the rule and is not a prescribed region name (SHARED-REGGROUP-007,
    /// SHARED-REGGROUP-008)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="directive">Region or endregion directive</param>
    /// <param name="description">Description of the directive</param>
    private void AnalyzeDescription(SyntaxNodeAnalysisContext context, DirectiveTriviaSyntax directive, string description)
    {
        if (IsInvalidDescription(description)
            && PrescribedRegionNameUtilities.IsPrescribedInAnyBranch(directive,
                                                                     description,
                                                                     context.SemanticModel,
                                                                     context.CancellationToken) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(directive.GetLocation()));
        }
    }

    /// <summary>
    /// Analyzes endregion directives
    /// </summary>
    /// <param name="context">Context</param>
    private void OnEndRegion(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is EndRegionDirectiveTriviaSyntax node)
        {
            AnalyzeDescription(context, node, RegionDirectiveUtilities.GetEndRegionDescription(node));
        }
    }

    /// <summary>
    /// Analyzes region directives
    /// </summary>
    /// <param name="context">Context</param>
    private void OnRegion(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is RegionDirectiveTriviaSyntax node)
        {
            AnalyzeDescription(context, node, RegionDirectiveUtilities.GetRegionDescription(node));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterStructuredTriviaAction(OnRegion, SyntaxKind.RegionDirectiveTrivia);
        context.RegisterStructuredTriviaAction(OnEndRegion, SyntaxKind.EndRegionDirectiveTrivia);
    }

    #endregion // DiagnosticAnalyzer
}