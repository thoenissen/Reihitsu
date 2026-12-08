using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// The parts of a target that the layout-only mode of the node-level entry point formats around (FMT-PIPE-035). Each part
/// keeps its code: after every phase that may change it, the code between its first and its last token is put back as it
/// was kept, so every later phase sees and decides on the part as kept. The trivia in front of a part's first token and
/// behind its last token belongs to the gap around the part and stays the phases'. A line break that the line-break phase
/// removes inside a part by a join is kept removed from then on, and the joined gap is the phases' as well. The structural
/// transforms and the switch-case braces do not change a part, and the blank lines between two parts with no token of the
/// target between them stay as the blank-line phase receives them. The indentation phase moves the later lines of each part
/// (<see cref="Reihitsu.Formatter.Pipeline.Indentation.Utilities.KeptPartLayout"/>) and records here a part whose lines
/// cannot keep their code, which the entry point then lays out as if it were no part.
/// The instance belongs to one run of the pipeline and records what the phases did to the parts, so it is the one mutable
/// fact the formatting context carries
/// </summary>
internal sealed class KeptParts
{
    #region Constants

    /// <summary>
    /// Annotation kind that marks a token of a part; its data names the part and the token's index in it
    /// </summary>
    private const string TokenAnnotationKind = "Reihitsu.KeptPartToken";

    /// <summary>
    /// Annotation kind that marks an outermost node of a part; its data names the part and the node's index in it
    /// </summary>
    private const string NodeAnnotationKind = "Reihitsu.KeptPartNode";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The parts, in the order of their positions in the target
    /// </summary>
    private readonly Part[] _parts;

    /// <summary>
    /// The indexes of the parts that cannot keep their code
    /// </summary>
    private readonly HashSet<int> _failedParts = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="parts">The parts, in the order of their positions in the target</param>
    private KeptParts(Part[] parts)
    {
        _parts = parts;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The spans of the parts in their document, in the order of the parts
    /// </summary>
    public IReadOnlyList<TextSpan> Spans => [.. _parts.Select(static part => part.Span)];

    /// <summary>
    /// The indexes of the parts that cannot keep their code: a part one of whose later lines would start left of the line on
    /// which the target starts (FMT-PIPE-035), or a part a phase changed in a way the part could not be put back from
    /// </summary>
    public IReadOnlyCollection<int> FailedParts => _failedParts;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Marks the parts of a target, which still stands in its document. Each part is the run of the target's tokens whose
    /// spans lie inside one of the given spans; a span that holds no token is no part. For every token of a part, the column
    /// it has in the document and whether it starts its line there are recorded, which the indentation phase reads to move
    /// the part's later lines
    /// </summary>
    /// <param name="target">The target, as it stands in its document</param>
    /// <param name="partSpans">The spans of the parts, none of which overlaps another</param>
    /// <param name="keptParts">The parts</param>
    /// <returns>The target with its parts marked, as a node without a parent</returns>
    public static SyntaxNode Mark(SyntaxNode target, IReadOnlyList<TextSpan> partSpans, out KeptParts keptParts)
    {
        var parts = new List<Part>();
        var tokens = new Dictionary<SyntaxToken, string>();
        var nodes = new Dictionary<SyntaxNode, string>();

        foreach (var span in partSpans.OrderBy(static span => span.Start))
        {
            var partTokens = target.DescendantTokens(span)
                                   .Where(token => token.Span.IsEmpty == false && span.Contains(token.Span))
                                   .ToList();

            if (partTokens.Count == 0)
            {
                continue;
            }

            var partIndex = parts.Count;
            var part = new Part(partTokens.Count, span);

            for (var tokenIndex = 0; tokenIndex < partTokens.Count; tokenIndex++)
            {
                part.OriginalColumns[tokenIndex] = ReihitsuFormatterHelpers.ComputeDocumentColumn(partTokens[tokenIndex]);
                part.StartsLine[tokenIndex] = SyntaxTokenPositionUtilities.IsFirstOnLine(partTokens[tokenIndex]);
                tokens[partTokens[tokenIndex]] = CreateData(partIndex, tokenIndex);
            }

            var partSpan = TextSpan.FromBounds(partTokens[0].SpanStart, partTokens[partTokens.Count - 1].Span.End);
            var nodeIndex = 0;

            foreach (var node in target.DescendantNodes(partSpan).Where(node => node.Span.IsEmpty == false
                                                                                && partSpan.Contains(node.Span)
                                                                                && (node.Parent == null || partSpan.Contains(node.Parent.Span) == false)))
            {
                nodes[node] = CreateData(partIndex, nodeIndex++);
            }

            parts.Add(part);
        }

        keptParts = new KeptParts([.. parts]);

        var markedTarget = target.ReplaceSyntax(nodes.Keys,
                                                (original, rewritten) => rewritten.WithAdditionalAnnotations(new SyntaxAnnotation(NodeAnnotationKind, nodes[original])),
                                                tokens.Keys,
                                                (original, rewritten) => rewritten.WithAdditionalAnnotations(new SyntaxAnnotation(TokenAnnotationKind, tokens[original])),
                                                [],
                                                static (_, rewritten) => rewritten);

        keptParts.Snapshot(markedTarget);

        return markedTarget;
    }

    /// <summary>
    /// Determines whether a node is an outermost node of a part that keeps its code, which no rewriter that changes tokens
    /// visits (FMT-PIPE-035)
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node is an outermost node of a part</returns>
    public static bool IsKeptNode(SyntaxNode node)
    {
        return node.HasAnnotations(NodeAnnotationKind);
    }

    /// <summary>
    /// Removes the marks of the parts from a formatted root
    /// </summary>
    /// <param name="root">The formatted root</param>
    /// <returns>The root without the marks</returns>
    public static SyntaxNode RemoveMarks(SyntaxNode root)
    {
        var nodes = root.GetAnnotatedNodes(NodeAnnotationKind).ToList();
        var tokens = root.GetAnnotatedTokens(TokenAnnotationKind).ToList();

        return nodes.Count == 0 && tokens.Count == 0
                   ? root
                   : root.ReplaceSyntax(nodes,
                                        static (_, rewritten) => rewritten.WithoutAnnotations(NodeAnnotationKind),
                                        tokens,
                                        static (_, rewritten) => rewritten.WithoutAnnotations(TokenAnnotationKind),
                                        [],
                                        static (_, rewritten) => rewritten);
    }

    /// <summary>
    /// Records the code of every part as the given root holds it: the trivia between its tokens. It is what every later
    /// put-back restores
    /// </summary>
    /// <param name="root">The root that holds the parts</param>
    public void Snapshot(SyntaxNode root)
    {
        var tokens = GetTokens(root);

        for (var partIndex = 0; partIndex < _parts.Length; partIndex++)
        {
            if (tokens[partIndex] == null)
            {
                continue;
            }

            for (var tokenIndex = 0; tokenIndex < tokens[partIndex].Length; tokenIndex++)
            {
                _parts[partIndex].LeadingTrivia[tokenIndex] = ToValues(tokens[partIndex][tokenIndex].LeadingTrivia);
                _parts[partIndex].TrailingTrivia[tokenIndex] = ToValues(tokens[partIndex][tokenIndex].TrailingTrivia);
            }
        }
    }

    /// <summary>
    /// Puts the code of every part back as it was kept, after a phase that changes no token of a part: the trivia between two
    /// tokens of a part as it was kept, except in a gap a join removed a line break from, which, like the trivia in front of
    /// the part's first token and behind its last token, keeps what the phase wrote
    /// </summary>
    /// <param name="root">The root a phase returned</param>
    /// <returns>The root with the parts put back</returns>
    public SyntaxNode Restore(SyntaxNode root)
    {
        var tokens = GetTokens(root);
        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        for (var partIndex = 0; partIndex < _parts.Length; partIndex++)
        {
            var part = _parts[partIndex];
            var partTokens = tokens[partIndex];

            if (partTokens == null)
            {
                _failedParts.Add(partIndex);

                continue;
            }

            for (var tokenIndex = 0; tokenIndex < partTokens.Length; tokenIndex++)
            {
                var token = partTokens[tokenIndex];
                var keepsLeadingTrivia = tokenIndex > 0
                                         && part.Joined[tokenIndex - 1] == false
                                         && Matches(token.LeadingTrivia, part.LeadingTrivia[tokenIndex]) == false;
                var keepsTrailingTrivia = tokenIndex < partTokens.Length - 1
                                          && part.Joined[tokenIndex] == false
                                          && Matches(token.TrailingTrivia, part.TrailingTrivia[tokenIndex]) == false;

                if (keepsLeadingTrivia || keepsTrailingTrivia)
                {
                    replacements[token] = token.WithLeadingTrivia(keepsLeadingTrivia ? FromValues(part.LeadingTrivia[tokenIndex]) : token.LeadingTrivia)
                                               .WithTrailingTrivia(keepsTrailingTrivia ? FromValues(part.TrailingTrivia[tokenIndex]) : token.TrailingTrivia);
                }
            }
        }

        return replacements.Count == 0
                   ? root
                   : root.ReplaceTokens(replacements.Keys, (original, _) => replacements[original]);
    }

    /// <summary>
    /// Keeps the parts after one rewriter of the line-break phase. A gap of a part that held a line break in front of the
    /// rewriter and holds none behind it is joined, and keeps what the rewriter wrote from then on — unless the rewriter
    /// moved that line break into the neighbouring gap of the part, across a binary operator, a pattern combinator, or a
    /// comma (FMT-BREAK-017, FMT-BREAK-012), where both gaps are put back as written. Every other gap of the part is put
    /// back, so a line break the rewriter wrote into a part is not written
    /// </summary>
    /// <param name="before">The root the rewriter received</param>
    /// <param name="after">The root the rewriter returned</param>
    /// <returns>The root with the parts kept</returns>
    public SyntaxNode KeepAfterLineBreakRewriter(SyntaxNode before, SyntaxNode after)
    {
        var tokensBefore = GetTokens(before);
        var tokensAfter = GetTokens(after);

        for (var partIndex = 0; partIndex < _parts.Length; partIndex++)
        {
            var part = _parts[partIndex];

            if (tokensBefore[partIndex] is not { } partTokensBefore
                || tokensAfter[partIndex] is not { } partTokensAfter)
            {
                continue;
            }

            var gapCount = partTokensBefore.Length - 1;
            var removed = new bool[gapCount];
            var added = new bool[gapCount];

            for (var gapIndex = 0; gapIndex < gapCount; gapIndex++)
            {
                var breaksBefore = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(partTokensBefore[gapIndex], partTokensBefore[gapIndex + 1]);
                var breaksAfter = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(partTokensAfter[gapIndex], partTokensAfter[gapIndex + 1]);

                removed[gapIndex] = breaksBefore && breaksAfter == false;
                added[gapIndex] = breaksBefore == false && breaksAfter;
            }

            for (var gapIndex = 0; gapIndex < gapCount; gapIndex++)
            {
                if (removed[gapIndex] == false
                    || part.Joined[gapIndex])
                {
                    continue;
                }

                var movedBehindOperator = gapIndex > 0
                                          && added[gapIndex - 1]
                                          && IsLineBreakMovingToken(partTokensBefore[gapIndex]);
                var movedBehindComma = gapIndex + 1 < gapCount
                                       && added[gapIndex + 1]
                                       && IsLineBreakMovingToken(partTokensBefore[gapIndex + 1]);

                if (movedBehindOperator == false
                    && movedBehindComma == false)
                {
                    part.Joined[gapIndex] = true;
                }
            }
        }

        return Restore(after);
    }

    /// <summary>
    /// Keeps the blank lines between two parts after the blank-line phase: in a gap between the last token of one part and
    /// the first token of the next, with no token of the target between them, the trivia stays as the phase received it, so
    /// the phase inserts no blank line there and removes none (FMT-PIPE-035). Then the parts are put back as
    /// <see cref="Restore"/> does
    /// </summary>
    /// <param name="before">The root the blank-line phase received</param>
    /// <param name="after">The root the blank-line phase returned</param>
    /// <returns>The root with the parts and the blank lines between them kept</returns>
    public SyntaxNode KeepBlankLinesBetweenParts(SyntaxNode before, SyntaxNode after)
    {
        var tokensBefore = GetTokens(before);
        var tokensAfter = GetTokens(after);
        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        for (var partIndex = 0; partIndex + 1 < _parts.Length; partIndex++)
        {
            if (tokensBefore[partIndex] is not { } previousBefore
                || tokensBefore[partIndex + 1] is not { } nextBefore
                || tokensAfter[partIndex] is not { } previousAfter
                || tokensAfter[partIndex + 1] is not { } nextAfter)
            {
                continue;
            }

            var lastTokenBefore = previousBefore[previousBefore.Length - 1];

            if (lastTokenBefore.GetNextToken() != nextBefore[0])
            {
                continue;
            }

            var lastTokenAfter = previousAfter[previousAfter.Length - 1];
            var firstTokenAfter = nextAfter[0];

            replacements[lastTokenAfter] = (replacements.TryGetValue(lastTokenAfter, out var replacedLastToken) ? replacedLastToken : lastTokenAfter).WithTrailingTrivia(lastTokenBefore.TrailingTrivia);
            replacements[firstTokenAfter] = (replacements.TryGetValue(firstTokenAfter, out var replacedFirstToken) ? replacedFirstToken : firstTokenAfter).WithLeadingTrivia(nextBefore[0].LeadingTrivia);
        }

        if (replacements.Count > 0)
        {
            after = after.ReplaceTokens(replacements.Keys, (original, _) => replacements[original]);
        }

        return Restore(after);
    }

    /// <summary>
    /// Gets the tokens of every part in a root, each part's tokens in their order
    /// </summary>
    /// <param name="root">The root that holds the parts</param>
    /// <returns>For each part its tokens, or <see langword="null"/> where the root does not hold each of them exactly once</returns>
    public SyntaxToken[][] GetTokens(SyntaxNode root)
    {
        var tokens = new SyntaxToken[_parts.Length][];
        var counts = new int[_parts.Length];

        for (var partIndex = 0; partIndex < _parts.Length; partIndex++)
        {
            tokens[partIndex] = new SyntaxToken[_parts[partIndex].OriginalColumns.Length];
        }

        foreach (var token in root.GetAnnotatedTokens(TokenAnnotationKind))
        {
            ParseData(token.GetAnnotations(TokenAnnotationKind).First().Data, out var partIndex, out var tokenIndex);

            tokens[partIndex][tokenIndex] = token;
            counts[partIndex]++;
        }

        for (var partIndex = 0; partIndex < _parts.Length; partIndex++)
        {
            if (counts[partIndex] != tokens[partIndex].Length
                || tokens[partIndex].Any(static token => token.IsKind(SyntaxKind.None)))
            {
                tokens[partIndex] = null;
            }
        }

        return tokens;
    }

    /// <summary>
    /// Gets the column a token of a part has in the document
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="tokenIndex">The index of the token in the part</param>
    /// <returns>The column of the token in the document</returns>
    public int GetOriginalColumn(int partIndex, int tokenIndex)
    {
        return _parts[partIndex].OriginalColumns[tokenIndex];
    }

    /// <summary>
    /// Determines whether a token of a part starts its line in the document
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="tokenIndex">The index of the token in the part</param>
    /// <returns><see langword="true"/> if the token starts its line in the document</returns>
    public bool StartsLine(int partIndex, int tokenIndex)
    {
        return _parts[partIndex].StartsLine[tokenIndex];
    }

    /// <summary>
    /// Records that a part cannot keep its code
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    public void MarkFailed(int partIndex)
    {
        _failedParts.Add(partIndex);
    }

    /// <summary>
    /// Creates the data of an annotation
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="index">The index of the token or node in the part</param>
    /// <returns>The data</returns>
    private static string CreateData(int partIndex, int index)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", partIndex, index);
    }

    /// <summary>
    /// Records a trivia list as plain values, the kind and the text of each trivia, so that the kept code holds no trivia of
    /// the root (FMT-PIPE-024)
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <returns>The kind and the text of each trivia</returns>
    private static (SyntaxKind Kind, string Text)[] ToValues(SyntaxTriviaList triviaList)
    {
        return [.. triviaList.Select(static trivia => (trivia.Kind(), trivia.ToFullString()))];
    }

    /// <summary>
    /// Determines whether a trivia list holds the kept trivia
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="values">The kind and the text of each kept trivia</param>
    /// <returns><see langword="true"/> if the list holds the same trivia</returns>
    private static bool Matches(SyntaxTriviaList triviaList, (SyntaxKind Kind, string Text)[] values)
    {
        if (triviaList.Count != values.Length)
        {
            return false;
        }

        for (var index = 0; index < values.Length; index++)
        {
            if (triviaList[index].IsKind(values[index].Kind) == false
                || triviaList[index].ToFullString() != values[index].Text)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Creates the kept trivia from the kind and the text of each trivia. A trivia that has a structure, a directive or a
    /// documentation comment, is parsed from its text
    /// </summary>
    /// <param name="values">The kind and the text of each kept trivia</param>
    /// <returns>The trivia</returns>
    private static SyntaxTriviaList FromValues((SyntaxKind Kind, string Text)[] values)
    {
        var triviaList = new List<SyntaxTrivia>(values.Length);

        foreach (var (kind, text) in values)
        {
            switch (kind)
            {
                case SyntaxKind.WhitespaceTrivia:
                    triviaList.Add(SyntaxFactory.Whitespace(text));
                    break;

                case SyntaxKind.EndOfLineTrivia:
                    triviaList.Add(SyntaxFactory.EndOfLine(text));
                    break;

                case SyntaxKind.SingleLineCommentTrivia:
                case SyntaxKind.MultiLineCommentTrivia:
                    triviaList.Add(SyntaxFactory.Comment(text));
                    break;

                case SyntaxKind.DisabledTextTrivia:
                    triviaList.Add(SyntaxFactory.DisabledText(text));
                    break;

                default:
                    triviaList.AddRange(SyntaxFactory.ParseLeadingTrivia(text));
                    break;
            }
        }

        return SyntaxFactory.TriviaList(triviaList);
    }

    /// <summary>
    /// Parses the data of an annotation
    /// </summary>
    /// <param name="data">The data</param>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="index">The index of the token or node in the part</param>
    private static void ParseData(string data, out int partIndex, out int index)
    {
        var separator = data.IndexOf(':');

        partIndex = int.Parse(data.Substring(0, separator), CultureInfo.InvariantCulture);
        index = int.Parse(data.Substring(separator + 1), CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Determines whether the line-break phase moves a line break across a token from one side to the other: a binary
    /// operator or a pattern combinator, in front of which a line break behind it moves (FMT-BREAK-017), or a comma, behind
    /// which a line break in front of it moves (FMT-BREAK-012)
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the phase moves a line break across the token</returns>
    private static bool IsLineBreakMovingToken(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.CommaToken)
               || (token.Parent is BinaryExpressionSyntax binaryExpression && binaryExpression.OperatorToken == token)
               || (token.Parent is BinaryPatternSyntax binaryPattern && binaryPattern.OperatorToken == token);
    }

    #endregion // Methods

    #region Nested types

    /// <summary>
    /// One part and its kept code
    /// </summary>
    private sealed class Part
    {
        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="tokenCount">The number of tokens of the part</param>
        /// <param name="span">The span of the part in its document</param>
        public Part(int tokenCount, TextSpan span)
        {
            Span = span;
            OriginalColumns = new int[tokenCount];
            StartsLine = new bool[tokenCount];
            LeadingTrivia = new (SyntaxKind Kind, string Text)[tokenCount][];
            TrailingTrivia = new (SyntaxKind Kind, string Text)[tokenCount][];
            Joined = new bool[System.Math.Max(0, tokenCount - 1)];
        }

        #endregion // Constructor

        #region Properties

        /// <summary>
        /// The span of the part in its document
        /// </summary>
        public TextSpan Span { get; }

        /// <summary>
        /// The column of each token in the document
        /// </summary>
        public int[] OriginalColumns { get; }

        /// <summary>
        /// Whether each token starts its line in the document
        /// </summary>
        public bool[] StartsLine { get; }

        /// <summary>
        /// The kept leading trivia of each token, as the kind and the text of each trivia (FMT-PIPE-024)
        /// </summary>
        public (SyntaxKind Kind, string Text)[][] LeadingTrivia { get; }

        /// <summary>
        /// The kept trailing trivia of each token, as the kind and the text of each trivia (FMT-PIPE-024)
        /// </summary>
        public (SyntaxKind Kind, string Text)[][] TrailingTrivia { get; }

        /// <summary>
        /// Whether a join removed the line break of each gap between two tokens
        /// </summary>
        public bool[] Joined { get; }

        #endregion // Properties
    }

    #endregion // Nested types
}