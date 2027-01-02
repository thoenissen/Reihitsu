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
/// Code fix provider for <see cref="RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider))]
public class RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider : CommentSafeSpanReplacementCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider()
        : base(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, CodeFixResources.RH6016Title)
    {
    }

    #endregion // Constructor

    #region CodeFixProvider

    /// <inheritdoc/>
    /// <remarks>
    /// The replacements of a conditional access's <c>?</c> and the <c>.</c> behind it share the gap between them, so the
    /// fixes are applied one after another, each registered on the code the fixes in front of it produced (SHARED-FIX-002)
    /// </remarks>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer());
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

        // Mirrors RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer: only a same-line side can carry the
        // flagged unwanted space, so the fix must never reach across a line break or into a side that touches a
        // comment (SHARED-SPACING-002).
        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

        return TryGetAdjacentGapRemoval(token, hasLeadingSpace, hasTrailingSpace, out guardSpan, out replacementSpan, out replacementText);
    }

    #endregion // CommentSafeSpanReplacementCodeFixProviderBase
}