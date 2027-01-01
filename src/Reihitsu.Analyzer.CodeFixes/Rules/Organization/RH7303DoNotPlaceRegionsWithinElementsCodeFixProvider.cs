using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Organization;

/// <summary>
/// Code fix provider for <see cref="RH7303DoNotPlaceRegionsWithinElementsAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider))]
public class RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the lines of each reported directive and its partner are removed, together with the blank
    /// lines the removal leaves at the edge of a body or of the file, or doubled (SHARED-FIX-007)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnostics">Diagnostics to correct</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          ImmutableArray<Diagnostic> diagnostics,
                                                          CancellationToken cancellationToken)
    {
        var syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (syntaxRoot == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var reportedPositions = new HashSet<int>(diagnostics.Select(static diagnostic => diagnostic.Location.SourceSpan.Start));
        var removedLines = new HashSet<int>();

        var reportedRegions = GetRemovableRegions(syntaxRoot, sourceText).Where(pair => reportedPositions.Contains(pair.Region.SpanStart)
                                                                                        || reportedPositions.Contains(pair.EndRegion.SpanStart));

        foreach (var (regionTrivia, endRegionTrivia) in reportedRegions)
        {
            removedLines.Add(sourceText.Lines.GetLineFromPosition(regionTrivia.SpanStart).LineNumber);
            removedLines.Add(sourceText.Lines.GetLineFromPosition(endRegionTrivia.SpanStart).LineNumber);
        }

        return document.WithText(RegionDirectiveBlankLineUtilities.RemoveDirectiveLines(syntaxRoot, sourceText, removedLines));
    }

    /// <summary>
    /// Gets the region pairs whose two lines the fix can remove. Both directives must lie inside an element, so both are
    /// reported: a partner between declarations stands where regions belong, and removing it would drop a directive the
    /// diagnostic is not about (RH7303-005). A pair is left out as well when nothing but lines of region directives separates a
    /// comment from the code behind its <c>#endregion</c>, which the comment would stand directly above (RH7303-006), or
    /// when one of its directives stands next to text the parser skips (SHARED-FIX-021)
    /// </summary>
    /// <param name="syntaxRoot">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The removable region pairs</returns>
    private static List<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> GetRemovableRegions(SyntaxNode syntaxRoot, SourceText sourceText)
    {
        var pairs = RegionDirectiveUtilities.GetRegionPairs(syntaxRoot, includeDirective: null);
        var insideDirectives = RegionDirectiveUtilities.GetDirectivesInsideElements(syntaxRoot, pairs);

        return pairs.Where(pair => insideDirectives.Contains(pair.Region)
                                   && insideDirectives.Contains(pair.EndRegion)
                                   && StandsNextToSkippedText(pair.Region) == false
                                   && StandsNextToSkippedText(pair.EndRegion) == false
                                   && WouldLeaveCommentAboveCode(sourceText, pair.EndRegion) == false)
                    .ToList();
    }

    /// <summary>
    /// Determines whether nothing but lines of region directives separates a comment from the code behind the region's
    /// <c>#endregion</c>, so the comment would stand directly above that code without them (RH7303-006)
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="endRegionTrivia">End-region directive trivia of the region</param>
    /// <returns><see langword="true"/> if the fix has to be withheld for the comment</returns>
    private static bool WouldLeaveCommentAboveCode(SourceText sourceText, SyntaxTrivia endRegionTrivia)
    {
        var (firstDirective, lastDirective) = RegionDirectiveBlankLineUtilities.GetAdjacentRegionDirectives(endRegionTrivia);

        return RegionDirectiveBlankLineUtilities.WouldRemovalLeaveCommentAboveCode(sourceText, firstDirective, lastDirective);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // Which blank lines and line breaks several removals leave is known only for all of them together, so one removal takes
        // the lines of every region (SHARED-FIX-002, SHARED-FIX-007)
        return CreateFixAllProvider(static (context, document, diagnostics) => ApplyCodeFixAsync(document, diagnostics, context.CancellationToken));
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var syntaxRoot = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (syntaxRoot == null)
        {
            return;
        }

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        var removablePositions = new HashSet<int>(GetRemovableRegions(syntaxRoot, sourceText).SelectMany(static pair => new[]
                                                                                                                        {
                                                                                                                            pair.Region.SpanStart,
                                                                                                                            pair.EndRegion.SpanStart
                                                                                                                        }));

        foreach (var diagnostic in context.Diagnostics.Where(diagnostic => removablePositions.Contains(diagnostic.Location.SourceSpan.Start)))
        {
            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH7303Title,
                                                      token => ApplyCodeFixAsync(context.Document, [diagnostic], token),
                                                      nameof(RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}