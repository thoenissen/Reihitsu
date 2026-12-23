using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// Conditions under which the parser reads the code around parentheses differently once they are gone, stated by the
/// content's own tokens: a collection-expression element that would become a spread or a <see langword="with"/> element,
/// and a query that would take in a following <see langword="into"/>. Both are cheap token checks, so they decide a pair
/// the same way however deeply the code around it is nested.
/// </summary>
internal static class RH3002ReadingChangeUtilities
{
    #region Methods

    /// <summary>
    /// Determine whether the <c>(</c> of the parentheses is the first token of a collection-expression element and the first
    /// token of their content, read past the <c>(</c> of every parenthesized expression the content starts with, is
    /// <c>..</c> or the identifier <see langword="with"/>, written exactly so, followed by <c>(</c>, so that the element
    /// would be read as a spread or a <see langword="with"/> element once the pairs are gone
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses keep the element from becoming a spread or a <see langword="with"/> element</returns>
    internal static bool StartsElementAsSpreadOrWithElement(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        if (SyntaxTokenNavigationUtilities.GetPreviousToken(parenthesizedExpression.OpenParenToken) is not
                                                                                                    {
                                                                                                        RawKind: (int)SyntaxKind.OpenBracketToken
                                                                                                                 or (int)SyntaxKind.CommaToken,
                                                                                                        Parent: CollectionExpressionSyntax
                                                                                                    })
        {
            return false;
        }

        var firstToken = parenthesizedExpression.Expression.GetFirstToken();

        while (firstToken is { RawKind: (int)SyntaxKind.OpenParenToken, Parent: ParenthesizedExpressionSyntax })
        {
            firstToken = SyntaxTokenNavigationUtilities.GetNextToken(firstToken);
        }

        // The parser reads the with element only where the identifier is written exactly so; a name written with @ or
        // with a Unicode escape is an invocation of a method named with, so the written text decides
        return firstToken.IsKind(SyntaxKind.DotDotToken)
               || (firstToken.IsKind(SyntaxKind.IdentifierToken)
                   && firstToken.Text == "with"
                   && SyntaxTokenNavigationUtilities.GetNextToken(firstToken).IsKind(SyntaxKind.OpenParenToken));
    }

    /// <summary>
    /// Determine whether the <c>)</c> of the parentheses is directly followed by the <see langword="into"/> of a query
    /// continuation or a <see langword="join"/> clause and the last token of their content, read past the <c>)</c> of every
    /// parenthesized expression the content ends with, is the last token of a query expression, whatever construct holds
    /// that query, so that the query would take in the <see langword="into"/> once the pairs are gone. A query that ends
    /// with such a <c>)</c> counts as well. From each token read, the walk goes up only while the nodes end with it, so it
    /// stays inside the content.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses keep a query from taking in the <see langword="into"/></returns>
    internal static bool KeepsQueryFromTakingInInto(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        if (SyntaxTokenNavigationUtilities.GetNextToken(parenthesizedExpression.CloseParenToken) is not
                                                                                                 {
                                                                                                     RawKind: (int)SyntaxKind.IntoKeyword,
                                                                                                     Parent: QueryContinuationSyntax
                                                                                                             or JoinIntoClauseSyntax
                                                                                                 })
        {
            return false;
        }

        var lastToken = parenthesizedExpression.Expression.GetLastToken();

        while (true)
        {
            // Every node that ends with the token lies inside the content, because the pair's own ) follows it
            for (var node = lastToken.Parent; node != null && node.Span.End == lastToken.Span.End; node = node.Parent)
            {
                if (node is QueryExpressionSyntax)
                {
                    return true;
                }
            }

            if (lastToken is not { RawKind: (int)SyntaxKind.CloseParenToken, Parent: ParenthesizedExpressionSyntax })
            {
                return false;
            }

            lastToken = SyntaxTokenNavigationUtilities.GetPreviousToken(lastToken);
        }
    }

    #endregion // Methods
}