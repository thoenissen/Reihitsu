using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// The one exception of FMT-PIPE-021, read on the tree the formatter was given: two <c>///</c> comments that a phase leaves
/// directly below each other stay two comments when a phase removed what the source had between them, a blank line or tokens, or
/// when the reorder of using directives put them there and the first one stands behind an opening brace or another comment on its
/// line. A comment of the phase's tree is identified by its place among the comments of the source; its text only finds the place
/// </summary>
internal sealed class SeparatedDocumentationComments
{
    #region Fields

    /// <summary>
    /// The root of the tree the formatter was given
    /// </summary>
    private readonly SyntaxNode _source;

    /// <summary>
    /// Every <c>///</c> comment of the source in its order. <c>Between</c> holds the tokens between the comment and the one in front
    /// of it, and is <see langword="null"/> when there is none or another comment or a directive stands between the two; without a
    /// token, only a blank line keeps the two apart
    /// </summary>
    private readonly List<(string Content, List<SyntaxToken> Between, bool IsHeaderAboveBlankLine)> _comments = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="source">The root of the tree the formatter was given</param>
    public SeparatedDocumentationComments(SyntaxNode source)
    {
        _source = source;

        List<SyntaxToken> between = null;

        foreach (var token in source.DescendantTokens())
        {
            for (var index = 0; index < token.LeadingTrivia.Count; index++)
            {
                var trivia = token.LeadingTrivia[index];

                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
                {
                    _comments.Add((GetContent(trivia), between, IsInFrontOfFirstUsingDirective(token) && IsAboveBlankLine(token, index)));
                    between = [];
                }
                else if (IsLayout(trivia) == false)
                {
                    between = null;
                }
            }

            between?.Add(token);

            if (token.TrailingTrivia.All(IsLayout) == false)
            {
                between = null;
            }
        }
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a phase's tree may hold two <c>///</c> comments in the leading trivia of a token although the text reads
    /// as one comment
    /// </summary>
    /// <param name="token">The token of the phase's tree</param>
    /// <param name="firstIndex">The index of the first trivia in the leading trivia of the token</param>
    /// <param name="secondIndex">The index of the second trivia in the leading trivia of the token</param>
    /// <returns><see langword="true"/> when the two trivia are such comments directly below each other</returns>
    public bool MayStayApart(SyntaxToken token, int firstIndex, int secondIndex)
    {
        var leadingTrivia = token.LeadingTrivia;
        var first = leadingTrivia[firstIndex];
        var second = leadingTrivia[secondIndex];

        if (first.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false
            || second.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) == false
            || EndsLine(first) == false
            || leadingTrivia.Skip(firstIndex + 1)
                            .Take(secondIndex - firstIndex - 1)
                            .Any(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false))
        {
            return false;
        }

        var places = FindPlaces(token.Parent?.AncestorsAndSelf().Last());

        if (places.TryGetValue(first, out var firstPlaces) == false
            || places.TryGetValue(second, out var secondPlaces) == false)
        {
            return false;
        }

        var above = firstPlaces[^1];
        var below = secondPlaces[0];

        return (below == above + 1
                && _comments[below].Between != null
                && AreRemoved(_comments[below].Between, token))
               || (IsInFrontOfUsingDirective(token)
                   && (_comments[above].IsHeaderAboveBlankLine
                       || StandsBehindBraceOrComment(token, firstIndex)));
    }

    /// <summary>
    /// Determines whether a trivia is whitespace or a line break
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> when the trivia is whitespace or a line break</returns>
    private static bool IsLayout(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.WhitespaceTrivia)
               || trivia.IsKind(SyntaxKind.EndOfLineTrivia);
    }

    /// <summary>
    /// Determines whether a blank line stands directly below a <c>///</c> comment, whose text holds the line break that ends it
    /// </summary>
    /// <param name="token">The token the comment leads</param>
    /// <param name="index">The index of the comment in the leading trivia of the token</param>
    /// <returns><see langword="true"/> when only whitespace stands on the line below the comment</returns>
    private static bool IsAboveBlankLine(SyntaxToken token, int index)
    {
        return token.LeadingTrivia.Skip(index + 1)
                                  .SkipWhile(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia))
                                  .FirstOrDefault()
                                  .IsKind(SyntaxKind.EndOfLineTrivia);
    }

    /// <summary>
    /// Counts the tokens of a tree that have the text of a token and stand in the same kind of node
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <param name="token">The token</param>
    /// <returns>The number of tokens</returns>
    private static int CountTokensLike(SyntaxNode root, SyntaxToken token)
    {
        return root.DescendantTokens()
                   .Count(other => other.Text == token.Text
                                   && other.Parent?.RawKind == token.Parent?.RawKind);
    }

    /// <summary>
    /// Determines whether a token is the first one of a using directive
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> when the token starts a using directive</returns>
    private static bool IsInFrontOfUsingDirective(SyntaxToken token)
    {
        return token.Parent?.FirstAncestorOrSelf<UsingDirectiveSyntax>()?.GetFirstToken() == token;
    }

    /// <summary>
    /// Determines whether a token is the first one of a block of using directives, so its comments are the header of the block
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> when the token starts the first using directive of a compilation unit or a namespace</returns>
    private static bool IsInFrontOfFirstUsingDirective(SyntaxToken token)
    {
        return IsInFrontOfUsingDirective(token)
               && token.Parent?.FirstAncestorOrSelf<UsingDirectiveSyntax>() is { Parent: { } parent } directive
               && parent.ChildNodes().OfType<UsingDirectiveSyntax>().First() == directive;
    }

    /// <summary>
    /// Determines whether a leading trivia of a token does not start its line and stands there behind an opening brace or behind
    /// comments that do not trail a token
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="index">The index of the trivia in the leading trivia of the token</param>
    /// <returns><see langword="true"/> when the trivia stands behind a brace or such a comment</returns>
    private static bool StandsBehindBraceOrComment(SyntaxToken token, int index)
    {
        var previousToken = token.GetPreviousToken();
        var textInFront = string.Concat(previousToken.TrailingTrivia.Concat(token.LeadingTrivia.Take(index)).Select(trivia => trivia.ToFullString()));
        var lineStart = textInFront.LastIndexOf('\n') + 1;

        return lineStart == 0 && previousToken.IsKind(SyntaxKind.None) == false
                   ? previousToken.IsKind(SyntaxKind.OpenBraceToken)
                   : string.IsNullOrWhiteSpace(textInFront[lineStart..]) == false;
    }

    /// <summary>
    /// Determines whether the text of a trivia ends with a line break
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> when the text ends with a line break</returns>
    private static bool EndsLine(SyntaxTrivia trivia)
    {
        return trivia.ToFullString().EndsWith('\n');
    }

    /// <summary>
    /// Returns the text of a <c>///</c> comment without its exteriors and its whitespace, which the documentation-comment phase
    /// may write in another way
    /// </summary>
    /// <param name="trivia">The comment</param>
    /// <returns>The text</returns>
    private static string GetContent(SyntaxTrivia trivia)
    {
        var lines = trivia.ToFullString()
                          .Split('\n')
                          .Select(line => line.Trim())
                          .Select(line => line.StartsWith("///", StringComparison.Ordinal) ? line[3..] : line);

        return string.Concat(string.Concat(lines).Where(character => char.IsWhiteSpace(character) == false));
    }

    /// <summary>
    /// Finds the places of the <c>///</c> comments of a phase's tree among the comments of the source: each comment takes the first
    /// free place with its text, so a repeated text is counted, and a comment that a phase joined takes the place of each of its parts
    /// </summary>
    /// <param name="phaseRoot">The root of the phase's tree</param>
    /// <returns>The places of every comment, without the comments that are not made of whole comments of the source, or nothing when a comment of the source is missing</returns>
    private Dictionary<SyntaxTrivia, List<int>> FindPlaces(SyntaxNode phaseRoot)
    {
        var places = new Dictionary<SyntaxTrivia, List<int>>();
        var free = Enumerable.Range(0, _comments.Count).ToList();

        foreach (var comment in phaseRoot.DescendantTrivia().Where(trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)))
        {
            var rest = GetContent(comment);
            var parts = new List<int>();

            do
            {
                var place = free.Where(candidate => rest == _comments[candidate].Content
                                                    || (_comments[candidate].Content.Length > 0
                                                        && rest.StartsWith(_comments[candidate].Content, StringComparison.Ordinal)))
                                .OrderByDescending(candidate => _comments[candidate].Content.Length)
                                .Cast<int?>()
                                .FirstOrDefault();

                if (place == null)
                {
                    parts.Clear();

                    break;
                }

                parts.Add(place.Value);
                free.Remove(place.Value);
                rest = rest[_comments[place.Value].Content.Length..];
            }
            while (rest.Length > 0);

            if (parts.Count > 0)
            {
                places.Add(comment, parts);
            }
        }

        return free.Exists(place => _comments[place].Content.Length > 0) ? [] : places;
    }

    /// <summary>
    /// Determines whether a phase's tree no longer holds tokens of the source between two comments: for every one of them, it holds
    /// fewer tokens of the same text in the same kind of node, so tokens a phase only moved are not removed. A <c>;</c> may also end
    /// the code in front of both comments, as in <c>class C;</c>, whose braces a phase removed instead
    /// </summary>
    /// <param name="tokens">The tokens of the source</param>
    /// <param name="phaseToken">The token of the phase's tree that the two comments lead</param>
    /// <returns><see langword="true"/> when the tree holds none of the tokens there, or when there are none</returns>
    private bool AreRemoved(List<SyntaxToken> tokens, SyntaxToken phaseToken)
    {
        var phaseRoot = phaseToken.Parent?.AncestorsAndSelf().Last();
        var previousToken = phaseToken.GetPreviousToken();

        return phaseRoot != null
               && tokens.GroupBy(token => (token.Text, token.Parent?.RawKind))
                        .All(group => CountTokensLike(_source, group.First()) - CountTokensLike(phaseRoot, group.First()) >= group.Count()
                                      || (group.First().IsKind(SyntaxKind.SemicolonToken)
                                          && previousToken.IsKind(SyntaxKind.SemicolonToken)
                                          && previousToken.Parent?.RawKind == group.Key.RawKind));
    }

    #endregion // Methods
}