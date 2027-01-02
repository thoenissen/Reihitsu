using System.Diagnostics;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.DocumentationComments;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Tests that the time <see cref="DocumentationCommentFormattingPhase"/> takes for deeply nested documentation elements grows in
/// proportion to their number, although the elements around an element decide whether it is in an XML namespace and inside a
/// <c>&lt;code&gt;</c> element. Each test compares one deeply nested comment with shallow ones that hold the same number of
/// elements in total. The comparison is a ratio, never an absolute budget, so a slow or loaded machine slows both sides, and it
/// uses the shortest of several measurements of each side
/// </summary>
[TestClass]
public class DocumentationElementNestingCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The nesting depth of the deep comment, and the number of nested elements in all shallow comments together. The parser needs
    /// more stack for the deep comment than a test thread has on every platform, so <see cref="DeepSourceParser"/> parses it
    /// </summary>
    private const int ElementCount = 4000;

    /// <summary>
    /// The number of shallow comments
    /// </summary>
    private const int ShallowFileCount = 100;

    /// <summary>
    /// The number of measurements of each side, of which the shortest counts
    /// </summary>
    private const int MeasurementCount = 5;

    /// <summary>
    /// The number of passes over the shallow comments before the measurements. The runtime optimizes the phase while it runs, so
    /// without them the first measurements of the shallow comments would be too slow and hide a cost that grows too fast
    /// </summary>
    private const int WarmUpPassCount = 40;

    /// <summary>
    /// The largest accepted ratio between the time for the deep comment and the time for all shallow comments. A cost in
    /// proportion to the number of elements gives about one or less; one that reads the elements around every element again
    /// gives a multiple of the bound, because it grows with the depth and approaches <see cref="ShallowFileCount"/>
    /// </summary>
    private const double MaximumTimeRatio = 4;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that deeply nested inline elements and deeply nested code elements are read at linear cost, in a default XML
    /// namespace, where none of them counts as one, and in no namespace
    /// </summary>
    /// <param name="name">The name of the nested elements</param>
    /// <param name="attribute">The attribute of the element around them, with a space in front of it</param>
    [TestMethod]
    [DataRow("a", " xmlns=\"urn:x\"", DisplayName = "Inline elements in a namespace")]
    [DataRow("code", " xmlns=\"urn:x\"", DisplayName = "Code elements in a namespace")]
    [DataRow("a", "", DisplayName = "Inline elements in no namespace")]
    [DataRow("code", "", DisplayName = "Code elements in no namespace")]
    public void DeeplyNestedElementsAreReadAtLinearCost(string name, string attribute)
    {
        // Arrange
        var deepRoot = Parse(CreateClass(name, attribute, ElementCount));
        var shallowRoots = Enumerable.Range(0, ShallowFileCount)
                                     .Select(_ => Parse(CreateClass(name, attribute, ElementCount / ShallowFileCount)))
                                     .ToArray();

        for (var pass = 0; pass < WarmUpPassCount; pass++)
        {
            Measure(shallowRoots);
        }

        // Act
        var deepTime = TimeSpan.MaxValue;
        var shallowTime = TimeSpan.MaxValue;

        for (var measurement = 0; measurement < MeasurementCount; measurement++)
        {
            var currentShallowTime = Measure(shallowRoots);
            var currentDeepTime = Measure(deepRoot);

            shallowTime = currentShallowTime < shallowTime ? currentShallowTime : shallowTime;
            deepTime = currentDeepTime < deepTime ? currentDeepTime : deepTime;
        }

        // Assert
        var ratio = deepTime / shallowTime;
        var times = $"{deepTime.TotalMilliseconds:F1} ms for {ElementCount} nested elements and {shallowTime.TotalMilliseconds:F1} ms for {ShallowFileCount} comments of {ElementCount / ShallowFileCount}, a ratio of {ratio:F1}";

        TestContext.WriteLine(times);

        Assert.IsLessThanOrEqualTo(MaximumTimeRatio, ratio, $"The time of the phase must grow in proportion to the number of elements: {times}.");
    }

    /// <summary>
    /// Creates a class with a field whose documentation nests one element many times on one line, which the phase keeps as written
    /// </summary>
    /// <param name="name">The name of the nested elements</param>
    /// <param name="attribute">The attribute of the element around them, with a space in front of it</param>
    /// <param name="depth">The number of nested elements</param>
    /// <returns>The source text</returns>
    private static string CreateClass(string name, string attribute, int depth)
    {
        var startTags = string.Concat(Enumerable.Repeat($"<{name}>", depth));
        var endTags = string.Concat(Enumerable.Repeat($"</{name}>", depth));

        return $"class C\n{{\n    /// <remarks{attribute}>{startTags}x{endTags}</remarks>\n    int A;\n}}";
    }

    /// <summary>
    /// Runs the phase on every tree, which it must keep as written
    /// </summary>
    /// <param name="roots">The roots of the trees</param>
    /// <returns>The time of all runs</returns>
    private TimeSpan Measure(params SyntaxNode[] roots)
    {
        var stopwatch = Stopwatch.StartNew();

        foreach (var root in roots)
        {
            var result = new DocumentationCommentFormattingPhase().Execute(root, new FormattingContext("\n"), TestContext.CancellationToken);

            Assert.AreSame(root, result, "The phase must keep elements on one line as written.");
        }

        stopwatch.Stop();

        return stopwatch.Elapsed;
    }

    /// <summary>
    /// Parses the source text
    /// </summary>
    /// <param name="source">The source text</param>
    /// <returns>The root of the parsed tree</returns>
    private SyntaxNode Parse(string source)
    {
        return DeepSourceParser.Parse(source, null, TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
    }

    #endregion // Methods
}