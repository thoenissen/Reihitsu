// Trivia-free formatter measurement.
//
// Usage: TriviaFree <corpus-name> <root-dir> <out.jsonl> [--dump <dir>]
//
// For every *.cs file below <root-dir> (skipping bin/, obj/, and the CLI's generated-file names):
//   F' = F with every comment removed (directives and disabled text kept)
//   A  = format(F')
//   M  = F' re-emitted from its tokens with the minimum separator between tokens (nothing, or one space)
//   B  = format(M)
// The file passes when B == A. Differences are reported per token gap (both outputs have the same token stream).

using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter;

internal static class Program
{
    private static readonly CSharpParseOptions Options = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    private static readonly ConcurrentDictionary<(string, string), bool> PairCache = new();

    private static string _dumpDir;

    public static int Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("Usage: TriviaFree <corpus-name> <root-dir> <out.jsonl> [--dump <dir>] [--only <relpath>]");
            return 2;
        }

        var corpus = args[0];
        var root = Path.GetFullPath(args[1]);
        var output = args[2];
        string only = null;

        for (var i = 3; i < args.Length; i++)
        {
            if (args[i] == "--dump") { _dumpDir = args[++i]; }
            else if (args[i] == "--only") { only = args[++i]; }
        }

        var files = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
                             .Where(f => IsExcludedDirectory(Path.GetRelativePath(root, f)) == false)
                             .Where(f => only == null || Path.GetRelativePath(root, f) == only)
                             .OrderBy(f => f, StringComparer.Ordinal)
                             .ToList();

        var results = new ConcurrentBag<string>();
        var done = 0;

        Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, file =>
        {
            var rel = Path.GetRelativePath(root, file).Replace('\\', '/');
            Dictionary<string, object> record;

            try
            {
                record = ProcessFile(corpus, rel, file);
            }
            catch (Exception ex)
            {
                record = new Dictionary<string, object> { ["corpus"] = corpus, ["file"] = rel, ["status"] = "harness-error", ["error"] = ex.ToString() };
            }

            results.Add(JsonSerializer.Serialize(record));
            var n = Interlocked.Increment(ref done);

            if (n % 100 == 0)
            {
                Console.Error.WriteLine($"{corpus}: {n}/{files.Count}");
            }
        });

        File.WriteAllLines(output, results.OrderBy(r => r, StringComparer.Ordinal));
        Console.Error.WriteLine($"{corpus}: done, {files.Count} files");

        return 0;
    }

    private static bool IsExcludedDirectory(string rel)
    {
        var parts = rel.Replace('\\', '/').Split('/');

        if (parts.Take(parts.Length - 1).Any(p => p is "bin" or "obj"))
        {
            return true;
        }

        var name = parts[^1];

        return name.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase)
               || name.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)
               || name.EndsWith(".g.i.cs", StringComparison.OrdinalIgnoreCase);
    }

    private static Dictionary<string, object> ProcessFile(string corpus, string rel, string path)
    {
        var record = new Dictionary<string, object> { ["corpus"] = corpus, ["file"] = rel };
        var original = File.ReadAllText(path);
        var tree = CSharpSyntaxTree.ParseText(original, Options, path);
        var skip = ReihitsuFormatter.GetDocumentSkipReason(tree);

        if (skip != Reihitsu.Formatter.Data.Enumerations.DocumentSkipReason.None)
        {
            record["status"] = "skipped-" + skip;
            return record;
        }

        var rootNode = tree.GetRoot();
        var directiveKinds = rootNode.DescendantTrivia(descendIntoTrivia: true).Where(t => t.IsDirective).Select(t => t.Kind()).Distinct().ToList();
        var regionsOnly = directiveKinds.Count > 0 && directiveKinds.All(k => k is SyntaxKind.RegionDirectiveTrivia or SyntaxKind.EndRegionDirectiveTrivia);
        record["regionsRemoved"] = regionsOnly;
        var stripped = CommentRemover.Remove(rootNode, regionsOnly);
        var strippedText = stripped.ToFullString();
        var strippedTree = CSharpSyntaxTree.ParseText(strippedText, Options, path);

        if (HasErrors(strippedTree) || SameTokens(Tokens(strippedTree.GetRoot()), Tokens(rootNode)) == false)
        {
            record["status"] = "comment-removal-failed";
            return record;
        }

        if (strippedTree.GetRoot().ContainsDirectives)
        {
            record["status"] = "excluded-directives";
            record["directives"] = strippedTree.GetRoot().DescendantTrivia(descendIntoTrivia: true).Where(t => t.IsDirective).Select(t => t.Kind().ToString()).Distinct().OrderBy(x => x).ToArray();
            return record;
        }

        var reference = Tokens(strippedTree.GetRoot());

        // A
        var (aTree, aStatus) = Format(strippedTree);
        record["aStatus"] = aStatus;

        // M
        var (minified, minifyIterations) = Minify(strippedTree);
        record["minifyIterations"] = minifyIterations;

        if (minified == null)
        {
            record["status"] = "minify-failed";
            return record;
        }

        var mTree = CSharpSyntaxTree.ParseText(minified, Options, path);
        record["mLength"] = minified.Length;

        // B
        var (bTree, bStatus) = Format(mTree);
        record["bStatus"] = bStatus;

        if (aStatus != "ok" || bStatus != "ok")
        {
            record["status"] = bStatus != "ok" ? "B-" + bStatus : "A-" + aStatus;
            if (bStatus.StartsWith("unsupported") || bStatus.StartsWith("error"))
            {
                record["bDetail"] = bStatus;
            }
            return record;
        }

        var aText = aTree.GetRoot().ToFullString();
        var bText = bTree.GetRoot().ToFullString();

        // Validity of B
        var bReparsed = CSharpSyntaxTree.ParseText(bText, Options, path);
        var bValid = HasErrors(bReparsed) == false && SameTokens(Tokens(bReparsed.GetRoot()), reference);
        var aValid = SameTokens(Tokens(CSharpSyntaxTree.ParseText(aText, Options, path).GetRoot()), reference);
        record["bValid"] = bValid;
        record["aValid"] = aValid;

        // Idempotency
        var (bbTree, bbStatus) = Format(bReparsed);
        var bIdempotent = bbStatus == "ok" && bbTree.GetRoot().ToFullString() == bText;
        record["bIdempotent"] = bIdempotent;
        var (aaTree, aaStatus) = Format(CSharpSyntaxTree.ParseText(aText, Options, path));
        record["aIdempotent"] = aaStatus == "ok" && aaTree.GetRoot().ToFullString() == aText;

        if (bIdempotent == false && bbStatus == "ok")
        {
            record["bSecondPassChangedLines"] = CountChangedLines(bText, bbTree.GetRoot().ToFullString());
        }

        var equal = Normalize(aText) == Normalize(bText);
        record["textEqual"] = equal;

        if (_dumpDir != null && equal == false)
        {
            var d = Path.Combine(_dumpDir, corpus, rel.Replace('/', '_'));
            Directory.CreateDirectory(d);
            File.WriteAllText(Path.Combine(d, "F.cs"), strippedText);
            File.WriteAllText(Path.Combine(d, "M.cs"), minified);
            File.WriteAllText(Path.Combine(d, "A.cs"), aText);
            File.WriteAllText(Path.Combine(d, "B.cs"), bText);
        }

        if (bValid == false)
        {
            record["status"] = "B-invalid";
            return record;
        }

        record["aLines"] = Normalize(aText).Split('\n').Length;
        record["bLines"] = Normalize(bText).Split('\n').Length;
        record["aMaxLine"] = Normalize(aText).Split('\n').Max(l => l.Length);
        record["bMaxLine"] = Normalize(bText).Split('\n').Max(l => l.Length);
        record["bLinesOver150"] = Normalize(bText).Split('\n').Count(l => l.Length > 150);
        record["aLinesOver150"] = Normalize(aText).Split('\n').Count(l => l.Length > 150);
        var diffs = GapDiffs(aTree.GetRoot(), bTree.GetRoot(), mTree.GetRoot());
        record["diffs"] = diffs;
        record["status"] = equal && diffs.Count == 0 ? "pass" : "diff";

        return record;
    }

    private static int CountChangedLines(string x, string y)
    {
        var a = Normalize(x).Split('\n');
        var b = Normalize(y).Split('\n');
        var n = 0;

        for (var i = 0; i < Math.Max(a.Length, b.Length); i++)
        {
            if (i >= a.Length || i >= b.Length || a[i] != b[i])
            {
                n++;
            }
        }

        return n;
    }

    private static string Normalize(string s) => s.Replace("\r\n", "\n").TrimEnd('\n', ' ');

    private static (SyntaxTree Tree, string Status) Format(SyntaxTree tree)
    {
        try
        {
            var skip = ReihitsuFormatter.GetDocumentSkipReason(tree);

            if (skip != Reihitsu.Formatter.Data.Enumerations.DocumentSkipReason.None)
            {
                return (null, "skipped-" + skip);
            }

            var result = ReihitsuFormatter.FormatSyntaxTree(tree);

            if (result.Unsupported != null)
            {
                var pos = result.Unsupported.Location.GetLineSpan().StartLinePosition;
                return (null, $"unsupported: {result.Unsupported.Reason} @ {pos.Line + 1}:{pos.Character + 1}");
            }

            return (result.Output, "ok");
        }
        catch (Exception ex)
        {
            return (null, "error: " + ex.GetType().Name + ": " + ex.Message + " | " + ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim());
        }
    }

    private static bool HasErrors(SyntaxTree tree) => tree.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error);

    private static List<SyntaxToken> Tokens(SyntaxNode root) => root.DescendantTokens(descendIntoTrivia: false).ToList();

    private static bool SameTokens(List<SyntaxToken> x, List<SyntaxToken> y)
    {
        if (x.Count != y.Count)
        {
            return false;
        }

        for (var i = 0; i < x.Count; i++)
        {
            if (x[i].RawKind != y[i].RawKind || x[i].Text != y[i].Text)
            {
                return false;
            }
        }

        return true;
    }

    // ---------------------------------------------------------------- minify

    private static (string Text, int Iterations) Minify(SyntaxTree tree)
    {
        var tokens = Tokens(tree.GetRoot());
        var space = new bool[tokens.Count];

        for (var i = 1; i < tokens.Count; i++)
        {
            space[i] = NeedsSpace(tokens[i - 1], tokens[i]);
        }

        for (var iteration = 0; iteration < 500; iteration++)
        {
            var sb = new StringBuilder();

            for (var i = 0; i < tokens.Count; i++)
            {
                if (space[i])
                {
                    sb.Append(' ');
                }

                sb.Append(tokens[i].Text);
            }

            var text = sb.ToString();
            var reparsed = CSharpSyntaxTree.ParseText(text, Options);
            var newTokens = Tokens(reparsed.GetRoot());
            var mismatch = -1;

            for (var i = 0; i < Math.Min(newTokens.Count, tokens.Count); i++)
            {
                if (newTokens[i].RawKind != tokens[i].RawKind || newTokens[i].Text != tokens[i].Text)
                {
                    mismatch = i;
                    break;
                }
            }

            if (mismatch < 0 && newTokens.Count != tokens.Count)
            {
                mismatch = Math.Min(newTokens.Count, tokens.Count) - 1;
            }

            if (mismatch < 0)
            {
                if (HasErrors(reparsed))
                {
                    // Same tokens but an error (e.g. a lexer-level diagnostic): put a space before the first error token.
                    var diag = reparsed.GetDiagnostics().First(d => d.Severity == DiagnosticSeverity.Error);
                    var tokenIndex = newTokens.FindIndex(t => t.Span.End > diag.Location.SourceSpan.Start);
                    if (tokenIndex <= 0)
                    {
                        return (null, iteration);
                    }
                    var target = tokenIndex;
                    while (target > 0 && space[target]) target--;
                    if (target == 0) return (null, iteration);
                    space[target] = true;
                    continue;
                }

                return (text, iteration);
            }

            // Insert a space at the gap before the mismatching token, or the nearest earlier gap without one.
            var k = mismatch;

            while (k > 0 && space[k])
            {
                k--;
            }

            if (k == 0)
            {
                return (null, iteration);
            }

            space[k] = true;
        }

        return (null, 500);
    }

    private static bool NeedsSpace(SyntaxToken left, SyntaxToken right)
    {
        var l = left.Text;
        var r = right.Text;

        if (l.Length == 0 || r.Length == 0)
        {
            return false;
        }

        var lc = l[^1];
        var rc = r[0];

        if (IsWordChar(lc) && (IsWordChar(rc) || rc == '@'))
        {
            return true;
        }

        // Only simple tokens are lexed in isolation; the rest is left to the verification loop.
        if (IsSimple(left) && IsSimple(right))
        {
            return PairCache.GetOrAdd((l, r), key =>
            {
                var toks = SyntaxFactory.ParseTokens(key.Item1 + key.Item2).Where(t => t.IsKind(SyntaxKind.EndOfFileToken) == false).ToList();
                return toks.Count != 2 || toks[0].Text != key.Item1 || toks[1].Text != key.Item2 || toks.Any(t => t.HasLeadingTrivia || t.HasTrailingTrivia);
            });
        }

        return false;
    }

    private static bool IsSimple(SyntaxToken t)
    {
        var k = t.Kind();

        return SyntaxFacts.IsKeywordKind(k) || SyntaxFacts.IsPunctuation(k) || k is SyntaxKind.IdentifierToken or SyntaxKind.NumericLiteralToken or SyntaxKind.CharacterLiteralToken;
    }

    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_' || c > 127;

    // ---------------------------------------------------------------- gap diffs

    private sealed record Gap(int Newlines, int Width);

    private static Gap GetGap(SyntaxToken prev, SyntaxToken next)
    {
        var nl = 0;
        var width = 0;

        foreach (var t in prev.TrailingTrivia.Concat(next.LeadingTrivia))
        {
            if (t.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                nl++;
                width = 0;
            }
            else if (t.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                width += t.Span.Length;
            }
            else
            {
                width += 1000; // unexpected trivia
            }
        }

        return new Gap(nl, width);
    }

    private static List<Dictionary<string, object>> GapDiffs(SyntaxNode aRoot, SyntaxNode bRoot, SyntaxNode mRoot)
    {
        var a = Tokens(aRoot);
        var b = Tokens(bRoot);
        var m = Tokens(mRoot);
        var diffs = new List<Dictionary<string, object>>();
        var aText = aRoot.SyntaxTree.GetText();
        var bText = bRoot.SyntaxTree.GetText();

        // last index is the end-of-file token; its gap is the end of the file and not a gap between tokens
        for (var i = 1; i < a.Count - 1; i++)
        {
            var ga = GetGap(a[i - 1], a[i]);
            var gb = GetGap(b[i - 1], b[i]);

            if (ga == gb)
            {
                continue;
            }

            string type;

            if (ga.Newlines > 0 && gb.Newlines == 0) type = "break-missing";
            else if (ga.Newlines == 0 && gb.Newlines > 0) type = "break-extra";
            else if (ga.Newlines > gb.Newlines) type = "blank-missing";
            else if (ga.Newlines < gb.Newlines) type = "blank-extra";
            else if (ga.Newlines > 0) type = "indent";
            else type = "space";

            var (lca, leftChild, rightChild) = Context(a[i - 1], a[i]);
            var d = new Dictionary<string, object>
            {
                ["type"] = type,
                ["lca"] = lca.Kind().ToString(),
                ["left"] = leftChild.IsToken ? "'" + leftChild.AsToken().Text + "'" : leftChild.AsNode().Kind().ToString(),
                ["right"] = rightChild.IsToken ? "'" + rightChild.AsToken().Text + "'" : rightChild.AsNode().Kind().ToString(),
                ["lt"] = a[i - 1].Text.Length > 20 ? a[i - 1].Kind().ToString() : a[i - 1].Text,
                ["rt"] = a[i].Text.Length > 20 ? a[i].Kind().ToString() : a[i].Text,
                ["lp"] = a[i - 1].Parent?.Kind().ToString(),
                ["rp"] = a[i].Parent?.Kind().ToString(),
                ["a"] = new[] { ga.Newlines, ga.Width },
                ["b"] = new[] { gb.Newlines, gb.Width },
                ["aLine"] = aText.Lines.GetLineFromPosition(a[i].SpanStart).LineNumber + 1,
                ["bLine"] = bText.Lines.GetLineFromPosition(b[i].SpanStart).LineNumber + 1,
                ["bLineLength"] = LineLength(bText, b[i].SpanStart),
                ["aLineLength"] = LineLength(aText, a[i].SpanStart),
            };

            // fragment: from the start of the left child to the end of the right child, cut around the gap
            var startIdx = IndexOf(a, FirstToken(leftChild));
            var endIdx = IndexOf(a, LastToken(rightChild));
            d["lMulti"] = startIdx >= 0 && bText.Lines.GetLineFromPosition(b[startIdx].SpanStart).LineNumber != bText.Lines.GetLineFromPosition(b[i - 1].SpanStart).LineNumber;
            d["rMulti"] = endIdx >= 0 && bText.Lines.GetLineFromPosition(b[endIdx].SpanStart).LineNumber != bText.Lines.GetLineFromPosition(b[i].SpanStart).LineNumber;

            if (lca is not (BlockSyntax or BaseTypeDeclarationSyntax or BaseNamespaceDeclarationSyntax or CompilationUnitSyntax or SwitchSectionSyntax or SwitchStatementSyntax))
            {
                var enclosing = lca.AncestorsAndSelf().FirstOrDefault(n => n is StatementSyntax and not BlockSyntax || n is MemberDeclarationSyntax and not BaseTypeDeclarationSyntax and not BaseNamespaceDeclarationSyntax) ?? lca;
                startIdx = IndexOf(a, enclosing.GetFirstToken());
                endIdx = IndexOf(a, enclosing.GetLastToken());
            }
            d["exM"] = Fragment(m, startIdx, endIdx, i);
            d["exA"] = Fragment(a, startIdx, endIdx, i);
            d["exB"] = Fragment(b, startIdx, endIdx, i);
            diffs.Add(d);
        }

        return diffs;
    }

    private static int LineLength(Microsoft.CodeAnalysis.Text.SourceText text, int position)
    {
        var line = text.Lines.GetLineFromPosition(position);
        return line.End - line.Start;
    }

    private static SyntaxToken FirstToken(SyntaxNodeOrToken x) => x.IsToken ? x.AsToken() : x.AsNode().GetFirstToken();

    private static SyntaxToken LastToken(SyntaxNodeOrToken x) => x.IsToken ? x.AsToken() : x.AsNode().GetLastToken();

    private static int IndexOf(List<SyntaxToken> tokens, SyntaxToken token)
    {
        // binary search by position
        int lo = 0, hi = tokens.Count - 1;

        while (lo <= hi)
        {
            var mid = (lo + hi) / 2;
            if (tokens[mid].SpanStart == token.SpanStart && tokens[mid].Span.Length == token.Span.Length) return mid;
            if (tokens[mid].SpanStart < token.SpanStart || (tokens[mid].SpanStart == token.SpanStart && tokens[mid].Span.Length < token.Span.Length)) lo = mid + 1; else hi = mid - 1;
        }

        return tokens.FindIndex(t => t == token);
    }

    private static string Fragment(List<SyntaxToken> tokens, int start, int end, int gapIndex)
    {
        if (start < 0) start = Math.Max(0, gapIndex - 1);
        if (end < 0) end = gapIndex;

        var sb = new StringBuilder();
        var gapPos = 0;

        for (var i = start; i <= end; i++)
        {
            if (i > start)
            {
                sb.Append(tokens[i - 1].TrailingTrivia.ToFullString());
                sb.Append(tokens[i].LeadingTrivia.ToFullString());
            }

            if (i == gapIndex)
            {
                gapPos = sb.Length;
            }

            sb.Append(tokens[i].Text);
        }

        var s = sb.ToString().Replace("\r\n", "\n");
        // recompute gap position after normalization roughly
        var before = sb.ToString(0, Math.Min(gapPos, sb.Length)).Replace("\r\n", "\n").Length;
        const int Window = 220;
        var from = Math.Max(0, before - Window);
        var to = Math.Min(s.Length, before + Window);

        return (from > 0 ? "…" : "") + s.Substring(from, to - from) + (to < s.Length ? "…" : "");
    }

    private static (SyntaxNode Lca, SyntaxNodeOrToken Left, SyntaxNodeOrToken Right) Context(SyntaxToken left, SyntaxToken right)
    {
        var lAnc = left.Parent.AncestorsAndSelf().ToList();
        var rSet = new HashSet<SyntaxNode>(right.Parent.AncestorsAndSelf());
        var lca = lAnc.First(rSet.Contains);

        SyntaxNodeOrToken leftChild = left;
        SyntaxNodeOrToken rightChild = right;

        foreach (var child in lca.ChildNodesAndTokens())
        {
            if (child.FullSpan.Contains(left.SpanStart) || child.Span.End == left.Span.End && child.Span.Contains(left.Span))
            {
                if (child.Span.Contains(left.Span)) leftChild = child;
            }

            if (child.Span.Contains(right.Span) && right.Span.Length > 0 || child.Span.Start == right.SpanStart && child.Span.Length >= right.Span.Length && child.Span.Length > 0)
            {
                rightChild = child;
            }
        }

        return (lca, leftChild, rightChild);
    }
}

/// <summary>
/// Removes comments; a comment that stands on a line of its own is removed together with its line.
/// </summary>
internal sealed class CommentRemover : CSharpSyntaxRewriter
{
    private bool _lineStart = true;

    private bool _removeRegions;

    public static SyntaxNode Remove(SyntaxNode root, bool removeRegions) => new CommentRemover { _removeRegions = removeRegions }.Visit(root);

    private CommentRemover() : base(visitIntoStructuredTrivia: false)
    {
    }

    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        var leading = Process(token.LeadingTrivia, _lineStart, _removeRegions);
        var trailing = Process(token.TrailingTrivia, false, _removeRegions);
        _lineStart = trailing.Count > 0 && trailing.Last().IsKind(SyntaxKind.EndOfLineTrivia);

        return token.WithLeadingTrivia(leading).WithTrailingTrivia(trailing);
    }

    private static bool IsComment(SyntaxTrivia t) => t.Kind() is SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia or SyntaxKind.SingleLineDocumentationCommentTrivia or SyntaxKind.MultiLineDocumentationCommentTrivia;

    private static SyntaxTriviaList Process(SyntaxTriviaList list, bool startsAtLineStart, bool removeRegions)
    {
        bool IsComment(SyntaxTrivia t) => CommentRemover.IsComment(t) || removeRegions && t.Kind() is SyntaxKind.RegionDirectiveTrivia or SyntaxKind.EndRegionDirectiveTrivia;

        if (list.Any(IsComment) == false)
        {
            return list;
        }

        var items = list.ToList();
        var result = new List<SyntaxTrivia>();
        var lineStart = startsAtLineStart;

        for (var i = 0; i < items.Count; i++)
        {
            var t = items[i];

            if (IsComment(t) == false)
            {
                result.Add(t);

                if (t.IsKind(SyntaxKind.EndOfLineTrivia) || t.IsDirective || t.IsKind(SyntaxKind.DisabledTextTrivia))
                {
                    lineStart = true;
                }
                else if (t.IsKind(SyntaxKind.WhitespaceTrivia) == false)
                {
                    lineStart = false;
                }

                continue;
            }

            // drop whitespace written in front of the comment on its line
            var hadWhitespace = false;

            while (result.Count > 0 && result[^1].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                result.RemoveAt(result.Count - 1);
                hadWhitespace = true;
            }

            var docComment = t.Kind() is SyntaxKind.SingleLineDocumentationCommentTrivia or SyntaxKind.MultiLineDocumentationCommentTrivia or SyntaxKind.RegionDirectiveTrivia or SyntaxKind.EndRegionDirectiveTrivia;
            var endsWithNewLine = docComment && t.ToFullString().EndsWith('\n');

            if (endsWithNewLine)
            {
                // the documentation comment carried its own line break
                if (lineStart == false)
                {
                    result.Add(SyntaxFactory.EndOfLine("\n"));
                    lineStart = true;
                }

                continue;
            }

            // skip whitespace behind the comment
            var j = i + 1;

            while (j < items.Count && items[j].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                j++;
            }

            var followedByNewLine = j < items.Count && items[j].IsKind(SyntaxKind.EndOfLineTrivia);

            if (lineStart && followedByNewLine)
            {
                // the comment owned its line: drop the line
                i = j;
                continue;
            }

            if (followedByNewLine || j >= items.Count && lineStart)
            {
                i = j - 1;
                continue;
            }

            // inline comment between code: keep a separator
            result.Add(SyntaxFactory.Space);
            i = j - 1;
            lineStart = false;
            _ = hadWhitespace;
        }

        return SyntaxFactory.TriviaList(result);
    }
}
