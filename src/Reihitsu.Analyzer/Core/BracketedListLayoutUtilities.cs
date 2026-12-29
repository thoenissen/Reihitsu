using Microsoft.CodeAnalysis;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Shared layout check of the lists in square brackets, collection expressions (RH5305) and list patterns (RH5306)
/// </summary>
internal static class BracketedListLayoutUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a list is laid out correctly: its brackets stand on one line, or the closing bracket starts its
    /// line in the column of the opening one, every element starts its line one level deeper, and every comma stands on the
    /// line on which the element in front of it ends
    /// </summary>
    /// <typeparam name="TElement">Type of the elements</typeparam>
    /// <param name="openBracket">Opening bracket</param>
    /// <param name="elements">Elements and the commas between them</param>
    /// <param name="closeBracket">Closing bracket</param>
    /// <returns><see langword="true"/> if the list is laid out correctly</returns>
    internal static bool IsLaidOutCorrectly<TElement>(SyntaxToken openBracket, SeparatedSyntaxList<TElement> elements, SyntaxToken closeBracket)
        where TElement : SyntaxNode
    {
        if (SyntaxTokenPositionUtilities.GetLine(openBracket) == SyntaxTokenPositionUtilities.GetLine(closeBracket))
        {
            return true;
        }

        var bracketColumn = SyntaxTokenPositionUtilities.GetColumn(openBracket);
        var elementColumn = bracketColumn + SyntaxIndentationUtilities.IndentSize;

        return CommentPositionUtilities.StartsLineInColumn(closeBracket, bracketColumn)
               && elements.All(element => CommentPositionUtilities.StartsLineInColumn(element.GetFirstToken(), elementColumn))
               && elements.GetSeparators().Any(SyntaxTokenPositionUtilities.IsFirstOnLine) == false;
    }

    #endregion // Methods
}