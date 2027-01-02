using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.RegionFormatting.Utilities;

/// <summary>
/// The region phase's naming step. It pairs each <c>#region</c> with its <c>#endregion</c> and writes the text of both,
/// with no whitespace between the number sign and the keyword: a <c>#region</c> with a description as <c>#region</c>, one
/// space, and the trimmed description as written, with the matching <c>#endregion</c> comment; a region without a
/// description as the bare keyword, with the text behind its <c>#endregion</c> kept behind one space. It replaces only
/// directive trivia and never changes directive placement
/// </summary>
/// <remarks>
/// Unlike the layout steps around it, this one deliberately reaches directives inside a branch the
/// compiler skipped. RH7301 reports an <c>#endregion</c> there that does not repeat its description, so refusing
/// to name it would leave a diagnostic the formatter declines to fix. The layout steps have no such counterpart — the
/// blank-line rules stay silent inside disabled code — which is why they skip it instead. Where the line can be text of a
/// string in another build, this step skips it too, and RH7301 offers no fix there (FMT-PIPE-044, RH7301-006)
/// </remarks>
internal static class RegionNamingRewriter
{
    #region Methods

    /// <summary>
    /// Writes every paired region directive in its canonical form, with no whitespace between the number sign and the
    /// keyword (FMT-REGION-002, FMT-REGION-004, FMT-REGION-007): a described <c>#region</c> as <c>#region</c>, one
    /// space, and the trimmed description as written (FMT-REGION-007, FMT-REGION-008) with its <c>#endregion</c> comment
    /// (FMT-REGION-002); an undescribed <c>#region</c> as the bare keyword, and its <c>#endregion</c> as the bare keyword
    /// or the keyword, one space, and its trimmed text (FMT-REGION-004). A pair in an uncompiled branch stays as written when
    /// the lines of inactive directives are kept (FMT-PIPE-044)
    /// </summary>
    /// <param name="root">The syntax root</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated root</returns>
    public static SyntaxNode Rewrite(SyntaxNode root, bool keepsInactiveDirectives, CancellationToken cancellationToken)
    {
        var replacements = new Dictionary<SyntaxTrivia, SyntaxTrivia>();

        // The inclusion policy keeps cancellation responsive while the shared engine scans region directives and
        // still includes every region directive in pairing.
        var pairs = RegionDirectiveUtilities.GetRegionPairs(root,
                                                            _ =>
                                                            {
                                                                cancellationToken.ThrowIfCancellationRequested();

                                                                return true;
                                                            });

        foreach (var (region, endRegion) in pairs)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Both directives of a pair stand in the same branch
            if (keepsInactiveDirectives && SyntaxTriviaUtilities.IsInactiveDirective(region))
            {
                continue;
            }

            var regionDirective = WithoutWhitespaceAfterNumberSign((RegionDirectiveTriviaSyntax)region.GetStructure());
            var endRegionDirective = WithoutWhitespaceAfterNumberSign((EndRegionDirectiveTriviaSyntax)endRegion.GetStructure());
            var regionName = RegionDirectiveUtilities.GetRegionDescription(regionDirective);

            SyntaxTrivia canonicalRegion;
            SyntaxTrivia canonicalEndRegion;

            if (regionName.Length == 0)
            {
                canonicalRegion = BuildRegionTrivia(regionDirective, string.Empty);
                canonicalEndRegion = BuildUndescribedEndRegionTrivia(endRegionDirective);
            }
            else
            {
                canonicalRegion = BuildRegionTrivia(regionDirective, regionName);
                canonicalEndRegion = RegionDirectiveUtilities.CreateCanonicalEndRegionTrivia(endRegionDirective, regionName);
            }

            AddReplacementIfChanged(replacements, region, canonicalRegion);
            AddReplacementIfChanged(replacements, endRegion, canonicalEndRegion);
        }

        return replacements.Count > 0
                   ? root.ReplaceTrivia(replacements.Keys, (oldTrivia, _) => replacements[oldTrivia])
                   : root;
    }

    /// <summary>
    /// Records a replacement for a directive whose canonical text differs from its text, so a directive already in
    /// canonical form keeps its trivia
    /// </summary>
    /// <param name="replacements">The replacements collected so far</param>
    /// <param name="original">The directive trivia as it stands</param>
    /// <param name="canonical">The directive trivia in canonical form</param>
    private static void AddReplacementIfChanged(Dictionary<SyntaxTrivia, SyntaxTrivia> replacements, SyntaxTrivia original, SyntaxTrivia canonical)
    {
        if (original.ToFullString() != canonical.ToFullString())
        {
            replacements[original] = canonical;
        }
    }

    /// <summary>
    /// Returns the region directive without whitespace between its number sign and its keyword, so every line the
    /// naming step writes starts with <c>#region</c>
    /// </summary>
    /// <param name="directive">The region directive</param>
    /// <returns>The directive whose number sign carries no trailing trivia</returns>
    private static RegionDirectiveTriviaSyntax WithoutWhitespaceAfterNumberSign(RegionDirectiveTriviaSyntax directive)
    {
        return directive.WithHashToken(directive.HashToken.WithTrailingTrivia(SyntaxTriviaList.Empty));
    }

    /// <summary>
    /// Returns the endregion directive without whitespace between its number sign and its keyword, so every line the
    /// naming step writes starts with <c>#endregion</c>. The step strips the gap here rather than in
    /// <see cref="RegionDirectiveUtilities.CreateCanonicalEndRegionTrivia"/>, which RH7301's code fix shares and whose
    /// output keeps the gap
    /// </summary>
    /// <param name="directive">The endregion directive</param>
    /// <returns>The directive whose number sign carries no trailing trivia</returns>
    private static EndRegionDirectiveTriviaSyntax WithoutWhitespaceAfterNumberSign(EndRegionDirectiveTriviaSyntax directive)
    {
        return directive.WithHashToken(directive.HashToken.WithTrailingTrivia(SyntaxTriviaList.Empty));
    }

    /// <summary>
    /// Builds a replacement <c>#region</c> trivia: the keyword, one space, and the given name, or the bare keyword when
    /// the name is empty. Whitespace between the keyword and the name and behind the name is not written
    /// </summary>
    /// <param name="original">The original region directive</param>
    /// <param name="name">The region name, trimmed, or an empty string for a region without a description</param>
    /// <returns>The replacement trivia</returns>
    private static SyntaxTrivia BuildRegionTrivia(RegionDirectiveTriviaSyntax original, string name)
    {
        var cleanKeyword = original.RegionKeyword.WithTrailingTrivia(SyntaxTriviaList.Empty);
        var messageTrivia = name.Length == 0
                                ? SyntaxTriviaList.Empty
                                : SyntaxFactory.TriviaList(SyntaxFactory.PreprocessingMessage(" " + name));
        var newEndToken = original.EndOfDirectiveToken.WithLeadingTrivia(messageTrivia);
        var newDirective = original.WithRegionKeyword(cleanKeyword).WithEndOfDirectiveToken(newEndToken);

        return SyntaxFactory.Trivia(newDirective);
    }

    /// <summary>
    /// Builds a replacement <c>#endregion</c> trivia for a region without a description: the keyword, one space, and the
    /// text written behind the keyword, trimmed and otherwise kept as written, or the bare keyword when no text follows it
    /// </summary>
    /// <param name="original">The original endregion directive</param>
    /// <returns>The replacement trivia</returns>
    private static SyntaxTrivia BuildUndescribedEndRegionTrivia(EndRegionDirectiveTriviaSyntax original)
    {
        var text = RegionDirectiveUtilities.GetEndRegionText(original);
        var cleanKeyword = original.EndRegionKeyword.WithTrailingTrivia(SyntaxTriviaList.Empty);
        var messageTrivia = text.Length == 0
                                ? SyntaxTriviaList.Empty
                                : SyntaxFactory.TriviaList(SyntaxFactory.PreprocessingMessage(" " + text));
        var newEndToken = original.EndOfDirectiveToken.WithLeadingTrivia(messageTrivia);
        var newDirective = original.WithEndRegionKeyword(cleanKeyword).WithEndOfDirectiveToken(newEndToken);

        return SyntaxFactory.Trivia(newDirective);
    }

    #endregion // Methods
}