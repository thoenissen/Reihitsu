using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests that the cost of <see cref="RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer"/> and of registering
/// <see cref="RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider"/> for every directive of a file, as Fix All does, grows
/// in proportion to the number of directives, not with its square
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the large input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time is
    /// within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of directives of the base input
    /// </summary>
    private const int BaseSize = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that many directives, each on its own line, are analyzed in time proportional to their number and that none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyDirectivesAreAnalyzedInLinearTime()
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseCalls = await RecordAnalysisAsync(BaseSize, endOfLine);
            var largeCalls = await RecordAnalysisAsync(largeSize, endOfLine);

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing {BaseSize} and {largeSize} directives under {endingName} line endings must take time in proportion to their number",
                                                              "analysis",
                                                              new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                              () => ReplayAsync(baseCalls),
                                                              () => ReplayAsync(largeCalls));
        }

        static Task ReplayAsync(SyntaxNodeActionRecorder<RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer> calls)
        {
            calls.Replay();

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Verifies that the fix is offered for every directive but the first of one line, at a cost in proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfManyDirectivesGrowsLinearly()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => CreateSource(size, " "), static size => size - 1);
    }

    /// <summary>
    /// Verifies that the fix is withheld for every directive behind text the parser skipped, at a cost in proportion to their number,
    /// although every gap adds a syntax error to the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task WithholdingTheFixOfManyDirectivesBehindSkippedTextGrowsLinearly()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => CreateSource(size, " ) "), static _ => 0);
    }

    /// <summary>
    /// Verifies that registering the fix for the directives of one line costs time in proportion to their number when as many <c>extern</c>
    /// keywords without the <c>alias</c> keyword stand in front of the block's first directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixBehindManyExternsWithoutTheAliasKeywordGrowsLinearly()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => $"namespace N;\n{string.Concat(Enumerable.Repeat("extern X;\n", size))}{CreateSource(size, " ")}",
                                                   static size => size - 1);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a file with the given number of directives
    /// </summary>
    /// <param name="size">The number of directives</param>
    /// <param name="gap">Text between two directives</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateSource(int size, string gap)
    {
        return $"{string.Join(gap, Enumerable.Range(0, size).Select(static index => $"extern alias A{index};"))}\n\nclass C\n{{\n}}\n";
    }

    /// <summary>
    /// Parses the source as a new document, so that no result of an earlier registration can be reused, and creates the diagnostic of every
    /// directive but the first
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="source">The source</param>
    /// <param name="size">The number of directives of the source</param>
    /// <returns>The document and the diagnostics</returns>
    private static async Task<(Document Document, IReadOnlyList<Diagnostic> Diagnostics)> CreateInputAsync(Project project, string source, int size)
    {
        var document = project.AddDocument("Test.cs", SourceText.From(source));
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var descriptor = new DiagnosticDescriptor(RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var directives = root.DescendantNodes()
                             .OfType<ExternAliasDirectiveSyntax>()
                             .Where(static directive => directive.AliasKeyword.IsMissing == false)
                             .ToList();

        Assert.HasCount(size, directives, "The parser must keep every directive of the input.");

        return (document, directives.Skip(1).Select(directive => Diagnostic.Create(descriptor, directive.GetLocation())).ToList());
    }

    /// <summary>
    /// Registers the fix for every diagnostic of a new document, one after another, and returns the number of registered actions
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="source">The source</param>
    /// <param name="size">The number of directives of the source</param>
    /// <returns>The number of registered actions</returns>
    private static async Task<int> RegisterAsync(Project project, string source, int size)
    {
        var (document, diagnostics) = await CreateInputAsync(project, source, size).ConfigureAwait(false);
        var codeFixProvider = new RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider();
        var actions = new List<CodeAction>();

        foreach (var diagnostic in diagnostics)
        {
            await codeFixProvider.RegisterCodeFixesAsync(new CodeFixContext(document,
                                                                            diagnostic,
                                                                            (action, _) => actions.Add(action),
                                                                            CancellationToken.None))
                                 .ConfigureAwait(false);
        }

        return actions.Count;
    }

    /// <summary>
    /// Runs the analyzer on a file with the given number of directives, each on its own line, asserts that it reports nothing, and returns
    /// the calls the analyzer driver made. Only these calls are measured: the driver's own time for a file grows with the square of the
    /// number of its extern alias directives and would hide how the analysis grows. No directive is reported, because a call cannot report
    /// once the driver has finished
    /// </summary>
    /// <param name="size">The number of directives</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The recorded calls</returns>
    private async Task<SyntaxNodeActionRecorder<RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer>> RecordAnalysisAsync(int size,
                                                                                                                                     string endOfLine)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(CreateSource(size, "\n").Replace("\n", endOfLine),
                                                    cancellationToken: TestContext.CancellationToken);
        var compilation = CSharpCompilation.Create("Cost", [syntaxTree]);
        var recorder = new SyntaxNodeActionRecorder<RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer>();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(recorder),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(syntaxTree),
                                                                                             null,
                                                                                             TestContext.CancellationToken);

        Assert.IsEmpty(diagnostics, "A directive on its own line must not be reported.");
        Assert.AreNotEqual(0, recorder.CallCount, "The analyzer must be called for the file.");

        return recorder;
    }

    /// <summary>
    /// Verifies the number of actions registered for the base and the large input, and that registering them costs time in proportion to
    /// the number of directives, under both line endings
    /// </summary>
    /// <param name="createSource">Creates the source, with LF line endings, of an input of the given size</param>
    /// <param name="getExpectedCount">Gets the number of actions of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyRegistrationGrowsLinearlyAsync(Func<int, string> createSource, Func<int, int> getExpectedCount)
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseSource = createSource(BaseSize).Replace("\n", endOfLine);
            var largeSource = createSource(largeSize).Replace("\n", endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("Cost", LanguageNames.CSharp);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix for {BaseSize} and {largeSize} directives under {endingName} line endings must take time in proportion to their number",
                                                                  "registration",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                                  async () => Assert.AreEqual(getExpectedCount(BaseSize),
                                                                                              await RegisterAsync(project,
                                                                                                                  baseSource,
                                                                                                                  BaseSize).ConfigureAwait(false)),
                                                                  async () => Assert.AreEqual(getExpectedCount(largeSize),
                                                                                              await RegisterAsync(project,
                                                                                                                  largeSource,
                                                                                                                  largeSize).ConfigureAwait(false)))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Methods
}