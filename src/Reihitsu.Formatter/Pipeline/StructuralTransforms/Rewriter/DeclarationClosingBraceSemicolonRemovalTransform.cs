using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Removes the semicolon behind the closing brace of a type declaration, an enum, an extension block, or a block-scoped
/// namespace, so the result reads as the same code written without the semicolon, and keeps it where another build
/// configuration can read it differently, or where it ends the formatted node behind a comment, a directive, or disabled text
/// (FMT-STRUCT-031)
/// </summary>
/// <remarks>
/// The rewriter visits the tokens in text order: at the closing brace it removes the whitespace and line breaks directly in
/// front of the semicolon, lets what stood behind the semicolon on its line follow, and splits the trivia between the brace
/// and the next token as a parse of the text without the semicolon splits it, the part that does not trail the brace waiting
/// for the next visited token. The semicolon itself is visited next and dropped. A semicolon that stays is visited as any
/// other token, with its gap as written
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
    /// Determines whether a token is a semicolon behind a closing brace that this transform removes: every such semicolon
    /// except one that another build configuration can read differently or that ends the formatted node behind a comment, a
    /// directive, or disabled text
    /// (<see cref="EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsSemicolonBehindClosingBrace"/>), and one that belongs
    /// to a part that keeps its code in the layout-only mode (FMT-PIPE-035)
    /// </summary>
    /// <param name="token">The token to check</param>
    /// <returns><see langword="true"/> if the token is removed; otherwise, <see langword="false"/></returns>
    private static bool IsRemovedSemicolon(SyntaxToken token)
    {
        return EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace(token)
               && KeptParts.IsKeptToken(token) == false
               && EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsSemicolonBehindClosingBrace(token) == false;
    }

    /// <summary>
    /// Gives the closing brace in front of a removed semicolon the trivia a parse of the text without the semicolon gives it,
    /// and keeps the rest for the token behind the semicolon; the semicolon's text is removed as
    /// <see cref="EmptyTypeDeclarationSemicolonAnalysisUtilities.SplitTriviaAroundRemovedSemicolon(SyntaxToken, SyntaxToken)"/>
    /// states, which leaves whether the file ends with a line break to the cleanup phase
    /// </summary>
    /// <param name="closeBrace">The closing brace as visited</param>
    /// <param name="semicolon">The semicolon behind the brace</param>
    /// <returns>The closing brace with its new trailing trivia</returns>
    private SyntaxToken RemoveSemicolonBehind(SyntaxToken closeBrace, SyntaxToken semicolon)
    {
        var (closeBraceTrailingTrivia, nextTokenLeadingTrivia) = EmptyTypeDeclarationSemicolonAnalysisUtilities.SplitTriviaAroundRemovedSemicolon(closeBrace,
                                                                                                                                                  semicolon);

        _pendingLeadingTrivia = nextTokenLeadingTrivia;

        return closeBrace.WithTrailingTrivia(closeBraceTrailingTrivia);
    }

    #endregion // Methods

    #region CSharpSyntaxRewriter

    /// <inheritdoc/>
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        if (IsRemovedSemicolon(token))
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

            if (IsRemovedSemicolon(nextToken))
            {
                visitedToken = RemoveSemicolonBehind(visitedToken, nextToken);
            }
        }

        return visitedToken;
    }

    #endregion // CSharpSyntaxRewriter
}