using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of which comment documents a declaration and which is an ordinary comment (SHARED-COMMENT-001). The
/// analyzers and their code fixes read it for the rules about comments, and the formatter reads it for the line a comment
/// stands on and for the space it lacks next to code (<see cref="CommentTouchUtilities"/>)
/// </summary>
public static class DocumentingCommentUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the trivia is an ordinary comment (SHARED-COMMENT-001): a <c>//</c> or <c>/* */</c> comment, or a
    /// <c>///</c> or <c>/** */</c> comment that documents nothing (<see cref="IsDocumentingComment"/>). With
    /// <see cref="DocumentationMode.None"/> the compiler lexes documentation comments as ordinary comments, so their text
    /// decides which kind they are
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is an ordinary comment</returns>
    public static bool IsOrdinaryComment(SyntaxTrivia trivia)
    {
        return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
               && IsDocumentingComment(trivia, IsDocumentationComment) == false;
    }

    /// <summary>
    /// Determines whether the trivia is a <c>///</c> or <c>/** */</c> comment as the compiler reads it while it parses
    /// documentation comments, whether or not it documents a declaration. Where the compiler does not parse them, the text of
    /// the comment gives the same verdict
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a documentation comment</returns>
    public static bool IsDocumentationComment(SyntaxTrivia trivia)
    {
        return trivia.Kind() switch
               {
                   SyntaxKind.SingleLineCommentTrivia => DocumentationCommentUtilities.IsDocumentationLine(trivia.ToString()),
                   SyntaxKind.MultiLineCommentTrivia => IsMultiLineDocumentationText(trivia.ToString()),
                   _ => SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia)
               };
    }

    /// <summary>
    /// Determines whether the trivia is a documentation comment that documents a declaration, as the compiler reads it
    /// (SHARED-COMMENT-001): it is one of the comments that start at <see cref="GetDocumentingCommentsStart"/>, or it is
    /// written behind other code and would be one of them if documentation comments were parsed: without them, such a comment
    /// is trivia of the token in front of it instead of the declaration's. A caller that checks every comment in front of a
    /// token gets that position once instead
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <param name="isDocumentationComment">
    /// Determines whether a trivia is a documentation comment, as for <see cref="GetDocumentingCommentsStart"/>
    /// </param>
    /// <returns><see langword="true"/> if the trivia documents a declaration</returns>
    public static bool IsDocumentingComment(SyntaxTrivia trivia, Func<SyntaxTrivia, bool> isDocumentationComment)
    {
        if (isDocumentationComment(trivia) == false)
        {
            return false;
        }

        if (trivia.FullSpan.Start < trivia.Token.SpanStart)
        {
            return GetDocumentingCommentsStart(trivia.Token, isDocumentationComment) is int start
                   && trivia.FullSpan.Start >= start;
        }

        return IsDocumentingNextDeclaration(trivia, isDocumentationComment);
    }

    /// <summary>
    /// Determines whether the trivia is a documentation comment that documents nothing (SHARED-COMMENT-001), as the compiler
    /// reads it, whether or not documentation comments are parsed. Such a comment is an ordinary comment
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a documentation comment that documents no declaration</returns>
    public static bool IsDocumentationOfNothing(SyntaxTrivia trivia)
    {
        return IsDocumentationComment(trivia)
               && IsDocumentingComment(trivia, IsDocumentationComment) == false;
    }

    /// <summary>
    /// Gets the position the documentation of a declaration starts at, as the compiler reads it (SHARED-COMMENT-001). Every
    /// documentation comment from this position up to the token documents the declaration: it stands in the leading trivia of
    /// the first token of a type, a delegate, a member, or an enum member, and no later documentation comment follows it there
    /// with an ordinary comment or a directive between the two
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="isDocumentationComment">
    /// Determines whether a trivia is a documentation comment: <see cref="IsDocumentationComment"/>, or a check of the trivia
    /// kind alone if the documentation comments of the tree are parsed
    /// </param>
    /// <returns>
    /// The start of the first documentation comment that documents the declaration, or <see langword="null"/> if the token
    /// does not start a documentable declaration or no documentation comment stands in front of it
    /// </returns>
    public static int? GetDocumentingCommentsStart(SyntaxToken token, Func<SyntaxTrivia, bool> isDocumentationComment)
    {
        // Checked first, so that a token that starts no declaration costs no scan of the comments in front of it
        if (GetDeclarationStartingWith(token) == null)
        {
            return null;
        }

        var documentingIndex = GetFirstDocumentingIndex(token.LeadingTrivia, isDocumentationComment);

        return documentingIndex < 0
                   ? null
                   : token.LeadingTrivia[documentingIndex].FullSpan.Start;
    }

    /// <summary>
    /// Gets the index of the first documentation comment that documents a declaration directly behind the given trivia: no
    /// later documentation comment follows it with an ordinary comment or a directive between the two (SHARED-COMMENT-001).
    /// The trivia may be the leading trivia of the declaration, or the trivia a rewrite would leave in front of it
    /// </summary>
    /// <param name="triviaInFrontOfDeclaration">The trivia in front of the declaration</param>
    /// <param name="isDocumentationComment">Determines whether a trivia is a documentation comment</param>
    /// <returns>The index, or <c>-1</c> if the trivia holds no documentation comment</returns>
    public static int GetFirstDocumentingIndex(SyntaxTriviaList triviaInFrontOfDeclaration, Func<SyntaxTrivia, bool> isDocumentationComment)
    {
        var firstDocumentingIndex = -1;

        for (var triviaIndex = triviaInFrontOfDeclaration.Count - 1; triviaIndex >= 0; triviaIndex--)
        {
            var trivia = triviaInFrontOfDeclaration[triviaIndex];

            if (isDocumentationComment(trivia))
            {
                firstDocumentingIndex = triviaIndex;
            }
            else if (firstDocumentingIndex >= 0
                     && (SyntaxTriviaUtilities.IsCommentTrivia(trivia) || trivia.IsDirective))
            {
                break;
            }
        }

        return firstDocumentingIndex;
    }

    /// <summary>
    /// Gets the documentation comments that document the declaration starting with the given token, in source order
    /// (SHARED-COMMENT-001). The documentation comments of the tree have to be parsed
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The documentation comments; empty when the token starts no documentable declaration or none documents it</returns>
    public static ImmutableArray<DocumentationCommentTriviaSyntax> GetDocumentingComments(SyntaxToken token)
    {
        // Checked first, so that a token that starts no declaration costs no scan of the comments in front of it
        if (token.HasLeadingTrivia == false
            || GetDeclarationStartingWith(token) == null)
        {
            return [];
        }

        var documentingIndex = GetFirstDocumentingIndex(token.LeadingTrivia, SyntaxTriviaUtilities.IsDocumentationCommentTrivia);

        if (documentingIndex < 0)
        {
            return [];
        }

        return token.LeadingTrivia.Skip(documentingIndex)
                                  .Select(static trivia => trivia.GetStructure())
                                  .OfType<DocumentationCommentTriviaSyntax>()
                                  .ToImmutableArray();
    }

    /// <summary>
    /// Gets the documentation comments of every declaration of a syntax tree (<see cref="GetDocumentingComments"/>), so
    /// that the comments that count are looked up once for all comments in front of a declaration
    /// </summary>
    /// <param name="root">Root of the tree, whose documentation comments are parsed</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The documentation comments of each documented declaration, in source order</returns>
    public static IEnumerable<ImmutableArray<DocumentationCommentTriviaSyntax>> GetDocumentingCommentsOfDeclarations(SyntaxNode root,
                                                                                                                     CancellationToken cancellationToken)
    {
        foreach (var token in root.DescendantTokens())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var documentationComments = GetDocumentingComments(token);

            if (documentationComments.IsEmpty == false)
            {
                yield return documentationComments;
            }
        }
    }

    /// <summary>
    /// Gets the documentable declaration that starts with the given token: a type, a delegate, a member, or an enum
    /// member, ahead of its attribute lists and modifiers. A token without text, such as a missing one, starts none
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The declaration, or <see langword="null"/> if the token does not start one</returns>
    public static MemberDeclarationSyntax GetDeclarationStartingWith(SyntaxToken token)
    {
        if (token.Span.IsEmpty)
        {
            return null;
        }

        // A node starts with the token exactly when both start at the same position. Looking up the first token of each
        // node instead would descend through the whole nesting again on every level
        for (var node = token.Parent; node != null; node = node.Parent)
        {
            if (node.FullSpan.Start != token.FullSpan.Start)
            {
                return null;
            }

            if (node is MemberDeclarationSyntax declaration)
            {
                return declaration is BaseNamespaceDeclarationSyntax or GlobalStatementSyntax or IncompleteMemberSyntax
                           ? null
                           : declaration;
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether a documentation comment in the trailing trivia of a token, where only a tree without parsed
    /// documentation comments holds one, documents the declaration behind that token
    /// </summary>
    /// <param name="trailingComment">The comment</param>
    /// <param name="isDocumentationComment">Determines whether a trivia is a documentation comment</param>
    /// <returns><see langword="true"/> if the comment documents the declaration behind it</returns>
    private static bool IsDocumentingNextDeclaration(SyntaxTrivia trailingComment, Func<SyntaxTrivia, bool> isDocumentationComment)
    {
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(trailingComment.Token);

        if (GetDeclarationStartingWith(nextToken) == null)
        {
            return false;
        }

        var triviaFromComment = trailingComment.Token.TrailingTrivia.Where(trivia => trivia.FullSpan.Start >= trailingComment.FullSpan.Start)
                                                                    .Concat(nextToken.LeadingTrivia);

        return GetFirstDocumentingIndex(SyntaxFactory.TriviaList(triviaFromComment), isDocumentationComment) == 0;
    }

    /// <summary>
    /// Determines whether multi-line comment text opens a documentation comment, as the compiler decides it
    /// (SHARED-COMMENT-001). The empty comment <c>/**/</c> and a comment that starts with <c>/***</c> do not
    /// </summary>
    /// <param name="text">Comment text</param>
    /// <returns><see langword="true"/> if the text starts with <c>/**</c> and neither a <c>*</c> nor a <c>/</c> stands behind it</returns>
    private static bool IsMultiLineDocumentationText(string text)
    {
        return text.StartsWith("/**", StringComparison.Ordinal)
               && text.StartsWith("/**/", StringComparison.Ordinal) == false
               && text.StartsWith("/***", StringComparison.Ordinal) == false;
    }

    #endregion // Methods
}