using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Spacing;

/// <summary>
/// Code fix provider for <see cref="RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider))]
public class RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider : CommentSafeSpanReplacementCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider()
        : base(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, CodeFixResources.RH6009Title)
    {
    }

    #endregion // Constructor

    #region CodeFixProvider

    /// <inheritdoc/>
    /// <remarks>
    /// Two adjacent braces share the gap between them, and each fix alone writes the space it lacks, so the fixes are applied
    /// one after another, each registered on the code the fixes in front of it produced (SHARED-FIX-002)
    /// </remarks>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer());
    }

    #endregion // CodeFixProvider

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

        // The analyzer's own decision tells which sides lack a space, so the fix writes only the reported ones, and none into
        // a gap that the fix of an adjacent brace has already corrected
        var (isMissingInFront, isMissingBehind) = AdjacentTokenSpacingUtilities.DetermineMissingOpeningBraceSpaces(token, sourceText);

        var spaceInFront = isMissingInFront ? " " : string.Empty;
        var spaceBehind = isMissingBehind ? " " : string.Empty;

        guardSpan = replacementSpan = token.Span;
        replacementText = $"{spaceInFront}{token.Text}{spaceBehind}";

        return isMissingInFront || isMissingBehind;
    }

    #endregion // CommentSafeSpanReplacementCodeFixProviderBase
}