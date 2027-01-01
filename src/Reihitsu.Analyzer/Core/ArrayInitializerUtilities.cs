using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Shared reading of array initializers and their rows, for the RH5310 analyzer and its code fix
/// </summary>
internal static class ArrayInitializerUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a node is a row of a multi-dimensional array: an array initializer that is an element of another one
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is a row</returns>
    internal static bool IsRow(SyntaxNode node)
    {
        return node.IsKind(SyntaxKind.ArrayInitializerExpression)
               && node.Parent.IsKind(SyntaxKind.ArrayInitializerExpression);
    }

    /// <summary>
    /// Determines whether an array initializer spans several lines, as the code is written: whether its closing brace stands
    /// on a later line than its opening brace (RH5310-003). In the place of a missing brace stands the token behind it, so an
    /// initializer without its closing brace also spans several lines when its line ends before the next token (RH5310-007)
    /// </summary>
    /// <param name="initializer">Array initializer</param>
    /// <returns><see langword="true"/> if the initializer spans several lines</returns>
    internal static bool SpansSeveralLines(InitializerExpressionSyntax initializer)
    {
        return GetBraceLine(initializer.OpenBraceToken) != GetBraceLine(initializer.CloseBraceToken);
    }

    /// <summary>
    /// Gets the line of a brace or, when the brace is missing, of the token with text behind it. Behind the last token with
    /// text, that is the line the file ends on
    /// </summary>
    /// <param name="brace">Opening or closing brace</param>
    /// <returns>The 0-based line number</returns>
    private static int GetBraceLine(SyntaxToken brace)
    {
        if (brace.IsMissing == false)
        {
            return SyntaxTokenPositionUtilities.GetLine(brace);
        }

        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(brace);

        return nextToken.IsKind(SyntaxKind.None)
                   ? brace.SyntaxTree.GetLineSpan(new TextSpan(brace.SyntaxTree.Length, 0)).StartLinePosition.Line
                   : SyntaxTokenPositionUtilities.GetLine(nextToken);
    }

    #endregion // Methods
}