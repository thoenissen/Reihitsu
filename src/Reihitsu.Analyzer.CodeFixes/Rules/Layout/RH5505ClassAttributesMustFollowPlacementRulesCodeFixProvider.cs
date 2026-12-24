using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5505ClassAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider))]
public class RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider : TargetAttributePlacementCodeFixProviderBase
{
    #region TargetAttributePlacementCodeFixProviderBase

    /// <inheritdoc/>
    protected override string DiagnosticId => RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId;

    /// <inheritdoc/>
    protected override TargetAttributePlacementAnalyzerBase Analyzer => new RH5505ClassAttributesMustFollowPlacementRulesAnalyzer();

    /// <inheritdoc/>
    protected override string CodeFixTitle => CodeFixResources.RH5505Title;

    #endregion // TargetAttributePlacementCodeFixProviderBase
}