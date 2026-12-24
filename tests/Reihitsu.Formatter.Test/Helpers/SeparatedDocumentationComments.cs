using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// The one exception of FMT-PIPE-021, read on the tree the formatter was given: two <c>///</c> comments that a phase leaves
/// directly below each other stay two comments when a phase removed what the source had between them, a blank line or tokens, or
/// when the reorder of using directives put the second one below the first one behind an opening brace, where no blank line may
/// stand
/// </summary>
internal sealed class SeparatedDocumentationComments
{
    #region Fields

    /// <summary>
    /// The root of the tree the formatter was given
    /// </summary>
    private readonly SyntaxNode _source;

    /// <summary>
    /// The content of every <c>///</c> comment of the source
    /// </summary>
    private readonly HashSet<string> _comments = [];

    /// <summary>
    /// The content of every <c>///</c> comment of the source with a blank line directly below it
    /// </summary>
    private readonly HashSet<string> _commentsAboveBlankLine = [];

    /// <summary>
    /// Every two successive <c>///</c> comments of the source without another comment or a directive between them, with the tokens
    /// between them; without a token, only a blank line keeps the two apart
    /// </summary>
    private readonly List<(string First, string Second, List<SyntaxToken> Between)> _pairs = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="source">The root of the tree the formatter was given</param>
    public SeparatedDocumentationComments(SyntaxNode source)
    {
        _source = source;

        string previous = null;
        var between = new List<SyntaxToken>();

        foreach (var token in source.DescendantTokens())
        {
            for (var index = 0; index < token.LeadingTrivia.Count; index++)
            {
                var trivia = token.LeadingTrivia[index];

                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
                {
                    previous = AddComment(token, index, previous, between);
                    between = [];
                }
                else if (IsLayout(trivia) == false)
                {
                    previous = null;
                }
            }

            between.Add(token);

            if (token.TrailingTrivia.All(IsLayout) == false)
            {
                previous = null;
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

        var contents = (First: GetContent(first), Second: GetContent(second));

        return _pairs.Exists(pair => pair.First == contents.First
                                     && pair.Second == contents.Second
                                     && AreRemoved(pair.Between, token))
               || (_comments.Contains(contents.First)
                   && _comments.Contains(contents.Second)
                   && IsInFrontOfUsingDirective(token)
                   && (_commentsAboveBlankLine.Contains(contents.First)
                       || StandsOnTheLineOfAnOpeningBrace(token, firstIndex)));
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
    /// Determines whether a leading trivia of a token stands on the line of the opening brace in front of the token
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="index">The index of the trivia in the leading trivia of the token</param>
    /// <returns><see langword="true"/> when no line ends between the brace and the trivia</returns>
    private static bool StandsOnTheLineOfAnOpeningBrace(SyntaxToken token, int index)
    {
        var previousToken = token.GetPreviousToken();

        return previousToken.IsKind(SyntaxKind.OpenBraceToken)
               && previousToken.TrailingTrivia.Concat(token.LeadingTrivia.Take(index)).Any(EndsLine) == false;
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
    /// Records a <c>///</c> comment of the source
    /// </summary>
    /// <param name="token">The token the comment leads</param>
    /// <param name="index">The index of the comment in the leading trivia of the token</param>
    /// <param name="previous">The content of the comment in front, or <see langword="null"/> when there is none or another comment or a directive stands between the two</param>
    /// <param name="between">The tokens between the two comments</param>
    /// <returns>The content of the comment</returns>
    private string AddComment(SyntaxToken token, int index, string previous, List<SyntaxToken> between)
    {
        var content = GetContent(token.LeadingTrivia[index]);

        _comments.Add(content);

        if (IsAboveBlankLine(token, index))
        {
            _commentsAboveBlankLine.Add(content);
        }

        if (previous != null)
        {
            _pairs.Add((previous, content, between));
        }

        return content;
    }

    /// <summary>
    /// Determines whether a phase's tree no longer holds tokens of the source: for every one of them, it holds fewer tokens of the
    /// same text in the same kind of node, so tokens a phase only moved are not removed
    /// </summary>
    /// <param name="tokens">The tokens of the source</param>
    /// <param name="phaseToken">A token of the phase's tree</param>
    /// <returns><see langword="true"/> when the tree holds none of the tokens, or when there are none</returns>
    private bool AreRemoved(List<SyntaxToken> tokens, SyntaxToken phaseToken)
    {
        if (tokens.Count == 0)
        {
            return true;
        }

        var phaseRoot = phaseToken.Parent?.AncestorsAndSelf().Last();

        return phaseRoot != null
               && tokens.GroupBy(token => (token.Text, token.Parent?.RawKind))
                        .All(group => CountTokensLike(_source, group.First()) - CountTokensLike(phaseRoot, group.First()) >= group.Count());
    }

    #endregion // Methods
}