using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5518FieldAttributeListsMustFollowShapeRulesCodeFixProvider))]
public class RH5518FieldAttributeListsMustFollowShapeRulesCodeFixProvider : TargetAttributeListShapeCodeFixProviderBase
{
    #region TargetAttributeListShapeCodeFixProviderBase

    /// <inheritdoc/>
    protected override string DiagnosticId => RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId;

    /// <inheritdoc/>
    protected override TargetAttributeListShapeAnalyzerBase Analyzer => new RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer();

    /// <inheritdoc/>
    protected override string CodeFixTitle => CodeFixResources.RH5518Title;

    #endregion // TargetAttributeListShapeCodeFixProviderBase
}