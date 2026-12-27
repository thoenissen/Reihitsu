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
    /// Gets the empty comments a trivia holds (RH3201-001): an ordinary comment with nothing but whitespace and line breaks in
    /// its text. Every line of a <c>///</c> comment that documents nothing is a comment of its own, so such a trivia can hold
    /// several; any other comment holds itself or none
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns>The spans of the empty comments, from the first to the last character of each</returns>
    internal static IEnumerable<TextSpan> GetEmptyComments(SyntaxTrivia trivia)
    {
        if (SyntaxTriviaUtilities.IsCommentTrivia(trivia) == false)
        {
            yield break;
        }

        if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            if (IsEmptyComment(trivia))
            {
                yield return trivia.FullSpan;
            }

            yield break;
        }

        if (DocumentingCommentUtilities.IsDocumentationOfNothing(trivia) == false)
        {
            yield break;
        }

        foreach (var (span, isEmpty) in GetLinesOfSingleLineComment(trivia))
        {
            if (isEmpty)
            {
                yield return span;
            }
        }
    }

    /// <summary>
    /// Determines whether an empty comment is part of a paragraph break (RH3201-002): its line, together with the lines that
    /// empty comments join to it, holds nothing but empty comments, no comment that spans several lines starts at or behind
    /// the empty comment, and the lines above and below the joined lines are comment lines of a block
    /// </summary>
    /// <param name="emptyComment">Span of the empty comment</param>
    /// <returns><see langword="true"/> if the comment is part of a paragraph break</returns>
    internal bool IsParagraphBreak(TextSpan emptyComment)
    {
        var line = GetLine(emptyComment.Start);

        return _hasCode[line] == false
               && _isNoParagraphBreak[line] == false
               && IsCommentLineOfBlock(line - _joinedLinesAbove[line] - 1)
               && IsCommentLineOfBlock(line + 1);
    }

    /// <summary>
    /// Determines whether a comment that is a single trivia of its own is an empty comment (RH3201-001). The text of a
    /// <c>///</c> or <c>/** */</c> comment starts behind its longer delimiter, whether or not documentation comments are parsed;
    /// a comment that starts with <c>/***</c> is a <c>/* */</c> comment, as the compiler reads it
    /// </summary>
    /// <param name="comment">Comment trivia</param>
    /// <returns><see langword="true"/> if the comment is empty</returns>
    private static bool IsEmptyComment(SyntaxTrivia comment)
    {
        var text = comment.ToFullString();

        if (comment.IsKind(SyntaxKind.SingleLineCommentTrivia))
        {
            return IsBlankBehind(text, "//")
                   || (IsBlankBehind(text, "///")
                       && DocumentingCommentUtilities.IsDocumentationOfNothing(comment));
        }

        // An unterminated comment (for example "/*", "/**" or "/*/" while still typing at the end of a file) has no
        // closing "*/" behind its opening delimiter and is not empty (RH3201-003)
        if (text.EndsWith("*/", StringComparison.Ordinal) == false)
        {
            return false;
        }

        return (text.Length >= 4
                && IsBlankBehind(text.Substring(0, text.Length - 2), "/*"))
               || (text.Length >= 5
                   && IsBlankBehind(text.Substring(0, text.Length - 2), "/**")
                   && DocumentingCommentUtilities.IsDocumentationOfNothing(comment));
    }

    /// <summary>
    /// Determines whether a text starts with a delimiter and holds nothing but whitespace and line breaks behind it
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="delimiter">Delimiter</param>
    /// <returns><see langword="true"/> if the text behind the delimiter is blank</returns>
    private static bool IsBlankBehind(string text, string delimiter)
    {
        return text.StartsWith(delimiter, StringComparison.Ordinal)
               && string.IsNullOrWhiteSpace(text.Substring(delimiter.Length));
    }

    /// <summary>
    /// Gets the lines of a parsed <c>///</c> comment, each of which is a comment of its own (SHARED-COMMENT-003)
    /// </summary>
    /// <param name="comment">Comment trivia</param>
    /// <returns>The span of each line, from its <c>///</c> to the end of its text, and whether the line is empty</returns>
    private static IEnumerable<(TextSpan Span, bool IsEmpty)> GetLinesOfSingleLineComment(SyntaxTrivia comment)
    {
        var text = comment.SyntaxTree.GetText();

        return CommentPositionUtilities.GetCommentLocations(comment)
                                       .Select(static location => location.SourceSpan)
                                       .Select(span => (span, IsBlankBehind(text.ToString(span), "///")));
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
                      DocumentingCommentUtilities.GetDocumentingCommentsStart(token, DocumentingCommentUtilities.IsDocumentationComment));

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
                           && DocumentingCommentUtilities.IsDocumentationComment(trivia));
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
    /// Adds a comment trivia: the comment it is, or each line of a parsed <c>///</c> comment that documents nothing
    /// </summary>
    /// <param name="comment">Comment trivia</param>
    /// <param name="isDocumentingDeclaration">Whether the comment documents a declaration</param>
    private void AddComment(SyntaxTrivia comment, bool isDocumentingDeclaration)
    {
        if (isDocumentingDeclaration
            || comment.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            AddComment(comment.FullSpan, isDocumentingDeclaration == false && IsEmptyComment(comment), isDocumentingDeclaration);

            return;
        }

        // Each line is a comment of its own, and the line break behind it is no part of it (SHARED-COMMENT-003), so only the
        // first line can follow the code in front of it (RH3201-002)
        foreach (var (span, isEmpty) in GetLinesOfSingleLineComment(comment))
        {
            AddComment(span, isEmpty, false);

            _isBehindCode = false;
        }
    }

    /// <summary>
    /// Adds a comment
    /// </summary>
    /// <param name="span">Span of the comment</param>
    /// <param name="isEmpty">Whether the comment is empty</param>
    /// <param name="isDocumentingDeclaration">Whether the comment documents a declaration</param>
    private void AddComment(TextSpan span, bool isEmpty, bool isDocumentingDeclaration)
    {
        // The line break that ends a parsed /// comment is part of it, so its last character stands on its last line
        var firstLine = GetLine(span.Start);
        var lastLine = GetLine(span.End - 1);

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