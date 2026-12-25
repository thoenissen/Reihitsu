using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Documentation;

/// <summary>
/// Code fix provider for <see cref="RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider))]
public class RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider : BlankLineSpanRemovalCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider()
        : base(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, CodeFixResources.RH8302Title, removesRun: false)
    {
    }

    #endregion // Constructor

    #region WhitespaceSpanRemovalCodeFixProviderBase

    /// <inheritdoc/>
    private protected override bool CanOfferFix(SyntaxNode root, TextSpan diagnosticSpan)
    {
        return FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective(root, diagnosticSpan.Start, diagnosticSpan.Start) == false;
    }

    #endregion // WhitespaceSpanRemovalCodeFixProviderBase
}