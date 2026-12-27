using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5519EventAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5519EventAttributesMustFollowPlacementRulesCodeFixProvider))]
public class RH5519EventAttributesMustFollowPlacementRulesCodeFixProvider : TargetAttributePlacementCodeFixProviderBase
{
    #region TargetAttributePlacementCodeFixProviderBase

    /// <inheritdoc/>
    protected override string DiagnosticId => RH5519EventAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId;

    /// <inheritdoc/>
    protected override TargetAttributePlacementAnalyzerBase Analyzer => new RH5519EventAttributesMustFollowPlacementRulesAnalyzer();

    /// <inheritdoc/>
    protected override string CodeFixTitle => CodeFixResources.RH5519Title;

    #endregion // TargetAttributePlacementCodeFixProviderBase
}