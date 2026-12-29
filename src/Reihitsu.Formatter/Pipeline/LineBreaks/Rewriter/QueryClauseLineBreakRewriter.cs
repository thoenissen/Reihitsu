using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Extensions;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Starts a line at every clause of a query expression behind its first <c>from</c> clause (FMT-BREAK-104), except in an
/// interpolated string, where the gaps between two clauses stay as written (FMT-BREAK-106). It runs behind the join of the
/// <c>for</c> headers and the tuples (<see cref="JoinedConstructJoinRewriter"/>), so a query in one of them gets its line breaks
/// back without the author's blank lines, and in front of every rewriter that lays out a construct by whether something in it
/// spans several lines. The <c>into</c> of a query continuation is joined by <see cref="ContinuationJoinRewriter"/>
/// (FMT-BREAK-105), a rewriter of its own, because in a part a code fix keeps, one rewriter that removes the line break in front
/// of the <c>into</c> and writes one behind the continuation's name would count as moving it
/// (<see cref="Reihitsu.Formatter.Pipeline.Core.Utilities.KeptParts.KeepAfterLineBreakRewriter"/>)
/// </summary>
internal sealed class QueryClauseLineBreakRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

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
    /// <param name="cancellationToken">Cancellation token</param>
    public QueryClauseLineBreakRewriter(FormattingContext context, CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a node lies, at any depth, inside an interpolated string, where the gaps between the clauses of a query
    /// stay as written (FMT-BREAK-106). The nodes above the formatting root are read from the root's facts (FMT-PIPE-024)
    /// </summary>
    /// <param name="node">The node</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <returns><see langword="true"/> if the node lies inside an interpolated string</returns>
    internal static bool LiesInInterpolatedString(SyntaxNode node, RootConstructs rootConstruct)
    {
        while (node.Parent is { } parent)
        {
            if (parent is InterpolatedStringExpressionSyntax)
            {
                return true;
            }

            node = parent;
        }

        return rootConstruct.IsRootIn(node, RootConstructs.InterpolatedString);
    }

    /// <summary>
    /// Selects the first token of every clause of a query body
    /// </summary>
    /// <param name="body">The query body, which stands behind the query's first <c>from</c> clause or behind the name of a query continuation</param>
    /// <returns>The tokens</returns>
    private static IEnumerable<SyntaxToken> GetClauseStarts(QueryBodySyntax body)
    {
        return body.Clauses.Select(static clause => clause.GetFirstToken())
                           .Append(body.SelectOrGroup.GetFirstToken());
    }

    /// <summary>
    /// Ends the line in front of a clause, behind every comment in the gap. In a gap that a <c>for</c> header or a tuple joined, the
    /// space in front of the line break is the separator the join wrote, not the author's, so it goes with the join
    /// (FMT-BREAK-029, FMT-PIPE-027)
    /// </summary>
    /// <param name="previousToken">The last token in front of the clause</param>
    /// <param name="token">The first token of the clause</param>
    /// <param name="edits">The edited tokens, by original token; receives the edits of the gap</param>
    private void EndLineInFrontOfClause(SyntaxToken previousToken, SyntaxToken token, Dictionary<SyntaxToken, SyntaxToken> edits)
    {
        LineBreakTriviaUtilities.EndLineInGap(previousToken, token, _context.EndOfLine, false, edits);

        if (JoinedLineStarts.IsMarked(token))
        {
            var trailingTrivia = LineBreakTriviaUtilities.RemoveTrailingWhitespace(previousToken.TrailingTrivia);

            edits[previousToken] = edits[previousToken].WithTrailingTrivia(LineBreakTriviaUtilities.AppendEndOfLine(trailingTrivia,
                                                                                                                    _context.EndOfLine));
        }
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        if (node == null
            || LiesInInterpolatedString(node, _context.RootConstruct))
        {
            return node;
        }

        var edits = new Dictionary<SyntaxToken, SyntaxToken>();

        foreach (var token in node.DescendantNodesAndSelf(static child => child is not InterpolatedStringExpressionSyntax)
                                  .OfType<QueryBodySyntax>()
                                  .SelectMany(GetClauseStarts))
        {
            var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

            if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token) == false)
            {
                EndLineInFrontOfClause(previousToken, token, edits);
            }
        }

        return LineBreakTriviaUtilities.JoinGaps(node, [], edits);
    }

    #endregion // CSharpSyntaxVisitor
}