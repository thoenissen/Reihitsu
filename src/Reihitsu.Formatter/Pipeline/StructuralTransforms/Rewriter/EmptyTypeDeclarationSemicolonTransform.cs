using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Rewrites eligible empty type declarations to semicolon declarations
/// </summary>
internal sealed class EmptyTypeDeclarationSemicolonTransform : KeptPartSkippingRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The language version the source targets, taken from the formatting context because a node that an earlier
    /// rewriter replaced belongs to a new tree whose parse options fall back to the defaults
    /// </summary>
    private readonly LanguageVersion _languageVersion;

    /// <summary>
    /// Whether disabled text lies, in the document, in front of the token behind the formatting root's last token; a
    /// node-level entry point passes it, so an empty type whose next token lies outside the root keeps its braces where the
    /// whole document keeps them (FMT-STRUCT-018)
    /// </summary>
    private readonly bool _isRootFollowedByDisabledText;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public EmptyTypeDeclarationSemicolonTransform(FormattingContext context, CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
        _languageVersion = context.LanguageVersion;
        _isRootFollowedByDisabledText = context.IsRootFollowedByDisabledText;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Creates the declaration's one semicolon. It keeps the trailing trivia of the removed close brace; a semicolon that
    /// followed the brace is already removed by <see cref="DeclarationClosingBraceSemicolonRemovalTransform"/>, which gave the
    /// brace what stood behind that semicolon on its line (FMT-STRUCT-017, FMT-STRUCT-031)
    /// </summary>
    /// <param name="declaration">Declaration whose braces are removed</param>
    /// <returns>The replacement semicolon token</returns>
    private static SyntaxToken CreateSemicolonToken(TypeDeclarationSyntax declaration)
    {
        // Built with explicit trivia, so the created token carries no elastic trivia (FMT-STRUCT-026)
        return SyntaxFactory.Token(default, SyntaxKind.SemicolonToken, declaration.CloseBraceToken.TrailingTrivia);
    }

    /// <summary>
    /// Removes trailing whitespace and end-of-line trivia from a token
    /// </summary>
    /// <param name="token">Token to clean</param>
    /// <returns>The cleaned token</returns>
    private static SyntaxToken StripTrailingFormattingTrivia(SyntaxToken token)
    {
        return token.WithTrailingTrivia(token.TrailingTrivia.Where(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                                                                    && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false));
    }

    /// <summary>
    /// Converts the declaration from brace form to semicolon form
    /// </summary>
    /// <typeparam name="TDeclaration">Declaration type</typeparam>
    /// <param name="declaration">Declaration</param>
    /// <returns>The converted declaration</returns>
    private static TDeclaration ConvertToSemicolonDeclaration<TDeclaration>(TDeclaration declaration)
        where TDeclaration : TypeDeclarationSyntax
    {
        var tokenBeforeOpenBrace = SyntaxTokenNavigationUtilities.GetPreviousToken(declaration.OpenBraceToken);
        var semicolonToken = CreateSemicolonToken(declaration);
        var updatedDeclaration = declaration;

        if (tokenBeforeOpenBrace.IsKind(SyntaxKind.None) == false)
        {
            updatedDeclaration = updatedDeclaration.ReplaceToken(tokenBeforeOpenBrace, StripTrailingFormattingTrivia(tokenBeforeOpenBrace));
        }

        return (TDeclaration)updatedDeclaration.WithOpenBraceToken(default)
                                               .WithCloseBraceToken(default)
                                               .WithSemicolonToken(semicolonToken);
    }

    /// <summary>
    /// Determines whether a declaration is converted. The declaration is read as it stands in the tree this rewriter visits,
    /// before its members are visited, so the tokens behind its closing brace are reached (FMT-STRUCT-018); converting its
    /// members leaves what this check reads unchanged. Braces that belong to a part that keeps its code in the layout-only
    /// mode stay (FMT-PIPE-035)
    /// </summary>
    /// <param name="declaration">The declaration in the visited tree</param>
    /// <param name="minimumLanguageVersion">The version from which the declaration's kind has a semicolon form</param>
    /// <returns><see langword="true"/> if the declaration is converted; otherwise, <see langword="false"/></returns>
    private bool CanConvert(TypeDeclarationSyntax declaration, LanguageVersion minimumLanguageVersion)
    {
        return KeptParts.IsKeptToken(declaration.OpenBraceToken) == false
               && EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(declaration,
                                                                                  declaration.Kind(),
                                                                                  minimumLanguageVersion,
                                                                                  _languageVersion,
                                                                                  _isRootFollowedByDisabledText);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var canConvert = CanConvert(node, LanguageVersion.CSharp12);
        var visitedNode = (ClassDeclarationSyntax)base.VisitClassDeclaration(node);

        if (visitedNode == null || canConvert == false)
        {
            return visitedNode;
        }

        return ConvertToSemicolonDeclaration(visitedNode);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var canConvert = CanConvert(node, LanguageVersion.CSharp12);
        var visitedNode = (StructDeclarationSyntax)base.VisitStructDeclaration(node);

        if (visitedNode == null || canConvert == false)
        {
            return visitedNode;
        }

        return ConvertToSemicolonDeclaration(visitedNode);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var canConvert = CanConvert(node, LanguageVersion.CSharp12);
        var visitedNode = (InterfaceDeclarationSyntax)base.VisitInterfaceDeclaration(node);

        if (visitedNode == null || canConvert == false)
        {
            return visitedNode;
        }

        return ConvertToSemicolonDeclaration(visitedNode);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var minimumLanguageVersion = node.IsKind(SyntaxKind.RecordStructDeclaration) ? LanguageVersion.CSharp10 : LanguageVersion.CSharp9;
        var canConvert = CanConvert(node, minimumLanguageVersion);
        var visitedNode = (RecordDeclarationSyntax)base.VisitRecordDeclaration(node);

        if (visitedNode == null || canConvert == false)
        {
            return visitedNode;
        }

        return ConvertToSemicolonDeclaration(visitedNode);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitUnionDeclaration(UnionDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var canConvert = CanConvert(node, LanguageVersion.CSharp15);
        var visitedNode = (UnionDeclarationSyntax)base.VisitUnionDeclaration(node);

        if (visitedNode == null || canConvert == false)
        {
            return visitedNode;
        }

        return ConvertToSemicolonDeclaration(visitedNode);
    }

    #endregion // CSharpSyntaxVisitor
}