using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;

namespace Reihitsu.Formatter.Pipeline.TabReplacement;

/// <summary>
/// First sub-phase of the preparation phase, the first phase of the pipeline. Replaces every tab in the whitespace of
/// the code, between the tokens of a directive, and in the text of a <c>#region</c> or <c>#endregion</c> with four spaces,
/// before any other phase runs, so no later phase receives a tab there and every phase counts each character of that
/// whitespace as one column. The whitespace in front of the <c>///</c> of every line of a documentation comment is whitespace
/// of the code. The text of comments and documentation comments, literals, disabled text, and any other directive keep their tabs,
/// and so does the line of an inactive directive where <see cref="FormattingContext.KeepsInactiveDirectives"/> keeps it (FMT-PIPE-044)
/// </summary>
internal sealed class TabReplacementPhase : IFormattingPhase
{
    #region Methods

    /// <summary>
    /// Executes the tab replacement phase on the given syntax tree. Only the tokens that hold a tab in their
    /// whitespace are rebuilt, in one walk of the tree (<see cref="TokenRewriter"/>), so the cost grows with the
    /// number of tokens; the directives that hold a tab are then rebuilt by their own replacement. Without such a tab
    /// the input node itself is returned. A node-level root already has
    /// no parent (FMT-PIPE-023), so whether the phase returns its input or a copy is not visible to the phases after it
    /// </summary>
    /// <param name="root">The root syntax node to process</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax node without tabs in the whitespace of the code, between directive tokens, and in the text of region directives, apart from the lines that stay as written</returns>
    public static SyntaxNode Execute(SyntaxNode root, bool keepsInactiveDirectives, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var replaced = root.DescendantTokens().Any(token => HasWhitespaceTab(token, keepsInactiveDirectives))
                           ? TokenRewriter.RewriteTokens(root,
                                                         token => HasWhitespaceTab(token, keepsInactiveDirectives)
                                                                      ? ReplaceTabsAroundToken(token, keepsInactiveDirectives, cancellationToken)
                                                                      : token)
                           : root;

        return ReplaceDirectiveTriviaTabs(replaced, keepsInactiveDirectives, cancellationToken);
    }

    /// <summary>
    /// Replaces each tab character within whitespace trivia, and in front of the <c>///</c> of a documentation comment's
    /// later lines, with four spaces. The text of comments, disabled text, and string content use distinct trivia and token
    /// kinds, so this only ever touches indentation and the gaps around tokens
    /// </summary>
    /// <param name="triviaList">The trivia list to process</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <returns>The trivia list with tab characters in whitespace replaced by spaces</returns>
    private static SyntaxTriviaList ReplaceWhitespaceTabs(SyntaxTriviaList triviaList, bool keepsInactiveDirectives)
    {
        if (triviaList.Count == 0)
        {
            return triviaList;
        }

        var result = new List<SyntaxTrivia>(triviaList.Count);
        var changed = false;

        for (var triviaIndex = 0; triviaIndex < triviaList.Count; triviaIndex++)
        {
            var triviaItem = triviaList[triviaIndex];

            if (HasReplacedWhitespaceTab(triviaList, triviaIndex, keepsInactiveDirectives))
            {
                result.Add(SyntaxFactory.Whitespace(ReplaceTabs(triviaItem.ToFullString())));
                changed = true;
            }
            else if (HasMarkerTab(triviaItem))
            {
                result.Add(ReplaceMarkerTabs(triviaItem));
                changed = true;
            }
            else
            {
                result.Add(triviaItem);
            }
        }

        return changed
                   ? SyntaxFactory.TriviaList(result)
                   : triviaList;
    }

    /// <summary>
    /// Determines whether a trivia of a list is whitespace with a tab the phase replaces: any whitespace but that in front of an
    /// inactive directive whose line stays as written
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="triviaIndex">The index of the trivia in the list</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <returns><see langword="true"/> if the trivia is whitespace with such a tab; otherwise, <see langword="false"/></returns>
    private static bool HasReplacedWhitespaceTab(SyntaxTriviaList triviaList, int triviaIndex, bool keepsInactiveDirectives)
    {
        return triviaList[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia)
               && triviaList[triviaIndex].ToFullString().Contains('\t')
               && (keepsInactiveDirectives == false
                   || SyntaxTriviaUtilities.StandsOnInactiveDirectiveLine(triviaList, triviaIndex) == false);
    }

    /// <summary>
    /// Replaces each tab character of a text with four spaces
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text without tabs</returns>
    private static string ReplaceTabs(string text)
    {
        return text.Replace("\t", new string(' ', FormattingContext.IndentSize));
    }

    /// <summary>
    /// Determines whether a trivia is a <c>///</c> comment with a tab in front of the <c>///</c> of a later line
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> if the marker of a line holds a tab; otherwise, <see langword="false"/></returns>
    private static bool HasMarkerTab(SyntaxTrivia trivia)
    {
        return DocumentationCommentUtilities.GetExteriorMarkers(trivia)
                                            .Any(static marker => marker.ToFullString().Contains('\t'));
    }

    /// <summary>
    /// Replaces the tabs in front of the <c>///</c> of the later lines of a <c>///</c> comment. The comment's own tokens and the
    /// whitespace between them are its text and stay as written
    /// </summary>
    /// <param name="documentationComment">The <c>///</c> comment</param>
    /// <returns>The comment without tabs in its markers</returns>
    private static SyntaxTrivia ReplaceMarkerTabs(SyntaxTrivia documentationComment)
    {
        var structure = TokenRewriter.RewriteTokens(documentationComment.GetStructure(),
                                                    static token => token.WithLeadingTrivia(token.LeadingTrivia.Select(ReplaceMarkerTab))
                                                                         .WithTrailingTrivia(token.TrailingTrivia.Select(ReplaceMarkerTab)));

        return SyntaxFactory.Trivia((StructuredTriviaSyntax)structure);
    }

    /// <summary>
    /// Replaces the tabs of a trivia inside a <c>///</c> comment when the trivia is the marker of a line
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns>The marker without tabs, or the trivia itself when it is no marker</returns>
    private static SyntaxTrivia ReplaceMarkerTab(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.DocumentationCommentExteriorTrivia)
                   ? SyntaxFactory.DocumentationCommentExterior(ReplaceTabs(trivia.ToFullString()))
                   : trivia;
    }

    /// <summary>
    /// Determines whether the whitespace in front of or behind a token (<see cref="ReplaceWhitespaceTabs"/>) holds a tab the phase replaces
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <returns><see langword="true"/> if the whitespace around the token holds such a tab; otherwise, <see langword="false"/></returns>
    private static bool HasWhitespaceTab(SyntaxToken token, bool keepsInactiveDirectives)
    {
        return ContainsWhitespaceTab(token.LeadingTrivia, keepsInactiveDirectives)
               || ContainsWhitespaceTab(token.TrailingTrivia, keepsInactiveDirectives);
    }

    /// <summary>
    /// Determines whether a whitespace trivia of the list (<see cref="HasReplacedWhitespaceTab"/>), or the marker of a
    /// documentation comment's line, holds a tab the phase replaces
    /// </summary>
    /// <param name="triviaList">The trivia list to inspect</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <returns><see langword="true"/> if the list holds such a tab; otherwise, <see langword="false"/></returns>
    private static bool ContainsWhitespaceTab(SyntaxTriviaList triviaList, bool keepsInactiveDirectives)
    {
        for (var triviaIndex = 0; triviaIndex < triviaList.Count; triviaIndex++)
        {
            if (HasReplacedWhitespaceTab(triviaList, triviaIndex, keepsInactiveDirectives)
                || HasMarkerTab(triviaList[triviaIndex]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Replaces the tabs in the whitespace in front of and behind a token (<see cref="ReplaceWhitespaceTabs"/>)
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The token with tab-free whitespace</returns>
    private static SyntaxToken ReplaceTabsAroundToken(SyntaxToken token, bool keepsInactiveDirectives, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return token.WithLeadingTrivia(ReplaceWhitespaceTabs(token.LeadingTrivia, keepsInactiveDirectives))
                    .WithTrailingTrivia(ReplaceWhitespaceTabs(token.TrailingTrivia, keepsInactiveDirectives));
    }

    /// <summary>
    /// Replaces the tabs in the layout of the preprocessor directives (<see cref="SyntaxTriviaUtilities.GetDirectiveLayoutTrivia"/>)
    /// with spaces. Directive trivia is structured, so the token-level pass above never visits the trivia inside it; this
    /// rebuilds each directive that holds such a tab, unless it is an inactive one whose line stays as written
    /// </summary>
    /// <param name="root">The syntax node to process</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax node with the tabs in the layout of its directives replaced by spaces</returns>
    private static SyntaxNode ReplaceDirectiveTriviaTabs(SyntaxNode root, bool keepsInactiveDirectives, CancellationToken cancellationToken)
    {
        var directiveTrivia = root.DescendantTrivia()
                                  .Where(trivia => trivia.HasStructure
                                                   && trivia.GetStructure() is DirectiveTriviaSyntax directive
                                                   && (keepsInactiveDirectives == false || directive.IsActive)
                                                   && GetLayoutTriviaWithTab(directive).Any())
                                  .ToArray();

        if (directiveTrivia.Length == 0)
        {
            return root;
        }

        return root.ReplaceTrivia(directiveTrivia, (original, _) => ReplaceDirectiveTabs(original, cancellationToken));
    }

    /// <summary>
    /// Gets the layout trivia of a directive (<see cref="SyntaxTriviaUtilities.GetDirectiveLayoutTrivia"/>) that hold a tab
    /// </summary>
    /// <param name="directive">The directive to inspect</param>
    /// <returns>The trivia that hold a tab</returns>
    private static IEnumerable<SyntaxTrivia> GetLayoutTriviaWithTab(DirectiveTriviaSyntax directive)
    {
        return SyntaxTriviaUtilities.GetDirectiveLayoutTrivia(directive)
                                    .Where(static trivia => trivia.ToFullString().Contains('\t'));
    }

    /// <summary>
    /// Rebuilds a single directive trivia entry with the tabs in its layout replaced by spaces
    /// </summary>
    /// <param name="trivia">The directive trivia to process, which holds such a tab</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The directive trivia without tabs in its layout</returns>
    private static SyntaxTrivia ReplaceDirectiveTabs(SyntaxTrivia trivia, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var structure = (DirectiveTriviaSyntax)trivia.GetStructure();

        return SyntaxFactory.Trivia(structure.ReplaceTrivia(GetLayoutTriviaWithTab(structure),
                                                            static (original, _) => ReplaceLayoutTabs(original)));
    }

    /// <summary>
    /// Replaces the tabs of a trivia in the layout of a directive and keeps the kind of the trivia
    /// </summary>
    /// <param name="trivia">Whitespace, or the text of a region directive: a message, or a comment when it starts with <c>//</c></param>
    /// <returns>The trivia without tabs</returns>
    private static SyntaxTrivia ReplaceLayoutTabs(SyntaxTrivia trivia)
    {
        var text = ReplaceTabs(trivia.ToFullString());

        return trivia.Kind() switch
               {
                   SyntaxKind.WhitespaceTrivia => SyntaxFactory.Whitespace(text),
                   SyntaxKind.PreprocessingMessageTrivia => SyntaxFactory.PreprocessingMessage(text),
                   SyntaxKind.SingleLineCommentTrivia => SyntaxFactory.Comment(text),
                   _ => trivia
               };
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        return Execute(root, context.KeepsInactiveDirectives(root), cancellationToken);
    }

    #endregion // IFormattingPhase
}