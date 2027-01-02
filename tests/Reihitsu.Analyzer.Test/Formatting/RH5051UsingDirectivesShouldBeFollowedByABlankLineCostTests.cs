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
/// Tests that the cost of <see cref="RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer"/> and of registering
/// <see cref="RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider"/> for every reported directive of a file, as Fix All does,
/// grows in proportion to the size of the file, not with its square. The rules for the other parts of a header read the same gaps
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5051UsingDirectivesShouldBeFollowedByABlankLineCostTests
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
    /// The number of namespaces, directives, or comment lines of the base input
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
    /// Verifies that many namespaces whose directive misses the blank line are analyzed in time proportional to their number. A syntax
    /// error in the gap behind every directive keeps the directives unreported, so the rule has to look for one behind each of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyNamespacesWithASyntaxErrorAreAnalyzedInLinearTime()
    {
        await VerifyAnalysisGrowsLinearlyAsync(static size => CreateNamespaces(size, "\n#error E\n"));
    }

    /// <summary>
    /// Verifies that a long gap with a blank line at its start is analyzed in time proportional to the number of its comment lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LongGapIsAnalyzedInLinearTime()
    {
        await VerifyAnalysisGrowsLinearlyAsync(static size => $"using System;\n\n{string.Concat(Enumerable.Repeat("// c\n", size))}class C;\n");
    }

    /// <summary>
    /// Verifies that a long block of directives with a blank line behind it is analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ManyDirectivesAreAnalyzedInLinearTime()
    {
        await VerifyAnalysisGrowsLinearlyAsync(static size => $"{string.Concat(Enumerable.Repeat("using System;\n", size))}\nclass C;\n");
    }

    /// <summary>
    /// Verifies that the fix is offered for the directive of every namespace, at a cost in proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixInManyNamespacesGrowsLinearly()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => CreateNamespaces(size, "\n"), static size => size);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a file with the given number of namespaces, each with one using directive and one class
    /// </summary>
    /// <param name="size">The number of namespaces</param>
    /// <param name="gap">Text between the directive and the class</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateNamespaces(int size, string gap)
    {
        return string.Concat(Enumerable.Range(0, size).Select(index => $"namespace N{index}\n{{\n    using System;{gap}    class C;\n}}\n\n"));
    }

    /// <summary>
    /// Parses the source as a new document, so that no result of an earlier registration can be reused, and creates the diagnostic of every
    /// directive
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
        var descriptor = new DiagnosticDescriptor(RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var directives = root.DescendantNodes()
                             .OfType<UsingDirectiveSyntax>()
                             .ToList();

        Assert.HasCount(size, directives, "The parser must keep every directive of the input.");

        return (document, directives.Select(directive => Diagnostic.Create(descriptor, directive.GetLocation())).ToList());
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
        var codeFixProvider = new RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider();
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
    /// Runs the analyzer on a file, asserts that it reports nothing, and returns the calls the analyzer driver made. Only these calls are
    /// measured, so the driver's own time cannot hide how the analysis grows. No directive is reported, because a call cannot report once
    /// the driver has finished
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>The recorded calls</returns>
    private async Task<SyntaxNodeActionRecorder<RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer>> RecordAnalysisAsync(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
        var compilation = CSharpCompilation.Create("Cost", [syntaxTree]);
        var recorder = new SyntaxNodeActionRecorder<RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer>();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(recorder),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(syntaxTree),
                                                                                             null,
                                                                                             TestContext.CancellationToken);

        Assert.IsEmpty(diagnostics, "The directives of the input must not be reported.");
        Assert.AreNotEqual(0, recorder.CallCount, "The analyzer must be called for the file.");

        return recorder;
    }

    /// <summary>
    /// Verifies that analyzing the base and the large input costs time in proportion to their sizes, under both line endings
    /// </summary>
    /// <param name="createSource">Creates the source, with LF line endings, of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyAnalysisGrowsLinearlyAsync(Func<int, string> createSource)
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseCalls = await RecordAnalysisAsync(createSource(BaseSize).Replace("\n", endOfLine));
            var largeCalls = await RecordAnalysisAsync(createSource(largeSize).Replace("\n", endOfLine));

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing inputs of size {BaseSize} and {largeSize} under {endingName} line endings must take time in proportion to their size",
                                                              "analysis",
                                                              new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                              () => ReplayAsync(baseCalls),
                                                              () => ReplayAsync(largeCalls));
        }

        static Task ReplayAsync(SyntaxNodeActionRecorder<RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer> calls)
        {
            calls.Replay();

            return Task.CompletedTask;
        }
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