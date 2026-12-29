using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Aligns the block of a lambda or an anonymous method, wherever it stands, so that its opening brace stands under the anchor
/// token of the lambda or anonymous method, which <see cref="SyntaxTokenPositionUtilities.GetBlockAnchorToken"/> decides
/// (FMT-INDENT-028, FMT-INDENT-031)
/// </summary>
internal sealed class LambdaAlignmentContributor : ILayoutContributor
{
    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        if (node is not AnonymousFunctionExpressionSyntax { Block: { } block } anonymousFunction)
        {
            return;
        }

        // A block whose opening brace does not start its line, such as one that stays on the line of the lambda in an
        // interpolation that cannot hold a line break, has no line to move to the anchor
        if (LayoutComputer.IsFirstOnLine(block.OpenBraceToken) == false)
        {
            return;
        }

        var anchorToken = SyntaxTokenPositionUtilities.GetBlockAnchorToken(anonymousFunction);
        var anchorColumn = LayoutComputer.GetAdjustedColumn(anchorToken, model);

        if (model.TryGetLayoutColumn(LayoutComputer.GetLine(block.OpenBraceToken), out var currentColumn) == false)
        {
            return;
        }

        // The block is placed also when it already stands under its anchor (a delta of 0), so its lines in an
        // interpolation hole of a multi-line raw string keep the layout the shift confirms
        var delta = anchorColumn - currentColumn;
        var startLine = LayoutComputer.GetLine(block.OpenBraceToken);
        var endLine = LayoutComputer.GetLine(block.CloseBraceToken);

        model.ShiftRange(startLine, endLine, delta, "LambdaBlockBody", anchorToken);
    }

    #endregion // ILayoutContributor
}