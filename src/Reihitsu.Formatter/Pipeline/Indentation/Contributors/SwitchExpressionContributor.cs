using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Aligns switch expression braces to the column of the first token of the governing expression
/// and arms at +1 level
/// </summary>
internal sealed class SwitchExpressionContributor : ILayoutContributor
{
    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        if (node is not SwitchExpressionSyntax switchExpr)
        {
            return;
        }

        var anchorToken = switchExpr.GoverningExpression.GetFirstToken();
        var switchColumn = LayoutComputer.GetAdjustedColumn(anchorToken, model);

        LayoutComputer.SetIfFirstOnLine(switchExpr.OpenBraceToken, switchColumn, "SwitchExpression", model, anchorToken);
        LayoutComputer.SetIfFirstOnLine(switchExpr.CloseBraceToken, switchColumn, "SwitchExpression", model, anchorToken);

        var armColumn = switchColumn + FormattingContext.IndentSize;

        foreach (var arm in switchExpr.Arms)
        {
            var firstToken = arm.GetFirstToken();

            LayoutComputer.SetIfFirstOnLine(firstToken, armColumn, "SwitchExpression", model, anchorToken);
        }
    }

    #endregion // ILayoutContributor
}