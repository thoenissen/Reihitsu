using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> on parentheses at the start of a
/// collection-expression element and in front of <c>into</c>, each in a statement of ordinary depth and in one nested more
/// deeply than the analyzer's stack allows reading the code again without a pair, which give the same result. Each pair
/// stands at the deep end of a chain of binary operators, as its leftmost operand holds it
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests
{
    #region Constants

    /// <summary>
    /// The number of operands of the chain behind the pair. Reading the code again exhausts the stack at this depth with
    /// optimized frames as well as with unoptimized ones, so the tests reach the refusal in a focused run, in a full run,
    /// and without tiered compilation alike, with a wide margin over the depth at which optimized frames reach it
    /// </summary>
    private const int ChainLength = 100000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Build a chain of additions of the given number of operands
    /// </summary>
    /// <param name="length">Number of operands</param>
    /// <returns>The chain</returns>
    private static string Chain(int length)
    {
        return string.Join(" + ", Enumerable.Repeat("a", length));
    }

    /// <summary>
    /// Build a class whose method holds one statement: the given expression as the leftmost operand of a chain of additions
    /// </summary>
    /// <param name="expression">Expression at the deep end of the chain</param>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>The code</returns>
    private static string Statement(string expression, int length)
    {
        return $$"""
                 using System.Collections.Generic;
                 using System.Linq;

                 public class Test
                 {
                     private static int with(int x) => x;

                     private static int F(object value) => 0;

                     public int Run(int a, int b, int[] xs, int[] ys)
                     {
                         var s = {{expression}} + {{Chain(length)}};

                         return s;
                     }
                 }
                 """;
    }

    /// <summary>
    /// Assert that analyzing the code reports RH3002 at exactly the given pairs, in document order, and no other diagnostic,
    /// such as the AD0001 that reports an analyzer exception, before a generous time bound that only guards against an
    /// analysis that would not finish at all
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="expectedPairs">Source text of each reported pair, in document order</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertReportedPairsAsync(string code, params string[] expectedPairs)
    {
        using (var cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(TestContext.CancellationToken))
        {
            var cancellationToken = cancellationTokenSource.Token;
            var analysis = Task.Run(async () =>
                                    {
                                        var compilation = CSharpCompilation.Create("Test",
                                                                                   [
                                                                                       CSharpSyntaxTree.ParseText(code,
                                                                                                                  cancellationToken: cancellationToken)
                                                                                   ]);
                                        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                                                    [new RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer()],
                                                                                                    (AnalyzerOptions)null);
                                        var diagnostics = await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken)
                                                                                        .ConfigureAwait(false);

                                        return diagnostics.OrderBy(static diagnostic => diagnostic.Location.SourceSpan.Start)
                                                          .Select(diagnostic => $"{diagnostic.Id} {code.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length)}")
                                                          .ToList();
                                    },
                                    cancellationToken);
            var completed = await Task.WhenAny(analysis, Task.Delay(TimeSpan.FromSeconds(60), cancellationToken)).ConfigureAwait(false);

            if (completed != analysis)
            {
                await cancellationTokenSource.CancelAsync().ConfigureAwait(false);
            }

            Assert.AreSame(analysis, completed, "The analysis did not finish within the bound.");
            Assert.AreEqual(string.Join(" | ",
                                        expectedPairs.Select(static pair => $"{RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId} {pair}")),
                            string.Join(" | ", await analysis.ConfigureAwait(false)));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies a pair whose content starts with a method named <c>with</c> followed by <c>(</c> is not reported as an element
    /// of a collection expression, as its first element and behind another one, at ordinary depth and in a statement too deep
    /// to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    public async Task PairAroundContentStartingWithAWithInvocationAsAnElementIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(with(5)), 1, (with(5).ToString()), (with(5) + 1)])", length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around a range without a left operand that is an element of a collection expression is not reported,
    /// at ordinary depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    public async Task PairAroundARangeWithoutLeftOperandAsAnElementIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(..a)])", length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around a method named <c>with</c> that is the receiver at the start of a collection-expression element,
    /// directly and as the receiver of a receiver, is not reported, at ordinary depth and in a statement too deep to read again
    /// without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    public async Task PairAroundAWithInvocationAsTheReceiverAtTheStartOfAnElementIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(with(5)).ToString(), (with(5)).ToString().Length])", length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around a method named <c>with</c> that is the left operand at the start of a collection-expression
    /// element, directly and in a longer chain, is not reported, at ordinary depth and in a statement too deep to read again
    /// without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    public async Task PairAroundAWithInvocationAsTheOperandAtTheStartOfAnElementIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(with(5)) + 1, (with(5)) + 1 + 2])", length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that of nested pairs at the start of a collection-expression element, the outer pair is not reported when the
    /// content through the inner pair starts with a <c>with</c> invocation or with <c>..</c>, and the inner pair is reported,
    /// while around other content both are reported, at ordinary depth and in a statement too deep to read again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    public async Task PairDirectlyInsideAPairAtTheStartOfAnElementIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([((with(5))).ToString(), ((..a)), ((a))])", length),
                                       "(with(5))",
                                       "(..a)",
                                       "((a))",
                                       "(a)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair that is an element of a collection expression is reported when its content starts neither with
    /// <c>..</c> nor with <c>with</c> followed by <c>(</c>: a name, a binary expression, a range with a left operand, and a
    /// name <c>with</c> that no <c>(</c> follows, at ordinary depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    public async Task PairThatIsAnElementIsReportedAtAnyDepthWhenItsContentStartsWithNeitherARangeNorAWithInvocation(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(a), (a + b), (a..b), (with)])", length),
                                       "(a)",
                                       "(a + b)",
                                       "(a..b)",
                                       "(with)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around primary content that is the receiver or the left operand at the start of a collection-expression
    /// element is reported when its content does not start with <c>with</c> followed by <c>(</c>, at ordinary depth and in a
    /// statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-002")]
    public async Task PairAsTheReceiverOrOperandAtTheStartOfAnElementIsReportedAtAnyDepthWhenItsContentDoesNotStartWithAWithInvocation(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(a).ToString(), (a) + b, (with).ToString()])", length),
                                       "(a)",
                                       "(a)",
                                       "(with)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair whose content starts with a method named <c>with</c> written with a Unicode escape followed by
    /// <c>(</c> is reported at the start of a collection-expression element, as the element, as a receiver, as a left
    /// operand, and as a pair around such a receiver or operand together with the pair inside it, at ordinary depth and in a
    /// statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(\\u0077ith(5)), (\\u0077ith(5)).ToString(), (\\u0077ith(5)) + 1, ((\\u0077ith(5)).ToString()), ((\\u0077ith(5)) + 1)])",
                                                 length),
                                       "(\\u0077ith(5))",
                                       "(\\u0077ith(5))",
                                       "(\\u0077ith(5))",
                                       "((\\u0077ith(5)).ToString())",
                                       "(\\u0077ith(5))",
                                       "((\\u0077ith(5)) + 1)",
                                       "(\\u0077ith(5))").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair whose content starts with the verbatim name <c>@with</c> followed by <c>(</c> is reported at the start
    /// of a collection-expression element, as the element, as a receiver, and as a left operand, at ordinary depth and in a
    /// statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task PairAroundAVerbatimWithInvocationAtTheStartOfAnElementIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([(@with(5)), (@with(5)).ToString(), (@with(5)) + 1])", length),
                                       "(@with(5))",
                                       "(@with(5))",
                                       "(@with(5))").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that of a pair around a receiver or a left operand that is a pair around a method named <c>with</c> at the
    /// start of a collection-expression element, the outer pair is not reported and the inner pair is, at ordinary depth and
    /// in a statement too deep to read again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-002")]
    public async Task PairAroundAReceiverOrAnOperandAroundAWithInvocationAtTheStartOfAnElementIsNotReportedAtAnyDepthWhileTheInnerPairIs(int length)
    {
        await AssertReportedPairsAsync(Statement("F([((with(5)).ToString()), ((with(5)) + 1)])", length),
                                       "(with(5))",
                                       "(with(5))").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair at the start of a collection-expression element is not reported when its content, read past a pair it
    /// starts with that is not reported, starts with <c>..</c> or with a method named <c>with</c> followed by <c>(</c>: as the
    /// element around a binary expression, as a receiver, and as a left operand, at ordinary depth and in a statement too deep
    /// to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    public async Task PairAroundContentStartingWithAKeptPairAtTheStartOfAnElementIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([((..a) + b), ((..a).ToString()).Length, ((with(5) + 1).ToString()).Length, ((..a).ToString()) + \"x\"])",
                                                 length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair that is a collection-expression element is reported when its content starts with the <c>(</c> of a
    /// tuple rather than of a parenthesized expression, even though the tuple starts with a method named <c>with</c>, at
    /// ordinary depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    public async Task PairAroundATupleStartingWithAWithInvocationAsAnElementIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([((with(5), 1))])", length), "((with(5), 1))").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair inside a collection-expression element whose opening parenthesis is not the element's first token, as
    /// an argument and as an operand, is reported whatever its content starts with, at ordinary depth and in a statement too
    /// deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task PairThatDoesNotStartAnElementIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F([F((a)), 1 + (b), 1 + (with(5)), F((..a))])", length),
                                       "(a)",
                                       "(b)",
                                       "(with(5))",
                                       "(..a)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around a query in front of the <c>into</c> of a <c>select</c> continuation, a <c>group</c>
    /// continuation, and a <c>join</c> clause is not reported, at ordinary depth and in a statement too deep to read again
    /// without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    public async Task PairInFrontOfIntoAroundAQueryIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (from q in ys select q) into g select g) + F(from p in xs group p by (from q in ys select q) into g select g) + F(from p in xs join q in ys on p equals (from r in ys select r) into g select g)",
                                                 length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> is not reported when a query ends at the last token of its content along the
    /// right edge: the right operand of a binary operator, the false branch of a conditional expression, the right side of an
    /// assignment, and the expression body of a lambda behind an assignment and behind a conditional expression, at ordinary
    /// depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    public async Task PairInFrontOfIntoAroundContentEndingInAQueryAlongTheRightEdgeIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (e ?? from q in ys select q) into g select g) + F(from p in xs select (c ? xs : from q in ys select q) into g select g) + F(from p in xs select (e = from q in ys select q) into g select g) + F(from p in xs select (f = y => from q in ys select q) into g select g) + F(from p in xs select (c ? xs : y => from q in ys select q) into g select g)",
                                                 length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> is not reported when a query ends at the last token of its content behind a
    /// prefix operator, in a <c>select</c>, a <c>group</c>, and a <c>join</c> clause, or behind the <c>..</c> of a range, at
    /// ordinary depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    public async Task PairInFrontOfIntoAroundContentEndingInAQueryBehindAPrefixOperatorOrARangeIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (-from q in ys select q) into g select g) + F(from p in xs select (!from q in ys select q) into g select g) + F(from p in xs select (+from q in ys select q) into g select g) + F(from p in xs select (~from q in ys select q) into g select g) + F(from p in xs select (^from q in ys select q) into g select g) + F(from p in xs group p by (-from q in ys select q) into g select g) + F(from p in xs join q in ys on p equals (-from r in ys select r) into g select g) + F(from p in xs select (a..from q in ys select q) into g select g)",
                                                 length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> is not reported when its content ends in a pair, or in several, around a query:
    /// the right operand of a binary operator, of <c>??</c>, and of a range, the false branch of a conditional expression, the
    /// operand of a prefix operator, and nested right operands, at ordinary depth and in a statement too deep to read again
    /// without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    public async Task PairInFrontOfIntoAroundContentEndingInAPairAroundAQueryIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (a + (from q in ys select q)) into g select g) + F(from p in xs select (e ?? (from q in ys select q)) into g select g) + F(from p in xs select (a..(from q in ys select q)) into g select g) + F(from p in xs select (c ? xs : (from q in ys select q)) into g select g) + F(from p in xs select (-(from q in ys select q)) into g select g) + F(from p in xs select (a + (b + (from q in ys select q))) into g select g)",
                                                 length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that of a pair in front of <c>into</c> around an assignment whose right side is a pair around a query, the
    /// outer pair is not reported and the pair around the right side is, at ordinary depth and in a statement too deep to read
    /// again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairAroundAQueryAsTheRightSideOfAnAssignmentInsideAKeptPairInFrontOfIntoIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (e = (from q in ys select q)) into g select g)", length),
                                       "(from q in ys select q)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that of nested pairs around a query in front of <c>into</c> the outer pair is not reported and the inner pair
    /// is, at ordinary depth and in a statement too deep to read again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairDirectlyInsideAPairInFrontOfIntoAroundAQueryIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select ((from q in ys select q)) into g select g)", length),
                                       "(from q in ys select q)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that of a pair in front of <c>into</c> around a query that itself ends with a pair, the outer pair is not
    /// reported and the query's own trailing pair is, at ordinary depth and in a statement too deep to read again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairInFrontOfIntoAroundAQueryEndingWithAPairIsNotReportedAtAnyDepthWhileTheQuerysTrailingPairIs(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (from q in ys select (q + 1)) into g select g)", length),
                                       "(q + 1)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that of a pair in front of <c>into</c> around a pair around a query that itself ends with a pair, the outer
    /// pair is not reported, because the query ends at the token reached by reading past the inner pair, and the inner pair
    /// and the query's own trailing pair are, at ordinary depth and in a statement too deep to read again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairInFrontOfIntoAroundAPairAroundAQueryEndingWithAPairIsNotReportedAtAnyDepthWhileTheInnerPairsAre(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select ((from q in ys select (q + 1))) into g select g)", length),
                                       "(from q in ys select (q + 1))",
                                       "(q + 1)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair that is the whole expression in front of <c>into</c> is reported when no query ends at the last token
    /// of its content: content without a query, in a <c>select</c>, a <c>group</c>, and a <c>join</c> clause, a query in the
    /// true branch of a conditional expression, a query that an argument list or a block closes, behind a binary operator, a
    /// prefix operator, and a range, and inside a pair at the end of the content, which is reported as an operand too, at
    /// ordinary depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairInFrontOfIntoIsReportedAtAnyDepthWhenNoQueryEndsAtTheLastTokenOfItsContent(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (p + 1) into g select g) + F(from p in xs group p by (p % 2) into g select g) + F(from p in xs join q in ys on p equals (q) into g select g) + F(from p in xs select (c ? from q in ys select q : xs) into g select g) + F(from p in xs select (xs.Concat(from q in ys select q)) into g select g) + F(from p in xs select (a + F(from q in ys select q)) into g select g) + F(from p in xs select (-F(from q in ys select q)) into g select g) + F(from p in xs select (a..F(from q in ys select q)) into g select g) + F(from p in xs select (a + (F(from q in ys select q))) into g select g) + F(from p in xs select (f = y => { return from q in ys select q; }) into g select g)",
                                                 length),
                                       "(p + 1)",
                                       "(p % 2)",
                                       "(q)",
                                       "(c ? from q in ys select q : xs)",
                                       "(xs.Concat(from q in ys select q))",
                                       "(a + F(from q in ys select q))",
                                       "(-F(from q in ys select q))",
                                       "(a..F(from q in ys select q))",
                                       "(a + (F(from q in ys select q)))",
                                       "(F(from q in ys select q))",
                                       "(f = y => { return from q in ys select q; })").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around primary content that is an operand at the end of the expression in front of <c>into</c> is
    /// reported: the right operand of a binary operator in a <c>select</c>, a <c>group</c>, and a <c>join</c> clause, the
    /// operand of a prefix operator, the outer and the inner pair of a nested operand, and the right operand of a range, at
    /// ordinary depth and in a statement too deep to read again without them
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-002")]
    public async Task PairAroundPrimaryContentAsAnOperandInFrontOfIntoIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select a + (p) into g select g) + F(from p in xs group p by b + (p) into g select g) + F(from p in xs join q in ys on p equals b + (q) into g select g) + F(from p in xs select -(p) into g select g) + F(from p in xs select a * ((p)) into g select g) + F(from p in xs select a..(p) into g select g)",
                                                 length),
                                       "(p)",
                                       "(p)",
                                       "(q)",
                                       "(p)",
                                       "((p))",
                                       "(p)",
                                       "(p)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around non-primary content that is an operand at the end of the expression in front of <c>into</c> is
    /// not reported, at ordinary depth and in a statement too deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-002")]
    public async Task PairAroundNonPrimaryContentAsAnOperandInFrontOfIntoIsNotReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select a * (p + b) into g select g)", length)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in a query clause that no <c>into</c> follows is reported, at ordinary depth and in a statement too
    /// deep to read again without it
    /// </summary>
    /// <param name="length">Number of operands of the chain behind the expression</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(2)]
    [DataRow(ChainLength)]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairInAQueryClauseThatNoIntoFollowsIsReportedAtAnyDepth(int length)
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs where (p > 0) select (p + 1))", length), "(p > 0)", "(p + 1)").ConfigureAwait(false);
    }

    #endregion // Tests
}