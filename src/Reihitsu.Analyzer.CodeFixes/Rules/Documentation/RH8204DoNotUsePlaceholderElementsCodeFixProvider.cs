using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Documentation;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Documentation;

/// <summary>
/// Code fix provider for <see cref="RH8204DoNotUsePlaceholderElementsAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH8204DoNotUsePlaceholderElementsCodeFixProvider))]
public class RH8204DoNotUsePlaceholderElementsCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnosticSpan">Diagnostic span</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, TextSpan diagnosticSpan, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var replacementText = text.ToString(GetContentSpan(root, diagnosticSpan));

        return document.WithText(text.Replace(diagnosticSpan, replacementText));
    }

    /// <summary>
    /// Gets the span of the content of a placeholder element, which is what the fix keeps of the element
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnosticSpan">Span of the placeholder element</param>
    /// <returns>The span between the tags, or an empty span if the element has no content</returns>
    /// <remarks>
    /// The analyzer reports the span of an <see cref="XmlElementSyntax"/> or an <see cref="XmlEmptyElementSyntax"/>, so
    /// the node found for that span is the element itself. The content of an element is everything in the source text
    /// between the end of the start tag and the start of the end tag, so its references, markup, white space and line
    /// endings stay exactly as the author wrote them; an empty element has no content
    /// </remarks>
    private static TextSpan GetContentSpan(SyntaxNode root, TextSpan diagnosticSpan)
    {
        var node = root?.FindNode(diagnosticSpan, findInsideTrivia: true, getInnermostNodeForTie: true);

        return node is XmlElementSyntax element
                   ? TextSpan.FromBounds(element.StartTag.Span.End, element.EndTag.Span.Start)
                   : new TextSpan(diagnosticSpan.Start, 0);
    }

    /// <summary>
    /// Determines whether removing the tags of a placeholder element joins two characters that are each a slash or an
    /// asterisk (RH8204-004)
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="text">Source text</param>
    /// <param name="diagnosticSpan">Span of the placeholder element</param>
    /// <returns><see langword="true"/> if two such characters are joined</returns>
    /// <remarks>
    /// Joined characters can end the documentation comment or make it an ordinary one. Which pairs are harmless is not
    /// decided here, because that would mean predicting how the compiler reads the remaining text
    /// </remarks>
    private static bool JoinsSlashesOrAsterisks(SyntaxNode root, SourceText text, TextSpan diagnosticSpan)
    {
        var contentSpan = GetContentSpan(root, diagnosticSpan);

        if (contentSpan.IsEmpty)
        {
            return IsSlashOrAsterisk(text, diagnosticSpan.Start - 1)
                   && IsSlashOrAsterisk(text, diagnosticSpan.End);
        }

        return (IsSlashOrAsterisk(text, diagnosticSpan.Start - 1) && IsSlashOrAsterisk(text, contentSpan.Start))
               || (IsSlashOrAsterisk(text, contentSpan.End - 1) && IsSlashOrAsterisk(text, diagnosticSpan.End));
    }

    /// <summary>
    /// Determines whether the character at the specified position is a slash or an asterisk
    /// </summary>
    /// <param name="text">Source text</param>
    /// <param name="position">Position of the character, which may be the end of the text</param>
    /// <returns><see langword="true"/> if a slash or an asterisk stands at the position</returns>
    private static bool IsSlashOrAsterisk(SourceText text, int position)
    {
        return position < text.Length
               && text[position] is '/' or '*';
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH8204DoNotUsePlaceholderElementsAnalyzer());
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

        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (DocumentationCommentCodeFixUtilities.CanRewriteElement(root, diagnostic.Location.SourceSpan) == false
                || JoinsSlashesOrAsterisks(root, text, diagnostic.Location.SourceSpan))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH8204Title,
                                                      token => ApplyCodeFixAsync(context.Document, diagnostic.Location.SourceSpan, token),
                                                      nameof(RH8204DoNotUsePlaceholderElementsCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}