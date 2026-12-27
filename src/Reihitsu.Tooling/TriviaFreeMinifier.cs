using System.Collections.Concurrent;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Tooling;

/// <summary>
/// Writes a file's tokens again with nothing between two of them, unless the lexer needs a space there to read the same tokens
/// </summary>
internal static class TriviaFreeMinifier
{
    #region Constants

    /// <summary>
    /// Number of times a space is added and the text is read again before the minifier gives up
    /// </summary>
    private const int MaximumIterations = 500;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Whether two simple tokens written next to each other need a space, by their texts
    /// </summary>
    private static readonly ConcurrentDictionary<(string Left, string Right), bool> _pairNeedsSpace = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Writes the tokens of a tree with the fewest separators: a space between two tokens where a pairwise lexer check needs
    /// one, then one more space in front of each token the parser reads differently, until the text parses to the same tokens
    /// without an error
    /// </summary>
    /// <param name="tree">The tree</param>
    /// <param name="options">Parse options of the text</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The trivia-free text, or <see langword="null"/> when no such text was found</returns>
    public static string Minify(SyntaxTree tree, CSharpParseOptions options, CancellationToken cancellationToken)
    {
        var tokens = TriviaFreeMeasurement.GetTokens(tree.GetRoot(cancellationToken));
        var hasSpace = new bool[tokens.Count];

        for (var index = 1; index < tokens.Count; index++)
        {
            hasSpace[index] = NeedsSpace(tokens[index - 1], tokens[index]);
        }

        for (var iteration = 0; iteration < MaximumIterations; iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var text = Write(tokens, hasSpace);
            var reparsed = CSharpSyntaxTree.ParseText(text, options, cancellationToken: cancellationToken);
            var reparsedTokens = TriviaFreeMeasurement.GetTokens(reparsed.GetRoot(cancellationToken));
            var mismatch = FindMismatch(tokens, reparsedTokens);

            if (mismatch < 0)
            {
                var firstError = reparsed.GetDiagnostics(cancellationToken)
                                         .FirstOrDefault(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

                if (firstError == null)
                {
                    return text;
                }

                // The same tokens with an error, such as a lexer diagnostic: a space goes in front of the first token at the error
                mismatch = reparsedTokens.FindIndex(token => token.Span.End > firstError.Location.SourceSpan.Start);

                if (mismatch <= 0)
                {
                    return null;
                }
            }

            // The space goes into the gap in front of the mismatching token, or into the nearest earlier gap without one
            var gap = mismatch;

            while (gap > 0 && hasSpace[gap])
            {
                gap--;
            }

            if (gap == 0)
            {
                return null;
            }

            hasSpace[gap] = true;
        }

        return null;
    }

    /// <summary>
    /// Writes the tokens with a space in front of each token that has one
    /// </summary>
    /// <param name="tokens">The tokens</param>
    /// <param name="hasSpace">Whether a space goes in front of the token at the same index</param>
    /// <returns>The text</returns>
    private static string Write(List<SyntaxToken> tokens, bool[] hasSpace)
    {
        var builder = new StringBuilder();

        for (var index = 0; index < tokens.Count; index++)
        {
            if (hasSpace[index])
            {
                builder.Append(' ');
            }

            builder.Append(tokens[index].Text);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Finds the first token the text was read differently at
    /// </summary>
    /// <param name="expected">The tokens of the input</param>
    /// <param name="actual">The tokens read from the written text</param>
    /// <returns>Index of the first differing token, or -1 when both are the same</returns>
    private static int FindMismatch(List<SyntaxToken> expected, List<SyntaxToken> actual)
    {
        var count = Math.Min(expected.Count, actual.Count);

        for (var index = 0; index < count; index++)
        {
            if (expected[index].RawKind != actual[index].RawKind
                || expected[index].Text != actual[index].Text)
            {
                return index;
            }
        }

        return expected.Count == actual.Count ? -1 : count - 1;
    }

    /// <summary>
    /// Determines whether two adjacent tokens need a space so that the lexer reads them as written. Two word characters always
    /// do; two simple tokens are lexed together once per pair of texts; every other pair is left to the parse check of
    /// <see cref="Minify"/>
    /// </summary>
    /// <param name="left">The left token</param>
    /// <param name="right">The right token</param>
    /// <returns><see langword="true"/> when a space is needed; otherwise, <see langword="false"/></returns>
    private static bool NeedsSpace(SyntaxToken left, SyntaxToken right)
    {
        var leftText = left.Text;
        var rightText = right.Text;

        if (leftText.Length == 0 || rightText.Length == 0)
        {
            return false;
        }

        if (IsWordCharacter(leftText[^1])
            && (IsWordCharacter(rightText[0]) || rightText[0] == '@'))
        {
            return true;
        }

        if (IsSimple(left) && IsSimple(right))
        {
            return _pairNeedsSpace.GetOrAdd((leftText, rightText), static pair => IsLexedApart(pair.Left, pair.Right) == false);
        }

        return false;
    }

    /// <summary>
    /// Determines whether two token texts written next to each other are lexed as the same two tokens
    /// </summary>
    /// <param name="left">Text of the left token</param>
    /// <param name="right">Text of the right token</param>
    /// <returns><see langword="true"/> when the lexer reads both tokens unchanged; otherwise, <see langword="false"/></returns>
    private static bool IsLexedApart(string left, string right)
    {
        var tokens = SyntaxFactory.ParseTokens(left + right)
                                  .Where(token => token.IsKind(SyntaxKind.EndOfFileToken) == false)
                                  .ToList();

        return tokens.Count == 2
               && tokens[0].Text == left
               && tokens[1].Text == right
               && tokens.Exists(token => token.HasLeadingTrivia || token.HasTrailingTrivia) == false;
    }

    /// <summary>
    /// Determines whether a token is lexed the same in isolation: a keyword, a punctuation, an identifier, or a numeric or
    /// character literal
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> when the token is simple; otherwise, <see langword="false"/></returns>
    private static bool IsSimple(SyntaxToken token)
    {
        var kind = token.Kind();

        return SyntaxFacts.IsKeywordKind(kind)
               || SyntaxFacts.IsPunctuation(kind)
               || kind is SyntaxKind.IdentifierToken or SyntaxKind.NumericLiteralToken or SyntaxKind.CharacterLiteralToken;
    }

    /// <summary>
    /// Determines whether a character continues an identifier, keyword, or number
    /// </summary>
    /// <param name="character">The character</param>
    /// <returns><see langword="true"/> when it does; otherwise, <see langword="false"/></returns>
    private static bool IsWordCharacter(char character)
    {
        return char.IsLetterOrDigit(character) || character == '_' || character > 127;
    }

    #endregion // Methods
}