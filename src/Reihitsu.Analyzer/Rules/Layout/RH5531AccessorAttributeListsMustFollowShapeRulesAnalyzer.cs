using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5531: Accessor attribute lists must follow shape rules
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer : TargetAttributeListShapeAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5531";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer()
        : base(DiagnosticId,
               AttributeTargets.Method,
               TargetAttributeListShapeMode.SplitLists)
    {
    }

    #endregion // Constructor

    #region AttributeTargetRuleAnalyzerBase

    /// <inheritdoc/>
    /// <remarks>
    /// On an inline auto-property, the lists of every target are in scope, because the target does not decide whether lists
    /// that could share brackets are reported there (RH5531-002)
    /// </remarks>
    protected internal override bool IsAttributeListInScope(AttributeListSyntax attributeList)
    {
        return attributeList.Parent is AccessorDeclarationSyntax
               && (base.IsAttributeListInScope(attributeList)
                   || AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor(attributeList));
    }

    #endregion // AttributeTargetRuleAnalyzerBase

    #region TargetAttributeListShapeAnalyzerBase

    /// <inheritdoc/>
    protected internal override TargetAttributeListShapeMode ResolveListShapeMode(AttributeListSyntax attributeList)
    {
        if (AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor(attributeList))
        {
            return TargetAttributeListShapeMode.MergedList;
        }

        return base.ResolveListShapeMode(attributeList);
    }

    #endregion // TargetAttributeListShapeAnalyzerBase
}