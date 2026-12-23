using System.Collections.Generic;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The lines of a syntax tree, classified by the comments and the code they hold, to find the empty comment lines that
/// separate two paragraphs of one comment block (RH3201-002). The whole tree is classified in one pass
/// </summary>
internal sealed class CommentBlockLines
{
    #region Fields

    /// <summary>
    /// Text of the tree
    /// </summary>
    private readonly SourceText _sourceText;

    /// <summary>
    /// Lines that hold code, a directive, or disabled text
    /// </summary>
    private readonly bool[] _hasCode;

    /// <summary>
    /// Lines that hold any part of a comment
    /// </summary>
    private readonly bool[] _hasComment;

    /// <summary>
    /// Lines on which no empty comment is part of a paragraph break, whatever stands above and below: the line, or a line
    /// joined to it from above, holds something other than empty comments, or an empty comment that spans several lines
    /// starts on the line. Code on the line itself is only recorded in <see cref="_hasCode"/>
    /// </summary>
    private readonly bool[] _isNoParagraphBreak;

    /// <summary>
    /// Number of lines above each line that empty comments spanning several lines join to it. It is counted for the lines
    /// such a comment ends on
    /// </summary>
    private readonly int[] _joinedLinesAbove;

    /// <summary>
    /// Lines that hold a comment that is no paragraph of a comment block: one that documents a declaration, follows code, or
    /// shares its last line with code
    /// </summary>
    private readonly bool[] _hasCommentOutsideBlock;

    /// <summary>
    /// First and last line of each comment that spans several lines, in document order, and whether the comment is empty
    /// </summary>
    private readonly List<(int FirstLine, int LastLine, bool IsEmpty)> _multiLineComments = [];

    /// <summary>
    /// Whether only whitespace and comments, and no line break outside them, stand between the last code and the current
    /// position
    /// </summary>
    private bool _isBehindCode;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="root">Root of the syntax tree</param>
    /// <param name="sourceText">Text of the syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    internal CommentBlockLines(SyntaxNode root, SourceText sourceText, CancellationToken cancellationToken)
    {
        var lineCount = sourceText.Lines.Count;

        _sourceText = sourceText;
        _hasCode = new bool[lineCount];
        _hasComment = new bool[lineCount];
        _isNoParagraphBreak = new bool[lineCount];
        _joinedLinesAbove = new int[lineCount];
        _hasCommentOutsideBlock = new bool[lineCount];

        foreach (var token in root.DescendantTokens())
        {
            cancellationToken.ThrowIfCancellationRequested();

            AddToken(token);
        }

        // The code behind a comment is only known once the whole tree is read
        foreach (var (firstLine, lastLine, isEmpty) in _multiLineComments)
        {
            if (_hasCode[lastLine])
            {
                MarkLines(_hasCommentOutsideBlock, firstLine, lastLine);
            }

            if (isEmpty)
            {
                JoinLines(firstLine, lastLine);
            }
        }
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the trivia is an empty comment (RH3201-001): a <c>//</c> or <c>/* */</c> comment with nothing but
    /// whitespace and line breaks in its text
    /// </summary>
    /// <param name="commentTrivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is an empty comment</returns>
    internal static bool IsEmptyComment(SyntaxTrivia commentTrivia)
    {
        return commentTrivia.Kind() switch
               {
                   SyntaxKind.SingleLineCommentTrivia => string.IsNullOrWhiteSpace(commentTrivia.ToString().Substring(2)),
                   SyntaxKind.MultiLineCommentTrivia => string.IsNullOrWhiteSpace(GetMultiLineCommentContent(commentTrivia.ToString())),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether an empty comment is part of a paragraph break (RH3201-002): its line, together with the lines that
    /// empty comments join to it, holds nothing but empty comments, no comment that spans several lines starts at or behind
    /// the empty comment, and the lines above and below the joined lines are comment lines of a block
    /// </summary>
    /// <param name="emptyComment">Empty comment</param>
    /// <returns><see langword="true"/> if the comment is part of a paragraph break</returns>
    internal bool IsParagraphBreak(SyntaxTrivia emptyComment)
    {
        var line = GetLine(emptyComment.SpanStart);

        return _hasCode[line] == false
               && _isNoParagraphBreak[line] == false
               && IsCommentLineOfBlock(line - _joinedLinesAbove[line] - 1)
               && IsCommentLineOfBlock(line + 1);
    }

    /// <summary>
    /// Extracts the content of a multi-line comment, excluding the surrounding <c>/*</c> and <c>*/</c> delimiters
    /// </summary>
    /// <param name="text">Full comment trivia text</param>
    /// <returns>The comment content, or the full text when the comment is unterminated</returns>
    private static string GetMultiLineCommentContent(string text)
    {
        // An unterminated block comment (for example "/*", "/**" or "/*/" while still typing at the end of a file)
        // is still MultiLineCommentTrivia but has no closing "*/". Returning the full, non-empty text treats it as
        // non-empty so mid-typing states never report the diagnostic and the slicing below never runs with a
        // negative length or chops trailing content characters.
        if ((text.Length < 4)
            || (text.EndsWith("*/", StringComparison.Ordinal) == false))
        {
            return text;
        }

        return text.Substring(2, text.Length - 4);
    }

    /// <summary>
    /// Marks a range of lines
    /// </summary>
    /// <param name="marks">Marks, one per line</param>
    /// <param name="firstLine">First line</param>
    /// <param name="lastLine">Last line</param>
    private static void MarkLines(bool[] marks, int firstLine, int lastLine)
    {
        for (var line = firstLine; line <= lastLine; line++)
        {
            marks[line] = true;
        }
    }

    /// <summary>
    /// Joins the lines of an empty comment that spans several lines. The comments are joined in document order, so the first
    /// line already carries what stands on the lines joined to it, and no line is visited again for a later comment. Nothing
    /// but the comment stands on the lines between the two
    /// </summary>
    /// <param name="firstLine">First line of the comment</param>
    /// <param name="lastLine">Last line of the comment</param>
    private void JoinLines(int firstLine, int lastLine)
    {
        _joinedLinesAbove[lastLine] = _joinedLinesAbove[firstLine] + lastLine - firstLine;

        if (_hasCode[firstLine]
            || _isNoParagraphBreak[firstLine])
        {
            _isNoParagraphBreak[lastLine] = true;
        }

        // This comment and the empty comments in front of it on its first line are reported
        _isNoParagraphBreak[firstLine] = true;
    }

    /// <summary>
    /// Determines whether a line exists and holds at least one comment and nothing but ordinary comments that neither follow
    /// code nor share their last line with code
    /// </summary>
    /// <param name="line">Line</param>
    /// <returns><see langword="true"/> if the line is a comment line of a block</returns>
    private bool IsCommentLineOfBlock(int line)
    {
        return line >= 0
               && line < _hasComment.Length
               && _hasComment[line]
               && _hasCode[line] == false
               && _hasCommentOutsideBlock[line] == false;
    }

    /// <summary>
    /// Gets the line of a position
    /// </summary>
    /// <param name="position">Position</param>
    /// <returns>The line</returns>
    private int GetLine(int position)
    {
        return _sourceText.Lines.GetLineFromPosition(position).LineNumber;
    }

    /// <summary>
    /// Adds a token with the trivia around it
    /// </summary>
    /// <param name="token">Token</param>
    private void AddToken(SyntaxToken token)
    {
        AddTriviaList(token.LeadingTrivia,
                      DocumentationCommentUtilities.GetDocumentingCommentsStart(token, DocumentationCommentUtilities.IsDocumentationComment));

        // A missing token and the end of the file have no text, so they are no code
        if (token.Span.IsEmpty == false)
        {
            AddCode(token.Span);
        }

        AddTriviaList(token.TrailingTrivia, null);
    }

    /// <summary>
    /// Adds the trivia on one side of a token
    /// </summary>
    /// <param name="triviaList">Trivia</param>
    /// <param name="documentingCommentsStart">Position from which on the documentation comments document a declaration</param>
    private void AddTriviaList(SyntaxTriviaList triviaList, int? documentingCommentsStart)
    {
        foreach (var trivia in triviaList)
        {
            if (SyntaxTriviaUtilities.IsCommentTrivia(trivia))
            {
                AddComment(trivia,
                           trivia.FullSpan.Start >= documentingCommentsStart
                           && DocumentationCommentUtilities.IsDocumentationComment(trivia));
            }
            else if (trivia.GetStructure() is SkippedTokensTriviaSyntax skippedTokens)
            {
                foreach (var token in skippedTokens.Tokens)
                {
                    AddToken(token);
                }
            }
            else if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                     && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false)
            {
                AddCode(trivia.FullSpan);
            }

            if (SyntaxTriviaUtilities.EndsLine(trivia))
            {
                _isBehindCode = false;
            }
        }
    }

    /// <summary>
    /// Adds code, a directive, or disabled text. A directive that is not the first thing on its line is a skipped token whose
    /// text holds the line break behind it, so a comment on the next line does not follow it
    /// </summary>
    /// <param name="span">Span with text, whose last character may be a line break</param>
    private void AddCode(TextSpan span)
    {
        MarkLines(_hasCode, GetLine(span.Start), GetLine(span.End - 1));

        _isBehindCode = LineEndingUtilities.IsLineTerminator(_sourceText[span.End - 1]) == false;
    }

    /// <summary>
    /// Adds a comment
    /// </summary>
    /// <param name="comment">Comment trivia</param>
    /// <param name="isDocumentingDeclaration">Whether the comment documents a declaration</param>
    private void AddComment(SyntaxTrivia comment, bool isDocumentingDeclaration)
    {
        // The line break that ends a /// comment is part of it, so its last character stands on its last line
        var firstLine = GetLine(comment.FullSpan.Start);
        var lastLine = GetLine(comment.FullSpan.End - 1);
        var isEmpty = IsEmptyComment(comment);

        MarkLines(_hasComment, firstLine, lastLine);

        if (firstLine != lastLine)
        {
            _multiLineComments.Add((firstLine, lastLine, isEmpty));
        }

        if (isEmpty == false)
        {
            MarkLines(_isNoParagraphBreak, firstLine, lastLine);
        }

        if (isDocumentingDeclaration
            || _isBehindCode)
        {
            MarkLines(_hasCommentOutsideBlock, firstLine, lastLine);
        }
    }

    #endregion // Methods
}