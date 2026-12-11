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
    /// where the directives stand, never their conditions (SHARED-FIX-009)
    /// </summary>
    /// <param name="declaration">Type declaration</param>
    /// <returns><see langword="true"/> if another build can read the gap differently; otherwise, <see langword="false"/></returns>
    public static bool HasConditionalBoundaryInFrontOfSemicolon(BaseTypeDeclarationSyntax declaration)
    {
        if (IsSemicolonBehindClosingBrace(declaration.SemicolonToken) == false)
        {
            return false;
        }

        return declaration.CloseBraceToken.TrailingTrivia.Any(static trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia))
               || declaration.SemicolonToken.LeadingTrivia.Any(static trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia))
               || SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives(declaration, TextSpan.FromBounds(declaration.CloseBraceToken.Span.End, declaration.SemicolonToken.SpanStart));
    }

    /// <summary>
    /// Determines whether a declaration owns a semicolon behind its closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// whose text removal (<see cref="SplitTriviaAroundRemovedSemicolon(SyntaxToken, SyntaxToken, string)"/>) puts what stood
    /// behind the semicolon on its line at the start of a line: the gap's last comment, directive, or disabled text ends its
    /// line, and behind the semicolon on its line stands a comment or a token other than the end of the file — in the
    /// semicolon's trailing trivia, or, with nothing but whitespace there, in the next token's leading trivia or as that token
    /// itself, so that a documentation comment counts in every documentation mode (SHARED-EMPTY-006, SHARED-EMPTY-011)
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

        var nextToken = semicolon.GetNextToken(includeZeroWidth: true);

        return nextToken.IsKind(SyntaxKind.EndOfFileToken) == false
               || nextToken.LeadingTrivia.Any(static trivia => IsWhitespaceOrLineBreak(trivia) == false);
    }

    /// <summary>
    /// Determines whether the semicolon's text removal puts the closing brace of the type or namespace that contains the
    /// declaration at the start of a line (SHARED-EMPTY-009): the removal puts what stood behind the semicolon on its line at
    /// the start of a line (<see cref="PutsWhatFollowsSemicolonAtLineStart"/>), the next token is a closing brace, and
    /// nothing but whitespace stands between the semicolon and that brace — neither in the semicolon's trailing trivia nor
    /// in the brace's leading trivia, so that a comment between them, which then starts the line instead, is found in every
    /// documentation mode
    /// </summary>
    /// <param name="declaration">Type declaration</param>
    /// <returns><see langword="true"/> if the removal puts the containing declaration's closing brace at the start of a line; otherwise, <see langword="false"/></returns>
    public static bool PutsContainingClosingBraceAtLineStart(BaseTypeDeclarationSyntax declaration)
    {
        var semicolon = declaration.SemicolonToken;
        var nextToken = semicolon.GetNextToken();

        return PutsWhatFollowsSemicolonAtLineStart(declaration)
               && nextToken.IsKind(SyntaxKind.CloseBraceToken)
               && semicolon.TrailingTrivia.All(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia))
               && nextToken.LeadingTrivia.All(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia));
    }

    /// <summary>
    /// Determines whether a declaration owns a semicolon behind its closing brace (<see cref="IsSemicolonBehindClosingBrace"/>)
    /// and a comment, a directive, or disabled text lies between that brace and that semicolon, in the brace's trailing trivia or the semicolon's leading trivia.
    /// The fixes that format a type declaration or an enum are withheld for it (RH5110-005, RH5404-004)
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
    /// Splits the trivia between a closing brace and the token behind the semicolon that follows it as a parse of the text
    /// without that semicolon splits it, once the semicolon's text is removed as FMT-STRUCT-031 states
    /// (<see cref="BuildTriviaBehindRemovedSemicolon"/>): the part a parse gives the brace as trailing trivia, and the part
    /// that leads the token behind the semicolon, in front of that token's own leading trivia
    /// </summary>
    /// <param name="closeBrace">The closing brace</param>
    /// <param name="semicolon">The semicolon behind it (<see cref="IsSemicolonBehindClosingBrace"/>)</param>
    /// <returns>The brace's new trailing trivia, and the trivia that goes in front of the next token's leading trivia</returns>
    public static (SyntaxTriviaList CloseBraceTrailingTrivia, SyntaxTriviaList NextTokenLeadingTrivia) SplitTriviaAroundRemovedSemicolon(SyntaxToken closeBrace, SyntaxToken semicolon)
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
    public static (SyntaxTriviaList CloseBraceTrailingTrivia, SyntaxTriviaList NextTokenLeadingTrivia) SplitTriviaAroundRemovedSemicolon(SyntaxToken closeBrace, SyntaxToken semicolon, string lineStartIndentation)
    {
        var remainingTrivia = BuildTriviaBehindRemovedSemicolon(closeBrace, semicolon, lineStartIndentation);
        var trailingCount = CountTrailingTrivia(remainingTrivia);

        return (SyntaxFactory.TriviaList(remainingTrivia.GetRange(0, trailingCount)),
                SyntaxFactory.TriviaList(remainingTrivia.GetRange(trailingCount, remainingTrivia.Count - trailingCount)));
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