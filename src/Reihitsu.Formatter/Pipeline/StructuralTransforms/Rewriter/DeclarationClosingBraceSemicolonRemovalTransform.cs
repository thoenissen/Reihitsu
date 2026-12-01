using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Removes the semicolon behind the closing brace of a type declaration, an enum, an extension block, or a block-scoped
/// namespace, so the result reads as the same code written without the semicolon (FMT-STRUCT-031)
/// </summary>
/// <remarks>
/// The rewriter visits the tokens in text order: at the closing brace it removes the whitespace and line breaks directly in
/// front of the semicolon, lets what stood behind the semicolon on its line follow, and splits the trivia between the brace
/// and the next token as a parse of the text without the semicolon splits it, the part that does not trail the brace waiting
/// for the next visited token. The semicolon itself is visited next and dropped
/// </remarks>
internal sealed class DeclarationClosingBraceSemicolonRemovalTransform : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The node the rewriter was started on; a token behind it is not visited
    /// </summary>
    private SyntaxNode _root;

    /// <summary>
    /// Trivia between a closing brace and the token behind its removed semicolon that a parse of the text without the semicolon
    /// gives the next token as leading trivia; it leads the next visited token
    /// </summary>
    private SyntaxTriviaList? _pendingLeadingTrivia;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public DeclarationClosingBraceSemicolonRemovalTransform(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a token is the semicolon behind the closing brace of a type declaration, an enum, an extension block,
    /// or a block-scoped namespace. A semicolon in disabled text is no token and never reaches this check
    /// </summary>
    /// <param name="token">The token to check</param>
    /// <returns><see langword="true"/> if the token is such a semicolon; otherwise, <see langword="false"/></returns>
    internal static bool IsSemicolonBehindClosingBrace(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.SemicolonToken) == false
            || token.IsMissing)
        {
            return false;
        }

        return token.Parent switch
               {
                   BaseTypeDeclarationSyntax declaration => declaration.SemicolonToken == token && IsPresentCloseBrace(declaration.CloseBraceToken),
                   NamespaceDeclarationSyntax declaration => declaration.SemicolonToken == token && IsPresentCloseBrace(declaration.CloseBraceToken),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a closing brace is written in the text
    /// </summary>
    /// <param name="token">The closing brace token of a declaration</param>
    /// <returns><see langword="true"/> if the brace is present; otherwise, <see langword="false"/></returns>
    private static bool IsPresentCloseBrace(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.CloseBraceToken)
               && token.IsMissing == false;
    }

    /// <summary>
    /// Builds the trivia that stands between the closing brace and the token behind the semicolon once the semicolon is gone.
    /// The whitespace and line breaks directly in front of the semicolon go with it, back to the brace or to the comment,
    /// directive, or disabled text nearest in front of it. What stood behind the semicolon on its line then follows: when that
    /// comment, directive, or disabled text carries the line break that ends its line, the whitespace and line break that ended
    /// the semicolon's line go too, and when a single-line comment would otherwise run into code or a comment behind the
    /// semicolon, the line break that ended the comment's line stays. A semicolon that ends the file takes the line break
    /// that ends a directive's line in front of it along
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it</param>
    /// <returns>The trivia between the brace and the next token, in text order</returns>
    private static List<SyntaxTrivia> BuildRemainingTrivia(SyntaxToken closeBrace, SyntaxToken semicolon)
    {
        var inFront = new List<SyntaxTrivia>(closeBrace.TrailingTrivia);

        inFront.AddRange(semicolon.LeadingTrivia);

        var lastContentIndex = inFront.FindLastIndex(static trivia => IsWhitespaceOrLineBreak(trivia) == false);
        var removedLineBreak = inFront.FindIndex(lastContentIndex + 1, static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));
        var result = inFront.GetRange(0, lastContentIndex + 1);
        var behind = new List<SyntaxTrivia>(semicolon.TrailingTrivia);
        var firstBehindIndex = behind.FindIndex(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false);
        var lineEndsBehind = firstBehindIndex >= 0 && behind[firstBehindIndex].IsKind(SyntaxKind.EndOfLineTrivia);

        if (lastContentIndex >= 0)
        {
            var lastContent = inFront[lastContentIndex];

            if (SyntaxTriviaUtilities.EndsWithLineBreak(lastContent))
            {
                if (lineEndsBehind)
                {
                    behind.RemoveRange(0, firstBehindIndex + 1);
                }
                else if (firstBehindIndex < 0
                         && lastContent.GetStructure() is DirectiveTriviaSyntax directive
                         && semicolon.GetNextToken(includeZeroWidth: true).IsKind(SyntaxKind.EndOfFileToken))
                {
                    // The semicolon ends the file, so the line break that ends the directive's line is the last one in
                    // front of it and goes with it
                    result[lastContentIndex] = RemoveEndingLineBreak(directive);
                    behind.Clear();
                }
            }
            else if (lastContent.IsKind(SyntaxKind.SingleLineCommentTrivia)
                     && lineEndsBehind == false
                     && removedLineBreak >= 0)
            {
                result.Add(inFront[removedLineBreak]);
            }
        }

        result.AddRange(behind);

        return result;
    }

    /// <summary>
    /// Removes the line break that ends a directive's line, which Roslyn files into the directive's own structure
    /// </summary>
    /// <param name="directive">The directive</param>
    /// <returns>The directive trivia without the line break that ends its line</returns>
    private static SyntaxTrivia RemoveEndingLineBreak(DirectiveTriviaSyntax directive)
    {
        var endOfDirective = directive.EndOfDirectiveToken;
        var trailingTrivia = endOfDirective.TrailingTrivia;

        if (trailingTrivia.Count > 0
            && trailingTrivia[trailingTrivia.Count - 1].IsKind(SyntaxKind.EndOfLineTrivia))
        {
            trailingTrivia = trailingTrivia.RemoveAt(trailingTrivia.Count - 1);
        }

        return SyntaxFactory.Trivia(directive.ReplaceToken(endOfDirective, endOfDirective.WithTrailingTrivia(trailingTrivia)));
    }

    /// <summary>
    /// Gets the number of trivia at the start of the list that a parse gives the token in front of them as trailing trivia:
    /// whitespace and ordinary comments up to and including the first line break. A documentation comment, a directive, and
    /// disabled text never trail a token
    /// </summary>
    /// <param name="trivia">The trivia between two tokens, in text order</param>
    /// <returns>The number of trivia that trail the token in front</returns>
    private static int CountTrailingTrivia(List<SyntaxTrivia> trivia)
    {
        for (var triviaIndex = 0; triviaIndex < trivia.Count; triviaIndex++)
        {
            var current = trivia[triviaIndex];

            if (current.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                return triviaIndex + 1;
            }

            if (current.IsKind(SyntaxKind.WhitespaceTrivia) == false
                && current.IsKind(SyntaxKind.SingleLineCommentTrivia) == false
                && current.IsKind(SyntaxKind.MultiLineCommentTrivia) == false)
            {
                return triviaIndex;
            }
        }

        return trivia.Count;
    }

    /// <summary>
    /// Determines whether a trivia is whitespace or a line break
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is whitespace or a line break; otherwise, <see langword="false"/></returns>
    private static bool IsWhitespaceOrLineBreak(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.WhitespaceTrivia)
               || trivia.IsKind(SyntaxKind.EndOfLineTrivia);
    }

    /// <summary>
    /// Determines whether the token is visited by this rewriter, that is, whether it lies inside the node the rewriter was
    /// started on
    /// </summary>
    /// <param name="token">The token to check</param>
    /// <returns><see langword="true"/> if the token is visited; otherwise, <see langword="false"/></returns>
    private bool IsVisited(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.None) || _root == null)
        {
            return false;
        }

        for (var node = token.Parent; node != null; node = node.Parent)
        {
            if (node == _root)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gives the closing brace in front of a removed semicolon the trivia a parse of the text without the semicolon gives it,
    /// and keeps the rest for the token behind the semicolon. When that token is not visited, because the semicolon is the
    /// last token of the node the rewriter was started on, the rest trails the brace, so no comment, directive, or disabled
    /// text is lost
    /// </summary>
    /// <param name="closeBrace">The closing brace as visited</param>
    /// <param name="semicolon">The semicolon behind the brace</param>
    /// <returns>The closing brace with its new trailing trivia</returns>
    private SyntaxToken RemoveSemicolonBehind(SyntaxToken closeBrace, SyntaxToken semicolon)
    {
        var remainingTrivia = BuildRemainingTrivia(closeBrace, semicolon);

        if (IsVisited(semicolon.GetNextToken(includeZeroWidth: true)) == false)
        {
            return closeBrace.WithTrailingTrivia(remainingTrivia);
        }

        var trailingCount = CountTrailingTrivia(remainingTrivia);

        _pendingLeadingTrivia = SyntaxFactory.TriviaList(remainingTrivia.GetRange(trailingCount, remainingTrivia.Count - trailingCount));

        return closeBrace.WithTrailingTrivia(remainingTrivia.GetRange(0, trailingCount));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _root ??= node;

        return base.Visit(node);
    }

    #endregion // CSharpSyntaxVisitor

    #region CSharpSyntaxRewriter

    /// <inheritdoc/>
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        if (IsSemicolonBehindClosingBrace(token))
        {
            return default;
        }

        var visitedToken = base.VisitToken(token);

        if (_pendingLeadingTrivia is { } pendingLeadingTrivia)
        {
            _pendingLeadingTrivia = null;
            visitedToken = visitedToken.WithLeadingTrivia(pendingLeadingTrivia.AddRange(visitedToken.LeadingTrivia));
        }

        if (token.IsKind(SyntaxKind.CloseBraceToken))
        {
            var nextToken = token.GetNextToken();

            if (IsSemicolonBehindClosingBrace(nextToken))
            {
                visitedToken = RemoveSemicolonBehind(visitedToken, nextToken);
            }
        }

        return visitedToken;
    }

    #endregion // CSharpSyntaxRewriter
}