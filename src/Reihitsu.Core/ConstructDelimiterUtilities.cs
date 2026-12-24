using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one table of the constructs that lay out the lines between their delimiters, and the questions the analyzers, the
/// code fixes, and the formatter answer from it
/// </summary>
public static class ConstructDelimiterUtilities
{
    #region Methods

    /// <summary>
    /// Gets the braces of a brace scope that <see cref="SyntaxIndentationUtilities.ComputeBaseIndentLevel"/> counts when
    /// they enclose a position: a block, a type, a block-scoped namespace, an enum, a switch statement, an accessor list, an
    /// initializer of any kind, or an anonymous object. It is the one list of the brace scopes that this count uses; the
    /// layout model's own question, which scopes indent their children
    /// (<see cref="SyntaxIndentationUtilities.IsIndentingScope"/>), is answered separately. The braces enclose a position that
    /// starts at or after the end of the opening brace and before the start of the closing brace. A brace the parser could
    /// not find has no width, so a position that starts exactly where the parser placed a missing opening brace is enclosed
    /// by it, the same as a position right after a present one. The braces are returned with a missing brace among them;
    /// <see cref="SyntaxIndentationUtilities.ComputeBaseIndentLevel"/> counts the scope only when both are present. A type
    /// declared with a semicolon has no braces and encloses nothing, and the braces of a declaration do not enclose its own
    /// attribute lists, which stand in front of them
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

    #endregion // Methods
}