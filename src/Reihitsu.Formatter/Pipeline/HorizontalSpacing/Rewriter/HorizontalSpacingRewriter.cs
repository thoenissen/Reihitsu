using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.HorizontalSpacing.Utilities;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rewriter;

/// <summary>
/// Syntax rewriter that visits each token and normalizes horizontal spacing
/// between adjacent tokens on the same line. It delegates every spacing decision to <see cref="SpacingPolicy"/>, and the
/// trivia edit to <see cref="TrailingWhitespaceWriter"/> for every gap except the one behind a label's colon: there the
/// decided count applies to every run of whitespace in the gap, also in front of and between comments (FMT-SPACE-042), so
/// the rewriter rebuilds that gap's trivia itself. The space a comment lacks next to code is no decision about the gap, but
/// about the comment and the token it touches, so <see cref="CommentSpaceWriter"/> inserts it last (FMT-SPACE-046).
/// The gaps between the tokens in front of the first token the entry point writes back stay as written
/// </summary>
internal sealed class HorizontalSpacingRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The first token the entry point writes back, or <see langword="default"/> when it writes back everything. The text in
    /// front of it, its leading trivia included, stays as it stands in the document
    /// </summary>
    private readonly SyntaxToken _firstWrittenToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="firstWrittenToken">
    /// The first token the entry point writes back, or <see langword="default"/> when it writes back everything. The tokens
    /// in front of it keep their spacing, and a comment in its leading trivia gets no missing space (FMT-PIPE-010)
    /// </param>
    /// <param name="cancellationToken">Cancellation token</param>
    public HorizontalSpacingRewriter(SyntaxToken firstWrittenToken, CancellationToken cancellationToken)
    {
        _firstWrittenToken = firstWrittenToken;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Adds the decided number of spaces to a trivia list, or nothing when no space is decided
    /// </summary>
    /// <param name="triviaList">The trivia list to extend</param>
    /// <param name="desiredSpaces">The number of spaces the spacing policy decided for the gap</param>
    /// <returns>The trivia list with the spaces appended</returns>
    private static SyntaxTriviaList AddSpaces(SyntaxTriviaList triviaList, int desiredSpaces)
    {
        return desiredSpaces > 0
                   ? triviaList.Add(SyntaxFactory.Whitespace(new string(' ', desiredSpaces)))
                   : triviaList;
    }

    /// <summary>
    /// Builds the trailing trivia of a label's colon in front of the statement on its line (FMT-SPACE-042): the decided
    /// spaces in front of each comment the colon carries and behind the last of them, inserted where the author wrote none,
    /// so the gap reads <c>: /* c */ </c> for the one space <see cref="SpacingPolicy"/> decides there, whatever whitespace
    /// stood there
    /// </summary>
    /// <param name="trailingTrivia">The colon's trailing trivia, which holds no line break</param>
    /// <param name="desiredSpaces">The number of spaces <see cref="SpacingPolicy"/> decided for the gap behind the colon</param>
    /// <returns>The trailing trivia with every run of whitespace made the decided number of spaces</returns>
    private static SyntaxTriviaList BuildTrailingTriviaBehindLabelColon(SyntaxTriviaList trailingTrivia, int desiredSpaces)
    {
        var newTrailingTrivia = SyntaxFactory.TriviaList();

        foreach (var trivia in trailingTrivia.Where(static obj => obj.IsKind(SyntaxKind.WhitespaceTrivia) == false))
        {
            newTrailingTrivia = AddSpaces(newTrailingTrivia, desiredSpaces).Add(trivia);
        }

        return AddSpaces(newTrailingTrivia, desiredSpaces);
    }

    /// <summary>
    /// Builds the leading trivia of the first token of a statement behind a label's colon on the same line (FMT-SPACE-042):
    /// the decided spaces behind each comment the token carries, such as a <c>/** */</c> comment, inserted where the author
    /// wrote none. The spaces in front of the first such comment are the ones the colon's trailing trivia ends with
    /// (<see cref="BuildTrailingTriviaBehindLabelColon"/>)
    /// </summary>
    /// <param name="leadingTrivia">The token's leading trivia, which holds no line break</param>
    /// <param name="desiredSpaces">The number of spaces <see cref="SpacingPolicy"/> decided for the gap behind the colon</param>
    /// <returns>The leading trivia with every run of whitespace made the decided number of spaces</returns>
    private static SyntaxTriviaList BuildLeadingTriviaBehindLabelColon(SyntaxTriviaList leadingTrivia, int desiredSpaces)
    {
        var newLeadingTrivia = SyntaxFactory.TriviaList();

        foreach (var trivia in leadingTrivia.Where(static obj => obj.IsKind(SyntaxKind.WhitespaceTrivia) == false))
        {
            newLeadingTrivia = AddSpaces(newLeadingTrivia.Add(trivia), desiredSpaces);
        }

        return newLeadingTrivia;
    }

    /// <summary>
    /// Applies the spacing decision for the gap in front of a token to the whitespace in the token's own leading trivia when
    /// that trivia ends with a comment. Normally only the whitespace between the last comment and the token is edited:
    /// removed when no space is allowed in front of the token, and set to the decided number of spaces otherwise. Behind a
    /// label's colon, the whole leading trivia is rebuilt, so every comment in it is followed by the decided number of
    /// spaces (FMT-SPACE-042)
    /// </summary>
    /// <param name="token">The token whose leading trivia should be normalized</param>
    /// <returns>The token with the gap behind the comment in its leading trivia normalized</returns>
    /// <remarks>
    /// The gap in front of a token is split across two trivia lists once a comment sits in it: the part before the
    /// comment belongs to the previous token's trailing trivia, the part after it to this token's leading trivia.
    /// The whitespace in front of the comment is kept as written (FMT-SPACE-014), so the rule's decision is applied
    /// to the part behind the comment: <c>[Obsolete /** why */ ]</c> loses the space RH6014 reports, and
    /// <c>case (1, 2) /** why */when b:</c> gets the space in front of <c>when</c>. Behind a label's colon, every comment
    /// the token carries gets the decided spaces behind it (FMT-SPACE-042, <see cref="BuildLeadingTriviaBehindLabelColon"/>). A gap
    /// without a decision keeps its whitespace. A gap that holds a line break — also the one that ends a <c>///</c> comment — is indentation and stays
    /// as it is (FMT-SPACE-001)
    /// </remarks>
    private static SyntaxToken NormalizeGapBehindLeadingComment(SyntaxToken token)
    {
        var leadingTrivia = token.LeadingTrivia;
        var whitespaceCount = leadingTrivia.Count > 0 && leadingTrivia[leadingTrivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia) ? 1 : 0;
        var commentIndex = leadingTrivia.Count - whitespaceCount - 1;

        if (commentIndex < 0
            || SyntaxTriviaUtilities.IsCommentTrivia(leadingTrivia[commentIndex]) == false)
        {
            return token;
        }

        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        if (previousToken.RawKind == 0
            || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token))
        {
            return token;
        }

        var desiredSpaces = SpacingPolicy.GetDesiredSpacesAfter(previousToken, token);

        if (desiredSpaces.HasValue == false)
        {
            return token;
        }

        if (LabelColonSpacingUtilities.IsGapBehindLabelColon(previousToken, token))
        {
            return token.WithLeadingTrivia(BuildLeadingTriviaBehindLabelColon(leadingTrivia, desiredSpaces.Value));
        }

        var desiredWhitespace = new string(' ', desiredSpaces.Value);
        var currentWhitespace = whitespaceCount == 1 ? leadingTrivia[leadingTrivia.Count - 1].ToFullString() : string.Empty;

        if (currentWhitespace == desiredWhitespace)
        {
            return token;
        }

        var newLeadingTrivia = whitespaceCount == 1
                                   ? leadingTrivia.RemoveAt(leadingTrivia.Count - 1)
                                   : leadingTrivia;

        if (desiredSpaces.Value > 0)
        {
            newLeadingTrivia = newLeadingTrivia.Add(SyntaxFactory.Whitespace(desiredWhitespace));
        }

        return token.WithLeadingTrivia(newLeadingTrivia);
    }

    /// <summary>
    /// Applies the spacing decision for the gap behind a token to the whitespace in the token's trailing trivia. A gap with a
    /// line break stays as it is (FMT-SPACE-001)
    /// </summary>
    /// <param name="token">The token to edit</param>
    /// <param name="originalToken">The same token as it stands in the tree</param>
    /// <param name="nextToken">The token behind the gap in the tree</param>
    /// <returns>The token with the gap behind it normalized</returns>
    private static SyntaxToken NormalizeGapBehindToken(SyntaxToken token, SyntaxToken originalToken, SyntaxToken nextToken)
    {
        if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(originalToken, nextToken))
        {
            return token;
        }

        var desiredSpaces = SpacingPolicy.GetDesiredSpacesAfter(originalToken, nextToken);

        // Behind a label's colon, the decided count applies to every run of whitespace in the gap, also in front of and
        // between the comments in it (FMT-SPACE-042), so the comment exemption below does not apply to that gap
        if (desiredSpaces.HasValue
            && LabelColonSpacingUtilities.IsGapBehindLabelColon(originalToken, nextToken))
        {
            return token.WithTrailingTrivia(BuildTrailingTriviaBehindLabelColon(token.TrailingTrivia, desiredSpaces.Value));
        }

        // No spacing rule reads the leading trivia of the next token, so a comment the next token carries there is
        // invisible to the rules that decided `desiredSpaces` above. They answer for the gap in front of that token,
        // but the whitespace they rewrite sits in front of the comment, so NoSpaceSpacingRule collapses `_a /** x */;` to `_a/** x */;` -
        // it only ever sees `_a` and `;`. Exempting that gap keeps the author's space in front of the comment.
        //
        // The exemption is deliberately one-sided. A comment in the left token's own trailing trivia does not move
        // the whitespace the rules target, so exempting that side as well would suppress the normalization every
        // "no space before X" rule performs and leave the formatter emitting output RH6002, RH6003 and RH6014 report.
        if (nextToken.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia))
        {
            return token;
        }

        if (desiredSpaces.HasValue)
        {
            return TrailingWhitespaceWriter.SetTrailingWhitespace(token, desiredSpaces.Value);
        }

        // Collapse multiple consecutive spaces to a single space
        return TrailingWhitespaceWriter.CollapseMultipleTrailingSpaces(token);
    }

    #endregion // Methods

    #region CSharpSyntaxRewriter

    /// <inheritdoc/>
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        token = base.VisitToken(token);

        // The entry point keeps the text in front of its first written token as it stands in the document, so a gap changed
        // there would only move the tokens the indentation phase aligns the written lines to
        if (token.RawKind == 0
            || token.SpanStart < _firstWrittenToken.SpanStart)
        {
            return token;
        }

        // The gap behind the token is decided from the token as it stands in the tree: a rewritten token is detached, so
        // it has no parent and no next token for the rules to inspect
        var originalToken = token;
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(originalToken);

        token = NormalizeGapBehindLeadingComment(token);

        if (originalToken != _firstWrittenToken)
        {
            token = CommentSpaceWriter.InsertMissingSpaceInFront(token, originalToken);
        }

        if (nextToken.RawKind == 0)
        {
            // Behind the last token with text, only the end of the file can still carry a comment that touches the token
            nextToken = originalToken.GetNextToken(includeZeroWidth: true);
        }
        else
        {
            token = NormalizeGapBehindToken(token, originalToken, nextToken);
        }

        return CommentSpaceWriter.InsertMissingSpacesBehind(token, originalToken, nextToken);
    }

    #endregion // CSharpSyntaxRewriter
}