using System.Collections.Generic;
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
/// hands the construct and its parts to the layout-only mode of the formatter's node-level entry point (FMT-PIPE-035),
/// which keeps the lines above each part with the part unless the rule's spec has the formatter lay them out
/// (FMT-PIPE-037), and is withheld when a part that spans lines has a tab in front of one of its lines, or, where the lines
/// above the parts stay with them, a line above a part that moves has one. Each rule names its construct and its parts; the
/// parts every initializer shares are named here once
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
    /// <param name="keepsLinesAboveParts">Whether the lines above each part stay with the part (FMT-PIPE-037); <see langword="false"/> only for a rule whose spec has the formatter lay them out</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The document with the construct laid out</returns>
    public static Task<Document> FormatAroundPartsAsync(Document document,
                                                        SyntaxNode construct,
                                                        Func<SyntaxNode, IEnumerable<TextSpan>> getParts,
                                                        bool keepsLinesAboveParts,
                                                        CancellationToken cancellationToken)
    {
        return FormatAroundPartsAsync(document, construct, getParts, keepsLinesAboveParts, keepsLineBreaksInParts: false, cancellationToken);
    }

    /// <summary>
    /// Lays out a construct in its document around its parts, which keep their own code (FMT-PIPE-035) and, where the caller
    /// asks for it, every line break inside them (FMT-PIPE-038)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="construct">The construct, which belongs to <paramref name="document"/></param>
    /// <param name="getParts">Gets the parts of the construct</param>
    /// <param name="keepsLinesAboveParts">Whether the lines above each part stay with the part (FMT-PIPE-037)</param>
    /// <param name="keepsLineBreaksInParts">Whether every line break inside a part stays in its gap (FMT-PIPE-038); <see langword="true"/> only for a rule whose parts are the code around what it lays out</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The document with the construct laid out</returns>
    public static async Task<Document> FormatAroundPartsAsync(Document document,
                                                              SyntaxNode construct,
                                                              Func<SyntaxNode, IEnumerable<TextSpan>> getParts,
                                                              bool keepsLinesAboveParts,
                                                              bool keepsLineBreaksInParts,
                                                              CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                  construct,
                                                                  getParts(construct).ToList(),
                                                                  keepsLinesAboveParts,
                                                                  keepsLineBreaksInParts,
                                                                  CodeFixLineLength.NoLimit,
                                                                  cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Determines whether the fix is withheld for a construct (SHARED-FIX-013, <i>Withholding</i>): a part that spans several
    /// lines has a tab in the whitespace in front of one of its lines, its first line included where the part starts that
    /// line, or, where the lines above the parts stay with them, a line above a part that moves has a tab in front of it,
    /// whether or not the part spans lines. Which lines above a part stay with it is the formatter's decision
    /// (<see cref="SyntaxIndentationUtilities.LinesAboveStayWithPart"/>): the construct's first token's leading trivia is the construct's, also
    /// where that token is a part's first token, and lines whose <c>///</c> markers do not line up are laid out by the
    /// formatter, so a tab in front of either withholds nothing (FMT-PIPE-037). A tab between two tokens of a part, and a tab
    /// in front of a line that keeps its column, withhold nothing
    /// (<see cref="SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine"/>,
    /// <see cref="SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLineAbove"/>)
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="construct">The construct, in <paramref name="root"/></param>
    /// <param name="getParts">Gets the parts of the construct</param>
    /// <param name="keepsLinesAboveParts">Whether the lines above each part stay with the part (FMT-PIPE-037), as the fix passes it to <see cref="FormatAroundPartsAsync(Document, SyntaxNode, Func{SyntaxNode, IEnumerable{TextSpan}}, bool, CancellationToken)"/></param>
    /// <returns><see langword="true"/> if a part that spans lines has a tab in front of one of its lines, or a moving line above a part has one</returns>
    public static bool HoldsTabInFrontOfALineOfAPart(SyntaxNode root,
                                                     SourceText text,
                                                     SyntaxNode construct,
                                                     Func<SyntaxNode, IEnumerable<TextSpan>> getParts,
                                                     bool keepsLinesAboveParts)
    {
        var constructFirstToken = construct.GetFirstToken();

        foreach (var part in getParts(construct))
        {
            if (part.IsEmpty)
            {
                continue;
            }

            var partFirstToken = root.FindToken(part.Start);

            if (keepsLinesAboveParts
                && SyntaxIndentationUtilities.LinesAboveStayWithPart(partFirstToken, constructFirstToken, text)
                && SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLineAbove(root, text, partFirstToken))
            {
                return true;
            }

            var firstLine = text.Lines.GetLineFromPosition(part.Start);

            if (text.Lines.GetLineFromPosition(part.End).LineNumber == firstLine.LineNumber)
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
    /// has a tab in front of one of its moving lines or a moving line above a parameter has one (SHARED-FIX-013,
    /// FMT-PIPE-037), or when the list holds syntax the formatter does not support (SHARED-FIX-010). The trailing side of the closing parenthesis is not checked, because the formatter restores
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
               && HoldsTabInFrontOfALineOfAPart(root, text, parameterList, GetParameterParts, keepsLinesAboveParts: true) == false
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
    /// Gets the part that is the run of a construct's tokens between two of its own tokens, such as a statement's header in
    /// front of its first block's opening brace or a member's signature in front of its body (RH5403-003, RH5404-003,
    /// RH5417-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="construct">The construct</param>
    /// <param name="behind">The own token the run follows, or <see langword="default"/> for a run from the construct's first token</param>
    /// <param name="inFrontOf">The own token the run precedes, or <see langword="default"/> for a run through the construct's last token</param>
    /// <returns>The span of the part, or no span where no token lies between the two</returns>
    public static IEnumerable<TextSpan> GetTokenRunPart(SyntaxNode construct, SyntaxToken behind, SyntaxToken inFrontOf)
    {
        var first = behind.IsKind(SyntaxKind.None) ? construct.GetFirstToken() : behind.GetNextToken();
        var last = inFrontOf.IsKind(SyntaxKind.None) ? construct.GetLastToken() : inFrontOf.GetPreviousToken();

        if (first.IsKind(SyntaxKind.None) == false
            && last.IsKind(SyntaxKind.None) == false
            && first.SpanStart <= last.SpanStart)
        {
            yield return TextSpan.FromBounds(first.SpanStart, last.Span.End);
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