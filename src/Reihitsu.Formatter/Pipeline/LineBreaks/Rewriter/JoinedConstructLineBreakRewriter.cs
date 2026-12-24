using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.Core.WidthWrap;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Gives the header of a <c>for</c> statement one part per line (FMT-BREAK-099) and a tuple one element per line
/// (FMT-BREAK-100) when the other rewriters leave it on several lines, or when the wrap by width broke the header. It runs
/// behind them; the authored line breaks are gone by then (<see cref="JoinedConstructJoinRewriter"/>), so one that is left is one
/// the code needs. A step of its own in front of it gives every break point inside the header that holds such a line break its whole
/// multi-line form (FMT-BREAK-099); it runs behind the rewriters that write these line breaks and in front of the one that places the
/// braces of a stacked array initializer
/// </summary>
internal sealed class JoinedConstructLineBreakRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// Whether the rewriter stacks the constructs in a header, instead of ending the lines of the headers and the tuples
    /// </summary>
    private readonly bool _stacksOnly;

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
    /// <param name="stacksOnly">Whether the rewriter stacks the constructs in a header, instead of ending the lines of the headers and the tuples</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public JoinedConstructLineBreakRewriter(FormattingContext context, bool stacksOnly, CancellationToken cancellationToken)
    {
        _context = context;
        _stacksOnly = stacksOnly;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the tokens of a construct behind which a line ends in its layout on several lines
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The tokens; none when the node is no such construct or stays on one line</returns>
    private static IEnumerable<SyntaxToken> GetTokensThatEndLines(SyntaxNode node)
    {
        return node switch
               {
                   ForStatementSyntax forStatement when WidthWrapMarks.IsMarked(forStatement)
                                                        || LineBreakTriviaUtilities.SpansMultipleLines(forStatement.ForKeyword,
                                                                                                       forStatement.CloseParenToken) => [
                                                                                                                                            forStatement.FirstSemicolonToken,
                                                                                                                                            forStatement.SecondSemicolonToken
                                                                                                                                        ],
                   TupleExpressionSyntax tuple when LineBreakTriviaUtilities.SpansMultipleLines(tuple.OpenParenToken,
                                                                                                tuple.CloseParenToken) => tuple.Arguments.GetSeparators(),
                   TupleTypeSyntax tupleType when LineBreakTriviaUtilities.SpansMultipleLines(tupleType.OpenParenToken,
                                                                                              tupleType.CloseParenToken) => tupleType.Elements.GetSeparators(),
                   ParenthesizedVariableDesignationSyntax designation when LineBreakTriviaUtilities.SpansMultipleLines(designation.OpenParenToken,
                                                                                                                       designation.CloseParenToken) => designation.Variables.GetSeparators(),
                   _ => []
               };
    }

    /// <summary>
    /// Determines whether two positions stand on one line
    /// </summary>
    /// <param name="first">The first position</param>
    /// <param name="last">The last position</param>
    /// <param name="lines">The lines of the text</param>
    /// <returns><see langword="true"/> if they do</returns>
    private static bool StandOnOneLine(int first, int last, TextLineCollection lines)
    {
        return last < lines.GetLineFromPosition(first).EndIncludingLineBreak;
    }

    /// <summary>
    /// Gets the gaps in which a line has to break, because the construct they belong to stands in the header of a <c>for</c>
    /// statement and cannot stand on one line. The code between braces in a header and an attribute (FMT-BREAK-084) hold no such
    /// gap
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The gaps, none of which holds a line break</returns>
    private IEnumerable<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfStackedConstructs(SyntaxNode root)
    {
        var gaps = new List<(SyntaxToken Left, SyntaxToken Right)>();
        var pending = new Stack<(SyntaxNode Node, WidthConstructSurroundings Surroundings)>(root.DescendantNodesAndSelf()
                                                                                                .OfType<ForStatementSyntax>()
                                                                                                .Select(static node => ((SyntaxNode)node, default(WidthConstructSurroundings))));
        var rootSurroundings = WidthConstructSurroundings.OfRoot(_context.RootConstruct);

        if (rootSurroundings.IsInForHeader)
        {
            pending.Push((root, rootSurroundings));
        }

        var lines = pending.Count > 0 ? root.GetText().Lines : null;

        while (pending.Count > 0)
        {
            var (node, surroundings) = pending.Pop();

            if (surroundings.IsInForHeader)
            {
                if (StandOnOneLine(node.SpanStart, node.Span.End - 1, lines))
                {
                    continue;
                }

                gaps.AddRange(GetGapsOfStackedConstruct(root, node, surroundings, lines));
            }

            var inside = surroundings.Inside(node);

            foreach (var child in node.ChildNodes()
                                      .Where(static child => child is not AttributeListSyntax)
                                      .Select(child => (child, inside.Enter(child)))
                                      .Where(static child => child.Item2.IsInForHeader))
            {
                pending.Push(child);
            }
        }

        return gaps;
    }

    /// <summary>
    /// Gets the unbroken gaps of the break point of the wrap by width a node in a header forms, when the last token of the break point
    /// starts on a later line than its first one
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <param name="node">The node in the header</param>
    /// <param name="surroundings">The code the node stands in</param>
    /// <param name="lines">The lines of the text</param>
    /// <returns>The gaps; none when the node forms no break point or its tokens all start on one line</returns>
    private IReadOnlyList<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfStackedConstruct(SyntaxNode root,
                                                                                           SyntaxNode node,
                                                                                           WidthConstructSurroundings surroundings,
                                                                                           TextLineCollection lines)
    {
        return WidthConstruct.Create(node, surroundings, FluentChain.IsOutermostChainNode(node, _context.RootChainBoundary)) is { } construct
               && StandOnOneLine(construct.Span.Start, root.FindToken(construct.Span.End - 1).SpanStart, lines) == false
                   ? construct.UnbrokenGaps
                   : [];
    }

    /// <summary>
    /// Ends the line in front of every gap of the constructs that are stacked
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The rewritten node, or the original node when nothing changed</returns>
    private SyntaxNode StackConstructs(SyntaxNode root)
    {
        var edits = new Dictionary<SyntaxToken, SyntaxToken>();

        foreach (var (left, right) in GetGapsOfStackedConstructs(root))
        {
            LineBreakTriviaUtilities.EndLineInGap(left, right, _context.EndOfLine, false, edits);
        }

        return LineBreakTriviaUtilities.JoinGaps(root, [], edits);
    }

    /// <summary>
    /// Ends the lines of every such construct, and removes the marks of the tokens the join put behind other code
    /// </summary>
    /// <param name="root">The node to rewrite</param>
    /// <returns>The rewritten node, or the original node when nothing changed</returns>
    private SyntaxNode EndLines(SyntaxNode root)
    {
        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();
        var lineStarts = new HashSet<SyntaxToken>();

        foreach (var token in root.DescendantNodesAndSelf().SelectMany(GetTokensThatEndLines))
        {
            var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(token);

            if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token, nextToken) == false)
            {
                replacements[token] = token.WithTrailingTrivia(LineBreakTriviaUtilities.AppendEndOfLine(token.TrailingTrivia, _context.EndOfLine));
                lineStarts.Add(nextToken);
            }
        }

        foreach (var token in JoinedLineStarts.GetMarked(root))
        {
            var startsLine = lineStarts.Contains(token)
                             || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(token), token);

            replacements[token] = JoinedLineStarts.Unmark(replacements.TryGetValue(token, out var replacement) ? replacement : token, startsLine);
        }

        return replacements.Count == 0
                   ? root
                   : TokenRewriter.RewriteTokens(root, token => replacements.TryGetValue(token, out var replacement) ? replacement : token);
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

        return _stacksOnly
                   ? StackConstructs(node)
                   : EndLines(node);
    }

    #endregion // CSharpSyntaxVisitor
}