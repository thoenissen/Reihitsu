using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Joins the <c>;</c> that ends a declaration or a directive onto the line of the token in front of it, removing the line
/// breaks and blank lines of the gap (FMT-BREAK-009)
/// </summary>
/// <remarks>
/// <see cref="JoinedGapUtilities.GetGap"/> states which <c>;</c> ends a declaration or a directive, and the precheck reads the
/// same statement, so every <c>;</c> this rewriter joins is one whose comment the precheck refuses (FMT-UNSUP-004,
/// FMT-UNSUP-017): the <c>;</c> of a using directive, an extern alias directive, a file-scoped namespace's head, a field, an
/// event field, a delegate, a property or an indexer behind its initializer or its expression body, a method, a constructor, a
/// finalizer, an operator, or a conversion operator without a body or with an expression body the formatter keeps, an accessor,
/// and a type declared with a <c>;</c>. It is the one owner of the gap in front of an accessor's <c>;</c>, in an accessor list
/// on one line and in one over several lines alike, and runs before the accessor-list layout, so that layout is decided on the
/// joined lines (FMT-BREAK-024). A directive or disabled text in the gap is supported, so the join is refused across it
/// (FMT-BREAK-001), and the <c>;</c> keeps its line below it. A gap is joined only when the root holds both of its tokens. A
/// join writes the minimal separator (<see cref="LineBreakTriviaUtilities.CreateJoinSeparator"/>)
/// </remarks>
internal sealed class DeclarationSemicolonLineBreakRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public DeclarationSemicolonLineBreakRewriter(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Selects the gaps that are joined, in text order: a line break separates the token in front of the gap from a <c>;</c>
    /// that ends a declaration or a directive, both tokens lie inside the root, and no directive or disabled text stands in
    /// the gap
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The gaps to join, each given by the token in front of it and the <c>;</c> behind it</returns>
    private IEnumerable<(SyntaxToken PreviousToken, SyntaxToken Token)> SelectJoinableGaps(SyntaxNode root)
    {
        SyntaxToken previousToken = default;

        foreach (var token in root.DescendantTokens())
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (token.Span.IsEmpty)
            {
                continue;
            }

            if (previousToken != default
                && token.IsKind(SyntaxKind.SemicolonToken)
                && JoinedGapUtilities.GetGap(previousToken, token) is JoinedGap.DeclarationSemicolon or JoinedGap.ExpressionBodySemicolon
                && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token)
                && LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false)
            {
                yield return (previousToken, token);
            }

            previousToken = token;
        }
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return node == null
                   ? null
                   : LineBreakTriviaUtilities.JoinGaps(node, SelectJoinableGaps(node));
    }

    #endregion // CSharpSyntaxVisitor
}