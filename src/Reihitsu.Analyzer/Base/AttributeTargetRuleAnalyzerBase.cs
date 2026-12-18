using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Common analyzer base for attribute-target rules
/// </summary>
public abstract class AttributeTargetRuleAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Fields

    /// <summary>
    /// Target analyzed by this rule
    /// </summary>
    private readonly AttributeTargets _target;

    #endregion // Fields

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
        _target = target;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the attribute list is in scope for this analyzer: it resolves to the rule's target and is none of
    /// a lambda's own lists, which no attribute-target rule checks, whatever their target (SHARED-ATTR-027)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="target">Resolved layout target (see <see cref="Reihitsu.Core.AttributeTargetUtilities.TryResolveLayoutTarget"/>)</param>
    /// <returns><see langword="true"/> when the attribute list should be analyzed</returns>
    protected virtual bool IsAttributeListInScope(AttributeListSyntax attributeList, AttributeTargets target)
    {
        return target == _target
               && AttributeTargetUtilities.IsLambdaAttributeList(attributeList) == false;
    }

    #endregion // Methods
}