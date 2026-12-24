using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Shared helpers for generic syntax-node inspection
/// </summary>
public static class SyntaxNodeUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a node contains a preprocessor directive or a comment that is not a documentation
    /// comment. The name states the omission because it is a trap: <see cref="ContainsCommentOrDirective"/> is
    /// the ordinary predicate and the one any guard protecting a reshape that could discard trivia must use,
    /// since the formatter's own join guard <see cref="SyntaxTriviaUtilities.ContainsUnjoinableTrivia"/> counts
    /// documentation comments as comments. Use this one only where the guarded rewrite delegates to the formatter
    /// and has been verified to reshape across a documentation comment without losing it, so that blocking on one
    /// would withhold a fix that works. A rewrite that rebuilds source text from node spans or reparses an operand
    /// is never such a case: the comment lives in the trivia those spans exclude, so it is dropped
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if a non-documentation comment or a directive is present; otherwise <see langword="false"/></returns>
    public static bool ContainsNonDocumentationCommentOrDirective(SyntaxNode node)
    {
        foreach (var trivia in node.DescendantTrivia(descendIntoTrivia: true))
        {
            if (trivia.IsDirective
                || trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the given trivia is a comment or a preprocessor directive
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a comment or a directive; otherwise <see langword="false"/></returns>
    public static bool IsCommentOrDirective(SyntaxTrivia trivia)
    {
        return SyntaxTriviaUtilities.IsCommentTrivia(trivia) || trivia.IsDirective;
    }

    /// <summary>
    /// Determines whether the trivia between two tokens contains a comment
    /// </summary>
    /// <param name="firstToken">First token</param>
    /// <param name="secondToken">Second token (expected to follow <paramref name="firstToken"/>)</param>
    /// <returns><see langword="true"/> if a comment is present in the gap; otherwise <see langword="false"/></returns>
    public static bool GapContainsComment(SyntaxToken firstToken, SyntaxToken secondToken)
    {
        return firstToken.TrailingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia)
               || secondToken.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia);
    }

    /// <summary>
    /// Determines whether a node contains a comment or a preprocessor directive. This is the node-scoped form
    /// of <see cref="IsCommentOrDirective"/>, next to the span-scoped <see cref="SpanContainsCommentOrDirective"/>.
    /// The comment set includes documentation comments, which is what every guard protecting a reshape needs: the
    /// formatter's own join guard <see cref="SyntaxTriviaUtilities.ContainsUnjoinableTrivia"/> counts them too, so a
    /// guard that omitted them would let a reshape delete a documentation comment or register a fix the formatter
    /// then refuses. The two sets are not identical — the formatter's guard additionally blocks on disabled text
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if a comment or directive is present; otherwise <see langword="false"/></returns>
    public static bool ContainsCommentOrDirective(SyntaxNode node)
    {
        return node.DescendantTrivia(descendIntoTrivia: true)
                   .Any(IsCommentOrDirective);
    }

    /// <summary>
    /// Determines whether any comment or preprocessor directive trivia intersects the given span
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="span">Span</param>
    /// <returns><see langword="true"/> if a comment or directive is present in the span; otherwise <see langword="false"/></returns>
    public static bool SpanContainsCommentOrDirective(SyntaxNode root, TextSpan span)
    {
        return root.DescendantTrivia(span, descendIntoTrivia: true)
                   .Any(IsCommentOrDirective);
    }

    /// <summary>
    /// Determines whether a node's own span contains a comment or a preprocessor directive, ignoring the
    /// leading and trailing trivia attached to it. <see cref="ContainsCommentOrDirective"/> walks the node's
    /// full trivia, so for a node that begins a member declaration — an attribute list, most commonly — it also
    /// counts that member's documentation comment, which sits in the leading trivia of the node's first token.
    /// A guard for a reshape that only rearranges the node's interior must use this predicate, or a documented
    /// member loses a fix that an undocumented one still gets
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node's own span contains a comment or directive; otherwise <see langword="false"/></returns>
    public static bool InteriorContainsCommentOrDirective(SyntaxNode node)
    {
        return SpanContainsCommentOrDirective(node, node.Span);
    }

    /// <summary>
    /// Determines whether a node holds a syntax error between its first and its last token, both included: a token the
    /// parser inserted as missing, a token it skipped there, or any other error the parser reports on a token, a node, or
    /// trivia inside that span. The trivia in front of the first token and behind the last token is outside the node's own
    /// span, so an error there, such as a merge-conflict marker above a declaration, does not count; the check removes that
    /// trivia before it asks the node for its diagnostics, and the parser's diagnostics stay on the tokens and nodes they
    /// belong to. Only a diagnostic of severity error counts, so a parser warning, such as a malformed documentation comment,
    /// does not. A fix that edits text inside the node uses this predicate to withhold itself where the parser's error
    /// recovery could turn the edit into a change of code
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node's own span holds a syntax error; otherwise <see langword="false"/></returns>
    public static bool InteriorContainsSyntaxError(SyntaxNode node)
    {
        return node.ContainsDiagnostics
               && node.WithoutLeadingTrivia()
                      .WithoutTrailingTrivia()
                      .GetDiagnostics()
                      .Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Determines whether a node's own span or its leading trivia contains a comment or a preprocessor directive,
    /// ignoring only the trailing trivia. This is the predicate for a rewrite that reproduces everything after the
    /// node verbatim but can still rewrite what precedes it — delegating the layout of a parenthesized list to
    /// <c>ReihitsuFormatter.FormatNodeInDocumentAsync</c> is the case that needs it, because that entry point
    /// restores the last token's trailing trivia unconditionally but the first token's leading trivia only when
    /// that token does not start a line. <see cref="InteriorContainsCommentOrDirective"/> is the symmetric form,
    /// for a rewrite that transplants the trivia on both sides
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node's span or leading trivia contains a comment or directive; otherwise <see langword="false"/></returns>
    public static bool LeadingAndInteriorContainsCommentOrDirective(SyntaxNode node)
    {
        return SpanContainsCommentOrDirective(node, TextSpan.FromBounds(node.FullSpan.Start, node.Span.End));
    }

    /// <summary>
    /// Determines whether the region covered by a group of sibling nodes — including the gaps between them —
    /// contains a comment or a preprocessor directive. A rewrite that folds the siblings into one must refuse
    /// when trivia sits between them, because the fold would consume it, while the leading documentation
    /// comment of the member the first sibling begins lies before the group and must not block the rewrite.
    /// The region runs to the last sibling's full span, because a fold discards the trailing siblings whole,
    /// including the trivia that trails them.
    /// <see cref="InteriorContainsCommentOrDirective"/> is the single-node form, for a rewrite that only
    /// rearranges one node
    /// </summary>
    /// <typeparam name="TNode">The node type</typeparam>
    /// <param name="nodes">The sibling nodes, in source order</param>
    /// <returns>
    /// <see langword="true"/> if the group's region contains a comment or directive, or when the nodes have no
    /// common parent and the region therefore cannot be inspected; otherwise <see langword="false"/>
    /// </returns>
    public static bool GroupInteriorContainsCommentOrDirective<TNode>(IReadOnlyList<TNode> nodes)
        where TNode : SyntaxNode
    {
        if (nodes.Count == 0)
        {
            return false;
        }

        var root = nodes[0].Parent;

        if (root == null)
        {
            return true;
        }

        var lastNode = nodes[nodes.Count - 1];

        if (SpanContainsCommentOrDirective(root, TextSpan.FromBounds(nodes[0].Span.Start, lastNode.FullSpan.End)))
        {
            return true;
        }

        // A directive touching either end of the group is excluded from the span above — the leading one so a
        // member's documentation comment does not block the fold, the trailing one because it belongs to the
        // following token. Both must still refuse it: the fold rewrites the trivia around the group and would
        // move the directive off its own line, which does not compile (CS1040/CS1027)
        return nodes[0].GetLeadingTrivia().Any(static trivia => trivia.IsDirective)
               || SyntaxTokenNavigationUtilities.GetNextToken(lastNode.GetLastToken()).LeadingTrivia.Any(static trivia => trivia.IsDirective);
    }

    /// <summary>
    /// Determines whether a bracketed argument list holds an index: the list of an element access (<c>d[1, 2]</c>,
    /// <c>d![1, 2]</c>), of an element binding in a conditional access (<c>c?[1, 2]</c>), or of an implicit element access
    /// in an object initializer (<c>[1, 2] = 3</c>). The size list of a fixed-size buffer is no index. This is the one
    /// statement of the rule (FMT-BREAK-014) that the formatter's join and the RH5307 analyzer and code fix share
    /// </summary>
    /// <param name="bracketedArgumentList">Bracketed argument list</param>
    /// <returns><see langword="true"/> if the list holds an index; otherwise <see langword="false"/></returns>
    public static bool IsIndexArgumentList(BracketedArgumentListSyntax bracketedArgumentList)
    {
        return bracketedArgumentList.Parent is ElementAccessExpressionSyntax or ElementBindingExpressionSyntax or ImplicitElementAccessSyntax;
    }

    /// <summary>
    /// Returns the opening delimiter of a parameter list: the opening parenthesis, or the opening bracket of an indexer's
    /// parameter list
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns>The opening delimiter</returns>
    public static SyntaxToken GetOpeningToken(BaseParameterListSyntax parameterList)
    {
        return parameterList is BracketedParameterListSyntax bracketedParameterList
                   ? bracketedParameterList.OpenBracketToken
                   : ((ParameterListSyntax)parameterList).OpenParenToken;
    }

    /// <summary>
    /// Returns the closing delimiter of a parameter list: the closing parenthesis, or the closing bracket of an indexer's
    /// parameter list
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns>The closing delimiter</returns>
    public static SyntaxToken GetClosingToken(BaseParameterListSyntax parameterList)
    {
        return parameterList is BracketedParameterListSyntax bracketedParameterList
                   ? bracketedParameterList.CloseBracketToken
                   : ((ParameterListSyntax)parameterList).CloseParenToken;
    }

    /// <summary>
    /// Determines whether a node is single line
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is single line; otherwise <see langword="false"/></returns>
    public static bool IsSingleLine(SyntaxNode node)
    {
        if (node?.SyntaxTree == null)
        {
            return false;
        }

        return IsSingleLineSpan(node.SyntaxTree, node.Span);
    }

    /// <summary>
    /// Determines whether a span occupies a single source line
    /// </summary>
    /// <param name="syntaxTree">The syntax tree the span belongs to</param>
    /// <param name="span">The span to inspect</param>
    /// <returns><see langword="true"/> if the span is on a single line; otherwise <see langword="false"/></returns>
    public static bool IsSingleLineSpan(SyntaxTree syntaxTree, TextSpan span)
    {
        return CoversSingleLine(syntaxTree.GetLineSpan(span));
    }

    /// <summary>
    /// Determines whether a property, indexer, or event declaration is single line once its own attribute
    /// lists and what follows its accessor list are excluded from the measured span. <see cref="IsSingleLine(SyntaxNode)"/>
    /// measures <see cref="SyntaxNode.Span"/>, which starts at the first attribute list, so a declaration whose
    /// property-level attribute occupies a line of its own is otherwise misclassified as multi-line even when
    /// the declaration proper occupies exactly one line. The span ends at the accessor list's closing brace, so a property's
    /// initializer and its semicolon do not count however many lines they span (FMT-BREAK-024, SHARED-ATTR-006); a
    /// declaration without an accessor list is measured through its end. This is the one statement of that test for the
    /// analyzers, the code fixes, and the formatter
    /// </summary>
    /// <param name="basePropertyDeclaration">The property, indexer, or event declaration to inspect</param>
    /// <returns>
    /// <see langword="true"/> if the declaration is single line once its own attribute lists and what follows its accessor
    /// list are excluded; otherwise <see langword="false"/>
    /// </returns>
    public static bool IsSingleLineExcludingAttributeLists(BasePropertyDeclarationSyntax basePropertyDeclaration)
    {
        if (basePropertyDeclaration?.SyntaxTree == null)
        {
            return false;
        }

        var attributeLists = basePropertyDeclaration.AttributeLists;
        var startToken = attributeLists.Count == 0
                             ? basePropertyDeclaration.GetFirstToken()
                             : SyntaxTokenNavigationUtilities.GetNextToken(attributeLists[attributeLists.Count - 1].GetLastToken());

        if (startToken.IsKind(SyntaxKind.None))
        {
            return false;
        }

        var end = basePropertyDeclaration.AccessorList?.Span.End ?? basePropertyDeclaration.Span.End;

        return IsSingleLineSpan(basePropertyDeclaration.SyntaxTree, TextSpan.FromBounds(startToken.SpanStart, end));
    }

    /// <summary>
    /// Determines whether an accessor has neither a block body nor an expression body
    /// </summary>
    /// <param name="accessor">The accessor to inspect</param>
    /// <returns><see langword="true"/> if the accessor has no body; otherwise, <see langword="false"/></returns>
    public static bool IsAccessorWithoutBody(AccessorDeclarationSyntax accessor)
    {
        return accessor.Body == null && accessor.ExpressionBody == null;
    }

    /// <summary>
    /// Determines whether an accessor list is an auto-property accessor list: none of its accessors has a block body or an
    /// expression body. This is the one statement of that test for the analyzers, the code fixes, and the formatter; a
    /// caller that applies it only to the accessor lists of certain declarations checks the owner itself
    /// </summary>
    /// <param name="accessorList">The accessor list to inspect</param>
    /// <returns><see langword="true"/> if every accessor of the list has no body; otherwise, <see langword="false"/></returns>
    public static bool IsAutoPropertyAccessorList(AccessorListSyntax accessorList)
    {
        return accessorList.Accessors.All(IsAccessorWithoutBody);
    }

    /// <summary>
    /// Determines whether an accessor list is an auto-property accessor list (<see cref="IsAutoPropertyAccessorList"/>) that
    /// holds no comment or directive inside it (<see cref="InteriorContainsCommentOrDirective"/>). Trivia outside the list,
    /// such as a comment behind its closing brace or in front of its opening brace, does not count. This is the one
    /// statement of that test for the analyzers, the code fixes, and the formatter; it does not decide on its own whether the
    /// formatter keeps the list on one line
    /// </summary>
    /// <param name="accessorList">The accessor list to inspect</param>
    /// <returns><see langword="true"/> if every accessor of the list has no body and the list holds no comment or directive; otherwise, <see langword="false"/></returns>
    public static bool IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(AccessorListSyntax accessorList)
    {
        return IsAutoPropertyAccessorList(accessorList)
               && InteriorContainsCommentOrDirective(accessorList) == false;
    }

    /// <summary>
    /// Determines whether any accessor of an accessor list carries an attribute list of its own. An attribute list of the
    /// declaration does not count. This is the one statement of that test for the analyzers, the code fixes, and the formatter
    /// </summary>
    /// <param name="accessorList">The accessor list to inspect</param>
    /// <returns><see langword="true"/> if at least one accessor carries an attribute list; otherwise, <see langword="false"/></returns>
    public static bool HasAttributedAccessor(AccessorListSyntax accessorList)
    {
        return accessorList.Accessors.Any(static accessor => accessor.AttributeLists.Count > 0);
    }

    /// <summary>
    /// Determines whether an accessor list is one the formatter joins onto its declaration's line, whatever the lines of the
    /// declaration: no accessor has a body or an attribute list, and the list holds no comment or directive inside it
    /// (<see cref="IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective"/>, <see cref="HasAttributedAccessor"/>). This is
    /// the one statement of that test for the analyzers, the code fixes, and the formatter
    /// </summary>
    /// <param name="accessorList">The accessor list to inspect</param>
    /// <returns><see langword="true"/> if the formatter joins the list; otherwise, <see langword="false"/></returns>
    public static bool IsJoinedAccessorList(AccessorListSyntax accessorList)
    {
        return IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(accessorList)
               && HasAttributedAccessor(accessorList) == false;
    }

    /// <summary>
    /// Gets the first token of a property or indexer declaration's signature, skipping the declaration's attribute
    /// lists: its first modifier, or the first token of its type when it has none
    /// </summary>
    /// <param name="declaration">The declaration to inspect</param>
    /// <returns>The first signature token</returns>
    public static SyntaxToken GetSignatureStartToken(BasePropertyDeclarationSyntax declaration)
    {
        return declaration.Modifiers.Count > 0
                   ? declaration.Modifiers[0]
                   : declaration.Type.GetFirstToken();
    }

    /// <summary>
    /// Determines whether the head of a property or indexer declaration is wrapped (SHARED-JOIN-003): two of its tokens, from
    /// <see cref="GetSignatureStartToken"/> through the property's name or the <c>[</c> of the indexer's parameter list, stand on
    /// different lines. No token of a head spans lines, so the lines of its first and its last token decide it; what stands in
    /// the gaps does not matter
    /// </summary>
    /// <param name="declaration">The declaration</param>
    /// <param name="lastHeadToken">The last token of the head</param>
    /// <returns><see langword="true"/> if the head is wrapped; otherwise, <see langword="false"/></returns>
    public static bool IsHeadWrapped(BasePropertyDeclarationSyntax declaration, SyntaxToken lastHeadToken)
    {
        return IsSingleLineSpan(declaration.SyntaxTree,
                                TextSpan.FromBounds(GetSignatureStartToken(declaration).SpanStart, lastHeadToken.Span.End)) == false;
    }

    /// <summary>
    /// Determines whether the signature of a property or indexer declaration can be joined onto the line of its
    /// accessor list's opening brace: the gap in front of the opening brace holds no trivia a join cannot cross
    /// (<see cref="SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia"/>). The lines of the signature do not count, because
    /// the formatter joins every line break of a head (SHARED-JOIN-003). Trivia inside the accessor list is not
    /// part of this test; <see cref="IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective"/> covers it
    /// </summary>
    /// <param name="declaration">The declaration to inspect</param>
    /// <returns><see langword="true"/> if the signature can be joined onto the opening brace; otherwise, <see langword="false"/></returns>
    public static bool CanJoinSignatureOntoAccessorList(BasePropertyDeclarationSyntax declaration)
    {
        var accessorList = declaration.AccessorList;

        if (accessorList == null)
        {
            return false;
        }

        return SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(accessorList.OpenBraceToken),
                                                                     accessorList.OpenBraceToken) == false;
    }

    /// <summary>
    /// Determines whether every node in the sequence occupies a single source line
    /// </summary>
    /// <typeparam name="TNode">The node type</typeparam>
    /// <param name="nodes">The nodes to inspect</param>
    /// <returns><see langword="true"/> if every node is on a single line; otherwise <see langword="false"/></returns>
    public static bool AreAllSingleLine<TNode>(IEnumerable<TNode> nodes)
        where TNode : SyntaxNode
    {
        return nodes.All(static node => CoversSingleLine(node.GetLocation().GetLineSpan()));
    }

    /// <summary>
    /// Determines whether the elements of a list are partly wrapped: the list is multi-line and two of its elements start
    /// on the same line. The elements alone decide whether the list is multi-line: two of them start on different lines,
    /// or one of them spans lines. A line break behind the opening or in front of the closing delimiter of the list does
    /// not count. This is the one reading of a partly wrapped list for the rules that report one (RH5102-001,
    /// RH5109-001)
    /// </summary>
    /// <typeparam name="TNode">The element type</typeparam>
    /// <param name="elements">The elements of the list</param>
    /// <returns><see langword="true"/> if the list is multi-line and two elements start on the same line; otherwise <see langword="false"/></returns>
    public static bool IsPartlyWrapped<TNode>(IEnumerable<TNode> elements)
        where TNode : SyntaxNode
    {
        var startLines = new HashSet<int>();
        var spansLines = false;
        var sharesLine = false;

        foreach (var element in elements)
        {
            var lineSpan = element.GetLocation().GetLineSpan();

            spansLines |= CoversSingleLine(lineSpan) == false;
            sharesLine |= startLines.Add(lineSpan.StartLinePosition.Line) == false;
        }

        return (spansLines || startLines.Count > 1)
               && sharesLine;
    }

    /// <summary>
    /// Gets the spans of the strings and comments in a span that start on one line and end on a later one: string literals
    /// of any kind, a UTF-8, verbatim, or raw one included, interpolated strings of any kind, and delimited comments. A
    /// string is decided as a whole node, so a line of an interpolated string that starts at the brace of a hole or at the
    /// closing quote lies inside it. This is the one decision of which strings and comments withhold a fix that moves or
    /// rewrites lines because their lines cannot move without changing their content (SHARED-ORDER-010), or because a
    /// later line of theirs or their place in a parameter list withholds it (RH3004-008). The RH7004 fix and the block
    /// body of the RH3004 fix classify the lines of such strings and comments instead
    /// (<see cref="SyntaxIndentationUtilities.MovesWithWrappedCode"/>)
    /// </summary>
    /// <param name="node">Node that holds the span</param>
    /// <param name="span">Span; a string or comment that overlaps it counts</param>
    /// <returns>The spans of the strings and comments that span lines</returns>
    public static IEnumerable<TextSpan> GetStringsAndCommentsSpanningLines(SyntaxNode node, TextSpan span)
    {
        var syntaxTree = node.SyntaxTree;

        return node.DescendantNodes(span)
                   .Where(static descendant => descendant is InterpolatedStringExpressionSyntax
                                               || descendant.IsKind(SyntaxKind.StringLiteralExpression)
                                               || descendant.IsKind(SyntaxKind.Utf8StringLiteralExpression))
                   .Select(static descendant => descendant.Span)
                   .Concat(node.DescendantTrivia(span)
                               .Where(static trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                                       || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                               .Select(static trivia => trivia.Span))
                   .Where(carrierSpan => carrierSpan.OverlapsWith(span)
                                         && IsSingleLineSpan(syntaxTree, carrierSpan) == false);
    }

    /// <summary>
    /// Gets the conditional expression that is nested in a conditional as one of its branches (FMT-BREAK-018): the branch
    /// itself, once the parenthesized expressions that wrap it are taken away, when that is a conditional expression. A
    /// conditional anywhere else inside the branch — in an operand, an argument, or a lambda body — is not nested.
    /// <see cref="GetOuterConditional"/> answers the same question from the nested conditional
    /// </summary>
    /// <param name="branch">The true or the false branch of a conditional expression</param>
    /// <returns>The nested conditional, or <see langword="null"/> when the branch holds none</returns>
    public static ConditionalExpressionSyntax GetNestedConditional(ExpressionSyntax branch)
    {
        while (branch is ParenthesizedExpressionSyntax parenthesized)
        {
            branch = parenthesized.Expression;
        }

        return branch as ConditionalExpressionSyntax;
    }

    /// <summary>
    /// Gets the conditional expression a conditional is directly nested in, the inverse of <see cref="GetNestedConditional"/>.
    /// A conditional in the condition of another one is not nested in it
    /// </summary>
    /// <param name="conditional">The conditional expression</param>
    /// <returns>The conditional that has it as a branch, or <see langword="null"/> when it is an outermost conditional</returns>
    public static ConditionalExpressionSyntax GetOuterConditional(ConditionalExpressionSyntax conditional)
    {
        ExpressionSyntax expression = conditional;

        while (expression.Parent is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized;
        }

        return expression.Parent is ConditionalExpressionSyntax outer
               && expression != outer.Condition
                   ? outer
                   : null;
    }

    /// <summary>
    /// Determines whether a line span starts and ends on the same source line
    /// </summary>
    /// <param name="lineSpan">Line span</param>
    /// <returns><see langword="true"/> if the line span covers a single line; otherwise <see langword="false"/></returns>
    private static bool CoversSingleLine(FileLinePositionSpan lineSpan)
    {
        return lineSpan.StartLinePosition.Line == lineSpan.EndLinePosition.Line;
    }

    #endregion // Methods
}