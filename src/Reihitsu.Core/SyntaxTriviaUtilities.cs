using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Shared helpers for trivia analysis and rewrites
/// </summary>
public static class SyntaxTriviaUtilities
{
    #region Fields

    /// <summary>
    /// A single space whitespace trivia
    /// </summary>
    private static readonly SyntaxTrivia _singleSpace = SyntaxFactory.Whitespace(" ");

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Determines whether a line break separates two adjacent tokens, so that the right token stands on a later line than
    /// the left one (SHARED-BLANK-008). The line break is an end-of-line trivia, or the line break that ends a single-line
    /// documentation comment, a directive, or disabled text, which those trivia carry inside their own text; a line break
    /// inside the text of a multi-line comment does not separate the tokens (SHARED-BLANK-002)
    /// </summary>
    /// <param name="left">Token on the left side of the gap</param>
    /// <param name="right">Token on the right side of the gap</param>
    /// <returns><see langword="true"/> if a line break separates the tokens; otherwise, <see langword="false"/></returns>
    public static bool AreSeparatedByEndOfLine(SyntaxToken left, SyntaxToken right)
    {
        return left.TrailingTrivia.Any(EndsLine)
               || right.LeadingTrivia.Any(EndsLine);
    }

    /// <summary>
    /// Determines whether a trivia ends its line: an end-of-line trivia, or a trivia that carries the line break ending its
    /// line inside its own text (<see cref="EndsWithLineBreak"/>)
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia ends its line; otherwise, <see langword="false"/></returns>
    public static bool EndsLine(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.EndOfLineTrivia)
               || EndsWithLineBreak(trivia);
    }

    /// <summary>
    /// Determines whether a trivia carries the line break that ends its line inside its own text. Roslyn files that line
    /// break into the structure of a single-line documentation comment (<c>///</c>) and of a directive, and into the text of
    /// disabled code, rather than into a separate <see cref="SyntaxKind.EndOfLineTrivia"/>. Every other trivia leaves its
    /// line break as a sibling trivia, and a multi-line comment ends at its closing delimiter, so a line break inside its
    /// text never ends its line. A directive or comment at the end of a file without a final line break ends no line
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia's own text ends with a line terminator; otherwise, <see langword="false"/></returns>
    public static bool EndsWithLineBreak(SyntaxTrivia trivia)
    {
        if (IsDirectiveOrDisabledTextTrivia(trivia) == false
            && trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false)
        {
            return false;
        }

        return LineEndingUtilities.EndsWithLineTerminator(trivia.ToFullString());
    }

    /// <summary>
    /// Determines whether a trivia is a delimited comment (<c>/* */</c> or <c>/** */</c>) whose text holds a line terminator, so
    /// that its closing <c>*/</c> stands on a later line than its opening (SHARED-COMMENT-012). Every C# line terminator counts
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a delimited comment that spans several lines; otherwise, <see langword="false"/></returns>
    public static bool IsMultiLineDelimitedComment(SyntaxTrivia trivia)
    {
        return (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
               && LineEndingUtilities.ContainsLineTerminator(trivia.ToFullString());
    }

    /// <summary>
    /// Determines whether what follows a trivia list stands on the closing line of a delimited comment of the list that spans
    /// several lines (SHARED-COMMENT-012): no trivia behind the comment ends its line. A comment that starts and ends on that
    /// line may stand behind it
    /// </summary>
    /// <param name="triviaList">The trivia list to check</param>
    /// <returns><see langword="true"/> if the list ends on the closing line of such a comment; otherwise, <see langword="false"/></returns>
    public static bool EndsOnClosingLineOfComment(SyntaxTriviaList triviaList)
    {
        for (var triviaIndex = triviaList.Count - 1; triviaIndex >= 0; triviaIndex--)
        {
            if (EndsLine(triviaList[triviaIndex]))
            {
                return false;
            }

            if (IsMultiLineDelimitedComment(triviaList[triviaIndex]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a trivia is an XML documentation comment, in either the single-line (<c>///</c>) or
    /// the multi-line (<c>/** */</c>) form. Analyzers and their code fixes share this predicate so both ends
    /// agree on which comments carry documentation; drifting copies let an analyzer report a shape its fix
    /// cannot rewrite, which produces a code action that silently does nothing
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a documentation comment; otherwise, <see langword="false"/></returns>
    public static bool IsDocumentationCommentTrivia(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
               || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
    }

    /// <summary>
    /// Determines whether a trivia is a comment
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a comment; otherwise, <see langword="false"/></returns>
    public static bool IsCommentTrivia(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
               || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
               || IsDocumentationCommentTrivia(trivia);
    }

    /// <summary>
    /// Determines whether a token opens content, so that a comment whose owning token directly follows it is the first
    /// content behind an opening token and is preceded by no blank line. The formatter's blank line in front of a comment
    /// and the RH5020 analyzer read this one owner (FMT-BLANK-011, RH5020-002). An opening brace
    /// <c>{</c>, parenthesis <c>(</c>, or bracket <c>[</c> opens content in any construct; a <c>&lt;</c> opens content only
    /// when it opens a type parameter list, a type argument list, or a function pointer parameter list, and is an operator
    /// otherwise
    /// </summary>
    /// <param name="token">The token in front of the token that owns the comment</param>
    /// <returns><see langword="true"/> if the token opens content; otherwise, <see langword="false"/></returns>
    public static bool IsContentOpeningToken(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.OpenBraceToken or SyntaxKind.OpenParenToken or SyntaxKind.OpenBracketToken => true,
                   SyntaxKind.LessThanToken => token.Parent?.Kind() is SyntaxKind.TypeParameterList
                                                                    or SyntaxKind.TypeArgumentList
                                                                    or SyntaxKind.FunctionPointerParameterList,
                   _ => false,
               };
    }

    /// <summary>
    /// Determines whether the trivia is one of the conditional-compilation directives: <c>#if</c>, <c>#elif</c>, <c>#else</c>, or <c>#endif</c>
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a conditional directive; otherwise, <see langword="false"/></returns>
    public static bool IsConditionalDirective(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.IfDirectiveTrivia)
               || trivia.IsKind(SyntaxKind.ElifDirectiveTrivia)
               || trivia.IsKind(SyntaxKind.ElseDirectiveTrivia)
               || trivia.IsKind(SyntaxKind.EndIfDirectiveTrivia);
    }

    /// <summary>
    /// Determines whether a trivia is a <c>#region</c> or <c>#endregion</c> directive
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a region directive; otherwise, <see langword="false"/></returns>
    public static bool IsRegionDirective(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.RegionDirectiveTrivia)
               || trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia);
    }

    /// <summary>
    /// Determines whether a trivia is a preprocessor directive that the compiler excluded from the
    /// build, because it sits inside a branch that was not taken. Roslyn still parses such a directive
    /// into the tree — unlike the code around it, which collapses into a single disabled-text trivia —
    /// so a rewriter that walks directives reaches it unless it asks. Its surroundings are untouched
    /// disabled text, and any line break inserted next to it merges into that text where the
    /// "is there already a blank line" queries cannot see it, so layout edits repeat on every run
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a directive inside an inactive branch; otherwise, <see langword="false"/></returns>
    public static bool IsInactiveDirective(SyntaxTrivia trivia)
    {
        return trivia.HasStructure
               && trivia.GetStructure() is DirectiveTriviaSyntax { IsActive: false };
    }

    /// <summary>
    /// Determines whether a trivia of a list stands on the line of an inactive directive (<see cref="IsInactiveDirective"/>):
    /// it is the directive, which holds the rest of its line, or the whitespace in front of its number sign
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="triviaIndex">The index of the trivia in the list</param>
    /// <returns><see langword="true"/> if the trivia stands on the line of an inactive directive; otherwise, <see langword="false"/></returns>
    public static bool StandsOnInactiveDirectiveLine(SyntaxTriviaList triviaList, int triviaIndex)
    {
        return IsInactiveDirective(triviaList[triviaIndex])
               || (triviaList[triviaIndex].IsKind(SyntaxKind.WhitespaceTrivia)
                   && triviaIndex + 1 < triviaList.Count
                   && IsInactiveDirective(triviaList[triviaIndex + 1]));
    }

    /// <summary>
    /// Gets the trivia of a directive in which a tab is layout (RH5601-001, FMT-TAB-002): the whitespace in front of and behind
    /// each of its tokens, and in a <c>#region</c> or <c>#endregion</c> the text behind the keyword as well, which the compiler
    /// keeps as a message or, when it starts with <c>//</c>, as a comment. Every other text of a directive is no layout. This is
    /// the one statement of it, for RH5601 and for the formatter. An <c>#endregion</c> that no <c>#region</c> opens is recognized
    /// by its keyword, because the compiler reads it as a bad directive
    /// </summary>
    /// <param name="directive">Directive to inspect</param>
    /// <returns>The trivia, in the order of the text</returns>
    public static IEnumerable<SyntaxTrivia> GetDirectiveLayoutTrivia(DirectiveTriviaSyntax directive)
    {
        var isRegionDirective = directive.DirectiveNameToken.IsKind(SyntaxKind.RegionKeyword)
                                || directive.DirectiveNameToken.IsKind(SyntaxKind.EndRegionKeyword);

        return directive.DescendantTokens()
                        .SelectMany(static token => token.LeadingTrivia.Concat(token.TrailingTrivia))
                        .Where(trivia => isRegionDirective || trivia.IsKind(SyntaxKind.WhitespaceTrivia));
    }

    /// <summary>
    /// Determines whether a trivia is a preprocessor directive or disabled (conditionally compiled out) text.
    /// Such trivia carries conditional-compilation meaning that must not be silently dropped or joined
    /// mid-line by a formatting rewrite
    /// </summary>
    /// <param name="trivia">The trivia to check</param>
    /// <returns><see langword="true"/> if the trivia is a directive or disabled text; otherwise, <see langword="false"/></returns>
    public static bool IsDirectiveOrDisabledTextTrivia(SyntaxTrivia trivia)
    {
        return trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia);
    }

    /// <summary>
    /// Finds the index of the first trivia that is neither whitespace nor an end-of-line marker
    /// </summary>
    /// <param name="triviaList">The trivia list to inspect</param>
    /// <returns>The index of the first significant trivia, or -1 when none exists</returns>
    public static int FindFirstSignificantTriviaIndex(SyntaxTriviaList triviaList)
    {
        for (var triviaIndex = 0; triviaIndex < triviaList.Count; triviaIndex++)
        {
            var trivia = triviaList[triviaIndex];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false)
            {
                return triviaIndex;
            }
        }

        return -1;
    }

    /// <summary>
    /// Finds the index of the last trivia that is neither whitespace nor an end-of-line marker
    /// </summary>
    /// <param name="triviaList">The trivia list to inspect</param>
    /// <returns>The index of the last significant trivia, or -1 when none exists</returns>
    public static int FindLastSignificantTriviaIndex(SyntaxTriviaList triviaList)
    {
        var lastSignificantIndex = -1;

        for (var triviaIndex = 0; triviaIndex < triviaList.Count; triviaIndex++)
        {
            var trivia = triviaList[triviaIndex];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) || trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                continue;
            }

            lastSignificantIndex = triviaIndex;
        }

        return lastSignificantIndex;
    }

    /// <summary>
    /// Determines whether a trivia list contains a comment, preprocessor directive, or disabled text
    /// that prevents adjacent tokens from being safely joined onto one line
    /// </summary>
    /// <param name="triviaList">The trivia list to inspect</param>
    /// <returns><see langword="true"/> if the trivia prevents joining; otherwise, <see langword="false"/></returns>
    public static bool ContainsUnjoinableTrivia(SyntaxTriviaList triviaList)
    {
        return triviaList.Any(static trivia => IsCommentTrivia(trivia)
                                               || IsDirectiveOrDisabledTextTrivia(trivia));
    }

    /// <summary>
    /// Determines whether collapsing <paramref name="movedToken"/> onto the line that ends with
    /// <paramref name="anchorToken"/> would cross trivia that must keep its own line — a comment (including a
    /// documentation comment), a preprocessor directive, or disabled text sitting in the join gap. The formatter
    /// refuses that collapse, so analyzers and code fixes call this shared predicate to stay in lock-step and never
    /// flag (or offer a no-op fix for) a shape the formatter will not reshape
    /// </summary>
    /// <param name="anchorToken">The token whose trailing trivia the join would consume</param>
    /// <param name="movedToken">The token whose leading trivia the join would consume</param>
    /// <returns><see langword="true"/> if the join gap contains unjoinable trivia; otherwise, <see langword="false"/></returns>
    public static bool WouldJoinAcrossUnjoinableTrivia(SyntaxToken anchorToken,
                                                       SyntaxToken movedToken)
    {
        return ContainsUnjoinableTrivia(anchorToken.TrailingTrivia)
               || ContainsUnjoinableTrivia(movedToken.LeadingTrivia);
    }

    /// <summary>
    /// Finds the trivia at a position, as <see cref="SyntaxNode.FindTrivia(int, bool)"/> finds it without looking inside
    /// structured trivia, through the token whose leading or trailing trivia holds the position. Roslyn's search walks
    /// the children of every node on its way one after another, so a caller that looks at every line of a block with many
    /// statements would take time that grows with the square of their number; finding the token first does not
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="position">Position to inspect</param>
    /// <returns>The trivia that holds the position, or <see langword="default"/> when a token holds it</returns>
    public static SyntaxTrivia FindTrivia(SyntaxNode root, int position)
    {
        if (root.FullSpan.Contains(position) == false)
        {
            return root.FindTrivia(position);
        }

        var token = root.FindToken(position);
        var triviaList = position < token.SpanStart
                             ? token.LeadingTrivia
                             : token.TrailingTrivia;

        return token.Span.Contains(position)
                   ? default
                   : triviaList.FirstOrDefault(trivia => trivia.FullSpan.Contains(position));
    }

    /// <summary>
    /// Determines whether the specified position falls inside a comment or preprocessor-disabled text
    /// interior. The formatter never rewrites that content, and it may be semantically meaningful (for
    /// example, aligned example output or deliberately preserved inactive code), so violations there are
    /// exempt. Preprocessor directives themselves (for example the <c>#pragma</c> keyword line) are not
    /// included, since the formatter can rewrite that content
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="position">Position to inspect</param>
    /// <returns><see langword="true"/> if the position is inside a comment or disabled-text interior; otherwise, <see langword="false"/></returns>
    public static bool IsInsideCommentOrDisabledText(SyntaxNode root, int position)
    {
        var trivia = root.FindTrivia(position);

        return IsCommentOrDisabledTextTrivia(trivia);
    }

    /// <summary>
    /// Determines whether a trivia is a comment, a documentation comment included, or disabled text. A comment on the line of
    /// a directive is part of the directive's trivia and is none
    /// </summary>
    /// <param name="trivia">Trivia to inspect</param>
    /// <returns><see langword="true"/> if the trivia is a comment or disabled text; otherwise, <see langword="false"/></returns>
    public static bool IsCommentOrDisabledTextTrivia(SyntaxTrivia trivia)
    {
        return IsCommentTrivia(trivia)
               || trivia.IsKind(SyntaxKind.DisabledTextTrivia);
    }

    /// <summary>
    /// Determines whether the last non-whitespace, non-end-of-line trivia in the specified sequence is a
    /// preprocessor directive
    /// </summary>
    /// <param name="trivia">
    /// The trivia sequence to inspect, typically the trivia immediately preceding a
    /// statement or comment
    /// </param>
    /// <returns><see langword="true"/> if the sequence is immediately preceded by a preprocessor directive</returns>
    public static bool IsPrecededByDirective(IEnumerable<SyntaxTrivia> trivia)
    {
        var lastContentTrivia = trivia.LastOrDefault(candidate => candidate.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                                                  && candidate.IsKind(SyntaxKind.EndOfLineTrivia) == false);

        return lastContentTrivia is { IsDirective: true };
    }

    /// <summary>
    /// Determines whether the first non-whitespace, non-end-of-line trivia in the specified sequence is a
    /// preprocessor directive
    /// </summary>
    /// <param name="trivia">
    /// The trivia sequence to inspect, typically the trivia immediately following a
    /// statement
    /// </param>
    /// <returns><see langword="true"/> if the sequence is immediately followed by a preprocessor directive</returns>
    public static bool IsFollowedByDirective(IEnumerable<SyntaxTrivia> trivia)
    {
        var firstContentTrivia = trivia.FirstOrDefault(candidate => candidate.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                                                    && candidate.IsKind(SyntaxKind.EndOfLineTrivia) == false);

        return firstContentTrivia is { IsDirective: true };
    }

    /// <summary>
    /// Determines whether the specified span contains a conditional-compilation directive whose partner
    /// directive lies outside the span. Rewrites that relocate a span as one block — for example a region
    /// reorder that exchanges whole <c>#region</c>…<c>#endregion</c> texts — would carry such a directive
    /// away from its partner and leave the document with unmatched directives (CS1027/CS1028), so callers
    /// use this predicate to refuse the move instead
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <returns>
    /// <see langword="true"/> if the span contains an unbalanced conditional directive, or when
    /// <paramref name="root"/> is <see langword="null"/> and the span therefore cannot be inspected; otherwise,
    /// <see langword="false"/>
    /// </returns>
    public static bool ContainsUnbalancedConditionalDirectives(SyntaxNode root, TextSpan span)
    {
        return ContainsUnbalancedDirectives(root,
                                            span,
                                            SyntaxKind.IfDirectiveTrivia,
                                            SyntaxKind.EndIfDirectiveTrivia,
                                            refuseDetachedBranches: true);
    }

    /// <summary>
    /// Determines whether the specified span contains a <c>#region</c> or <c>#endregion</c> directive whose partner
    /// directive lies outside the span. Rewrites that relocate a span as one block — for example a member reorder
    /// that lifts a declaration over its neighbours — would carry such a directive away from its partner, leaving
    /// the surrounding declarations in a different region than the author wrote.
    /// <see cref="GetPositionSensitiveDirectives"/> deliberately ignores region directives because a region
    /// reorder relocates them on purpose; a member reorder must not, so it pairs that check with this one.
    /// Unlike the conditional variant there is no detached-branch case to refuse, because regions have no
    /// <c>#elif</c>/<c>#else</c> equivalent
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <returns>
    /// <see langword="true"/> if the span contains an unbalanced region directive, or when
    /// <paramref name="root"/> is <see langword="null"/> and the span therefore cannot be inspected; otherwise,
    /// <see langword="false"/>
    /// </returns>
    public static bool ContainsUnbalancedRegionDirectives(SyntaxNode root, TextSpan span)
    {
        return ContainsUnbalancedDirectives(root,
                                            span,
                                            SyntaxKind.RegionDirectiveTrivia,
                                            SyntaxKind.EndRegionDirectiveTrivia,
                                            refuseDetachedBranches: false);
    }

    /// <summary>
    /// Determines whether the specified span contains any preprocessor directive, of any kind. A directive must
    /// start its own line, so a rewrite that re-hosts the trivia of this span into the middle of a line cannot
    /// keep one. Callers that only relocate a span as a whole want the narrower
    /// <see cref="ContainsUnbalancedConditionalDirectives"/>, <see cref="ContainsUnbalancedRegionDirectives"/> or
    /// <see cref="GetPositionSensitiveDirectives"/> instead
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <returns>
    /// <see langword="true"/> if the span contains a directive, or when <paramref name="root"/> is
    /// <see langword="null"/> and the span therefore cannot be inspected; otherwise, <see langword="false"/>
    /// </returns>
    public static bool ContainsDirectives(SyntaxNode root, TextSpan span)
    {
        if (root == null)
        {
            return true;
        }

        return root.DescendantTrivia(span, descendIntoTrivia: true)
                   .Any(trivia => span.Contains(trivia.SpanStart) && trivia.IsDirective);
    }

    /// <summary>
    /// Determines whether the specified span contains a <c>#region</c> or <c>#endregion</c> directive, balanced or
    /// not. Rewrites that reconstruct source from token spans must guard these directives because moving or dropping
    /// either endpoint changes directive structure; callers that merely relocate a span want the narrower
    /// <see cref="ContainsUnbalancedRegionDirectives"/>
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <returns>
    /// <see langword="true"/> if the span contains a region directive, or when <paramref name="root"/> is
    /// <see langword="null"/> and the span therefore cannot be inspected; otherwise, <see langword="false"/>
    /// </returns>
    public static bool ContainsRegionDirectives(SyntaxNode root, TextSpan span)
    {
        if (root == null)
        {
            return true;
        }

        return root.DescendantTrivia(span, descendIntoTrivia: true)
                   .Any(trivia => span.Contains(trivia.SpanStart) && IsRegionDirective(trivia));
    }

    /// <summary>
    /// Gets the preprocessor directives that start inside the specified span and whose effect is bound to where they
    /// sit rather than to the block around them. <c>#pragma warning</c>, <c>#nullable</c> and <c>#line</c> all
    /// apply from their own position onwards, so a rewrite that relocates the surrounding block silently changes
    /// which code they cover. <c>#region</c>/<c>#endregion</c> are excluded because a region reorder moves them
    /// deliberately, and conditional directives are excluded because their pairing is checked by
    /// <see cref="ContainsUnbalancedConditionalDirectives"/>; every other directive kind — including a malformed
    /// one — counts, so callers stay safe for directives this method does not know about
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <returns>The position sensitive directives, in the order of the text</returns>
    public static IEnumerable<SyntaxTrivia> GetPositionSensitiveDirectives(SyntaxNode root, TextSpan span)
    {
        return root.DescendantTrivia(span, descendIntoTrivia: true)
                   .Where(trivia => span.Contains(trivia.SpanStart)
                                    && trivia.IsDirective
                                    && IsRegionDirective(trivia) == false
                                    && IsConditionalDirective(trivia) == false);
    }

    /// <summary>
    /// Determines whether the specified span contains a conditional-compilation directive (<c>#if</c>,
    /// <c>#elif</c>, <c>#else</c>, <c>#endif</c>) or disabled text. A rewrite that deletes a trailing separator
    /// because the parsed, active syntax list makes the preceding element look final is only valid for the
    /// preprocessor-symbol configuration in effect when the tree was parsed — under a different configuration,
    /// text the parser disabled can become active and follow that element without a separator. This holds for an
    /// <c>#if</c>; a gap that holds only <c>#elif</c>, <c>#else</c>, or <c>#endif</c> is kept as well by the formatter's
    /// decision (FMT-STRUCT-019), not because of this argument. The predicate
    /// is deliberately textual: it does not evaluate which branch is reachable, because that case-by-case
    /// reasoning about symbol configurations is what let the unsafe removal through in the first place.
    /// <see cref="GetPositionSensitiveDirectives"/> and <see cref="ContainsRegionDirectives"/> are excluded on
    /// purpose — neither a region directive nor <c>#pragma</c>/<c>#nullable</c>/<c>#line</c> can introduce a
    /// further list element under any symbol configuration, so a caller that used them here would withhold a
    /// safe removal
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <returns>
    /// <see langword="true"/> if the span contains a conditional-compilation directive or disabled text, or when
    /// <paramref name="root"/> is <see langword="null"/> and the span therefore cannot be inspected; otherwise,
    /// <see langword="false"/>
    /// </returns>
    public static bool ContainsConditionalCompilationBoundary(SyntaxNode root, TextSpan span)
    {
        if (root == null)
        {
            return true;
        }

        return root.DescendantTrivia(span, descendIntoTrivia: true)
                   .Any(trivia => span.Contains(trivia.SpanStart)
                                  && (IsConditionalDirective(trivia) || trivia.IsKind(SyntaxKind.DisabledTextTrivia)));
    }

    /// <summary>
    /// Determines whether an <c>#if</c> stands in front of a token of compiled code, behind the token before it. An <c>#if</c>
    /// nested in a later branch of a group that starts in front of the token before it does not count: that branch is not
    /// compiled, so its directives are not active (FMT-STRUCT-003)
    /// </summary>
    /// <param name="token">The token, in its document</param>
    /// <returns><see langword="true"/> if such an <c>#if</c> stands there; otherwise, <see langword="false"/></returns>
    public static bool StartsConditionalGroup(SyntaxToken token)
    {
        return token.LeadingTrivia.Any(static trivia => trivia.GetStructure() is IfDirectiveTriviaSyntax { IsActive: true });
    }

    /// <summary>
    /// Determines whether braces around the body of a statement or an <c>else</c> could change or break another build of the
    /// file, because a conditional directive marks a place where that build has other code: one stands in the owner's header
    /// behind its first token, in front of the body, or inside the body, or an <c>#if</c> stands directly behind a body that
    /// ends in a statement code there can continue. This is the one statement of these conditions (FMT-STRUCT-003), for the
    /// formatter and for the brace fixes (SHARED-BRACE-004). What a conditional group contains is not read
    /// </summary>
    /// <param name="body">The body, with the statement or <c>else</c> that owns it as its parent</param>
    /// <param name="isRootFollowedByIfDirective">Whether an <c>#if</c> stands directly behind the root of the body's tree; it decides only where no token follows the body in the tree, which does not occur in a whole document</param>
    /// <returns><see langword="true"/> if the braces could change another build; otherwise, <see langword="false"/></returns>
    public static bool CouldBracesChangeAnotherBuild(StatementSyntax body, bool isRootFollowedByIfDirective)
    {
        var owner = body.Parent;

        if (owner.ContainsDirectives
            && ContainsConditionalCompilationBoundary(owner, TextSpan.FromBounds(owner.GetFirstToken().Span.End, body.Span.End)))
        {
            return true;
        }

        return CanBeContinuedBehindIfDirective(body, isRootFollowedByIfDirective);
    }

    /// <summary>
    /// Determines whether code of another build can continue a statement, because an <c>#if</c> stands directly behind it and
    /// it ends in a statement that code behind it can continue: an <c>if</c> without <c>else</c>, or a <c>try</c>, which is the
    /// statement itself or lies in it and ends with its last token. A closing brace behind the statement would cut off the
    /// <c>else</c>, <c>catch</c>, or <c>finally</c> that the group can hold; what it holds is not read (FMT-STRUCT-003,
    /// FMT-SWITCH-010)
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="isRootFollowedByIfDirective">Whether an <c>#if</c> stands directly behind the root of the statement's tree; it decides only where no token follows the statement in the tree, which does not occur in a whole document</param>
    /// <returns><see langword="true"/> if code behind the <c>#if</c> can continue the statement; otherwise, <see langword="false"/></returns>
    public static bool CanBeContinuedBehindIfDirective(StatementSyntax statement, bool isRootFollowedByIfDirective)
    {
        var lastToken = statement.GetLastToken();
        var nextToken = lastToken.GetNextToken(includeZeroWidth: true);
        var isFollowedByIfDirective = nextToken.IsKind(SyntaxKind.None)
                                          ? isRootFollowedByIfDirective
                                          : StartsConditionalGroup(nextToken);

        // Every node between the last token and the statement ends with that token
        return isFollowedByIfDirective
               && lastToken.Parent
                           .AncestorsAndSelf()
                           .TakeWhile(node => node != statement.Parent)
                           .Any(static node => node is IfStatementSyntax { Else: null } or TryStatementSyntax);
    }

    /// <summary>
    /// Determines whether inserting a pair of braces at the two positions would split a directive pair across a
    /// brace: one brace lands inside the code between a directive and its partner and the other outside it. A
    /// conditional directive pairs with the next directive of its <c>#if</c> group and a region directive with its
    /// partner. A <c>#pragma warning</c> directive pairs, for each warning it names, with the next
    /// <c>#pragma warning</c> directive that names that warning or names none; a directive that names none stands for
    /// every warning. A <c>#nullable</c> directive pairs in the same way for the warnings and the annotations setting,
    /// and a <c>#line</c> or <c>#pragma checksum</c> directive with the next directive of its kind. A directive without
    /// a partner ends no effect in front of the end of the file, so it splits nothing. A pair of braces wholly inside
    /// or wholly outside the code between two partners does not split them. A brace inserted at the position of a
    /// directive lands in front of it
    /// </summary>
    /// <param name="root">Syntax root of the document</param>
    /// <param name="openBracePosition">Position the opening brace is inserted at</param>
    /// <param name="closeBracePosition">Position the closing brace is inserted at</param>
    /// <returns><see langword="true"/> if the braces would split a directive pair</returns>
    public static bool SplitsDirectivePair(SyntaxNode root, int openBracePosition, int closeBracePosition)
    {
        var scan = new DirectivePairSplitScan(openBracePosition, closeBracePosition);

        return root.DescendantTrivia(descendIntoTrivia: true)
                   .Where(trivia => trivia.IsDirective)
                   .Any(scan.Splits);
    }

    /// <summary>
    /// Sets the trailing whitespace of a token to the specified number of spaces while preserving non-whitespace trivia
    /// </summary>
    /// <param name="token">Token whose trailing whitespace to normalize</param>
    /// <param name="desiredSpaces">Desired number of trailing spaces</param>
    /// <param name="returnOriginalWhenUnchanged">
    /// Whether to return <paramref name="token"/> when its trailing trivia is already normalized
    /// </param>
    /// <returns>The token with normalized trailing whitespace</returns>
    public static SyntaxToken SetTrailingWhitespace(SyntaxToken token,
                                                    int desiredSpaces,
                                                    bool returnOriginalWhenUnchanged = true)
    {
        var trailing = token.TrailingTrivia;

        if (trailing.Count == 0)
        {
            if (desiredSpaces == 0)
            {
                return token;
            }

            return token.WithTrailingTrivia(CreateWhitespace(desiredSpaces));
        }

        if (trailing.All(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)))
        {
            if (desiredSpaces == 0)
            {
                return token.WithTrailingTrivia();
            }

            var desiredWhitespace = CreateWhitespace(desiredSpaces);

            if (returnOriginalWhenUnchanged
                && trailing.Count == 1
                && trailing[0].IsEquivalentTo(desiredWhitespace))
            {
                return token;
            }

            return token.WithTrailingTrivia(desiredWhitespace);
        }

        return NormalizeTrailingTriviaWithNonWhitespace(token,
                                                        trailing,
                                                        desiredSpaces,
                                                        returnOriginalWhenUnchanged);
    }

    /// <summary>
    /// Finds the trivia index immediately after the last preprocessor directive in the specified leading
    /// trivia, or index 0 when no directive is present
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia to scan for directives</param>
    /// <returns>The trivia index at which content following the leading directives begins</returns>
    public static int FindIndexAfterLeadingDirectives(SyntaxTriviaList leadingTrivia)
    {
        var insertIndex = 0;

        for (var triviaIndex = 0; triviaIndex < leadingTrivia.Count; triviaIndex++)
        {
            if (leadingTrivia[triviaIndex].IsDirective)
            {
                insertIndex = triviaIndex + 1;
            }
        }

        return insertIndex;
    }

    /// <summary>
    /// Determines whether the specified span contains a directive-nesting pair whose partner directive lies outside
    /// the span. Shared by the conditional and the region predicate, which differ only in the directive kinds that
    /// open and close a level and in whether a branch directive detached from its opener has to be refused
    /// </summary>
    /// <param name="root">Syntax node containing the span</param>
    /// <param name="span">Span to inspect</param>
    /// <param name="openKind">Directive kind that opens a nesting level</param>
    /// <param name="closeKind">Directive kind that closes a nesting level</param>
    /// <param name="refuseDetachedBranches">
    /// Whether an <c>#elif</c> or <c>#else</c> outside any nesting level has to be refused
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the span contains an unbalanced directive, or when <paramref name="root"/> is
    /// <see langword="null"/> and the span therefore cannot be inspected; otherwise, <see langword="false"/>
    /// </returns>
    private static bool ContainsUnbalancedDirectives(SyntaxNode root,
                                                     TextSpan span,
                                                     SyntaxKind openKind,
                                                     SyntaxKind closeKind,
                                                     bool refuseDetachedBranches)
    {
        if (root == null)
        {
            return true;
        }

        var nestingLevel = 0;

        foreach (var trivia in root.DescendantTrivia(span, descendIntoTrivia: true))
        {
            if (span.Contains(trivia.SpanStart) == false)
            {
                continue;
            }

            if (trivia.IsKind(openKind))
            {
                nestingLevel++;
            }
            else if (trivia.IsKind(closeKind))
            {
                nestingLevel--;

                if (nestingLevel < 0)
                {
                    return true;
                }
            }
            else if (refuseDetachedBranches
                     && nestingLevel == 0
                     && (trivia.IsKind(SyntaxKind.ElifDirectiveTrivia)
                         || trivia.IsKind(SyntaxKind.ElseDirectiveTrivia)))
            {
                return true;
            }
        }

        return nestingLevel != 0;
    }

    /// <summary>
    /// Determines whether two trivia lists have equivalent contents
    /// </summary>
    /// <param name="left">First trivia list</param>
    /// <param name="right">Second trivia list</param>
    /// <returns><see langword="true"/> if the trivia lists are equivalent; otherwise, <see langword="false"/></returns>
    private static bool AreEquivalent(SyntaxTriviaList left, SyntaxTriviaList right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        for (var triviaIndex = 0; triviaIndex < left.Count; triviaIndex++)
        {
            if (left[triviaIndex].IsEquivalentTo(right[triviaIndex]) == false)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Creates whitespace trivia containing the specified number of spaces
    /// </summary>
    /// <param name="spaceCount">Number of spaces</param>
    /// <returns>The whitespace trivia</returns>
    private static SyntaxTrivia CreateWhitespace(int spaceCount)
    {
        return spaceCount == 1
                   ? _singleSpace
                   : SyntaxFactory.Whitespace(new string(' ', spaceCount));
    }

    /// <summary>
    /// Normalizes trailing trivia that contains comments or other non-whitespace items
    /// </summary>
    /// <param name="token">Token whose trailing trivia to normalize</param>
    /// <param name="trailing">Trailing trivia to normalize</param>
    /// <param name="desiredSpaces">Desired number of spaces after the final non-whitespace trivia</param>
    /// <param name="returnOriginalWhenUnchanged">
    /// Whether to return <paramref name="token"/> when its trailing trivia is already normalized
    /// </param>
    /// <returns>The token with normalized trailing trivia</returns>
    private static SyntaxToken NormalizeTrailingTriviaWithNonWhitespace(SyntaxToken token,
                                                                        SyntaxTriviaList trailing,
                                                                        int desiredSpaces,
                                                                        bool returnOriginalWhenUnchanged)
    {
        var normalizedTrivia = NormalizeInteriorWhitespace(trailing, FindLastNonWhitespaceIndex(trailing));

        if (desiredSpaces > 0)
        {
            normalizedTrivia = normalizedTrivia.Add(CreateWhitespace(desiredSpaces));
        }

        if (returnOriginalWhenUnchanged
            && AreEquivalent(trailing, normalizedTrivia))
        {
            return token;
        }

        return token.WithTrailingTrivia(normalizedTrivia);
    }

    /// <summary>
    /// Finds the final non-whitespace trivia in a list
    /// </summary>
    /// <param name="trivia">The trivia list to inspect</param>
    /// <returns>The index of the final non-whitespace trivia, or <c>-1</c> when none exists</returns>
    private static int FindLastNonWhitespaceIndex(SyntaxTriviaList trivia)
    {
        for (var index = trivia.Count - 1; index >= 0; index--)
        {
            if (trivia[index].IsKind(SyntaxKind.WhitespaceTrivia) == false)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>
    /// Collapses whitespace runs before the final non-whitespace trivia to one space
    /// </summary>
    /// <param name="trivia">The trivia list to normalize</param>
    /// <param name="lastNonWhitespaceIndex">The index of the final non-whitespace trivia</param>
    /// <returns>The normalized trivia list</returns>
    private static SyntaxTriviaList NormalizeInteriorWhitespace(SyntaxTriviaList trivia, int lastNonWhitespaceIndex)
    {
        var normalized = SyntaxFactory.TriviaList();
        var previousWasWhitespace = false;

        for (var index = 0; index <= lastNonWhitespaceIndex; index++)
        {
            var current = trivia[index];

            if (current.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                if (previousWasWhitespace == false)
                {
                    normalized = normalized.Add(_singleSpace);
                }

                previousWasWhitespace = true;
            }
            else
            {
                normalized = normalized.Add(current);
                previousWasWhitespace = false;
            }
        }

        return normalized;
    }

    #endregion // Methods
}