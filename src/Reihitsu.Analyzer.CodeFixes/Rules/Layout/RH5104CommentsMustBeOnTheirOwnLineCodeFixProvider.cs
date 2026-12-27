using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5104CommentsMustBeOnTheirOwnLineAnalyzer"/>. It moves the comment above the whole code
/// it stands behind, so that the fixes the comment withholds are offered again (RH5104-010, SHARED-FIX-017)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider))]
public class RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnosticSpan">Diagnostic span</param>
    /// <param name="targetLineStart">Start position of the line above which the comment goes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          TextSpan diagnosticSpan,
                                                          int targetLineStart,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var commentLine = sourceText.Lines.GetLineFromPosition(diagnosticSpan.Start);
        var targetLine = sourceText.Lines.GetLineFromPosition(targetLineStart);
        var commentText = sourceText.ToString(diagnosticSpan);
        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var (spanToRemove, removalReplacement) = GetCommentRemoval(sourceText,
                                                                   diagnosticSpan,
                                                                   BlankLineCodeFixUtilities.CopyLineIndentation(sourceText, commentLine),
                                                                   endOfLine);

        var updatedText = sourceText.Replace(spanToRemove, removalReplacement);
        var insertionText = $"{BlankLineCodeFixUtilities.CopyLineIndentation(sourceText, targetLine)}{commentText}{endOfLine}";

        return document.WithText(updatedText.Replace(new TextSpan(targetLineStart, 0), insertionText));
    }

    /// <summary>
    /// Gets the span to remove when moving the comment, and the text that replaces it. A multi-line
    /// comment that carries the only line break between surrounding code is replaced with a line break
    /// instead of nothing, so removing it does not join the two sides onto one line (RH5103)
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="diagnosticSpan">Comment span</param>
    /// <param name="indentation">Indentation to restore if the removal would otherwise join two lines</param>
    /// <param name="endOfLine">The document's detected end-of-line sequence</param>
    /// <returns>The adjusted span to replace and its replacement text</returns>
    private static (TextSpan SpanToRemove, string Replacement) GetCommentRemoval(SourceText sourceText,
                                                                                 TextSpan diagnosticSpan,
                                                                                 string indentation,
                                                                                 string endOfLine)
    {
        var startLine = sourceText.Lines.GetLineFromPosition(diagnosticSpan.Start);
        var endPosition = diagnosticSpan.Length == 0 ? diagnosticSpan.End : diagnosticSpan.End - 1;
        var endLine = sourceText.Lines.GetLineFromPosition(endPosition);
        var hasCodeBeforeComment = string.IsNullOrWhiteSpace(sourceText.ToString(TextSpan.FromBounds(startLine.Start,
                                                                                                     diagnosticSpan.Start))) == false;
        var hasCodeAfterComment = string.IsNullOrWhiteSpace(sourceText.ToString(TextSpan.FromBounds(diagnosticSpan.End, endLine.End))) == false;
        var replacementStart = diagnosticSpan.Start;
        var replacementEnd = diagnosticSpan.End;

        if (hasCodeBeforeComment == false && hasCodeAfterComment)
        {
            replacementEnd = SkipTrailingHorizontalWhitespace(sourceText, replacementEnd, endLine.End);

            return (TextSpan.FromBounds(replacementStart, replacementEnd), string.Empty);
        }

        if (hasCodeBeforeComment && hasCodeAfterComment == false)
        {
            replacementStart = SkipLeadingHorizontalWhitespace(sourceText, replacementStart, startLine.Start);

            return (TextSpan.FromBounds(replacementStart, replacementEnd), string.Empty);
        }

        replacementEnd = SkipTrailingHorizontalWhitespace(sourceText, replacementEnd, endLine.End);

        if (startLine.LineNumber != endLine.LineNumber)
        {
            replacementStart = SkipLeadingHorizontalWhitespace(sourceText, replacementStart, startLine.Start);

            return (TextSpan.FromBounds(replacementStart, replacementEnd), endOfLine + indentation);
        }

        return (TextSpan.FromBounds(replacementStart, replacementEnd), string.Empty);
    }

    /// <summary>
    /// Finds the target line, above which the comment goes (RH5104-010): the line on which the code starts that the comment
    /// stands behind, or otherwise the comment's own line, and from there the line on which the documentation comments and
    /// attribute lists above a declaration start
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="lines">Lines of the source text</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <param name="targetLineStart">Start position of the target line</param>
    /// <returns>
    /// <see langword="false"/> if one of the lines found above the comment's line starts outside the member for which it was
    /// found, so that the comment would leave that member (RH5104-007)
    /// </returns>
    private static bool TryFindTargetLine(SyntaxNode root,
                                          TextLineCollection lines,
                                          int commentStart,
                                          out int targetLineStart)
    {
        var commentLineStart = lines.GetLineFromPosition(commentStart).Start;
        var codeInFront = GetCodeInFrontOfComment(root, commentLineStart, commentStart);

        targetLineStart = commentLineStart;

        if (codeInFront != null)
        {
            targetLineStart = lines.GetLineFromPosition(codeInFront.SpanStart).Start;

            if (targetLineStart != commentLineStart
                && StartsOutsideMember(root, targetLineStart, codeInFront))
            {
                return false;
            }
        }

        while (GetDeclarationWithPartsAbove(root, targetLineStart) is { } declaration)
        {
            var firstToken = declaration.GetFirstToken();
            var partsStart = DocumentingCommentUtilities.GetDocumentingCommentsStart(firstToken, SyntaxTriviaUtilities.IsDocumentationCommentTrivia)
                                 ?? firstToken.SpanStart;

            targetLineStart = lines.GetLineFromPosition(partsStart).Start;

            if (StartsOutsideMember(root, targetLineStart, declaration))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Gets the innermost statement, member, list element, or other code of RH5104-010 that ends directly in front of the
    /// comment. The comma behind an element belongs to it. A line that starts with a closing brace has no such code, because
    /// the comment is a remark on the end of the body, unless the line begins inside a literal
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="commentLineStart">Start position of the line on which the comment starts</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <returns>The code, or <see langword="null"/> if the comment stands behind none</returns>
    private static SyntaxNode GetCodeInFrontOfComment(SyntaxNode root, int commentLineStart, int commentStart)
    {
        var token = GetTokenInFrontOfComment(root, commentStart);

        if (token.Span.End <= commentLineStart
            || (GetFirstTokenOfLine(root, commentLineStart).IsKind(SyntaxKind.CloseBraceToken)
                && StartsInsideLiteral(root, commentLineStart) == false))
        {
            return null;
        }

        var list = token.IsKind(SyntaxKind.CommaToken) ? token.Parent : null;

        if (list != null)
        {
            token = token.GetPreviousToken();
        }

        for (var node = token.Parent; node != null && node.Span.End <= token.Span.End; node = node.Parent)
        {
            if (list != null)
            {
                if (node.Parent == list)
                {
                    return node;
                }
            }
            else if (node is BaseListSyntax)
            {
                return node.Parent;
            }
            else if (IsCodeWithCommentBehind(node))
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether a comment behind the last token of the node goes above the node (RH5104-010)
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is code of its own; <see langword="false"/> for the body of a member or a function and for a part of other code</returns>
    private static bool IsCodeWithCommentBehind(SyntaxNode node)
    {
        return node switch
               {
                   BlockSyntax block => block.Parent is not
                                                     (
                                                         MemberDeclarationSyntax
                                                         or AccessorDeclarationSyntax
                                                         or LocalFunctionStatementSyntax
                                                         or AnonymousFunctionExpressionSyntax
                                                     ),
                   StatementSyntax
                   or UsingDirectiveSyntax
                   or AccessorDeclarationSyntax
                   or SwitchExpressionArmSyntax
                   or AttributeListSyntax
                   or MemberDeclarationSyntax => true,
                   _ => IsListElement(node)
               };
    }

    /// <summary>
    /// Determines whether the node is an element of a comma-separated list that a comma or the closing bracket of the list
    /// follows
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is such an element</returns>
    private static bool IsListElement(SyntaxNode node)
    {
        var nextToken = node.GetLastToken().GetNextToken();

        // Inside these lists, only a comma or the closing bracket can follow an element
        return nextToken.Parent == node.Parent
               && (nextToken.IsKind(SyntaxKind.CommaToken)
                   || node.Parent is BaseArgumentListSyntax
                                  or BaseParameterListSyntax
                                  or AttributeListSyntax
                                  or AttributeArgumentListSyntax
                                  or TypeArgumentListSyntax
                                  or TypeParameterListSyntax
                                  or FunctionPointerParameterListSyntax
                                  or ArrayRankSpecifierSyntax
                                  or InitializerExpressionSyntax
                                  or AnonymousObjectCreationExpressionSyntax
                                  or CollectionExpressionSyntax
                                  or TupleExpressionSyntax
                                  or TupleTypeSyntax
                                  or ParenthesizedVariableDesignationSyntax
                                  or ListPatternSyntax
                                  or PropertyPatternClauseSyntax
                                  or PositionalPatternClauseSyntax);
    }

    /// <summary>
    /// Gets the declaration that the line starts with, at one of its attribute lists or behind them, when its documentation
    /// comments or its first attribute list start on an earlier line. The attribute lists of the assembly, of the module, and
    /// of a lambda expression belong to no declaration
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="lineStart">Start position of the line</param>
    /// <returns>The declaration, or <see langword="null"/> if nothing of it stands above the line</returns>
    private static SyntaxNode GetDeclarationWithPartsAbove(SyntaxNode root, int lineStart)
    {
        var token = GetFirstTokenOfLine(root, lineStart);

        if (token.SpanStart < lineStart)
        {
            return null;
        }

        for (var node = token.Parent; node != null; node = node.Parent)
        {
            var attributeLists = AttributeTargetUtilities.GetAttributeLists(node);

            if (node is CompilationUnitSyntax or LambdaExpressionSyntax
                || (node is not MemberDeclarationSyntax && attributeLists.Count == 0))
            {
                continue;
            }

            var firstToken = node.GetFirstToken();

            if (token != firstToken
                && attributeLists.Any(attributeList => attributeList.SpanStart == token.SpanStart
                                                       || attributeList.GetLastToken().GetNextToken() == token) == false)
            {
                continue;
            }

            if (firstToken.SpanStart < lineStart
                || DocumentingCommentUtilities.GetDocumentingCommentsStart(firstToken, SyntaxTriviaUtilities.IsDocumentationCommentTrivia)
                   < lineStart)
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether the first token of the line stands in front of the innermost member that holds the node, or that the
    /// node is. A namespace and a top-level statement are no members here
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="lineStart">Start position of the line, on which the node or its documentation starts</param>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the line starts outside the member; <see langword="false"/> if it starts inside it, or if no member holds the node</returns>
    private static bool StartsOutsideMember(SyntaxNode root, int lineStart, SyntaxNode node)
    {
        var member = node.AncestorsAndSelf()
                         .FirstOrDefault(static ancestor => ancestor is MemberDeclarationSyntax
                                                                     and not (BaseNamespaceDeclarationSyntax or GlobalStatementSyntax));

        return member != null
               && GetFirstTokenOfLine(root, lineStart).SpanStart < member.SpanStart;
    }

    /// <summary>
    /// Gets the last token that starts in front of the comment
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <returns>The token</returns>
    private static SyntaxToken GetTokenInFrontOfComment(SyntaxNode root, int commentStart)
    {
        var token = root.FindToken(commentStart);

        return token.SpanStart >= commentStart
                   ? token.GetPreviousToken()
                   : token;
    }

    /// <summary>
    /// Gets the first token that ends behind the start of the line
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="lineStart">Start position of the line</param>
    /// <returns>The token, which starts on an earlier line when the line begins inside it</returns>
    private static SyntaxToken GetFirstTokenOfLine(SyntaxNode root, int lineStart)
    {
        var token = root.FindToken(lineStart);

        return token.Span.End <= lineStart
                   ? token.GetNextToken()
                   : token;
    }

    /// <summary>
    /// Determines whether the target line begins inside a literal, an interpolated string, or a comment that began on an
    /// earlier line. Inserting the comment above such a line would put it inside that literal or comment, so the fix is
    /// withheld for it
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="lineStart">Start position of the target line</param>
    /// <returns><see langword="true"/> if the line begins inside a literal, an interpolated string, or a comment</returns>
    private static bool StartsInsideLiteralOrComment(SyntaxNode root, int lineStart)
    {
        var trivia = root.FindTrivia(lineStart);

        return (trivia.FullSpan.Start < lineStart
                && trivia.FullSpan.End > lineStart
                && SyntaxTriviaUtilities.IsCommentTrivia(trivia))
               || StartsInsideLiteral(root, lineStart);
    }

    /// <summary>
    /// Determines whether the line begins inside a literal or an interpolated string that began on an earlier line
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="lineStart">Start position of the line</param>
    /// <returns><see langword="true"/> if the line begins inside a literal or an interpolated string</returns>
    private static bool StartsInsideLiteral(SyntaxNode root, int lineStart)
    {
        var token = root.FindToken(lineStart);

        return (token.SpanStart < lineStart
                && token.Span.End > lineStart)
               || token.Parent?.AncestorsAndSelf()
                              .OfType<InterpolatedStringExpressionSyntax>()
                              .Any(interpolatedString => interpolatedString.SpanStart < lineStart
                                                         && interpolatedString.Span.End > lineStart) == true;
    }

    /// <summary>
    /// Determines whether the comment stands directly behind the literal or interpolated string inside which its line begins,
    /// so that it is open whether it describes the literal or the code around it (RH5104-006)
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="lineStart">Start position of the line on which the comment starts</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <returns><see langword="true"/> if the token in front of the comment ends such a literal</returns>
    private static bool StandsDirectlyBehindLiteral(SyntaxNode root, int lineStart, int commentStart)
    {
        var token = GetTokenInFrontOfComment(root, commentStart);
        var literalStart = token.Parent is InterpolatedStringExpressionSyntax interpolatedString && token == interpolatedString.StringEndToken
                               ? interpolatedString.SpanStart
                               : token.SpanStart;

        return literalStart < lineStart
               && token.Span.End > lineStart;
    }

    /// <summary>
    /// Determines whether another comment or a directive stands between the start of the target line and the comment. The fix
    /// would move the comment in front of it, and so reverse the order the author wrote the comments in or take the comment
    /// out of its directive branch, so it is withheld until the other comment has left (RH5104-007). The documentation
    /// comments of the declaration that starts the target line count only on the comment's line
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="targetLineStart">Start position of the target line</param>
    /// <param name="commentLineStart">Start position of the line on which the comment starts</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <returns><see langword="true"/> if another comment or a directive stands there</returns>
    private static bool WouldPassCommentOrDirective(SyntaxNode root,
                                                    int targetLineStart,
                                                    int commentLineStart,
                                                    int commentStart)
    {
        var firstToken = GetFirstTokenOfLine(root, targetLineStart);

        return commentStart > targetLineStart
               && root.DescendantTrivia(TextSpan.FromBounds(targetLineStart, commentStart))
                      .Any(trivia => trivia.FullSpan.Start >= targetLineStart
                                     && trivia.FullSpan.Start < commentStart
                                     && (trivia.IsDirective
                                         || (SyntaxTriviaUtilities.IsCommentTrivia(trivia)
                                             && (trivia.FullSpan.End > commentLineStart
                                                 || trivia.Token != firstToken
                                                 || DocumentingCommentUtilities.IsDocumentingComment(trivia,
                                                                                                     SyntaxTriviaUtilities.IsDocumentationCommentTrivia) == false))));
    }

    /// <summary>
    /// Determines whether only whitespace stands between the comment and a directive on the line on which the comment starts.
    /// A reported comment on such a line stands behind a token, so without the comment the directive would stand behind that
    /// token, where the compiler rejects it (RH5104-011)
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <param name="commentLineEnd">End position of the line on which the comment starts</param>
    /// <returns><see langword="true"/> if the comment separates a directive from the code on its line</returns>
    private static bool SeparatesDirectiveFromCode(SyntaxNode root, int commentStart, int commentLineEnd)
    {
        var comment = root.FindTrivia(commentStart);
        var nextTrivia = comment.Token
                                .LeadingTrivia
                                .FirstOrDefault(trivia => trivia.FullSpan.Start >= comment.FullSpan.End
                                                          && trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false);

        // A comment that holds a line break, as every /// comment does, leaves the directive on a later line
        return nextTrivia.IsDirective
               && nextTrivia.FullSpan.Start < commentLineEnd;
    }

    /// <summary>
    /// Determines whether the tokens around the comment would touch without it and read as other tokens (RH5104-012). They
    /// touch when the token in front ends where the comment starts and the token behind follows on the same line, separated
    /// from the comment by nothing but the spaces that are removed with it
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="commentSpan">Comment span</param>
    /// <param name="commentLineEnd">End position of the line on which the comment starts</param>
    /// <returns><see langword="true"/> if the comment keeps two tokens apart that would read differently side by side</returns>
    private static bool SeparatesTokensThatWouldMerge(SyntaxNode root,
                                                      SourceText sourceText,
                                                      TextSpan commentSpan,
                                                      int commentLineEnd)
    {
        // A comment that spans lines leaves its line break between the tokens
        if (commentSpan.End > commentLineEnd)
        {
            return false;
        }

        var tokenInFront = GetTokenInFrontOfComment(root, commentSpan.Start);
        var tokenBehind = tokenInFront.GetNextToken();

        return tokenInFront.Span.End == commentSpan.Start
               && tokenBehind.SpanStart == SkipTrailingHorizontalWhitespace(sourceText, commentSpan.End, commentLineEnd)
               && TokenSeparationUtilities.WouldMergeIntoOneToken(tokenInFront, tokenBehind);
    }

    /// <summary>
    /// Determines whether the comment would document a declaration above the target line: it is a <c>///</c> or
    /// <c>/** */</c> comment behind a token, and the first token of the target line, or the first token below the
    /// documentation comments that start there, starts a declaration that takes documentation. The compiler's reading of the
    /// comment's text decides its kind
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="targetLineStart">Start position of the target line, which begins outside a token</param>
    /// <param name="commentStart">Start position of the comment</param>
    /// <param name="commentText">Text of the comment</param>
    /// <returns><see langword="true"/> if the moved comment would document a declaration</returns>
    private static bool WouldDocumentDeclaration(SyntaxNode root, int targetLineStart, int commentStart, string commentText)
    {
        var firstToken = root.FindToken(targetLineStart);

        return firstToken.SpanStart < commentStart
               && DocumentingCommentUtilities.GetDeclarationStartingWith(firstToken) != null
               && SyntaxFactory.ParseLeadingTrivia(commentText).Any(SyntaxTriviaUtilities.IsDocumentationCommentTrivia);
    }

    /// <summary>
    /// Determines whether the specified character is horizontal whitespace
    /// </summary>
    /// <param name="value">Character to inspect</param>
    /// <returns><see langword="true"/> if the character is a space or tab</returns>
    private static bool IsHorizontalWhitespace(char value)
    {
        return value == ' ' || value == '\t';
    }

    /// <summary>
    /// Skips horizontal whitespace to the left
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="start">Start position</param>
    /// <param name="minimum">Minimum allowed position</param>
    /// <returns>The adjusted position</returns>
    private static int SkipLeadingHorizontalWhitespace(SourceText sourceText, int start, int minimum)
    {
        var position = start;

        while (position > minimum
               && IsHorizontalWhitespace(sourceText[position - 1]))
        {
            position--;
        }

        return position;
    }

    /// <summary>
    /// Skips horizontal whitespace to the right
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="start">Start position</param>
    /// <param name="maximum">Maximum allowed position</param>
    /// <returns>The adjusted position</returns>
    private static int SkipTrailingHorizontalWhitespace(SourceText sourceText, int start, int maximum)
    {
        var position = start;

        while (position < maximum
               && IsHorizontalWhitespace(sourceText[position]))
        {
            position++;
        }

        return position;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool IsWithheldForCommentsOnChangedLines => false;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var syntaxTree = await context.Document.GetSyntaxTreeAsync(context.CancellationToken).ConfigureAwait(false);
        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        if (syntaxTree == null)
        {
            return;
        }

        // Which comment documents a declaration must not depend on whether documentation comments are parsed
        var root = DocumentationAnalysisUtilities.GetRootWithParsedDocumentation(syntaxTree, context.CancellationToken);

        foreach (var diagnostic in context.Diagnostics)
        {
            var commentSpan = diagnostic.Location.SourceSpan;
            var commentStart = commentSpan.Start;
            var commentLine = sourceText.Lines.GetLineFromPosition(commentStart);

            if (TryFindTargetLine(root, sourceText.Lines, commentStart, out var targetLineStart) == false
                || StartsInsideLiteralOrComment(root, targetLineStart)
                || StandsDirectlyBehindLiteral(root, commentLine.Start, commentStart)
                || WouldPassCommentOrDirective(root, targetLineStart, commentLine.Start, commentStart)
                || SeparatesDirectiveFromCode(root, commentStart, commentLine.End)
                || SeparatesTokensThatWouldMerge(root, sourceText, commentSpan, commentLine.End)
                || WouldDocumentDeclaration(root, targetLineStart, commentStart, sourceText.ToString(commentSpan)))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5104Title,
                                                      token => ApplyCodeFixAsync(context.Document, commentSpan, targetLineStart, token),
                                                      nameof(RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}