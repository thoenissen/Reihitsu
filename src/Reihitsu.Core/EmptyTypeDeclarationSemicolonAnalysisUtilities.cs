using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// Helper methods for empty type declarations that may use semicolon syntax, and for the semicolon a declaration owns
/// behind its closing brace
/// </summary>
public static class EmptyTypeDeclarationSemicolonAnalysisUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the declaration should report a diagnostic for the requested syntax kind, reading the
    /// language version from the declaration's syntax tree
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="minimumLanguageVersion">Minimum supported language version</param>
    /// <returns><see langword="true"/> if the declaration should report a diagnostic; otherwise, <see langword="false"/></returns>
    public static bool ShouldReport(TypeDeclarationSyntax typeDeclaration, SyntaxKind declarationKind, LanguageVersion minimumLanguageVersion)
    {
        if (typeDeclaration.SyntaxTree.Options is not CSharpParseOptions parseOptions)
        {
            return false;
        }

        return ShouldReport(typeDeclaration, declarationKind, minimumLanguageVersion, parseOptions.LanguageVersion);
    }

    /// <summary>
    /// Determines whether the declaration should report a diagnostic for the requested syntax kind at the given language version
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="minimumLanguageVersion">Minimum supported language version</param>
    /// <param name="languageVersion">
    /// The concrete language version the source targets, never a symbolic value such as <see cref="LanguageVersion.Default"/>.
    /// Callers that rewrite the tree before this check pass the source's version explicitly, because a rewritten node's
    /// syntax tree no longer carries the source's parse options
    /// </param>
    /// <returns><see langword="true"/> if the declaration should report a diagnostic; otherwise, <see langword="false"/></returns>
    public static bool ShouldReport(TypeDeclarationSyntax typeDeclaration, SyntaxKind declarationKind, LanguageVersion minimumLanguageVersion, LanguageVersion languageVersion)
    {
        if (typeDeclaration.IsKind(declarationKind) == false)
        {
            return false;
        }

        // A semicolon declaration has no braces; a semicolon behind the closing brace still leaves the brace body
        // in place and does not keep the declaration from being reported
        if (typeDeclaration.OpenBraceToken.IsKind(SyntaxKind.OpenBraceToken) == false
            || typeDeclaration.OpenBraceToken.IsMissing
            || typeDeclaration.CloseBraceToken.IsMissing)
        {
            return false;
        }

        if (typeDeclaration.Members.Count != 0)
        {
            return false;
        }

        return languageVersion >= minimumLanguageVersion;
    }

    /// <summary>
    /// Determines whether the declaration can be converted safely to a semicolon declaration, reading the language
    /// version from the declaration's syntax tree
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="minimumLanguageVersion">Minimum supported language version</param>
    /// <returns><see langword="true"/> if the declaration can be converted safely; otherwise, <see langword="false"/></returns>
    public static bool CanConvertSafely(TypeDeclarationSyntax typeDeclaration, SyntaxKind declarationKind, LanguageVersion minimumLanguageVersion)
    {
        return typeDeclaration.SyntaxTree.Options is CSharpParseOptions parseOptions
               && CanConvertSafely(typeDeclaration, declarationKind, minimumLanguageVersion, parseOptions.LanguageVersion);
    }

    /// <summary>
    /// Determines whether the declaration can be converted safely to a semicolon declaration at the given language version
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="minimumLanguageVersion">Minimum supported language version</param>
    /// <param name="languageVersion">The concrete language version the source targets, never a symbolic value such as <see cref="LanguageVersion.Default"/></param>
    /// <returns><see langword="true"/> if the declaration can be converted safely; otherwise, <see langword="false"/></returns>
    public static bool CanConvertSafely(TypeDeclarationSyntax typeDeclaration, SyntaxKind declarationKind, LanguageVersion minimumLanguageVersion, LanguageVersion languageVersion)
    {
        return ShouldReport(typeDeclaration, declarationKind, minimumLanguageVersion, languageVersion)
               && HasMeaningfulBodyTrivia(typeDeclaration) == false;
    }

    /// <summary>
    /// Determines whether the declaration contains comments, directives, or other meaningful trivia that
    /// removing the brace body would discard: between the header and the open brace, inside the body, or between
    /// the closing brace and a semicolon that follows it
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if meaningful trivia exists that would be lost by the conversion; otherwise, <see langword="false"/></returns>
    public static bool HasMeaningfulBodyTrivia(TypeDeclarationSyntax typeDeclaration)
    {
        return ContainsNonFormattingTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(typeDeclaration.OpenBraceToken).TrailingTrivia)
               || ContainsNonFormattingTrivia(typeDeclaration.OpenBraceToken.LeadingTrivia)
               || ContainsNonFormattingTrivia(typeDeclaration.OpenBraceToken.TrailingTrivia)
               || ContainsNonFormattingTrivia(typeDeclaration.CloseBraceToken.LeadingTrivia)
               || HasMeaningfulTriviaInFrontOfSemicolon(typeDeclaration);
    }

    /// <summary>
    /// Determines whether a declaration owns a semicolon behind its closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// and a comment, a directive, or disabled text lies between that brace and that semicolon, in the brace's trailing trivia or the semicolon's leading trivia.
    /// The empty-type fixes keep their braces for such a gap (SHARED-EMPTY-005), and the fixes that format a type
    /// declaration or an enum are withheld for it (RH5110-005, RH5404-004)
    /// </summary>
    /// <param name="declaration">Type declaration, enum, or extension block</param>
    /// <returns><see langword="true"/> if such trivia lies in front of the declaration's own semicolon; otherwise, <see langword="false"/></returns>
    public static bool HasMeaningfulTriviaInFrontOfSemicolon(BaseTypeDeclarationSyntax declaration)
    {
        return IsSemicolonBehindClosingBrace(declaration.SemicolonToken)
               && (ContainsNonFormattingTrivia(declaration.CloseBraceToken.TrailingTrivia)
                   || ContainsNonFormattingTrivia(declaration.SemicolonToken.LeadingTrivia));
    }

    /// <summary>
    /// Determines whether a token is the semicolon a type declaration, an enum, an extension block, or a block-scoped
    /// namespace owns behind its closing brace. A declaration without a body ends at its semicolon and has no such
    /// semicolon, and a semicolon in disabled text is no token and never reaches this check
    /// </summary>
    /// <param name="token">The token to check</param>
    /// <returns><see langword="true"/> if the token is such a semicolon; otherwise, <see langword="false"/></returns>
    public static bool IsSemicolonBehindClosingBrace(SyntaxToken token)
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
    /// Determines whether the trivia list contains anything other than whitespace or end-of-line trivia
    /// </summary>
    /// <param name="triviaList">Trivia list</param>
    /// <returns><see langword="true"/> if the trivia list contains meaningful content; otherwise, <see langword="false"/></returns>
    private static bool ContainsNonFormattingTrivia(SyntaxTriviaList triviaList)
    {
        return triviaList.Any(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                        && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false);
    }

    #endregion // Methods
}