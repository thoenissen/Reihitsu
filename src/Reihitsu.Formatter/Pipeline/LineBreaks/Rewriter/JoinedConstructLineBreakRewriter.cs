using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Gives the header of a <c>for</c> statement one part per line (FMT-BREAK-099) and a tuple one element per line
/// (FMT-BREAK-100) when the other rewriters leave it on several lines, or when the wrap by width broke the header. It runs
/// behind them; the authored line breaks are gone by then (<see cref="JoinedConstructJoinRewriter"/>), so one that is left is one
/// the code needs
/// </summary>
internal sealed class JoinedConstructLineBreakRewriter : CSharpSyntaxRewriter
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
    public JoinedConstructLineBreakRewriter(FormattingContext context, CancellationToken cancellationToken)
    {
        _context = context;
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
                   ParenthesizedVariableDesignationSyntax designation when LineBreakTriviaUtilities.SpansMultipleLines(designation.OpenParenToken,
                                                                                                                       designation.CloseParenToken) => designation.Variables.GetSeparators(),
                   _ => []
               };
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

        return node == null
                   ? null
                   : EndLines(node);
    }

    #endregion // CSharpSyntaxVisitor
}