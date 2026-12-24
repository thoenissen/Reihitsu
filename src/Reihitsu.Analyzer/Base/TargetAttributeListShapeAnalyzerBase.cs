using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Base analyzer for attribute list-shape rules by <see cref="AttributeTargets"/>
/// </summary>
public abstract class TargetAttributeListShapeAnalyzerBase : AttributeTargetRuleAnalyzerBase
{
    #region Fields

    /// <summary>
    /// List-shape policy
    /// </summary>
    private readonly TargetAttributeListShapeMode _listShapeMode;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="target">Target analyzed by this rule</param>
    /// <param name="listShapeMode">List-shape mode</param>
    protected TargetAttributeListShapeAnalyzerBase(string diagnosticId,
                                                   AttributeTargets target,
                                                   TargetAttributeListShapeMode listShapeMode)
        : base(diagnosticId, target)
    {
        _listShapeMode = listShapeMode;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the lists that a rule requiring one list per target merges with an attribute list in its scope: every list of its
    /// owner that names the same target (SHARED-ATTR-015). The scope and the required shape depend on the owner and the
    /// target alone, so the rule checks all of them alike
    /// </summary>
    /// <param name="owner">Owner of the attribute list, also in a rewritten form that no longer holds this list</param>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>The lists in document order, or none when the attribute list names no target</returns>
    internal static AttributeListSyntax[] GetMergeGroup(SyntaxNode owner, AttributeListSyntax attributeList)
    {
        return AttributeTargetUtilities.GetAttributeLists(owner)
                                       .Where(list => AttributeTargetUtilities.HaveSameTarget(attributeList, list))
                                       .ToArray();
    }

    /// <summary>
    /// Resolves the list shape the rule requires of an attribute list in its scope, which its code fix writes
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>Effective list-shape mode</returns>
    protected internal virtual TargetAttributeListShapeMode ResolveListShapeMode(AttributeListSyntax attributeList)
    {
        return _listShapeMode;
    }

    /// <summary>
    /// Analyzes an attribute list
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAttributeList(SyntaxNodeAnalysisContext context)
    {
        var attributeList = (AttributeListSyntax)context.Node;

        if (IsAttributeListInScope(attributeList) == false)
        {
            return;
        }

        if (ResolveListShapeMode(attributeList) == TargetAttributeListShapeMode.SplitLists)
        {
            // The attributes are judged as the analyzed build compiles them; a conditional directive in the list does not
            // keep it from being reported, and the fix withholds itself there (SHARED-ATTR-019, SHARED-DIAG-008)
            if (attributeList.Attributes.Count > 1)
            {
                context.ReportDiagnostic(CreateDiagnostic(attributeList.GetLocation()));
            }

            return;
        }

        // Only lists of the same target can be merged, so a sibling of another target neither makes this list a
        // duplicate nor becomes the group's first list
        var mergeGroup = GetMergeGroup(attributeList.Parent, attributeList);

        // The lists are judged as the analyzed build compiles them; a conditional directive between the first list of the
        // target and this one does not keep it from being reported, and the fix withholds itself there (SHARED-ATTR-020,
        // SHARED-DIAG-008)
        if (mergeGroup.Length > 1
            && ReferenceEquals(attributeList, mergeGroup[0]) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(attributeList.GetLocation()));
        }
    }

    #endregion // Methods

    #region AttributeTargetRuleAnalyzerBase

    /// <inheritdoc/>
    /// <remarks>
    /// The formatter keeps the lists of an inline auto-property accessor merged on the property's line, whatever their
    /// explicit target, so a split is never required there (SHARED-ATTR-014)
    /// </remarks>
    protected internal override bool IsAttributeListInScope(AttributeListSyntax attributeList)
    {
        return base.IsAttributeListInScope(attributeList)
               && (ResolveListShapeMode(attributeList) == TargetAttributeListShapeMode.MergedList
                   || AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor(attributeList) == false);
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