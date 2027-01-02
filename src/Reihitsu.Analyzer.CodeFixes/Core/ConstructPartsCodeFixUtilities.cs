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
/// (FMT-PIPE-037). Each rule names its construct and its parts; the parts of a list or an initializer that
/// several rules share are named here once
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
                                                                  cancellationToken: cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Gets the parts of a parameter list that a fix lays out, its parameters (RH5107-003, RH5108-003, RH5109-003,
    /// SHARED-FIX-013)
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns>The spans of the parts</returns>
    public static IEnumerable<TextSpan> GetParameterParts(SyntaxNode parameterList)
    {
        return ((BaseParameterListSyntax)parameterList).Parameters.Select(static parameter => parameter.Span);
    }

    /// <summary>
    /// Gets the parts of an argument list or an attribute argument list that a fix lays out, its arguments (RH5101-003,
    /// RH5102-003, RH5118-003, RH5124-004, RH5125-004, RH5126-004, RH5127-004, SHARED-FIX-013)
    /// </summary>
    /// <param name="argumentList">The argument list or attribute argument list</param>
    /// <returns>The spans of the parts</returns>
    public static IEnumerable<TextSpan> GetArgumentParts(SyntaxNode argumentList)
    {
        return argumentList is AttributeArgumentListSyntax attributeArgumentList
                   ? attributeArgumentList.Arguments.Select(static argument => argument.Span)
                   : ((ArgumentListSyntax)argumentList).Arguments.Select(static argument => argument.Span);
    }

    /// <summary>
    /// Determines whether a fix may lay out a parameter list through the formatter: not when a comment, a preprocessor
    /// directive, or disabled text sits in the list (RH5107-004, RH5108-004, RH5109-004), or when the list holds syntax the
    /// formatter does not support (SHARED-FIX-010)
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns><see langword="true"/> if the fix may lay out the list; otherwise, <see langword="false"/></returns>
    public static bool MayLayOutParameterList(BaseParameterListSyntax parameterList)
    {
        return MayLayOutList(parameterList);
    }

    /// <summary>
    /// Determines whether the RH5101 or RH5102 fix may lay out an argument list through the formatter: not when a comment, a
    /// preprocessor directive, or disabled text sits in the list, one inside an argument included (RH5101-004, RH5102-004),
    /// or when the list holds syntax the formatter does not support (SHARED-FIX-010). The fixes that
    /// <see cref="MayLayOutAroundArguments"/> names do not use it, because a comment inside an argument does not withhold them
    /// </summary>
    /// <param name="argumentList">The argument list</param>
    /// <returns><see langword="true"/> if the fix may lay out the list; otherwise, <see langword="false"/></returns>
    public static bool MayLayOutArgumentList(ArgumentListSyntax argumentList)
    {
        return MayLayOutList(argumentList);
    }

    /// <summary>
    /// Determines whether the RH5118, RH5124, RH5125, RH5126, or RH5127 fix may lay out an argument list or an attribute
    /// argument list through the formatter: not when a comment, a preprocessor directive, or disabled text stands in a gap the
    /// fix lays out — between two of the parentheses, the arguments, and the commas, or in the leading trivia of the opening
    /// parenthesis — (RH5118-004, RH5124-007, RH5125-005, RH5126-005, RH5127-005), or when the list holds syntax the formatter
    /// does not support (SHARED-FIX-010). The trivia inside an argument moves with it and is not inspected, and neither is the
    /// trailing trivia of the closing parenthesis, which the formatter restores
    /// </summary>
    /// <param name="argumentList">The argument list or attribute argument list</param>
    /// <returns><see langword="true"/> if the fix may lay out the list; otherwise, <see langword="false"/></returns>
    public static bool MayLayOutAroundArguments(SyntaxNode argumentList)
    {
        var closingToken = argumentList.GetLastToken();

        return argumentList.ChildNodesAndTokens()
                           .Any(child => SyntaxTriviaUtilities.ContainsUnjoinableTrivia(child.GetLeadingTrivia())
                                         || (child != closingToken
                                             && SyntaxTriviaUtilities.ContainsUnjoinableTrivia(child.GetTrailingTrivia()))) == false
               && ReihitsuFormatter.FindUnsupportedSyntax(argumentList) == null;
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
    /// front of its first block's opening brace or a member's signature in front of its body (RH5120-004, RH5403-003,
    /// RH5404-003, RH5417-003, SHARED-FIX-013)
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

    /// <summary>
    /// Determines whether a list holds no comment, preprocessor directive, or disabled text, and no syntax the formatter does
    /// not support. The trailing side of the closing token is not checked, because the formatter restores the last token's
    /// trailing trivia unconditionally, so a comment behind the closing token is never crossed. The leading side of the
    /// opening token is checked, because the same entry point restores the first token's leading trivia only when the token
    /// does not start a line
    /// </summary>
    /// <param name="list">The list</param>
    /// <returns><see langword="true"/> if the formatter may lay out the list; otherwise, <see langword="false"/></returns>
    private static bool MayLayOutList(SyntaxNode list)
    {
        return SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(list) == false
               && ReihitsuFormatter.FindUnsupportedSyntax(list) == null;
    }

    #endregion // Methods
}