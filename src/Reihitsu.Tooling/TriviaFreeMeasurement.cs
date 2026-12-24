using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// Measures one file for the trivia-free goal: the file without comments, F, is formatted to A; F's tokens written again with
/// only the separators the lexer needs, M, are formatted to B; the file passes when A and B are the same text apart from line
/// endings, the end of the file, and its accepted gaps. Where they differ, every gap between two tokens is compared, as both
/// have F's tokens
/// </summary>
internal static class TriviaFreeMeasurement
{
    #region Constants

    /// <summary>
    /// Number of characters an example shows on each side of its gap
    /// </summary>
    private const int ExampleWindow = 220;

    /// <summary>
    /// Width a gap is given for trivia other than whitespace and line breaks, so that such a gap never compares equal
    /// </summary>
    private const int OtherTriviaWidth = 1000;

    /// <summary>
    /// Number of characters a line may have, its indentation included and its line ending not, for an authored wrap on it to
    /// be accepted. It is the formatter's default maximum line length, which both outputs are formatted with (FMT-PIPE-040)
    /// </summary>
    private const int LineLimit = 150;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Measures one file
    /// </summary>
    /// <param name="source">Text of the file</param>
    /// <param name="path">Path of the file relative to its corpus, with forward slashes</param>
    /// <param name="options">Parse options the command-line tool parses the file with</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The measurement of the file</returns>
    public static TriviaFreeFileResult Measure(string source, string path, CSharpParseOptions options, CancellationToken cancellationToken)
    {
        var tree = CSharpSyntaxTree.ParseText(source, options, path, cancellationToken: cancellationToken);
        var skipStatus = GetSkipStatus(ReihitsuFormatter.GetDocumentSkipReason(tree, cancellationToken));

        if (skipStatus != null)
        {
            return CreateResult(path, skipStatus.Value);
        }

        var root = tree.GetRoot(cancellationToken);
        var hasOnlyRegions = root.ContainsDirectives
                             && GetDirectives(root).All(directive => directive.Kind() is SyntaxKind.RegionDirectiveTrivia
                                                                                      or SyntaxKind.EndRegionDirectiveTrivia);
        var withoutComments = CSharpSyntaxTree.ParseText(TriviaFreeCommentRemover.Remove(root, hasOnlyRegions).ToFullString(),
                                                         options,
                                                         path,
                                                         cancellationToken: cancellationToken);
        var withoutCommentsRoot = withoutComments.GetRoot(cancellationToken);
        var tokens = GetTokens(withoutCommentsRoot);

        if (HasErrors(withoutComments, cancellationToken) || HaveSameTokens(tokens, GetTokens(root)) == false)
        {
            return CreateResult(path, TriviaFreeFileStatus.CommentRemovalFailed);
        }

        if (withoutCommentsRoot.ContainsDirectives)
        {
            var directives = GetDirectives(withoutCommentsRoot).Select(directive => "#"
                                                                                    + ((DirectiveTriviaSyntax)directive.GetStructure()).DirectiveNameToken.Text)
                                                               .Distinct(StringComparer.Ordinal)
                                                               .Order(StringComparer.Ordinal);

            return new TriviaFreeFileResult(path, TriviaFreeFileStatus.ExcludedForDirectives, string.Join(", ", directives), []);
        }

        var minified = TriviaFreeMinifier.Minify(withoutComments, options, cancellationToken);

        if (minified == null)
        {
            return CreateResult(path, TriviaFreeFileStatus.MinifierFailed);
        }

        var minifiedTree = CSharpSyntaxTree.ParseText(minified, options, path, cancellationToken: cancellationToken);
        var written = Format(withoutComments, cancellationToken);
        var triviaFree = Format(minifiedTree, cancellationToken);

        if (written.Status != TriviaFreeFileStatus.Passed)
        {
            return new TriviaFreeFileResult(path, written.Status, "written file: " + written.Detail, []);
        }

        if (triviaFree.Status != TriviaFreeFileStatus.Passed)
        {
            return new TriviaFreeFileResult(path, triviaFree.Status, "trivia-free form: " + triviaFree.Detail, []);
        }

        return Compare(path, written.Output, triviaFree.Output, minifiedTree, tokens, options, cancellationToken);
    }

    /// <summary>
    /// Gets the tokens of a tree, without the tokens inside trivia
    /// </summary>
    /// <param name="root">Root of the tree</param>
    /// <returns>The tokens, the end-of-file token included</returns>
    internal static List<SyntaxToken> GetTokens(SyntaxNode root)
    {
        return root.DescendantTokens(descendIntoTrivia: false).ToList();
    }

    /// <summary>
    /// Compares both formatted outputs gap by gap, and as text apart from the accepted gaps: the file passes when every
    /// differing gap is accepted and the texts are the same once A takes B's trivia in those gaps
    /// </summary>
    /// <param name="path">Path of the file relative to its corpus</param>
    /// <param name="written">The formatted written file, A</param>
    /// <param name="triviaFree">The formatted trivia-free form, B</param>
    /// <param name="minified">The trivia-free form, M</param>
    /// <param name="tokens">The tokens of the file without comments</param>
    /// <param name="options">Parse options</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The measurement of the file</returns>
    private static TriviaFreeFileResult Compare(string path,
                                                SyntaxTree written,
                                                SyntaxTree triviaFree,
                                                SyntaxTree minified,
                                                List<SyntaxToken> tokens,
                                                CSharpParseOptions options,
                                                CancellationToken cancellationToken)
    {
        var writtenText = written.GetRoot(cancellationToken).ToFullString();
        var triviaFreeText = triviaFree.GetRoot(cancellationToken).ToFullString();

        if (IsValid(writtenText, tokens, options, cancellationToken) == false)
        {
            return new TriviaFreeFileResult(path,
                                            TriviaFreeFileStatus.InvalidOutput,
                                            "written file: the output does not parse to the same tokens",
                                            []);
        }

        if (IsValid(triviaFreeText, tokens, options, cancellationToken) == false)
        {
            return new TriviaFreeFileResult(path,
                                            TriviaFreeFileStatus.InvalidOutput,
                                            "trivia-free form: the output does not parse to the same tokens",
                                            []);
        }

        var differences = GetGapDifferences(written.GetRoot(cancellationToken),
                                            triviaFree.GetRoot(cancellationToken),
                                            minified.GetRoot(cancellationToken),
                                            out var acceptedGaps);
        var isEqual = Normalize(WriteWithAcceptedGaps(written.GetRoot(cancellationToken), triviaFree.GetRoot(cancellationToken), acceptedGaps))
                      == Normalize(triviaFreeText);

        return new TriviaFreeFileResult(path,
                                        isEqual && differences.TrueForAll(difference => difference.IsAccepted)
                                            ? TriviaFreeFileStatus.Passed
                                            : TriviaFreeFileStatus.Differs,
                                        null,
                                        differences);
    }

    /// <summary>
    /// Formats a tree the way the command-line tool does
    /// </summary>
    /// <param name="tree">The tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The formatted tree with <see cref="TriviaFreeFileStatus.Passed"/>, or the status and detail of a skip, a refusal, or an
    /// exception
    /// </returns>
    private static (SyntaxTree Output, TriviaFreeFileStatus Status, string Detail) Format(SyntaxTree tree, CancellationToken cancellationToken)
    {
        try
        {
            var skipReason = ReihitsuFormatter.GetDocumentSkipReason(tree, cancellationToken);

            if (skipReason != DocumentSkipReason.None)
            {
                return (null, TriviaFreeFileStatus.FormatterError, $"skipped by the formatter ({skipReason})");
            }

            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: cancellationToken);

            if (result.Unsupported != null)
            {
                var position = result.Unsupported.Location.GetLineSpan().StartLinePosition;

                return (null, TriviaFreeFileStatus.Unsupported, $"{result.Unsupported.Reason} at {position.Line + 1}:{position.Character + 1}");
            }

            return (result.Output, TriviaFreeFileStatus.Passed, null);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            return (null, TriviaFreeFileStatus.FormatterError, $"{exception.GetType().Name}: {exception.Message}");
        }
    }

    /// <summary>
    /// Maps the reason the formatter skips a file to the status of the file
    /// </summary>
    /// <param name="reason">The skip reason</param>
    /// <returns>The status, or <see langword="null"/> when the formatter does not skip the file</returns>
    private static TriviaFreeFileStatus? GetSkipStatus(DocumentSkipReason reason)
    {
        return reason switch
               {
                   DocumentSkipReason.None => null,
                   DocumentSkipReason.Generated => TriviaFreeFileStatus.SkippedGenerated,
                   DocumentSkipReason.SyntaxErrors => TriviaFreeFileStatus.SkippedSyntaxErrors,
                   DocumentSkipReason.HiddenCode => TriviaFreeFileStatus.SkippedHiddenCode,
                   _ => throw new InvalidOperationException($"The trivia-free measurement does not handle the document skip reason '{reason}'.")
               };
    }

    /// <summary>
    /// Creates the result of a file that has no detail and no gap difference
    /// </summary>
    /// <param name="path">Path of the file relative to its corpus</param>
    /// <param name="status">How the measurement ended</param>
    /// <returns>The result</returns>
    private static TriviaFreeFileResult CreateResult(string path, TriviaFreeFileStatus status)
    {
        return new TriviaFreeFileResult(path, status, null, []);
    }

    /// <summary>
    /// Gets the directives of a tree
    /// </summary>
    /// <param name="root">Root of the tree</param>
    /// <returns>The directive trivia</returns>
    private static IEnumerable<SyntaxTrivia> GetDirectives(SyntaxNode root)
    {
        return root.DescendantTrivia(descendIntoTrivia: true).Where(trivia => trivia.IsDirective);
    }

    /// <summary>
    /// Determines whether a tree has an error-level diagnostic
    /// </summary>
    /// <param name="tree">The tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when it has one; otherwise, <see langword="false"/></returns>
    private static bool HasErrors(SyntaxTree tree, CancellationToken cancellationToken)
    {
        return tree.GetDiagnostics(cancellationToken).Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Determines whether a formatted output parses without an error to the expected tokens
    /// </summary>
    /// <param name="text">The formatted output</param>
    /// <param name="tokens">The expected tokens</param>
    /// <param name="options">Parse options</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when it does; otherwise, <see langword="false"/></returns>
    private static bool IsValid(string text, List<SyntaxToken> tokens, CSharpParseOptions options, CancellationToken cancellationToken)
    {
        var tree = CSharpSyntaxTree.ParseText(text, options, cancellationToken: cancellationToken);

        return HasErrors(tree, cancellationToken) == false && HaveSameTokens(GetTokens(tree.GetRoot(cancellationToken)), tokens);
    }

    /// <summary>
    /// Determines whether two token lists have the same kinds and texts
    /// </summary>
    /// <param name="left">The first list</param>
    /// <param name="right">The second list</param>
    /// <returns><see langword="true"/> when they do; otherwise, <see langword="false"/></returns>
    private static bool HaveSameTokens(List<SyntaxToken> left, List<SyntaxToken> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        for (var index = 0; index < left.Count; index++)
        {
            if (left[index].RawKind != right[index].RawKind
                || left[index].Text != right[index].Text)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Normalizes line endings and the end of a text for the comparison
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with line feeds only and without trailing line breaks and spaces</returns>
    private static string Normalize(string text)
    {
        return text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n', ' ');
    }

    /// <summary>
    /// Writes A with B's trivia in the accepted gaps, so that A and B are the same text when they differ in no other gap
    /// </summary>
    /// <param name="writtenRoot">Root of the formatted written file, A</param>
    /// <param name="triviaFreeRoot">Root of the formatted trivia-free form, B</param>
    /// <param name="acceptedGaps">Index of the token behind every accepted gap</param>
    /// <returns>The text</returns>
    private static string WriteWithAcceptedGaps(SyntaxNode writtenRoot, SyntaxNode triviaFreeRoot, HashSet<int> acceptedGaps)
    {
        if (acceptedGaps.Count == 0)
        {
            return writtenRoot.ToFullString();
        }

        var written = GetTokens(writtenRoot);
        var triviaFree = GetTokens(triviaFreeRoot);
        var builder = new StringBuilder();

        builder.Append(written[0].LeadingTrivia.ToFullString());

        for (var index = 0; index < written.Count; index++)
        {
            builder.Append(written[index].Text);

            if (index + 1 < written.Count)
            {
                var gapTokens = acceptedGaps.Contains(index + 1) ? triviaFree : written;

                builder.Append(gapTokens[index].TrailingTrivia.ToFullString());
                builder.Append(gapTokens[index + 1].LeadingTrivia.ToFullString());
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Compares every gap between two tokens of both formatted outputs. The gap behind the last token, in front of the end of
    /// the file, is not a gap between tokens and is not compared. A <c>break-missing</c> gap is accepted when both lines of A
    /// next to it and B's joined line fit <see cref="LineLimit"/>, and, when A holds a blank line in it, only where a
    /// <c>blank-missing</c> gap is accepted; a <c>blank-missing</c> gap is accepted between two statements, arms, or elements
    /// </summary>
    /// <param name="writtenRoot">Root of the formatted written file, A</param>
    /// <param name="triviaFreeRoot">Root of the formatted trivia-free form, B</param>
    /// <param name="minifiedRoot">Root of the trivia-free form, M</param>
    /// <param name="acceptedGaps">Receives the index of the token behind every accepted gap</param>
    /// <returns>The differing gaps, the accepted ones included</returns>
    private static List<TriviaFreeGapDifference> GetGapDifferences(SyntaxNode writtenRoot,
                                                                   SyntaxNode triviaFreeRoot,
                                                                   SyntaxNode minifiedRoot,
                                                                   out HashSet<int> acceptedGaps)
    {
        var written = GetTokens(writtenRoot);
        var triviaFree = GetTokens(triviaFreeRoot);
        var minified = GetTokens(minifiedRoot);
        var writtenText = writtenRoot.SyntaxTree.GetText();
        var triviaFreeText = triviaFreeRoot.SyntaxTree.GetText();
        var differences = new List<TriviaFreeGapDifference>();

        acceptedGaps = [];

        for (var index = 1; index < written.Count - 1; index++)
        {
            var writtenGap = GetGap(written[index - 1], written[index]);
            var triviaFreeGap = GetGap(triviaFree[index - 1], triviaFree[index]);

            if (writtenGap == triviaFreeGap)
            {
                continue;
            }

            var kind = GetGapKind(writtenGap, triviaFreeGap);
            var owner = GetOwner(written[index - 1], written[index], out var leftChild, out var rightChild);
            var (start, end) = GetExampleRange(written, owner, leftChild, rightChild, index);

            var isAccepted = kind switch
                             {
                                 TriviaFreeGapKind.BreakMissing => FitsLineLimit(writtenText, written[index - 1].Span.End)
                                                                   && FitsLineLimit(writtenText, written[index].SpanStart)
                                                                   && FitsLineLimit(triviaFreeText, triviaFree[index].SpanStart)
                                                                   && (writtenGap.LineBreaks < 2
                                                                       || IsBetweenStatementsArmsOrElements(owner, leftChild, rightChild)),
                                 TriviaFreeGapKind.BlankMissing => IsBetweenStatementsArmsOrElements(owner, leftChild, rightChild),
                                 _ => false
                             };

            if (isAccepted)
            {
                acceptedGaps.Add(index);
            }

            differences.Add(new TriviaFreeGapDifference(kind,
                                                        owner.Kind().ToString(),
                                                        isAccepted,
                                                        GetLineNumber(writtenText, written[index].SpanStart),
                                                        GetExample(minified, start, end, index),
                                                        GetExample(triviaFree, start, end, index),
                                                        GetExample(written, start, end, index)));
        }

        return differences;
    }

    /// <summary>
    /// Determines whether the line holding a position fits <see cref="LineLimit"/>
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="position">The position</param>
    /// <returns><see langword="true"/> when the line, without its line ending, has at most <see cref="LineLimit"/> characters</returns>
    private static bool FitsLineLimit(SourceText text, int position)
    {
        return text.Lines.GetLineFromPosition(position).Span.Length <= LineLimit;
    }

    /// <summary>
    /// Determines whether a gap lies between two statements of a block, two arms of a switch expression, or two elements of a
    /// collection expression, a collection initializer, or an array initializer, where an authored blank line is kept and
    /// none is inserted. Between two arms or elements, the gap lies behind the comma that ends the first of them
    /// </summary>
    /// <param name="owner">The gap's owner</param>
    /// <param name="leftChild">The child of the owner that holds the left token</param>
    /// <param name="rightChild">The child of the owner that holds the right token</param>
    /// <returns><see langword="true"/> when it does; otherwise, <see langword="false"/></returns>
    private static bool IsBetweenStatementsArmsOrElements(SyntaxNode owner, SyntaxNodeOrToken leftChild, SyntaxNodeOrToken rightChild)
    {
        if (owner is BlockSyntax)
        {
            return leftChild.AsNode() is StatementSyntax && rightChild.AsNode() is StatementSyntax;
        }

        if (leftChild.IsKind(SyntaxKind.CommaToken) == false)
        {
            return false;
        }

        return owner switch
               {
                   SwitchExpressionSyntax => rightChild.AsNode() is SwitchExpressionArmSyntax,
                   CollectionExpressionSyntax => rightChild.AsNode() is CollectionElementSyntax,
                   InitializerExpressionSyntax => owner.Kind() is SyntaxKind.CollectionInitializerExpression or SyntaxKind.ArrayInitializerExpression
                                                  && rightChild.AsNode() is ExpressionSyntax,
                   _ => false
               };
    }

    /// <summary>
    /// Gets the line breaks and the width of the gap between two tokens
    /// </summary>
    /// <param name="left">The left token</param>
    /// <param name="right">The right token</param>
    /// <returns>The number of line breaks, and the width behind the last of them</returns>
    private static (int LineBreaks, int Width) GetGap(SyntaxToken left, SyntaxToken right)
    {
        var lineBreaks = 0;
        var width = 0;

        foreach (var trivia in left.TrailingTrivia.Concat(right.LeadingTrivia))
        {
            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                lineBreaks++;
                width = 0;
            }
            else if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                width += trivia.Span.Length;
            }
            else
            {
                width += OtherTriviaWidth;
            }
        }

        return (lineBreaks, width);
    }

    /// <summary>
    /// Gets how a gap differs
    /// </summary>
    /// <param name="written">The gap in the formatted written file</param>
    /// <param name="triviaFree">The gap in the formatted trivia-free form</param>
    /// <returns>The kind of the difference</returns>
    private static TriviaFreeGapKind GetGapKind((int LineBreaks, int Width) written, (int LineBreaks, int Width) triviaFree)
    {
        if (written.LineBreaks > 0 && triviaFree.LineBreaks == 0)
        {
            return TriviaFreeGapKind.BreakMissing;
        }

        if (written.LineBreaks == 0 && triviaFree.LineBreaks > 0)
        {
            return TriviaFreeGapKind.BreakExtra;
        }

        if (written.LineBreaks > triviaFree.LineBreaks)
        {
            return TriviaFreeGapKind.BlankMissing;
        }

        if (written.LineBreaks < triviaFree.LineBreaks)
        {
            return TriviaFreeGapKind.BlankExtra;
        }

        return written.LineBreaks > 0 ? TriviaFreeGapKind.Indent : TriviaFreeGapKind.Space;
    }

    /// <summary>
    /// Gets the smallest node that holds both tokens of a gap, and its children that hold each of them
    /// </summary>
    /// <param name="left">The left token</param>
    /// <param name="right">The right token</param>
    /// <param name="leftChild">The child of the owner that holds the left token</param>
    /// <param name="rightChild">The child of the owner that holds the right token</param>
    /// <returns>The owner</returns>
    private static SyntaxNode GetOwner(SyntaxToken left, SyntaxToken right, out SyntaxNodeOrToken leftChild, out SyntaxNodeOrToken rightChild)
    {
        var rightAncestors = new HashSet<SyntaxNode>(right.Parent.AncestorsAndSelf());
        var owner = left.Parent.AncestorsAndSelf().First(rightAncestors.Contains);

        leftChild = left;
        rightChild = right;

        foreach (var child in owner.ChildNodesAndTokens())
        {
            if (child.Span.Contains(left.Span) && child.Span.Length > 0)
            {
                leftChild = child;
            }

            if (child.Span.Contains(right.Span) && child.Span.Length > 0)
            {
                rightChild = child;
            }
        }

        return owner;
    }

    /// <summary>
    /// Gets the tokens an example shows: the two children of the gap's owner, or for a gap inside a statement or member the
    /// whole statement or member
    /// </summary>
    /// <param name="tokens">The tokens of the formatted written file</param>
    /// <param name="owner">The gap's owner</param>
    /// <param name="leftChild">The child of the owner that holds the left token</param>
    /// <param name="rightChild">The child of the owner that holds the right token</param>
    /// <param name="gapIndex">Index of the token behind the gap</param>
    /// <returns>Index of the first and the last token of the example</returns>
    private static (int Start, int End) GetExampleRange(List<SyntaxToken> tokens,
                                                        SyntaxNode owner,
                                                        SyntaxNodeOrToken leftChild,
                                                        SyntaxNodeOrToken rightChild,
                                                        int gapIndex)
    {
        var firstToken = leftChild.IsToken ? leftChild.AsToken() : leftChild.AsNode().GetFirstToken();
        var lastToken = rightChild.IsToken ? rightChild.AsToken() : rightChild.AsNode().GetLastToken();

        if (owner is not
                  (
                      BlockSyntax
                      or BaseTypeDeclarationSyntax
                      or BaseNamespaceDeclarationSyntax
                      or CompilationUnitSyntax
                      or SwitchSectionSyntax
                      or SwitchStatementSyntax
                  ))
        {
            var enclosing = owner.AncestorsAndSelf()
                                 .FirstOrDefault(node => node is StatementSyntax and not BlockSyntax
                                                         || node is MemberDeclarationSyntax
                                                                 and not BaseTypeDeclarationSyntax
                                                                 and not BaseNamespaceDeclarationSyntax)
                                ?? owner;

            firstToken = enclosing.GetFirstToken();
            lastToken = enclosing.GetLastToken();
        }

        var start = tokens.IndexOf(firstToken);
        var end = tokens.IndexOf(lastToken);

        return (start < 0 ? gapIndex - 1 : start, end < 0 ? gapIndex : end);
    }

    /// <summary>
    /// Writes the tokens of an example with the trivia between them, behind the indentation of the first token's line, cut to
    /// <see cref="ExampleWindow"/> characters on each side of the gap, and with the indentation its lines share removed
    /// </summary>
    /// <param name="tokens">The tokens of one of the texts</param>
    /// <param name="start">Index of the first token</param>
    /// <param name="end">Index of the last token</param>
    /// <param name="gapIndex">Index of the token behind the gap</param>
    /// <returns>The example, with line feeds only</returns>
    private static string GetExample(List<SyntaxToken> tokens, int start, int end, int gapIndex)
    {
        var builder = new StringBuilder();
        var gapPosition = 0;

        builder.Append(' ', GetIndentation(tokens[start]));

        for (var index = start; index <= end; index++)
        {
            if (index > start)
            {
                builder.Append(tokens[index - 1].TrailingTrivia.ToFullString().Replace("\r\n", "\n", StringComparison.Ordinal));
                builder.Append(tokens[index].LeadingTrivia.ToFullString().Replace("\r\n", "\n", StringComparison.Ordinal));
            }

            if (index == gapIndex)
            {
                gapPosition = builder.Length;
            }

            builder.Append(tokens[index].Text);
        }

        var text = builder.ToString();
        var from = Math.Max(0, gapPosition - ExampleWindow);
        var to = Math.Min(text.Length, gapPosition + ExampleWindow);

        var prefix = from > 0 ? "…" : string.Empty;
        var suffix = to < text.Length ? "…" : string.Empty;

        return $"{prefix}{RemoveSharedIndentation(text[from..to], from > 0)}{suffix}";
    }

    /// <summary>
    /// Gets the indentation of the line a token stands on: its leading spaces, up to the token
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns>The number of spaces</returns>
    private static int GetIndentation(SyntaxToken token)
    {
        var textLine = token.SyntaxTree.GetText().Lines.GetLineFromPosition(token.SpanStart);
        var line = textLine.ToString();
        var column = token.SpanStart - textLine.Start;
        var indentation = 0;

        while (indentation < column && line[indentation] == ' ')
        {
            indentation++;
        }

        return indentation;
    }

    /// <summary>
    /// Removes the indentation all lines of an example share; blank lines do not count
    /// </summary>
    /// <param name="text">The example</param>
    /// <param name="isFirstLineCut">Whether the first line starts inside a line, so that its leading spaces are not indentation</param>
    /// <returns>The example without the shared indentation</returns>
    private static string RemoveSharedIndentation(string text, bool isFirstLineCut)
    {
        var lines = text.Split('\n');
        var indentedLines = lines.Skip(isFirstLineCut ? 1 : 0).Where(line => string.IsNullOrWhiteSpace(line) == false).ToList();

        if (indentedLines.Count == 0)
        {
            return text;
        }

        var shared = indentedLines.Min(line => line.Length - line.TrimStart(' ').Length);

        for (var index = isFirstLineCut ? 1 : 0; index < lines.Length; index++)
        {
            lines[index] = lines[index].Length >= shared ? lines[index][shared..] : lines[index].TrimStart(' ');
        }

        return string.Join('\n', lines);
    }

    /// <summary>
    /// Gets the one-based line of a position
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="position">The position</param>
    /// <returns>The line number</returns>
    private static int GetLineNumber(SourceText text, int position)
    {
        return text.Lines.GetLineFromPosition(position).LineNumber + 1;
    }

    #endregion // Methods
}