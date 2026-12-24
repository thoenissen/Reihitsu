using Microsoft.CodeAnalysis;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.DocumentationComments;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;
using Reihitsu.Formatter.Pipeline.UsingDirectives.Rewriter;

namespace Reihitsu.Formatter.Pipeline.UsingDirectives;

/// <summary>
/// Reorders using directives into canonical groups and places every directive on its own line before
/// whitespace phases run. A block that cannot be reordered safely keeps its order and only has
/// directives that share a line separated
/// </summary>
internal sealed class UsingDirectiveOrderingPhase : IFormattingPhase
{
    #region Methods

    /// <summary>
    /// Organizes the using block of one scope where it stands in its document and changes nothing else of the document
    /// (FMT-PIPE-030). The text of every comment stays as written. Run by
    /// <see cref="ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync"/>
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="scope">The compilation unit or namespace that holds the block</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The root with the block organized, or the root itself when the block does not change</returns>
    internal static SyntaxNode OrganizeScope(SyntaxNode root, SyntaxNode scope, FormattingContext context, CancellationToken cancellationToken)
    {
        // A comment behind the block's last directive that documents nothing belongs to that directive, although the parser
        // gives it to the token behind the block, so it is settled in the document before the block is replaced there
        var blockSpan = UsingDirectiveOrderingUtilities.GetUsings(scope).FullSpan;
        var scopeAnnotation = new SyntaxAnnotation();
        var settledRoot = KeptDocumentationComments.Settle(root.ReplaceNode(scope, scope.WithAdditionalAnnotations(scopeAnnotation)),
                                                           context,
                                                           token => token.FullSpan.Start < blockSpan.Start
                                                                    || token.FullSpan.Start > blockSpan.End,
                                                           cancellationToken);
        var settledScope = settledRoot.GetAnnotatedNodes(scopeAnnotation).Single();
        var organizedUsings = UsingDirectiveOrderingUtilities.GetUsings(Organize(settledScope, context, cancellationToken));

        if (organizedUsings.SequenceEqual(UsingDirectiveOrderingUtilities.GetUsings(settledScope)))
        {
            return root;
        }

        var organizedScope = UsingDirectiveOrderingUtilities.WithUsings(settledScope, organizedUsings).WithoutAnnotations(scopeAnnotation);

        return KeptDocumentationComments.Restore(settledRoot.ReplaceNode(settledScope, organizedScope));
    }

    /// <summary>
    /// Organizes the using directives of every scope below a node whose kept comments are settled
    /// (<see cref="KeptDocumentationComments.Settle"/>), so a comment that documents nothing trails and travels with its directive
    /// like an ordinary comment (FMT-USING-006)
    /// </summary>
    /// <param name="settledRoot">The node</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The node with its using directives organized</returns>
    private static SyntaxNode Organize(SyntaxNode settledRoot, FormattingContext context, CancellationToken cancellationToken)
    {
        return new UsingDirectiveOrderingRewriter(context.EndOfLine, cancellationToken).Visit(settledRoot);
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    /// <remarks>
    /// The text of a comment the phase puts on a line of its own above its directive is normalized by its owner in the same
    /// run (FMT-DOC-004)
    /// </remarks>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        var organizedRoot = KeptDocumentationComments.Rewrite(root,
                                                              context,
                                                              static _ => false,
                                                              settledRoot => Organize(settledRoot, context, cancellationToken),
                                                              cancellationToken);

        return ReferenceEquals(organizedRoot, root)
                   ? root
                   : DocumentationCommentFormattingPhase.NormalizeDocumentationText(organizedRoot, context, cancellationToken);
    }

    #endregion // IFormattingPhase
}