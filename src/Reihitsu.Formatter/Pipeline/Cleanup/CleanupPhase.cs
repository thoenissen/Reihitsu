using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Pipeline.Cleanup;

/// <summary>
/// Final cleanup pass that removes non-semantic trivia noise such as trailing whitespace, that at the end of a line of a directive, a comment,
/// or disabled text included, and the line breaks and whitespace that end the file. It moves no token within its line: every column is final after the indentation phase,
/// and tabs in whitespace were already replaced by the first phase.
/// Collapsing excessive blank lines is owned solely by <see cref="BlankLines.Rewriter.BlankLineCollapser"/>
/// </summary>
internal sealed class CleanupPhase : IFormattingPhase
{
    #region Methods

    /// <summary>
    /// Cleans a single token by processing its leading and trailing trivia
    /// </summary>
    /// <param name="token">The token of the input tree, whose neighbours decide how the end of the text is cleaned</param>
    /// <param name="cleansDisabledText">Whether disabled text loses the whitespace at the end of its lines (FMT-PIPE-043)</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written (FMT-PIPE-044)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The cleaned token</returns>
    private static SyntaxToken CleanToken(SyntaxToken token,
                                          bool cleansDisabledText,
                                          bool keepsInactiveDirectives,
                                          CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var leading = CleanLeadingTrivia(CleanTextLineEnds(token.LeadingTrivia, cleansDisabledText), token, keepsInactiveDirectives);
        var trailing = CleanTrailingTrivia(CleanTextLineEnds(token.TrailingTrivia, cleansDisabledText), token);

        return token.WithLeadingTrivia(leading)
                    .WithTrailingTrivia(trailing);
    }

    /// <summary>
    /// Removes the whitespace at the end of every line of the comments in a trivia list, whatever kind of comment they are, and
    /// of its disabled text. A comment on a directive's line is part of the directive (<see cref="CleanDirectiveLineEnds"/>)
    /// </summary>
    /// <param name="triviaList">The trivia list to clean</param>
    /// <param name="cleansDisabledText">Whether disabled text loses the whitespace as well</param>
    /// <returns>The trivia list without whitespace at the end of these lines</returns>
    private static SyntaxTriviaList CleanTextLineEnds(SyntaxTriviaList triviaList, bool cleansDisabledText)
    {
        if (triviaList.Any(HasLineEndsToClean) == false)
        {
            return triviaList;
        }

        return SyntaxFactory.TriviaList(triviaList.Select(trivia => HasLineEndsToClean(trivia)
                                                                        ? TriviaListUtilities.ChangeText(trivia, LineEndingUtilities.TrimLineEnds)
                                                                        : trivia));

        bool HasLineEndsToClean(SyntaxTrivia trivia)
        {
            return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
                   || (cleansDisabledText && trivia.IsKind(SyntaxKind.DisabledTextTrivia));
        }
    }

    /// <summary>
    /// Cleans the leading trivia of a token by removing trailing whitespace, also at the end of its directive lines,
    /// and handling end-of-file formatting: the leading trivia of the end-of-file token ends the text, so the whitespace
    /// and line breaks at its end are removed whether or not a line break follows the whitespace, the line break that a
    /// directive or a documentation comment holds itself included
    /// </summary>
    /// <param name="leading">The leading trivia list to clean</param>
    /// <param name="original">The original token</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <returns>The cleaned leading trivia list</returns>
    private static SyntaxTriviaList CleanLeadingTrivia(SyntaxTriviaList leading, SyntaxToken original, bool keepsInactiveDirectives)
    {
        var startsText = original.FullSpan.Start == 0;

        leading = CleanDirectiveLineEnds(CleanWhitespaceBeforeEndOfLine(leading, startsText), keepsInactiveDirectives);

        if (original.IsKind(SyntaxKind.EndOfFileToken))
        {
            leading = RemoveLineBreakInsideLastTrivia(RemoveTrailingEndOfLineTrivia(RemoveWhitespaceThatEndsText(leading, startsText)));
        }

        return leading;
    }

    /// <summary>
    /// Removes the whitespace at the end of every directive's line in a trivia list, except for <c>#region</c> and
    /// <c>#endregion</c>, whose line end is the region phase's, and for an inactive directive whose line stays as written
    /// </summary>
    /// <param name="triviaList">The trivia list to clean</param>
    /// <param name="keepsInactiveDirectives">Whether the lines of inactive directives stay as written</param>
    /// <returns>The trivia list without whitespace at the end of its directive lines</returns>
    private static SyntaxTriviaList CleanDirectiveLineEnds(SyntaxTriviaList triviaList, bool keepsInactiveDirectives)
    {
        if (triviaList.Any(static trivia => trivia.IsDirective) == false)
        {
            return triviaList;
        }

        return SyntaxFactory.TriviaList(triviaList.Select(trivia => trivia.GetStructure() is DirectiveTriviaSyntax directive
                                                                    && directive is not
                                                                                 (
                                                                                     RegionDirectiveTriviaSyntax
                                                                                     or EndRegionDirectiveTriviaSyntax
                                                                                 )
                                                                    && (keepsInactiveDirectives == false || directive.IsActive)
                                                                        ? RemoveWhitespaceAtLineEnd(trivia, directive)
                                                                        : trivia));
    }

    /// <summary>
    /// Removes the whitespace at the end of a directive's line. The compiler keeps it as whitespace trivia, which is
    /// dropped, or as the end of a text, which is shortened: the message, a <c>//</c> comment, or the directive's last token,
    /// such as a string that is not closed. An identifier stays as written: a character the compiler reads as part of its text,
    /// such as <c>U+FEFF</c> directly behind the name, belongs to the identifier, although it is whitespace between two tokens
    /// </summary>
    /// <param name="trivia">The directive trivia</param>
    /// <param name="directive">The structure of the directive trivia</param>
    /// <returns>The directive trivia without whitespace at the end of its line, or the unchanged trivia</returns>
    private static SyntaxTrivia RemoveWhitespaceAtLineEnd(SyntaxTrivia trivia, DirectiveTriviaSyntax directive)
    {
        var contentEnd = directive.FullSpan.Start + TrimEnd(directive.ToFullString()).Length;
        var triviaAtLineEnd = directive.DescendantTrivia(descendIntoTrivia: true)
                                       .Where(item => item.FullSpan.End > contentEnd
                                                      && item.HasStructure == false
                                                      && item.IsKind(SyntaxKind.EndOfLineTrivia) == false)
                                       .ToArray();

        var tokensAtLineEnd = directive.DescendantTokens(descendIntoTrivia: true)
                                       .Where(item => item.SpanStart < contentEnd
                                                      && item.Span.End > contentEnd
                                                      && item.IsKind(SyntaxKind.IdentifierToken) == false)
                                       .ToArray();

        if (triviaAtLineEnd.Length == 0 && tokensAtLineEnd.Length == 0)
        {
            return trivia;
        }

        return SyntaxFactory.Trivia(directive.ReplaceSyntax(nodes: null,
                                                            computeReplacementNode: null,
                                                            tokens: tokensAtLineEnd,
                                                            computeReplacementToken: static (original, _) => TrimEnd(original),
                                                            trivia: triviaAtLineEnd,
                                                            computeReplacementTrivia: static (original, _) => TrimEnd(original)));
    }

    /// <summary>
    /// Removes the whitespace and line breaks at the end of a text
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text up to its last character that is neither whitespace nor a line break</returns>
    private static string TrimEnd(string text)
    {
        var length = text.Length;

        while (length > 0
               && (SyntaxFacts.IsWhitespace(text[length - 1]) || SyntaxFacts.IsNewLine(text[length - 1])))
        {
            length--;
        }

        return text.Substring(0, length);
    }

    /// <summary>
    /// Removes the whitespace at the end of the text and of the value of a directive's token. Apart from an identifier, which
    /// keeps its characters, only a string literal token, as which the compiler also reads the content of a <c>#:</c> line,
    /// can end in whitespace
    /// </summary>
    /// <param name="token">The token whose text reaches behind the directive's content, not an identifier</param>
    /// <returns>The shortened token</returns>
    private static SyntaxToken TrimEnd(SyntaxToken token)
    {
        return SyntaxFactory.Token(token.LeadingTrivia, token.Kind(), TrimEnd(token.Text), TrimEnd(token.ValueText), token.TrailingTrivia);
    }

    /// <summary>
    /// Removes the whitespace at the end of a trivia of a directive
    /// </summary>
    /// <param name="trivia">The whitespace, message, or comment trivia that reaches behind the content</param>
    /// <returns>The shortened message or comment, or no trivia for whitespace</returns>
    private static SyntaxTrivia TrimEnd(SyntaxTrivia trivia)
    {
        if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
        {
            return default;
        }

        var text = TrimEnd(trivia.ToFullString());

        return trivia.IsKind(SyntaxKind.PreprocessingMessageTrivia)
                   ? SyntaxFactory.PreprocessingMessage(text)
                   : SyntaxFactory.Comment(text);
    }

    /// <summary>
    /// Cleans the trailing trivia of a token by removing trailing whitespace, stripping whitespace
    /// at end of line, and handling end-of-file formatting: when only whitespace trivia and line breaks follow the file's
    /// last real token, its trailing trivia ends the text, so the whitespace and line breaks at its end are removed whether
    /// or not a line break follows the whitespace. A detached root's last token loses only its line breaks
    /// </summary>
    /// <param name="trailing">The trailing trivia list to clean</param>
    /// <param name="original">The original token</param>
    /// <returns>The cleaned trailing trivia list</returns>
    private static SyntaxTriviaList CleanTrailingTrivia(SyntaxTriviaList trailing, SyntaxToken original)
    {
        trailing = CleanWhitespaceBeforeEndOfLine(trailing, startsText: false);
        trailing = StripTrailingWhitespaceAtEndOfLine(trailing, original);

        if (original.IsKind(SyntaxKind.EndOfFileToken))
        {
            trailing = RemoveTrailingEndOfLineTrivia(trailing);
        }
        else
        {
            // The next token without text matters here — EndOfFileToken is zero-width, so the default
            // GetNextToken() skips over it and returns None for the file's last real token exactly as
            // it would for a genuinely detached node, making the two arms indistinguishable and
            // defeating the EndOfFileToken.LeadingTrivia check below. Only a token with no following
            // token with text can be followed by EndOfFileToken, so the zero-width-inclusive navigation,
            // which walks every sibling, runs for that token alone; a zero-width token in front of a
            // token with text, such as an omitted array size, takes neither arm below either way.
            var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(original);

            if (nextToken.IsKind(SyntaxKind.None))
            {
                nextToken = original.GetNextToken(includeZeroWidth: true);
            }

            // SyntaxToken.GetNextToken() skips trivia, so knowing the next token is EndOfFileToken only
            // proves no further real token follows — it says nothing about whether that token's own
            // leading trivia still holds a comment, directive, or disabled text that needs to start on
            // its own line. FindFirstSignificantTriviaIndex is that missing check, reused from the
            // shared owner instead of restated here.
            if (nextToken.IsKind(SyntaxKind.None))
            {
                trailing = RemoveTrailingEndOfLineTrivia(trailing);
            }
            else if (nextToken.IsKind(SyntaxKind.EndOfFileToken)
                     && SyntaxTriviaUtilities.FindFirstSignificantTriviaIndex(nextToken.LeadingTrivia) < 0)
            {
                trailing = RemoveTrailingEndOfLineTrivia(RemoveWhitespaceThatEndsText(trailing, startsText: false));
            }
        }

        return trailing;
    }

    /// <summary>
    /// Removes every whitespace trivia of a run that immediately precedes end-of-line trivia,
    /// eliminating trailing whitespace and whitespace on blank lines. The parser reads a byte order mark at the start
    /// of the text as whitespace, so when the list starts the text, a byte order mark that starts its first trivia is
    /// kept and only the whitespace after it is removed
    /// </summary>
    /// <param name="triviaList">The trivia list to clean</param>
    /// <param name="startsText">Whether the trivia list starts the text, so its first trivia may hold the byte order mark</param>
    /// <returns>The cleaned trivia list</returns>
    private static SyntaxTriviaList CleanWhitespaceBeforeEndOfLine(SyntaxTriviaList triviaList, bool startsText)
    {
        if (triviaList.Count == 0)
        {
            return triviaList;
        }

        var result = new List<SyntaxTrivia>(triviaList.Count);
        var changed = false;
        var isInFrontOfLineBreak = false;

        // Walking from the end, one flag tells what stands behind a run of whitespace, so the cost stays linear
        for (var triviaIndex = triviaList.Count - 1; triviaIndex >= 0; triviaIndex--)
        {
            if (isInFrontOfLineBreak
                && triviaList[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                if (startsText
                    && triviaIndex == 0
                    && ByteOrderMarkUtilities.StartsWithByteOrderMark(triviaList[triviaIndex]))
                {
                    var byteOrderMark = ByteOrderMarkUtilities.CreateByteOrderMarkTrivia();

                    if (triviaList[triviaIndex].ToFullString() == byteOrderMark.ToFullString())
                    {
                        result.Add(triviaList[triviaIndex]);

                        continue;
                    }

                    result.Add(byteOrderMark);
                }

                changed = true;

                continue;
            }

            isInFrontOfLineBreak = triviaList[triviaIndex].IsKind(SyntaxKind.EndOfLineTrivia);
            result.Add(triviaList[triviaIndex]);
        }

        result.Reverse();

        return changed
                   ? SyntaxFactory.TriviaList(result)
                   : triviaList;
    }

    /// <summary>
    /// Strips trailing <see cref="SyntaxKind.WhitespaceTrivia"/> from the end of a token's trailing trivia
    /// when the line break lives in the next token's leading trivia rather than this token's trailing trivia
    /// </summary>
    /// <param name="trailing">The trailing trivia list (already cleaned)</param>
    /// <param name="originalToken">The original token (used to locate the next token)</param>
    /// <returns>The trailing trivia list with end-of-line trailing whitespace removed</returns>
    private static SyntaxTriviaList StripTrailingWhitespaceAtEndOfLine(SyntaxTriviaList trailing, SyntaxToken originalToken)
    {
        return EndOfLineWhitespace.StripBeforeFollowingLineBreak(trailing, SyntaxTokenNavigationUtilities.GetNextToken(originalToken).LeadingTrivia);
    }

    /// <summary>
    /// Removes the whitespace trivia at the end of a trivia list that ends the text, where no line break follows it. The
    /// parser reads a byte order mark at the start of the text as whitespace, so when the list starts the text and its
    /// removed whitespace began with the byte order mark, the byte order mark is kept
    /// </summary>
    /// <param name="triviaList">The trivia list that ends the text, already cleaned of whitespace in front of line breaks</param>
    /// <param name="startsText">Whether the trivia list starts the text, so its first trivia may hold the byte order mark</param>
    /// <returns>The trivia list without whitespace trivia at its end</returns>
    private static SyntaxTriviaList RemoveWhitespaceThatEndsText(SyntaxTriviaList triviaList, bool startsText)
    {
        var result = TriviaListUtilities.RemoveTrailingWhitespace(triviaList);

        if (startsText
            && result.Count == 0
            && triviaList.Count > 0
            && ByteOrderMarkUtilities.StartsWithByteOrderMark(triviaList[0]))
        {
            return SyntaxFactory.TriviaList(ByteOrderMarkUtilities.CreateByteOrderMarkTrivia());
        }

        return result;
    }

    /// <summary>
    /// Removes <see cref="SyntaxKind.EndOfLineTrivia"/> from the end of a trivia list,
    /// ensuring the file does not end with a trailing newline
    /// </summary>
    /// <param name="triviaList">The trivia list to process</param>
    /// <returns>The trivia list with trailing EndOfLineTrivia removed</returns>
    private static SyntaxTriviaList RemoveTrailingEndOfLineTrivia(SyntaxTriviaList triviaList)
    {
        if (triviaList.Count == 0 || triviaList[triviaList.Count - 1].IsKind(SyntaxKind.EndOfLineTrivia) == false)
        {
            return triviaList;
        }

        var lastNonEndOfLine = triviaList.Count - 1;

        while (lastNonEndOfLine >= 0 && triviaList[lastNonEndOfLine].IsKind(SyntaxKind.EndOfLineTrivia))
        {
            lastNonEndOfLine--;
        }

        var result = new List<SyntaxTrivia>(lastNonEndOfLine + 1);

        for (var triviaIndex = 0; triviaIndex <= lastNonEndOfLine; triviaIndex++)
        {
            result.Add(triviaList[triviaIndex]);
        }

        return SyntaxFactory.TriviaList(result);
    }

    /// <summary>
    /// Removes the line break that the last trivia of a trivia list holds itself, the one that ends a directive's line. A comment at
    /// the end of the text documents nothing, so the line break behind it is trivia of its own (FMT-DOC-014), and every other trivia
    /// stays as written
    /// </summary>
    /// <param name="triviaList">The trivia list that ends the text, already without whitespace and line breaks of its own at its end</param>
    /// <returns>The trivia list whose last trivia does not end with a line break</returns>
    private static SyntaxTriviaList RemoveLineBreakInsideLastTrivia(SyntaxTriviaList triviaList)
    {
        if (triviaList.Count == 0)
        {
            return triviaList;
        }

        var lastTrivia = triviaList[triviaList.Count - 1];

        if (SyntaxTriviaUtilities.EndsWithLineBreak(lastTrivia) == false)
        {
            return triviaList;
        }

        if (lastTrivia.GetStructure() is DirectiveTriviaSyntax directive)
        {
            var endOfDirective = directive.EndOfDirectiveToken;
            var trailing = RemoveTrailingEndOfLineTrivia(endOfDirective.TrailingTrivia);

            return triviaList.Replace(lastTrivia,
                                      SyntaxFactory.Trivia(directive.WithEndOfDirectiveToken(endOfDirective.WithTrailingTrivia(trailing))));
        }

        return triviaList;
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    /// <remarks>
    /// Every token is cleaned in one walk of the tree (<see cref="TokenRewriter"/>), so the cost grows with the number of tokens
    /// </remarks>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var keepsInactiveDirectives = context.KeepsInactiveDirectives(root);
        var cleansDisabledText = context.NormalizesDisabledText
                                 && keepsInactiveDirectives == false;

        return TokenRewriter.RewriteTokens(root, token => CleanToken(token, cleansDisabledText, keepsInactiveDirectives, cancellationToken));
    }

    #endregion // IFormattingPhase
}