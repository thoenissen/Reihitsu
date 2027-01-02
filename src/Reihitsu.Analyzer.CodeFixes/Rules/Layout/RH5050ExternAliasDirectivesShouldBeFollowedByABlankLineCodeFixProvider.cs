using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineCodeFixProvider))]
public class RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineCodeFixProvider : HeaderElementBlankLineCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineCodeFixProvider()
        : base(RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, CodeFixResources.RH5050Title)
    {
    }

    #endregion // Constructor
}