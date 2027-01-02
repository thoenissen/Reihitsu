using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5503ModuleAttributesMustFollowPlacementRulesCodeFixProvider))]
public class RH5503ModuleAttributesMustFollowPlacementRulesCodeFixProvider : TargetAttributePlacementCodeFixProviderBase
{
    #region TargetAttributePlacementCodeFixProviderBase

    /// <inheritdoc/>
    protected override string DiagnosticId => RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId;

    /// <inheritdoc/>
    protected override TargetAttributePlacementAnalyzerBase Analyzer => new RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer();

    /// <inheritdoc/>
    protected override string CodeFixTitle => CodeFixResources.RH5503Title;

    #endregion // TargetAttributePlacementCodeFixProviderBase
}