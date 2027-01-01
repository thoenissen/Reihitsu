using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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
    /// on a later line than its opening brace (RH5310-003)
    /// </summary>
    /// <param name="initializer">Array initializer</param>
    /// <returns><see langword="true"/> if the initializer spans several lines</returns>
    internal static bool SpansSeveralLines(InitializerExpressionSyntax initializer)
    {
        return SyntaxTokenPositionUtilities.GetLine(initializer.OpenBraceToken) != SyntaxTokenPositionUtilities.GetLine(initializer.CloseBraceToken);
    }

    #endregion // Methods
}