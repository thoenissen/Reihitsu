using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// Shared helpers for code fixes that insert blank lines or give a member lines of its own. It owns the blank line that the
/// statement blank-line fixes, the RH3208 fix, and the RH5030 fix put in front of a statement (SHARED-STMT-004,
/// SHARED-AFTERBRACE-001, SHARED-AFTERBRACE-002); the RH5011 fix still inserts its blank line below <c>break</c> with its
/// own code
/// </summary>
internal static class BlankLineCodeFixUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether <see cref="TryInsertBlankLineBefore"/> can give the statement that starts with the given token a
    /// column. It cannot when the statement shares its line with the token before it, so it would be moved, it sits inside
    /// an object initializer or anonymous object, and the line on which its preceding sibling starts is started by neither
    /// a statement nor a label of its list, or is a label's continuation line with no other statement of its own section
    /// starting its line: the text then holds no column of the list (SHARED-STMT-004, SHARED-AFTERBRACE-002), and a caller
    /// withholds its fix when it registers
    /// </summary>
    /// <param name="root">Syntax root of a document that contains <paramref name="token"/></param>
    /// <param name="token">First token of the statement that should be preceded by a blank line</param>
    /// <returns><see langword="true"/> if the blank line can be inserted</returns>
    public static bool CanInsertBlankLineBefore(SyntaxNode root, SyntaxToken token)
    {
        var previousToken = token.GetPreviousToken();

        return previousToken.IsKind(SyntaxKind.None)
               || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
               || TryGetIndentation(root, token, previousToken, out _);
    }

    /// <summary>
    /// Inserts a blank line in front of the given token, the first token of a statement. When a line break outside any
    /// comment already separates the token from the token before it, one line break is inserted into the token's leading
    /// trivia: at its start, so every comment in front of the token stays with it below the new blank line, or, with
    /// <paramref name="behindLeadingDirectives"/>, behind the last preprocessor directive, so only the trivia behind that
    /// directive stays with the token and everything up to and including the directive stays above the new blank line.
    /// Otherwise the token shares
    /// a line with the token before it — directly, or behind a comment that holds every line break of the gap — and the
    /// gap is rebuilt: the whitespace at the end of the previous line is removed, and the token moves onto a new line
    /// below one blank line, indented like the statements of its block or switch section. Where the text holds no such
    /// column (<see cref="CanInsertBlankLineBefore"/>), nothing is inserted and no column is guessed
    /// </summary>
    /// <param name="root">Syntax root of a document that contains <paramref name="token"/></param>
    /// <param name="token">First token of the statement that should be preceded by a blank line</param>
    /// <param name="behindLeadingDirectives">
    /// Whether the inserted line break goes directly after the last preprocessor directive in the leading trivia
    /// (SHARED-AFTERBRACE-001, and SHARED-STMT-006 when a directive opens the gap) rather than at its start
    /// </param>
    /// <param name="updatedRoot">The updated syntax root, or <paramref name="root"/> unchanged when nothing is inserted</param>
    /// <returns><see langword="false"/> if the statement would be moved and the text holds no column for it</returns>
    public static bool TryInsertBlankLineBefore(SyntaxNode root, SyntaxToken token, bool behindLeadingDirectives, out SyntaxNode updatedRoot)
    {
        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var previousToken = token.GetPreviousToken();

        if (previousToken.IsKind(SyntaxKind.None)
            || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token))
        {
            var leadingTrivia = token.LeadingTrivia;
            var insertIndex = behindLeadingDirectives
                                  ? SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives(leadingTrivia)
                                  : 0;
            var newLeadingTrivia = leadingTrivia.Insert(insertIndex, SyntaxFactory.EndOfLine(endOfLine));

            updatedRoot = root.ReplaceToken(token, token.WithLeadingTrivia(newLeadingTrivia));

            return true;
        }

        if (TryGetIndentation(root, token, previousToken, out var indentation) == false)
        {
            updatedRoot = root;

            return false;
        }

        var newPreviousToken = previousToken.WithTrailingTrivia(TrimTrailingWhitespace(previousToken.TrailingTrivia));
        var updatedToken = token.WithLeadingTrivia(CreateBlankLineLeadingTrivia(token, indentation, endOfLine));

        updatedRoot = root.ReplaceTokens([previousToken, token],
                                         (originalToken, _) => originalToken == previousToken
                                                                   ? newPreviousToken
                                                                   : updatedToken);

        return true;
    }

    /// <summary>
    /// Determines whether a member shares a line with a sibling member across a multi-line comment: the member's first token
    /// and the token in front of it, or its last token and the token behind it, are separated by a gap to another member of
    /// the same list whose only line breaks lie inside the text of a comment, so that no line break separates the two tokens
    /// (<see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>, SHARED-GETONLY-008) and yet the gap does not stand on
    /// one line of the text. Only a multi-line comment can stand in such a gap, because every other trivia that holds a
    /// line break ends its line
    /// </summary>
    /// <param name="member">Member</param>
    /// <returns><see langword="true"/> if a multi-line comment joins the member to a sibling</returns>
    public static bool SharesLineWithSiblingMemberAcrossMultiLineComment(MemberDeclarationSyntax member)
    {
        var firstToken = member.GetFirstToken();
        var lastToken = member.GetLastToken();

        return IsMultiLineCommentGapToSiblingMember(member, firstToken.GetPreviousToken(), firstToken)
               || IsMultiLineCommentGapToSiblingMember(member, lastToken, lastToken.GetNextToken());
    }

    /// <summary>
    /// Gives a member lines of its own as
    /// <see cref="FormatMemberOnLinesOfItsOwnAsync(Document, MemberDeclarationSyntax, Func{Document, SyntaxNode, CancellationToken, Task{Document}}, CancellationToken)"/>
    /// does, and then formats the whole member through the formatter (RH5417-003)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="member">Member</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    public static Task<Document> FormatMemberOnLinesOfItsOwnAsync(Document document, MemberDeclarationSyntax member, CancellationToken cancellationToken)
    {
        return FormatMemberOnLinesOfItsOwnAsync(document, member, FormatNodeInDocumentAsync, cancellationToken);
    }

    /// <summary>
    /// Gives a member lines of its own (SHARED-FIX-007, shared line) and then hands it to the caller to format: a gap on one
    /// line of the text to a sibling member on the member's first or last line gets a line break, and the code behind that
    /// line break starts with the whitespace of the line where the member's chain starts. Gaps are broken only when that line
    /// begins with a member of the same list (<see cref="TryGetMemberColumn"/>); on any other line, such as one that begins
    /// with the header of a type written on one line or with the tail of a comment that starts on an earlier line, no gap is
    /// broken, and the separators around the member stay as written. How a gap is broken is <see cref="BreakGaps"/>'s
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="member">Member</param>
    /// <param name="formatAsync">Formats the given member, which belongs to the given document, and returns the updated document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    public static async Task<Document> FormatMemberOnLinesOfItsOwnAsync(Document document,
                                                                        MemberDeclarationSyntax member,
                                                                        Func<Document, SyntaxNode, CancellationToken, Task<Document>> formatAsync,
                                                                        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var separates = TryGetMemberColumn(sourceText, root, member, out var indentation);
        var newDocument = BreakGaps(document, root, member, indentation ?? string.Empty, separates, out var annotation);
        var node = (await newDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))?.GetAnnotatedNodes(annotation).FirstOrDefault();

        return node == null
                   ? document
                   : await formatAsync(newDocument, node, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the column in which a member separated from the members on its lines starts, as SHARED-FIX-007 states under
    /// <i>The line begins with a member</i> and <i>Where the separated code starts</i>: the whitespace of the line where
    /// the member's chain starts, when that line begins with a member of the same list. The chain is followed from the line
    /// on which the member starts: while a line does not begin with a member and its first token lies inside another member
    /// of the same list that starts on an earlier line, the line on which that member starts takes its place. A line begins
    /// with a member when its first token starts the line behind nothing but whitespace and comments whose text starts on
    /// that line, and is the first token of a member of the same list. The line's first token is the first token that
    /// starts on it; a token that reaches into the line from an earlier line, such as a multi-line string literal, is
    /// followed by a token of the same member, because a member ends with <c>;</c> or <c>}</c>, so both lead to the same
    /// line
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="member"/></param>
    /// <param name="root">Syntax root that contains <paramref name="member"/></param>
    /// <param name="member">Member</param>
    /// <param name="indentation">Whitespace at the start of the line where the chain starts; <see langword="null"/> when that line does not begin with a member</param>
    /// <returns><see langword="true"/> if the line where the member's chain starts begins with a member of the same list; otherwise, <see langword="false"/></returns>
    public static bool TryGetMemberColumn(SourceText sourceText, SyntaxNode root, MemberDeclarationSyntax member, out string indentation)
    {
        var line = sourceText.Lines.GetLineFromPosition(member.SpanStart);

        while (true)
        {
            var lineStartToken = GetLineStartToken(root, line);

            if (StartsLineBehindComments(sourceText, lineStartToken)
                && lineStartToken.Parent?.AncestorsAndSelf()
                                        .OfType<MemberDeclarationSyntax>()
                                        .TakeWhile(obj => obj.GetFirstToken() == lineStartToken)
                                        .Any(obj => obj.Parent == member.Parent) == true)
            {
                indentation = GetLineIndentation(sourceText, line);

                return true;
            }

            var enclosingMember = lineStartToken.Parent?.FirstAncestorOrSelf<MemberDeclarationSyntax>(obj => obj.Parent == member.Parent);

            if (enclosingMember == null
                || enclosingMember.SpanStart >= line.Start)
            {
                indentation = null;

                return false;
            }

            line = sourceText.Lines.GetLineFromPosition(enclosingMember.SpanStart);
        }
    }

    /// <summary>
    /// Gives a member lines of its own on any line, with the given indentation in front of the code behind each line break
    /// (SHARED-ATTR-026), and formats nothing: a gap on one line of the text to a sibling member on the member's first or
    /// last line gets a line break, as <see cref="BreakGaps"/> writes it
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="member">Member</param>
    /// <param name="indentation">Whitespace that starts each line the line breaks begin</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    public static async Task<Document> SeparateMemberAsync(Document document, MemberDeclarationSyntax member, string indentation, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        return root == null
                   ? document
                   : BreakGaps(document, root, member, indentation, true, out _);
    }

    /// <summary>
    /// Formats a node where it stands in its document through the formatter. It is the default formatting step of the
    /// helpers that let their caller format the node they produce, such as
    /// <see cref="ExpressionBodyCodeFixUtilities.ConvertBodyAsync(Document, SyntaxNode, CancellationToken)"/>
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="node">Node, which belongs to <paramref name="document"/></param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The document with the formatted node</returns>
    public static async Task<Document> FormatNodeInDocumentAsync(Document document, SyntaxNode node, CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, cancellationToken).ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Writes a line break into each gap on one line of the text between a member and a sibling member on its first or last
    /// line (SHARED-FIX-007, shared line). The line break goes where the trivia that the token in front of the gap owns
    /// ends and the trivia that the token behind the gap owns begins: every comment the token in front owns stays behind
    /// it, with the whitespace in front of it as written, and the whitespace behind the last of them goes; the token
    /// behind keeps every comment it owns, behind the given indentation, which replaces the whitespace in front of them.
    /// Where the document is parsed with documentation comments, a documentation comment in the gap is the leading trivia
    /// of the token behind it and so moves with that token
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="root">Syntax root of <paramref name="document"/></param>
    /// <param name="member">Member</param>
    /// <param name="indentation">Whitespace that starts each line the line breaks begin</param>
    /// <param name="separates">Whether gaps are broken at all; without, only the annotation is added</param>
    /// <param name="annotation">Annotation the member carries in the result</param>
    /// <returns>The updated document</returns>
    private static Document BreakGaps(Document document, SyntaxNode root, MemberDeclarationSyntax member, string indentation, bool separates, out SyntaxAnnotation annotation)
    {
        var endOfLine = SyntaxFactory.EndOfLine(ReihitsuFormatterHelpers.DetectEndOfLine(root));
        var firstToken = member.GetFirstToken();
        var lastToken = member.GetLastToken();
        var previousToken = firstToken.GetPreviousToken();
        var nextToken = lastToken.GetNextToken();
        var breaksBefore = separates && SharesLineWithSiblingMember(member, previousToken, firstToken);
        var breaksAfter = separates && SharesLineWithSiblingMember(member, lastToken, nextToken);

        var newMember = member.ReplaceTokens([firstToken, lastToken],
                                             (original, rewritten) =>
                                             {
                                                 if (original == firstToken && breaksBefore)
                                                 {
                                                     rewritten = rewritten.WithLeadingTrivia(CreateLineStartLeadingTrivia(rewritten, indentation));
                                                 }

                                                 return original == lastToken && breaksAfter ? rewritten.WithTrailingTrivia(CreateLineEndTrailingTrivia(rewritten, endOfLine)) : rewritten;
                                             });
        var memberAnnotation = new SyntaxAnnotation();

        annotation = memberAnnotation;

        return document.WithSyntaxRoot(root.ReplaceSyntax([member],
                                                          (_, _) => newMember.WithAdditionalAnnotations(memberAnnotation),
                                                          new[] { breaksBefore ? previousToken : default, breaksAfter ? nextToken : default }.Where(obj => obj.RawKind != 0),
                                                          (original, _) => original == previousToken
                                                                               ? original.WithTrailingTrivia(CreateLineEndTrailingTrivia(original, endOfLine))
                                                                               : original.WithLeadingTrivia(CreateLineStartLeadingTrivia(original, indentation)),
                                                          [],
                                                          (_, rewritten) => rewritten));
    }

    /// <summary>
    /// Determines whether a member shares a line with a sibling member across a gap: one of two adjacent tokens on the
    /// member's first or last line belongs to another member of the same list, and the gap between them, whatever
    /// whitespace and comments it holds, stands on one line of the text: it holds no line break, also none inside the text
    /// of a comment (<see cref="TokenGapUtilities.HasLineBreakBetween"/>)
    /// </summary>
    /// <param name="member">Member</param>
    /// <param name="left">Token in front of the gap</param>
    /// <param name="right">Token behind the gap</param>
    /// <returns><see langword="true"/> if the gap separates the member from a sibling on one line</returns>
    private static bool SharesLineWithSiblingMember(MemberDeclarationSyntax member, SyntaxToken left, SyntaxToken right)
    {
        return IsGapToSiblingMember(member, left, right)
               && TokenGapUtilities.HasLineBreakBetween(left, right) == false;
    }

    /// <summary>
    /// Determines whether the gap between two adjacent tokens lies between a member and another member of the same list
    /// </summary>
    /// <param name="member">Member</param>
    /// <param name="left">Token in front of the gap</param>
    /// <param name="right">Token behind the gap</param>
    /// <returns><see langword="true"/> if the token on the other side of the gap belongs to a sibling member</returns>
    private static bool IsGapToSiblingMember(MemberDeclarationSyntax member, SyntaxToken left, SyntaxToken right)
    {
        var siblingToken = left.SpanStart < member.SpanStart ? left : right;

        return siblingToken.Parent?.FirstAncestorOrSelf<MemberDeclarationSyntax>(obj => obj.Parent == member.Parent) is { } sibling
               && sibling != member;
    }

    /// <summary>
    /// Determines whether the gap between a member and a sibling member holds a line break only inside the text of a
    /// comment: no line break separates its two tokens (<see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>), and
    /// the gap still does not stand on one line of the text (<see cref="TokenGapUtilities.HasLineBreakBetween"/>)
    /// </summary>
    /// <param name="member">Member</param>
    /// <param name="left">Token in front of the gap</param>
    /// <param name="right">Token behind the gap</param>
    /// <returns><see langword="true"/> if the gap's only line breaks lie inside the text of a comment</returns>
    private static bool IsMultiLineCommentGapToSiblingMember(MemberDeclarationSyntax member, SyntaxToken left, SyntaxToken right)
    {
        return IsGapToSiblingMember(member, left, right)
               && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(left, right) == false
               && TokenGapUtilities.HasLineBreakBetween(left, right);
    }

    /// <summary>
    /// Builds the trailing trivia of a token that ends its line at a line break the shared-line separation writes: the
    /// token's own trailing trivia without the whitespace behind its last comment, and the line break
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="endOfLine">Line break</param>
    /// <returns>The rebuilt trailing trivia</returns>
    private static SyntaxTriviaList CreateLineEndTrailingTrivia(SyntaxToken token, SyntaxTrivia endOfLine)
    {
        return TrimTrailingWhitespace(token.TrailingTrivia).Add(endOfLine);
    }

    /// <summary>
    /// Builds the leading trivia of a token that starts a new line behind a line break the shared-line separation writes:
    /// the given indentation, and then the token's own leading trivia behind the whitespace in front of it
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="indentation">Whitespace that starts the line</param>
    /// <returns>The rebuilt leading trivia</returns>
    private static SyntaxTriviaList CreateLineStartLeadingTrivia(SyntaxToken token, string indentation)
    {
        var ownTrivia = token.LeadingTrivia.SkipWhile(obj => obj.IsKind(SyntaxKind.WhitespaceTrivia));

        return indentation.Length > 0
                   ? SyntaxFactory.TriviaList(ownTrivia.Prepend(SyntaxFactory.Whitespace(indentation)))
                   : SyntaxFactory.TriviaList(ownTrivia);
    }

    /// <summary>
    /// Builds the target token's leading trivia after moving it onto a new line below a blank line
    /// </summary>
    /// <param name="token">Target token</param>
    /// <param name="indentation">Indentation of the target's new line</param>
    /// <param name="endOfLine">Line-ending sequence</param>
    /// <returns>The rebuilt leading trivia</returns>
    private static SyntaxTriviaList CreateBlankLineLeadingTrivia(SyntaxToken token, string indentation, string endOfLine)
    {
        var targetLeadingTrivia = token.LeadingTrivia;
        var suffixStart = 0;

        while (suffixStart < targetLeadingTrivia.Count && targetLeadingTrivia[suffixStart].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            suffixStart++;
        }

        var newLeadingTriviaItems = new List<SyntaxTrivia>(targetLeadingTrivia.Count - suffixStart + 3)
                                    {
                                        SyntaxFactory.EndOfLine(endOfLine),
                                        SyntaxFactory.EndOfLine(endOfLine)
                                    };

        if (indentation.Length > 0)
        {
            newLeadingTriviaItems.Add(SyntaxFactory.Whitespace(indentation));
        }

        newLeadingTriviaItems.AddRange(targetLeadingTrivia.Skip(suffixStart));

        return SyntaxFactory.TriviaList(newLeadingTriviaItems);
    }

    /// <summary>
    /// Removes horizontal whitespace from the end of a trivia list
    /// </summary>
    /// <param name="trivia">Trivia to trim</param>
    /// <returns>The trimmed trivia</returns>
    private static SyntaxTriviaList TrimTrailingWhitespace(SyntaxTriviaList trivia)
    {
        while (trivia.Count > 0 && trivia[trivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            trivia = trivia.RemoveAt(trivia.Count - 1);
        }

        return trivia;
    }

    /// <summary>
    /// Gets the indentation to apply after moving the target token onto its own line. Normally this is the target
    /// statement's syntactic nesting depth, which is canonical: it self-corrects a stray extra space or tab on the previous
    /// statement's line instead of propagating it. That canonical value does not exist when an object initializer or
    /// anonymous object sits between the statement and its nearest brace scope, because neither is a level -
    /// <see cref="SyntaxIndentationUtilities.ComputeStatementIndentLevel"/> has no way to turn "one more initializer" into
    /// the anchor-derived column the formatter's own alignment contributors would place it at. In that situation the column
    /// is read from the text as written (SHARED-STMT-004), from the line on which the target's own preceding sibling in its
    /// statement list starts, since that line has not moved. The anchor has to be the target's actual preceding sibling
    /// rather than merely the innermost statement enclosing <paramref name="previousToken"/>: when the preceding sibling
    /// itself has an unbraced embedded body ("if (Check()) Baz();"), <paramref name="previousToken"/> sits inside that
    /// embedded statement, one level deeper than the sibling whose column the target must actually match. Only a line that
    /// a statement or a label of the target's list starts holds that column (see <see cref="TryGetListIndentation"/>)
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="token">Target token</param>
    /// <param name="previousToken">Token before the target</param>
    /// <param name="indentation">
    /// Indentation to apply to the target after moving it to its own line; <see langword="null"/> when the text holds no
    /// column of the target's statement list
    /// </param>
    /// <returns><see langword="false"/> if the text holds no column of the target's statement list</returns>
    private static bool TryGetIndentation(SyntaxNode root, SyntaxToken token, SyntaxToken previousToken, out string indentation)
    {
        var targetStatement = token.Parent?.FirstAncestorOrSelf<StatementSyntax>();

        if (targetStatement == null)
        {
            indentation = string.Empty;

            return true;
        }

        if (SyntaxIndentationUtilities.HasAnchorScopeAncestor(targetStatement))
        {
            var sourceText = root.SyntaxTree.GetText();
            var previousStatement = GetPrecedingSiblingStatement(targetStatement);
            var anchorLine = sourceText.Lines.GetLineFromPosition(previousStatement?.SpanStart ?? previousToken.SpanStart);
            var lineStartToken = GetLineStartToken(root, anchorLine);

            return TryGetListIndentation(sourceText, targetStatement, lineStartToken, anchorLine, out indentation);
        }

        indentation = new string(' ', SyntaxIndentationUtilities.ComputeStatementIndentLevel(targetStatement) * SyntaxIndentationUtilities.IndentSize);

        return true;
    }

    /// <summary>
    /// Gets the column, as written, of the statements of the target's block or switch section inside an object initializer
    /// or anonymous object, from what starts the anchor line (SHARED-STMT-004). When the first token of a statement of the
    /// target's block, or of any section of the same switch, starts the line, that line's column is used; when the first
    /// token of a label of the same switch starts it, the column one level deeper
    /// (<see cref="SyntaxIndentationUtilities.ComputeAnchorDerivedIndentation"/>). When the line is a continuation line of
    /// such a label, the column is read from another statement of the target's own section that starts its line, such as
    /// the section's <c>break;</c>. Anything else - the tail of a comment that starts on an earlier line, a wrapped
    /// continuation, a nested statement, a closing brace - is that construct's layout: the text then holds no column of
    /// the list, and the method gives none
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="targetStatement">Statement being moved</param>
    /// <param name="lineStartToken">First token that starts on <paramref name="anchorLine"/> or behind it</param>
    /// <param name="anchorLine">Line on which the target's preceding sibling starts</param>
    /// <param name="indentation">Indentation to apply to the target; <see langword="null"/> when the text holds no column of the list</param>
    /// <returns><see langword="false"/> if the text holds no column of the list</returns>
    private static bool TryGetListIndentation(SourceText sourceText, StatementSyntax targetStatement, SyntaxToken lineStartToken, TextLine anchorLine, out string indentation)
    {
        var switchStatement = (targetStatement.Parent as SwitchSectionSyntax)?.Parent as SwitchStatementSyntax;
        var label = lineStartToken.Parent?.FirstAncestorOrSelf<SwitchLabelSyntax>();
        var isLabelOfSwitch = switchStatement != null && label?.Parent?.Parent == switchStatement;

        indentation = null;

        if (StartsLineBehindComments(sourceText, lineStartToken) == false)
        {
            return false;
        }

        if (isLabelOfSwitch
            && label?.GetFirstToken() != lineStartToken)
        {
            var lineStartingStatement = ((SwitchSectionSyntax)targetStatement.Parent).Statements.FirstOrDefault(statement => statement != targetStatement
                                                                                                                             && StartsLineBehindComments(sourceText, statement.GetFirstToken()));

            if (lineStartingStatement != null)
            {
                indentation = GetLineIndentation(sourceText, sourceText.Lines.GetLineFromPosition(lineStartingStatement.SpanStart));
            }

            return indentation != null;
        }

        var startsListStatement = lineStartToken.Parent?.AncestorsAndSelf()
                                                       .OfType<StatementSyntax>()
                                                       .TakeWhile(statement => statement.GetFirstToken() == lineStartToken)
                                                       .Any(statement => statement.Parent == targetStatement.Parent
                                                                         || (switchStatement != null && statement.Parent?.Parent == switchStatement)) == true;

        if (startsListStatement || isLabelOfSwitch)
        {
            indentation = SyntaxIndentationUtilities.ComputeAnchorDerivedIndentation(targetStatement, anchorLine, GetLineIndentation(sourceText, anchorLine));
        }

        return indentation != null;
    }

    /// <summary>
    /// Determines whether a token starts its line in the sense of SHARED-STMT-004: no part of an earlier token reaches into
    /// the line, and nothing stands in front of the token on that line but whitespace and comments whose text starts on that
    /// same line. The tail of a comment that starts on an earlier line, or any other trivia, means it does not
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="token">Token to check</param>
    /// <returns><see langword="true"/> if the token starts its line</returns>
    private static bool StartsLineBehindComments(SourceText sourceText, SyntaxToken token)
    {
        var lineStart = sourceText.Lines.GetLineFromPosition(token.SpanStart).Start;
        var previousToken = token.GetPreviousToken();

        return previousToken.Span.End <= lineStart
               && previousToken.TrailingTrivia.Concat(token.LeadingTrivia)
                                              .Where(trivia => trivia.Span.End > lineStart && trivia.SpanStart < token.SpanStart)
                                              .All(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                                                             || (SyntaxTriviaUtilities.IsCommentTrivia(trivia) && trivia.SpanStart >= lineStart));
    }

    /// <summary>
    /// Gets the first token that starts on a line or behind it; a token that starts on an earlier line and reaches into the
    /// line, such as a multi-line literal, is skipped
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="line">Line</param>
    /// <returns>The first token that starts at or behind the start of <paramref name="line"/></returns>
    private static SyntaxToken GetLineStartToken(SyntaxNode root, TextLine line)
    {
        var lineStartToken = root.FindToken(line.Start);

        return lineStartToken.SpanStart < line.Start
                   ? lineStartToken.GetNextToken()
                   : lineStartToken;
    }

    /// <summary>
    /// Gets the leading whitespace of a line
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="line">Line</param>
    /// <returns>The whitespace in front of the line's first character that is not whitespace</returns>
    private static string GetLineIndentation(SourceText sourceText, TextLine line)
    {
        return FormattingTextAnalysisUtilities.GetLeadingWhitespace(FormattingTextAnalysisUtilities.GetLineText(sourceText, line));
    }

    /// <summary>
    /// Gets the statement immediately preceding <paramref name="statement"/> in its own statement list
    /// </summary>
    /// <param name="statement">Statement whose preceding sibling should be found</param>
    /// <returns>The preceding sibling statement, or <see langword="null"/> when there is none</returns>
    private static StatementSyntax GetPrecedingSiblingStatement(StatementSyntax statement)
    {
        if (statement.Parent is BlockSyntax block)
        {
            return block.Statements.TakeWhile(currentStatement => currentStatement != statement)
                                   .LastOrDefault();
        }

        if (statement.Parent is SwitchSectionSyntax switchSection)
        {
            return switchSection.Statements.TakeWhile(currentStatement => currentStatement != statement)
                                           .LastOrDefault();
        }

        return null;
    }

    #endregion // Methods
}