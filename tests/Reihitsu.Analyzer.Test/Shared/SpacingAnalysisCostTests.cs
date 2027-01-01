using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Regression tests for the time the spacing rules take to analyze a long list of siblings: statements whose checked gap
/// touches a comment, in front of the token and behind it, and list elements separated by commas, and a deep nesting of the
/// checked tokens. Every test builds one input of a base size and one eight times as large, asserts that exactly the one
/// wrong gap at the end of each input is reported, so an analyzer that does not run fails the test, and compares the time
/// their analysis takes. The wrong gap of a nesting stands in a statement of its own behind it, because the compiler takes
/// time quadratic to the depth to report a diagnostic inside the nesting, whichever analyzer reports it. Each input is parsed
/// before it is measured, so parsing it does not count. The rules that register a syntax-node action are measured by
/// <see cref="AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync{TAnalyzer}"/>, the others by their syntax-tree action
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class SpacingAnalysisCostTests
{
    #region Constants

    /// <summary>
    /// The number of siblings in the base input
    /// </summary>
    private const int BaseSize = 1000;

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
    /// The nesting depth of the base input, low enough that the parser reads the large input
    /// </summary>
    private const int BaseDepth = 100;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many statements with a comment in front of the checked token are analyzed in time proportional to the
    /// number of statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyGapsWithACommentInFrontOfTheTokenAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(new RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer(),
                                               RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                               static size => CreateMethod(Repeat("a = 1 /* c */;\n", size) + "a = 1 ;")).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many statements with a comment behind the checked token are analyzed in time proportional to the number
    /// of statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyGapsWithACommentBehindTheTokenAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(new RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer(),
                                               RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                               static size => CreateMethod(Repeat("M( /* c */ a);\n", size) + "M( a);")).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the commas of a long list without comments are analyzed in time proportional to the number of elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyCommasOfOneListAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(new RH6002CommasMustBeSpacedCorrectlyAnalyzer(),
                                               RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                               static size => CreateMethod($"var b = new[] {{ {Repeat("1, ", size)}1 , 1 }};")).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many calls with a comment in front of their opening parenthesis are analyzed in time proportional to the
    /// number of calls
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyOpeningParenthesesWithACommentInFrontAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(new RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer(),
                                               RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                               static size => CreateMethod(Repeat("M /* c */ (a);\n", size) + "M (a);")).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many element accesses with a comment in front of their opening bracket are analyzed in time proportional
    /// to the number of accesses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyOpeningBracketsWithACommentInFrontAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(new RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer(),
                                               RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                               static size => CreateMethod(Repeat("a = b /* c */ [0];\n", size)
                                                                           + "a = b [0];")).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many opening braces of one initializer with a comment behind each are analyzed in time proportional to
    /// the number of braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyOpeningBracesWithACommentBehindAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync(new RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer(),
                                               RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                               static size => CreateMethod($"var b = new[,] {{ {Repeat("{/* c */ 1 },\n", size)}{{1 }} }};")).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many <c>switch</c> keywords with a comment in front of each are analyzed in time proportional to the
    /// number of keywords
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyKeywordsWithACommentInFrontAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH6026KeywordsMustBePrecededBySpaceAnalyzer>(TestContext,
                                                                                                                     DocumentationMode.Parse,
                                                                                                                     BaseSize,
                                                                                                                     static size => CreateMethod(Repeat("a = a /* c */ switch { _ => 1 };\n",
                                                                                                                                                        size)
                                                                                                                                                 + "a = a  switch { _ => 1 };"),
                                                                                                                     static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that many range operators with a comment on both sides of each are analyzed in time proportional to the
    /// number of operators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyRangeOperatorsWithCommentsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer>(TestContext,
                                                                                                                           DocumentationMode.Parse,
                                                                                                                           BaseSize,
                                                                                                                           static size => CreateMethod(Repeat("M(1 /* c */ .. /* c */ 2);\n",
                                                                                                                                                              size)
                                                                                                                                                       + "M(1 .. 2);"),
                                                                                                                           static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that calls nested in each other are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedOpeningParenthesesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer>(TestContext,
                                                                                                                           DocumentationMode.Parse,
                                                                                                                           BaseDepth,
                                                                                                                           static depth => CreateMethod($"M({Repeat("M(1, ", depth)}2{Repeat(")", depth)});\nM( 2);"),
                                                                                                                           static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that element accesses nested in each other are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedOpeningBracketsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer>(TestContext,
                                                                                                                              DocumentationMode.Parse,
                                                                                                                              BaseDepth,
                                                                                                                              static depth => CreateMethod($"a = {Repeat("b[1, ", depth)}2{Repeat("]", depth)};\na = b[ 2];"),
                                                                                                                              static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that array creations nested in each other are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NestedOpeningBracesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer>(TestContext,
                                                                                                                      DocumentationMode.Parse,
                                                                                                                      BaseDepth,
                                                                                                                      static depth => CreateMethod($"var b = {Repeat("new object[] { ", depth)}2{Repeat(" }", depth)};\nvar c = new object[] {{2 }};"),
                                                                                                                      static _ => 1)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that switch expressions that follow each other, each the operand of the next one, are analyzed in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ChainedKeywordsAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync<RH6026KeywordsMustBePrecededBySpaceAnalyzer>(TestContext,
                                                                                                                     DocumentationMode.Parse,
                                                                                                                     BaseDepth,
                                                                                                                     static depth => CreateMethod($"a = a{Repeat(" switch { _ => 1 }", depth)};\na = a  switch {{ _ => 1 }};"),
                                                                                                                     static _ => 1)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a source with one method
    /// </summary>
    /// <param name="body">Statements of the method</param>
    /// <returns>The source</returns>
    private static string CreateMethod(string body)
    {
        return $"class C\n{{\n    void M(int a)\n    {{\n{body}\n    }}\n}}\n";
    }

    /// <summary>
    /// Repeats a text
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="count">The number of repetitions</param>
    /// <returns>The concatenated text</returns>
    private static string Repeat(string text, int count)
    {
        return string.Concat(Enumerable.Repeat(text, count));
    }

    /// <summary>
    /// Parses the source of an input with the given line ending and asserts that it parses without a syntax error
    /// </summary>
    /// <param name="source">The source, with LF line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The compilation of the parsed source</returns>
    private static CSharpCompilation Parse(string source, string endOfLine, CancellationToken cancellationToken)
    {
        var tree = CSharpSyntaxTree.ParseText(source.Replace("\n", endOfLine, StringComparison.Ordinal), cancellationToken: cancellationToken);

        Assert.IsEmpty(tree.GetDiagnostics(cancellationToken), "The input must parse without a syntax error.");

        return CSharpCompilation.Create("Test", [tree]);
    }

    /// <summary>
    /// Analyzes the syntax tree of the compilation and returns the identifiers of the reported diagnostics, analyzer
    /// exceptions included
    /// </summary>
    /// <param name="analyzer">Analyzer</param>
    /// <param name="compilation">The compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The identifiers of the diagnostics</returns>
    private static async Task<List<string>> AnalyzeAsync(DiagnosticAnalyzer analyzer,
                                                         CSharpCompilation compilation,
                                                         CancellationToken cancellationToken)
    {
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    [analyzer],
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync(compilation.SyntaxTrees.Single(), cancellationToken)
                                                        .ConfigureAwait(false);

        return diagnostics.Select(static diagnostic => diagnostic.Id)
                          .ToList();
    }

    /// <summary>
    /// Asserts, under each line ending, that the input of <see cref="BaseSize"/> and the input
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as large report the rule once and nothing else, and that the
    /// analysis of the large input takes no more than <see cref="MaximumCostRatio"/> times as long as the analysis of the
    /// base input
    /// </summary>
    /// <param name="analyzer">Analyzer</param>
    /// <param name="diagnosticId">ID of the rule</param>
    /// <param name="createSource">Creates the source of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync(DiagnosticAnalyzer analyzer, string diagnosticId, Func<int, string> createSource)
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        var cancellationToken = TestContext.CancellationToken;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseInput = Parse(createSource(BaseSize), endOfLine, cancellationToken);
            var largeInput = Parse(createSource(largeSize), endOfLine, cancellationToken);

            Assert.AreSequenceEqual([diagnosticId],
                                    await AnalyzeAsync(analyzer, baseInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the base input under {endingName} line endings.");
            Assert.AreSequenceEqual([diagnosticId],
                                    await AnalyzeAsync(analyzer, largeInput, cancellationToken).ConfigureAwait(false),
                                    $"The diagnostics of the large input under {endingName} line endings.");

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {BaseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                              "analysis",
                                                              new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, false),
                                                              () => AnalyzeAsync(analyzer, baseInput, cancellationToken),
                                                              () => AnalyzeAsync(analyzer, largeInput, cancellationToken))
                                    .ConfigureAwait(false);
        }
    }

    #endregion // Methods
}