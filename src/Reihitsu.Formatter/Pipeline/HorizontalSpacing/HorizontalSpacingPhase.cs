using Microsoft.CodeAnalysis;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rewriter;
using Reihitsu.Formatter.Pipeline.HorizontalSpacing.Utilities;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing;

/// <summary>
/// Normalizes horizontal spacing between tokens on the same line.
/// Handles operator spacing, comma spacing, semicolons in for-loops,
/// keyword spacing, parenthesis spacing, and multiple consecutive spaces.
/// The spacing decision lives in <see cref="SpacingPolicy"/> and the trivia edit in
/// <see cref="TrailingWhitespaceWriter"/>; this phase only drives the rewriter
/// </summary>
internal sealed class HorizontalSpacingPhase : IFormattingPhase
{
    #region Methods

    /// <summary>
    /// Applies horizontal spacing rules to the given syntax tree
    /// </summary>
    /// <param name="root">The root syntax node</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree with normalized horizontal spacing</returns>
    public static SyntaxNode Execute(SyntaxNode root, CancellationToken cancellationToken)
    {
        return new HorizontalSpacingRewriter(default, cancellationToken).Visit(root);
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    /// <remarks>
    /// When the <paramref name="context"/> gives the root's first token its column in the document, the entry point writes the
    /// token's leading trivia back from there. A space inserted into that trivia would not reach the document, but the
    /// indentation phase would lay out the other lines as if it did, so a comment there gets none (FMT-PIPE-010)
    /// </remarks>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        var tokenWithKeptLeadingTrivia = context.RootFirstTokenColumn.HasValue
                                             ? root.GetFirstToken()
                                             : default;

        return new HorizontalSpacingRewriter(tokenWithKeptLeadingTrivia, cancellationToken).Visit(root);
    }

    #endregion // IFormattingPhase
}