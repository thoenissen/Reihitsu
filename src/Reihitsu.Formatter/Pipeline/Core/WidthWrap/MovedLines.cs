using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// Determines how far down a break can move lines. A break moves the code behind its gaps, and with it every line that is laid out
/// from that code, whose new columns are known only once the phases have run again. The answer computes no column: it is the end
/// of the constructs in which a line can be laid out from the moved code, so it may name a line that does not move, which is then
/// only measured again
/// </summary>
internal static class MovedLines
{
    #region Methods

    /// <summary>
    /// Gets the end of the last line that breaking the given gaps can move
    /// </summary>
    /// <param name="gaps">The gaps, in text order</param>
    /// <param name="root">The root of the document</param>
    /// <param name="lines">The lines of the document</param>
    /// <returns>The end of the line, without its line break, or 0 without a gap</returns>
    public static int GetEnd(IEnumerable<(SyntaxToken Left, SyntaxToken Right)> gaps, SyntaxNode root, TextLineCollection lines)
    {
        var visited = new HashSet<SyntaxNode>();
        var movedEnd = 0;

        foreach (var token in gaps.Select(static gap => gap.Right))
        {
            // A gap on a line that already moves adds nothing
            if (token.SpanStart >= movedEnd)
            {
                movedEnd = GetEndBehind(token, root, lines, visited);
            }
        }

        return movedEnd;
    }

    /// <summary>
    /// Gets the end of the last line that moving a token and the code behind it on its line can move
    /// </summary>
    /// <param name="firstToken">The first moved token</param>
    /// <param name="root">The root of the document</param>
    /// <param name="lines">The lines of the document</param>
    /// <param name="visited">The nodes whose constructs are already part of the answer</param>
    /// <returns>The end of the line, without its line break</returns>
    private static int GetEndBehind(SyntaxToken firstToken, SyntaxNode root, TextLineCollection lines, HashSet<SyntaxNode> visited)
    {
        var token = firstToken;
        var lineEnd = lines.GetLineFromPosition(token.SpanStart).End;
        var constructEnd = lineEnd;

        while (token.IsKind(SyntaxKind.None) == false)
        {
            if (token.SpanStart < lineEnd)
            {
                constructEnd = Math.Max(constructEnd, GetEndOfConstructsLaidOutFrom(token, visited));
                token = SyntaxTokenNavigationUtilities.GetNextToken(token);
            }
            else if (constructEnd > lineEnd)
            {
                // The code behind the end of a moved construct, on the line on which it ends, moves as well
                lineEnd = lines.GetLineFromPosition(constructEnd).End;
                token = root.FindToken(constructEnd);

                if (token.SpanStart < constructEnd)
                {
                    token = SyntaxTokenNavigationUtilities.GetNextToken(token);
                }
            }
            else
            {
                break;
            }
        }

        return lineEnd;
    }

    /// <summary>
    /// Gets the end of the constructs in which a line can be laid out from a token: the node the token belongs to with every
    /// node around it that starts at the same token, such as the whole chain for a link operator, and, when the token starts
    /// that node, the node around it, whose later parts align to that one
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="visited">The nodes whose constructs are already part of the answer</param>
    /// <returns>The end, or 0 when no line is laid out from the token or its constructs are already part of the answer</returns>
    private static int GetEndOfConstructsLaidOutFrom(SyntaxToken token, HashSet<SyntaxNode> visited)
    {
        if (token.Kind() is SyntaxKind.CommaToken
                         or SyntaxKind.SemicolonToken
                         or SyntaxKind.CloseParenToken
                         or SyntaxKind.CloseBracketToken
                         or SyntaxKind.CloseBraceToken)
        {
            return 0;
        }

        var node = token.Parent;

        while (visited.Add(node))
        {
            if (node is StatementSyntax or MemberDeclarationSyntax
                || node.Parent == null)
            {
                return node.Span.End;
            }

            if (node.Parent is ForStatementSyntax forStatement)
            {
                // The later parts of the header align to an earlier one, the body does not
                return forStatement.CloseParenToken.Span.End;
            }

            if (node.Parent.FullSpan.Start != node.FullSpan.Start)
            {
                return node.FullSpan.Start == token.FullSpan.Start
                           ? node.Parent.Span.End
                           : node.Span.End;
            }

            node = node.Parent;
        }

        return 0;
    }

    #endregion // Methods
}