using System.Collections.Immutable;
using System.Composition;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Documentation;

/// <summary>
/// Code fix provider for <see cref="RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider))]
public class RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Whether a syntax tree holds a conditional directive, computed once per tree: the batch Fix All registers once per diagnostic
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, StrongBox<bool>> _conditionalDirectiveVerdicts = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="documentationComment">Documentation comment, parsed with documentation comments from the document's text</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          DocumentationCommentTriviaSyntax documentationComment,
                                                          CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var triviaSpan = documentationComment.ParentTrivia.FullSpan;
        var currentCommentText = text.ToString(triviaSpan);

        // A deterministic single-pass scan over the C# line-terminator set. The pattern it replaced anchored on
        // (?m)^, which .NET resolves against the line feed alone, so a comment separated by a carriage return,
        // U+0085, U+2028 or U+2029 kept its remaining exteriors and one application left the comment half // and
        // half ///. It also carried a wall-clock match timeout, which made success depend on process scheduling
        var updatedCommentText = DocumentationCommentUtilities.ConvertDocumentationExteriorsToComments(currentCommentText, cancellationToken);

        return document.WithText(text.Replace(triviaSpan, updatedCommentText));
    }

    /// <summary>
    /// Determines whether a line of the comment has a byte order mark (U+FEFF) or a substitute character (U+001A) in
    /// front of its <c>///</c>. The lexer reads both as white space, so the line belongs to the comment and is reported,
    /// but the conversion does not, so it would leave that line a <c>///</c> line
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if such a character stands in front of the <c>///</c> of a line</returns>
    private static bool HasStrayCharacterInFrontOfExterior(DocumentationCommentTriviaSyntax documentationComment, SourceText sourceText)
    {
        var commentStart = documentationComment.ParentTrivia.FullSpan.Start;
        var firstLine = sourceText.Lines.GetLineFromPosition(commentStart);

        return ContainsStrayCharacter(sourceText.ToString(TextSpan.FromBounds(firstLine.Start, commentStart)))
               || documentationComment.DescendantTrivia()
                                      .Any(static obj => obj.IsKind(SyntaxKind.DocumentationCommentExteriorTrivia)
                                                         && ContainsStrayCharacter(obj.ToString()));
    }

    /// <summary>
    /// Determines whether the text holds a byte order mark (U+FEFF) or a substitute character (U+001A)
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns><see langword="true"/> if the text holds one of the characters</returns>
    private static bool ContainsStrayCharacter(string text)
    {
        return text.IndexOf('\uFEFF') >= 0
               || text.IndexOf('\u001A') >= 0;
    }

    /// <summary>
    /// Determines whether a syntax tree holds a conditional directive, reusing the verdict for a tree that was asked before.
    /// The search does not recurse, because an expression can nest deeper than the stack allows
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the tree holds a conditional directive; otherwise, <see langword="false"/></returns>
    private static bool HoldsConditionalDirective(SyntaxTree syntaxTree, CancellationToken cancellationToken)
    {
        return _conditionalDirectiveVerdicts.GetValue(syntaxTree,
                                                      tree => new StrongBox<bool>(tree.GetRoot(cancellationToken)
                                                                                      .DescendantTrivia(static node => node.ContainsDirectives)
                                                                                      .Any(SyntaxTriviaUtilities.IsConditionalDirective))).Value;
    }

    /// <summary>
    /// Determines whether the conversion could change the documentation of a declaration. In the analyzed build, that needs
    /// a comment that documents a declaration, with an earlier documentation comment in front of it: an ordinary comment in
    /// its place can detach the earlier one from the declaration, or let it document the declaration again. With a conditional
    /// directive in the document, another build can read the place of the comment differently, so what the comment documents
    /// here decides nothing: then XML in the comment, a conditional directive next to it, or an earlier documentation comment
    /// is enough
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="hasConditionalDirective"><see langword="true"/> if the document holds a conditional directive</param>
    /// <returns><see langword="true"/> if the conversion could change the documentation of a declaration</returns>
    private static bool CouldChangeDocumentation(DocumentationCommentTriviaSyntax documentationComment, bool hasConditionalDirective)
    {
        var commentTrivia = documentationComment.ParentTrivia;

        if (hasConditionalDirective
            && (DocumentationAnalysisUtilities.HoldsXml(documentationComment)
                || commentTrivia.Token.LeadingTrivia.Any(SyntaxTriviaUtilities.IsConditionalDirective)))
        {
            return true;
        }

        return HasEarlierDocumentationComment(commentTrivia)
               && (hasConditionalDirective
                   || DocumentingCommentUtilities.IsDocumentingComment(commentTrivia, SyntaxTriviaUtilities.IsDocumentationCommentTrivia));
    }

    /// <summary>
    /// Determines whether a <c>/** */</c> comment, or a <c>///</c> comment that holds XML, stands in front of the comment,
    /// behind the last code in front of it
    /// </summary>
    /// <param name="commentTrivia">Documentation comment trivia</param>
    /// <returns><see langword="true"/> if such a comment stands in front of the comment</returns>
    private static bool HasEarlierDocumentationComment(SyntaxTrivia commentTrivia)
    {
        // With parsed documentation comments, one behind code is leading trivia of the next token as well
        return commentTrivia.Token.LeadingTrivia.TakeWhile(trivia => trivia != commentTrivia)
                                                .Any(static trivia => trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
                                                                      || (trivia.GetStructure() is DocumentationCommentTriviaSyntax earlierComment
                                                                          && DocumentationAnalysisUtilities.HoldsXml(earlierComment)));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId];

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
        var syntaxTree = await context.Document.GetSyntaxTreeAsync(context.CancellationToken).ConfigureAwait(false);

        if (syntaxTree == null)
        {
            return;
        }

        var root = DocumentationAnalysisUtilities.GetRootWithParsedDocumentation(syntaxTree, context.CancellationToken);
        var hasConditionalDirective = HoldsConditionalDirective(syntaxTree, context.CancellationToken);

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            var trivia = root.FindTrivia(diagnostic.Location.SourceSpan.Start, findInsideTrivia: true);
            var documentationComment = trivia.Token.Parent?.AncestorsAndSelf().OfType<DocumentationCommentTriviaSyntax>().FirstOrDefault();

            if (documentationComment == null
                || HasStrayCharacterInFrontOfExterior(documentationComment, sourceText)
                || CouldChangeDocumentation(documentationComment, hasConditionalDirective))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH8401Title,
                                                      token => ApplyCodeFixAsync(context.Document, documentationComment, token),
                                                      nameof(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}