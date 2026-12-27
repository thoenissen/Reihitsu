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
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Spacing;

/// <summary>
/// Code fix provider for <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/>. It inserts the missing spaces into the text
/// and lays out no code, so it does not depend on what the formatter supports
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6025CommentsMustNotTouchCodeCodeFixProvider))]
public class RH6025CommentsMustNotTouchCodeCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="insertions">The spaces to insert</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, IEnumerable<TextChange> insertions, CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return document.WithText(sourceText.WithChanges(insertions));
    }

    /// <summary>
    /// Gets the insertion of one space on each side of a comment on which the space is missing
    /// </summary>
    /// <param name="comment">The reported comment</param>
    /// <returns>The insertions in the order of the text</returns>
    private static List<TextChange> GetInsertions(SyntaxTrivia comment)
    {
        var insertions = new List<TextChange>();
        var (isMissingInFront, isMissingBehind) = CommentTouchUtilities.GetMissingSpaces(comment);

        if (isMissingInFront)
        {
            insertions.Add(new TextChange(new TextSpan(comment.FullSpan.Start, 0), " "));
        }

        if (isMissingBehind)
        {
            insertions.Add(new TextChange(new TextSpan(comment.FullSpan.End, 0), " "));
        }

        return insertions;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool IsWithheldForCommentsOnChangedLines => false;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            var comment = SyntaxTriviaUtilities.FindTrivia(root, diagnostic.Location.SourceSpan.Start);

            if (SyntaxTriviaUtilities.IsCommentTrivia(comment) == false)
            {
                continue;
            }

            var insertions = GetInsertions(comment);

            if (insertions.Count == 0)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH6025Title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document, insertions, cancellationToken),
                                                      nameof(RH6025CommentsMustNotTouchCodeCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}