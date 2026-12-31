using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineCodeFixProvider))]
public class RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineCodeFixProvider : HeaderElementBlankLineCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineCodeFixProvider()
        : base(RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, CodeFixResources.RH5053Title)
    {
    }

    #endregion // Constructor
}