using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// Guards of <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> that keep parentheses whose removal
/// would make the parser read a type: a cast, or a type argument list that detaches from its name or joins across
/// arguments or operands; the scanner that reads whether a token sequence has the shape of a type; and the reader of
/// the first and the last token that remain of a pair's content once the pairs inside it are gone
/// </summary>
internal static class RH3002TypeArgumentListUtilities
{
    #region Methods

    /// <summary>
    /// Create a reader for the kinds of a token sequence. The sequence is only enumerated as far as the reader is asked,
    /// so that a scan that decides early does not evaluate the rest of the sequence.
    /// </summary>
    /// <param name="tokens">Tokens</param>
    /// <returns>
    /// A function returning the kind of the token at a position, or <see cref="SyntaxKind.None"/> after the last
    /// token
    /// </returns>
    internal static Func<int, SyntaxKind> CreateKindReader(IEnumerable<SyntaxToken> tokens)
    {
        var enumerator = tokens.GetEnumerator();
        var kinds = new List<SyntaxKind>();

        return index =>
               {
                   while (kinds.Count <= index
                          && enumerator.MoveNext())
                   {
                       kinds.Add(enumerator.Current.Kind());
                   }

                   return index < kinds.Count
                              ? kinds[index]
                              : SyntaxKind.None;
               };
    }

    /// <summary>
    /// Scan a name at a position of a token list: an optional alias qualifier such as <c>global::</c>, followed by
    /// identifiers separated by dots, each optionally followed by a type argument list
    /// </summary>
    /// <param name="kindAt">Reader for the token kinds</param>
    /// <param name="index">Position of the first token of the name</param>
    /// <returns>The position after the name, or <c>-1</c> if the tokens do not start with a name</returns>
    internal static int ScanName(Func<int, SyntaxKind> kindAt, int index)
    {
        if (kindAt(index) is SyntaxKind.IdentifierToken or SyntaxKind.GlobalKeyword
            && kindAt(index + 1) == SyntaxKind.ColonColonToken)
        {
            index += 2;
        }

        while (true)
        {
            if (kindAt(index) != SyntaxKind.IdentifierToken)
            {
                return -1;
            }

            index++;

            if (kindAt(index) == SyntaxKind.LessThanToken)
            {
                index = ScanTypeArgumentList(kindAt, index);

                if (index < 0)
                {
                    return -1;
                }
            }

            if (kindAt(index) != SyntaxKind.DotToken)
            {
                return index;
            }

            index++;
        }
    }

    /// <summary>
    /// Determine whether a node could become a type once a sequence of fixes has removed every pair of parentheses inside
    /// it, as the parser reads a type wherever it decides between a type and an expression
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node could become a type</returns>
    internal static bool IsTypeShaped(SyntaxNode node)
    {
        var kindAt = CreateKindReader(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetTokensWithoutParentheses(node, null));
        var index = ScanType(kindAt, 0);

        return index >= 0
               && kindAt(index) == SyntaxKind.None;
    }

    /// <summary>
    /// Get the first or the last token of a pair's content that remains once the parentheses of every parenthesized
    /// expression inside the content are gone, as the first or the last of
    /// <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetTokensWithoutParentheses"/> with no
    /// decisions. The walk follows the first or the last child down the content; a nested pair on that path is passed
    /// over to its own content, and its result is taken from <paramref name="remainingTokens"/> when it was looked at
    /// before, so that every node on such a path is walked once for all the pairs above it.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="remainingTokens">The token already found for each pair, in the same direction; extended by this call</param>
    /// <param name="isFirst">Whether to get the first token; otherwise the last</param>
    /// <returns>The remaining token, or the default token when the content holds none</returns>
    internal static SyntaxToken GetRemainingToken(ParenthesizedExpressionSyntax parenthesizedExpression, Dictionary<ParenthesizedExpressionSyntax, SyntaxToken> remainingTokens, bool isFirst)
    {
        var walkedExpressions = new List<ParenthesizedExpressionSyntax>();
        var remainingToken = default(SyntaxToken);
        SyntaxNode node = parenthesizedExpression;

        while (true)
        {
            if (node is ParenthesizedExpressionSyntax nestedExpression)
            {
                if (remainingTokens.TryGetValue(nestedExpression, out remainingToken))
                {
                    break;
                }

                walkedExpressions.Add(nestedExpression);
                node = nestedExpression.Expression;

                continue;
            }

            var children = node.ChildNodesAndTokens();

            if (children.Count == 0)
            {
                return GetRemainingTokensOneByOne(parenthesizedExpression, walkedExpressions, remainingTokens, isFirst);
            }

            var child = isFirst
                            ? children.First()
                            : children.Last();

            if (child.IsToken)
            {
                remainingToken = child.AsToken();

                break;
            }

            node = child.AsNode();
        }

        foreach (var walkedExpression in walkedExpressions)
        {
            remainingTokens[walkedExpression] = remainingToken;
        }

        return remainingToken;
    }

    /// <summary>
    /// Determine whether removing the parentheses would separate a type argument list from the token that keeps it a
    /// type argument list. A type argument list is only read as one when the token after its <c>&gt;</c> is one the parser
    /// accepts there, as listed by <see cref="IsTypeArgumentListFollower"/>, or when one of its direct type arguments is
    /// a predefined, nullable, or array type; otherwise the angle brackets are read as relational operators.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="decisions">Decisions already taken for parenthesized expressions during the current evaluation</param>
    /// <returns><see langword="true"/> if the type argument list would lose its following token</returns>
    internal static bool WouldDetachTypeArgumentList(ParenthesizedExpressionSyntax parenthesizedExpression, Dictionary<ParenthesizedExpressionSyntax, bool> decisions)
    {
        if (IsTypeArgumentListFollower(SyntaxTokenNavigationUtilities.GetNextToken(parenthesizedExpression.CloseParenToken)))
        {
            return false;
        }

        var lastToken = parenthesizedExpression.Expression.GetLastToken();

        while (lastToken.Parent is ParenthesizedExpressionSyntax nestedExpression
               && lastToken == nestedExpression.CloseParenToken
               && RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.ShouldReport(nestedExpression, decisions))
        {
            lastToken = SyntaxTokenNavigationUtilities.GetPreviousToken(lastToken);
        }

        return lastToken.IsKind(SyntaxKind.GreaterThanToken)
               && lastToken.Parent is TypeArgumentListSyntax typeArgumentList
               && typeArgumentList.Arguments.Any(static typeArgument => typeArgument is PredefinedTypeSyntax
                                                                                     or NullableTypeSyntax
                                                                                     or ArrayTypeSyntax) == false;
    }

    /// <summary>
    /// Determine whether removing the parentheses of an argument could join it with neighboring arguments into one
    /// generic name, as <c>M((g &lt; a), (b &gt; (7)))</c> becomes <c>M(g&lt;a, b&gt;(7))</c> once both pairs are gone. This
    /// holds for the arguments of an argument list, a bracketed argument list, or an attribute argument list, and for the
    /// elements of a tuple. Within a span of an opening argument, type shaped arguments, and a closing argument, the
    /// closing argument keeps its pair: it is not reported whenever an opening argument precedes it, whatever the
    /// parentheses of the preceding arguments. The opening and the continuing arguments are not reported only when the
    /// closing argument has no parentheses that keep the span apart.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <returns><see langword="true"/> if the argument could become part of a generic name</returns>
    internal static bool WouldJoinTypeArgumentListAcrossArguments(ParenthesizedExpressionSyntax parenthesizedExpression)
    {
        if (parenthesizedExpression.Parent is not (ArgumentSyntax or AttributeArgumentSyntax)
            || GetArguments(parenthesizedExpression.Parent) is not { } arguments)
        {
            return false;
        }

        var argument = parenthesizedExpression.Parent;
        var index = IndexOf(arguments, argument);

        if (IsPrecededByOpeningArgument(arguments, index, out var precedingDeclarationEnd)
            && CanCloseTypeArgumentList(argument, precedingDeclarationEnd))
        {
            return true;
        }

        if (CanOpenTypeArgumentList(argument, out var declarationEnd) == false
            && (CanContinueTypeArgumentList(argument) == false
                || IsPrecededByOpeningArgument(arguments, index, out declarationEnd) == false))
        {
            return false;
        }

        for (var nextIndex = index + 1; nextIndex < arguments.Count; nextIndex++)
        {
            if (CanCloseTypeArgumentList(arguments[nextIndex], declarationEnd))
            {
                return GetArgumentExpression(arguments[nextIndex]) is not ParenthesizedExpressionSyntax;
            }

            if (CanContinueTypeArgumentList(arguments[nextIndex]) == false)
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// Determine whether the parentheses are an operand that a <c>&lt;</c> and a later <c>&gt;</c> of the same span could
    /// make part of a type argument list, as <c>F(a &lt; (b), (c) &gt; (d + 1))</c> becomes the generic invocation
    /// <c>F(a&lt;b, c&gt;(d + 1))</c> once both operand pairs are gone, although each pair can go alone. The check reads the
    /// cause only: the parentheses are, or start, the left or the right operand of a <c>&lt;</c> or the left operand of a
    /// <c>&gt;</c>, a <c>&lt;</c> stands in front of a <c>&gt;</c> in that operator's span, and the token directly behind
    /// that <c>&gt;</c> is one that keeps a type argument list and starts its right operand: <c>(</c>, <c>[</c>, <c>&amp;</c>,
    /// or <c>^</c>.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression</param>
    /// <param name="getJoiningOperatorPositions">
    /// Returns, for a <c>&lt;</c> or <c>&gt;</c> binary expression, the position of the latest <c>&gt;</c> of its operator's
    /// span that is followed by a joining token, or -1, and the position of the earliest <c>&lt;</c> of that span, or
    /// <see cref="int.MaxValue"/>; <see cref="RH3002OperatorSpanUtilities.GetPairsKeptByJoiningOperators"/> owns them
    /// </param>
    /// <returns><see langword="true"/> if a <c>&lt;</c> and a later <c>&gt;</c> could join around the parentheses</returns>
    internal static bool WouldJoinTypeArgumentListAcrossOperands(ParenthesizedExpressionSyntax parenthesizedExpression, Func<BinaryExpressionSyntax, (int LatestJoiningGreaterThan, int EarliestLessThan)> getJoiningOperatorPositions)
    {
        var openParenToken = parenthesizedExpression.OpenParenToken;
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(openParenToken);

        for (SyntaxNode node = parenthesizedExpression; node.Parent is ExpressionSyntax parent; node = parent)
        {
            if (parent is BinaryExpressionSyntax binaryExpression
                && CanBracketTypeArgumentList(binaryExpression, node))
            {
                var positions = getJoiningOperatorPositions(binaryExpression);
                var position = binaryExpression.OperatorToken.SpanStart;

                if (binaryExpression.IsKind(SyntaxKind.LessThanExpression)
                        ? positions.LatestJoiningGreaterThan > position
                        : positions.EarliestLessThan < position)
                {
                    return true;
                }
            }

            // Only an operand whose first token is the opening parenthesis is continued by the operators around it
            if (RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.StartsWithToken(parent, openParenToken, previousToken) == false)
            {
                break;
            }
        }

        return false;
    }

    /// <summary>
    /// Get the remaining token of every walked pair from its own tokens, for a walk of
    /// <see cref="GetRemainingToken"/> that reached a node without a child. A parsed expression holds no such node;
    /// should one occur, the remaining token lies beyond the walked path, and each pair reads it from its own content.
    /// </summary>
    /// <param name="parenthesizedExpression">Parenthesized expression the walk started at</param>
    /// <param name="walkedExpressions">The pairs the walk passed over, starting with <paramref name="parenthesizedExpression"/></param>
    /// <param name="remainingTokens">The token already found for each pair, in the same direction; extended by this call</param>
    /// <param name="isFirst">Whether to get the first token; otherwise the last</param>
    /// <returns>The remaining token of <paramref name="parenthesizedExpression"/></returns>
    private static SyntaxToken GetRemainingTokensOneByOne(ParenthesizedExpressionSyntax parenthesizedExpression, List<ParenthesizedExpressionSyntax> walkedExpressions, Dictionary<ParenthesizedExpressionSyntax, SyntaxToken> remainingTokens, bool isFirst)
    {
        foreach (var walkedExpression in walkedExpressions)
        {
            var tokens = RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetTokensWithoutParentheses(walkedExpression.Expression, null);

            remainingTokens[walkedExpression] = isFirst
                                                    ? tokens.FirstOrDefault()
                                                    : tokens.LastOrDefault();
        }

        return remainingTokens[parenthesizedExpression];
    }

    /// <summary>
    /// Determine whether an operator around an operand could be a bracket of a type argument list that holds the operand:
    /// a <c>&lt;</c> on either side of it, or a <c>&gt;</c> behind it that is followed by a joining token
    /// </summary>
    /// <param name="binaryExpression">Binary expression around the operand</param>
    /// <param name="operand">The operand, or the node that holds it</param>
    /// <returns><see langword="true"/> if the operator could be such a bracket</returns>
    private static bool CanBracketTypeArgumentList(BinaryExpressionSyntax binaryExpression, SyntaxNode operand)
    {
        return binaryExpression.IsKind(SyntaxKind.LessThanExpression)
               || (binaryExpression.IsKind(SyntaxKind.GreaterThanExpression)
                   && binaryExpression.Left == operand
                   && RH3002OperatorSpanUtilities.IsFollowedByJoiningToken(binaryExpression));
    }

    /// <summary>
    /// Determine whether an opening argument precedes an argument with only type shaped arguments between them
    /// </summary>
    /// <param name="arguments">Arguments of the list</param>
    /// <param name="index">Position of the argument</param>
    /// <param name="declarationEnd">The predicate of the opening argument for the token kind that may follow its declared identifier</param>
    /// <returns><see langword="true"/> if such an opening argument precedes the argument</returns>
    private static bool IsPrecededByOpeningArgument(IReadOnlyList<SyntaxNode> arguments, int index, out Func<SyntaxKind, bool> declarationEnd)
    {
        declarationEnd = null;

        for (var previousIndex = index - 1; previousIndex >= 0; previousIndex--)
        {
            if (CanOpenTypeArgumentList(arguments[previousIndex], out declarationEnd))
            {
                return true;
            }

            if (CanContinueTypeArgumentList(arguments[previousIndex]) == false)
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// Get the arguments of the argument list, the attribute argument list, or the tuple an argument belongs to
    /// </summary>
    /// <param name="argument">Argument or attribute argument</param>
    /// <returns>The arguments, or <see langword="null"/> when the argument belongs to none of them</returns>
    private static IReadOnlyList<SyntaxNode> GetArguments(SyntaxNode argument)
    {
        return argument.Parent switch
               {
                   BaseArgumentListSyntax argumentList => argumentList.Arguments,
                   TupleExpressionSyntax tupleExpression => tupleExpression.Arguments,
                   AttributeArgumentListSyntax attributeArgumentList => attributeArgumentList.Arguments,
                   _ => null
               };
    }

    /// <summary>
    /// Get the position of an argument in its list
    /// </summary>
    /// <param name="arguments">Arguments of the list</param>
    /// <param name="argument">Argument</param>
    /// <returns>The position of the argument</returns>
    private static int IndexOf(IReadOnlyList<SyntaxNode> arguments, SyntaxNode argument)
    {
        for (var index = 0; index < arguments.Count; index++)
        {
            if (arguments[index] == argument)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>
    /// Get the expression of an argument or an attribute argument
    /// </summary>
    /// <param name="argument">Argument or attribute argument</param>
    /// <returns>The expression</returns>
    private static ExpressionSyntax GetArgumentExpression(SyntaxNode argument)
    {
        return argument is AttributeArgumentSyntax attributeArgument
                   ? attributeArgument.Expression
                   : ((ArgumentSyntax)argument).Expression;
    }

    /// <summary>
    /// Determine whether an argument is positional: without a name and, for an argument, without <see langword="ref"/>,
    /// <see langword="out"/>, or <see langword="in"/>
    /// </summary>
    /// <param name="argument">Argument or attribute argument</param>
    /// <returns><see langword="true"/> if the argument is positional</returns>
    private static bool IsPositionalArgument(SyntaxNode argument)
    {
        return argument switch
               {
                   ArgumentSyntax plainArgument => plainArgument.NameColon == null && plainArgument.RefKindKeyword.IsKind(SyntaxKind.None),
                   AttributeArgumentSyntax attributeArgument => attributeArgument.NameColon == null && attributeArgument.NameEquals == null,
                   _ => false
               };
    }

    /// <summary>
    /// Scan a type at a position of a token list, the way the parser scans a type when it decides between a type and an
    /// expression: a name, a predefined type, or a tuple of at least two types
    /// </summary>
    /// <param name="kindAt">Reader for the token kinds</param>
    /// <param name="index">Position of the first token of the type</param>
    /// <returns>The position after the type, or <c>-1</c> if the tokens do not start with a type</returns>
    private static int ScanType(Func<int, SyntaxKind> kindAt, int index)
    {
        if (SyntaxFacts.IsPredefinedType(kindAt(index)))
        {
            return index + 1;
        }

        if (kindAt(index) != SyntaxKind.OpenParenToken)
        {
            return ScanName(kindAt, index);
        }

        var elementCount = 0;

        do
        {
            index = ScanType(kindAt, index + 1);

            if (index < 0)
            {
                return -1;
            }

            elementCount++;
        }
        while (kindAt(index) == SyntaxKind.CommaToken);

        return elementCount > 1 && kindAt(index) == SyntaxKind.CloseParenToken
                   ? index + 1
                   : -1;
    }

    /// <summary>
    /// Scan a type argument list at a position of a token list. A type argument may carry nullable, pointer, and array
    /// suffixes.
    /// </summary>
    /// <param name="kindAt">Reader for the token kinds</param>
    /// <param name="index">Position of the <c>&lt;</c> token</param>
    /// <returns>The position after the closing <c>&gt;</c>, or <c>-1</c> if no type argument list starts there</returns>
    private static int ScanTypeArgumentList(Func<int, SyntaxKind> kindAt, int index)
    {
        do
        {
            index = ScanType(kindAt, index + 1);

            if (index < 0)
            {
                return -1;
            }

            index = ScanTypeArgumentSuffixes(kindAt, index);

            if (index < 0)
            {
                return -1;
            }
        }
        while (kindAt(index) == SyntaxKind.CommaToken);

        return kindAt(index) == SyntaxKind.GreaterThanToken
                   ? index + 1
                   : -1;
    }

    /// <summary>
    /// Scan the nullable, pointer, and array suffixes of a type argument at a position of a token list
    /// </summary>
    /// <param name="kindAt">Reader for the token kinds</param>
    /// <param name="index">Position behind the type of the type argument</param>
    /// <returns>The position after the suffixes, or <c>-1</c> if an array suffix is not closed</returns>
    private static int ScanTypeArgumentSuffixes(Func<int, SyntaxKind> kindAt, int index)
    {
        while (kindAt(index) is SyntaxKind.QuestionToken or SyntaxKind.AsteriskToken or SyntaxKind.OpenBracketToken)
        {
            if (kindAt(index) == SyntaxKind.OpenBracketToken)
            {
                index++;

                while (kindAt(index) == SyntaxKind.CommaToken)
                {
                    index++;
                }

                if (kindAt(index) != SyntaxKind.CloseBracketToken)
                {
                    return -1;
                }
            }

            index++;
        }

        return index;
    }

    /// <summary>
    /// Determine whether the token keeps a preceding type argument list a type argument list. Besides the tokens the
    /// language specification lists, the parser accepts the relational operators, <see langword="is"/>,
    /// <see langword="as"/>, an opening brace, and <c>=&gt;</c>.
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token follows a type argument list</returns>
    private static bool IsTypeArgumentListFollower(SyntaxToken token)
    {
        return token.Kind() is SyntaxKind.OpenParenToken
                            or SyntaxKind.CloseParenToken
                            or SyntaxKind.CloseBracketToken
                            or SyntaxKind.CloseBraceToken
                            or SyntaxKind.ColonToken
                            or SyntaxKind.SemicolonToken
                            or SyntaxKind.CommaToken
                            or SyntaxKind.DotToken
                            or SyntaxKind.QuestionToken
                            or SyntaxKind.EqualsEqualsToken
                            or SyntaxKind.ExclamationEqualsToken
                            or SyntaxKind.BarToken
                            or SyntaxKind.CaretToken
                            or SyntaxKind.AmpersandAmpersandToken
                            or SyntaxKind.BarBarToken
                            or SyntaxKind.AmpersandToken
                            or SyntaxKind.OpenBracketToken
                            or SyntaxKind.LessThanToken
                            or SyntaxKind.LessThanEqualsToken
                            or SyntaxKind.GreaterThanEqualsToken
                            or SyntaxKind.IsKeyword
                            or SyntaxKind.AsKeyword
                            or SyntaxKind.OpenBraceToken
                            or SyntaxKind.EqualsGreaterThanToken;
    }

    /// <summary>
    /// Get the right operand an expression ends in, for expressions whose last part is an operand that a following token
    /// can continue
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <returns>The trailing operand, or <see langword="null"/> if the expression ends in a closing token</returns>
    private static ExpressionSyntax GetTrailingOperand(ExpressionSyntax expressionSyntax)
    {
        return expressionSyntax switch
               {
                   BinaryExpressionSyntax binaryExpression => binaryExpression.Right,
                   ConditionalExpressionSyntax conditionalExpression => conditionalExpression.WhenFalse,
                   AssignmentExpressionSyntax assignmentExpression => assignmentExpression.Right,
                   PrefixUnaryExpressionSyntax prefixUnaryExpression => prefixUnaryExpression.Operand,
                   CastExpressionSyntax castExpression => castExpression.Expression,
                   AwaitExpressionSyntax awaitExpression => awaitExpression.Expression,
                   ThrowExpressionSyntax throwExpression => throwExpression.Expression,
                   RefExpressionSyntax refExpression => refExpression.Expression,
                   RangeExpressionSyntax rangeExpression => rangeExpression.RightOperand,
                   LambdaExpressionSyntax lambdaExpression => lambdaExpression.ExpressionBody,
                   _ => null
               };
    }

    /// <summary>
    /// Get the left operand an expression starts with, for expressions whose first part is an operand that a preceding
    /// token can continue
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <returns>The leading operand, or <see langword="null"/> if the expression starts with an opening token</returns>
    private static ExpressionSyntax GetLeadingOperand(ExpressionSyntax expressionSyntax)
    {
        return expressionSyntax switch
               {
                   BinaryExpressionSyntax binaryExpression => binaryExpression.Left,
                   ConditionalExpressionSyntax conditionalExpression => conditionalExpression.Condition,
                   AssignmentExpressionSyntax assignmentExpression => assignmentExpression.Left,
                   PostfixUnaryExpressionSyntax postfixUnaryExpression => postfixUnaryExpression.Operand,
                   IsPatternExpressionSyntax isPatternExpression => isPatternExpression.Expression,
                   SwitchExpressionSyntax switchExpression => switchExpression.GoverningExpression,
                   WithExpressionSyntax withExpression => withExpression.Expression,
                   RangeExpressionSyntax rangeExpression => rangeExpression.LeftOperand,
                   _ => null
               };
    }

    /// <summary>
    /// Determine whether the argument, once its parentheses are gone, ends in <c>name &lt; type</c>, so that it can open a
    /// type argument list that a following argument closes
    /// </summary>
    /// <param name="argument">Argument or attribute argument</param>
    /// <param name="declarationEnd">
    /// When the name stands where the parser also reads a declaration, a predicate for the token kind that may follow an
    /// identifier after the type argument list so that the identifier is read as the declared variable; otherwise
    /// <see langword="null"/>
    /// </param>
    /// <returns><see langword="true"/> if the argument can open a type argument list</returns>
    private static bool CanOpenTypeArgumentList(SyntaxNode argument, out Func<SyntaxKind, bool> declarationEnd)
    {
        var unparenthesizedExpression = RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetUnparenthesizedExpression(GetArgumentExpression(argument));

        for (var expression = unparenthesizedExpression; expression != null; expression = GetTrailingOperand(expression))
        {
            if (expression is BinaryExpressionSyntax binaryExpression
                && binaryExpression.IsKind(SyntaxKind.LessThanExpression)
                && binaryExpression.Left.GetLastToken().IsKind(SyntaxKind.IdentifierToken)
                && IsTypeShaped(binaryExpression.Right))
            {
                declarationEnd = GetDeclarationEnd(argument, unparenthesizedExpression, binaryExpression.Left.GetLastToken());

                return true;
            }
        }

        declarationEnd = null;

        return false;
    }

    /// <summary>
    /// Determine whether the name ending in the given identifier could be read as a type and stands where the parser
    /// reads a declaration when a type is followed by an identifier, and which token has to follow that identifier there: after <see langword="is"/> or
    /// a pattern combinator and after <see langword="out"/>, the identifier alone is enough; at the start of a tuple
    /// element, it has to end the element, and the first element of a tuple has to be followed by another one.
    /// </summary>
    /// <param name="argument">Argument or attribute argument containing the name</param>
    /// <param name="unparenthesizedExpression">Expression of the argument without its parentheses</param>
    /// <param name="lastNameToken">Last identifier of the name</param>
    /// <returns>
    /// A predicate for the token kind that may follow the declared identifier, or <see langword="null"/> if the
    /// name does not stand at the start of a declaration
    /// </returns>
    private static Func<SyntaxKind, bool> GetDeclarationEnd(SyntaxNode argument, ExpressionSyntax unparenthesizedExpression, SyntaxToken lastNameToken)
    {
        var name = GetWholeName(lastNameToken.Parent);

        // Only a name that could be read as a type starts a declaration; a qualifier such as this, an invocation, or an
        // element access keeps the angle brackets relational operators
        if (name == null
            || IsTypeShaped(name) == false)
        {
            return null;
        }

        var firstNameToken = name.GetFirstToken();

        if (SyntaxTokenNavigationUtilities.GetPreviousToken(firstNameToken).Kind() is SyntaxKind.IsKeyword or SyntaxKind.OutKeyword or SyntaxKind.NotKeyword or SyntaxKind.AndKeyword or SyntaxKind.OrKeyword)
        {
            return static _ => true;
        }

        if (firstNameToken != unparenthesizedExpression.GetFirstToken())
        {
            return null;
        }

        if (argument is ArgumentSyntax outArgument
            && outArgument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword))
        {
            return static _ => true;
        }

        if (argument.Parent is TupleExpressionSyntax tupleExpression)
        {
            return tupleExpression.Arguments[0] == argument
                       ? static kind => kind == SyntaxKind.CommaToken
                       : static kind => kind is SyntaxKind.CommaToken or SyntaxKind.CloseParenToken;
        }

        return null;
    }

    /// <summary>
    /// Get the whole name a name is the last part of: the member access, qualified name, or alias qualified name whose
    /// right part it is, repeated outwards
    /// </summary>
    /// <param name="name">Name, or <see langword="null"/></param>
    /// <returns>The whole name, or <see langword="null"/> when <paramref name="name"/> is <see langword="null"/></returns>
    private static SyntaxNode GetWholeName(SyntaxNode name)
    {
        while ((name?.Parent is MemberAccessExpressionSyntax memberAccessExpression && memberAccessExpression.Name == name)
               || (name?.Parent is QualifiedNameSyntax qualifiedName && qualifiedName.Right == name)
               || (name?.Parent is AliasQualifiedNameSyntax aliasQualifiedName && aliasQualifiedName.Name == name))
        {
            name = name.Parent;
        }

        return name;
    }

    /// <summary>
    /// Determine whether the argument, once its parentheses are gone, can continue a type argument list that a preceding
    /// argument opened: a positional type shaped argument
    /// </summary>
    /// <param name="argument">Argument or attribute argument</param>
    /// <returns><see langword="true"/> if the argument can continue a type argument list</returns>
    private static bool CanContinueTypeArgumentList(SyntaxNode argument)
    {
        return IsPositionalArgument(argument)
               && IsTypeShaped(GetArgumentExpression(argument));
    }

    /// <summary>
    /// Get the token following a token once the parentheses ending right after it are gone
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The first following token that is not the closing parenthesis of a parenthesized expression</returns>
    private static SyntaxToken GetTokenAfterParentheses(SyntaxToken token)
    {
        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(token);

        while (nextToken.IsKind(SyntaxKind.CloseParenToken)
               && nextToken.Parent is ParenthesizedExpressionSyntax)
        {
            nextToken = SyntaxTokenNavigationUtilities.GetNextToken(nextToken);
        }

        return nextToken;
    }

    /// <summary>
    /// Determine whether the argument, once its parentheses are gone, starts with <c>type &gt;</c> followed by a token
    /// that both keeps a type argument list and starts an operand, or by an identifier that ends a declaration the
    /// opening argument starts, so that it closes a type argument list that a preceding argument opened
    /// </summary>
    /// <param name="argument">Argument or attribute argument</param>
    /// <param name="declarationEnd">
    /// The predicate the opening argument provides when it stands where the parser reads a declaration, so that an
    /// identifier followed by an accepted token also closes the type argument list; otherwise <see langword="null"/>
    /// </param>
    /// <returns><see langword="true"/> if the argument can close a type argument list</returns>
    private static bool CanCloseTypeArgumentList(SyntaxNode argument, Func<SyntaxKind, bool> declarationEnd)
    {
        if (IsPositionalArgument(argument) == false)
        {
            return false;
        }

        for (var expression = RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetUnparenthesizedExpression(GetArgumentExpression(argument)); expression != null; expression = GetLeadingOperand(expression))
        {
            if (expression is BinaryExpressionSyntax binaryExpression
                && binaryExpression.IsKind(SyntaxKind.GreaterThanExpression)
                && IsTypeShaped(binaryExpression.Left))
            {
                var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(binaryExpression.OperatorToken);

                if (RH3002OperatorSpanUtilities.IsFollowedByJoiningToken(binaryExpression)
                    || (declarationEnd != null
                        && nextToken.IsKind(SyntaxKind.IdentifierToken)
                        && declarationEnd(GetTokenAfterParentheses(nextToken).Kind())))
                {
                    return true;
                }
            }
        }

        return false;
    }

    #endregion // Methods
}