using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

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
    public static bool ShouldReport(TypeDeclarationSyntax typeDeclaration,
                                    SyntaxKind declarationKind,
                                    LanguageVersion minimumLanguageVersion,
                                    LanguageVersion languageVersion)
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
    /// Determines whether the declaration can be converted safely to a semicolon declaration at the given language version.
    /// The declaration is read in its tree: where its closing brace is the last token of that tree, nothing behind the brace
    /// keeps its braces
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="minimumLanguageVersion">Minimum supported language version</param>
    /// <param name="languageVersion">The concrete language version the source targets, never a symbolic value such as <see cref="LanguageVersion.Default"/></param>
    /// <returns><see langword="true"/> if the declaration can be converted safely; otherwise, <see langword="false"/></returns>
    public static bool CanConvertSafely(TypeDeclarationSyntax typeDeclaration,
                                        SyntaxKind declarationKind,
                                        LanguageVersion minimumLanguageVersion,
                                        LanguageVersion languageVersion)
    {
        return CanConvertSafely(typeDeclaration, declarationKind, minimumLanguageVersion, languageVersion, isRootFollowedByDisabledText: false);
    }

    /// <summary>
    /// Determines whether the declaration can be converted safely to a semicolon declaration at the given language version:
    /// it is reported (<see cref="ShouldReport(TypeDeclarationSyntax, SyntaxKind, LanguageVersion, LanguageVersion)"/>),
    /// removing its braces discards no trivia (<see cref="HasMeaningfulBodyTrivia"/>), and no semicolon stays behind its
    /// closing brace or can be read there by another build configuration (<see cref="KeepsBracesForSemicolon"/>, FMT-STRUCT-018)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration, read in its tree</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="minimumLanguageVersion">Minimum supported language version</param>
    /// <param name="languageVersion">The concrete language version the source targets, never a symbolic value such as <see cref="LanguageVersion.Default"/></param>
    /// <param name="isRootFollowedByDisabledText">
    /// Whether disabled text lies, in the document, in front of the token behind the last token of the declaration's tree;
    /// it is read where the token behind the declaration's closing brace, or behind the semicolon that follows it, lies
    /// outside that tree, as it does when a node-level entry point formats the declaration itself
    /// </param>
    /// <returns><see langword="true"/> if the declaration can be converted safely; otherwise, <see langword="false"/></returns>
    public static bool CanConvertSafely(TypeDeclarationSyntax typeDeclaration,
                                        SyntaxKind declarationKind,
                                        LanguageVersion minimumLanguageVersion,
                                        LanguageVersion languageVersion,
                                        bool isRootFollowedByDisabledText)
    {
        return ShouldReport(typeDeclaration, declarationKind, minimumLanguageVersion, languageVersion)
               && HasMeaningfulBodyTrivia(typeDeclaration) == false
               && KeepsBracesForSemicolon(typeDeclaration, isRootFollowedByDisabledText) == false;
    }

    /// <summary>
    /// Determines whether the declaration contains comments, directives, or other meaningful trivia that
    /// removing the brace body would discard: between the header and the open brace, or inside the body. What lies between
    /// the closing brace and a semicolon that follows it is not discarded: removing that semicolon keeps it behind the
    /// declaration (<see cref="SplitTriviaAroundRemovedSemicolon(SyntaxToken, SyntaxToken)"/>, FMT-STRUCT-031, SHARED-EMPTY-006)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if meaningful trivia exists that would be lost by the conversion; otherwise, <see langword="false"/></returns>
    public static bool HasMeaningfulBodyTrivia(TypeDeclarationSyntax typeDeclaration)
    {
        return ContainsNonFormattingTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(typeDeclaration.OpenBraceToken).TrailingTrivia)
               || ContainsNonFormattingTrivia(typeDeclaration.OpenBraceToken.LeadingTrivia)
               || ContainsNonFormattingTrivia(typeDeclaration.OpenBraceToken.TrailingTrivia)
               || ContainsNonFormattingTrivia(typeDeclaration.CloseBraceToken.LeadingTrivia);
    }

    /// <summary>
    /// Determines whether a declaration owns a semicolon behind its closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// and the gap between that brace and that semicolon — the brace's trailing trivia and the semicolon's leading trivia —
    /// holds disabled text, or a conditional directive whose conditional group does not open and close in the gap. Another
    /// build then reads the gap differently, so the empty-type fixes are withheld for it (SHARED-EMPTY-007). The check reads
    /// where the directives stand, never their conditions (SHARED-FIX-009). It reads the gap of a declaration in a document as
    /// <see cref="KeepsSemicolonBehindClosingBrace"/> does except in one clause: the <c>#if</c> of a group of one branch
    /// that the gap opens counts here and not there. A conditional directive inside the declaration, which keeps the
    /// semicolon there, is not read here: it keeps an empty type's braces, so the fixes are withheld for it through
    /// <see cref="CanConvertSafely(TypeDeclarationSyntax, SyntaxKind, LanguageVersion, LanguageVersion, bool)"/>
    /// </summary>
    /// <param name="declaration">Type declaration</param>
    /// <returns><see langword="true"/> if another build can read the gap differently; otherwise, <see langword="false"/></returns>
    public static bool HasConditionalBoundaryInFrontOfSemicolon(BaseTypeDeclarationSyntax declaration)
    {
        return IsSemicolonBehindClosingBrace(declaration.SemicolonToken)
               && IsGapReadByAnotherBuild(declaration.CloseBraceToken, declaration.SemicolonToken, groupOfOneBranchCounts: true);
    }

    /// <summary>
    /// Determines whether a token is a semicolon behind a closing brace (<see cref="IsSemicolonBehindClosingBrace"/>) that the
    /// formatter keeps, for one of two reasons (FMT-STRUCT-031). Another build configuration can read the brace as the end of
    /// other code, compile other code between the brace and the semicolon, or compile other code in the semicolon's place: a
    /// conditional directive stands directly in front of an extension block (<see cref="IsExtensionBlockBelowConditionalDirective"/>)
    /// or inside any declaration (<see cref="HasConditionalDirectiveInsideDeclaration"/>), or the gap between
    /// the brace and the semicolon — the brace's trailing trivia and the semicolon's leading trivia — holds disabled text, an
    /// <c>#elif</c>, <c>#else</c>, or <c>#endif</c> whose <c>#if</c> stands in front of the gap, or the <c>#if</c> of a group
    /// that has an <c>#elif</c> or <c>#else</c> and whose <c>#endif</c> stands behind the semicolon. Otherwise a group that
    /// opens and closes in the gap without disabled text, a group of one branch that the gap opens, and a directive of no
    /// conditional group keep nothing for this reason. Or the semicolon is the last token of its tree, and a comment, a
    /// directive, or disabled text lies in the gap: a node-level entry point then formats the declaration itself, and removing
    /// the semicolon would leave that text outside the formatted node. In a document, the end of the file follows every
    /// semicolon, so this reason never holds there. The check reads where the directives stand, never their conditions, and no
    /// disabled text
    /// </summary>
    /// <param name="semicolon">The token to check</param>
    /// <returns><see langword="true"/> if the token is such a semicolon and stays; otherwise, <see langword="false"/></returns>
    public static bool KeepsSemicolonBehindClosingBrace(SyntaxToken semicolon)
    {
        if (IsSemicolonBehindClosingBrace(semicolon) == false)
        {
            return false;
        }

        var closeBrace = GetCloseBraceInFrontOfSemicolon(semicolon);

        return IsExtensionBlockBelowConditionalDirective(closeBrace)
               || HasConditionalDirectiveInsideDeclaration(closeBrace)
               || IsGapReadByAnotherBuild(closeBrace, semicolon, groupOfOneBranchCounts: false)
               || (semicolon.GetNextToken(includeZeroWidth: true).IsKind(SyntaxKind.None)
                   && HasMeaningfulTriviaInGap(closeBrace, semicolon));
    }

    /// <summary>
    /// Determines whether a declaration owns a semicolon behind its closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// whose text removal (<see cref="SplitTriviaAroundRemovedSemicolon(SyntaxToken, SyntaxToken, string)"/>) puts what stood
    /// behind the semicolon on its line at the start of a line: the gap's last comment, directive, or disabled text ends its
    /// line, and behind the semicolon on its line stands a comment in the semicolon's trailing trivia, or, with nothing but
    /// whitespace there, a token other than the end of the file — the same reading as the removal's own
    /// (<see cref="IndentLineStart"/>). A documentation comment behind the semicolon, which a documentation mode can make the
    /// next token's leading trivia instead, is not read here: the fixes are withheld for it by its text (SHARED-EMPTY-006,
    /// SHARED-EMPTY-011, SHARED-EMPTY-012)
    /// </summary>
    /// <param name="declaration">Type declaration</param>
    /// <returns><see langword="true"/> if the removal puts what stood behind the semicolon at the start of a line; otherwise, <see langword="false"/></returns>
    public static bool PutsWhatFollowsSemicolonAtLineStart(BaseTypeDeclarationSyntax declaration)
    {
        var semicolon = declaration.SemicolonToken;

        if (IsSemicolonBehindClosingBrace(semicolon) == false)
        {
            return false;
        }

        var inFront = new List<SyntaxTrivia>(declaration.CloseBraceToken.TrailingTrivia);

        inFront.AddRange(semicolon.LeadingTrivia);

        var lastContentIndex = inFront.FindLastIndex(static trivia => IsWhitespaceOrLineBreak(trivia) == false);

        if (lastContentIndex < 0
            || EndsAtLineBreak(inFront, lastContentIndex, out _) == false)
        {
            return false;
        }

        var firstBehind = semicolon.TrailingTrivia.FirstOrDefault(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false);

        if (firstBehind.RawKind != 0)
        {
            return firstBehind.IsKind(SyntaxKind.EndOfLineTrivia) == false;
        }

        return semicolon.GetNextToken(includeZeroWidth: true).IsKind(SyntaxKind.EndOfFileToken) == false;
    }

    /// <summary>
    /// Determines whether the semicolon's text removal puts the closing brace of the type or namespace that contains the
    /// declaration at the start of a line (SHARED-EMPTY-009): the removal puts what stood behind the semicolon on its line at
    /// the start of a line (<see cref="PutsWhatFollowsSemicolonAtLineStart"/>), the next token is a closing brace, and the
    /// semicolon's trailing trivia is whitespace only, so that no ordinary comment between them starts the line instead. A
    /// documentation comment between them, which a documentation mode can make the brace's leading trivia, is not read
    /// here: the fixes are withheld for it by its text (SHARED-EMPTY-012)
    /// </summary>
    /// <param name="declaration">Type declaration</param>
    /// <returns><see langword="true"/> if the removal puts the containing declaration's closing brace at the start of a line; otherwise, <see langword="false"/></returns>
    public static bool PutsContainingClosingBraceAtLineStart(BaseTypeDeclarationSyntax declaration)
    {
        var semicolon = declaration.SemicolonToken;
        var nextToken = semicolon.GetNextToken();

        return PutsWhatFollowsSemicolonAtLineStart(declaration)
               && nextToken.IsKind(SyntaxKind.CloseBraceToken)
               && semicolon.TrailingTrivia.All(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia));
    }

    /// <summary>
    /// Determines whether a declaration owns a semicolon behind its closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// and a comment, a directive, or disabled text lies between that brace and that semicolon, in the brace's trailing trivia or the semicolon's leading trivia.
    /// A fix that would move the semicolon withholds itself for it (RH5404-004)
    /// </summary>
    /// <param name="declaration">Type declaration, enum, or extension block</param>
    /// <returns><see langword="true"/> if such trivia lies in front of the declaration's own semicolon; otherwise, <see langword="false"/></returns>
    public static bool HasMeaningfulTriviaInFrontOfSemicolon(BaseTypeDeclarationSyntax declaration)
    {
        return IsSemicolonBehindClosingBrace(declaration.SemicolonToken)
               && HasMeaningfulTriviaInGap(declaration.CloseBraceToken, declaration.SemicolonToken);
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
    /// Splits the trivia between a closing brace and the token behind the semicolon that follows it as a parse of the text
    /// without that semicolon splits it, once the semicolon's text is removed as FMT-STRUCT-031 states
    /// (<see cref="BuildTriviaBehindRemovedSemicolon"/>): the part a parse gives the brace as trailing trivia, and the part
    /// that leads the token behind the semicolon, in front of that token's own leading trivia
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it (<see cref="IsSemicolonBehindClosingBrace"/>)</param>
    /// <returns>The brace's new trailing trivia, and the trivia that goes in front of the next token's leading trivia</returns>
    public static (SyntaxTriviaList CloseBraceTrailingTrivia, SyntaxTriviaList NextTokenLeadingTrivia) SplitTriviaAroundRemovedSemicolon(SyntaxToken closeBrace,
                                                                                                                                         SyntaxToken semicolon)
    {
        return SplitTriviaAroundRemovedSemicolon(closeBrace, semicolon, null);
    }

    /// <summary>
    /// Splits the trivia between a closing brace and the token behind the semicolon that follows it as
    /// <see cref="SplitTriviaAroundRemovedSemicolon(SyntaxToken, SyntaxToken)"/> does. When the removal puts what stood behind
    /// the semicolon on its line — a comment, or the next token — at the start of a line, behind a comment or directive of
    /// the gap that ends its line, that line starts with the given indentation instead of the whitespace that stood in
    /// front of it behind the semicolon (SHARED-EMPTY-006); at the end of the file nothing is written
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it (<see cref="IsSemicolonBehindClosingBrace"/>)</param>
    /// <param name="lineStartIndentation">
    /// Whitespace that starts the line on which what stood behind the semicolon comes to stand, or <see langword="null"/>
    /// to keep the whitespace behind the semicolon as written
    /// </param>
    /// <returns>The brace's new trailing trivia, and the trivia that goes in front of the next token's leading trivia</returns>
    public static (SyntaxTriviaList CloseBraceTrailingTrivia, SyntaxTriviaList NextTokenLeadingTrivia) SplitTriviaAroundRemovedSemicolon(SyntaxToken closeBrace,
                                                                                                                                         SyntaxToken semicolon,
                                                                                                                                         string lineStartIndentation)
    {
        var remainingTrivia = BuildTriviaBehindRemovedSemicolon(closeBrace, semicolon, lineStartIndentation);
        var trailingCount = CountTrailingTrivia(remainingTrivia);

        return (SyntaxFactory.TriviaList(remainingTrivia.GetRange(0, trailingCount)), SyntaxFactory.TriviaList(remainingTrivia.GetRange(trailingCount, remainingTrivia.Count - trailingCount)));
    }

    /// <summary>
    /// Builds the trivia that stands between the closing brace and the token behind the semicolon once the semicolon is gone.
    /// The whitespace and line breaks directly in front of the semicolon go with it, back to the brace or to the comment,
    /// directive, or disabled text nearest in front of it, and what stood behind the semicolon on its line then follows. When
    /// the comment or directive nearest in front of the semicolon ends its line — a directive always does, a comment does when
    /// a line break lies between it and the semicolon —, exactly one line break stays behind it: what stood behind the
    /// semicolon follows on the next line, and with nothing but whitespace and a line break behind the semicolon on its line,
    /// that whitespace and line break go too. A comment that ends on the semicolon's line keeps what stood behind the
    /// semicolon on its line. With an indentation given, what the removal puts at the start of a line starts with it. Whether
    /// the file ends with a line break is left to the caller
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it</param>
    /// <param name="lineStartIndentation">Whitespace that starts the line on which what stood behind the semicolon comes to stand, or <see langword="null"/></param>
    /// <returns>The trivia between the brace and the next token, in text order</returns>
    private static List<SyntaxTrivia> BuildTriviaBehindRemovedSemicolon(SyntaxToken closeBrace, SyntaxToken semicolon, string lineStartIndentation)
    {
        var inFront = new List<SyntaxTrivia>(closeBrace.TrailingTrivia);

        inFront.AddRange(semicolon.LeadingTrivia);

        var lastContentIndex = inFront.FindLastIndex(static trivia => IsWhitespaceOrLineBreak(trivia) == false);
        var result = inFront.GetRange(0, lastContentIndex + 1);
        var behind = new List<SyntaxTrivia>(semicolon.TrailingTrivia);

        if (lastContentIndex >= 0)
        {
            var endsAtLineBreak = EndsAtLineBreak(inFront, lastContentIndex, out var lineBreakIndex);

            if (lineBreakIndex >= 0)
            {
                // A comment that ends its line before the semicolon's line keeps the line break behind it as its own trivia,
                // so nothing joins the comment's line
                result.Add(inFront[lineBreakIndex]);
            }

            var firstBehindIndex = behind.FindIndex(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false);

            if (endsAtLineBreak
                && firstBehindIndex >= 0
                && behind[firstBehindIndex].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                behind.RemoveRange(0, firstBehindIndex + 1);
            }
            else if (endsAtLineBreak
                     && lineStartIndentation != null)
            {
                IndentLineStart(behind, firstBehindIndex, semicolon, lineStartIndentation);
            }
        }

        result.AddRange(behind);

        return result;
    }

    /// <summary>
    /// Determines whether the comment, directive, or disabled text nearest in front of a removed semicolon ends its line once
    /// the semicolon is gone: a directive always does, a comment does when a line break lies between it and the semicolon
    /// </summary>
    /// <param name="inFront">The trivia between the closing brace and the semicolon, in text order</param>
    /// <param name="lastContentIndex">The index of the last trivia in <paramref name="inFront"/> that is neither whitespace nor a line break</param>
    /// <param name="lineBreakIndex">The index of the line break that stays behind a comment, or -1 when none is needed or found</param>
    /// <returns><see langword="true"/> if what stood behind the semicolon on its line comes to start a line; otherwise, <see langword="false"/></returns>
    private static bool EndsAtLineBreak(List<SyntaxTrivia> inFront, int lastContentIndex, out int lineBreakIndex)
    {
        lineBreakIndex = -1;

        if (SyntaxTriviaUtilities.EndsWithLineBreak(inFront[lastContentIndex]))
        {
            return true;
        }

        lineBreakIndex = inFront.FindIndex(lastContentIndex + 1, static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));

        return lineBreakIndex >= 0;
    }

    /// <summary>
    /// Starts with the given indentation what stood behind a removed semicolon on its line and now starts a line: a comment
    /// there, or, with nothing but whitespace behind the semicolon, the next token, unless the file ends there. The whitespace
    /// that stood in front of it behind the semicolon goes
    /// </summary>
    /// <param name="behind">The trailing trivia of the semicolon, which this method changes</param>
    /// <param name="firstBehindIndex">The index of the first trivia in <paramref name="behind"/> that is not whitespace, or -1</param>
    /// <param name="semicolon">The removed semicolon</param>
    /// <param name="lineStartIndentation">Whitespace that starts the line</param>
    private static void IndentLineStart(List<SyntaxTrivia> behind, int firstBehindIndex, SyntaxToken semicolon, string lineStartIndentation)
    {
        behind.RemoveRange(0, firstBehindIndex >= 0 ? firstBehindIndex : behind.Count);

        if (lineStartIndentation.Length > 0
            && (behind.Count > 0 || semicolon.GetNextToken(includeZeroWidth: true).IsKind(SyntaxKind.EndOfFileToken) == false))
        {
            behind.Insert(0, SyntaxFactory.Whitespace(lineStartIndentation));
        }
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
    /// Determines whether a comment, a directive, or disabled text lies in the gap between a closing brace and the semicolon
    /// behind it: in the brace's trailing trivia or the semicolon's leading trivia
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it</param>
    /// <returns><see langword="true"/> if the gap holds such trivia; otherwise, <see langword="false"/></returns>
    private static bool HasMeaningfulTriviaInGap(SyntaxToken closeBrace, SyntaxToken semicolon)
    {
        return ContainsNonFormattingTrivia(closeBrace.TrailingTrivia)
               || ContainsNonFormattingTrivia(semicolon.LeadingTrivia);
    }

    /// <summary>
    /// Determines whether another build configuration reads the gap between a closing brace and the semicolon behind it
    /// differently: the gap holds disabled text, an <c>#elif</c>, <c>#else</c>, or <c>#endif</c> whose <c>#if</c> stands in
    /// front of the gap or outside the tree, or the <c>#if</c> of a group whose <c>#endif</c> does not stand in the gap — with
    /// <paramref name="groupOfOneBranchCounts"/>, for every such group, otherwise only for a group that has an <c>#elif</c>
    /// or <c>#else</c>. This is the one reading of the gap that SHARED-EMPTY-007 and FMT-STRUCT-031 share
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it</param>
    /// <param name="groupOfOneBranchCounts">Whether the <c>#if</c> of a group without <c>#elif</c> and <c>#else</c> that the gap opens counts</param>
    /// <returns><see langword="true"/> if another build can read the gap differently; otherwise, <see langword="false"/></returns>
    private static bool IsGapReadByAnotherBuild(SyntaxToken closeBrace, SyntaxToken semicolon, bool groupOfOneBranchCounts)
    {
        foreach (var trivia in closeBrace.TrailingTrivia.Concat(semicolon.LeadingTrivia))
        {
            if (trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                || (SyntaxTriviaUtilities.IsConditionalDirective(trivia)
                    && trivia.GetStructure() is DirectiveTriviaSyntax directive
                    && IsGroupReadByAnotherBuild(directive, closeBrace.Span.End, semicolon.SpanStart, groupOfOneBranchCounts)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a closing brace ends an extension block with a conditional directive
    /// (<see cref="SyntaxTriviaUtilities.IsConditionalDirective"/>) in the leading trivia of its first token. Another build can
    /// then compile an unfinished expression in front of the block, such as <c>new</c>, and read the block as its end, the
    /// creation of an object of a type named <c>extension</c>, which the semicolon behind the brace ends (FMT-STRUCT-031)
    /// </summary>
    /// <param name="closeBrace">The closing brace of a type declaration, an enum, an extension block, or a block-scoped namespace</param>
    /// <returns><see langword="true"/> if the brace ends such an extension block; otherwise, <see langword="false"/></returns>
    private static bool IsExtensionBlockBelowConditionalDirective(SyntaxToken closeBrace)
    {
        return closeBrace.Parent is ExtensionBlockDeclarationSyntax extensionBlock
               && extensionBlock.GetLeadingTrivia().Any(SyntaxTriviaUtilities.IsConditionalDirective);
    }

    /// <summary>
    /// Determines whether a conditional directive (<see cref="SyntaxTriviaUtilities.IsConditionalDirective"/>) stands inside
    /// the declaration that owns a closing brace: in the trivia of a token of the declaration behind its first token, up to
    /// the closing brace, the brace's leading trivia included. Another build can then compile only part of the declaration's
    /// tokens and pair the brace with another opening brace (FMT-STRUCT-031). A directive in the leading trivia of the first
    /// token stands in front of the declaration, where it counts for an extension block only
    /// (<see cref="IsExtensionBlockBelowConditionalDirective"/>), and the brace's trailing trivia belongs to the gap
    /// (<see cref="IsGapReadByAnotherBuild"/>); neither is read here
    /// </summary>
    /// <param name="closeBrace">The closing brace of a type declaration, an enum, an extension block, or a block-scoped namespace</param>
    /// <returns><see langword="true"/> if a conditional directive stands inside the declaration; otherwise, <see langword="false"/></returns>
    private static bool HasConditionalDirectiveInsideDeclaration(SyntaxToken closeBrace)
    {
        var declaration = closeBrace.Parent;

        if (declaration == null
            || declaration.ContainsDirectives == false)
        {
            return false;
        }

        var inside = TextSpan.FromBounds(declaration.GetFirstToken(includeZeroWidth: true).Span.End, closeBrace.SpanStart);

        return ConditionalGroupUnitUtilities.GetConditionalDirectives(declaration, inside).Count > 0;
    }

    /// <summary>
    /// Determines whether the conditional group of a directive in the gap between a closing brace and the semicolon behind it
    /// lets another build read the gap differently (<see cref="IsGapReadByAnotherBuild"/>): for an <c>#if</c>, its
    /// <c>#endif</c> does not stand in the gap, and the group counts — every such group with
    /// <paramref name="groupOfOneBranchCounts"/>, otherwise one with an <c>#elif</c> or <c>#else</c>; for an <c>#elif</c>,
    /// <c>#else</c>, or <c>#endif</c>, its <c>#if</c> stands in front of the gap or outside the tree
    /// </summary>
    /// <param name="directive">A conditional directive in the gap</param>
    /// <param name="gapStart">The end of the closing brace</param>
    /// <param name="semicolonStart">The start of the semicolon</param>
    /// <param name="groupOfOneBranchCounts">Whether the <c>#if</c> of a group without <c>#elif</c> and <c>#else</c> counts</param>
    /// <returns><see langword="true"/> if the group lets another build read the gap differently; otherwise, <see langword="false"/></returns>
    private static bool IsGroupReadByAnotherBuild(DirectiveTriviaSyntax directive, int gapStart, int semicolonStart, bool groupOfOneBranchCounts)
    {
        var group = directive.GetRelatedDirectives();

        if (directive.IsKind(SyntaxKind.IfDirectiveTrivia) == false)
        {
            return group[0].IsKind(SyntaxKind.IfDirectiveTrivia) == false
                   || group[0].SpanStart < gapStart;
        }

        var groupEnd = group[group.Count - 1];

        if (groupEnd.IsKind(SyntaxKind.EndIfDirectiveTrivia)
            && groupEnd.SpanStart < semicolonStart)
        {
            return false;
        }

        return groupOfOneBranchCounts
               || group.Exists(static related => related.IsKind(SyntaxKind.ElifDirectiveTrivia) || related.IsKind(SyntaxKind.ElseDirectiveTrivia));
    }

    /// <summary>
    /// Determines whether a semicolon stays behind the closing brace of an empty type, or another build configuration can read
    /// one there, so the braces stay (FMT-STRUCT-018): the formatter keeps the semicolon that follows the brace
    /// (<see cref="KeepsSemicolonBehindClosingBrace"/>), or disabled text leads the next token that stays — the token
    /// behind the brace, or, where that token is the declaration's semicolon the formatter removes, the token behind that
    /// semicolon. The brace's own trailing trivia never holds disabled text, which always follows a directive in leading
    /// trivia. Where that token lies outside the declaration's tree, the given fact decides
    /// </summary>
    /// <param name="declaration">The type declaration, read in its tree</param>
    /// <param name="isRootFollowedByDisabledText">Whether disabled text lies, in the document, in front of the token behind the last token of the declaration's tree</param>
    /// <returns><see langword="true"/> if the braces stay; otherwise, <see langword="false"/></returns>
    private static bool KeepsBracesForSemicolon(TypeDeclarationSyntax declaration, bool isRootFollowedByDisabledText)
    {
        if (KeepsSemicolonBehindClosingBrace(declaration.SemicolonToken))
        {
            return true;
        }

        var nextToken = declaration.CloseBraceToken.GetNextToken(includeZeroWidth: true);

        if (IsSemicolonBehindClosingBrace(nextToken)
            && nextToken == declaration.SemicolonToken)
        {
            if (ContainsDisabledText(nextToken.LeadingTrivia))
            {
                return true;
            }

            nextToken = nextToken.GetNextToken(includeZeroWidth: true);
        }

        return nextToken.IsKind(SyntaxKind.None)
                   ? isRootFollowedByDisabledText
                   : ContainsDisabledText(nextToken.LeadingTrivia);
    }

    /// <summary>
    /// Gets the closing brace in front of a semicolon behind a closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// </summary>
    /// <param name="semicolon">The semicolon</param>
    /// <returns>The closing brace of the declaration that owns the semicolon</returns>
    private static SyntaxToken GetCloseBraceInFrontOfSemicolon(SyntaxToken semicolon)
    {
        return semicolon.Parent switch
               {
                   BaseTypeDeclarationSyntax declaration => declaration.CloseBraceToken,
                   NamespaceDeclarationSyntax declaration => declaration.CloseBraceToken,
                   _ => default
               };
    }

    /// <summary>
    /// Determines whether a trivia list holds disabled text
    /// </summary>
    /// <param name="triviaList">Trivia list</param>
    /// <returns><see langword="true"/> if the list holds disabled text; otherwise, <see langword="false"/></returns>
    private static bool ContainsDisabledText(SyntaxTriviaList triviaList)
    {
        return triviaList.Any(static trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia));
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