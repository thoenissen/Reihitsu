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
/// Code fix provider for <see cref="RH7310EmptyRegionsShouldBeRemovedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH7310EmptyRegionsShouldBeRemovedCodeFixProvider))]
public class RH7310EmptyRegionsShouldBeRemovedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the lines from each reported <c>#region</c> through its <c>#endregion</c> are removed, together with
    /// the blank lines the removal leaves at the edge of a body or of the file, or doubled (SHARED-FIX-007)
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

        foreach (var (regionTrivia, endRegionTrivia) in GetRemovableRegions(syntaxRoot, sourceText))
        {
            if (reportedPositions.Contains(regionTrivia.SpanStart) == false)
            {
                continue;
            }

            var regionLineNumber = sourceText.Lines.GetLineFromPosition(regionTrivia.SpanStart).LineNumber;
            var endRegionLineNumber = sourceText.Lines.GetLineFromPosition(endRegionTrivia.SpanStart).LineNumber;

            removedLines.UnionWith(Enumerable.Range(regionLineNumber, endRegionLineNumber - regionLineNumber + 1));
        }

        return document.WithText(RegionDirectiveBlankLineUtilities.RemoveDirectiveLines(syntaxRoot, sourceText, removedLines));
    }

    /// <summary>
    /// Gets the region pairs whose lines the fix can remove when the pair is reported: a pair is left out when a comment above it
    /// would stand directly above the code below it afterwards (RH7310-005)
    /// </summary>
    /// <param name="syntaxRoot">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The removable region pairs</returns>
    private static IEnumerable<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> GetRemovableRegions(SyntaxNode syntaxRoot, SourceText sourceText)
    {
        return RegionDirectiveUtilities.GetRegionPairs(syntaxRoot, includeDirective: null)
                                       .Where(pair => RegionDirectiveBlankLineUtilities.WouldRemovalLeaveCommentAboveCode(sourceText,
                                                                                                                          pair.Region,
                                                                                                                          pair.EndRegion) == false);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId];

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
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        var removablePositions = new HashSet<int>(GetRemovableRegions(root, sourceText).Select(static pair => pair.Region.SpanStart));

        foreach (var diagnostic in context.Diagnostics)
        {
            if (removablePositions.Contains(diagnostic.Location.SourceSpan.Start))
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH7310Title,
                                                          token => ApplyCodeFixAsync(context.Document, [diagnostic], token),
                                                          nameof(RH7310EmptyRegionsShouldBeRemovedCodeFixProvider)),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}