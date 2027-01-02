using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Marks the tokens that started a line before the join of a <c>for</c> header or a tuple, each with the whitespace in front of
/// it. Where a later rewriter of the line-break phase starts a line at the token again, the whitespace is put back, so the phase
/// leaves a line that keeps its place as it was (FMT-PIPE-027). The mark is an annotation that does not leave the phase
/// </summary>
internal static class JoinedLineStarts
{
    #region Constants

    /// <summary>
    /// Annotation kind that marks a token
    /// </summary>
    private const string AnnotationKind = "Reihitsu.JoinedLineStart";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Marks a token that starts a line
    /// </summary>
    /// <param name="token">The token, in front of its join</param>
    /// <returns>The marked token</returns>
    public static SyntaxToken Mark(SyntaxToken token)
    {
        var whitespace = token.LeadingTrivia.Count > 0 ? token.LeadingTrivia[token.LeadingTrivia.Count - 1] : default;

        return token.WithAdditionalAnnotations(new SyntaxAnnotation(AnnotationKind,
                                                                    whitespace.IsKind(SyntaxKind.WhitespaceTrivia)
                                                                        ? whitespace.ToString()
                                                                        : string.Empty));
    }

    /// <summary>
    /// Determines whether a token is marked, so that the join put it on the line of the token in front of it
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is marked</returns>
    public static bool IsMarked(SyntaxToken token)
    {
        return token.HasAnnotations(AnnotationKind);
    }

    /// <summary>
    /// Gets the marked tokens of a tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>The marked tokens</returns>
    public static IEnumerable<SyntaxToken> GetMarked(SyntaxNode root)
    {
        return root.GetAnnotatedTokens(AnnotationKind);
    }

    /// <summary>
    /// Removes the mark of a token and puts its whitespace back when the token starts a line without any
    /// </summary>
    /// <param name="token">The marked token</param>
    /// <param name="startsLine">Whether the token starts a line again</param>
    /// <returns>The token without a mark</returns>
    public static SyntaxToken Unmark(SyntaxToken token, bool startsLine)
    {
        var whitespace = token.GetAnnotations(AnnotationKind).First().Data;
        var unmarked = token.WithoutAnnotations(AnnotationKind);

        return startsLine
               && string.IsNullOrEmpty(whitespace) == false
               && (token.LeadingTrivia.Count == 0 || token.LeadingTrivia[token.LeadingTrivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia) == false)
                   ? unmarked.WithLeadingTrivia(unmarked.LeadingTrivia.Add(SyntaxFactory.Whitespace(whitespace)))
                   : unmarked;
    }

    #endregion // Methods
}