using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Joins the line breaks an author wrote inside the header of a <c>for</c> statement (FMT-BREAK-099) and inside a tuple
/// (FMT-BREAK-100), so the other rewriters lay out the code in it as if it had been written on one line. It runs in front of
/// them in two steps, each a rewriter of its own: the first ends the line behind the opening delimiter of a construct around
/// the tuple that counts the line breaks the second one removes (FMT-BREAK-063)
/// </summary>
internal sealed class JoinedConstructJoinRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// Whether the rewriter ends the lines the removed line breaks count for, instead of removing the line breaks
    /// </summary>
    private readonly bool _countsOnly;

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="countsOnly">Whether the rewriter ends the lines the removed line breaks count for, instead of removing the line breaks</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public JoinedConstructJoinRewriter(FormattingContext context, bool countsOnly, CancellationToken cancellationToken)
    {
        _context = context;
        _countsOnly = countsOnly;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Ends the line behind the opening delimiter of every construct for which one of the removed line breaks counts. The
    /// construct then spans several lines without them
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The rewritten node</returns>
    private SyntaxNode EndLinesBehindCountingTokens(SyntaxNode root)
    {
        var edits = new Dictionary<SyntaxToken, SyntaxToken>();

        foreach (var (_, _, countingToken) in JoinedConstructUtilities.GetJoinedGaps(root, _context.RootConstruct))
        {
            if (countingToken.IsKind(SyntaxKind.None)
                || edits.ContainsKey(countingToken))
            {
                continue;
            }

            edits[countingToken] = countingToken.WithTrailingTrivia(LineBreakTriviaUtilities.EndLineInFrontOf(countingToken,
                                                                                                              SyntaxTokenNavigationUtilities.GetNextToken(countingToken),
                                                                                                              _context.EndOfLine));
        }

        return LineBreakTriviaUtilities.JoinGaps(root, [], edits);
    }

    /// <summary>
    /// Removes the line breaks. A joined token keeps the whitespace in front of it as a mark, because another rewriter may start
    /// a line at the token again (<see cref="JoinedConstructLineBreakRewriter"/>)
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The rewritten node</returns>
    private SyntaxNode JoinGaps(SyntaxNode root)
    {
        var gaps = JoinedConstructUtilities.GetJoinedGaps(root, _context.RootConstruct)
                                           .Select(static gap => (gap.PreviousToken, gap.Token))
                                           .ToList();

        return LineBreakTriviaUtilities.JoinGaps(root,
                                                 gaps,
                                                 gaps.ToDictionary(static gap => gap.Token, static gap => JoinedLineStarts.Mark(gap.Token)));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        if (node == null)
        {
            return null;
        }

        return _countsOnly
                   ? EndLinesBehindCountingTokens(node)
                   : JoinGaps(node);
    }

    #endregion // CSharpSyntaxVisitor
}