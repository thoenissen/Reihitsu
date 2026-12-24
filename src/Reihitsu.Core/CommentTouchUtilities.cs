using System;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of where a comment lacks a space next to code (SHARED-TOUCH): RH6025 reports the comment, its code fix
/// inserts the space, and the formatter writes the same space (FMT-SPACE-046). Each side of a comment is decided by the token
/// it touches there, never by the token on its other side
/// </summary>
public static class CommentTouchUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a comment that touches the end of the token needs a space there (SHARED-TOUCH-002 to
    /// SHARED-TOUCH-004)
    /// </summary>
    /// <param name="token">The token in front of the comment</param>
    /// <returns><see langword="true"/> if the token has text and no comment may touch its end; otherwise, <see langword="false"/></returns>
    public static bool NeedsSpaceBehind(SyntaxToken token)
    {
        return token.Span.IsEmpty == false
               && TightTokenUtilities.TakesNoSpaceBehind(token) == false
               && IsUsuallyTightBehind(token) == false;
    }

    /// <summary>
    /// Determines whether a comment that touches the start of the token needs a space there (SHARED-TOUCH-002,
    /// SHARED-TOUCH-003)
    /// </summary>
    /// <param name="token">The token behind the comment</param>
    /// <returns><see langword="true"/> if the token has text and no comment may touch its start; otherwise, <see langword="false"/></returns>
    public static bool NeedsSpaceInFront(SyntaxToken token)
    {
        return token.Span.IsEmpty == false
               && TightTokenUtilities.TakesNoSpaceInFront(token) == false
               && IsUsuallyTightInFront(token) == false;
    }

    /// <summary>
    /// Determines on which sides a comment touches code without the space it needs there. Whether the comment is one that
    /// counts is not checked
    /// </summary>
    /// <param name="comment">A comment of a syntax tree</param>
    /// <returns>Whether the space in front of the comment and the one behind it are missing</returns>
    public static (bool InFront, bool Behind) GetMissingSpaces(SyntaxTrivia comment)
    {
        var token = comment.Token;
        var commentSpan = comment.FullSpan;
        var isLeading = commentSpan.Start < token.SpanStart;
        var previousToken = isLeading ? SyntaxTokenNavigationUtilities.GetPreviousToken(token) : token;
        var nextToken = isLeading ? token : SyntaxTokenNavigationUtilities.GetNextToken(token);

        var isMissingInFront = previousToken.Span.End == commentSpan.Start
                               && NeedsSpaceBehind(previousToken);
        var isMissingBehind = nextToken.SpanStart == commentSpan.End
                              && SyntaxTriviaUtilities.EndsWithLineBreak(comment) == false
                              && NeedsSpaceInFront(nextToken);

        return (isMissingInFront, isMissingBehind);
    }

    /// <summary>
    /// Determines whether the trivia is a comment that counts as touching code (SHARED-TOUCH-001): an ordinary comment, which
    /// one that documents a declaration is not. A comment that starts with <c>/***</c> documents nothing, as the compiler
    /// reads it, whether or not documentation comments are parsed
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> if the trivia is such a comment; otherwise, <see langword="false"/></returns>
    public static bool IsCountedComment(SyntaxTrivia trivia)
    {
        return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
               && DocumentingCommentUtilities.IsDocumentingComment(trivia, IsReadAsDocumentation) == false;
    }

    /// <summary>
    /// Determines whether the compiler reads the trivia as a documentation comment when it parses them
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> if the trivia is a documentation comment to the compiler; otherwise, <see langword="false"/></returns>
    private static bool IsReadAsDocumentation(SyntaxTrivia trivia)
    {
        return DocumentingCommentUtilities.IsDocumentationComment(trivia)
               && (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                   && trivia.ToString().StartsWith("/***", StringComparison.Ordinal)) == false;
    }

    /// <summary>
    /// Determines whether the token is usually written without a space behind it, although no spacing requirement decides that
    /// gap (SHARED-TOUCH-003): the <c>~</c> of a finalizer and the opening brace of an interpolation
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is such a token; otherwise, <see langword="false"/></returns>
    private static bool IsUsuallyTightBehind(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.TildeToken => token.Parent is DestructorDeclarationSyntax,
                   SyntaxKind.OpenBraceToken => token.Parent is InterpolationSyntax,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the token is usually written without a space in front of it, although no spacing requirement decides
    /// that gap (SHARED-TOUCH-003): a label's colon, the closing brace and the format colon of an interpolation, the <c>*</c>
    /// of a pointer type or a function pointer, the <c>?</c> of a <c>class?</c> constraint, and the <c>(</c> of a positional
    /// pattern behind its type
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is such a token; otherwise, <see langword="false"/></returns>
    private static bool IsUsuallyTightInFront(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.ColonToken => token.Parent is SwitchLabelSyntax or LabeledStatementSyntax or InterpolationFormatClauseSyntax,
                   SyntaxKind.CloseBraceToken => token.Parent is InterpolationSyntax,
                   SyntaxKind.AsteriskToken => token.Parent is PointerTypeSyntax or FunctionPointerTypeSyntax,
                   SyntaxKind.QuestionToken => token.Parent is ClassOrStructConstraintSyntax,
                   SyntaxKind.OpenParenToken => token.Parent is PositionalPatternClauseSyntax { Parent: RecursivePatternSyntax { Type: not null } },
                   _ => false
               };
    }

    #endregion // Methods
}