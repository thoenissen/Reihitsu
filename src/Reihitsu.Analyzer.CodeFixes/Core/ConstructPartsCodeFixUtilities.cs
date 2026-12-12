using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// Shared helpers for the code fixes that lay out a construct whose parts keep their own code (SHARED-FIX-013): the fix
/// hands the construct and its parts to the layout-only mode of the formatter's node-level entry point (FMT-PIPE-035), and
/// is withheld when a part that spans lines has a tab in front of one of its lines. Each rule names its construct and its
/// parts; the parts every initializer shares are named here once
/// </summary>
internal static class ConstructPartsCodeFixUtilities
{
    #region Methods

    /// <summary>
    /// Lays out a construct in its document around its parts, which keep their own code (SHARED-FIX-013, FMT-PIPE-035)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="construct">The construct, which belongs to <paramref name="document"/></param>
    /// <param name="getParts">Gets the parts of the construct</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The document with the construct laid out</returns>
    public static async Task<Document> FormatAroundPartsAsync(Document document, SyntaxNode construct, Func<SyntaxNode, IEnumerable<TextSpan>> getParts, CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, construct, getParts(construct).ToList(), cancellationToken).ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Determines whether the fix is withheld for a construct (SHARED-FIX-013, <i>Withholding</i>): a part that spans several
    /// lines has a tab in the whitespace in front of one of its lines, its first line included where the part starts that
    /// line. A tab between two tokens of a part, and a tab in front of a line that keeps its column, withhold nothing
    /// (<see cref="SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine"/>)
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="parts">The parts of the construct</param>
    /// <returns><see langword="true"/> if a part that spans lines has a tab in front of one of its lines</returns>
    public static bool HoldsTabInFrontOfALineOfAPart(SyntaxNode root, SourceText text, IEnumerable<TextSpan> parts)
    {
        foreach (var part in parts)
        {
            var firstLine = text.Lines.GetLineFromPosition(part.Start);

            if (part.IsEmpty
                || text.Lines.GetLineFromPosition(part.End).LineNumber == firstLine.LineNumber)
            {
                continue;
            }

            var startsLine = text.ToString(TextSpan.FromBounds(firstLine.Start, part.Start)).All(static character => character is ' ' or '\t');
            var span = startsLine ? TextSpan.FromBounds(firstLine.Start, part.End) : part;

            if (SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine(root, text, span))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the parts of a parameter list that a fix lays out, its parameters (RH5107-003, RH5108-003, RH5109-003,
    /// SHARED-FIX-013)
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns>The spans of the parts</returns>
    public static IEnumerable<TextSpan> GetParameterParts(SyntaxNode parameterList)
    {
        return ((ParameterListSyntax)parameterList).Parameters.Select(static parameter => parameter.Span);
    }

    /// <summary>
    /// Determines whether a fix may lay out a parameter list through the formatter: not when a comment, a preprocessor
    /// directive, or disabled text sits in the list (RH5107-004, RH5108-004, RH5109-004), when a parameter that spans lines
    /// has a tab in front of one of its moving lines (SHARED-FIX-013), or when the list holds syntax the formatter does not
    /// support (SHARED-FIX-010). The trailing side of the closing parenthesis is not checked, because the formatter restores
    /// the last token's trailing trivia unconditionally, so a comment behind the closing parenthesis is never crossed. The
    /// leading side of the opening parenthesis is checked, because the same entry point restores the first token's leading
    /// trivia only when the token does not start a line
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="parameterList">The parameter list</param>
    /// <returns><see langword="true"/> if the fix may lay out the list; otherwise, <see langword="false"/></returns>
    public static bool MayLayOutParameterList(SyntaxNode root, SourceText text, ParameterListSyntax parameterList)
    {
        return SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(parameterList) == false
               && HoldsTabInFrontOfALineOfAPart(root, text, GetParameterParts(parameterList)) == false
               && ReihitsuFormatter.FindUnsupportedSyntax(parameterList) == null;
    }

    /// <summary>
    /// Gets the parts of a collection or object initializer that a construct lays out (RH5303-005, RH5304-004): each element
    /// that is not a complex element initializer, and each expression of a complex element initializer
    /// </summary>
    /// <param name="initializer">The initializer</param>
    /// <returns>The spans of the parts</returns>
    public static IEnumerable<TextSpan> GetInitializerElementParts(InitializerExpressionSyntax initializer)
    {
        foreach (var element in initializer.Expressions)
        {
            if (element is InitializerExpressionSyntax complexElement
                && complexElement.IsKind(SyntaxKind.ComplexElementInitializerExpression))
            {
                foreach (var expression in complexElement.Expressions)
                {
                    yield return expression.Span;
                }
            }
            else
            {
                yield return element.Span;
            }
        }
    }

    /// <summary>
    /// Gets the statements that stand directly in the given blocks (RH5403-003, RH5417-003)
    /// </summary>
    /// <param name="blocks">The blocks</param>
    /// <returns>The spans of the statements</returns>
    public static IEnumerable<TextSpan> GetStatementParts(IEnumerable<BlockSyntax> blocks)
    {
        return blocks.SelectMany(static block => block.Statements)
                     .Select(static statement => statement.Span);
    }

    #endregion // Methods
}