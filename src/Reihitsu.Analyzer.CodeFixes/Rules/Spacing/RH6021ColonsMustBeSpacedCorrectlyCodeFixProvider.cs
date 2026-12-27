using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Spacing;

/// <summary>
/// Code fix provider for <see cref="RH6021ColonsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider))]
public class RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider : CommentSafeSpanReplacementCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider()
        : base(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, CodeFixResources.RH6021Title)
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
        var leadingGap = AdjacentTokenSpacingUtilities.GetWhitespaceRunInFront(token, sourceText);
        var trailingGap = AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind(token, sourceText);

        // Mirrors RH6021ColonsMustBeSpacedCorrectlyAnalyzer: a line-broken side and a side that touches a comment
        // already count as spaced, so the fix must never touch them - only the flagged side(s) may be rewritten.
        var (isLeadingSideSpaced, isTrailingSideSpaced) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);

        if (isLeadingSideSpaced && isTrailingSideSpaced)
        {
            guardSpan = replacementSpan = default;
            replacementText = string.Empty;

            return false;
        }

        if (isLeadingSideSpaced == false && isTrailingSideSpaced == false)
        {
            guardSpan = replacementSpan = TextSpan.FromBounds(leadingGap.Start, trailingGap.End);
            replacementText = " : ";
        }
        else if (isLeadingSideSpaced == false)
        {
            guardSpan = replacementSpan = leadingGap;
            replacementText = " ";
        }
        else
        {
            guardSpan = replacementSpan = trailingGap;
            replacementText = " ";
        }

        return true;
    }

    #endregion // CommentSafeSpanReplacementCodeFixProviderBase
}