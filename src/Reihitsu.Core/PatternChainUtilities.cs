using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of what the chain of a binary pattern is and what wraps it (FMT-BREAK-017). The formatter lays a wrapped
/// chain out by it, and the RH5309 analyzer reports the combinators of one by it (RH5309-004)
/// </summary>
public static class PatternChainUtilities
{
    #region Methods

    /// <summary>
    /// Gets the binary patterns of a pattern chain in text order: the pattern itself and every binary pattern that is its left or
    /// right operand, directly and not through a parenthesized pattern, and so on down (FMT-BREAK-017). A binary pattern that is
    /// the left operand of another one stands in front of it in the result
    /// </summary>
    /// <param name="pattern">The outermost binary pattern of the chain</param>
    /// <returns>The binary patterns of the chain</returns>
    public static List<BinaryPatternSyntax> GetChain(BinaryPatternSyntax pattern)
    {
        var chain = new List<BinaryPatternSyntax>();
        var pending = new Stack<BinaryPatternSyntax>();
        PatternSyntax current = pattern;

        // The parser builds a long chain without recursion, so its nesting has no limit the call stack could rely on
        while (current is BinaryPatternSyntax || pending.Count > 0)
        {
            while (current is BinaryPatternSyntax binary)
            {
                pending.Push(binary);
                current = binary.Left;
            }

            var next = pending.Pop();

            chain.Add(next);
            current = next.Right;
        }

        return chain;
    }

    /// <summary>
    /// Determines whether a line break stands next to one of the combinators of a chain: between the combinator and the last token
    /// of the pattern in front of it, or between the combinator and the first token of the pattern behind it. It is the first of
    /// the two causes that wrap a chain (FMT-BREAK-017)
    /// </summary>
    /// <param name="chain">The binary patterns of the chain (<see cref="GetChain"/>)</param>
    /// <returns><see langword="true"/> if a line break stands next to a combinator; otherwise, <see langword="false"/></returns>
    public static bool HasLineBreakNextToCombinator(List<BinaryPatternSyntax> chain)
    {
        return chain.Exists(static binary => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(binary.Left.GetLastToken(), binary.OperatorToken)
                                             || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(binary.OperatorToken, binary.Right.GetFirstToken()));
    }

    /// <summary>
    /// Determines whether an operand next to one of the combinators of a chain is a property, list, or parenthesized pattern that
    /// spans several lines, or a recursive pattern whose positional pattern clause does, each also behind one <c>not</c>. It is the
    /// second of the two causes that wrap a chain (FMT-BREAK-017)
    /// </summary>
    /// <param name="chain">The binary patterns of the chain (<see cref="GetChain"/>)</param>
    /// <param name="spansMultipleLines">Determines whether an opening and its closing delimiter stand on different lines</param>
    /// <returns><see langword="true"/> if such a pattern stands next to a combinator; otherwise, <see langword="false"/></returns>
    public static bool HasMultiLinePatternNextToCombinator(List<BinaryPatternSyntax> chain, Func<SyntaxToken, SyntaxToken, bool> spansMultipleLines)
    {
        // The operands of the combinators are exactly the patterns of the chain that are no binary pattern, and each of them
        // stands next to a combinator
        return chain.Exists(binary => IsMultiLineDelimitedPattern(binary.Left, spansMultipleLines)
                                      || IsMultiLineDelimitedPattern(binary.Right, spansMultipleLines));
    }

    /// <summary>
    /// Determines whether a pattern is a delimited pattern that wraps across multiple lines: a recursive pattern whose
    /// positional or property pattern clause spans several lines, or a list or parenthesized pattern that does
    /// (FMT-BREAK-017). One <c>not</c> in front of it is unwrapped first
    /// </summary>
    /// <param name="pattern">The pattern to inspect</param>
    /// <param name="spansMultipleLines">Determines whether an opening and its closing delimiter stand on different lines</param>
    /// <returns><see langword="true"/> if the pattern is a multi-line delimited pattern; otherwise, <see langword="false"/></returns>
    private static bool IsMultiLineDelimitedPattern(PatternSyntax pattern, Func<SyntaxToken, SyntaxToken, bool> spansMultipleLines)
    {
        if (pattern is UnaryPatternSyntax unary)
        {
            pattern = unary.Pattern;
        }

        return pattern switch
               {
                   RecursivePatternSyntax recursive => (recursive.PositionalPatternClause is { } positionalClause
                                                        && spansMultipleLines(positionalClause.OpenParenToken, positionalClause.CloseParenToken))
                                                       || (recursive.PropertyPatternClause is { } propertyClause
                                                           && spansMultipleLines(propertyClause.OpenBraceToken, propertyClause.CloseBraceToken)),
                   ListPatternSyntax list => spansMultipleLines(list.OpenBracketToken, list.CloseBracketToken),
                   ParenthesizedPatternSyntax parenthesized => spansMultipleLines(parenthesized.OpenParenToken, parenthesized.CloseParenToken),
                   _ => false
               };
    }

    #endregion // Methods
}