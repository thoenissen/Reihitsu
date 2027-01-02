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
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the time <see cref="RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider"/> takes to decide whether it
/// offers its fix for comments that touch the token in front of them. Each test compares an input of a base size with one
/// eight times as large, as <see cref="LinearCostVerifier"/> describes. Each document is parsed before it is measured
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5104CommentsMustBeOnTheirOwnLineCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the time of the large input and the time of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix is offered for the comment behind each argument of many lists, and that deciding it for all of them
    /// takes time proportional to their number. The lists and the types that hold them have a fixed length, because finding the
    /// trivia of a line takes time proportional to the length of the list around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DecidingTheFixForCommentsThatTouchTheArgumentsOfManyListsTakesLinearTime()
    {
        const int listLength = 25;
        const int listsPerType = 20;

        await AssertRegistrationGrowsLinearlyAsync(1,
                                                   static size => AnalysisCostVerifier.Repeat($"class C\n{{\n{AnalysisCostVerifier.Repeat($"object _a = M({AnalysisCostVerifier.Repeat("1/* c */,\n", listLength)}1);\n", listsPerType)}}}\n",
                                                                                              size),
                                                   static size => size * listLength * listsPerType).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the fix is offered for a comment at the deep end of an operator chain, which nests one level deeper per
    /// operand, and that deciding it takes time proportional to the depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DecidingTheFixForACommentInADeepChainTakesLinearTime()
    {
        await AssertRegistrationGrowsLinearlyAsync(500,
                                                   static size => $"class C\n{{\nobject _a = 1/* c */ +\n{AnalysisCostVerifier.Repeat("1 +\n", size)}1;\n}}",
                                                   static _ => 1).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a document of the source, parses it, and creates the diagnostic of every comment
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">Source</param>
    /// <returns>The document and its diagnostics</returns>
    private static async Task<(Document Document, ImmutableArray<Diagnostic> Diagnostics)> CreateInputAsync(AdhocWorkspace workspace, string source)
    {
        var project = workspace.CurrentSolution.AddProject("Test", "Test", LanguageNames.CSharp);
        var document = project.AddDocument("Test.cs", SourceText.From(source));
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        var descriptor = new DiagnosticDescriptor(RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, root.DescendantTrivia().Where(static trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)).Select(trivia => Diagnostic.Create(descriptor, trivia.GetLocation())).ToImmutableArray());
    }

    /// <summary>
    /// Asks the code fix provider for the fix of every diagnostic and asserts that it is offered
    /// </summary>
    /// <param name="input">The document and its diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task RegisterAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics) input)
    {
        var codeFixProvider = new RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider();
        var actions = new List<CodeAction>();

        foreach (var diagnostic in input.Diagnostics)
        {
            var context = new CodeFixContext(input.Document,
                                             diagnostic,
                                             (action, _) => actions.Add(action),
                                             CancellationToken.None);

            await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);
        }

        Assert.HasCount(input.Diagnostics.Length, actions, "The fix must be offered for every comment.");
    }

    /// <summary>
    /// Asserts, under each line ending, that the fix is offered for every comment of the base input and of the input
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as large, and that deciding it takes time in proportion to the size
    /// </summary>
    /// <param name="baseSize">The size of the base input</param>
    /// <param name="createSource">Creates the source of an input of the given size, with LF line endings</param>
    /// <param name="getExpectedCount">Gets the number of comments of an input of the given size</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertRegistrationGrowsLinearlyAsync(int baseSize, Func<int, string> createSource, Func<int, int> getExpectedCount)
    {
        var largeSize = baseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, createSource(baseSize).Replace("\n", endOfLine)).ConfigureAwait(false);
                var largeInput = await CreateInputAsync(workspace, createSource(largeSize).Replace("\n", endOfLine)).ConfigureAwait(false);

                Assert.HasCount(getExpectedCount(baseSize), baseInput.Diagnostics);
                Assert.HasCount(getExpectedCount(largeSize), largeInput.Diagnostics);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Deciding the fix on inputs of size {baseSize} and {largeSize} under {endingName} line endings must take time in proportion to the size",
                                                                  "decision",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                                  () => RegisterAsync(baseInput),
                                                                  () => RegisterAsync(largeInput))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Methods
}