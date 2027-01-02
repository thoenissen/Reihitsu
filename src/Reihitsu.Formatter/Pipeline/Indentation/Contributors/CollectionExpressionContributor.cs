using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Indents collection expression elements +1 level from the opening bracket
/// and aligns the closing bracket to the opening bracket's column
/// </summary>
internal sealed class CollectionExpressionContributor : ILayoutContributor
{
    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        if (node is not CollectionExpressionSyntax collection)
        {
            return;
        }

        LayoutComputer.AlignDelimitedList(collection.OpenBracketToken,
                                          collection.CloseBracketToken,
                                          collection.Elements,
                                          "CollectionExpression",
                                          model);
    }

    #endregion // ILayoutContributor
}