using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// The one exception of FMT-PIPE-021, read on the tree the formatter was given: two <c>///</c> comments that a phase leaves
/// directly below each other stay two comments when a blank line stood between them in the source, or when the reorder of using
/// directives put the second one below the first one behind an opening brace, where no blank line may stand
/// </summary>
internal sealed class SeparatedDocumentationComments
{
    #region Fields

    /// <summary>
    /// The content of every <c>///</c> comment of the source
    /// </summary>
    private readonly HashSet<string> _comments = [];

    /// <summary>
    /// The contents of every two successive <c>///</c> comments of one gap of the source, which only a blank line keeps apart
    /// </summary>
    private readonly HashSet<(string First, string Second)> _pairs = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="source">The root of the tree the formatter was given</param>
    public SeparatedDocumentationComments(SyntaxNode source)
    {
        foreach (var token in source.DescendantTokens())
        {
            string previous = null;

            foreach (var trivia in token.LeadingTrivia)
            {
                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
                {
                    var content = GetContent(trivia);

                    _comments.Add(content);

                    if (previous != null)
                    {
                        _pairs.Add((previous, content));
                    }

                    previous = content;
                }
                else if (trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                         && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false)
                {
                    previous = null;
                }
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

        return _pairs.Contains(contents)
               || (_comments.Contains(contents.First)
                   && _comments.Contains(contents.Second)
                   && IsInFrontOfUsingDirective(token)
                   && StandsOnTheLineOfAnOpeningBrace(token, firstIndex));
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

    #endregion // Methods
}