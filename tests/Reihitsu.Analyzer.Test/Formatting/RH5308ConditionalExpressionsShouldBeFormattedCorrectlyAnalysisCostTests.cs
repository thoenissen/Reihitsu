using System;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer"/> takes to
/// check nested conditional expressions, measured as <see cref="LinearCostVerifier"/> states. An input nests conditionals
/// along one branch, each operator on its own line and in its column, because the check stops at the first operator it
/// reports. Only the rule's own calls are measured: the driver's work on the nodes takes longer than the check and would hide
/// how the check grows
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The nesting depth of the base input
    /// </summary>
    private const int BaseDepth = 100;

    /// <summary>
    /// The number of operands per nesting level in the chain that ends the innermost branch
    /// </summary>
    private const int ChainOperandsPerLevel = 40;

    /// <summary>
    /// The column of the outermost condition
    /// </summary>
    private const int ConditionColumn = 15;

    /// <summary>
    /// The largest accepted ratio between the time of the large input and the time of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of checks of the large input in one sample, so that a sample takes milliseconds
    /// </summary>
    private const int LargeRepetitions = 20;

    /// <summary>
    /// The stack size of the thread that parses an input. Roslyn's parser recurses once per nesting level and reports CS8078
    /// when the stack runs short, so the parse runs on a thread with a stack far larger than any input needs
    /// </summary>
    private const int ParserStackSize = 64 * 1024 * 1024;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that conditionals nested in the false branch are checked in time proportional to the depth. The innermost
    /// branch is a chain that nests to the right and grows with the depth, so a check that looks for the end of a branch on
    /// every level walks through the rest of the nesting and the chain each time
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ConditionalsNestedInTheFalseBranchAreCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateFalseBranchNesting).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that conditionals nested in the true branch are checked in time proportional to the depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ConditionalsNestedInTheTrueBranchAreCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateTrueBranchNesting).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that conditionals nested in parentheses in the false branch, which are checked with the outermost one, are checked
    /// in time proportional to the depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ConditionalsNestedInParenthesesAreCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateParenthesizedNesting).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a conditional in many pairs of parentheses in the false branch is checked in time proportional to the
    /// number of pairs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ConditionalInManyPairsOfParenthesesIsCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateConditionalInManyParentheses, static _ => 2).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates conditionals nested in the false branch, the innermost of which ends with a chain on one line
    /// </summary>
    /// <param name="depth">The nesting depth</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateFalseBranchNesting(int depth)
    {
        var expression = new StringBuilder("a");

        for (var level = 1; level < depth; level++)
        {
            AppendLine(expression, ConditionColumn + (4 * level), "? b");
            AppendLine(expression, ConditionColumn + (4 * level), ": a");
        }

        AppendLine(expression, ConditionColumn + (4 * depth), "? b");
        AppendLine(expression, ConditionColumn + (4 * depth), ": b");
        expression.Append(AnalysisCostVerifier.Repeat(" ?? b", depth * ChainOperandsPerLevel));

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates conditionals nested in the true branch
    /// </summary>
    /// <param name="depth">The nesting depth</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateTrueBranchNesting(int depth)
    {
        var expression = new StringBuilder("a");

        for (var level = 1; level < depth; level++)
        {
            AppendLine(expression, ConditionColumn + (4 * level), "? a");
        }

        AppendLine(expression, ConditionColumn + (4 * depth), "? b");
        AppendLine(expression, ConditionColumn + (4 * depth), ": b");

        for (var level = depth - 1; level > 0; level--)
        {
            AppendLine(expression, ConditionColumn + (4 * level), ": b");
        }

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates conditionals nested in the false branch, each in parentheses, so each starts three columns behind the
    /// <c>:</c> in front of it
    /// </summary>
    /// <param name="depth">The nesting depth</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateParenthesizedNesting(int depth)
    {
        var expression = new StringBuilder("a");
        var operatorColumn = ConditionColumn + 4;

        for (var level = 1; level < depth; level++)
        {
            AppendLine(expression, operatorColumn, "? b");
            AppendLine(expression, operatorColumn, ": (a");
            operatorColumn += 7;
        }

        AppendLine(expression, operatorColumn, "? b");
        AppendLine(expression, operatorColumn, ": b");
        expression.Append(')', depth - 1);

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates a conditional whose false branch is a conditional in as many pairs of parentheses as the depth
    /// </summary>
    /// <param name="depth">The number of pairs of parentheses</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateConditionalInManyParentheses(int depth)
    {
        var expression = new StringBuilder("a");
        var operatorColumn = ConditionColumn + 4;

        AppendLine(expression, operatorColumn, "? b");
        AppendLine(expression, operatorColumn, ": ");
        expression.Append('(', depth)
                  .Append('a');

        // The inner condition stands behind the colon, a space, and the parentheses
        operatorColumn += 2 + depth + 4;

        AppendLine(expression, operatorColumn, "? b");
        AppendLine(expression, operatorColumn, ": b");
        expression.Append(')', depth);

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Appends a line break and a line that starts at the given column
    /// </summary>
    /// <param name="builder">Builder</param>
    /// <param name="column">Column</param>
    /// <param name="text">Text of the line</param>
    private static void AppendLine(StringBuilder builder, int column, string text)
    {
        builder.Append('\n')
               .Append(' ', column)
               .Append(text);
    }

    /// <summary>
    /// Creates the source of a method that returns the expression, which starts at <see cref="ConditionColumn"/>. The method is
    /// <c>extern</c>, so the compiler does not bind its body: the driver compiles method bodies before the analyzers run, and
    /// the binder recurses once per nesting level, which exhausts the stack on the deep input
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateSource(string expression)
    {
        return $"class C\n{{\n    extern object M(bool a, object b)\n    {{\n        return {expression};\n    }}\n}}";
    }

    /// <summary>
    /// Parses a source on a thread with a stack of <see cref="ParserStackSize"/>, asserts that it has no syntax error, and
    /// creates a compilation of it
    /// </summary>
    /// <param name="source">The source, with LF line endings</param>
    /// <param name="endOfLine">Line ending of the parsed text</param>
    /// <returns>The compilation of the parsed source</returns>
    private static CSharpCompilation Parse(string source, string endOfLine)
    {
        var text = source.Replace("\n", endOfLine, StringComparison.Ordinal);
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

        Assert.IsEmpty(tree.GetDiagnostics(), "The input must parse without a syntax error.");

        return CSharpCompilation.Create("Cost", [tree]);
    }

    /// <summary>
    /// Runs the rule on a compilation, asserts that it reports nothing, and returns the calls the driver made. The diagnostics
    /// read here do not include the AD0001 of an analyzer exception; replaying the calls, which runs the rule without the
    /// driver, lets such an exception fail the test
    /// </summary>
    /// <param name="compilation">Compilation with one syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The recorded calls</returns>
    private static async Task<SyntaxNodeActionRecorder<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer>> RecordAsync(CSharpCompilation compilation,
                                                                                                                                    CancellationToken cancellationToken)
    {
        var recorder = new SyntaxNodeActionRecorder<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer>();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(recorder),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(compilation.SyntaxTrees.Single()),
                                                                                             null,
                                                                                             cancellationToken)
                                                        .ConfigureAwait(false);

        Assert.IsEmpty(diagnostics, "The input must be laid out correctly, so that the check reaches the innermost conditional.");

        return recorder;
    }

    /// <summary>
    /// Asserts, under each line ending, that the rule is called for every conditional and reports nothing on the input of
    /// <see cref="BaseDepth"/> and on the input <see cref="LinearCostVerifier.GrowthFactor"/> times as deep, and that these
    /// calls take no more than <see cref="MaximumCostRatio"/> times as long on the deep input as on the base input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given depth, with LF line endings</param>
    /// <param name="getCallCount">Gets the number of conditionals of an input of the given depth, or <see langword="null"/> when it is the depth</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertCheckGrowsLinearlyAsync(Func<int, string> createSource, Func<int, int> getCallCount = null)
    {
        const int largeDepth = BaseDepth * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseCalls = await RecordAsync(Parse(createSource(BaseDepth), endOfLine), TestContext.CancellationToken).ConfigureAwait(false);
            var largeCalls = await RecordAsync(Parse(createSource(largeDepth), endOfLine), TestContext.CancellationToken).ConfigureAwait(false);

            Assert.AreEqual(getCallCount?.Invoke(BaseDepth) ?? BaseDepth, baseCalls.CallCount, "The number of calls on the base input.");
            Assert.AreEqual(getCallCount?.Invoke(largeDepth) ?? largeDepth, largeCalls.CallCount, "The number of calls on the large input.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Checking conditionals nested {BaseDepth} and {largeDepth} levels deep under {endingName} line endings must take time in proportion to the depth",
                                                              "check",
                                                              MaximumCostRatio,
                                                              MaximumRounds,
                                                              LargeRepetitions,
                                                              true,
                                                              () => ReplayAsync(baseCalls),
                                                              () => ReplayAsync(largeCalls))
                                    .ConfigureAwait(false);
        }

        static Task ReplayAsync(SyntaxNodeActionRecorder<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer> calls)
        {
            calls.Replay();

            return Task.CompletedTask;
        }
    }

    #endregion // Methods
}