using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineCodeFixProvider))]
public class RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineCodeFixProvider : HeaderElementBlankLineCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineCodeFixProvider()
        : base(RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, CodeFixResources.RH5052Title)
    {
    }

    #endregion // Constructor
}