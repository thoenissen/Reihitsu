using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;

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
internal sealed class DeclarationClosingBraceSemicolonRemovalTransform : KeptPartSkippingRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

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
    /// Builds the trivia that stands between the closing brace and the token behind the semicolon once the semicolon is gone.
    /// The whitespace and line breaks directly in front of the semicolon go with it, back to the brace or to the comment,
    /// directive, or disabled text nearest in front of it, and what stood behind the semicolon on its line then follows. When
    /// the comment or directive nearest in front of the semicolon ends its line — a directive always does, a comment does when
    /// a line break lies between it and the semicolon —, exactly one line break stays behind it: what stood behind the
    /// semicolon follows on the next line, and with nothing but whitespace and a line break behind the semicolon on its line,
    /// that whitespace and line break go too. A comment that ends on the semicolon's line keeps what stood behind the
    /// semicolon on its line. Whether the file ends with a line break is left to the cleanup phase
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it</param>
    /// <returns>The trivia between the brace and the next token, in text order</returns>
    private static List<SyntaxTrivia> BuildRemainingTrivia(SyntaxToken closeBrace, SyntaxToken semicolon)
    {
        var inFront = new List<SyntaxTrivia>(closeBrace.TrailingTrivia);

        inFront.AddRange(semicolon.LeadingTrivia);

        var lastContentIndex = inFront.FindLastIndex(static trivia => IsWhitespaceOrLineBreak(trivia) == false);
        var result = inFront.GetRange(0, lastContentIndex + 1);
        var behind = new List<SyntaxTrivia>(semicolon.TrailingTrivia);

        if (lastContentIndex >= 0)
        {
            var lastContent = inFront[lastContentIndex];
            var endsAtLineBreak = SyntaxTriviaUtilities.EndsWithLineBreak(lastContent);

            if (endsAtLineBreak == false)
            {
                // A comment that ends its line before the semicolon's line keeps the line break behind it as its own trivia,
                // so nothing joins the comment's line
                var lineBreakIndex = inFront.FindIndex(lastContentIndex + 1, static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));

                if (lineBreakIndex >= 0)
                {
                    result.Add(inFront[lineBreakIndex]);
                    endsAtLineBreak = true;
                }
            }

            var firstBehindIndex = behind.FindIndex(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false);

            if (endsAtLineBreak
                && firstBehindIndex >= 0
                && behind[firstBehindIndex].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                behind.RemoveRange(0, firstBehindIndex + 1);
            }
        }

        result.AddRange(behind);

        return result;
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
    /// Gives the closing brace in front of a removed semicolon the trivia a parse of the text without the semicolon gives it,
    /// and keeps the rest for the token behind the semicolon
    /// </summary>
    /// <param name="closeBrace">The closing brace as visited</param>
    /// <param name="semicolon">The semicolon behind the brace</param>
    /// <returns>The closing brace with its new trailing trivia</returns>
    private SyntaxToken RemoveSemicolonBehind(SyntaxToken closeBrace, SyntaxToken semicolon)
    {
        var remainingTrivia = BuildRemainingTrivia(closeBrace, semicolon);
        var trailingCount = CountTrailingTrivia(remainingTrivia);

        _pendingLeadingTrivia = SyntaxFactory.TriviaList(remainingTrivia.GetRange(trailingCount, remainingTrivia.Count - trailingCount));

        return closeBrace.WithTrailingTrivia(remainingTrivia.GetRange(0, trailingCount));
    }

    #endregion // Methods

    #region CSharpSyntaxRewriter

    /// <inheritdoc/>
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        if (EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace(token))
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

            if (EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace(nextToken))
            {
                visitedToken = RemoveSemicolonBehind(visitedToken, nextToken);
            }
        }

        return visitedToken;
    }

    #endregion // CSharpSyntaxRewriter
}