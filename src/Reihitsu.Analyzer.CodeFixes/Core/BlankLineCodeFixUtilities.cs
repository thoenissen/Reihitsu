using System.Collections.Generic;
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
/// own code. It also owns the indentation of a statement that these fixes, the RH5103 fix, the RH5123 fix, and the RH5011
/// fix move to a line of its own (SHARED-STMT-007), the indentation of a <c>case</c> or <c>default</c> label that a fix
/// moves onto a new line without laying out the label's <c>switch</c> statement (RH5122-004), and the copy of a line's
/// indentation that every fix writes in front of code (SHARED-FIX-016)
/// </summary>
internal static class BlankLineCodeFixUtilities
{
    #region Methods

    /// <summary>
    /// Copies the whitespace at the start of a line for a line of code that a fix writes (SHARED-FIX-016): each tab in it
    /// becomes one space, and every other character is copied as written. Such a tab stands inside a comment or a string that
    /// starts on an earlier line, where RH5601 does not report it; in the copy it would be code
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="line">Line the whitespace is copied from</param>
    /// <returns>The copy of the whitespace in front of the line's first character that is not whitespace</returns>
    public static string CopyLineIndentation(SourceText sourceText, TextLine line)
    {
        return FormattingTextAnalysisUtilities.GetLeadingWhitespace(FormattingTextAnalysisUtilities.GetLineText(sourceText, line)).Replace('\t', ' ');
    }

    /// <summary>
    /// Gets the indentation of a statement of a block or of a switch section that a code fix moves to the start of a new
    /// line (SHARED-STMT-007): the whitespace in front of the first character that is not whitespace on the line on which
    /// the statement's list opens, copied as <see cref="CopyLineIndentation"/> states, followed by one indentation level. That line is the line of the block's <c>{</c>, or the line of the first token of the section's
    /// first label, its <c>case</c> or <c>default</c> keyword. The first character of that line counts whatever it belongs
    /// to, so every statement list has a column. A statement that belongs to no block and no switch section, such as a
    /// top-level statement, gets no indentation
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="statement"/></param>
    /// <param name="statement">Statement that is moved</param>
    /// <returns>The whitespace that starts the moved statement's line</returns>
    public static string GetMovedStatementIndentation(SourceText sourceText, StatementSyntax statement)
    {
        var openingToken = statement.Parent switch
                           {
                               BlockSyntax block => block.OpenBraceToken,
                               SwitchSectionSyntax { Labels.Count: > 0 } switchSection => switchSection.Labels[0].GetFirstToken(),
                               _ => default
                           };

        if (openingToken.IsKind(SyntaxKind.None))
        {
            return string.Empty;
        }

        var openingLine = sourceText.Lines.GetLineFromPosition(openingToken.SpanStart);

        return CopyLineIndentation(sourceText, openingLine) + new string(' ', SyntaxIndentationUtilities.IndentSize);
    }

    /// <summary>
    /// Gets the indentation of a <c>case</c> or <c>default</c> label that a code fix moves to the start of a new line without
    /// laying out the label's <c>switch</c> statement (RH5122-004): that of the closest label in front of it that belongs to
    /// the same <c>switch</c> statement and starts its line, whichever section it belongs to, and otherwise that of the line
    /// on which the <c>{</c> of the <c>switch</c> statement stands, whatever starts that line, followed by one indentation
    /// level. Either is copied as <see cref="CopyLineIndentation"/> states
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="label"/></param>
    /// <param name="label">Label that is moved. Must belong to a <c>switch</c> statement</param>
    /// <returns>The whitespace that starts the moved label's line</returns>
    public static string GetMovedLabelIndentation(SourceText sourceText, SwitchLabelSyntax label)
    {
        if (FindLabelAbove(sourceText, label) is { } labelAbove)
        {
            return CopyLineIndentation(sourceText, sourceText.Lines.GetLineFromPosition(labelAbove.SpanStart));
        }

        var openingLine = sourceText.Lines.GetLineFromPosition(((SwitchStatementSyntax)label.Parent.Parent).OpenBraceToken.SpanStart);

        return CopyLineIndentation(sourceText, openingLine) + new string(' ', SyntaxIndentationUtilities.IndentSize);
    }

    /// <summary>
    /// Determines whether <see cref="GetMovedLabelIndentation"/> takes the indentation of a label from the line of the
    /// <c>{</c> of its <c>switch</c> statement while that line starts neither with the <c>switch</c> keyword nor with the
    /// <c>{</c>. A fix for the code that starts the line can then put a line break in front of the <c>{</c> and change the
    /// indentation
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="label"/></param>
    /// <param name="label">Label that is moved. Must belong to a <c>switch</c> statement</param>
    /// <returns><see langword="true"/> when other code starts the line the indentation is taken from; otherwise, <see langword="false"/></returns>
    public static bool IsMovedLabelIndentedFromOtherCode(SourceText sourceText, SwitchLabelSyntax label)
    {
        var switchStatement = (SwitchStatementSyntax)label.Parent.Parent;
        var openingLine = sourceText.Lines.GetLineFromPosition(switchStatement.OpenBraceToken.SpanStart);
        var lineStart = openingLine.Start + CopyLineIndentation(sourceText, openingLine).Length;

        return lineStart != switchStatement.SwitchKeyword.SpanStart
               && lineStart != switchStatement.OpenBraceToken.SpanStart
               && FindLabelAbove(sourceText, label) == null;
    }

    /// <summary>
    /// Inserts a blank line in front of the given token, the first token of a statement. When a line break outside any
    /// comment already separates the token from the token before it, one line break is inserted into the token's leading
    /// trivia: at its start, behind the comments there that stand on the line of the token before it (SHARED-COMMENT-013),
    /// so every other comment in front of the token stays with it below the new blank line, or, with
    /// <paramref name="behindLeadingDirectives"/>, behind the last preprocessor directive, so only the trivia behind that
    /// directive stays with the token and everything up to and including the directive stays above the new blank line.
    /// Otherwise the token shares a line with the token before it — directly, or behind a comment that holds every line
    /// break of the gap — and the gap is rebuilt: every comment stays behind the token before it, the whitespace at the end
    /// of that line is removed, and the token moves onto a new line below one blank line, indented as
    /// <see cref="GetMovedStatementIndentation"/> gives
    /// </summary>
    /// <param name="root">Syntax root of a document that contains <paramref name="token"/></param>
    /// <param name="token">First token of the statement that should be preceded by a blank line</param>
    /// <param name="behindLeadingDirectives">
    /// Whether the inserted line break goes directly after the last preprocessor directive in the leading trivia
    /// (SHARED-AFTERBRACE-001, and SHARED-STMT-006 when a directive opens the gap) rather than in front of them
    /// </param>
    /// <returns>The updated syntax root</returns>
    public static SyntaxNode InsertBlankLineBefore(SyntaxNode root, SyntaxToken token, bool behindLeadingDirectives)
    {
        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var previousToken = token.GetPreviousToken();

        if (previousToken.IsKind(SyntaxKind.None)
            || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token))
        {
            var leadingTrivia = token.LeadingTrivia;
            var insertIndex = CommentLineUtilities.CountLeadingTriviaOnPreviousLine(token);

            if (behindLeadingDirectives)
            {
                insertIndex = Math.Max(insertIndex, SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives(leadingTrivia));
            }

            var newLeadingTrivia = leadingTrivia.Insert(insertIndex, SyntaxFactory.EndOfLine(endOfLine));

            return root.ReplaceToken(token, token.WithLeadingTrivia(newLeadingTrivia));
        }

        var targetStatement = token.Parent?.FirstAncestorOrSelf<StatementSyntax>();
        var indentation = targetStatement == null
                              ? string.Empty
                              : GetMovedStatementIndentation(root.SyntaxTree.GetText(), targetStatement);

        // Without a line break in the gap, everything in it stands on the line of the previous token and stays there. The
        // whitespace in front of a comment stays with it, and only the whitespace behind the last one goes
        var staysBehindPreviousToken = TrimTrailingWhitespace(token.LeadingTrivia);
        var newPreviousToken = staysBehindPreviousToken.Count > 0
                                   ? previousToken
                                   : previousToken.WithTrailingTrivia(TrimTrailingWhitespace(previousToken.TrailingTrivia));
        var updatedToken = token.WithLeadingTrivia(CreateBlankLineLeadingTrivia(staysBehindPreviousToken, indentation, endOfLine));

        return root.ReplaceTokens([previousToken, token],
                                  (originalToken, _) => originalToken == previousToken
                                                            ? newPreviousToken
                                                            : updatedToken);
    }

    /// <summary>
    /// Determines whether a member shares a line with a sibling member across a multi-line comment: the member's first token
    /// and the token in front of it, or its last token and the token behind it, are separated by a gap to another member of
    /// the same list whose only line breaks lie inside the text of a comment, so that no line break separates the two tokens
    /// and yet the gap does not stand on one line of the text (<see cref="IsMultiLineCommentGap"/>). A code fix that gives
    /// the member lines of its own could not separate the two and is withheld (SHARED-FIX-020)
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
    /// Determines whether the gap between two adjacent tokens holds a line break only inside the text of a comment: no line
    /// break separates its two tokens (<see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>), and the gap still does
    /// not stand on one line of the text (<see cref="TokenGapUtilities.HasLineBreakBetween"/>). Only a multi-line comment
    /// can stand in such a gap, because every other trivia that holds a line break ends its line
    /// </summary>
    /// <param name="left">Token in front of the gap</param>
    /// <param name="right">Token behind the gap</param>
    /// <returns><see langword="true"/> if the gap's only line breaks lie inside the text of a comment</returns>
    public static bool IsMultiLineCommentGap(SyntaxToken left, SyntaxToken right)
    {
        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(left, right) == false
               && TokenGapUtilities.HasLineBreakBetween(left, right);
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
    public static Task<Document> FormatMemberOnLinesOfItsOwnAsync(Document document,
                                                                  MemberDeclarationSyntax member,
                                                                  CancellationToken cancellationToken)
    {
        return FormatMemberOnLinesOfItsOwnAsync(document, member, FormatNodeInDocumentAsync, cancellationToken);
    }

    /// <summary>
    /// Gives a member lines of its own (SHARED-FIX-007, shared line) and then hands it to the caller to format: a gap on one
    /// line of the text to a sibling member on the member's first or last line gets a line break, and the code behind that
    /// line break starts with the whitespace of the line where the member's chain starts; the closing brace of the member's
    /// list that stands behind the member on its last line gets a line of its own as well, where the chain of the
    /// declaration that owns it starts on a line that begins with a member (SHARED-FIX-007, the closing brace of the list,
    /// <see cref="GetClosingBracesToSeparate"/>). Gaps are broken only when that line begins with a member of the same list
    /// (<see cref="TryGetMemberColumn"/>); on any other line, such as one that begins with the header of a type written on
    /// one line or with the tail of a comment that starts on an earlier line, no gap is broken, and the separators and the
    /// closing brace around the member stay as written. How a gap is broken is <see cref="BreakGaps"/>'s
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
            if (BeginsWithMemberOf(sourceText, root, line, member.Parent))
            {
                indentation = CopyLineIndentation(sourceText, line);

                return true;
            }

            var lineStartToken = GetLineStartToken(root, line);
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
    /// Writes a line break into the gap between two adjacent tokens, as <see cref="BreakGaps"/> writes it: each comment stays
    /// with the token that owns it, the line in front ends without whitespace, and the token behind starts the new line
    /// behind the given indentation (SHARED-FIX-007, a comment in the gap)
    /// </summary>
    /// <param name="replacements">Replacements of the tokens a fix changes, by the original token; the two tokens are added, on top of a replacement that is already there</param>
    /// <param name="left">Token in front of the gap</param>
    /// <param name="right">Token behind the gap</param>
    /// <param name="indentation">Whitespace that starts the new line</param>
    /// <param name="endOfLine">Line break</param>
    public static void BreakGap(Dictionary<SyntaxToken, SyntaxToken> replacements,
                                SyntaxToken left,
                                SyntaxToken right,
                                string indentation,
                                SyntaxTrivia endOfLine)
    {
        var newLeft = replacements.TryGetValue(left, out var replacedLeft) ? replacedLeft : left;
        var newRight = replacements.TryGetValue(right, out var replacedRight) ? replacedRight : right;

        replacements[left] = newLeft.WithTrailingTrivia(CreateLineEndTrailingTrivia(newLeft, endOfLine));
        replacements[right] = newRight.WithLeadingTrivia(CreateLineStartLeadingTrivia(newRight, indentation));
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
    public static bool SharesLineWithSiblingMember(MemberDeclarationSyntax member, SyntaxToken left, SyntaxToken right)
    {
        return IsGapToSiblingMember(member, left, right)
               && TokenGapUtilities.HasLineBreakBetween(left, right) == false;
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
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, CodeFixLineLength.NoLimit, cancellationToken: cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Writes a line break into each gap on one line of the text between a member and a sibling member on its first or last
    /// line (SHARED-FIX-007, shared line), and in front of the closing brace of the member's list where that brace stands
    /// behind the member on its last line, and in front of each closing brace of a list around that one that stands
    /// directly behind a brace so moved on its line (SHARED-FIX-007, the closing brace of the list,
    /// <see cref="GetClosingBracesToSeparate"/>). The line break goes where the trivia that the token in front of the gap
    /// owns ends and the trivia that the token behind the gap owns begins: every comment the token in front owns stays
    /// behind it, with the whitespace in front of it as written, and the whitespace behind the last of them goes; the token
    /// behind keeps every comment it owns, behind the given indentation, which replaces the whitespace in front of them. A
    /// moved closing brace starts with the whitespace of the line where the chain of the declaration that owns it starts
    /// instead (<see cref="TryGetMemberColumn"/>).
    /// Where the document is parsed with documentation comments, a documentation comment in the gap is the leading trivia
    /// of the token behind it and so moves with that token
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="root">Syntax root of <paramref name="document"/></param>
    /// <param name="member">Member</param>
    /// <param name="indentation">Whitespace that starts each line the line breaks in front of a sibling member begin</param>
    /// <param name="separates">Whether the gaps are broken; without, only the annotation is added</param>
    /// <param name="annotation">Annotation the member carries in the result</param>
    /// <returns>The updated document</returns>
    private static Document BreakGaps(Document document,
                                      SyntaxNode root,
                                      MemberDeclarationSyntax member,
                                      string indentation,
                                      bool separates,
                                      out SyntaxAnnotation annotation)
    {
        var endOfLine = SyntaxFactory.EndOfLine(ReihitsuFormatterHelpers.DetectEndOfLine(root));
        var firstToken = member.GetFirstToken();
        var lastToken = member.GetLastToken();
        var previousToken = firstToken.GetPreviousToken();
        var nextToken = lastToken.GetNextToken();
        var breaksBefore = separates && SharesLineWithSiblingMember(member, previousToken, firstToken);
        var breaksAfter = separates && SharesLineWithSiblingMember(member, lastToken, nextToken);
        var sourceText = root.GetText();
        var closingBraces = separates ? GetClosingBracesToSeparate(sourceText, root, member) : [];
        var endsLine = breaksAfter || closingBraces.Count > 0;

        var newMember = member.ReplaceTokens([firstToken, lastToken],
                                             (original, rewritten) =>
                                             {
                                                 if (original == firstToken && breaksBefore)
                                                 {
                                                     rewritten = rewritten.WithLeadingTrivia(CreateLineStartLeadingTrivia(rewritten, indentation));
                                                 }

                                                 return original == lastToken && endsLine
                                                            ? rewritten.WithTrailingTrivia(CreateLineEndTrailingTrivia(rewritten, endOfLine))
                                                            : rewritten;
                                             });
        var memberAnnotation = new SyntaxAnnotation();
        var outerTokens = new Dictionary<SyntaxToken, SyntaxToken>();

        if (breaksBefore)
        {
            outerTokens[previousToken] = previousToken.WithTrailingTrivia(CreateLineEndTrailingTrivia(previousToken, endOfLine));
        }

        if (breaksAfter)
        {
            outerTokens[nextToken] = nextToken.WithLeadingTrivia(CreateLineStartLeadingTrivia(nextToken, indentation));
        }

        for (var index = 0; index < closingBraces.Count; index++)
        {
            var (closingBrace, braceIndentation) = closingBraces[index];

            var newClosingBrace = closingBrace.WithLeadingTrivia(CreateLineStartLeadingTrivia(closingBrace, braceIndentation));

            outerTokens[closingBrace] = index < closingBraces.Count - 1
                                            ? newClosingBrace.WithTrailingTrivia(CreateLineEndTrailingTrivia(newClosingBrace, endOfLine))
                                            : newClosingBrace;
        }

        annotation = memberAnnotation;

        return document.WithSyntaxRoot(root.ReplaceSyntax([member],
                                                          (_, _) => newMember.WithAdditionalAnnotations(memberAnnotation),
                                                          outerTokens.Keys,
                                                          (original, _) => outerTokens[original],
                                                          [],
                                                          (_, rewritten) => rewritten));
    }

    /// <summary>
    /// Gets the closing braces that the shared-line separation gives lines of their own behind a member (SHARED-FIX-007,
    /// the closing brace of the list): the token behind the member's last token, when it is the closing brace of the type,
    /// the extension block, or the namespace whose list holds the member and the gap to it stands on one line of the text,
    /// and then, outward, each token behind a brace so taken that is the closing brace of the declaration around that
    /// brace's owner across a gap on one line of the text, whatever comments that gap holds. The owner is a member of the
    /// list around it, so a brace is taken only where the line where the owner's chain starts begins with a member of that
    /// list, and it then starts with that line's whitespace (<see cref="TryGetMemberColumn"/>, the rule the changed member
    /// is separated by). The chain is followed back, so a fix of a sibling in front of the owner does not change whether
    /// the brace is taken. Any other token behind a brace, such as a semicolon or a member of the list around, a gap that
    /// does not stand on one line of the text, also one whose only line break lies inside a multi-line comment, and a brace
    /// whose owner's chain starts on a line that begins with other code end the run; the braces taken before stay taken
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="member"/></param>
    /// <param name="root">Syntax root that contains <paramref name="member"/></param>
    /// <param name="member">Member</param>
    /// <returns>The closing braces, innermost first, each with the whitespace that starts its new line</returns>
    private static List<(SyntaxToken ClosingBrace, string Indentation)> GetClosingBracesToSeparate(SourceText sourceText,
                                                                                                   SyntaxNode root,
                                                                                                   MemberDeclarationSyntax member)
    {
        var closingBraces = new List<(SyntaxToken ClosingBrace, string Indentation)>();
        var owner = member.Parent;
        var token = member.GetLastToken();

        while (owner is BaseTypeDeclarationSyntax or NamespaceDeclarationSyntax)
        {
            var nextToken = token.GetNextToken();

            if (nextToken.IsKind(SyntaxKind.CloseBraceToken) == false
                || nextToken.Parent != owner
                || TokenGapUtilities.HasLineBreakBetween(token, nextToken)
                || TryGetMemberColumn(sourceText, root, (MemberDeclarationSyntax)owner, out var indentation) == false)
            {
                break;
            }

            closingBraces.Add((nextToken, indentation));
            token = nextToken;
            owner = owner.Parent;
        }

        return closingBraces;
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
    /// Determines whether a gap lies between a member and a sibling member and holds a line break only inside the text of a
    /// comment (<see cref="IsMultiLineCommentGap"/>)
    /// </summary>
    /// <param name="member">Member</param>
    /// <param name="left">Token in front of the gap</param>
    /// <param name="right">Token behind the gap</param>
    /// <returns><see langword="true"/> if a multi-line comment joins the member to a sibling across the gap</returns>
    private static bool IsMultiLineCommentGapToSiblingMember(MemberDeclarationSyntax member, SyntaxToken left, SyntaxToken right)
    {
        return IsGapToSiblingMember(member, left, right)
               && IsMultiLineCommentGap(left, right);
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
    /// <param name="previousLineTrivia">Comments in the token's leading trivia that stay on the line in front of the blank line</param>
    /// <param name="indentation">Indentation of the target's new line</param>
    /// <param name="endOfLine">Line-ending sequence</param>
    /// <returns>The rebuilt leading trivia</returns>
    private static SyntaxTriviaList CreateBlankLineLeadingTrivia(SyntaxTriviaList previousLineTrivia, string indentation, string endOfLine)
    {
        var leadingTrivia = previousLineTrivia.Add(SyntaxFactory.EndOfLine(endOfLine))
                                              .Add(SyntaxFactory.EndOfLine(endOfLine));

        return indentation.Length > 0
                   ? leadingTrivia.Add(SyntaxFactory.Whitespace(indentation))
                   : leadingTrivia;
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
    /// Determines whether a line begins with a member of a list (SHARED-FIX-007, <i>The line begins with a member</i>): the
    /// line's first token starts the line behind nothing but whitespace and comments whose text starts on that line
    /// (<see cref="StartsLineBehindComments"/>), and it is the first token of a member whose parent is the given list
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="root">Syntax root</param>
    /// <param name="line">Line</param>
    /// <param name="list">Declaration or compilation unit whose members are checked</param>
    /// <returns><see langword="true"/> if the line begins with a member of <paramref name="list"/></returns>
    private static bool BeginsWithMemberOf(SourceText sourceText, SyntaxNode root, TextLine line, SyntaxNode list)
    {
        var lineStartToken = GetLineStartToken(root, line);

        return StartsLineBehindComments(sourceText, lineStartToken)
               && lineStartToken.Parent?.AncestorsAndSelf()
                                       .OfType<MemberDeclarationSyntax>()
                                       .TakeWhile(obj => obj.GetFirstToken() == lineStartToken)
                                       .Any(obj => obj.Parent == list) == true;
    }

    /// <summary>
    /// Determines whether a token starts its line: no part of an earlier token reaches into the line, and nothing stands in
    /// front of the token on that line but whitespace and comments whose text starts on that same line. The tail of a comment that starts on an earlier line, or any other trivia, means it does not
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
    /// Determines whether only whitespace stands in front of a label on its line (RH5122-004). The text is read because finding
    /// the token in front of each label costs time in proportion to the number of its siblings
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="label"/></param>
    /// <param name="label">Label to inspect</param>
    /// <returns><see langword="true"/> if the label starts its line; otherwise, <see langword="false"/></returns>
    private static bool StartsLine(SourceText sourceText, SwitchLabelSyntax label)
    {
        var line = sourceText.Lines.GetLineFromPosition(label.SpanStart);

        return FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(line.Start, label.SpanStart));
    }

    /// <summary>
    /// Finds the closest label in front of a label that belongs to the same <c>switch</c> statement and starts its line
    /// (RH5122-004)
    /// </summary>
    /// <param name="sourceText">Text of the document that contains <paramref name="label"/></param>
    /// <param name="label">Label. Must belong to a <c>switch</c> statement</param>
    /// <returns>The label, or <see langword="null"/> when no label in front of it starts its line</returns>
    private static SwitchLabelSyntax FindLabelAbove(SourceText sourceText, SwitchLabelSyntax label)
    {
        return ((SwitchStatementSyntax)label.Parent.Parent).Sections.SelectMany(static section => section.Labels)
                                                                    .TakeWhile(currentLabel => currentLabel != label)
                                                                    .Reverse()
                                                                    .FirstOrDefault(currentLabel => StartsLine(sourceText, currentLabel));
    }

    #endregion // Methods
}