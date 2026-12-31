using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The shape of the precheck for text the parser skips (FMT-UNSUP-027)
/// </summary>
internal sealed partial class PrecheckPhase
{
    #region Methods

    /// <summary>
    /// Finds the first text the parser skips in the leading or trailing trivia of a token of the node (FMT-UNSUP-027). The
    /// inside of a directive or a documentation comment is not looked at. The parser keeps each token it skips as a trivia of
    /// its own, so the trivia's span is that of the token
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <returns>The first such text, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindSkippedText(SyntaxNode node)
    {
        var skippedText = node.DescendantTrivia().FirstOrDefault(static trivia => trivia.IsKind(SyntaxKind.SkippedTokensTrivia));

        return skippedText == default ? null : skippedText;
    }

    #endregion // Methods
}