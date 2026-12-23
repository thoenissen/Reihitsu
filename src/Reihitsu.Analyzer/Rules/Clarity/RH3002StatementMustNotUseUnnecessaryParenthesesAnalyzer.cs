using System.Collections.Generic;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// RH3002: Statement must not use unnecessary parentheses
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH3002";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Clarity)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Get the expression with every pair of parentheses directly around it removed
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <returns>The unparenthesized expression</returns>
    internal static ExpressionSyntax GetUnparenthesizedExpression(ExpressionSyntax expressionSyntax)
    {
        while (expressionSyntax is ParenthesizedExpressionSyntax parenthesizedExpression)
        {
            expressionSyntax = parenthesizedExpression.Expression;
        }

        return expressionSyntax;
    }

    /// <summary>
    /// Determine whether the parentheses can be removed by the code fix: a comment or a directive inside them would be
    /// lost, so such a pair is reported but not fixed
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the code fix removes the parentheses</returns>
    internal static bool IsFixable(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        return SyntaxNodeUtilities.InteriorContainsCommentOrDirective(parenthesizedExpression) == false;
    }

    /// <summary>
    /// Create the expression replacing the parentheses. The outer trivia of the parentheses moves onto the expression,
    /// and a single space is added on a side whose gap carries no trivia when the neighboring tokens would otherwise not
    /// read back as themselves, as in <c>throw(value)</c> or <c>await (task)is string</c> (read as one token), or <c>.. (..5)</c>
    /// (two touching dot tokens that the parser rejects). The code fix writes this
    /// replacement, and the analyzer re-parses it before reporting the parentheses.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression of the original tree, which decides the neighboring tokens</param>
    /// <param name="expression">Inner expression, which may already be rewritten</param>
    /// <returns>The replacement expression</returns>
    internal static ExpressionSyntax CreateReplacement(ParenthesizedExpressionSyntax parenthesizedExpression, ExpressionSyntax expression)
    {
        var replacement = expression.WithTriviaFrom(parenthesizedExpression);
        var openParenToken = parenthesizedExpression.OpenParenToken;
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(openParenToken);

        if (openParenToken.LeadingTrivia.Count == 0
            && previousToken.RawKind != 0
            && previousToken.TrailingTrivia.Count == 0
            && TokenSeparationUtilities.WouldMergeIntoOneToken(previousToken.Text,
                                                               TokenSeparationUtilities.GetLexicalUnitText(replacement.GetFirstToken())))
        {
            replacement = replacement.WithLeadingTrivia(SyntaxFactory.Space);
        }

        var closeParenToken = parenthesizedExpression.CloseParenToken;
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(closeParenToken);

        if (closeParenToken.TrailingTrivia.Count == 0
            && nextToken.RawKind != 0
            && nextToken.LeadingTrivia.Count == 0
            && TokenSeparationUtilities.WouldMergeIntoOneToken(TokenSeparationUtilities.GetLexicalUnitText(replacement.GetLastToken()),
                                                               nextToken.Text))
        {
            replacement = replacement.WithTrailingTrivia(SyntaxFactory.Space);
        }

        return replacement;
    }

    /// <summary>
    /// Get the tokens of a node without the parentheses of the parenthesized expressions it contains
    /// </summary>
    /// <param name="node">Node</param>
    /// <param name="decisions">
    /// The guards' decisions already taken during the current evaluation, to leave out only the parentheses the guards
    /// report themselves, as a Fix All removes them; the parse check can still overrule such a decision, and a pair it
    /// overrules is neither reported nor removed. Or <see langword="null"/> to leave out the parentheses of every
    /// parenthesized expression, as the most a sequence of fixes can remove
    /// </param>
    /// <returns>The remaining tokens</returns>
    internal static IEnumerable<SyntaxToken> GetTokensWithoutParentheses(SyntaxNode node, Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        // Each nested pair is decided once, at its opening parenthesis, so that its closing parenthesis follows that
        // decision without evaluating the pair again
        var removedExpressions = new HashSet<ParenthesizedExpressionSyntax>();

        foreach (var token in node.DescendantTokens())
        {
            if (token.Parent is ParenthesizedExpressionSyntax nestedExpression)
            {
                if (token == nestedExpression.OpenParenToken
                    && (decisions == null || ShouldReport(nestedExpression, decisions)))
                {
                    removedExpressions.Add(nestedExpression);

                    continue;
                }

                if (token == nestedExpression.CloseParenToken
                    && removedExpressions.Contains(nestedExpression))
                {
                    continue;
                }
            }

            yield return token;
        }
    }

    /// <summary>
    /// Determine whether a node that contains a token starts with it, as <see cref="SyntaxNode.GetFirstToken"/> reads the
    /// first token: the token has a width, and the token <see cref="SyntaxToken.GetPreviousToken"/> returns for it lies
    /// outside the node. Finding a node's first token walks down its leftmost descendants, so comparing it on every level
    /// of a walk up the ancestors would take time quadratic in the depth of a chain such as a long binary expression;
    /// this check takes constant time once the previous token is known. A token without a width, which the first token
    /// never is, falls back to that comparison.
    /// </summary>
    /// <param name="node">Node containing the token</param>
    /// <param name="token">Token</param>
    /// <param name="previousToken">The token <see cref="SyntaxToken.GetPreviousToken"/> returns for <paramref name="token"/></param>
    /// <returns><see langword="true"/> if the token is the node's first token</returns>
    internal static bool StartsWithToken(SyntaxNode node, SyntaxToken token, SyntaxToken previousToken)
    {
        if (token.Span.IsEmpty)
        {
            return node.GetFirstToken() == token;
        }

        return previousToken.RawKind == 0
               || node.FullSpan.Contains(previousToken.SpanStart) == false;
    }

    /// <summary>
    /// Determine whether the guards report the parentheses, taking every decision at most once per evaluation. The guards
    /// look at nested parentheses from several enclosing pairs, so without the shared decisions the same nested pair
    /// would be decided again for each of them. The decisions start out holding every pair between a <c>&lt;</c> and a
    /// later joining <c>&gt;</c>, every operand such operators could join around, and every pair whose removal could leave
    /// a cast, as kept, because the guards do not decide those pairs themselves. A pair the guards report
    /// is only reported once its removal also parses as written, which the analysis of the syntax tree checks.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="decisions">
    /// Decisions already taken for parenthesized expressions during the current evaluation. They must have been seeded
    /// from <see cref="RH3002OperatorSpanUtilities.GetPairsKeptByJoiningOperators"/> and <see cref="GetPairsThatWouldLeaveCast"/>,
    /// as the analysis of the syntax tree does; with decisions that lack those pairs, the guards would report them.
    /// </param>
    /// <returns><see langword="true"/> if the parentheses are unnecessary</returns>
    internal static bool ShouldReport(ParenthesizedExpressionSyntax parenthesizedExpression,
                                      Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        if (decisions.TryGetValue(parenthesizedExpression, out var isUnnecessary) == false)
        {
            isUnnecessary = IsUnnecessary(parenthesizedExpression, decisions);
            decisions[parenthesizedExpression] = isUnnecessary;
        }

        return isUnnecessary;
    }

    /// <summary>
    /// Determine whether the token after a pair of parentheses around a type makes the parser read the pair as a cast: an
    /// opening parenthesis, a null-forgiving operator, a <see langword="with"/> expression, or an opening bracket after a
    /// generic name or a tuple. For the opening bracket, only the first and the last token that remain of the content once
    /// every pair inside it is gone are read, through <paramref name="firstRemainingTokens"/> and
    /// <paramref name="lastRemainingTokens"/>, so that nested pairs share the walk down their content.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression around a type shaped expression</param>
    /// <param name="firstRemainingTokens">The first remaining token of the content of each pair already looked at</param>
    /// <param name="lastRemainingTokens">The last remaining token of the content of each pair already looked at</param>
    /// <returns><see langword="true"/> if the parentheses would be read as a cast</returns>
    private static bool IsFollowedByCastOperand(ParenthesizedExpressionSyntax parenthesizedExpression,
                                                Dictionary<ParenthesizedExpressionSyntax, SyntaxToken> firstRemainingTokens,
                                                Dictionary<ParenthesizedExpressionSyntax, SyntaxToken> lastRemainingTokens)
    {
        switch (SyntaxTokenNavigationUtilities.GetNextToken(parenthesizedExpression.CloseParenToken).Kind())
        {
            case SyntaxKind.OpenParenToken:
            case SyntaxKind.ExclamationToken:
            case SyntaxKind.WithKeyword:
                {
                    return true;
                }

            case SyntaxKind.OpenBracketToken:
                {
                    return RH3002TypeArgumentListUtilities.GetRemainingToken(parenthesizedExpression, firstRemainingTokens, true)
                                                          .IsKind(SyntaxKind.OpenParenToken)
                           || RH3002TypeArgumentListUtilities.GetRemainingToken(parenthesizedExpression, lastRemainingTokens, false)
                                                             .IsKind(SyntaxKind.GreaterThanToken);
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Get the parenthesized expressions whose removal could leave a pair that the parser reads as a cast. That happens
    /// inside an outermost pair of parentheses that is followed by a cast operand and whose content could become a type once
    /// the pairs inside it are gone. If that content is itself parenthesized, the outermost pair and the pair directly
    /// inside it both stay, and deeper pairs can be removed because two pairs remain around the content. Otherwise, every
    /// pair inside the content that is reached through expressions and arguments only stays, so the content never becomes
    /// a type, while the outermost pair itself can be removed. Each outermost pair is looked at once, and the walks to the
    /// first and the last remaining token of a content are shared by the nested pairs on them. The check whether a content
    /// could become a type is not shared: for every outermost pair that is followed by a cast operand, it scans the content
    /// again from its start, past the opening parentheses of the pairs inside it. Along left-nested pairs that are each
    /// followed by a cast operand, the cost therefore grows with the square of the nesting depth.
    /// </summary>
    /// <param name="parenthesizedExpressions">Parenthesized expressions of one syntax tree</param>
    /// <returns>The parenthesized expressions that stay</returns>
    private static IEnumerable<ParenthesizedExpressionSyntax> GetPairsThatWouldLeaveCast(IEnumerable<ParenthesizedExpressionSyntax> parenthesizedExpressions)
    {
        var firstRemainingTokens = new Dictionary<ParenthesizedExpressionSyntax, SyntaxToken>();
        var lastRemainingTokens = new Dictionary<ParenthesizedExpressionSyntax, SyntaxToken>();

        foreach (var outermostExpression in parenthesizedExpressions)
        {
            if (outermostExpression.Parent is ParenthesizedExpressionSyntax
                || IsFollowedByCastOperand(outermostExpression, firstRemainingTokens, lastRemainingTokens) == false
                || RH3002TypeArgumentListUtilities.IsTypeShaped(outermostExpression.Expression) == false)
            {
                continue;
            }

            if (outermostExpression.Expression is ParenthesizedExpressionSyntax directlyNestedExpression)
            {
                yield return outermostExpression;
                yield return directlyNestedExpression;
            }
            else
            {
                foreach (var nestedExpression in outermostExpression.Expression.DescendantNodes(static node => node is ExpressionSyntax
                                                                                                                    or ArgumentSyntax)
                                                                               .OfType<ParenthesizedExpressionSyntax>())
                {
                    yield return nestedExpression;
                }
            }
        }
    }

    /// <summary>
    /// Determine whether the parentheses open a position where the parser looks ahead for a declaration before it parses
    /// an expression: the start of an expression statement, the first initializer of a <see langword="for"/> statement
    /// without a declaration, the resource of a <see langword="using"/> statement, an <see langword="out"/> argument, or
    /// an element of a tuple
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="isTupleElement">
    /// Whether the position is an element of a tuple, where only a declaration ending the
    /// element is read
    /// </param>
    /// <param name="lastToken">The last token the lookahead can read</param>
    /// <returns><see langword="true"/> if the parentheses open a declaration position</returns>
    private static bool OpensDeclarationPosition(ParenthesizedExpressionSyntax parenthesizedExpression,
                                                 out bool isTupleElement,
                                                 out SyntaxToken lastToken)
    {
        var openParenToken = parenthesizedExpression.OpenParenToken;
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(openParenToken);

        isTupleElement = false;
        lastToken = default;

        for (SyntaxNode node = parenthesizedExpression; node != null && StartsWithToken(node, openParenToken, previousToken); node = node.Parent)
        {
            switch (node.Parent)
            {
                case ExpressionStatementSyntax expressionStatement:
                    {
                        lastToken = expressionStatement.SemicolonToken;

                        return true;
                    }

                case ForStatementSyntax forStatement when forStatement.Declaration == null
                                                          && forStatement.Initializers.FirstOrDefault() == node:
                    {
                        lastToken = forStatement.FirstSemicolonToken;

                        return true;
                    }

                case UsingStatementSyntax usingStatement when usingStatement.Expression == node:
                    {
                        lastToken = usingStatement.CloseParenToken;

                        return true;
                    }

                case ArgumentSyntax { Parent: TupleExpressionSyntax tupleExpression }:
                    {
                        isTupleElement = true;
                        lastToken = tupleExpression.CloseParenToken;

                        return true;
                    }

                case ArgumentSyntax argument when argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword):
                    {
                        lastToken = argument.Parent?.GetLastToken() ?? argument.GetLastToken();

                        return true;
                    }
            }
        }

        return false;
    }

    /// <summary>
    /// Get the tokens following a token, up to and including a last token
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="lastToken">Last token to return</param>
    /// <returns>The following tokens</returns>
    private static IEnumerable<SyntaxToken> GetFollowingTokens(SyntaxToken token, SyntaxToken lastToken)
    {
        while (token != lastToken)
        {
            token = SyntaxTokenNavigationUtilities.GetNextToken(token);

            if (token.IsKind(SyntaxKind.None))
            {
                yield break;
            }

            yield return token;
        }
    }

    /// <summary>
    /// Determine whether removing the parentheses would let the parser read a declaration where an expression stands
    /// today, as in <c>(a * b) = 5;</c>, <c>(a with { }) = a;</c>, or the tuple <c>(d, (a &lt; b &gt; c))</c>. The parser
    /// reads a declaration when a name, optionally followed by pointer asterisks, is directly followed by an identifier.
    /// Inside a tuple, it only reads a declaration of a generic name that ends the element, so a pointer shape stays a
    /// multiplication there.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="decisions">Decisions already taken for parenthesized expressions during the current evaluation</param>
    /// <returns><see langword="true"/> if a declaration would be read</returns>
    private static bool WouldStartDeclaration(ParenthesizedExpressionSyntax parenthesizedExpression,
                                              Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        if (OpensDeclarationPosition(parenthesizedExpression, out var isTupleElement, out var lastToken) == false)
        {
            return false;
        }

        var kindAt = RH3002TypeArgumentListUtilities.CreateKindReader(GetTokensWithoutParentheses(parenthesizedExpression.Expression,
                                                                                                  decisions).Concat(GetFollowingTokens(parenthesizedExpression.CloseParenToken,
                                                                                                                                       lastToken)));
        var index = RH3002TypeArgumentListUtilities.ScanName(kindAt, 0);

        if (index < 0)
        {
            return false;
        }

        if (isTupleElement)
        {
            return kindAt(index - 1) == SyntaxKind.GreaterThanToken
                   && kindAt(index) == SyntaxKind.IdentifierToken
                   && kindAt(index + 1) is SyntaxKind.CommaToken or SyntaxKind.CloseParenToken;
        }

        while (kindAt(index) == SyntaxKind.AsteriskToken)
        {
            index++;
        }

        return kindAt(index) == SyntaxKind.IdentifierToken
               || SyntaxFacts.IsContextualKeyword(kindAt(index));
    }

    /// <summary>
    /// Determine whether removing the parentheses would turn an element of an initializer into a member initializer.
    /// The parser reads an element as a member initializer when it starts with an identifier followed by <c>=</c>, or
    /// with an opening bracket, inside an object, collection, or <see langword="with"/> initializer and inside an
    /// anonymous object creation.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="decisions">Decisions already taken for parenthesized expressions during the current evaluation</param>
    /// <returns><see langword="true"/> if a member initializer would be read</returns>
    private static bool WouldStartMemberInitializer(ParenthesizedExpressionSyntax parenthesizedExpression,
                                                    Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        if (parenthesizedExpression.Parent is not AssignmentExpressionSyntax assignmentExpression
            || assignmentExpression.Left != parenthesizedExpression
            || assignmentExpression.IsKind(SyntaxKind.SimpleAssignmentExpression) == false)
        {
            return false;
        }

        var isInitializerElement = assignmentExpression.Parent switch
                                   {
                                       InitializerExpressionSyntax initializerExpression => initializerExpression.IsKind(SyntaxKind.ObjectInitializerExpression)
                                                                                            || initializerExpression.IsKind(SyntaxKind.CollectionInitializerExpression)
                                                                                            || initializerExpression.IsKind(SyntaxKind.WithInitializerExpression),
                                       AnonymousObjectMemberDeclaratorSyntax memberDeclarator => memberDeclarator.NameEquals == null,
                                       _ => false
                                   };

        if (isInitializerElement == false)
        {
            return false;
        }

        var remainingTokens = GetTokensWithoutParentheses(parenthesizedExpression.Expression, decisions).Take(2).ToList();

        return remainingTokens.Count > 0
               && (remainingTokens[0].IsKind(SyntaxKind.OpenBracketToken)
                   || (remainingTokens.Count == 1 && remainingTokens[0].IsKind(SyntaxKind.IdentifierToken)));
    }

    /// <summary>
    /// Determine whether the inner expression is a primary expression, which keeps its meaning as a receiver or an
    /// operand once the parentheses are gone. Nested parentheses that are reported themselves are looked through, because
    /// they are removed as well, and the expression that remains decides. A nested pair that is not reported stays in
    /// place and therefore keeps the receiver or the operand safe. A nest whose remaining pair would be read as a cast is
    /// kept by <see cref="GetPairsThatWouldLeaveCast"/> before this check is reached.
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <param name="decisions">Decisions already taken for parenthesized expressions during the current evaluation</param>
    /// <returns><see langword="true"/> if the expression is a primary expression, or kept by a nested pair that stays</returns>
    private static bool IsPrimaryContent(ExpressionSyntax expressionSyntax, Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        // An expression needing one pair keeps its outer pair unreported and only the redundant inner pairs are
        // reported. Fix All therefore never removes the last pair
        while (expressionSyntax is ParenthesizedExpressionSyntax parenthesizedExpression)
        {
            if (ShouldReport(parenthesizedExpression, decisions) == false)
            {
                return true;
            }

            expressionSyntax = parenthesizedExpression.Expression;
        }

        return expressionSyntax is IdentifierNameSyntax
                                or GenericNameSyntax
                                or LiteralExpressionSyntax
                                or ThisExpressionSyntax
                                or BaseExpressionSyntax
                                or InvocationExpressionSyntax
                                or MemberAccessExpressionSyntax
                                or ElementAccessExpressionSyntax
                                or ObjectCreationExpressionSyntax
                                or ImplicitObjectCreationExpressionSyntax
                                or AnonymousObjectCreationExpressionSyntax
                                or InterpolatedStringExpressionSyntax
                                or TypeOfExpressionSyntax
                                or DefaultExpressionSyntax
                                or SizeOfExpressionSyntax
                                or CheckedExpressionSyntax;
    }

    /// <summary>
    /// Determine whether the inner expression keeps its meaning as the operand of a throw expression. The operand of a
    /// throw expression is only parsed down to the null-coalescing level, so a conditional or an assignment would bind
    /// the throw expression into itself once the parentheses are gone, and a query expression would only be accepted
    /// with a compiler warning.
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <returns><see langword="true"/> if the expression is safe</returns>
    private static bool IsSafeThrowExpressionOperand(ExpressionSyntax expressionSyntax)
    {
        // Nested parentheses are looked through, so that an operand needing one pair keeps its outer pair unreported
        // and only the redundant inner pairs are reported. Fix All therefore never removes the last pair
        return GetUnparenthesizedExpression(expressionSyntax) is not
                                                              (
                                                                  ConditionalExpressionSyntax
                                                                  or AssignmentExpressionSyntax
                                                                  or QueryExpressionSyntax
                                                              );
    }

    /// <summary>
    /// Determine whether the inner expression keeps its meaning when the parentheses are removed in front of an
    /// assignment operator. Without the parentheses, the assignment operator would be parsed into the inner expression
    /// whenever that expression ends, along its rightmost operand, in a conditional's false branch, an assignment's
    /// right operand, a query's last clause, or a conditional access. The rightmost operand is followed through binary,
    /// prefix unary, null-forgiving, await, cast, throw, range, and pattern expressions, and through nested parentheses
    /// that are reported themselves, because those are removed as well. Any other node closes the expression before
    /// the assignment operator.
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <param name="decisions">Decisions already taken for parenthesized expressions during the current evaluation</param>
    /// <returns><see langword="true"/> if the expression is safe</returns>
    private static bool IsSafeAssignmentTarget(ExpressionSyntax expressionSyntax, Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        while (true)
        {
            switch (expressionSyntax)
            {
                case ConditionalExpressionSyntax:
                case AssignmentExpressionSyntax:
                case QueryExpressionSyntax:
                case ConditionalAccessExpressionSyntax:
                    return false;

                case ParenthesizedExpressionSyntax parenthesizedExpression when ShouldReport(parenthesizedExpression, decisions):
                    expressionSyntax = parenthesizedExpression.Expression;
                    break;

                case BinaryExpressionSyntax binaryExpression:
                    expressionSyntax = binaryExpression.Right;
                    break;

                case PrefixUnaryExpressionSyntax prefixUnaryExpression:
                    expressionSyntax = prefixUnaryExpression.Operand;
                    break;

                case PostfixUnaryExpressionSyntax postfixUnaryExpression when postfixUnaryExpression.IsKind(SyntaxKind.SuppressNullableWarningExpression):
                    expressionSyntax = postfixUnaryExpression.Operand;
                    break;

                case AwaitExpressionSyntax awaitExpression:
                    expressionSyntax = awaitExpression.Expression;
                    break;

                case CastExpressionSyntax castExpression:
                    expressionSyntax = castExpression.Expression;
                    break;

                case ThrowExpressionSyntax throwExpression:
                    expressionSyntax = throwExpression.Expression;
                    break;

                case RangeExpressionSyntax { RightOperand: { } rightOperand }:
                    expressionSyntax = rightOperand;
                    break;

                case IsPatternExpressionSyntax isPatternExpression when GetTrailingPatternExpression(isPatternExpression.Pattern) is { } patternExpression:
                    expressionSyntax = patternExpression;
                    break;

                default:
                    return true;
            }
        }
    }

    /// <summary>
    /// Get the expression a pattern ends in, following the rightmost operand of combined and negated patterns
    /// </summary>
    /// <param name="patternSyntax">Pattern syntax</param>
    /// <returns>The trailing expression, or <see langword="null"/> if the pattern ends in a closing token, a type, a designation, or a discard</returns>
    private static ExpressionSyntax GetTrailingPatternExpression(PatternSyntax patternSyntax)
    {
        while (true)
        {
            switch (patternSyntax)
            {
                case ConstantPatternSyntax constantPattern:
                    return constantPattern.Expression;

                case RelationalPatternSyntax relationalPattern:
                    return relationalPattern.Expression;

                case UnaryPatternSyntax unaryPattern:
                    patternSyntax = unaryPattern.Pattern;
                    break;

                case BinaryPatternSyntax binaryPattern:
                    patternSyntax = binaryPattern.Right;
                    break;

                default:
                    return null;
            }
        }
    }

    /// <summary>
    /// Determine whether the parentheses are directly followed by the operator of an assignment, so that they end the
    /// assignment's left operand
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if an assignment operator follows the parentheses</returns>
    private static bool IsFollowedByAssignmentOperator(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(parenthesizedExpression.CloseParenToken);

        return nextToken.Parent is AssignmentExpressionSyntax assignmentExpression
               && assignmentExpression.OperatorToken == nextToken;
    }

    /// <summary>
    /// Determine whether the parentheses are unnecessary
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="decisions">Decisions already taken for parenthesized expressions during the current evaluation</param>
    /// <returns><see langword="true"/> if the parentheses are unnecessary</returns>
    private static bool IsUnnecessary(ParenthesizedExpressionSyntax parenthesizedExpression,
                                      Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        var innerExpression = parenthesizedExpression.Expression;

        if (innerExpression is CastExpressionSyntax
                            or LambdaExpressionSyntax
                            or AnonymousMethodExpressionSyntax
                            or SwitchExpressionSyntax)
        {
            return false;
        }

        // Parentheses stay whenever the parser would read the code around them differently once they are gone: as a cast,
        // as a local declaration, as a member initializer, as a generic name, as a spread or a with element, or as a query
        // that takes in a following into. These checks apply to every parent, because the reading depends on the tokens
        // before and after the parentheses rather than on the parent alone.
        // Operands around a < and a later >, and pairs between them, stay as well, because removing several of them
        // together, as Fix All does, could join the two operators into a type argument list even when each pair can go alone.
        // Those pairs, and the pairs that could leave a cast, are decided before any other pair of the tree, because one
        // scan of each span or of each outermost pair's content decides them all, so they never reach this method
        if (WouldStartDeclaration(parenthesizedExpression, decisions)
            || WouldStartMemberInitializer(parenthesizedExpression, decisions)
            || RH3002TypeArgumentListUtilities.WouldDetachTypeArgumentList(parenthesizedExpression, decisions)
            || RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossArguments(parenthesizedExpression)
            || RH3002ReadingChangeUtilities.StartsElementAsSpreadOrWithElement(parenthesizedExpression)
            || RH3002ReadingChangeUtilities.KeepsQueryFromTakingInInto(parenthesizedExpression))
        {
            return false;
        }

        // Parentheses ending an assignment's left operand stay when the assignment operator would otherwise be parsed
        // into the inner expression. This applies to every parent, because the pair does not have to be the left
        // operand itself, for example the operand of a throw expression ending a coalesce target
        if (IsFollowedByAssignmentOperator(parenthesizedExpression)
            && IsSafeAssignmentTarget(innerExpression, decisions) == false)
        {
            return false;
        }

        return IsWholeExpressionPosition(parenthesizedExpression)
               || (IsOperandOrReceiverPosition(parenthesizedExpression)
                   && IsPrimaryContent(innerExpression, decisions)
                   && KeepsNegatedLiteralALong(parenthesizedExpression) == false);
    }

    /// <summary>
    /// Determine whether the parentheses surround a whole expression, which the code around them delimits on both sides:
    /// a pair directly inside another pair, the expression of a <see langword="return"/> or <see langword="throw"/>
    /// statement, the safe operand of a throw expression, an initializer value, an expression body, an argument, either
    /// side of an assignment, the condition of an <see langword="if"/>, <see langword="while"/>, <see langword="do"/>, or
    /// <see langword="for"/> statement, the expression of a <see langword="switch"/>, <see langword="lock"/>, or
    /// <see langword="yield return"/> statement, the collection of a <see langword="foreach"/> statement, the body of a
    /// lambda, the expression of a switch-expression arm, the condition of a <see langword="when"/> clause or a catch
    /// filter, the resource of a <see langword="using"/> statement, the content of <see langword="checked"/> or
    /// <see langword="unchecked"/>, the expression of a query clause other than a simple name in <see langword="select"/>
    /// or in front of the <see langword="by"/> of <see langword="group"/>, an element of a collection expression and the
    /// operand of a spread in it, a size of an array creation or a <see langword="stackalloc"/>, the expression of a
    /// <c>goto case</c> statement, and the value of a named member of an anonymous object creation. A pair that
    /// keeps an element from starting with <c>..</c> or <c>with (</c>, or a query from taking in an <see langword="into"/>,
    /// is kept by <see cref="IsUnnecessary"/> before this position is asked
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses surround a whole expression</returns>
    private static bool IsWholeExpressionPosition(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        return parenthesizedExpression.Parent switch
               {
                   ParenthesizedExpressionSyntax => true,
                   ReturnStatementSyntax => true,
                   ThrowStatementSyntax => true,
                   ThrowExpressionSyntax => IsSafeThrowExpressionOperand(parenthesizedExpression.Expression),
                   EqualsValueClauseSyntax => true,
                   ArrowExpressionClauseSyntax => true,
                   ArgumentSyntax => true,
                   AttributeArgumentSyntax => true,
                   AssignmentExpressionSyntax => true,
                   IfStatementSyntax ifStatement => ifStatement.Condition == parenthesizedExpression,
                   WhileStatementSyntax whileStatement => whileStatement.Condition == parenthesizedExpression,
                   DoStatementSyntax doStatement => doStatement.Condition == parenthesizedExpression,
                   ForStatementSyntax forStatement => forStatement.Condition == parenthesizedExpression,
                   SwitchStatementSyntax switchStatement => switchStatement.Expression == parenthesizedExpression,
                   LockStatementSyntax lockStatement => lockStatement.Expression == parenthesizedExpression,
                   YieldStatementSyntax yieldStatement => yieldStatement.IsKind(SyntaxKind.YieldReturnStatement)
                                                          && yieldStatement.Expression == parenthesizedExpression,
                   CommonForEachStatementSyntax forEachStatement => forEachStatement.Expression == parenthesizedExpression,
                   LambdaExpressionSyntax lambdaExpression => lambdaExpression.ExpressionBody == parenthesizedExpression,
                   SwitchExpressionArmSyntax switchExpressionArm => switchExpressionArm.Expression == parenthesizedExpression,
                   WhenClauseSyntax => true,
                   CatchFilterClauseSyntax => true,
                   UsingStatementSyntax usingStatement => usingStatement.Expression == parenthesizedExpression,
                   CheckedExpressionSyntax => true,
                   FromClauseSyntax => true,
                   JoinClauseSyntax => true,
                   LetClauseSyntax => true,
                   WhereClauseSyntax => true,
                   OrderingSyntax => true,
                   SelectClauseSyntax => IsSimpleNameContent(parenthesizedExpression.Expression) == false,
                   GroupClauseSyntax groupClause => groupClause.ByExpression == parenthesizedExpression
                                                    || IsSimpleNameContent(parenthesizedExpression.Expression) == false,
                   ExpressionElementSyntax => true,
                   SpreadElementSyntax => true,
                   ArrayRankSpecifierSyntax => true,
                   GotoStatementSyntax gotoStatement => gotoStatement.IsKind(SyntaxKind.GotoCaseStatement),
                   AnonymousObjectMemberDeclaratorSyntax anonymousObjectMemberDeclarator => anonymousObjectMemberDeclarator.NameEquals != null,
                   _ => false
               };
    }

    /// <summary>
    /// Determine whether the content of parentheses, through the pairs inside it, is a simple name: an identifier without
    /// type arguments. As the expression of a <see langword="select"/> clause or the grouped element of a
    /// <see langword="group"/> clause, such a pair keeps the query method call that the compiler drops or replaces once the
    /// pair is gone, a <c>Select</c> behind another clause or <c>GroupBy(k, x => x)</c>
    /// </summary>
    /// <param name="expressionSyntax">Content of the parentheses</param>
    /// <returns><see langword="true"/> if the content is a simple name</returns>
    private static bool IsSimpleNameContent(ExpressionSyntax expressionSyntax)
    {
        return GetUnparenthesizedExpression(expressionSyntax) is IdentifierNameSyntax;
    }

    /// <summary>
    /// Determine whether the parentheses are a receiver or an operand, where only a primary expression keeps its meaning
    /// without them: the receiver of a member access, an invocation, an element access, or a conditional access, the
    /// operand of <see langword="await"/>, either operand of a binary operator, the left operand of
    /// <see langword="is"/> or <see langword="as"/>, the operand of a prefix <c>!</c>, <c>-</c>, <c>+</c>, <c>~</c>,
    /// <c>++</c>, <c>--</c>, <c>&amp;</c>, <c>*</c>, or <c>^</c>, the operand of a postfix <c>++</c>, <c>--</c>, or
    /// <c>!</c>, either operand of a range, the condition of a conditional expression, and the expression in front of
    /// <see langword="switch"/> or <see langword="with"/>. The operands of a preprocessor directive's condition are such
    /// operands as well.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses are a receiver or an operand</returns>
    private static bool IsOperandOrReceiverPosition(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        return parenthesizedExpression.Parent switch
               {
                   MemberAccessExpressionSyntax memberAccessExpression => memberAccessExpression.Expression == parenthesizedExpression,
                   InvocationExpressionSyntax invocationExpression => invocationExpression.Expression == parenthesizedExpression,
                   ElementAccessExpressionSyntax elementAccessExpression => elementAccessExpression.Expression == parenthesizedExpression,
                   ConditionalAccessExpressionSyntax conditionalAccessExpression => conditionalAccessExpression.Expression == parenthesizedExpression,
                   AwaitExpressionSyntax => true,
                   BinaryExpressionSyntax binaryExpression when binaryExpression.IsKind(SyntaxKind.IsExpression)
                                                                || binaryExpression.IsKind(SyntaxKind.AsExpression) => binaryExpression.Left
                                                                                                                       == parenthesizedExpression,
                   BinaryExpressionSyntax => true,
                   IsPatternExpressionSyntax isPatternExpression => isPatternExpression.Expression == parenthesizedExpression,
                   PrefixUnaryExpressionSyntax prefixUnaryExpression => prefixUnaryExpression.Kind() is SyntaxKind.LogicalNotExpression
                                                                                                     or SyntaxKind.UnaryMinusExpression
                                                                                                     or SyntaxKind.UnaryPlusExpression
                                                                                                     or SyntaxKind.BitwiseNotExpression
                                                                                                     or SyntaxKind.PreIncrementExpression
                                                                                                     or SyntaxKind.PreDecrementExpression
                                                                                                     or SyntaxKind.AddressOfExpression
                                                                                                     or SyntaxKind.PointerIndirectionExpression
                                                                                                     or SyntaxKind.IndexExpression,
                   PostfixUnaryExpressionSyntax => true,
                   RangeExpressionSyntax => true,
                   ConditionalExpressionSyntax conditionalExpression => conditionalExpression.Condition == parenthesizedExpression,
                   SwitchExpressionSyntax switchExpression => switchExpression.GoverningExpression == parenthesizedExpression,
                   WithExpressionSyntax withExpression => withExpression.Expression == parenthesizedExpression,
                   _ => false
               };
    }

    /// <summary>
    /// Determine whether the parentheses are the operand of a prefix <c>-</c> and keep the integer literal 2147483648
    /// without a suffix inside them, through the pairs inside them, a <see langword="long"/>. Directly behind a unary
    /// minus, that literal is read as the <see langword="int"/> value −2147483648, so removing the pair would change the
    /// type of the value.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the parentheses keep the negated literal a <see langword="long"/></returns>
    private static bool KeepsNegatedLiteralALong(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        if (parenthesizedExpression.Parent?.IsKind(SyntaxKind.UnaryMinusExpression) != true
            || GetUnparenthesizedExpression(parenthesizedExpression.Expression) is not LiteralExpressionSyntax literalExpression
            || literalExpression.IsKind(SyntaxKind.NumericLiteralExpression) == false)
        {
            return false;
        }

        var token = literalExpression.Token;

        return token.Value is uint value
               && value == 2147483648U
               && token.Text[token.Text.Length - 1] is not ('u' or 'U' or 'l' or 'L');
    }

    /// <summary>
    /// Determine whether the code still parses as written once the parentheses are removed together with every reported
    /// pair inside them that the code fix removes, as a Fix All writes it. The guards model the parser's readings; this
    /// check asks the parser, so a reading the guards do not model keeps the parentheses as well. Building the rewritten
    /// root recurses once per level from the root down to the pair; for a pair nested deeper than the execution stack
    /// allows, Roslyn's stack guard throws, and the check is refused for that pair: the guards' decision stands. The
    /// guards read the conditions of an element that would become a spread or a <see langword="with"/> element and of a
    /// query that would take in an <see langword="into"/> from the content's tokens, so those hold at any depth.
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="parenthesizedExpression">Parenthesized expression the guards report</param>
    /// <param name="reportedExpressions">Parenthesized expressions inside it that are already reported</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// <see langword="true"/> if the removal parses as written, or if the pair is nested too deeply to check
    /// </returns>
    private static bool ParsesAsWrittenWithoutParentheses(SyntaxNode root,
                                                          ParenthesizedExpressionSyntax parenthesizedExpression,
                                                          HashSet<ParenthesizedExpressionSyntax> reportedExpressions,
                                                          CancellationToken cancellationToken)
    {
        var removedExpressions = parenthesizedExpression.DescendantNodes()
                                                        .OfType<ParenthesizedExpressionSyntax>()
                                                        .Where(nestedExpression => reportedExpressions.Contains(nestedExpression)
                                                                                   && IsFixable(nestedExpression))
                                                        .Append(parenthesizedExpression);

        try
        {
            var rewrittenRoot = root.ReplaceNodes(removedExpressions,
                                                  static (original, rewritten) => CreateReplacement(original, rewritten.Expression));

            return RewriteParseUtilities.ParsesAsWritten(root, rewrittenRoot, cancellationToken);
        }
        catch (InsufficientExecutionStackException)
        {
            return true;
        }
    }

    /// <summary>
    /// Analyze every parenthesized expression of a syntax tree, structured trivia included, with one set of decisions for
    /// the whole tree. The guards look at nested parentheses from several enclosing pairs, so sharing the decisions decides
    /// every pair once. The pairs that stand between a <c>&lt;</c> and a later joining <c>&gt;</c>, or that are operands
    /// such operators could join around, are decided first, as kept, with one scan of each span for all of them, and so are
    /// the pairs whose removal could leave a cast, with one visit of each outermost pair's content. The pairs are visited
    /// innermost first, so that the re-parse of a pair removes the reported pairs inside it as well.
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var parenthesizedExpressions = root.DescendantNodes(descendIntoTrivia: true)
                                           .OfType<ParenthesizedExpressionSyntax>()
                                           .ToList();
        var decisions = new Dictionary<ParenthesizedExpressionSyntax, bool>();

        foreach (var keptExpression in RH3002OperatorSpanUtilities.GetPairsKeptByJoiningOperators(parenthesizedExpressions)
                                                                  .Concat(GetPairsThatWouldLeaveCast(parenthesizedExpressions)))
        {
            decisions[keptExpression] = false;
        }

        var reportedExpressions = new HashSet<ParenthesizedExpressionSyntax>();

        // A pair precedes every pair inside it in document order, so the reverse order visits the inner pairs first
        for (var index = parenthesizedExpressions.Count - 1; index >= 0; index--)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var parenthesizedExpression = parenthesizedExpressions[index];

            if (ShouldReport(parenthesizedExpression, decisions)
                && ParsesAsWrittenWithoutParentheses(root, parenthesizedExpression, reportedExpressions, context.CancellationToken))
            {
                reportedExpressions.Add(parenthesizedExpression);
            }
        }

        foreach (var parenthesizedExpression in parenthesizedExpressions.Where(reportedExpressions.Contains))
        {
            context.ReportDiagnostic(CreateDiagnostic(parenthesizedExpression.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}