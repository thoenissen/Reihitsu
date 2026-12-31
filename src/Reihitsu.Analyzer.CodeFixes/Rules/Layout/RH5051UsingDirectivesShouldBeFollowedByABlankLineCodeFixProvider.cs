using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider))]
public class RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider : HeaderElementBlankLineCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider()
        : base(RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, CodeFixResources.RH5051Title)
    {
    }

    #endregion // Constructor
}