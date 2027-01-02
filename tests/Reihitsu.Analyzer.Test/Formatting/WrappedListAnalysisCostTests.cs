using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the time <see cref="RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer"/>,
/// <see cref="RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer"/>,
/// <see cref="RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer"/>,
/// <see cref="RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer"/>,
/// <see cref="RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer"/>,
/// <see cref="RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer"/>,
/// <see cref="RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer"/>,
/// <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer"/>,
/// <see cref="RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer"/>,
/// <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer"/>,
/// <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer"/>, and
/// <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer"/> take on a list with many elements
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class WrappedListAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of elements of the base input
    /// </summary>
    private const int BaseSize = 2000;

    /// <summary>
    /// The nesting depth of the base input
    /// </summary>
    private const int BaseDepth = 50;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a switch expression with many arms is analyzed in time proportional to their number, with every arm on a line
    /// of its own and with all of them on one line, where every arm but the first is reported
    /// </summary>
    /// <param name="separator">The text behind the comma of each arm</param>
    /// <param name="isReported">Whether the arms behind the first one are reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", false, DisplayName = "Every arm on its own line")]
    [DataRow(" ", true, DisplayName = "Every arm on one line")]
    public async Task ASwitchExpressionWithManyArmsIsAnalyzedInLinearTime(string separator, bool isReported)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer>(TestContext,
                                                                                                                                       DocumentationMode.Parse,
                                                                                                                                       BaseSize,
                                                                                                                                       size => $"class C\n{{\nint _a = _b switch\n{{\n{AnalysisCostVerifier.Repeat($"1 => 2,{separator}", size)}_ => 3\n}};\n}}",
                                                                                                                                       size => isReported
                                                                                                                                                   ? size
                                                                                                                                                   : 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an argument list with many arguments is analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AnArgumentListWithManyArgumentsIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer>(TestContext,
                                                                                                                                    DocumentationMode.Parse,
                                                                                                                                    BaseSize,
                                                                                                                                    size => $"class C\n{{\nobject _a = M({AnalysisCostVerifier.Repeat("1,\n", size)}2\n);\n}}",
                                                                                                                                    _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that argument lists nested in each other, each with a comment that holds its closing parenthesis on a later line,
    /// are analyzed in time proportional to the nesting depth. None of them is reported, because the time the compiler takes to
    /// look for a suppression around each reported diagnostic grows with its depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedArgumentListsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer>(TestContext,
                                                                                                                                    DocumentationMode.Parse,
                                                                                                                                    BaseDepth,
                                                                                                                                    depth => $"class C\n{{\nobject _a = {AnalysisCostVerifier.Repeat("M(1, ", depth)}2{AnalysisCostVerifier.Repeat(" /* c */\n)", depth)};\n}}",
                                                                                                                                    _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many calls, each with the opening parenthesis of its argument list on a later line, are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyArgumentListsBelowTheirNamesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer>(TestContext,
                                                                                                                                        DocumentationMode.Parse,
                                                                                                                                        BaseSize,
                                                                                                                                        size => $"class C\n{{\nobject[] _a = {{ {AnalysisCostVerifier.Repeat("M\n(1), ", size)}}};\n}}",
                                                                                                                                        size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an argument list whose commas all start a line is analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyCommasBelowTheirArgumentsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseSize,
                                                                                                                               size => $"class C\n{{\nobject _a = M({AnalysisCostVerifier.Repeat("1\n, ", size)}2);\n}}",
                                                                                                                               size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that argument lists nested in each other, each behind its name, are analyzed in time proportional to the
    /// nesting depth. None of them is reported, because the time the compiler takes to look for a suppression around each
    /// reported diagnostic grows with its depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedArgumentListsWithTheirParenthesesInPlaceAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer>(TestContext,
                                                                                                                                        DocumentationMode.Parse,
                                                                                                                                        BaseDepth,
                                                                                                                                        depth => $"class C\n{{\nobject _a = {AnalysisCostVerifier.Repeat("M(1,\n", depth)}2{AnalysisCostVerifier.Repeat(")", depth)};\n}}",
                                                                                                                                        _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that argument lists nested in each other, each with its comma behind its argument, are analyzed in time
    /// proportional to the nesting depth. None of them is reported, because the time the compiler takes to look for a
    /// suppression around each reported diagnostic grows with its depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedArgumentListsWithTheirCommasInPlaceAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer>(TestContext,
                                                                                                                               DocumentationMode.Parse,
                                                                                                                               BaseDepth,
                                                                                                                               depth => $"class C\n{{\nobject _a = {AnalysisCostVerifier.Repeat("M(", depth)}2{AnalysisCostVerifier.Repeat(",\n1)", depth)};\n}}",
                                                                                                                               _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many attributes, each with its first argument below the opening parenthesis, are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyAttributesWithTheirFirstArgumentBelowTheParenthesisAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer>(TestContext,
                                                                                                                                DocumentationMode.Parse,
                                                                                                                                BaseSize,
                                                                                                                                size => $"{AnalysisCostVerifier.Repeat("[A(\n1, 2)]\n", size)}class C\n{{\n}}",
                                                                                                                                size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an attribute argument list with many arguments on one line and a line break inside the last one is
    /// analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AnAttributeArgumentListWithManyArgumentsOnOneLineIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>(TestContext,
                                                                                                                                         DocumentationMode.Parse,
                                                                                                                                         BaseSize,
                                                                                                                                         size => $"[A({AnalysisCostVerifier.Repeat("1, ", size)}2 +\n3)]\nclass C\n{{\n}}",
                                                                                                                                         _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an attribute argument list with many arguments, each on a line of its own, is analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AnAttributeArgumentListWithManyArgumentsOnTheirOwnLinesIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>(TestContext,
                                                                                                                                         DocumentationMode.Parse,
                                                                                                                                         BaseSize,
                                                                                                                                         size => $"[A({AnalysisCostVerifier.Repeat("1,\n", size)}2)]\nclass C\n{{\n}}",
                                                                                                                                         _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an attribute argument list whose first argument is an array with arrays nested in each other, on
    /// one line, and whose last argument spans lines is analyzed in time proportional to the nesting depth. Attribute
    /// argument lists nest in each other only in a file that does not compile
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AnAttributeArgumentWithADeepNestingIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>(TestContext,
                                                                                                                                         DocumentationMode.Parse,
                                                                                                                                         BaseDepth,
                                                                                                                                         depth => $"[A({AnalysisCostVerifier.Repeat("new[] {{ ", depth)}1{AnalysisCostVerifier.Repeat(" }}", depth)}, 2 +\n3)]\nclass C\n{{\n}}",
                                                                                                                                         _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many constraint clauses, each with its first constraint below the colon, are analyzed in time
    /// proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyConstraintClausesWithTheirFirstConstraintBelowTheColonAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer>(TestContext,
                                                                                                                                DocumentationMode.Parse,
                                                                                                                                BaseSize,
                                                                                                                                size => string.Concat(Enumerable.Range(0,
                                                                                                                                                                       size)
                                                                                                                                                                .Select(index => $"interface I{index}<T> where T :\nJ, K {{ }}\n")),
                                                                                                                                size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a constraint clause with many constraints on one line and a line break inside the last one is analyzed
    /// in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AConstraintClauseWithManyConstraintsOnOneLineIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer>(TestContext,
                                                                                                                                  DocumentationMode.Parse,
                                                                                                                                  BaseSize,
                                                                                                                                  size => $"class C<T> where T : {AnalysisCostVerifier.Repeat("I, ", size)}J<\nT>\n{{\n}}",
                                                                                                                                  _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a constraint clause with many constraints, each on a line of its own, is analyzed in time proportional
    /// to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AConstraintClauseWithManyConstraintsOnTheirOwnLinesIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer>(TestContext,
                                                                                                                                  DocumentationMode.Parse,
                                                                                                                                  BaseSize,
                                                                                                                                  size => $"class C<T> where T : {AnalysisCostVerifier.Repeat("I,\n", size)}J\n{{\n}}",
                                                                                                                                  _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a constraint clause whose first constraint holds type argument lists nested in each other, on one
    /// line, and whose last constraint spans lines is analyzed in time proportional to the nesting depth. Constraint
    /// clauses do not nest in each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task AConstraintWithADeepNestingIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer>(TestContext,
                                                                                                                                  DocumentationMode.Parse,
                                                                                                                                  BaseDepth,
                                                                                                                                  depth => $"class C<T> where T : {AnalysisCostVerifier.Repeat("J<", depth)}T{AnalysisCostVerifier.Repeat(">", depth)}, J<\nT>\n{{\n}}",
                                                                                                                                  _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a constraint clause whose commas all start a line is analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyCommasBelowTheirConstraintsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer>(TestContext,
                                                                                                                                 DocumentationMode.Parse,
                                                                                                                                 BaseSize,
                                                                                                                                 size => $"class C<T> where T : {AnalysisCostVerifier.Repeat("I\n, ", size)}J\n{{\n}}",
                                                                                                                                 size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a collection expression with many elements is analyzed in time proportional to their number
    /// </summary>
    /// <param name="element">The text of each element, with the separator behind it</param>
    /// <param name="last">The text behind the last separator</param>
    /// <param name="expectedCount">The number of diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    1,\n", "    2\n", 0, DisplayName = "Every element in its place")]
    [DataRow("    /* c */ 1,\n", "    2\n", 0, DisplayName = "A comment starts the line of every element")]
    [DataRow("1, ", "2\n", 1, DisplayName = "Every element on one line")]
    public async Task ACollectionExpressionWithManyElementsIsAnalyzedInLinearTime(string element, string last, int expectedCount)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                                       DocumentationMode.Parse,
                                                                                                                                       BaseSize,
                                                                                                                                       size => $"class C\n{{\nobject _a =\n[\n{AnalysisCostVerifier.Repeat(element, size)}{last}];\n}}",
                                                                                                                                       _ => expectedCount)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a list pattern with many inner patterns is analyzed in time proportional to their number
    /// </summary>
    /// <param name="element">The text of each element, with the separator behind it</param>
    /// <param name="last">The text behind the last separator</param>
    /// <param name="expectedCount">The number of diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    1,\n", "    2\n", 0, DisplayName = "Every element in its place")]
    [DataRow("    /* c */ 1,\n", "    2\n", 0, DisplayName = "A comment starts the line of every element")]
    [DataRow("1, ", "2\n", 1, DisplayName = "Every element on one line")]
    public async Task AListPatternWithManyInnerPatternsIsAnalyzedInLinearTime(string element, string last, int expectedCount)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer>(TestContext,
                                                                                                                              DocumentationMode.Parse,
                                                                                                                              BaseSize,
                                                                                                                              size => $"class C\n{{\nbool _a = _b is\n[\n{AnalysisCostVerifier.Repeat(element, size)}{last}];\n}}",
                                                                                                                              _ => expectedCount)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that an array initializer with many elements or rows is analyzed in time proportional to their number
    /// </summary>
    /// <param name="element">The text of each element, with the separator behind it</param>
    /// <param name="reportedPerElement">The number of diagnostics for each element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    1,\n", 0, DisplayName = "Every element in its place")]
    [DataRow("    { 1 },\n", 0, DisplayName = "Every row on one line")]
    [DataRow("    {\n1\n}, // c\n", 0, DisplayName = "Every row on several lines")]
    [DataRow("    { 1,\n2 },\n", 2, DisplayName = "Both braces of every row out of place")]
    public async Task AnArrayInitializerWithManyElementsIsAnalyzedInLinearTime(string element, int reportedPerElement)
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer>(TestContext,
                                                                                                                                     DocumentationMode.Parse,
                                                                                                                                     BaseSize,
                                                                                                                                     size => $"class C\n{{\nobject _a = new[,]\n{{\n{AnalysisCostVerifier.Repeat(element, size)}{{ 2 }}\n}};\n}}",
                                                                                                                                     size => size
                                                                                                                                             * reportedPerElement)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that array creations nested in each other, each with its braces in place, are analyzed in time proportional to the
    /// nesting depth. None of them is reported, because the time the compiler takes to look for a suppression around each reported
    /// diagnostic grows with its depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedArrayInitializersAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer>(TestContext,
                                                                                                                                     DocumentationMode.Parse,
                                                                                                                                     BaseDepth,
                                                                                                                                     depth => $"class C\n{{\nobject _a = {AnalysisCostVerifier.Repeat("new[]\n{\n", depth)}1{AnalysisCostVerifier.Repeat("\n}", depth)};\n}}",
                                                                                                                                     _ => 0)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests
}