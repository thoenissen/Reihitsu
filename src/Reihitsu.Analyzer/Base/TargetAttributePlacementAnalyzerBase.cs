using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Base analyzer for attribute placement rules by <see cref="AttributeTargets"/>
/// </summary>
public abstract class TargetAttributePlacementAnalyzerBase : AttributeTargetRuleAnalyzerBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="target">Target analyzed by this rule</param>
    /// <param name="placementMode">Placement mode</param>
    protected TargetAttributePlacementAnalyzerBase(string diagnosticId,
                                                   AttributeTargets target,
                                                   TargetAttributePlacementMode placementMode)
        : base(diagnosticId, target)
    {
        PlacementMode = placementMode;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Placement the rule requires, which its code fix writes
    /// </summary>
    internal TargetAttributePlacementMode PlacementMode { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Analyzes an attribute list. A list that has to stand on its own line is not reported inside an interpolation that
    /// cannot hold a line break, because the token after it cannot start a new line there (SHARED-ATTR-024)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAttributeList(SyntaxNodeAnalysisContext context)
    {
        var attributeList = (AttributeListSyntax)context.Node;

        if (IsAttributeListInScope(attributeList) == false
            || AttributeTargetUtilities.TryGetTokenAfterAttributeList(attributeList, out var tokenAfter) == false)
        {
            return;
        }

        var closeLine = attributeList.GetLocation().GetLineSpan().EndLinePosition.Line;
        var nextLine = tokenAfter.GetLocation().GetLineSpan().StartLinePosition.Line;
        var hasViolation = PlacementMode == TargetAttributePlacementMode.SeparateLine
                               ? closeLine == nextLine
                                 && StringInterpolationUtilities.IsInsideSingleLineInterpolation(attributeList) == false
                               : closeLine != nextLine;

        // Both placements rewrite the gap between the closing bracket and the member token, so the code fix refuses
        // it whenever it carries unjoinable trivia — separate-line placement no less than single-line. Reporting
        // here would leave a diagnostic that no fix can clear
        var isBlockedByGapTrivia = SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(attributeList.CloseBracketToken, tokenAfter);

        if (hasViolation && isBlockedByGapTrivia == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(attributeList.GetLocation()));
        }
    }

    #endregion // Methods

    #region AttributeTargetRuleAnalyzerBase

    /// <inheritdoc/>
    /// <remarks>
    /// The formatter keeps every attribute list of an inline auto-property accessor on the property's line, whatever its
    /// explicit target, so no placement is required there (SHARED-ATTR-006)
    /// </remarks>
    protected internal override bool IsAttributeListInScope(AttributeListSyntax attributeList)
    {
        return base.IsAttributeListInScope(attributeList)
               && AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor(attributeList) == false;
    }

    #endregion // AttributeTargetRuleAnalyzerBase

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnAttributeList, Microsoft.CodeAnalysis.CSharp.SyntaxKind.AttributeList);
    }

    #endregion // DiagnosticAnalyzer
}