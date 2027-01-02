using System.Collections.Generic;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// Compares the tree a formatter phase returned with the tree its text gives when it is parsed again with the parse options
/// of the tree the formatter was given: the same nodes in the same structure, the same tokens with the same kinds, texts,
/// values, and places, no syntax error, and every comment, documentation comment, directive, and disabled-text span as trivia of
/// the same token on the same side. Whitespace and line breaks are not compared beyond their places, which equal texts
/// already fix. Given the source, the comparison accepts the one exception of FMT-PIPE-021, two <c>///</c> comments the text
/// reads as one (<see cref="SeparatedDocumentationComments"/>), and no other difference
/// </summary>
internal static class PhaseTreeRoundTrip
{
    #region Methods

    /// <summary>
    /// Runs the production pipeline on the root with an observer and describes every phase whose returned tree differs from
    /// the tree its text parses back to, and, when the root carries no elastic trivia, every phase whose returned tree
    /// carries some (FMT-PIPE-034): a phase that keeps none from its input and returns some has added it
    /// </summary>
    /// <param name="root">The root of the tree the formatter was given</param>
    /// <param name="context">The formatting context</param>
    /// <param name="parseOptions">The parse options of the tree the formatter was given</param>
    /// <returns>The result of the pipeline, with its final output or its refusal, and one description per phase that does not round-trip or adds elastic trivia</returns>
    public static (FormattingResult<SyntaxNode> Result, IReadOnlyList<string> Failures) ExecuteAndCompare(SyntaxNode root,
                                                                                                          FormattingContext context,
                                                                                                          CSharpParseOptions parseOptions)
    {
        var failures = new List<string>();
        var checksElasticTrivia = FindElasticTrivia(root) == null;

        var result = FormattingPipeline.Execute(root,
                                                context,
                                                (phaseName, _, after) =>
                                                {
                                                    var difference = FindDifference(after, parseOptions, root);

                                                    if (difference != null)
                                                    {
                                                        failures.Add($"The output of {phaseName} does not parse back to its tree (FMT-PIPE-021): {difference}");
                                                    }

                                                    var elastic = checksElasticTrivia
                                                                      ? FindElasticTrivia(after)
                                                                      : null;

                                                    if (elastic != null)
                                                    {
                                                        failures.Add($"The output of {phaseName} carries elastic trivia its input did not carry (FMT-PIPE-034): {elastic}");
                                                    }
                                                },
                                                CancellationToken.None);

        return (result, failures);
    }

    /// <summary>
    /// Describes every trivia Roslyn marks as elastic in the tree, on every token, also on a token inside a directive or a
    /// documentation comment
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <returns>One line per elastic trivia, or <see langword="null"/> when the tree carries none</returns>
    public static string FindElasticTrivia(SyntaxNode root)
    {
        var elastic = root.DescendantTrivia(_ => true, descendIntoTrivia: true)
                          .Where(trivia => trivia.HasAnnotation(SyntaxAnnotation.ElasticAnnotation))
                          .Select(trivia => $"{(trivia.Token.LeadingTrivia.Contains(trivia) ? "leading" : "trailing")} {(SyntaxKind)trivia.RawKind} of token {trivia.Token.Kind()} '{trivia.Token.Text}' at {trivia.Token.SpanStart}")
                          .ToList();

        return elastic.Count == 0
                   ? null
                   : string.Join(Environment.NewLine, elastic);
    }

    /// <summary>
    /// Parses the text of the phase's tree again and describes the first difference between the two trees
    /// </summary>
    /// <param name="phaseOutput">The tree a phase returned</param>
    /// <param name="parseOptions">The parse options of the tree the formatter was given</param>
    /// <param name="source">The root of the tree the formatter was given, or <see langword="null"/> to accept no difference at all</param>
    /// <returns>A description of the first difference, or <see langword="null"/> when the trees are the same</returns>
    public static string FindDifference(SyntaxNode phaseOutput, CSharpParseOptions parseOptions, SyntaxNode source = null)
    {
        var separatedComments = source == null
                                    ? null
                                    : new Lazy<SeparatedDocumentationComments>(() => new SeparatedDocumentationComments(source));
        var text = phaseOutput.ToFullString();
        var reparsed = CSharpSyntaxTree.ParseText(text, parseOptions).GetRoot();

        foreach (var diagnostic in reparsed.GetDiagnostics())
        {
            if (diagnostic.Severity == DiagnosticSeverity.Error)
            {
                return $"the text has a syntax error: {diagnostic}{Environment.NewLine}{text}";
            }
        }

        var expected = phaseOutput.DescendantNodesAndTokensAndSelf().ToList();
        var actual = reparsed.DescendantNodesAndTokensAndSelf().ToList();

        for (var index = 0; index < Math.Min(expected.Count, actual.Count); index++)
        {
            var difference = CompareElements(expected[index], actual[index], separatedComments);

            if (difference != null)
            {
                return $"{difference} at line {GetLine(text, expected[index].Span.Start)}{Environment.NewLine}{text}";
            }
        }

        if (expected.Count != actual.Count)
        {
            return $"the tree has {expected.Count} nodes and tokens, the reparsed text {actual.Count}{Environment.NewLine}{text}";
        }

        return null;
    }

    /// <summary>
    /// Compares two elements at the same position of the pre-order walk of both trees
    /// </summary>
    /// <param name="expected">The element of the phase's tree</param>
    /// <param name="actual">The element of the reparsed tree</param>
    /// <param name="separatedComments">The comments of the source that may stay apart, or <see langword="null"/></param>
    /// <returns>A description of the difference, or <see langword="null"/></returns>
    private static string CompareElements(SyntaxNodeOrToken expected,
                                          SyntaxNodeOrToken actual,
                                          Lazy<SeparatedDocumentationComments> separatedComments)
    {
        if (expected.IsToken != actual.IsToken
            || expected.RawKind != actual.RawKind)
        {
            return $"the tree holds {Describe(expected)} where the reparsed text holds {Describe(actual)}";
        }

        if (expected.Span != actual.Span)
        {
            return $"{Describe(expected)} spans {expected.Span} in the tree and {actual.Span} in the reparsed text";
        }

        if (expected.IsNode)
        {
            var expectedChildren = expected.AsNode().ChildNodesAndTokens().Count;
            var actualChildren = actual.AsNode().ChildNodesAndTokens().Count;

            return expectedChildren == actualChildren
                       ? null
                       : $"{Describe(expected)} has {expectedChildren} children in the tree and {actualChildren} in the reparsed text";
        }

        var expectedToken = expected.AsToken();
        var actualToken = actual.AsToken();

        if (expectedToken.Text != actualToken.Text
            || expectedToken.IsMissing != actualToken.IsMissing)
        {
            return $"the tree holds {Describe(expected)} where the reparsed text holds {Describe(actual)}";
        }

        if (HaveSameValue(expectedToken, actualToken) == false)
        {
            return $"{Describe(expected)} stands for {DescribeValue(expectedToken)} in the tree and for {DescribeValue(actualToken)} in the reparsed text";
        }

        var leading = CompareTrivia(GetOwnedLeadingTrivia(expectedToken, separatedComments), GetOwnedTrivia(actualToken.LeadingTrivia));

        if (leading != null)
        {
            return $"the leading trivia of {Describe(expected)} differ: {leading}";
        }

        var trailing = CompareTrivia(GetOwnedTrivia(expectedToken.TrailingTrivia), GetOwnedTrivia(actualToken.TrailingTrivia));

        return trailing == null
                   ? null
                   : $"the trailing trivia of {Describe(expected)} differ: {trailing}";
    }

    /// <summary>
    /// Determines whether two tokens stand for the same value: the same value text, and values of the same type that are
    /// equal, element by element for an array such as the bytes of a UTF-8 string literal
    /// </summary>
    /// <param name="expected">The token of the phase's tree</param>
    /// <param name="actual">The token of the reparsed tree</param>
    /// <returns><see langword="true"/> when both tokens stand for the same value</returns>
    private static bool HaveSameValue(SyntaxToken expected, SyntaxToken actual)
    {
        if (expected.ValueText != actual.ValueText)
        {
            return false;
        }

        var expectedValue = expected.Value;
        var actualValue = actual.Value;

        if (expectedValue == null
            || actualValue == null)
        {
            return expectedValue == null && actualValue == null;
        }

        if (expectedValue.GetType() != actualValue.GetType())
        {
            return false;
        }

        return expectedValue is Array expectedArray
                   ? expectedArray.Cast<object>().SequenceEqual(((Array)actualValue).Cast<object>())
                   : expectedValue.Equals(actualValue);
    }

    /// <summary>
    /// Describes the value of a token by its value text and the type of its value
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns>The description</returns>
    private static string DescribeValue(SyntaxToken token)
    {
        return $"'{token.ValueText.Replace("\r", "\\r").Replace("\n", "\\n")}' ({token.Value?.GetType().Name ?? "no value"})";
    }

    /// <summary>
    /// Compares the comments, documentation comments, directives, disabled-text spans, and skipped tokens of one side of
    /// a token in both trees
    /// </summary>
    /// <param name="expectedItems">The described trivia of the phase's tree</param>
    /// <param name="actualItems">The described trivia of the reparsed tree</param>
    /// <returns>A description of the difference, or <see langword="null"/></returns>
    private static string CompareTrivia(List<string> expectedItems, List<string> actualItems)
    {
        return expectedItems.SequenceEqual(actualItems)
                   ? null
                   : $"[{string.Join(", ", expectedItems)}] in the tree, [{string.Join(", ", actualItems)}] in the reparsed text";
    }

    /// <summary>
    /// Returns the trivia whose owner FMT-PIPE-021 compares: every trivia that is neither whitespace nor a line break
    /// </summary>
    /// <param name="triviaList">The trivia of one side of a token</param>
    /// <returns>The kind and text of each such trivia</returns>
    private static List<string> GetOwnedTrivia(SyntaxTriviaList triviaList)
    {
        return triviaList.Where(IsOwned)
                         .Select(trivia => DescribeOwnedTrivia(trivia.Kind(), trivia.ToFullString()))
                         .ToList();
    }

    /// <summary>
    /// Returns the owned leading trivia of a token of the phase's tree, with every two <c>///</c> comments that may stay apart
    /// described as the one comment the text reads as
    /// </summary>
    /// <param name="token">The token of the phase's tree</param>
    /// <param name="separatedComments">The comments of the source that may stay apart, or <see langword="null"/></param>
    /// <returns>The kind and text of each such trivia</returns>
    private static List<string> GetOwnedLeadingTrivia(SyntaxToken token, Lazy<SeparatedDocumentationComments> separatedComments)
    {
        var triviaList = token.LeadingTrivia;
        var items = new List<(SyntaxKind Kind, string Text)>();
        var previousIndex = -1;

        for (var index = 0; index < triviaList.Count; index++)
        {
            var trivia = triviaList[index];

            if (IsOwned(trivia) == false)
            {
                continue;
            }

            if (previousIndex >= 0
                && trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                && separatedComments?.Value.MayStayApart(token, previousIndex, index) == true)
            {
                var textBetween = string.Concat(triviaList.Skip(previousIndex + 1)
                                                          .Take(index - previousIndex - 1)
                                                          .Select(between => between.ToFullString()));

                items[^1] = (trivia.Kind(), $"{items[^1].Text}{textBetween}{trivia.ToFullString()}");
            }
            else
            {
                items.Add((trivia.Kind(), trivia.ToFullString()));
            }

            previousIndex = index;
        }

        return items.ConvertAll(item => DescribeOwnedTrivia(item.Kind, item.Text));
    }

    /// <summary>
    /// Determines whether FMT-PIPE-021 compares the owner of a trivia
    /// </summary>
    /// <param name="trivia">The trivia</param>
    /// <returns><see langword="true"/> when the trivia is neither whitespace nor a line break</returns>
    private static bool IsOwned(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
               && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false;
    }

    /// <summary>
    /// Describes a trivia by its kind and its text
    /// </summary>
    /// <param name="kind">The kind</param>
    /// <param name="text">The text</param>
    /// <returns>The description</returns>
    private static string DescribeOwnedTrivia(SyntaxKind kind, string text)
    {
        return $"{kind} '{text.Replace("\r", "\\r").Replace("\n", "\\n")}'";
    }

    /// <summary>
    /// Describes a node or token by its kind and, for a token, its text
    /// </summary>
    /// <param name="element">The node or token</param>
    /// <returns>The description</returns>
    private static string Describe(SyntaxNodeOrToken element)
    {
        return element.IsToken
                   ? $"token {(SyntaxKind)element.RawKind} '{element.AsToken().Text}'"
                   : $"node {(SyntaxKind)element.RawKind}";
    }

    /// <summary>
    /// Returns the one-based line of a position in the text
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="position">The position</param>
    /// <returns>The line</returns>
    private static int GetLine(string text, int position)
    {
        var line = 1;

        for (var index = 0; index < position && index < text.Length; index++)
        {
            if (text[index] == '\n')
            {
                line++;
            }
        }

        return line;
    }

    #endregion // Methods
}