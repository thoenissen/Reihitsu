using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// Conditions under which the parser reads the code around parentheses differently once they are gone, stated by the
/// content's own tokens: a collection-expression element that would become a spread or a <see langword="with"/> element,
/// and a query that would take in a following <see langword="into"/>. The analyzer asks the parser itself where it can
/// re-parse the code, and reads these conditions where the code is nested too deeply to re-parse.
/// </summary>
internal static class RH3002ReadingChangeUtilities
{
    #region Methods

    /// <summary>
    /// Determine whether the <c>(</c> of the parentheses is the first token of a collection-expression element and their
    /// content, through the pairs inside it, starts with <c>..</c> or with the identifier <see langword="with"/> followed by
    /// <c>(</c>, so that the element would be read as a spread or a <see langword="with"/> element once the pair is gone
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses keep the element from becoming a spread or a <see langword="with"/> element</returns>
    internal static bool StartsElementAsSpreadOrWithElement(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        if (parenthesizedExpression.OpenParenToken.GetPreviousToken() is not { RawKind: (int)SyntaxKind.OpenBracketToken or (int)SyntaxKind.CommaToken, Parent: CollectionExpressionSyntax })
        {
            return false;
        }

        var firstToken = RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetUnparenthesizedExpression(parenthesizedExpression.Expression).GetFirstToken();

        return firstToken.IsKind(SyntaxKind.DotDotToken)
               || (firstToken.IsKind(SyntaxKind.IdentifierToken)
                   && firstToken.ValueText == "with"
                   && firstToken.GetNextToken().IsKind(SyntaxKind.OpenParenToken));
    }

    /// <summary>
    /// Determine whether the <c>)</c> of the parentheses is directly followed by the <see langword="into"/> of a query
    /// continuation or a <see langword="join"/> clause and a query expression ends at the last token of their content,
    /// through the pairs inside it: the content is a query expression, or ends in one along the right operand of a binary
    /// operator, the false branch of a conditional expression, the right side of an assignment, or the expression body of
    /// a lambda, so that the query would take in the <see langword="into"/> once the pair is gone
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses keep a query from taking in the <see langword="into"/></returns>
    internal static bool KeepsQueryFromTakingInInto(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        if (parenthesizedExpression.CloseParenToken.GetNextToken() is not { RawKind: (int)SyntaxKind.IntoKeyword, Parent: QueryContinuationSyntax or JoinIntoClauseSyntax })
        {
            return false;
        }

        var expressionSyntax = RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetUnparenthesizedExpression(parenthesizedExpression.Expression);

        while (true)
        {
            switch (expressionSyntax)
            {
                case QueryExpressionSyntax:
                    return true;

                case BinaryExpressionSyntax binaryExpression:
                    expressionSyntax = binaryExpression.Right;
                    break;

                case ConditionalExpressionSyntax conditionalExpression:
                    expressionSyntax = conditionalExpression.WhenFalse;
                    break;

                case AssignmentExpressionSyntax assignmentExpression:
                    expressionSyntax = assignmentExpression.Right;
                    break;

                case LambdaExpressionSyntax { ExpressionBody: { } expressionBody }:
                    expressionSyntax = expressionBody;
                    break;

                default:
                    return false;
            }
        }
    }

    #endregion // Methods
}