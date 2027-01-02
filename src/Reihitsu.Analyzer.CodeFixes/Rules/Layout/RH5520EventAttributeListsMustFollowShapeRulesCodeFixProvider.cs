using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5520EventAttributeListsMustFollowShapeRulesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5520EventAttributeListsMustFollowShapeRulesCodeFixProvider))]
public class RH5520EventAttributeListsMustFollowShapeRulesCodeFixProvider : TargetAttributeListShapeCodeFixProviderBase
{
    #region TargetAttributeListShapeCodeFixProviderBase

    /// <inheritdoc/>
    protected override string DiagnosticId => RH5520EventAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId;

    /// <inheritdoc/>
    protected override TargetAttributeListShapeAnalyzerBase Analyzer => new RH5520EventAttributeListsMustFollowShapeRulesAnalyzer();

    /// <inheritdoc/>
    protected override string CodeFixTitle => CodeFixResources.RH5520Title;

    #endregion // TargetAttributeListShapeCodeFixProviderBase
}