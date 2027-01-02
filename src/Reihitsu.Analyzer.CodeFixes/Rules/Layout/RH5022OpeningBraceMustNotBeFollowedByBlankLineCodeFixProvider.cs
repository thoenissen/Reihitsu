using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider))]
public class RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider : BlankLineSpanRemovalCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider()
        : base(RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, CodeFixResources.RH5022Title, removesRun: true)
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