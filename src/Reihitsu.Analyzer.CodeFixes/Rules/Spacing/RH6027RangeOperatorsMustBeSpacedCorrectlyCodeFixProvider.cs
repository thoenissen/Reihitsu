using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Spacing;

/// <summary>
/// Code fix provider for <see cref="RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6027RangeOperatorsMustBeSpacedCorrectlyCodeFixProvider))]
public class RH6027RangeOperatorsMustBeSpacedCorrectlyCodeFixProvider : CommentSafeSpanReplacementCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6027RangeOperatorsMustBeSpacedCorrectlyCodeFixProvider()
        : base(RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, CodeFixResources.RH6027Title)
    {
    }

    #endregion // Constructor

    #region CommentSafeSpanReplacementCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool TryGetReplacement(SyntaxNode root,
                                              SourceText sourceText,
                                              TextSpan diagnosticSpan,
                                              out TextSpan guardSpan,
                                              out TextSpan replacementSpan,
                                              out string replacementText)
    {
        var token = root.FindToken(diagnosticSpan.Start);
        var (hasLeadingSpace, hasTrailingSpace) = token.Parent is RangeExpressionSyntax range
                                                      ? AdjacentTokenSpacingUtilities.DetermineRangeBoundSpacing(range, sourceText)
                                                      : default;

        return TryGetAdjacentGapRemoval(token, hasLeadingSpace, hasTrailingSpace, out guardSpan, out replacementSpan, out replacementText);
    }

    #endregion // CommentSafeSpanReplacementCodeFixProviderBase
}