using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base class for code fixes that wrap the body of an <c>if</c> or <c>else</c> in braces. The fix edits the text around
/// the body and changes nothing else (SHARED-BRACE-002): the header, the other body, and the body's own lines stay as
/// written, and it is withheld where the body cannot be wrapped as written (SHARED-BRACE-003) or where a conditional
/// directive marks a place where the braces could change another build (SHARED-BRACE-004). Fix All decides every fix on
/// the code it starts from and applies all of them at once
/// </summary>
public abstract class StatementBracesCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    private readonly string _diagnosticId;

    /// <summary>
    /// Code fix title
    /// </summary>
    private readonly string _title;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="title">Code fix title</param>
    protected StatementBracesCodeFixProviderBase(string diagnosticId, string title)
    {
        _diagnosticId = diagnosticId;
        _title = title;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Wraps the bodies of one or more diagnostics of a document, except those whose fix is withheld. Every change is created
    /// from the document as it is, and the facts of the whole document are read once, so the cost stays in proportion to the
    /// number of bodies. The result is the one of wrapping the bodies one after another (SHARED-FIX-002): the changes of two
    /// bodies meet only where both end at the same token, and there the closing braces follow each other from the inner body
    /// to the outer one, in front of the code behind the body, which is written once
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnosticSpans">Spans of the diagnostics</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixesAsync(Document document,
                                                            IEnumerable<TextSpan> diagnosticSpans,
                                                            CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var endOfLine = LineEndingUtilities.DetectEndOfLine(root);
        var changes = new List<TextChange>();
        var closingChanges = new Dictionary<TextSpan, (string Before, string Braces, string Behind)>();

        // An outer body starts in front of the bodies inside it, so the innermost of the bodies that end at one token comes first
        foreach (var diagnosticSpan in diagnosticSpans.Distinct().OrderByDescending(static span => span.Start))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (TryCreateChanges(root, text, diagnosticSpan, endOfLine, out var openingChange, out var closingChange) == false)
            {
                continue;
            }

            var innerBraces = closingChanges.TryGetValue(closingChange.Span, out var innerChange)
                                  ? innerChange.Braces + endOfLine
                                  : string.Empty;

            changes.Add(openingChange);
            closingChanges[closingChange.Span] = (closingChange.Before, innerBraces + closingChange.Brace, closingChange.Behind);
        }

        changes.AddRange(closingChanges.Select(static change => new TextChange(change.Key,
                                                                               $"{change.Value.Before}{change.Value.Braces}{change.Value.Behind}")));

        return changes.Count == 0
                   ? document
                   : document.WithText(text.WithChanges(changes.OrderBy(static change => change.Span)));
    }

    /// <summary>
    /// Creates the text changes that wrap the reported body in braces (SHARED-BRACE-002), or refuses where
    /// SHARED-BRACE-003 or SHARED-BRACE-004 withholds the fix
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="text">Source text</param>
    /// <param name="diagnosticSpan">The diagnostic's span</param>
    /// <param name="endOfLine">The document's line ending</param>
    /// <param name="openingChange">The text change in front of the body</param>
    /// <param name="closingChange">The text change behind the body, as <see cref="CreateClosingChange"/> returns it</param>
    /// <returns><see langword="true"/> when the fix applies; otherwise, <see langword="false"/></returns>
    private static bool TryCreateChanges(SyntaxNode root,
                                         SourceText text,
                                         TextSpan diagnosticSpan,
                                         string endOfLine,
                                         out TextChange openingChange,
                                         out (TextSpan Span, string Before, string Brace, string Behind) closingChange)
    {
        openingChange = default;
        closingChange = default;

        var body = root.FindNode(diagnosticSpan).FirstAncestorOrSelf<StatementSyntax>();

        if (TryGetOwnerTokens(body, out var ownerKeyword, out var headerEnd) == false)
        {
            return false;
        }

        var lines = text.Lines;
        var anchor = FindLineAnchor(ownerKeyword);
        var anchorLine = lines.GetLineFromPosition(anchor.SpanStart);
        var indentation = text.ToString(TextSpan.FromBounds(anchorLine.Start, anchor.SpanStart));

        // Other code in front of the owner (SHARED-BRACE-003)
        if (indentation.Any(character => character != ' '))
        {
            return false;
        }

        var firstToken = body.GetFirstToken();
        var lastToken = body.GetLastToken();

        if (IsWithheldForDirective(root, headerEnd, body))
        {
            return false;
        }

        // The end of the file is a token without text, which holds the comments behind the last statement
        var nextToken = lastToken.GetNextToken(includeZeroWidth: true);
        var commentsBehindBody = lastToken.TrailingTrivia.Concat(nextToken.LeadingTrivia.Take(CommentLineUtilities.CountLeadingTriviaOnPreviousLine(nextToken)))
                                                         .Where(SyntaxTriviaUtilities.IsCommentTrivia)
                                                         .ToList();

        // The later lines of a /// comment belong to the line of the body (SHARED-COMMENT-013); only a delimited comment
        // carries the body onto a later line
        var bodyEnd = commentsBehindBody.Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                                         || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                                        .Select(trivia => trivia.FullSpan.End)
                                        .DefaultIfEmpty(lastToken.Span.End)
                                        .Last();
        var headerLineEnd = CommentLineUtilities.GetPreviousLineEnd(headerEnd, firstToken);
        var bodyLineEnd = CommentLineUtilities.GetPreviousLineEnd(lastToken, nextToken);

        // A body on the line of its header that spans several lines (SHARED-BRACE-003)
        if (headerLineEnd == null
            && lines.GetLineFromPosition(firstToken.SpanStart).LineNumber != lines.GetLineFromPosition(bodyEnd).LineNumber)
        {
            return false;
        }

        // A label behind the body whose indentation another fix can change (SHARED-BRACE-003)
        if (bodyLineEnd == null
            && nextToken.Parent is SwitchLabelSyntax label
            && BlankLineCodeFixUtilities.IsMovedLabelIndentedFromOtherCode(text, label))
        {
            return false;
        }

        // Another line ending in the code the fix moves, through the line break that ends the body's last line (SHARED-BRACE-003)
        if (LineEndingUtilities.HoldsOtherLineBreak(text,
                                                    TextSpan.FromBounds(headerEnd.Span.End,
                                                                        bodyLineEnd ?? lines.GetLineFromPosition(bodyEnd).EndIncludingLineBreak),
                                                    endOfLine))
        {
            return false;
        }

        openingChange = headerLineEnd is int belowHeader
                            ? CreateOpeningChangeBelowHeader(text, belowHeader, firstToken, indentation, endOfLine)
                            : CreateOpeningChangeOnHeaderLine(text, headerEnd, firstToken, indentation, endOfLine);

        closingChange = CreateClosingChange(text, body, lastToken, nextToken, bodyLineEnd, indentation, endOfLine);

        return true;
    }

    /// <summary>
    /// Determines whether a directive or disabled text at the body withholds the fix (SHARED-BRACE-003, SHARED-BRACE-004)
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="headerEnd">The token that ends the header</param>
    /// <param name="body">The body</param>
    /// <returns><see langword="true"/> when the fix is withheld; otherwise, <see langword="false"/></returns>
    private static bool IsWithheldForDirective(SyntaxNode root, SyntaxToken headerEnd, StatementSyntax body)
    {
        var firstToken = body.GetFirstToken();

        // A directive or disabled text between the header and the body (SHARED-BRACE-003)
        if (headerEnd.TrailingTrivia.Concat(firstToken.LeadingTrivia)
                                    .Any(static trivia => trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia)))
        {
            return true;
        }

        // A conditional directive next to the body, where the braces could change another build (SHARED-BRACE-004)
        if (SyntaxTriviaUtilities.CouldBracesChangeAnotherBuild(body, isRootFollowedByIfDirective: false))
        {
            return true;
        }

        // The opening brace in front of the body's first token and the closing brace behind its last token would split
        // a directive pair: one directive inside the body, its partner outside it (SHARED-BRACE-003, SHARED-FIX-003). Only a
        // body that holds a directive needs the walk over the directives of the document
        return body.ContainsDirectives
               && SyntaxTriviaUtilities.SplitsDirectivePair(root, firstToken.SpanStart, body.GetLastToken().Span.End);
    }

    /// <summary>
    /// Gets the keyword of the <c>if</c> or <c>else</c> that owns a body, and the last token of the owner's header
    /// </summary>
    /// <param name="body">The reported body</param>
    /// <param name="ownerKeyword">The <c>if</c> or <c>else</c> keyword of the owner</param>
    /// <param name="headerEnd">The closing parenthesis of an <c>if</c>, or the <c>else</c> keyword</param>
    /// <returns><see langword="true"/> when the body belongs to an <c>if</c> or an <c>else</c> of an <c>if</c></returns>
    private static bool TryGetOwnerTokens(StatementSyntax body, out SyntaxToken ownerKeyword, out SyntaxToken headerEnd)
    {
        (ownerKeyword, headerEnd) = body?.Parent switch
                                    {
                                        IfStatementSyntax ifStatement => (ifStatement.IfKeyword, ifStatement.CloseParenToken),
                                        ElseClauseSyntax { Parent: IfStatementSyntax } elseClause => (elseClause.ElseKeyword, elseClause.ElseKeyword),
                                        _ => (default, default)
                                    };

        return ownerKeyword.IsKind(SyntaxKind.None) == false;
    }

    /// <summary>
    /// Finds the first token of the line on which the owner of the body starts, as far as only the tokens that may stand
    /// in front of it lead there: the <c>else</c> of an <c>else if</c>, and the closing brace of the other body in front of
    /// an <c>else</c>, each separated from the next token by nothing but whitespace on the same line. The braces of the fix
    /// take the column of this token; anything else in front of it on its line withholds the fix (SHARED-BRACE-003)
    /// </summary>
    /// <param name="ownerKeyword">The <c>if</c> or <c>else</c> keyword of the owner</param>
    /// <returns>The anchor token</returns>
    private static SyntaxToken FindLineAnchor(SyntaxToken ownerKeyword)
    {
        var anchor = ownerKeyword;

        if (anchor.Parent is IfStatementSyntax { Parent: ElseClauseSyntax elseClause }
            && IsSeparatedByWhitespaceOnly(elseClause.ElseKeyword, anchor))
        {
            anchor = elseClause.ElseKeyword;
        }

        if (anchor.Parent is ElseClauseSyntax { Parent: IfStatementSyntax { Statement: BlockSyntax otherBody } }
            && IsSeparatedByWhitespaceOnly(otherBody.CloseBraceToken, anchor))
        {
            anchor = otherBody.CloseBraceToken;
        }

        return anchor;
    }

    /// <summary>
    /// Determines whether two adjacent tokens stand on one line with nothing but whitespace between them
    /// </summary>
    /// <param name="previous">The previous token</param>
    /// <param name="next">The next token</param>
    /// <returns><see langword="true"/> when only whitespace separates them; otherwise, <see langword="false"/></returns>
    private static bool IsSeparatedByWhitespaceOnly(SyntaxToken previous, SyntaxToken next)
    {
        return previous.GetNextToken() == next
               && previous.TrailingTrivia.Concat(next.LeadingTrivia).All(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia));
    }

    /// <summary>
    /// Creates the change in front of a body on the line of its header: the comments behind the header stay there, the
    /// opening brace takes its own line, and the body moves onto the line below it, one indentation level deeper
    /// </summary>
    /// <param name="text">Source text</param>
    /// <param name="headerEnd">The token that ends the header</param>
    /// <param name="firstToken">The body's first token</param>
    /// <param name="indentation">The whitespace in front of the braces</param>
    /// <param name="endOfLine">The document's line ending</param>
    /// <returns>The text change</returns>
    private static TextChange CreateOpeningChangeOnHeaderLine(SourceText text,
                                                              SyntaxToken headerEnd,
                                                              SyntaxToken firstToken,
                                                              string indentation,
                                                              string endOfLine)
    {
        var gap = TextSpan.FromBounds(headerEnd.Span.End, firstToken.SpanStart);
        var headerTail = text.ToString(gap).TrimEnd(' ', '\t');

        return new TextChange(gap,
                              $"{headerTail}{endOfLine}{indentation}{{{endOfLine}{indentation}{new string(' ', SyntaxIndentationUtilities.IndentSize)}");
    }

    /// <summary>
    /// Creates the change in front of a body below its header: the blank lines directly below the header's line are
    /// removed, and the opening brace takes the line below it; every later line stays as written
    /// </summary>
    /// <param name="text">Source text</param>
    /// <param name="headerLineEnd">The position behind the line break that ends the header's line</param>
    /// <param name="firstToken">The body's first token</param>
    /// <param name="indentation">The whitespace in front of the braces</param>
    /// <param name="endOfLine">The document's line ending</param>
    /// <returns>The text change</returns>
    private static TextChange CreateOpeningChangeBelowHeader(SourceText text,
                                                             int headerLineEnd,
                                                             SyntaxToken firstToken,
                                                             string indentation,
                                                             string endOfLine)
    {
        var end = headerLineEnd;
        var line = text.Lines.GetLineFromPosition(headerLineEnd);

        while (line.End < firstToken.SpanStart
               && string.IsNullOrWhiteSpace(text.ToString(line.Span)))
        {
            end = line.EndIncludingLineBreak;
            line = text.Lines[line.LineNumber + 1];
        }

        return new TextChange(TextSpan.FromBounds(headerLineEnd, end), $"{indentation}{{{endOfLine}");
    }

    /// <summary>
    /// Creates the change behind the body. A body whose line ends behind it, and behind the comments and whitespace that
    /// follow it, gets the closing brace on the line below. A body that ends the document without a line break behind it
    /// gets the closing brace on a new last line, with nothing behind it. Otherwise the closing brace takes the next line,
    /// and the code behind the body follows: the <c>else</c> of the same <c>if</c> statement behind the brace on its line,
    /// and any other code on the line below it, a <c>case</c> or <c>default</c> label with the indentation RH5122-004 states
    /// and everything else in the column of the brace (SHARED-BRACE-002)
    /// </summary>
    /// <param name="text">Source text</param>
    /// <param name="body">The body</param>
    /// <param name="lastToken">The body's last token</param>
    /// <param name="nextToken">The token behind the body, which is the end of the file behind the last statement</param>
    /// <param name="bodyLineEnd">The position behind the line break that ends the body's line, or <see langword="null"/> when other code or the end of the file follows on it</param>
    /// <param name="indentation">The whitespace in front of the braces</param>
    /// <param name="endOfLine">The document's line ending</param>
    /// <returns>The replaced span, which is the same for all bodies that end at one token, and the three parts of its new text: the text in front of the line of the closing brace, the closing brace with its indentation, and the text behind it</returns>
    private static (TextSpan Span, string Before, string Brace, string Behind) CreateClosingChange(SourceText text,
                                                                                                   StatementSyntax body,
                                                                                                   SyntaxToken lastToken,
                                                                                                   SyntaxToken nextToken,
                                                                                                   int? bodyLineEnd,
                                                                                                   string indentation,
                                                                                                   string endOfLine)
    {
        var brace = $"{indentation}}}";

        if (bodyLineEnd is int lineEnd)
        {
            return (new TextSpan(lineEnd, 0), string.Empty, brace, endOfLine);
        }

        if (nextToken.IsKind(SyntaxKind.EndOfFileToken))
        {
            return (new TextSpan(nextToken.SpanStart, 0), endOfLine, brace, string.Empty);
        }

        // The documentation of a declaration behind the body belongs to that declaration
        var nextCodeStart = DocumentingCommentUtilities.GetDocumentingCommentsStart(nextToken, DocumentingCommentUtilities.IsDocumentationComment)
                                ?? nextToken.SpanStart;
        var tail = TextSpan.FromBounds(lastToken.Span.End, nextCodeStart);
        var bodyTail = text.ToString(tail).TrimEnd(' ', '\t');
        var isElseOfSameStatement = body.Parent is IfStatementSyntax { Else: { } elseClause }
                                    && elseClause.ElseKeyword == nextToken;

        if (isElseOfSameStatement)
        {
            return (tail, bodyTail + endOfLine, brace, " ");
        }

        var nextIndentation = nextToken.Parent is SwitchLabelSyntax label
                                  ? BlankLineCodeFixUtilities.GetMovedLabelIndentation(text, label)
                                  : indentation;

        return (tail, bodyTail + endOfLine, brace, endOfLine + nextIndentation);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [_diagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return CreateFixAllProvider(static (context, document, diagnostics) => ApplyCodeFixesAsync(document,
                                                                                                   diagnostics.Select(static diagnostic => diagnostic.Location.SourceSpan),
                                                                                                   context.CancellationToken));
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);
        var endOfLine = LineEndingUtilities.DetectEndOfLine(root);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (TryCreateChanges(root, text, diagnostic.Location.SourceSpan, endOfLine, out _, out _) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(_title,
                                                      token => ApplyCodeFixesAsync(context.Document, [diagnostic.Location.SourceSpan], token),
                                                      GetType().Name),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}