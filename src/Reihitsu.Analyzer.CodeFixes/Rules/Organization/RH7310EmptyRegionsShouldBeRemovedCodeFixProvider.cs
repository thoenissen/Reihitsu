using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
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
    /// Applies the code fix: the lines from the <c>#region</c> through its <c>#endregion</c> are removed, together with
    /// the blank lines the removal leaves at the edge of a body or doubled (SHARED-FIX-007)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="regionTrivia">Region directive trivia</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, SyntaxTrivia regionTrivia, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null
            || RegionDirectiveUtilities.TryFindMatchingDirective(root, regionTrivia, out var endRegionTrivia) == false)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var regionLineNumber = sourceText.Lines.GetLineFromPosition(regionTrivia.SpanStart).LineNumber;
        var endRegionLineNumber = sourceText.Lines.GetLineFromPosition(endRegionTrivia.SpanStart).LineNumber;
        var removedLines = new HashSet<int>();

        for (var lineNumber = regionLineNumber; lineNumber <= endRegionLineNumber; lineNumber++)
        {
            removedLines.Add(lineNumber);
        }

        var updatedText = RegionDirectiveBlankLineUtilities.RemoveDirectiveLines(root, sourceText, removedLines);

        return document.WithText(updatedText);
    }

    /// <summary>
    /// Determines whether removing the region would leave a comment directly above other code (RH7310-005): a comment starts
    /// the line directly above the <c>#region</c>, with no blank line between them, and the line directly below the
    /// <c>#endregion</c> holds more than whitespace and does not start with a closing brace. A closing brace there is the
    /// one that encloses the region, and a comment left directly above it describes no other code
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="regionTrivia">Region directive trivia</param>
    /// <param name="endRegionTrivia">The matching end-region directive trivia</param>
    /// <returns><see langword="true"/> if the removal would move a comment onto other code; otherwise, <see langword="false"/></returns>
    private static bool WouldLeaveCommentAboveCode(SourceText sourceText, SyntaxTrivia regionTrivia, SyntaxTrivia endRegionTrivia)
    {
        var endRegionLineNumber = sourceText.Lines.GetLineFromPosition(endRegionTrivia.SpanStart).LineNumber;

        if (endRegionLineNumber + 1 >= sourceText.Lines.Count)
        {
            return false;
        }

        var followingLine = sourceText.ToString(sourceText.Lines[endRegionLineNumber + 1].Span).TrimStart();

        if (followingLine.Length == 0
            || followingLine[0] == '}')
        {
            return false;
        }

        return StartsLineDirectlyBelowComment(regionTrivia);
    }

    /// <summary>
    /// Determines whether a comment starts the line directly above a directive, read from the leading trivia that holds the
    /// directive: only whitespace stands in front of the directive on its line, and the line above holds nothing but a
    /// comment behind its indentation, with no blank line between them. A comment behind code on the line above belongs to
    /// the trailing trivia of the code's token, so it does not count
    /// </summary>
    /// <param name="directiveTrivia">The directive trivia</param>
    /// <returns><see langword="true"/> if a comment starts the line directly above the directive; otherwise, <see langword="false"/></returns>
    private static bool StartsLineDirectlyBelowComment(SyntaxTrivia directiveTrivia)
    {
        var leadingTrivia = directiveTrivia.Token.LeadingTrivia;
        var triviaIndex = SkipWhitespaceBackward(leadingTrivia, leadingTrivia.IndexOf(directiveTrivia) - 1);
        var lineBreakIndex = -1;

        // A comment ends its line with a separate line break, except a single-line documentation comment, which carries
        // that line break in its own text
        if (triviaIndex >= 0
            && leadingTrivia[triviaIndex].IsKind(SyntaxKind.EndOfLineTrivia))
        {
            lineBreakIndex = triviaIndex;
            triviaIndex = SkipWhitespaceBackward(leadingTrivia, triviaIndex - 1);
        }

        if (triviaIndex < 0
            || SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia[triviaIndex]) == false
            || SyntaxTriviaUtilities.EndsWithLineBreak(leadingTrivia[triviaIndex]) == (lineBreakIndex >= 0))
        {
            return false;
        }

        triviaIndex = SkipWhitespaceBackward(leadingTrivia, triviaIndex - 1);

        return triviaIndex < 0
               || SyntaxTriviaUtilities.EndsLine(leadingTrivia[triviaIndex]);
    }

    /// <summary>
    /// Moves backward over whitespace trivia
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="triviaIndex">The index to start at</param>
    /// <returns>The index of the nearest trivia at or in front of <paramref name="triviaIndex"/> that is not whitespace, or a negative value</returns>
    private static int SkipWhitespaceBackward(SyntaxTriviaList triviaList, int triviaIndex)
    {
        while (triviaIndex >= 0
               && triviaList[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            triviaIndex--;
        }

        return triviaIndex;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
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

        foreach (var diagnostic in context.Diagnostics)
        {
            var regionTrivia = root.FindTrivia(diagnostic.Location.SourceSpan.Start);

            if (regionTrivia.IsKind(SyntaxKind.RegionDirectiveTrivia)
                && RegionDirectiveUtilities.TryFindMatchingDirective(root, regionTrivia, out var endRegionTrivia)
                && WouldLeaveCommentAboveCode(sourceText, regionTrivia, endRegionTrivia) == false)
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH7310Title,
                                                          token => ApplyCodeFixAsync(context.Document, regionTrivia, token),
                                                          nameof(RH7310EmptyRegionsShouldBeRemovedCodeFixProvider)),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}