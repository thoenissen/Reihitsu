using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Common analyzer base for attribute-target rules
/// </summary>
public abstract class AttributeTargetRuleAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="target">Target analyzed by this rule</param>
    protected AttributeTargetRuleAnalyzerBase(string diagnosticId,
                                              AttributeTargets target)
        : base(diagnosticId, DiagnosticCategory.Layout)
    {
        Target = target;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Target analyzed by this rule
    /// </summary>
    protected AttributeTargets Target { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Determines whether the attribute list is in scope for this rule: its layout target
    /// (<see cref="AttributeTargetUtilities.TryResolveLayoutTarget"/>) is the rule's target, and it is none of a lambda's own
    /// lists, which no attribute-target rule checks, whatever their target (SHARED-ATTR-027). The rule's code fix asks the
    /// same method
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when the rule checks the attribute list</returns>
    protected internal virtual bool IsAttributeListInScope(AttributeListSyntax attributeList)
    {
        return AttributeTargetUtilities.TryResolveLayoutTarget(attributeList, out var target)
               && target == Target
               && AttributeTargetUtilities.IsLambdaAttributeList(attributeList) == false;
    }

    #endregion // Methods
}