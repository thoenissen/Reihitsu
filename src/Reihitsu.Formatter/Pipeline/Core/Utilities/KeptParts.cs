using System.Collections.Generic;
using System.Globalization;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// The parts of a target that the layout-only mode of the node-level entry point formats around (FMT-PIPE-035). Each part
/// keeps its code: after every phase that may change it, the code between its first and its last token is put back as it
/// was kept, so every later phase sees and decides on the part as kept. The trivia in front of a part's first token and
/// behind its last token belongs to the gap around the part and stays the phases'. A line break that the line-break phase
/// removes inside a part by a join is kept removed from then on, and the joined gap is the phases' as well. The structural
/// transforms and the switch-case braces do not change a part, and the blank lines between two parts with no token of the
/// target between them stay as the blank-line phase receives them. Where the caller asks for it, the lines above a part
/// stay with the part as well (FMT-PIPE-037): every line of the leading trivia of the part's first token in front of the
/// part's first line that holds text is put back as it was kept, while the blank lines in front of the first of them stay
/// the phases', and so do the blank lines between them where no phase changed how many lines hold text. The indentation
/// phase moves the later lines of each part and the lines above it
/// (<see cref="Reihitsu.Formatter.Pipeline.Indentation.Utilities.KeptPartLayout"/>) and records here a part whose lines
/// cannot keep their code, which the entry point then lays out as if it were no part, and a part whose lines above cannot
/// stay with it, whose lines above the entry point then leaves to the phases.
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

    /// <summary>
    /// Line that opens a branch the build excludes, in front of which a directive is parsed
    /// </summary>
    private const string ExcludedBranchLine = "#if false\n";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The parts, in the order of their positions in the target
    /// </summary>
    private readonly KeptPart[] _parts;

    /// <summary>
    /// The indexes of the parts that cannot keep their code
    /// </summary>
    private readonly HashSet<int> _failedParts = [];

    /// <summary>
    /// The indexes of the parts whose lines above cannot stay with them
    /// </summary>
    private readonly HashSet<int> _failedLinesAbove = [];

    /// <summary>
    /// Whether every line break inside a part stays in its gap, so that no gap of a part is joined (FMT-PIPE-038)
    /// </summary>
    private readonly bool _keepsLineBreaks;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="parts">The parts, in the order of their positions in the target</param>
    /// <param name="keepsLineBreaks">Whether every line break inside a part stays in its gap (FMT-PIPE-038)</param>
    private KeptParts(KeptPart[] parts, bool keepsLineBreaks)
    {
        _parts = parts;
        _keepsLineBreaks = keepsLineBreaks;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The indexes of the parts that cannot keep their code: a part one of whose later lines would start left of the line on
    /// which the target starts (FMT-PIPE-035), the target's embedded statement when its later lines are not written from it
    /// (RH5120-009), or a part a phase changed in a way the part could not be put back from
    /// </summary>
    public IReadOnlyCollection<int> FailedParts => _failedParts;

    /// <summary>
    /// The indexes of the parts whose lines above cannot stay with them: a part one of whose moving lines above it would
    /// start left of the line on which the target starts (FMT-PIPE-037)
    /// </summary>
    public IReadOnlyCollection<int> FailedLinesAbove => _failedLinesAbove;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Marks the parts of a target, which still stands in its document. Each part is the run of the target's tokens whose
    /// spans lie inside one of the given spans; a span that holds no token is no part. For every token of a part, the column
    /// it has in the document and whether it starts its line there are recorded, which the indentation phase reads to move
    /// the part's later lines. A part whose span is one of the spans whose lines above stay with the part keeps them where
    /// <see cref="SyntaxIndentationUtilities.LinesAboveStayWithPart"/> holds for its first token; otherwise the phases lay those lines out. The tokens and the outermost
    /// nodes of the parts are found and marked in single walks of the target, so the cost grows with the size of the target,
    /// not with the product of its size and the number of parts
    /// </summary>
    /// <param name="target">The target, as it stands in its document</param>
    /// <param name="partSpans">The spans of the parts, none of which overlaps another</param>
    /// <param name="linesAboveSpans">The spans of the parts whose lines above stay with them (FMT-PIPE-037)</param>
    /// <param name="keepsLineBreaks">Whether every line break inside a part stays in its gap (FMT-PIPE-038)</param>
    /// <param name="keptParts">The parts</param>
    /// <returns>The target with its parts marked, as a node without a parent</returns>
    public static SyntaxNode Mark(SyntaxNode target,
                                  IReadOnlyList<TextSpan> partSpans,
                                  IReadOnlyCollection<TextSpan> linesAboveSpans,
                                  bool keepsLineBreaks,
                                  out KeptParts keptParts)
    {
        var spans = partSpans.OrderBy(static span => span.Start).ToArray();
        var spanTokens = GetTokensBySpan(target, spans);
        var text = target.SyntaxTree.GetText();
        var targetFirstToken = target.GetFirstToken();

        var parts = new List<KeptPart>();
        var partBounds = new List<TextSpan>();
        var tokens = new Dictionary<SyntaxToken, string>();

        for (var index = 0; index < spans.Length; index++)
        {
            if (spanTokens[index] is not { } partTokens)
            {
                continue;
            }

            var partIndex = parts.Count;
            var keepsLinesAbove = linesAboveSpans.Contains(spans[index])
                                  && SyntaxIndentationUtilities.LinesAboveStayWithPart(partTokens[0], targetFirstToken, text);
            var part = new KeptPart(partTokens.Count, spans[index], keepsLinesAbove);

            for (var tokenIndex = 0; tokenIndex < partTokens.Count; tokenIndex++)
            {
                part.OriginalColumns[tokenIndex] = ReihitsuFormatterHelpers.ComputeDocumentColumn(partTokens[tokenIndex]);
                part.StartsLine[tokenIndex] = SyntaxTokenPositionUtilities.IsFirstOnLine(partTokens[tokenIndex]);
                tokens[partTokens[tokenIndex]] = CreateData(partIndex, tokenIndex);
            }

            parts.Add(part);
            partBounds.Add(TextSpan.FromBounds(partTokens[0].SpanStart, partTokens[partTokens.Count - 1].Span.End));
        }

        var nodes = GetOutermostNodes(target, partBounds);

        keptParts = new KeptParts([.. parts], keepsLineBreaks);

        var markedTarget = TokenRewriter.RewriteTokensAndNodes(target,
                                                               token => tokens.TryGetValue(token, out var data)
                                                                            ? token.WithAdditionalAnnotations(new SyntaxAnnotation(TokenAnnotationKind,
                                                                                                                                   data))
                                                                            : token,
                                                               (original, rewritten) => nodes.TryGetValue(original, out var data)
                                                                                            ? rewritten.WithAdditionalAnnotations(new SyntaxAnnotation(NodeAnnotationKind,
                                                                                                                                                       data))
                                                                                            : rewritten);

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
    /// Determines whether a token is a token of a part that keeps its code, which no rewriter that changes tokens removes or
    /// replaces (FMT-PIPE-035)
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token is a token of a part</returns>
    public static bool IsKeptToken(SyntaxToken token)
    {
        return token.HasAnnotations(TokenAnnotationKind);
    }

    /// <summary>
    /// Determines whether a node lies inside a part that keeps its code: it is an outermost node of a part, or one of its
    /// ancestors is. A rewriter that changes tokens and visits the owner of such a node, which is no node of a part, as where
    /// a part is a run of the target's own tokens, reads it to leave the node alone (FMT-PIPE-035)
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node lies inside a part</returns>
    public static bool IsInKeptNode(SyntaxNode node)
    {
        return node != null
               && node.AncestorsAndSelf().Any(IsKeptNode);
    }

    /// <summary>
    /// Removes the marks of the parts from a formatted root
    /// </summary>
    /// <param name="root">The formatted root</param>
    /// <returns>The root without the marks</returns>
    public static SyntaxNode RemoveMarks(SyntaxNode root)
    {
        return root.ContainsAnnotations == false
                   ? root
                   : TokenRewriter.RewriteTokensAndNodes(root,
                                                         static token => token.HasAnnotations(TokenAnnotationKind)
                                                                             ? token.WithoutAnnotations(TokenAnnotationKind)
                                                                             : token,
                                                         static (_, rewritten) => rewritten.HasAnnotations(NodeAnnotationKind)
                                                                                      ? rewritten.WithoutAnnotations(NodeAnnotationKind)
                                                                                      : rewritten);
    }

    /// <summary>
    /// Records a range of a trivia list as plain values, the kind and the text of each trivia and whether it is a directive the
    /// build excludes, so that the kept code holds no trivia of the root (FMT-PIPE-024)
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="start">The index of the first trivia</param>
    /// <param name="end">The index behind the last trivia</param>
    /// <returns>The values of each trivia</returns>
    public static (SyntaxKind Kind, string Text, bool IsInactive)[] ToValues(SyntaxTriviaList triviaList, int start, int end)
    {
        var values = new (SyntaxKind Kind, string Text, bool IsInactive)[end - start];

        for (var index = start; index < end; index++)
        {
            values[index - start] = (triviaList[index].Kind(), triviaList[index].ToFullString(), SyntaxTriviaUtilities.IsInactiveDirective(triviaList[index]));
        }

        return values;
    }

    /// <summary>
    /// Determines whether a range of a trivia list holds the kept trivia
    /// </summary>
    /// <param name="triviaList">The trivia list</param>
    /// <param name="start">The index of the first trivia</param>
    /// <param name="end">The index behind the last trivia</param>
    /// <param name="values">The values of each kept trivia (<see cref="ToValues"/>)</param>
    /// <returns><see langword="true"/> if the range holds the same trivia</returns>
    public static bool Matches(SyntaxTriviaList triviaList, int start, int end, (SyntaxKind Kind, string Text, bool IsInactive)[] values)
    {
        if (end - start != values.Length)
        {
            return false;
        }

        for (var index = 0; index < values.Length; index++)
        {
            if (triviaList[start + index].IsKind(values[index].Kind) == false
                || triviaList[start + index].ToFullString() != values[index].Text)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Creates the kept trivia from their values. A trivia that has a structure, a directive or a documentation comment, is
    /// parsed from its text, a directive behind the directives it needs in front of it to be read as the one that was kept
    /// </summary>
    /// <param name="values">The values of each kept trivia (<see cref="ToValues"/>)</param>
    /// <returns>The trivia</returns>
    public static SyntaxTriviaList FromValues((SyntaxKind Kind, string Text, bool IsInactive)[] values)
    {
        var triviaList = new List<SyntaxTrivia>(values.Length);

        foreach (var (kind, text, isInactive) in values)
        {
            switch (kind)
            {
                case SyntaxKind.WhitespaceTrivia:
                    {
                        triviaList.Add(SyntaxFactory.Whitespace(text));
                    }
                    break;

                case SyntaxKind.EndOfLineTrivia:
                    {
                        triviaList.Add(SyntaxFactory.EndOfLine(text));
                    }
                    break;

                case SyntaxKind.SingleLineCommentTrivia:
                case SyntaxKind.MultiLineCommentTrivia:
                    {
                        triviaList.Add(SyntaxFactory.Comment(text));
                    }
                    break;

                case SyntaxKind.DisabledTextTrivia:
                    {
                        triviaList.Add(SyntaxFactory.DisabledText(text));
                    }
                    break;

                default:
                    {
                        var directivesInFront = GetDirectivesInFront(kind, isInactive);

                        triviaList.AddRange(SyntaxFactory.ParseLeadingTrivia(string.Concat(directivesInFront) + text).Skip(directivesInFront.Length));
                    }
                    break;
            }
        }

        return SyntaxFactory.TriviaList(triviaList);
    }

    /// <summary>
    /// Records the code of every part as the given root holds it: the trivia between its tokens, and the lines above a part
    /// that keeps them. It is what every later put-back restores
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
                var token = tokens[partIndex][tokenIndex];

                _parts[partIndex].LeadingTrivia[tokenIndex] = ToValues(token.LeadingTrivia, 0, token.LeadingTrivia.Count);
                _parts[partIndex].TrailingTrivia[tokenIndex] = ToValues(token.TrailingTrivia, 0, token.TrailingTrivia.Count);
            }

            if (_parts[partIndex].KeepsLinesAbove)
            {
                _parts[partIndex].LinesAbove = KeptLinesAbove.Record(tokens[partIndex][0].LeadingTrivia);
            }
        }
    }

    /// <summary>
    /// Gets the spans of the parts in their document
    /// </summary>
    /// <returns>The spans, in the order of the parts</returns>
    public IReadOnlyList<TextSpan> GetSpans()
    {
        return [.. _parts.Select(static part => part.Span)];
    }

    /// <summary>
    /// Puts the code of every part back as it was kept, after a phase that changes no token of a part: the trivia between two
    /// tokens of a part as it was kept, except in a gap a join removed a line break from, which, like the trivia in front of
    /// the part's first token and behind its last token, keeps what the phase wrote — apart from the lines above a part that
    /// keeps them, which are put back as kept (<see cref="KeptLinesAbove.TryRestore"/>)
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

            CollectRestoredTokens(part, partTokens, replacements);
        }

        return Replace(root, replacements);
    }

    /// <summary>
    /// Keeps the parts after one rewriter of the line-break phase. A gap of a part that held a line break in front of the
    /// rewriter and holds none behind it is joined, and keeps what the rewriter wrote from then on — unless the rewriter
    /// moved that line break across a single token: it wrote one into the gap on the other side of a token next to the
    /// gap, which held none, whatever the token's kind (FMT-BREAK-012, FMT-BREAK-017, FMT-BREAK-018). Then both gaps are
    /// put back as written, whatever the rewriter wrote on the other side of the removed line break. A part in which the
    /// rewriter moved a line break across two or more tokens on one line and across a single token on neither side, such
    /// as the chain layout's move in front of <c>?.</c> (FMT-BREAK-019), is recorded as a part that cannot keep its code.
    /// Every other gap of the part is put back, so a line break the rewriter wrote into a part is not written; one it wrote into
    /// a joined gap puts the gap back as written, since the layout keeps a line break there. Where every
    /// line break inside a part stays (FMT-PIPE-038), no gap is joined and no part is recorded for a move: every gap is put
    /// back as written
    /// </summary>
    /// <param name="before">The root the rewriter received</param>
    /// <param name="after">The root the rewriter returned</param>
    /// <returns>The root with the parts kept</returns>
    public SyntaxNode KeepAfterLineBreakRewriter(SyntaxNode before, SyntaxNode after)
    {
        if (_keepsLineBreaks)
        {
            return Restore(after);
        }

        var tokensBefore = GetTokens(before);
        var tokensAfter = GetTokens(after);

        for (var partIndex = 0; partIndex < _parts.Length; partIndex++)
        {
            if (tokensBefore[partIndex] is not { } partTokensBefore
                || tokensAfter[partIndex] is not { } partTokensAfter)
            {
                continue;
            }

            MarkJoinedGaps(partIndex, partTokensBefore, partTokensAfter);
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

            replacements[lastTokenAfter] = (replacements.TryGetValue(lastTokenAfter, out var replacedLastToken)
                                                ? replacedLastToken
                                                : lastTokenAfter).WithTrailingTrivia(lastTokenBefore.TrailingTrivia);
            replacements[firstTokenAfter] = (replacements.TryGetValue(firstTokenAfter, out var replacedFirstToken)
                                                 ? replacedFirstToken
                                                 : firstTokenAfter).WithLeadingTrivia(nextBefore[0].LeadingTrivia);
        }

        return Restore(Replace(after, replacements));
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
                || Array.Exists(tokens[partIndex], static token => token.IsKind(SyntaxKind.None)))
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
    /// Gets the column a token has in the document when it is a token of a part
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="column">The column of the token in the document</param>
    /// <returns><see langword="true"/> if the token is a token of a part</returns>
    public bool TryGetOriginalColumn(SyntaxToken token, out int column)
    {
        if (token.GetAnnotations(TokenAnnotationKind).FirstOrDefault() is not { } annotation)
        {
            column = 0;

            return false;
        }

        ParseData(annotation.Data, out var partIndex, out var tokenIndex);

        column = GetOriginalColumn(partIndex, tokenIndex);

        return true;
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
    /// Determines whether the lines above a part stay with it (FMT-PIPE-037)
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    /// <returns><see langword="true"/> if the lines above the part stay with it</returns>
    public bool KeepsLinesAbove(int partIndex)
    {
        return _parts[partIndex].KeepsLinesAbove;
    }

    /// <summary>
    /// Records that the lines above a part cannot stay with it
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    public void MarkLinesAboveFailed(int partIndex)
    {
        _failedLinesAbove.Add(partIndex);
    }

    /// <summary>
    /// Gets the tokens of a target that lie inside each of the given spans, in one walk of the target: the spans and the
    /// tokens are both in text order and the spans do not overlap
    /// </summary>
    /// <param name="target">The target</param>
    /// <param name="spans">The spans, in text order, none of which overlaps another</param>
    /// <returns>For each span its tokens, or <see langword="null"/> where it holds none</returns>
    private static List<SyntaxToken>[] GetTokensBySpan(SyntaxNode target, TextSpan[] spans)
    {
        var spanTokens = new List<SyntaxToken>[spans.Length];
        var spanIndex = 0;

        foreach (var token in target.DescendantTokens().Where(static token => token.Span.IsEmpty == false))
        {
            while (spanIndex < spans.Length
                   && spans[spanIndex].End < token.Span.End)
            {
                spanIndex++;
            }

            if (spanIndex == spans.Length)
            {
                break;
            }

            if (spans[spanIndex].Contains(token.Span))
            {
                (spanTokens[spanIndex] ??= []).Add(token);
            }
        }

        return spanTokens;
    }

    /// <summary>
    /// Gets the outermost nodes inside each part, in one walk of the target that does not descend into a node inside a part,
    /// so every node inside a part it reaches is an outermost one
    /// </summary>
    /// <param name="target">The target</param>
    /// <param name="partBounds">The spans of the parts, from the first through the last token of each, in text order</param>
    /// <returns>The data of the annotation of each outermost node, which names its part and its index in it</returns>
    private static Dictionary<SyntaxNode, string> GetOutermostNodes(SyntaxNode target, List<TextSpan> partBounds)
    {
        var nodes = new Dictionary<SyntaxNode, string>();
        var nodeCounts = new int[partBounds.Count];

        foreach (var node in target.DescendantNodes(descendant => FindContainingPart(partBounds, descendant.Span) < 0))
        {
            if (node.Span.IsEmpty == false
                && FindContainingPart(partBounds, node.Span) is var partIndex and >= 0)
            {
                nodes[node] = CreateData(partIndex, nodeCounts[partIndex]++);
            }
        }

        return nodes;
    }

    /// <summary>
    /// Replaces tokens of a root in one walk of its tree, at a cost that grows with the number of its tokens rather than
    /// with the product of that number and the number of replaced tokens, as a replacement call's would
    /// </summary>
    /// <param name="root">The root</param>
    /// <param name="replacements">The replacement of each token of the root that changes</param>
    /// <returns>The root with the tokens replaced</returns>
    private static SyntaxNode Replace(SyntaxNode root, Dictionary<SyntaxToken, SyntaxToken> replacements)
    {
        return replacements.Count == 0
                   ? root
                   : TokenRewriter.RewriteTokens(root, token => replacements.TryGetValue(token, out var replacement) ? replacement : token);
    }

    /// <summary>
    /// Finds the part whose span, from its first through its last token, contains a span
    /// </summary>
    /// <param name="partBounds">The spans of the parts, in text order, none of which overlaps another</param>
    /// <param name="span">The span</param>
    /// <returns>The index of the part, or -1 when no part contains the span</returns>
    private static int FindContainingPart(List<TextSpan> partBounds, TextSpan span)
    {
        var low = 0;
        var high = partBounds.Count - 1;

        while (low <= high)
        {
            var middle = low + ((high - low) / 2);

            if (partBounds[middle].End < span.End)
            {
                low = middle + 1;
            }
            else if (partBounds[middle].Start > span.Start)
            {
                high = middle - 1;
            }
            else
            {
                return middle;
            }
        }

        return -1;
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
    /// Gets the directives in front of which the text of a structured trivia is parsed as the trivia that was kept: an open
    /// excluded branch for an inactive directive, and an open region or branch for a directive that closes or continues one,
    /// which the parser otherwise reads as misplaced
    /// </summary>
    /// <param name="kind">The kind of the kept trivia</param>
    /// <param name="isInactive">Whether the kept trivia is a directive the build excludes</param>
    /// <returns>The lines of the directives, each of which the parser gives as one trivia</returns>
    private static string[] GetDirectivesInFront(SyntaxKind kind, bool isInactive)
    {
        string[] excludedBranch = isInactive ? [ExcludedBranchLine] : [];

        return kind switch
               {
                   SyntaxKind.EndRegionDirectiveTrivia => [.. excludedBranch, "#region\n"],
                   SyntaxKind.ElifDirectiveTrivia => [.. excludedBranch, ExcludedBranchLine],
                   SyntaxKind.ElseDirectiveTrivia => [.. excludedBranch, ExcludedBranchLine],
                   SyntaxKind.EndIfDirectiveTrivia => [.. excludedBranch, ExcludedBranchLine],
                   _ => excludedBranch
               };
    }

    /// <summary>
    /// Collects the tokens of one part whose trivia has to be put back as it was kept
    /// </summary>
    /// <param name="part">The part</param>
    /// <param name="partTokens">The tokens of the part in the root a phase returned</param>
    /// <param name="replacements">The replacements, to which each token that changes is added</param>
    private static void CollectRestoredTokens(KeptPart part, SyntaxToken[] partTokens, Dictionary<SyntaxToken, SyntaxToken> replacements)
    {
        for (var tokenIndex = 0; tokenIndex < partTokens.Length; tokenIndex++)
        {
            var token = partTokens[tokenIndex];
            var leadingTrivia = token.LeadingTrivia;
            var keepsLeadingTrivia = tokenIndex > 0
                                     && part.Joined[tokenIndex - 1] == false
                                     && Matches(token.LeadingTrivia, 0, token.LeadingTrivia.Count, part.LeadingTrivia[tokenIndex]) == false;
            var keepsLinesAbove = tokenIndex == 0
                                  && part.LinesAbove != null
                                  && KeptLinesAbove.TryRestore(token.LeadingTrivia, part.LinesAbove, out leadingTrivia);
            var keepsTrailingTrivia = tokenIndex < partTokens.Length - 1
                                      && part.Joined[tokenIndex] == false
                                      && Matches(token.TrailingTrivia, 0, token.TrailingTrivia.Count, part.TrailingTrivia[tokenIndex]) == false;

            if (keepsLeadingTrivia || keepsLinesAbove || keepsTrailingTrivia)
            {
                replacements[token] = token.WithLeadingTrivia(keepsLeadingTrivia ? FromValues(part.LeadingTrivia[tokenIndex]) : leadingTrivia)
                                           .WithTrailingTrivia(keepsTrailingTrivia
                                                                   ? FromValues(part.TrailingTrivia[tokenIndex])
                                                                   : token.TrailingTrivia);
            }
        }
    }

    /// <summary>
    /// Gets the number of tokens between a gap and the nearest gap on one side of it that held or holds a line break, where
    /// that gap held none in front of the rewriter and holds one behind it
    /// </summary>
    /// <param name="breaksBefore">For each gap whether it held a line break in front of the rewriter</param>
    /// <param name="breaksAfter">For each gap whether it holds a line break behind the rewriter</param>
    /// <param name="gapIndex">The index of the gap</param>
    /// <param name="direction">-1 to search the gaps in front of the gap, 1 to search the gaps behind it</param>
    /// <returns>The number of tokens between the two gaps, or 0 when the nearest such gap gained no line break or there is none</returns>
    private static int GetDistanceToAddedLineBreak(bool[] breaksBefore, bool[] breaksAfter, int gapIndex, int direction)
    {
        for (var otherIndex = gapIndex + direction; otherIndex >= 0 && otherIndex < breaksBefore.Length; otherIndex += direction)
        {
            if (breaksBefore[otherIndex]
                || breaksAfter[otherIndex])
            {
                return breaksBefore[otherIndex] == false
                           ? (otherIndex - gapIndex) * direction
                           : 0;
            }
        }

        return 0;
    }

    /// <summary>
    /// Records the gaps of one part from which a rewriter of the line-break phase removed a line break by a join, and records
    /// a part that cannot keep its code because the rewriter moved a line break across more than one token. The outcome is
    /// read from the rewriter's result, not from the kinds of the tokens: on each side of a removed line break, the nearest
    /// gap that held or holds a line break is found, so that only tokens on one line separate the two gaps. The outcomes are
    /// decided in a fixed order (FMT-PIPE-035). Where the gap on either side gained a line break across a single token, the
    /// line break was moved and the gaps are put back as written, whatever the other side gained. Otherwise, where neither
    /// side gained one, the line break was joined. Otherwise one side gained a line break across two or more tokens, the
    /// line break was neither moved across one token nor joined, and the part is laid out as if it were no part
    /// </summary>
    /// <param name="partIndex">The index of the part</param>
    /// <param name="partTokensBefore">The tokens of the part in the root the rewriter received</param>
    /// <param name="partTokensAfter">The tokens of the part in the root the rewriter returned</param>
    private void MarkJoinedGaps(int partIndex, SyntaxToken[] partTokensBefore, SyntaxToken[] partTokensAfter)
    {
        var part = _parts[partIndex];
        var gapCount = partTokensBefore.Length - 1;
        var breaksBefore = new bool[gapCount];
        var breaksAfter = new bool[gapCount];

        for (var gapIndex = 0; gapIndex < gapCount; gapIndex++)
        {
            breaksBefore[gapIndex] = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(partTokensBefore[gapIndex], partTokensBefore[gapIndex + 1]);
            breaksAfter[gapIndex] = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(partTokensAfter[gapIndex], partTokensAfter[gapIndex + 1]);
        }

        for (var gapIndex = 0; gapIndex < gapCount; gapIndex++)
        {
            if (part.Joined[gapIndex]
                && breaksAfter[gapIndex])
            {
                part.Joined[gapIndex] = false;

                continue;
            }

            if (breaksBefore[gapIndex] == false
                || breaksAfter[gapIndex]
                || part.Joined[gapIndex])
            {
                continue;
            }

            var previousDistance = GetDistanceToAddedLineBreak(breaksBefore, breaksAfter, gapIndex, -1);
            var nextDistance = GetDistanceToAddedLineBreak(breaksBefore, breaksAfter, gapIndex, 1);

            if (previousDistance == 1
                || nextDistance == 1)
            {
                continue;
            }

            if (previousDistance == 0
                && nextDistance == 0)
            {
                part.Joined[gapIndex] = true;
            }
            else
            {
                MarkFailed(partIndex);
            }
        }
    }

    #endregion // Methods
}