using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Aligns the parts of a <c>for</c> header on several lines under the first token behind its opening parenthesis: the token
/// behind each <c>;</c>, which is the next <c>;</c> or the closing parenthesis when the part is empty (FMT-INDENT-042)
/// </summary>
internal sealed class ForHeaderContributor : ILayoutContributor
{
    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        if (node is not ForStatementSyntax forStatement)
        {
            return;
        }

        var anchorToken = SyntaxTokenNavigationUtilities.GetNextToken(forStatement.OpenParenToken);
        var column = LayoutComputer.GetAdjustedColumn(anchorToken, model);

        LayoutComputer.SetIfFirstOnLine(SyntaxTokenNavigationUtilities.GetNextToken(forStatement.FirstSemicolonToken),
                                        column,
                                        "ForHeader",
                                        model,
                                        anchorToken);
        LayoutComputer.SetIfFirstOnLine(SyntaxTokenNavigationUtilities.GetNextToken(forStatement.SecondSemicolonToken),
                                        column,
                                        "ForHeader",
                                        model,
                                        anchorToken);
    }

    #endregion // ILayoutContributor
}