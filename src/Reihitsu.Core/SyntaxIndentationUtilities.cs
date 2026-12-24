using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Shared syntax-depth policy for indentation-sensitive formatting, code fixes, and analyzers
/// </summary>
public static class SyntaxIndentationUtilities
{
    #region Constants

    /// <summary>
    /// Number of spaces in one indentation level
    /// </summary>
    public const int IndentSize = 4;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Computes the base indentation level of a node from its syntax-tree ownership
    /// </summary>
    /// <param name="node">Node whose base indentation level should be computed</param>
    /// <returns>Number of indenting ancestor constructs</returns>
    public static int ComputeBaseIndentLevel(SyntaxNode node)
    {
        var spanStart = node.SpanStart;
        var level = 0;
        var parent = node.Parent;

        while (parent != null)
        {
            if (IsIndentingAncestor(parent, spanStart))
            {
                level++;
            }

            parent = parent.Parent;
        }

        return level;
    }

    /// <summary>
    /// Computes the indentation level the full-tree layout gives a node at its position: the sum of
    /// <see cref="GetChildIndentLevel"/> over the node and each of its ancestors. That is one level per enclosing brace
    /// scope or switch section and one per unbraced embedded statement the node is or lies in, none for an <c>else if</c>,
    /// and none for an initializer or anonymous object (see <see cref="GetIndentingScopeRange"/> for why). This answers
    /// a different question from <see cref="ComputeBaseIndentLevel"/>, which recognizes those two kinds in addition.
    /// A node without a parent has level 0. The formatter takes this as the depth of a node-level formatting root
    /// </summary>
    /// <param name="node">Node whose indentation level should be computed</param>
    /// <returns>Number of indentation levels owned by the node's syntax ancestors</returns>
    public static int ComputeIndentLevel(SyntaxNode node)
    {
        var indentLevel = 0;
        var child = node;
        var parent = child.Parent;

        while (parent != null)
        {
            indentLevel = GetChildIndentLevel(parent, child, indentLevel);
            child = parent;
            parent = child.Parent;
        }

        return indentLevel;
    }

    /// <summary>
    /// Computes the indentation level inherited by a direct child of a syntax node
    /// </summary>
    /// <param name="parent">Syntax node that owns the child</param>
    /// <param name="child">Direct child node or token</param>
    /// <param name="indentLevel">Indentation level of the parent</param>
    /// <returns>Indentation level of the child</returns>
    public static int GetChildIndentLevel(SyntaxNode parent, SyntaxNodeOrToken child, int indentLevel)
    {
        var childIndentLevel = indentLevel;

        if (IsInsideScopeRange(child.SpanStart, GetIndentingScopeRange(parent)))
        {
            childIndentLevel++;
        }

        if (child.IsNode && child.AsNode() == GetEmbeddedStatement(parent))
        {
            childIndentLevel++;
        }

        return childIndentLevel;
    }

    /// <summary>
    /// Computes the indentation level inherited by trivia that belongs to a direct child token
    /// </summary>
    /// <param name="parent">Syntax node that owns the child token</param>
    /// <param name="trivia">Trivia whose indentation level should be computed</param>
    /// <param name="indentLevel">Indentation level of the parent</param>
    /// <returns>Indentation level of the trivia</returns>
    public static int GetTriviaIndentLevel(SyntaxNode parent, SyntaxTrivia trivia, int indentLevel)
    {
        return IsInsideScopeRange(trivia.SpanStart, GetIndentingScopeRange(parent))
                   ? indentLevel + 1
                   : indentLevel;
    }

    /// <summary>
    /// Determines whether a syntax node owns an indenting scope
    /// </summary>
    /// <param name="node">Syntax node to inspect</param>
    /// <returns><see langword="true"/> if the node owns an indenting scope</returns>
    public static bool IsIndentingScope(SyntaxNode node)
    {
        return GetIndentingScopeRange(node) != null;
    }

    /// <summary>
    /// Gets the braces of a brace scope that <see cref="ComputeBaseIndentLevel"/> counts when they enclose a position: a
    /// block, a type, a block-scoped namespace, an enum, a switch statement, an accessor list, an initializer of any kind,
    /// or an anonymous object. It is the one list of the brace scopes that this count uses; the layout model's own
    /// question, which scopes indent their children (<see cref="GetIndentingScopeRange"/>), is answered separately. The
    /// braces enclose a position that starts at or after the end of the opening brace and before the start of the
    /// closing brace. A brace the parser could not find has no width, so a position that starts exactly where the parser
    /// placed a missing opening brace is enclosed by it, the same as a position right after a present one. The braces are
    /// returned with a missing brace among them; <see cref="ComputeBaseIndentLevel"/> counts the scope only when both are
    /// present. A type declared with a semicolon has no braces and encloses nothing, and the braces of a declaration do
    /// not enclose its own attribute lists, which stand in front of them
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <param name="position">Position that the braces have to enclose</param>
    /// <param name="openBrace">The opening brace, which may be missing</param>
    /// <param name="closeBrace">The closing brace, which may be missing</param>
    /// <returns><see langword="true"/> if the node is such a brace scope and its braces enclose the position</returns>
    public static bool TryGetEnclosingBraces(SyntaxNode node, int position, out SyntaxToken openBrace, out SyntaxToken closeBrace)
    {
        (openBrace, closeBrace) = GetBraces(node);

        return openBrace.IsKind(SyntaxKind.None) == false
               && position >= openBrace.Span.End
               && position < closeBrace.SpanStart;
    }

    /// <summary>
    /// Determines whether a token stands between the delimiters of a construct that lays out its own lines
    /// (<see cref="GetConstructDelimiters"/>): behind the opening delimiter, up to and including the closing one. A query body
    /// has no delimiters and holds all its tokens. The analyzers decide with it which comments of a comment region belong to
    /// a nested construct, and the line-break phase decides with it which lines inside a list element it leaves to one
    /// </summary>
    /// <param name="node">Node on the path from the token to the construct around it</param>
    /// <param name="token">Token inside the node</param>
    /// <returns><see langword="true"/> if the node is such a construct and holds the token between its delimiters</returns>
    public static bool StandsBetweenDelimiters(SyntaxNode node, SyntaxToken token)
    {
        if (node is QueryBodySyntax)
        {
            return true;
        }

        var (open, close) = GetConstructDelimiters(node);

        return open.IsKind(SyntaxKind.None) == false
               && token.SpanStart >= open.Span.End
               && token.SpanStart <= close.SpanStart;
    }

    /// <summary>
    /// Determines whether a node on the path from a token to the construct around it lays out the token's line itself. The
    /// constructs are those of <see cref="StandsBetweenDelimiters"/>, but each holds every token of its own syntax, also one
    /// in front of its opening delimiter or behind its closing one; a recursive pattern holds the tokens around its clauses,
    /// and only a collection expression does not hold its <c>[</c>. The indentation phase decides with it which kept lines
    /// inside a list element it aligns with the element (FMT-INDENT-013)
    /// </summary>
    /// <param name="node">Node on the path from the token to the construct around it</param>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the node owns the token's line</returns>
    public static bool IsOwningConstruct(SyntaxNode node, SyntaxToken token)
    {
        return node switch
               {
                   CollectionExpressionSyntax collection => token != collection.OpenBracketToken,
                   RecursivePatternSyntax or QueryBodySyntax => true,
                   _ => GetConstructDelimiters(node).Open.IsKind(SyntaxKind.None) == false
               };
    }

    /// <summary>
    /// Determines whether any ancestor of a node, all the way to the root, is an object initializer or an
    /// anonymous object - not only the nearest one. Both are anchor-derived rather than level-derived: their
    /// members align to a token's own column plus one indentation size, not to a multiple of
    /// <see cref="IndentSize"/> counted from ancestry, so no caller of <see cref="ComputeBaseIndentLevel"/> or
    /// <see cref="ComputeIndentLevel"/> can turn "one more initializer" into the column the formatter's
    /// own alignment contributors would place it at. The search cannot stop at the first brace scope it meets:
    /// a block nested inside an initializer is itself anchor-positioned, even though the block itself is a
    /// recognized brace scope. A caller that needs that column when this returns <see langword="true"/> has to
    /// read it from the current source text instead of computing it
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <returns><see langword="true"/> if such an ancestor exists</returns>
    public static bool HasAnchorScopeAncestor(SyntaxNode node)
    {
        for (var ancestor = node.Parent; ancestor != null; ancestor = ancestor.Parent)
        {
            if (ancestor is InitializerExpressionSyntax or AnonymousObjectCreationExpressionSyntax)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Writes the lines of moved code moved by a number of columns (SHARED-FIX-007, <i>Moved code</i>): every line moves
    /// by the same number of columns, so its lines keep their columns relative to each other, except the lines
    /// <see cref="KeepsItsColumn"/> keeps in their column. A blank line, which holds only whitespace and does not start
    /// inside a string or a comment that spans lines or in disabled text, is written empty. Each character counts as one
    /// column, a tab included: a right shift writes spaces in front of a line, and a left shift removes whitespace
    /// characters from its start. A shift is refused when a line of the span starts inside a string or a comment that
    /// spans lines (<see cref="SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines"/>), or is a line of disabled text,
    /// none of which can move without changing its content, and when a left shift would remove more characters from a
    /// moving line than whitespace starts it with (SHARED-ORDER-010); a shift of zero moves no line and is never refused.
    /// The statements a fix wraps into a new block classify the lines of such strings and comments instead
    /// (<see cref="TryShiftWrappedLines"/>)
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span that starts at the start of a line; its last line ends at the span's end</param>
    /// <param name="shift">Number of columns to move each line by; negative to the left</param>
    /// <param name="shiftedText">The lines of the span, moved</param>
    /// <returns><see langword="true"/> if every line of the span can move</returns>
    public static bool TryShiftMovedLines(SyntaxNode root, SourceText text, TextSpan span, int shift, out string shiftedText)
    {
        return TryShiftLines(root, text, span, shift, false, out shiftedText);
    }

    /// <summary>
    /// Writes the lines of the statements the RH7004 fix wraps into a new block, of the block the RH3004 fix keeps as the
    /// lambda's block body, or of an operand the RH3005 fix swaps, moved by a number of columns (SHARED-FIX-007,
    /// <i>Moved code</i>), as <see cref="TryShiftMovedLines"/> writes moved code, except that a line that starts inside a string or a comment
    /// that spans lines is classified by what it starts inside (<see cref="MovesWithWrappedCode"/>) instead of refusing
    /// the shift: a line that keeps its column is written as it stands, and a line inside a raw string literal whose
    /// opening quotes move moves with them, a content line that holds only whitespace losing at most the whitespace it has
    /// on a shift to the left. A shift is refused for a line of disabled text and when a left shift would remove more
    /// characters from a moving line that holds text than whitespace starts it with (RH7004-007, RH3004-006)
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span that starts at the start of a line; its last line ends at the span's end</param>
    /// <param name="shift">Number of columns to move each moving line by; negative to the left</param>
    /// <param name="shiftedText">The lines of the span, moved</param>
    /// <returns><see langword="true"/> if every line of the span can be written</returns>
    public static bool TryShiftWrappedLines(SyntaxNode root, SourceText text, TextSpan span, int shift, out string shiftedText)
    {
        return TryShiftLines(root, text, span, shift, true, out shiftedText);
    }

    /// <summary>
    /// Determines whether a line of moved code keeps its column when the code around it moves (SHARED-FIX-007,
    /// <i>Moved code</i>): a blank line; a comment line, which holds nothing but comments and whitespace and whose first
    /// comment starts in column 0, each line of a documentation comment written with <c>///</c> decided on its own
    /// marker; and the line of a directive other than <c>#region</c> and <c>#endregion</c>. Every other line moves, above
    /// all every line that holds code, also where a comment in column 0 stands in front of the code
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="line">Line</param>
    /// <param name="end">End of the moved code; the part of the line behind it is not looked at</param>
    /// <returns><see langword="true"/> if the line keeps its column</returns>
    public static bool KeepsItsColumn(SyntaxNode root, SourceText text, TextLine line, int end)
    {
        var lineEnd = System.Math.Min(line.End, end);
        var position = GetIndentationEnd(text, line.Start, lineEnd);

        if (position == lineEnd)
        {
            return true;
        }

        var firstTrivia = SyntaxTriviaUtilities.FindTrivia(root, position);

        if (firstTrivia.IsDirective)
        {
            return firstTrivia.IsKind(SyntaxKind.RegionDirectiveTrivia) == false
                   && firstTrivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia) == false;
        }

        // A comment in column 0 stands in the leading trivia of the token behind it, so the line holds code when that
        // token starts on it
        return position == line.Start
               && (firstTrivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                   || firstTrivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                   || firstTrivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                   || firstTrivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
               && root.FindToken(position).SpanStart >= lineEnd;
    }

    /// <summary>
    /// Determines whether the whitespace in front of the first character of a moving line of a span holds a tab
    /// (SHARED-FIX-013): every line that starts in the span, holds text in front of the span's end, and does not keep its
    /// column (<see cref="KeepsItsColumn"/>). A tab there has no single column count, so a fix that lays such a line out
    /// in a column of its own is withheld rather than measured. A tab on a blank line, in front of a line that keeps its
    /// column, or behind the first character of a line is not looked at
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span; its first line is looked at when the span starts at the start of that line</param>
    /// <returns><see langword="true"/> if a moving line has a tab in front of its first character</returns>
    public static bool HoldsTabInFrontOfMovingLine(SyntaxNode root, SourceText text, TextSpan span)
    {
        return HoldsTabInFrontOfLine(root, text, span, false);
    }

    /// <summary>
    /// Determines whether the whitespace in front of the first character of a moving line of the statements the RH7004
    /// fix wraps into a new block, or of the block the RH3004 fix keeps as the lambda's block body, holds a tab
    /// (RH7004-007, RH3004-006), as <see cref="HoldsTabInFrontOfMovingLine"/> decides it, except that the moving lines are
    /// those <see cref="MovesWithWrappedCode"/> moves: a line inside a string or a comment that spans lines that keeps its
    /// column is not looked at, and a line of a raw string literal whose opening quotes move is
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span; its first line is looked at when the span starts at the start of that line</param>
    /// <returns><see langword="true"/> if a moving line has a tab in front of its first character</returns>
    public static bool HoldsTabInFrontOfWrappedMovingLine(SyntaxNode root, SourceText text, TextSpan span)
    {
        return HoldsTabInFrontOfLine(root, text, span, true);
    }

    /// <summary>
    /// Gets the lines above a token (FMT-PIPE-037): the lines in front of the token's line that start inside its leading
    /// trivia, where that trivia starts at the start of a line and holds a comment, a directive, or disabled text in front
    /// of that line. Leading trivia that starts behind code, such as a <c>///</c> comment written behind the code in front of
    /// the token, gives the token no lines above it, and so does a comment in front of the token on the token's own line
    /// </summary>
    /// <param name="token">The token, in its syntax tree</param>
    /// <param name="text">Text of the token's syntax tree</param>
    /// <param name="span">The lines above the token, from the start of the first through the start of the token's line</param>
    /// <returns><see langword="true"/> if the token has lines above it</returns>
    public static bool TryGetLinesAbove(SyntaxToken token, SourceText text, out TextSpan span)
    {
        var fullStart = token.FullSpan.Start;
        var tokenLineStart = text.Lines.GetLineFromPosition(token.SpanStart).Start;

        if (text.Lines.GetLineFromPosition(fullStart).Start != fullStart
            || fullStart == tokenLineStart
            || token.LeadingTrivia.Any(trivia => trivia.SpanStart < tokenLineStart
                                                 && trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                                 && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false) == false)
        {
            span = default;

            return false;
        }

        span = TextSpan.FromBounds(fullStart, tokenLineStart);

        return true;
    }

    /// <summary>
    /// Determines whether the lines above a part stay with it (FMT-PIPE-037, SHARED-FIX-013): the part's first token is not
    /// the target's first token, whose leading trivia is the target's and stays as FMT-PIPE-017 states, it has lines above it
    /// (<see cref="TryGetLinesAbove"/>), and the <c>///</c> comments in them line up
    /// (<see cref="MarkersLineUp"/>). This is the one statement of the rule: the layout-only mode keeps the lines it holds
    /// true for, and the code fixes that lay out a construct around its parts withhold the fix for a tab only in front of
    /// such lines
    /// </summary>
    /// <param name="partFirstToken">The part's first token, in its syntax tree</param>
    /// <param name="targetFirstToken">The first token of the target the part belongs to, in the same syntax tree</param>
    /// <param name="text">Text of the syntax tree</param>
    /// <returns><see langword="true"/> if the lines above the part stay with it</returns>
    public static bool LinesAboveStayWithPart(SyntaxToken partFirstToken, SyntaxToken targetFirstToken, SourceText text)
    {
        return partFirstToken != targetFirstToken
               && TryGetLinesAbove(partFirstToken, text, out _)
               && MarkersLineUp(partFirstToken, text);
    }

    /// <summary>
    /// Determines whether the whitespace in front of the first character of a line above a token that moves with the token
    /// holds a tab (SHARED-FIX-013, FMT-PIPE-037). The lines above are those <see cref="TryGetLinesAbove"/> gives. A line
    /// keeps its column, and its tab withholds nothing, where it is a blank line, a line of disabled text, a later line of a
    /// comment that spans lines other than a <c>///</c> comment, or a line <see cref="KeepsItsColumn"/> keeps; a line of a
    /// <c>///</c> comment is decided on its own marker
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="token">The token, in <paramref name="root"/></param>
    /// <returns><see langword="true"/> if a moving line above the token has a tab in front of its first character</returns>
    public static bool HoldsTabInFrontOfMovingLineAbove(SyntaxNode root, SourceText text, SyntaxToken token)
    {
        if (TryGetLinesAbove(token, text, out var span) == false)
        {
            return false;
        }

        for (var lineNumber = text.Lines.GetLineFromPosition(span.Start).LineNumber; text.Lines[lineNumber].Start < span.End; lineNumber++)
        {
            var line = text.Lines[lineNumber];
            var indentationEnd = GetIndentationEnd(text, line.Start, line.End);

            if (indentationEnd == line.End
                || text.ToString(TextSpan.FromBounds(line.Start, indentationEnd)).IndexOf('\t') < 0)
            {
                continue;
            }

            var trivia = SyntaxTriviaUtilities.FindTrivia(root, indentationEnd);

            if (trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                || (trivia.SpanStart < indentationEnd
                    && trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false))
            {
                continue;
            }

            if (KeepsItsColumn(root, text, line, token.SpanStart) == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a line of the statements the RH7004 fix wraps into a new block, of the block the RH3004 fix
    /// keeps as the lambda's block body, or of an operand the RH3005 fix swaps, moves with them (SHARED-FIX-007, <i>Moved code</i>). A line that starts inside
    /// the text of a string literal that is not a raw string literal or inside a delimited comment, which began on an
    /// earlier line, keeps its column (<see cref="RawStringLiteralUtilities.StartsInsideNestedText"/>). A line that starts
    /// inside a raw string literal, also in one of its holes at any depth, moves exactly as the line of the innermost such
    /// literal's opening quotes, which is classified by this rule too. A line that starts in a hole of, or at the closing
    /// quote of, an interpolated string that is not raw, outside every raw string literal, keeps its column. Every other
    /// line is decided as moved code: a blank line moves, so it is written empty, and a line <see cref="KeepsItsColumn"/>
    /// keeps stays. A line of disabled text can neither move nor keep its column, so the fix that moves it is withheld
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="line">Line</param>
    /// <param name="end">End of the moved code; the part of the line behind it is not looked at</param>
    /// <returns><see langword="true"/> if the line moves, <see langword="false"/> if it keeps its column as written, and <see langword="null"/> for a line of disabled text</returns>
    public static bool? MovesWithWrappedCode(SyntaxNode root, SourceText text, TextLine line, int end)
    {
        var lineStart = line.Start;

        if (RawStringLiteralUtilities.StartsInsideNestedText(root, lineStart))
        {
            return false;
        }

        var trivia = SyntaxTriviaUtilities.FindTrivia(root, lineStart);

        if (trivia.IsKind(SyntaxKind.DisabledTextTrivia)
            && trivia.Span.Contains(lineStart))
        {
            return null;
        }

        var startsInsideInterpolatedString = false;

        // A string cannot hold a member declaration, so no string around the line starts in front of the innermost one
        for (var node = root.FindToken(lineStart).Parent; node != null && node is not MemberDeclarationSyntax; node = node.Parent)
        {
            if (node.SpanStart >= lineStart)
            {
                continue;
            }

            if (RawStringLiteralUtilities.IsRawStringLiteralThatCanSpanLines(node))
            {
                return MovesWithWrappedCode(root, text, text.Lines.GetLineFromPosition(node.SpanStart), end);
            }

            startsInsideInterpolatedString |= node is InterpolatedStringExpressionSyntax;
        }

        if (startsInsideInterpolatedString)
        {
            return false;
        }

        var lineEnd = System.Math.Min(line.End, end);

        return GetIndentationEnd(text, lineStart, lineEnd) == lineEnd
               || KeepsItsColumn(root, text, line, end) == false;
    }

    /// <summary>
    /// Determines whether an ancestor owns an indenting scope containing the specified position: a brace scope whose
    /// braces enclose the position and are both present (<see cref="TryGetEnclosingBraces"/>), or a switch section whose
    /// statements hold it. This model additionally recognizes <see cref="InitializerExpressionSyntax"/> and
    /// <see cref="AnonymousObjectCreationExpressionSyntax"/>, unlike <see cref="GetIndentingScopeRange"/>, because
    /// its consumer - <see cref="ComputeBaseIndentLevel"/>'s caller in the attribute-placement code fixes - needs an
    /// absolute level for every node, including one nested in an initializer, rather than a level that stops at the
    /// nearest brace scope. The formatter does not use this count: its node-level entry points take the depth the
    /// indentation phase gives a node through <see cref="GetChildIndentLevel"/>. The approximation this produces for an
    /// initializer-nested node is deliberately inexact: it undercounts the anchor-derived column by not accounting for
    /// the initializer's own alignment. A caller that instead needs the exact anchor-derived column - as the attribute-placement
    /// code fixes in <c>Reihitsu.Analyzer.CodeFixes</c> do - must check <see cref="HasAnchorScopeAncestor"/> and
    /// read the column from source text when it returns <see langword="true"/>, the same way those code fixes do
    /// </summary>
    /// <param name="node">Ancestor to inspect</param>
    /// <param name="spanStart">Position of the nested node</param>
    /// <returns><see langword="true"/> if the ancestor adds one indentation level</returns>
    private static bool IsIndentingAncestor(SyntaxNode node, int spanStart)
    {
        if (node is SwitchSectionSyntax switchSection)
        {
            return IsInsideScopeRange(spanStart, GetIndentingScopeRange(switchSection));
        }

        return TryGetEnclosingBraces(node, spanStart, out var openBrace, out var closeBrace)
               && openBrace.IsMissing == false
               && closeBrace.IsMissing == false;
    }

    /// <summary>
    /// Gets the delimiters of a construct that lays out the lines between them: the braces of a brace scope, an initializer,
    /// or an anonymous object (<see cref="GetBraces"/>), the braces around the arms of a switch expression, the delimiters of
    /// a pattern's property clause, its positional clause, a list pattern, or a parenthesized pattern, the brackets of a
    /// collection expression, and the braces of an interpolation. It is the one list of these constructs
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <returns>The delimiters, or default tokens if the node is no such construct</returns>
    private static (SyntaxToken Open, SyntaxToken Close) GetConstructDelimiters(SyntaxNode node)
    {
        return node switch
               {
                   SwitchExpressionSyntax switchExpression => (switchExpression.OpenBraceToken, switchExpression.CloseBraceToken),
                   PropertyPatternClauseSyntax propertyClause => (propertyClause.OpenBraceToken, propertyClause.CloseBraceToken),
                   PositionalPatternClauseSyntax positionalClause => (positionalClause.OpenParenToken, positionalClause.CloseParenToken),
                   ListPatternSyntax listPattern => (listPattern.OpenBracketToken, listPattern.CloseBracketToken),
                   ParenthesizedPatternSyntax parenthesizedPattern => (parenthesizedPattern.OpenParenToken, parenthesizedPattern.CloseParenToken),
                   CollectionExpressionSyntax collection => (collection.OpenBracketToken, collection.CloseBracketToken),
                   InterpolationSyntax interpolation => (interpolation.OpenBraceToken, interpolation.CloseBraceToken),
                   _ => GetBraces(node)
               };
    }

    /// <summary>
    /// Gets the braces of a block, a type, a block-scoped namespace, an enum, a switch statement, an accessor list, an
    /// initializer of any kind, or an anonymous object
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <returns>The braces, or default tokens if the node has none</returns>
    private static (SyntaxToken Open, SyntaxToken Close) GetBraces(SyntaxNode node)
    {
        return node switch
               {
                   BlockSyntax block => (block.OpenBraceToken, block.CloseBraceToken),
                   TypeDeclarationSyntax typeDeclaration => (typeDeclaration.OpenBraceToken, typeDeclaration.CloseBraceToken),
                   NamespaceDeclarationSyntax namespaceDeclaration => (namespaceDeclaration.OpenBraceToken, namespaceDeclaration.CloseBraceToken),
                   EnumDeclarationSyntax enumDeclaration => (enumDeclaration.OpenBraceToken, enumDeclaration.CloseBraceToken),
                   SwitchStatementSyntax switchStatement => (switchStatement.OpenBraceToken, switchStatement.CloseBraceToken),
                   AccessorListSyntax accessorList => (accessorList.OpenBraceToken, accessorList.CloseBraceToken),
                   InitializerExpressionSyntax initializer => (initializer.OpenBraceToken, initializer.CloseBraceToken),
                   AnonymousObjectCreationExpressionSyntax anonymousObject => (anonymousObject.OpenBraceToken, anonymousObject.CloseBraceToken),
                   _ => (default, default)
               };
    }

    /// <summary>
    /// Gets an unbraced embedded statement that receives one indentation level from its owner
    /// </summary>
    /// <param name="node">Potential embedded-statement owner</param>
    /// <returns>The embedded statement, or <see langword="null"/> when the owner has none or owns a block</returns>
    private static StatementSyntax GetEmbeddedStatement(SyntaxNode node)
    {
        var statement = node switch
                        {
                            IfStatementSyntax ifStatement => ifStatement.Statement,
                            ElseClauseSyntax { Statement: IfStatementSyntax } => null,
                            ElseClauseSyntax elseClause => elseClause.Statement,
                            WhileStatementSyntax whileStatement => whileStatement.Statement,
                            DoStatementSyntax doStatement => doStatement.Statement,
                            ForStatementSyntax forStatement => forStatement.Statement,
                            CommonForEachStatementSyntax forEachStatement => forEachStatement.Statement,
                            UsingStatementSyntax usingStatement => usingStatement.Statement,
                            LockStatementSyntax lockStatement => lockStatement.Statement,
                            FixedStatementSyntax fixedStatement => fixedStatement.Statement,
                            _ => null
                        };

        return statement is BlockSyntax ? null : statement;
    }

    /// <summary>
    /// Gets the range of a syntax scope that adds one indentation level to its children, backing
    /// <see cref="GetChildIndentLevel"/>, <see cref="GetTriviaIndentLevel"/>, and <see cref="IsIndentingScope"/>.
    /// A switch section is expressed as the interval spanning its own statements rather than as a brace pair,
    /// because a section owns no braces of its own; the interval starts at the first statement's own start so
    /// that statement is included, matching the direct-child arm this model previously carried for switch
    /// sections. This model deliberately omits <see cref="InitializerExpressionSyntax"/> and
    /// <see cref="AnonymousObjectCreationExpressionSyntax"/>, unlike <see cref="IsIndentingAncestor"/>: their
    /// members are anchor-derived, aligned to a token's own column plus one indentation size rather than a
    /// brace-scope level, and pass-2 alignment contributors in <c>Reihitsu.Formatter.Pipeline.Indentation</c> -
    /// which this model's consumers (<see cref="GetChildIndentLevel"/>'s <c>LayoutComputer</c> and RH5204 callers)
    /// already delegate to for those columns - already own them
    /// </summary>
    /// <param name="node">Potential scope owner</param>
    /// <returns>Start and end of the indenting range; otherwise, <see langword="null"/></returns>
    private static (int Start, int End)? GetIndentingScopeRange(SyntaxNode node)
    {
        SyntaxToken openBrace;
        SyntaxToken closeBrace;

        switch (node)
        {
            case NamespaceDeclarationSyntax namespaceDeclaration:
                {
                    openBrace = namespaceDeclaration.OpenBraceToken;
                    closeBrace = namespaceDeclaration.CloseBraceToken;
                }
                break;

            case BaseTypeDeclarationSyntax typeDeclaration:
                {
                    openBrace = typeDeclaration.OpenBraceToken;
                    closeBrace = typeDeclaration.CloseBraceToken;
                }
                break;

            case BlockSyntax block:
                {
                    openBrace = block.OpenBraceToken;
                    closeBrace = block.CloseBraceToken;
                }
                break;

            case SwitchStatementSyntax switchStatement:
                {
                    openBrace = switchStatement.OpenBraceToken;
                    closeBrace = switchStatement.CloseBraceToken;
                }
                break;

            case AccessorListSyntax accessorList:
                {
                    openBrace = accessorList.OpenBraceToken;
                    closeBrace = accessorList.CloseBraceToken;
                }
                break;

            case SwitchSectionSyntax switchSection:
                {
                    return switchSection.Statements.Count == 0
                               ? null
                               : (switchSection.Statements[0].SpanStart, switchSection.Statements[switchSection.Statements.Count - 1].Span.End);
                }

            default:
                {
                    return null;
                }
        }

        return openBrace.IsMissing || closeBrace.IsMissing
                   ? null
                   : (openBrace.Span.End, closeBrace.SpanStart);
    }

    /// <summary>
    /// Determines whether a position lies within an optional indenting range
    /// </summary>
    /// <param name="position">Position to inspect</param>
    /// <param name="scopeRange">Optional indenting range</param>
    /// <returns><see langword="true"/> if the position lies inside the range</returns>
    private static bool IsInsideScopeRange(int position, (int Start, int End)? scopeRange)
    {
        return scopeRange is { } range
               && position >= range.Start
               && position < range.End;
    }

    /// <summary>
    /// Writes the lines of moved code moved by a number of columns, as <see cref="TryShiftMovedLines"/> and
    /// <see cref="TryShiftWrappedLines"/> state
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span that starts at the start of a line; its last line ends at the span's end</param>
    /// <param name="shift">Number of columns to move each moving line by; negative to the left</param>
    /// <param name="classifiesStringsAndComments">Whether a line inside a string or a comment that spans lines is classified (<see cref="MovesWithWrappedCode"/>) instead of refusing the shift</param>
    /// <param name="shiftedText">The lines of the span, moved</param>
    /// <returns><see langword="true"/> if every line of the span can be written</returns>
    private static bool TryShiftLines(SyntaxNode root,
                                      SourceText text,
                                      TextSpan span,
                                      int shift,
                                      bool classifiesStringsAndComments,
                                      out string shiftedText)
    {
        shiftedText = null;

        var builder = new StringBuilder();
        var spanningContent = classifiesStringsAndComments
                                  ? null
                                  : SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines(root, span).ToList();

        for (var lineNumber = text.Lines.GetLineFromPosition(span.Start).LineNumber;
             lineNumber < text.Lines.Count && text.Lines[lineNumber].Start < span.End;
             lineNumber++)
        {
            if (TryAppendShiftedLine(root, text, span, text.Lines[lineNumber], shift, spanningContent, builder) == false)
            {
                return false;
            }
        }

        shiftedText = builder.ToString();

        return true;
    }

    /// <summary>
    /// Determines whether a line of moved code keeps its column, as <see cref="TryAppendShiftedLine"/> needs
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span that starts at the start of a line</param>
    /// <param name="line">Line</param>
    /// <param name="spanningContent">Spans of the strings and comments that span lines; <see langword="null"/> when such lines are classified (<see cref="MovesWithWrappedCode"/>)</param>
    /// <param name="isBlank">Whether the line is blank</param>
    /// <returns><see langword="true"/> if the line keeps its column, <see langword="false"/> if it moves, <see langword="null"/> if it cannot move</returns>
    private static bool? GetKeepsColumn(SyntaxNode root, SourceText text, TextSpan span, TextLine line, List<TextSpan> spanningContent, bool isBlank)
    {
        if (line.Start < span.Start)
        {
            return isBlank == false && KeepsItsColumn(root, text, line, span.End);
        }

        if (spanningContent == null)
        {
            return MovesWithWrappedCode(root, text, line, span.End) is { } moves ? moves == false : null;
        }

        return StartsInsideContent(root, spanningContent, line.Start)
                   ? null
                   : isBlank == false && KeepsItsColumn(root, text, line, span.End);
    }

    /// <summary>
    /// Writes one line of moved code moved by a number of columns, as <see cref="TryShiftMovedLines"/> and
    /// <see cref="TryShiftWrappedLines"/> state. A blank line is written empty, except a content line of a raw string
    /// literal that holds only whitespace, which is text of the literal and loses at most the whitespace it has on a shift
    /// to the left. Such a line starts inside a token — the literal, or a text token of an interpolated one, which for the
    /// first content line starts at the line's start — while a blank line of code starts in trivia
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span that starts at the start of a line; its last line ends at the span's end</param>
    /// <param name="line">Line</param>
    /// <param name="shift">Number of columns to move the line by when it moves; negative to the left</param>
    /// <param name="spanningContent">Spans of the strings and comments that span lines, whose lines cannot move; <see langword="null"/> when such lines are classified (<see cref="MovesWithWrappedCode"/>)</param>
    /// <param name="builder">Builder the line is written to</param>
    /// <returns><see langword="true"/> if the line can be written</returns>
    private static bool TryAppendShiftedLine(SyntaxNode root,
                                             SourceText text,
                                             TextSpan span,
                                             TextLine line,
                                             int shift,
                                             List<TextSpan> spanningContent,
                                             StringBuilder builder)
    {
        var lineText = text.ToString(TextSpan.FromBounds(line.Start, System.Math.Min(line.EndIncludingLineBreak, span.End)));
        var indentationEnd = GetIndentationEnd(text, line.Start, line.End);
        var isBlank = line.End <= span.End
                      && indentationEnd == line.End;
        var keepsColumn = GetKeepsColumn(root, text, span, line, spanningContent, isBlank);

        if (keepsColumn == null
            && shift != 0)
        {
            return false;
        }

        if (keepsColumn != false
            || (isBlank == false && shift == 0))
        {
            builder.Append(lineText);
        }
        else if (isBlank
                 && (spanningContent != null
                     || line.Start < span.Start
                     || line.Start == line.End
                     || root.FindToken(line.Start).Span.Contains(line.Start) == false))
        {
            builder.Append(lineText, line.End - line.Start, lineText.Length - (line.End - line.Start));
        }
        else if (shift >= 0)
        {
            builder.Append(' ', shift).Append(lineText);
        }
        else if (isBlank)
        {
            var removed = System.Math.Min(-shift, line.End - line.Start);

            builder.Append(lineText, removed, lineText.Length - removed);
        }
        else if (indentationEnd - line.Start < -shift)
        {
            return false;
        }
        else
        {
            builder.Append(lineText, -shift, lineText.Length + shift);
        }

        return true;
    }

    /// <summary>
    /// Determines whether the whitespace in front of the first character of a moving line of a span holds a tab, as
    /// <see cref="HoldsTabInFrontOfMovingLine"/> and <see cref="HoldsTabInFrontOfWrappedMovingLine"/> state
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="span">Span; its first line is looked at when the span starts at the start of that line</param>
    /// <param name="classifiesStringsAndComments">Whether the moving lines are those <see cref="MovesWithWrappedCode"/> moves rather than those <see cref="KeepsItsColumn"/> does not keep</param>
    /// <returns><see langword="true"/> if a moving line has a tab in front of its first character</returns>
    private static bool HoldsTabInFrontOfLine(SyntaxNode root, SourceText text, TextSpan span, bool classifiesStringsAndComments)
    {
        for (var lineNumber = text.Lines.GetLineFromPosition(span.Start).LineNumber;
             lineNumber < text.Lines.Count && text.Lines[lineNumber].Start < span.End;
             lineNumber++)
        {
            var line = text.Lines[lineNumber];
            var textEnd = System.Math.Min(line.End, span.End);
            var indentationEnd = GetIndentationEnd(text, line.Start, textEnd);

            if (line.Start >= span.Start
                && indentationEnd < textEnd
                && text.ToString(TextSpan.FromBounds(line.Start, indentationEnd)).IndexOf('\t') >= 0
                && (classifiesStringsAndComments
                        ? MovesWithWrappedCode(root, text, line, span.End) == true
                        : KeepsItsColumn(root, text, line, span.End) == false))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a line starts inside a string or a comment that spans lines, or in disabled text, none of which
    /// can move without changing its content
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="spanningContent">Spans of the strings and comments that span lines (<see cref="SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines"/>)</param>
    /// <param name="position">Start of the line</param>
    /// <returns><see langword="true"/> if the line starts inside such content</returns>
    private static bool StartsInsideContent(SyntaxNode root, List<TextSpan> spanningContent, int position)
    {
        if (spanningContent.Any(contentSpan => contentSpan.Start < position && position < contentSpan.End))
        {
            return true;
        }

        var trivia = SyntaxTriviaUtilities.FindTrivia(root, position);

        return trivia.IsKind(SyntaxKind.DisabledTextTrivia)
               && trivia.Span.Contains(position);
    }

    /// <summary>
    /// Gets the end of the spaces and tabs at a position
    /// </summary>
    /// <param name="text">Text of the document</param>
    /// <param name="position">Position</param>
    /// <param name="end">End of the search</param>
    /// <returns>The first position that is neither a space nor a tab, or <paramref name="end"/></returns>
    private static int GetIndentationEnd(SourceText text, int position, int end)
    {
        while (position < end
               && (text[position] == ' ' || text[position] == '\t'))
        {
            position++;
        }

        return position;
    }

    /// <summary>
    /// Determines whether the <c>///</c> comments above a token line up, so that the lines above it can stay with it
    /// (FMT-PIPE-037, <i>A <c>///</c> comment whose markers do not line up</i>): of every two lines in its leading trivia that
    /// follow each other and each hold a <c>///</c> marker, both markers are the first text on their lines and start in the
    /// same column. The markers are read from the text, so a <c>///</c> comment that spans lines, which is one trivia where
    /// documentation comments are parsed and one comment for each line where they are not, gives the same result either way
    /// </summary>
    /// <param name="token">The token, in its syntax tree</param>
    /// <param name="text">Text of the token's syntax tree</param>
    /// <returns><see langword="true"/> if the markers line up</returns>
    private static bool MarkersLineUp(SyntaxToken token, SourceText text)
    {
        var previousLineNumber = -2;
        var previousColumn = 0;
        var previousStartsLine = false;

        foreach (var marker in GetMarkers(token.LeadingTrivia))
        {
            var line = text.Lines.GetLineFromPosition(marker);

            if (line.LineNumber == previousLineNumber)
            {
                continue;
            }

            var column = marker - line.Start;
            var startsLine = string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(line.Start, marker)));

            if (line.LineNumber == previousLineNumber + 1
                && (startsLine == false
                    || previousStartsLine == false
                    || column != previousColumn))
            {
                return false;
            }

            previousLineNumber = line.LineNumber;
            previousColumn = column;
            previousStartsLine = startsLine;
        }

        return true;
    }

    /// <summary>
    /// Gets the positions of the <c>///</c> markers in a trivia list, in order: the start of each single-line comment that is
    /// written as a <c>///</c> comment, and the <c>///</c> of each exterior of a single-line documentation comment
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <returns>The position of each marker</returns>
    private static IEnumerable<int> GetMarkers(SyntaxTriviaList triviaList)
    {
        foreach (var trivia in triviaList)
        {
            if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
            {
                if (DocumentationCommentUtilities.IsDocumentationLine(trivia.ToString()))
                {
                    yield return trivia.SpanStart;
                }
            }
            else if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
            {
                foreach (var marker in GetExteriorMarkers(trivia))
                {
                    yield return marker;
                }
            }
        }
    }

    /// <summary>
    /// Gets the positions of the <c>///</c> of each exterior of a single-line documentation comment, in order
    /// </summary>
    /// <param name="trivia">The single-line documentation comment</param>
    /// <returns>The position of each marker</returns>
    private static IEnumerable<int> GetExteriorMarkers(SyntaxTrivia trivia)
    {
        if (trivia.GetStructure() is not { } structure)
        {
            yield break;
        }

        foreach (var exterior in structure.DescendantTrivia()
                                          .Where(static descendant => descendant.IsKind(SyntaxKind.DocumentationCommentExteriorTrivia)))
        {
            var index = exterior.ToString().IndexOf(DocumentationCommentUtilities.DocumentationExterior, StringComparison.Ordinal);

            if (index >= 0)
            {
                yield return exterior.SpanStart + index;
            }
        }
    }

    #endregion // Methods
}