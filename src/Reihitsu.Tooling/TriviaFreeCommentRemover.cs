using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Tooling;

/// <summary>
/// Removes every comment of a file, and on request its <c>#region</c> and <c>#endregion</c> directives, for the trivia-free
/// measurement. A comment or region directive that stands on a line of its own is removed together with its line; one between
/// two tokens on a line leaves one space
/// </summary>
internal sealed class TriviaFreeCommentRemover : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Whether <c>#region</c> and <c>#endregion</c> directives are removed with the comments
    /// </summary>
    private readonly bool _removeRegions;

    /// <summary>
    /// Whether the next token's leading trivia starts at the start of a line
    /// </summary>
    private bool _isAtLineStart = true;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TriviaFreeCommentRemover"/> class
    /// </summary>
    /// <param name="removeRegions">Whether <c>#region</c> and <c>#endregion</c> directives are removed with the comments</param>
    private TriviaFreeCommentRemover(bool removeRegions)
        : base(visitIntoStructuredTrivia: false)
    {
        _removeRegions = removeRegions;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Removes the comments of a file, and on request its region directives
    /// </summary>
    /// <param name="root">Root of the file</param>
    /// <param name="removeRegions">Whether <c>#region</c> and <c>#endregion</c> directives are removed with the comments</param>
    /// <returns>The root without them</returns>
    public static SyntaxNode Remove(SyntaxNode root, bool removeRegions)
    {
        return new TriviaFreeCommentRemover(removeRegions).Visit(root);
    }

    /// <summary>
    /// Determines whether a trivia is a comment
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> when the trivia is a comment of any kind; otherwise, <see langword="false"/></returns>
    private static bool IsComment(SyntaxTrivia trivia)
    {
        return trivia.Kind() is SyntaxKind.SingleLineCommentTrivia
                             or SyntaxKind.MultiLineCommentTrivia
                             or SyntaxKind.SingleLineDocumentationCommentTrivia
                             or SyntaxKind.MultiLineDocumentationCommentTrivia;
    }

    /// <summary>
    /// Determines whether a removed trivia carries the line break that ends its line, as a documentation comment and a
    /// directive do
    /// </summary>
    /// <param name="trivia">The removed trivia</param>
    /// <returns><see langword="true"/> when the trivia ends with a line break; otherwise, <see langword="false"/></returns>
    private static bool EndsWithOwnLineBreak(SyntaxTrivia trivia)
    {
        return trivia.Kind() is SyntaxKind.SingleLineDocumentationCommentTrivia
                             or SyntaxKind.MultiLineDocumentationCommentTrivia
                             or SyntaxKind.RegionDirectiveTrivia
                             or SyntaxKind.EndRegionDirectiveTrivia
               && trivia.ToFullString().EndsWith('\n');
    }

    /// <summary>
    /// Removes one trivia with the whitespace in front of it. A trivia that ends with its own line break leaves one line break
    /// unless the line already ended; one that owns its line goes with the line; one between code on a line leaves one space
    /// </summary>
    /// <param name="list">The trivia list</param>
    /// <param name="index">Index of the removed trivia</param>
    /// <param name="result">The trivia kept so far</param>
    /// <param name="isAtLineStart">Whether the removed trivia starts at the start of a line; updated for the trivia behind it</param>
    /// <returns>Index of the next trivia to process</returns>
    private static int RemoveAt(SyntaxTriviaList list, int index, List<SyntaxTrivia> result, ref bool isAtLineStart)
    {
        while (result.Count > 0 && result[^1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            result.RemoveAt(result.Count - 1);
        }

        if (EndsWithOwnLineBreak(list[index]))
        {
            if (isAtLineStart == false)
            {
                result.Add(SyntaxFactory.EndOfLine("\n"));

                isAtLineStart = true;
            }

            return index + 1;
        }

        var next = index + 1;

        while (next < list.Count && list[next].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            next++;
        }

        var isFollowedByLineBreak = next < list.Count && list[next].IsKind(SyntaxKind.EndOfLineTrivia);

        if (isAtLineStart && isFollowedByLineBreak)
        {
            // The trivia owned its line, so the line goes with it
            return next + 1;
        }

        if (isFollowedByLineBreak == false
            && (next < list.Count || isAtLineStart == false))
        {
            // The trivia stood between code on one line, which keeps a separator
            result.Add(SyntaxFactory.Space);

            isAtLineStart = false;
        }

        return next;
    }

    /// <summary>
    /// Determines whether a trivia is removed
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> when the trivia is a comment, or a region directive that is removed; otherwise, <see langword="false"/></returns>
    private bool IsRemoved(SyntaxTrivia trivia)
    {
        return IsComment(trivia)
               || (_removeRegions && trivia.Kind() is SyntaxKind.RegionDirectiveTrivia or SyntaxKind.EndRegionDirectiveTrivia);
    }

    /// <summary>
    /// Removes the comments, and the region directives when they are removed, of one trivia list. The whitespace in front of a
    /// removed trivia goes with it; a removed trivia that owns its line goes with the line; one between code leaves one space
    /// </summary>
    /// <param name="list">The trivia list</param>
    /// <param name="startsAtLineStart">Whether the list starts at the start of a line</param>
    /// <returns>The trivia list without the removed trivia</returns>
    private SyntaxTriviaList RemoveFrom(SyntaxTriviaList list, bool startsAtLineStart)
    {
        if (list.Any(IsRemoved) == false)
        {
            return list;
        }

        var result = new List<SyntaxTrivia>();
        var isAtLineStart = startsAtLineStart;
        var index = 0;

        while (index < list.Count)
        {
            var trivia = list[index];

            if (IsRemoved(trivia) == false)
            {
                result.Add(trivia);

                if (trivia.IsKind(SyntaxKind.EndOfLineTrivia) || trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia))
                {
                    isAtLineStart = true;
                }
                else if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false)
                {
                    isAtLineStart = false;
                }

                index++;

                continue;
            }

            index = RemoveAt(list, index, result, ref isAtLineStart);
        }

        return SyntaxFactory.TriviaList(result);
    }

    #endregion // Methods

    #region CSharpSyntaxRewriter

    /// <inheritdoc/>
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        var leading = RemoveFrom(token.LeadingTrivia, _isAtLineStart);
        var trailing = RemoveFrom(token.TrailingTrivia, false);

        _isAtLineStart = trailing.Count > 0 && trailing.Last().IsKind(SyntaxKind.EndOfLineTrivia);

        return token.WithLeadingTrivia(leading).WithTrailingTrivia(trailing);
    }

    #endregion // CSharpSyntaxRewriter
}