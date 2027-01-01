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
/// Tests for the time <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer"/> takes to check pattern chains,
/// measured as <see cref="LinearCostVerifier"/> states. An input holds only combinators the rule does not report, so the check
/// has to look at every one of them. Most tests measure only the rule's own calls, because the driver's work on the nodes takes
/// longer than the check and would hide how the check grows. Those calls are repeated on one tree, so what the rule keeps per
/// node is no longer computed when they are measured. The tests of the search for the tuple around a chain, whose answers the
/// rule keeps, therefore measure whole analyses by <see cref="AnalysisCostVerifier"/>, each on a tree no run has read
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of combinators of the base input, each of which stands in a chain of its own where the input has several chains
    /// </summary>
    private const int BaseSize = 300;

    /// <summary>
    /// The number of combinators of the base input of a test that measures whole analyses: large enough that a search with the square of the size outweighs the driver's work
    /// </summary>
    private const int AnalysisBaseSize = 1200;

    /// <summary>
    /// The column of the first token of the returned expression
    /// </summary>
    private const int ExpressionColumn = 15;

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
    /// Verifies that a wrapped chain behind <c>is</c> is checked in time proportional to its length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainWrappedBehindIsIsCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateWrappedChain).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a chain on one line is checked in time proportional to its length, although each combinator depends on whether another one is wrapped
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainOnOneLineIsCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateChainOnOneLine).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a wrapped chain of a switch-expression arm, whose combinators take their column from their own left pattern, is checked in time proportional to its length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainOfAnArmIsCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateChainOfAnArm).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a chain whose combinators stand alone above parentheses that span several lines is checked in time proportional to its length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainOfLoneCombinatorsAboveParenthesesIsCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateChainAboveParentheses).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that chains nested in parentheses in a tuple, each next to a pattern that spans several lines, are checked in time proportional to the depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainsNestedInParenthesesInATupleAreCheckedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(CreateNestingInATuple).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a chain whose combinators all stand between two comments that span several lines, and so on the line on which the chain starts, is checked in time proportional to its length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainWithCommentsThatSpanLinesIsCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateChainWithComments).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that wrapped chains combined by <c>||</c>, which nest to the left, are checked in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task WrappedChainsInOneConditionAreCheckedInLinearTime()
    {
        await AssertCheckGrowsLinearlyAsync(CreateWrappedChainsInOneCondition).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that chains combined by <c>||</c> in a tuple, each next to a pattern that spans several lines, are checked in time proportional to their number. Only the tuple around the condition keeps these combinators from being reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainsNextToMultiLinePatternsInOneConditionInATupleAreCheckedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(CreateChainsInOneConditionInATuple).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a chain behind <c>is</c> with every combinator on its own line
    /// </summary>
    /// <param name="size">The number of combinators the size counts</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateWrappedChain(int size)
    {
        var expression = new StringBuilder("x is 0");

        for (var index = 0; index < size; index++)
        {
            AppendLine(expression, ExpressionColumn + 2, "or 1");
        }

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates a chain behind <c>is</c> on one line
    /// </summary>
    /// <param name="size">The number of combinators the size counts</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateChainOnOneLine(int size)
    {
        return CreateSource("x is 0" + AnalysisCostVerifier.Repeat(" or 1", size));
    }

    /// <summary>
    /// Creates a chain behind <c>is</c> with a comment that spans two lines on each side of every combinator
    /// </summary>
    /// <param name="size">The number of combinators the size counts</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateChainWithComments(int size)
    {
        return CreateSource("x is 0" + AnalysisCostVerifier.Repeat(" /* a\nb */ or /* a\nb */ 1", size));
    }

    /// <summary>
    /// Creates a wrapped chain as the pattern of a switch-expression arm
    /// </summary>
    /// <param name="size">The number of combinators the size counts</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateChainOfAnArm(int size)
    {
        var expression = new StringBuilder("x switch");

        AppendLine(expression, ExpressionColumn, "{");
        AppendLine(expression, ExpressionColumn + 4, "0");

        for (var index = 0; index < size; index++)
        {
            AppendLine(expression, ExpressionColumn + 4, "or 1");
        }

        expression.Append(" => 1");
        AppendLine(expression, ExpressionColumn, "}");

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates a chain behind <c>is</c> with every combinator alone above a parenthesized pattern that spans several lines
    /// </summary>
    /// <param name="size">The number of combinators the size counts</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateChainAboveParentheses(int size)
    {
        var expression = new StringBuilder("x is 0");

        for (var index = 0; index < size; index++)
        {
            AppendLine(expression, ExpressionColumn + 2, "or");
            AppendLine(expression, ExpressionColumn + 2, "(");
            AppendLine(expression, ExpressionColumn + 6, "1");
            AppendLine(expression, ExpressionColumn + 6, "or 2");
            AppendLine(expression, ExpressionColumn + 2, ")");
        }

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates chains in a tuple, each in the parentheses of the one around it, the innermost of which has its combinator on the next line
    /// </summary>
    /// <param name="size">The number of combinators the size counts</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateNestingInATuple(int size)
    {
        var expression = new StringBuilder("(x is ");

        expression.Append(AnalysisCostVerifier.Repeat("1 or (", size))
                  .Append('2');

        // The innermost pattern stands behind "(x is " and the patterns around it
        AppendLine(expression, ExpressionColumn + 6 + (6 * size), "or 3");

        expression.Append(')', size)
                  .Append(", 1)");

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates a condition of chains behind <c>is</c>, combined by <c>||</c>, each with its combinator on its own line
    /// </summary>
    /// <param name="size">The number of combinators the size counts, one per chain</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateWrappedChainsInOneCondition(int size)
    {
        var expression = new StringBuilder("x is 0");

        AppendLine(expression, ExpressionColumn + 2, "or 1");

        for (var index = 1; index < size; index++)
        {
            AppendLine(expression, ExpressionColumn, "|| x is 0");
            AppendLine(expression, ExpressionColumn + 5, "or 1");
        }

        return CreateSource(expression.ToString());
    }

    /// <summary>
    /// Creates a condition in a tuple of chains behind <c>is</c>, combined by <c>||</c>, each with its combinator between a property pattern that spans several lines and its right pattern
    /// </summary>
    /// <param name="size">The number of combinators the size counts, one per chain</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateChainsInOneConditionInATuple(int size)
    {
        const string chain = "x is {\nA: 1\n} or 2";

        return CreateSource($"({chain}{AnalysisCostVerifier.Repeat($"\n|| {chain}", size - 1)}, 1)");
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
    /// Creates the source of a method that returns the expression, which starts at <see cref="ExpressionColumn"/>. The method is
    /// <c>extern</c>, so the compiler does not bind its body: the driver compiles method bodies before the analyzers run, and
    /// the binder recurses once per nesting level, which exhausts the stack on the deep input
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateSource(string expression)
    {
        return $"class C\n{{\n    extern object M(int x)\n    {{\n        return {expression};\n    }}\n}}";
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
    private static async Task<SyntaxNodeActionRecorder<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer>> RecordAsync(CSharpCompilation compilation,
                                                                                                                                CancellationToken cancellationToken)
    {
        var recorder = new SyntaxNodeActionRecorder<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer>();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(recorder),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(compilation.SyntaxTrees.Single()),
                                                                                             null,
                                                                                             cancellationToken)
                                                        .ConfigureAwait(false);

        Assert.IsEmpty(diagnostics, "The input must be laid out correctly, so that the check looks at every combinator.");

        return recorder;
    }

    /// <summary>
    /// Asserts, under each line ending, that the rule is called and reports nothing on the input of <see cref="BaseSize"/> and on
    /// the input <see cref="LinearCostVerifier.GrowthFactor"/> times as large, and that these calls take no more than
    /// <see cref="MaximumCostRatio"/> times as long on the large input as on the base input
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertCheckGrowsLinearlyAsync(Func<int, string> createSource)
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseCalls = await RecordAsync(Parse(createSource(BaseSize), endOfLine), TestContext.CancellationToken).ConfigureAwait(false);
            var largeCalls = await RecordAsync(Parse(createSource(largeSize), endOfLine), TestContext.CancellationToken).ConfigureAwait(false);

            Assert.IsGreaterThan(0, baseCalls.CallCount, "The rule must be called on the base input.");
            Assert.IsGreaterThan(0, largeCalls.CallCount, "The rule must be called on the large input.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Checking inputs of size {BaseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "check",
                                                              new LinearCostLimits(MaximumCostRatio, MaximumRounds, LargeRepetitions, true),
                                                              () => ReplayAsync(baseCalls),
                                                              () => ReplayAsync(largeCalls))
                                    .ConfigureAwait(false);
        }

        static Task ReplayAsync(SyntaxNodeActionRecorder<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer> calls)
        {
            calls.Replay();

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Asserts, under each line ending, that the rule reports nothing on the input of <see cref="AnalysisBaseSize"/> and on the
    /// input <see cref="LinearCostVerifier.GrowthFactor"/> times as large, and that the time of an analysis, each on a new tree,
    /// grows in proportion to the size
    /// </summary>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync(Func<int, string> createSource)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                                    DocumentationMode.Parse,
                                                                                                                                    AnalysisBaseSize,
                                                                                                                                    createSource,
                                                                                                                                    static _ => 0)
                                  .ConfigureAwait(false);
    }

    #endregion // Methods
}