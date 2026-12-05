using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space between the <c>in</c> of a <c>foreach</c> statement, an <c>await foreach</c> statement included, and the
/// token in front of it, whether that is the loop variable's name or the <c>)</c> that ends a deconstruction
/// (FMT-SPACE-029)
/// </summary>
internal sealed class ForEachInSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (right.IsKind(SyntaxKind.InKeyword)
            && right.Parent is CommonForEachStatementSyntax forEachStatement
            && right == forEachStatement.InKeyword)
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}