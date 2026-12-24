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

    /// <summary>
    /// Gets the first token the entry point writes back: the first token of the target inside its context, or the root's first
    /// token when the root is the target
    /// </summary>
    /// <param name="root">The root syntax node</param>
    /// <param name="context">The formatting context</param>
    /// <returns>The token, or <see langword="default"/> when the entry point writes back everything</returns>
    private static SyntaxToken GetFirstWrittenToken(SyntaxNode root, FormattingContext context)
    {
        if (context.TargetAnnotation != null)
        {
            return root.GetAnnotatedTokens(context.TargetAnnotation).FirstOrDefault();
        }

        return context.RootFirstTokenColumn.HasValue
                   ? root.GetFirstToken()
                   : default;
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    /// <remarks>
    /// A node-level entry point keeps the text in front of its target as it stands in the document. Spacing changed there
    /// would not reach the document, but the indentation phase would lay out the target's other lines as if it did, so the
    /// rewriter leaves that text alone (FMT-PIPE-010, FMT-PIPE-017)
    /// </remarks>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        return new HorizontalSpacingRewriter(GetFirstWrittenToken(root, context), cancellationToken).Visit(root);
    }

    #endregion // IFormattingPhase
}