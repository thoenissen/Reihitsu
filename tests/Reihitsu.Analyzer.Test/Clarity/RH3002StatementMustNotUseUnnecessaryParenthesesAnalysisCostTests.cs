using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Regression tests for the time <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> takes to analyze a
/// document. Every test builds one input of a base size and one eight times as large along one axis — the operands of a
/// chain, the elements of an initializer, the branches of an <c>else if</c> chain, or the nesting depth of brackets, braces,
/// and statements — asserts the diagnostics of both, and compares the time their analysis takes. The comparison is a ratio,
/// never an absolute budget, and each time is the cheapest of several alternating samples, measured both as processor time
/// and as wall-clock time, so a loaded machine slows both sizes alike. Each input is parsed before it is measured, so
/// parsing it does not count, and on a thread of its own whose stack is large enough for the deepest input, so the parse
/// does not depend on the stack left on the thread that runs the test. A time in proportion to the size gives a ratio of
/// about eight, a time with its square about sixty-four, and the bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The factor between the size of the large input and the size of the base input
    /// </summary>
    private const int GrowthFactor = 8;

    /// <summary>
    /// The largest accepted ratio between the time of the large input and the time of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The number of rounds that always run; a round takes one sample of each size
    /// </summary>
    private const int MinimumRounds = 3;

    /// <summary>
    /// The largest number of rounds; after <see cref="MinimumRounds"/>, the rounds stop once the time is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The stack size of the thread that parses an input. Roslyn's parser recurses once per nesting level and reports CS8078
    /// when the stack runs short; how much stack a level takes depends on the JIT tier of the parser's code, and a thread
    /// pool thread has too little for 1600 nested argument lists, so the parse runs on a thread with a stack far larger than
    /// any input needs
    /// </summary>
    private const int ParserStackSize = 64 * 1024 * 1024;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The line endings each input is measured with
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a chain of less-than operators whose operands are kept pairs is analyzed in time proportional to the
    /// number of operands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptOperandPairsAlongOneLessThanChainAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(dynamic a)
                                                                    {
                                                                        var s = a < {{Join(size, " < ", static _ => "(a + 1)")}};
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a chain of less-than operators whose operands are kept pairs, behind a less-than and a greater-than
    /// operator followed by an opening parenthesis, is analyzed in time proportional to the number of operands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptOperandPairsAlongALessThanChainBehindAJoiningGreaterThanAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(dynamic a)
                                                                    {
                                                                        var s = a < a > (a) < {{Join(size, " < ", static _ => "(a + 1)")}};
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an initializer of many elements, each a less-than operator with a kept right operand pair, is analyzed in
    /// time proportional to the number of elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptLessThanOperandPairsInManyInitializerElementsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a)
                                                                    {
                                                                        var s = new[] { {{Join(size, ", ", static _ => "a < (a + 1)")}} };
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an initializer of many elements, each a less-than operator whose right operand is an addition that starts
    /// with a kept pair, is analyzed in time proportional to the number of elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsStartingTheRightOperandOfLessThanInManyInitializerElementsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a)
                                                                    {
                                                                        var s = new[] { {{Join(size, ", ", static _ => "a < (a + 1) + 0")}} };
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a field initializer of many elements that each begin with a kept pair is analyzed in time proportional to
    /// the number of elements. The token in front of each pair is a comma or the opening brace of the initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsBeginningManyFieldInitializerElementsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    const int i = 1;

                                                                    static readonly int[] Table = { {{Join(size, ", ", static _ => "(i << 3) | 4")}} };
                                                                }
                                                                """,
                                               1000,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a field initializer of many elements that each end with a kept pair is analyzed in time proportional to
    /// the number of elements. The token behind each pair is a comma or the closing brace of the initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsEndingManyFieldInitializerElementsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    const int i = 1;

                                                                    static readonly int[] Table = { {{Join(size, ", ", static _ => "4 | (i << 3)")}} };
                                                                }
                                                                """,
                                               1000,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that addition chains whose operands are kept pairs, each chain the content of a kept pair that is the left
    /// operand of the next chain, are analyzed in time proportional to the nesting depth. The chains nest to the left, so
    /// each operand pair stands at a depth of binary and parenthesized expressions that grows with the nesting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptOperandPairsAlongAdditionChainsNestedInKeptPairsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a)
                                                                    {
                                                                        var s = {{new string('(', size)}}a{{Repeat(size, static _ => " * 2 + (a * 2) + (a * 2) + (a * 2) + (a * 2))")}} * 2;
                                                                    }
                                                                }
                                                                """,
                                               400,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that kept pairs nested in each other, each followed by an element access, are analyzed in time proportional
    /// to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsNestedInEachOtherAndFollowedByAnElementAccessAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(dynamic a)
                                                                    {
                                                                        var s = {{new string('(', size)}}a{{Repeat(size, static _ => " + 1)[0]")}};
                                                                    }
                                                                }
                                                                """,
                                               200,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that kept pairs nested in each other, each followed by a member access, are analyzed in time proportional
    /// to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsNestedInEachOtherAndFollowedByAMemberAccessAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(dynamic a)
                                                                    {
                                                                        var s = {{new string('(', size)}}a{{Repeat(size, static _ => " + 1).b")}};
                                                                    }
                                                                }
                                                                """,
                                               400,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an <c>else if</c> chain whose conditions each hold a kept pair is analyzed in time proportional to the
    /// number of branches
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsAlongAnElseIfChainAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a, int b, int c)
                                                                    {
                                                                        if (a > 0) { }{{Repeat(size, static index => $" else if ((a + b) * c > {index}) {{ }}")}}
                                                                    }
                                                                }
                                                                """,
                                               500,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested <c>if</c> statements without braces whose conditions each hold four kept pairs are analyzed in time
    /// proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a, int b, int c)
                                                                    {
                                                                        {{Repeat(size, static index => $"if ((a + b) * c > {index} || (a + b) * c > {index} || (a + b) * c > {index} || (a + b) * c > {index}) ")}}{ }
                                                                    }
                                                                }
                                                                """,
                                               250,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested invocations whose argument lists each hold four kept pairs are analyzed in time proportional to the
    /// nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedArgumentListsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    int F(params int[] x) => x[0];

                                                                    void M(int a, int b, int c)
                                                                    {
                                                                        var s = {{Repeat(size, static _ => "F((a + b) * c, (a + b) * c, (a + b) * c, (a + b) * c, ")}}0{{new string(')', size)}};
                                                                    }
                                                                }
                                                                """,
                                               200,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested lambda block bodies whose invocations each hold four kept pairs are analyzed in time proportional to
    /// the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedLambdaBlockBodiesAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void G(int x1, int x2, int x3, int x4, System.Action r)
                                                                    {
                                                                    }

                                                                    void M(int a, int b, int c)
                                                                    {
                                                                        {{Repeat(size, static _ => "G((a + b) * c, (a + b) * c, (a + b) * c, (a + b) * c, () => { ")}}{{Repeat(size, static _ => "}); ")}}
                                                                    }
                                                                }
                                                                """,
                                               200,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested element accesses whose bracketed argument lists each hold four kept pairs are analyzed in time
    /// proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedBracketedArgumentListsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(dynamic x, int a, int b, int c)
                                                                    {
                                                                        var s = {{Repeat(size, static _ => "x[(a + b) * c, (a + b) * c, (a + b) * c, (a + b) * c, ")}}0{{new string(']', size)}};
                                                                    }
                                                                }
                                                                """,
                                               200,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested array initializers whose braces each hold four kept pairs are analyzed in time proportional to the
    /// nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedInitializersAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a, int b, int c)
                                                                    {
                                                                        object s = {{Repeat(size, static _ => "new object[] { (a + b) * c, (a + b) * c, (a + b) * c, (a + b) * c, ")}}0{{Repeat(size, static _ => " }")}};
                                                                    }
                                                                }
                                                                """,
                                               250,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested tuples whose elements each hold four kept pairs are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedTuplesAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    void M(int a, int b, int c)
                                                                    {
                                                                        var s = {{Repeat(size, static _ => "((a + b) * c, (a + b) * c, (a + b) * c, (a + b) * c, ")}}0{{new string(')', size)}};
                                                                    }
                                                                }
                                                                """,
                                               200,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that nested invocations whose argument lists each hold a less-than operator and a greater-than operator
    /// followed by an opening parenthesis, around kept pairs, are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairsInNestedArgumentListsWithJoiningOperatorsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                class C
                                                                {
                                                                    int a, b, c, d, x, y, z;

                                                                    void F(int v)
                                                                    {
                                                                    }

                                                                    void G(bool p, bool q, System.Action r)
                                                                    {
                                                                    }

                                                                    void M()
                                                                    {
                                                                        {{Repeat(size, static _ => "G(a < b, (c) > (d + 1), () => { ")}}F((x + y) * z); {{Repeat(size, static _ => "}); ")}}
                                                                    }
                                                                }
                                                                """,
                                               200,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a pair in front of <c>into</c> whose content ends in a query behind a chain of nested right operands of
    /// <c>??</c>, without a pair between them, is kept and analyzed in time proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairInFrontOfIntoAroundAQueryBehindNestedRightOperandsIsAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                using System.Collections.Generic;
                                                                using System.Linq;

                                                                class C
                                                                {
                                                                    void M(int[] xs, int[] ys, IEnumerable<int> e)
                                                                    {
                                                                        var q = from a in xs select ({{Repeat(size, static _ => "e ?? ")}}from b in ys select b) into g select g;
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a pair in front of <c>into</c> whose content ends with the <c>)</c> of a chain of nested kept pairs, each the
    /// right operand of <c>+</c>, the innermost around a query, is kept and analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairInFrontOfIntoAroundAQueryInsideNestedKeptPairsIsAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                using System.Linq;

                                                                class C
                                                                {
                                                                    void M(int[] xs, int[] ys, string s)
                                                                    {
                                                                        var q = from a in xs select (s + {{Repeat(size, static _ => "(s + ")}}from b in ys select b{{new string(')', size)}}) into g select g;
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a pair in front of <c>into</c> whose content ends with the <c>)</c> of a chain of nested kept pairs, each the
    /// right operand of <c>+</c>, the innermost around a query that an argument list closes, is reported and analyzed in time
    /// proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task PairInFrontOfIntoAroundAQueryClosedByAnArgumentListInsideNestedKeptPairsIsReportedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                using System.Collections.Generic;
                                                                using System.Linq;

                                                                class C
                                                                {
                                                                    static string F(IEnumerable<int> e) => string.Empty;

                                                                    void M(int[] xs, int[] ys, string s)
                                                                    {
                                                                        var q = from a in xs select (s + {{Repeat(size, static _ => "(s + ")}}F(from b in ys select b){{new string(')', size)}}) into g select g;
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a pair in front of <c>into</c> whose content ends in a query behind a chain of assignments and lambda
    /// bodies is analyzed in time proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task KeptPairInFrontOfIntoAroundAQueryBehindAChainOfAssignmentsAndLambdasIsAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(static size => $$"""
                                                                using System.Linq;

                                                                class C
                                                                {
                                                                    void M(int[] xs, int[] ys, dynamic f)
                                                                    {
                                                                        var q = from a in xs select ({{Repeat(size, static _ => "f = y => ")}}from b in ys select b) into g select g;
                                                                    }
                                                                }
                                                                """,
                                               100,
                                               static _ => 0).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Repeats a text built from the index of each repetition
    /// </summary>
    /// <param name="count">The number of repetitions</param>
    /// <param name="createText">Creates the text of one repetition from its index</param>
    /// <returns>The concatenated text</returns>
    private static string Repeat(int count, Func<int, string> createText)
    {
        return string.Concat(Enumerable.Range(0, count).Select(createText));
    }

    /// <summary>
    /// Joins texts built from the index of each repetition with a separator
    /// </summary>
    /// <param name="count">The number of repetitions</param>
    /// <param name="separator">Separator</param>
    /// <param name="createText">Creates the text of one repetition from its index</param>
    /// <returns>The joined text</returns>
    private static string Join(int count, string separator, Func<int, string> createText)
    {
        return string.Join(separator, Enumerable.Range(0, count).Select(createText));
    }

    /// <summary>
    /// Parses the source of an input with the given line ending, on a thread with a stack of <see cref="ParserStackSize"/>, and
    /// asserts that it parses without a syntax error
    /// </summary>
    /// <param name="source">The source, with any line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The compilation of the parsed source</returns>
    private static CSharpCompilation Parse(string source, string endOfLine)
    {
        var text = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", endOfLine, StringComparison.Ordinal);
        SyntaxTree tree = null;
        ExceptionDispatchInfo parseException = null;

        var parser = new Thread(() =>
                                {
                                    try
                                    {
                                        tree = CSharpSyntaxTree.ParseText(text);
                                    }
                                    catch (Exception exception)
                                    {
                                        parseException = ExceptionDispatchInfo.Capture(exception);
                                    }
                                },
                                ParserStackSize);

        parser.Start();
        parser.Join();
        parseException?.Throw();

        var errors = tree.GetDiagnostics()
                         .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                         .ToList();

        Assert.IsEmpty(errors, $"The input must parse without a syntax error: {string.Join("; ", errors.Take(3))}.");

        return CSharpCompilation.Create("Test", [tree]);
    }

    /// <summary>
    /// Analyzes the syntax tree of the compilation and returns the identifiers of the reported diagnostics, analyzer
    /// exceptions included
    /// </summary>
    /// <param name="compilation">The compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The identifiers of the diagnostics</returns>
    private static async Task<List<string>> AnalyzeAsync(CSharpCompilation compilation, CancellationToken cancellationToken)
    {
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(new RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer()),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(compilation.SyntaxTrees.Single(), cancellationToken)
                                                        .ConfigureAwait(false);

        return diagnostics.Select(static diagnostic => diagnostic.Id)
                          .ToList();
    }

    /// <summary>
    /// Analyzes the compilation the given number of times and measures the processor time and the wall-clock time
    /// </summary>
    /// <param name="compilation">The compilation</param>
    /// <param name="repetitions">The number of analyses</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The processor time and the wall-clock time of all analyses</returns>
    private static async Task<(TimeSpan ProcessorTime, TimeSpan Elapsed)> MeasureAsync(CSharpCompilation compilation, int repetitions, CancellationToken cancellationToken)
    {
        var processorTimeBefore = Environment.CpuUsage.TotalTime;
        var stopwatch = Stopwatch.StartNew();

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            await AnalyzeAsync(compilation, cancellationToken).ConfigureAwait(false);
        }

        stopwatch.Stop();

        return (Environment.CpuUsage.TotalTime - processorTimeBefore, stopwatch.Elapsed);
    }

    /// <summary>
    /// Returns the shorter of two durations
    /// </summary>
    /// <param name="first">First duration</param>
    /// <param name="second">Second duration</param>
    /// <returns>The shorter duration</returns>
    private static TimeSpan Min(TimeSpan first, TimeSpan second)
    {
        return first < second ? first : second;
    }

    /// <summary>
    /// Asserts, under each line ending, that the input of the base size and the input <see cref="GrowthFactor"/> times as
    /// large report the expected number of RH3002 diagnostics and no other diagnostic, such as the AD0001 that reports an
    /// analyzer exception, and that the analysis of the large input takes no more than <see cref="MaximumCostRatio"/> times
    /// as long as the analysis of the base input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size</param>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="getExpectedCount">Returns the number of RH3002 diagnostics of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync(Func<int, string> createSource, int baseSize, Func<int, int> getExpectedCount)
    {
        var cancellationToken = TestContext.CancellationToken;
        var largeSize = baseSize * GrowthFactor;

        foreach (var endOfLine in _lineEndings)
        {
            var endingName = endOfLine == "\n" ? "LF" : "CRLF";
            var baseInput = Parse(createSource(baseSize), endOfLine);
            var largeInput = Parse(createSource(largeSize), endOfLine);

            Assert.AreSequenceEqual(Enumerable.Repeat(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, getExpectedCount(baseSize)).ToList(),
                                    await AnalyzeAsync(baseInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the base input under {endingName} line endings.");
            Assert.AreSequenceEqual(Enumerable.Repeat(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, getExpectedCount(largeSize)).ToList(),
                                    await AnalyzeAsync(largeInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the large input under {endingName} line endings.");

            var baseProcessorTime = TimeSpan.MaxValue;
            var largeProcessorTime = TimeSpan.MaxValue;
            var baseElapsed = TimeSpan.MaxValue;
            var largeElapsed = TimeSpan.MaxValue;
            var processorTimeRatio = double.MaxValue;
            var elapsedRatio = double.MaxValue;

            for (var round = 1; round <= MaximumRounds; round++)
            {
                var baseCost = await MeasureAsync(baseInput, GrowthFactor, cancellationToken).ConfigureAwait(false);
                var largeCost = await MeasureAsync(largeInput, 1, cancellationToken).ConfigureAwait(false);

                baseProcessorTime = Min(baseProcessorTime, baseCost.ProcessorTime);
                largeProcessorTime = Min(largeProcessorTime, largeCost.ProcessorTime);
                baseElapsed = Min(baseElapsed, baseCost.Elapsed);
                largeElapsed = Min(largeElapsed, largeCost.Elapsed);

                // A sample of the base input analyzes it GrowthFactor times, so the ratio of the time of one analysis is the
                // ratio of the samples times GrowthFactor
                processorTimeRatio = (double)largeProcessorTime.Ticks * GrowthFactor / Math.Max(1, baseProcessorTime.Ticks);
                elapsedRatio = (double)largeElapsed.Ticks * GrowthFactor / Math.Max(1, baseElapsed.Ticks);

                if (round >= MinimumRounds
                    && Math.Min(processorTimeRatio, elapsedRatio) <= MaximumCostRatio)
                {
                    break;
                }
            }

            var times = $"processor time {baseProcessorTime.TotalMilliseconds:F1} ms and {largeProcessorTime.TotalMilliseconds:F1} ms (ratio per analysis {processorTimeRatio:F1}), wall-clock time {baseElapsed.TotalMilliseconds:F1} ms and {largeElapsed.TotalMilliseconds:F1} ms (ratio per analysis {elapsedRatio:F1})";

            TestContext.WriteLine($"{endingName}: {times}");

            Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"Analyzing inputs of size {baseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size: {times}.");
        }
    }

    #endregion // Methods
}