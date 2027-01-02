using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.FullPipeline;

/// <summary>
/// Regression tests for the cost of the wrap by width on nested code. Each run of the phases costs at least the length of the
/// document, so a wrap that needs one run per nesting level makes the formatting of deeply nested code many times slower. The
/// tests count the phases that run instead of the time they take, so the result is the same on every machine and under every
/// load
/// </summary>
[TestClass]
public class WrapByWidthNestingCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length, short enough that a small nesting makes every line too long
    /// </summary>
    private const int MaximumLineLength = 40;

    /// <summary>
    /// The nesting depth of the base input, deep enough that its innermost line is too long in every column
    /// </summary>
    private const int BaseDepth = 20;

    /// <summary>
    /// The nesting depth of the large input
    /// </summary>
    private const int LargeDepth = 2 * BaseDepth;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that nested code on a line over the maximum line length breaks at every nesting level and that code nested twice
    /// as deep takes no more runs of the phases
    /// </summary>
    /// <param name="description">What the input holds, for the message</param>
    /// <param name="start">The text in front of the outermost nesting level</param>
    /// <param name="front">The text of one nesting level in front of the nested code</param>
    /// <param name="behind">The text of one nesting level behind the nested code</param>
    [TestMethod]
    [DataRow("parenthesized operands", "", "1 + (", ")", DisplayName = "Parentheses in the last operand")]
    [DataRow("invoked parentheses", "", "(", " + 1)(0)", DisplayName = "Invoked parentheses in the first operand")]
    [DataRow("conditional expressions in arguments", "", "F(k > 1 ? 1 : ", ")", DisplayName = "Conditional expression in an argument")]
    [DataRow("calls", "", "F(1, ", ")", DisplayName = "Call in the last argument")]
    [DataRow("collection expressions", "", "[1, ", "]", DisplayName = "Collection expression in the last element")]
    [DataRow("property patterns", "k is ", "{ A: 1, B: ", " }", DisplayName = "Property pattern in the last subpattern")]
    [DataRow("lambda blocks", "", "1 + F(() => { return ", "; })", DisplayName = "Lambda with a block")]
    [DataRow("switch expressions", "", "k switch { 1 => 1 + ", ", _ => 1 }", DisplayName = "Switch expression in an arm")]
    public void NestedCodeOverTheMaximumLineLengthTakesNoMoreRunsWhenItIsNestedDeeper(string description, string start, string front, string behind)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var subject = $"Formatting nested {description} under {DescribeLineEnding(endOfLine)} line endings";
            var (basePhases, baseLines) = Format(CreateNestedCode(BaseDepth, start, front, behind), endOfLine);
            var (largePhases, largeLines) = Format(CreateNestedCode(LargeDepth, start, front, behind), endOfLine);

            Assert.IsGreaterThanOrEqualTo(LargeDepth - BaseDepth,
                                          largeLines - baseLines,
                                          $"{subject} must break every nesting level: {baseLines} lines at depth {BaseDepth} and {largeLines} lines at depth {LargeDepth}.");
            Assert.IsLessThanOrEqualTo(basePhases,
                                       largePhases,
                                       $"{subject} must not run the phases again for each nesting level: {basePhases} phases ran at depth {BaseDepth} and {largePhases} phases at depth {LargeDepth}.");
        }
    }

    /// <summary>
    /// Creates a document with a method that returns nested code on one line
    /// </summary>
    /// <param name="depth">The nesting depth</param>
    /// <param name="start">The text in front of the outermost nesting level</param>
    /// <param name="front">The text of one nesting level in front of the nested code</param>
    /// <param name="behind">The text of one nesting level behind the nested code</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateNestedCode(int depth, string start, string front, string behind)
    {
        var expression = $"{start}{string.Concat(Enumerable.Repeat(front, depth))}1{string.Concat(Enumerable.Repeat(behind, depth))}";

        return $"internal class C\n{{\n    internal object M(int k)\n    {{\n        return {expression};\n    }}\n}}\n";
    }

    /// <summary>
    /// Formats the document and counts the phases that run
    /// </summary>
    /// <param name="text">The source text, with LF line endings</param>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>The number of phases that ran, over all runs, and the number of lines of the output</returns>
    private (int Phases, int Lines) Format(string text, string endOfLine)
    {
        var phases = 0;
        var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(text, endOfLine), cancellationToken: TestContext.CancellationToken);

        Assert.IsEmpty(tree.GetDiagnostics(TestContext.CancellationToken), "The input must have no syntax error.");

        using (FormattingPipeline.ObserveContexts(_ => phases++))
        {
            var result = ReihitsuFormatter.FormatSyntaxTree(tree, MaximumLineLength, cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported, $"The input must not be refused: {result.Unsupported?.Reason}");

            return (phases, result.Output.GetText(TestContext.CancellationToken).Lines.Count);
        }
    }

    #endregion // Methods
}