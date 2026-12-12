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
/// collection-expression element and in front of <c>into</c> in a statement nested more deeply than the analyzer's stack
/// allows reading the code again without a pair. Each pair stands at the deep end of a chain of binary operators, as its
/// leftmost operand holds it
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
                                        var compilation = CSharpCompilation.Create("Test", [CSharpSyntaxTree.ParseText(code, cancellationToken: cancellationToken)]);
                                        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation, [new RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer()], (AnalyzerOptions)null);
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
            Assert.AreEqual(string.Join(" | ", expectedPairs.Select(static pair => $"{RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId} {pair}")),
                            string.Join(" | ", await analysis.ConfigureAwait(false)));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies a pair around a method named <c>with</c> that is an element of a collection expression is not reported in a
    /// statement too deep to read again without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    public async Task PairAroundAWithInvocationAsAnElementIsNotReportedInADeepStatement()
    {
        await AssertReportedPairsAsync(Statement("F([(with(5))])", ChainLength)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around a range without a left operand that is an element of a collection expression is not reported in
    /// a statement too deep to read again without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    public async Task PairAroundARangeWithoutLeftOperandAsAnElementIsNotReportedInADeepStatement()
    {
        await AssertReportedPairsAsync(Statement("F([(..a)])", ChainLength)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair around a method named <c>with</c> that is the receiver at the start of a collection-expression element
    /// is not reported in a statement too deep to read again without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    public async Task PairAroundAWithInvocationAsTheReceiverAtTheStartOfAnElementIsNotReportedInADeepStatement()
    {
        await AssertReportedPairsAsync(Statement("F([(with(5)).ToString()])", ChainLength)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair whose opening parenthesis is the first token of a collection-expression element is not reported in a
    /// statement too deep to read again without it, whatever its content: a name, a binary expression, and a receiver
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    public async Task PairAtTheStartOfAnElementIsNotReportedInADeepStatementWhateverItsContent()
    {
        await AssertReportedPairsAsync(Statement("F([(a), (a + b), (a).ToString()])", ChainLength)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair inside a collection-expression element whose opening parenthesis is not the element's first token, as
    /// an argument, as an operand, and directly inside a pair at the start of the element, is still reported in a statement
    /// too deep to read again without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task PairThatDoesNotStartAnElementIsReportedInADeepStatement()
    {
        await AssertReportedPairsAsync(Statement("F([F((a)), 1 + (b), ((a))])", ChainLength), "(a)", "(b)", "(a)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> around a query, and around an assignment of a lambda whose body is a query, is
    /// not reported in a statement too deep to read again without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    public async Task PairInFrontOfIntoAroundContentEndingInAQueryIsNotReportedInADeepStatement()
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (from q in ys select q) into g select g) + F(from p in xs select (f = y => from q in ys select q) into g select g)", ChainLength)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in front of the <c>into</c> of a query continuation and of a <c>join</c> clause is not reported in a
    /// statement too deep to read again without it, whatever its content
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    public async Task PairInFrontOfIntoIsNotReportedInADeepStatementWhateverItsContent()
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs select (p + 1) into g select g) + F(from p in xs join q in ys on p equals (q) into g select g)", ChainLength)).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies a pair in a query clause that no <c>into</c> follows is still reported in a statement too deep to read again
    /// without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task PairInAQueryClauseThatNoIntoFollowsIsReportedInADeepStatement()
    {
        await AssertReportedPairsAsync(Statement("F(from p in xs where (p > 0) select (p + 1))", ChainLength), "(p > 0)", "(p + 1)").ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies the pairs that a statement too deep to read again keeps at the start of an element and in front of
    /// <c>into</c> are reported in a statement of ordinary depth, where their content decides them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-014")]
    public async Task PairsAtTheStartOfAnElementAndInFrontOfIntoAreReportedInAShallowStatement()
    {
        await AssertReportedPairsAsync(Statement("F([(a), (a + b)]) + F(from p in xs select (p + 1) into g select g) + F(from p in xs join q in ys on p equals (q) into g select g)", 2),
                                       "(a)",
                                       "(a + b)",
                                       "(p + 1)",
                                       "(q)").ConfigureAwait(false);
    }

    #endregion // Tests
}