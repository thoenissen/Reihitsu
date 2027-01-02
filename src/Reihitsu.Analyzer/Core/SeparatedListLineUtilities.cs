using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The two checks that together find a partly wrapped list for the rules that also report an element behind the last line of
/// a multi-line element and do not count a line break in the text of a comment: the arguments of an attribute (RH5127-001,
/// RH5127-002) and the constraints of a constraint clause (RH5129-001, RH5129-002).
/// <see cref="SyntaxNodeUtilities.IsPartlyWrapped{TNode}"/> is the reading of the other lists
/// </summary>
internal static class SeparatedListLineUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether two neighbouring elements share a line: no line break stands between the last token of one and the
    /// first token of the next
    /// </summary>
    /// <typeparam name="TElement">Type of the elements</typeparam>
    /// <param name="elements">Elements and the commas between them</param>
    /// <returns><see langword="true"/> if two neighbouring elements share a line; otherwise, <see langword="false"/></returns>
    internal static bool HasNeighboursOnOneLine<TElement>(SeparatedSyntaxList<TElement> elements)
        where TElement : SyntaxNode
    {
        for (var elementIndex = 1; elementIndex < elements.Count; elementIndex++)
        {
            if (IsSeparatedFromPrevious(elements, elementIndex) == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a line break stands between two elements or inside one, in a gap or in the text of a string
    /// </summary>
    /// <typeparam name="TElement">Type of the elements</typeparam>
    /// <param name="elements">Elements and the commas between them</param>
    /// <returns><see langword="true"/> if the elements are multi-line; otherwise, <see langword="false"/></returns>
    internal static bool IsMultiLine<TElement>(SeparatedSyntaxList<TElement> elements)
        where TElement : SyntaxNode
    {
        for (var elementIndex = 1; elementIndex < elements.Count; elementIndex++)
        {
            if (IsSeparatedFromPrevious(elements, elementIndex))
            {
                return true;
            }
        }

        return elements.Any(HoldsLineBreak);
    }

    /// <summary>
    /// Determines whether a line break stands between an element and the one in front of it, on either side of the comma
    /// </summary>
    /// <typeparam name="TElement">Type of the elements</typeparam>
    /// <param name="elements">Elements and the commas between them</param>
    /// <param name="elementIndex">Index of the element, which is not the first one</param>
    /// <returns><see langword="true"/> if a line break separates the two elements; otherwise, <see langword="false"/></returns>
    private static bool IsSeparatedFromPrevious<TElement>(SeparatedSyntaxList<TElement> elements, int elementIndex)
        where TElement : SyntaxNode
    {
        var comma = elements.GetSeparator(elementIndex - 1);

        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(elements[elementIndex - 1].GetLastToken(), comma)
               || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(comma, elements[elementIndex].GetFirstToken());
    }

    /// <summary>
    /// Determines whether a line break stands between the first and the last token of an element, in a gap or in the text of a
    /// string. A line break in the text of a delimited comment does not count
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if the element holds a line break; otherwise, <see langword="false"/></returns>
    private static bool HoldsLineBreak(SyntaxNode element)
    {
        if (SyntaxNodeUtilities.IsSingleLine(element))
        {
            return false;
        }

        SyntaxToken? previousToken = null;

        foreach (var token in element.DescendantTokens())
        {
            if ((previousToken != null && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken.Value, token))
                || SyntaxNodeUtilities.IsSingleLineSpan(element.SyntaxTree, token.Span) == false)
            {
                return true;
            }

            previousToken = token;
        }

        return false;
    }

    #endregion // Methods
}