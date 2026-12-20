using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Regression tests for the cost of registering the separate-line fix of
/// <see cref="Reihitsu.Analyzer.CodeFixes.Base.TargetAttributePlacementCodeFixProviderBase"/> for an attribute list deep in
/// nested blocks, using <see cref="RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider"/> as the concrete deriver
/// under test. The guard that withholds the fix walks the list's enclosing scopes, so its cost must grow in proportion to the
/// nesting depth, not with its square. The test registers the fix for a list of a base depth and for one eight times as deep
/// and compares the time it takes; the comparison is a ratio, never an absolute budget, and each time is the cheapest of
/// several alternating samples, measured both as processor time and as wall-clock time, so a loaded machine slows both depths
/// alike. A cost in proportion to the depth gives a ratio of about eight, a cost with its square about sixty-four, and the
/// bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class TargetAttributePlacementCodeFixProviderBaseCostTests
{
    #region Constants

    /// <summary>
    /// The factor between the depth of the deep input and the depth of the base input
    /// </summary>
    private const int GrowthFactor = 8;

    /// <summary>
    /// The largest accepted ratio between the cost of the deep input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 16;

    /// <summary>
    /// The number of rounds that always run; a round takes one sample of each depth
    /// </summary>
    private const int MinimumRounds = 3;

    /// <summary>
    /// The largest number of rounds; after <see cref="MinimumRounds"/>, the rounds stop once the time is within the bound
    /// </summary>
    private const int MaximumRounds = 9;

    /// <summary>
    /// The number of blocks that enclose the attribute list in the base input
    /// </summary>
    private const int BaseDepth = 200;

    /// <summary>
    /// The number of registrations of the deep input in one sample; a sample of the base input registers
    /// <see cref="GrowthFactor"/> times as many, so both samples cover about the same number of visited scopes
    /// </summary>
    private const int DeepRepetitions = 50;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The line endings each input is measured with
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix for a local function's attribute list deep in nested blocks is offered, indents the local
    /// function at its nesting depth, and is registered at a cost in proportion to the depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixGrowsLinearlyWithTheNestingDepth()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = endOfLine == "\n" ? "LF" : "CRLF";

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseDepth, endOfLine).ConfigureAwait(false);
                var deepInput = await CreateInputAsync(workspace, BaseDepth * GrowthFactor, endOfLine).ConfigureAwait(false);

                await AssertFixIndentsAtDepthAsync(baseInput, BaseDepth, endOfLine).ConfigureAwait(false);
                await AssertFixIndentsAtDepthAsync(deepInput, BaseDepth * GrowthFactor, endOfLine).ConfigureAwait(false);
                await MeasureAsync(baseInput, DeepRepetitions * GrowthFactor).ConfigureAwait(false);

                var baseProcessorTime = TimeSpan.MaxValue;
                var deepProcessorTime = TimeSpan.MaxValue;
                var baseElapsed = TimeSpan.MaxValue;
                var deepElapsed = TimeSpan.MaxValue;
                var processorTimeRatio = double.MaxValue;
                var elapsedRatio = double.MaxValue;

                for (var round = 1; round <= MaximumRounds; round++)
                {
                    var baseCost = await MeasureAsync(baseInput, DeepRepetitions * GrowthFactor).ConfigureAwait(false);
                    var deepCost = await MeasureAsync(deepInput, DeepRepetitions).ConfigureAwait(false);

                    baseProcessorTime = Min(baseProcessorTime, baseCost.ProcessorTime);
                    deepProcessorTime = Min(deepProcessorTime, deepCost.ProcessorTime);
                    baseElapsed = Min(baseElapsed, baseCost.Elapsed);
                    deepElapsed = Min(deepElapsed, deepCost.Elapsed);

                    // A sample of the base input registers GrowthFactor times as often as a sample of the deep input, so the
                    // ratio of the cost of one registration is the ratio of the samples times GrowthFactor
                    processorTimeRatio = (double)deepProcessorTime.Ticks * GrowthFactor / Math.Max(1, baseProcessorTime.Ticks);
                    elapsedRatio = (double)deepElapsed.Ticks * GrowthFactor / Math.Max(1, baseElapsed.Ticks);

                    if (round >= MinimumRounds
                        && Math.Min(processorTimeRatio, elapsedRatio) <= MaximumCostRatio)
                    {
                        break;
                    }
                }

                var times = $"processor time {baseProcessorTime.TotalMilliseconds:F1} ms and {deepProcessorTime.TotalMilliseconds:F1} ms (ratio per registration {processorTimeRatio:F1}), wall-clock time {baseElapsed.TotalMilliseconds:F1} ms and {deepElapsed.TotalMilliseconds:F1} ms (ratio per registration {elapsedRatio:F1})";

                TestContext.WriteLine($"{endingName}: {times}");

                Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"Registering the fix for a list in {BaseDepth} and {BaseDepth * GrowthFactor} nested blocks under {endingName} line endings must take time in proportion to the depth: {times}.");
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a local function whose attribute list shares its line with the function, inside the given number
    /// of nested blocks of a method, every line indented at its depth
    /// </summary>
    /// <param name="depth">The number of nested blocks inside the method body</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedList">Whether the attribute list stands on its own line, as the fix leaves it</param>
    /// <returns>The source</returns>
    private static string CreateSource(int depth, string endOfLine, bool fixedList)
    {
        var builder = new StringBuilder();

        builder.Append("using System;")
               .Append(endOfLine)
               .Append(endOfLine)
               .Append("internal class C")
               .Append(endOfLine)
               .Append('{')
               .Append(endOfLine)
               .Append("    internal void M()")
               .Append(endOfLine)
               .Append("    {")
               .Append(endOfLine);

        for (var level = 0; level < depth; level++)
        {
            builder.Append(' ', (level + 2) * 4).Append('{').Append(endOfLine);
        }

        var indentation = new string(' ', (depth + 2) * 4);

        if (fixedList)
        {
            builder.Append(indentation)
                   .Append("[Obsolete]")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("void L()")
                   .Append(endOfLine);
        }
        else
        {
            builder.Append(indentation).Append("[Obsolete] void L()").Append(endOfLine);
        }

        builder.Append(indentation)
               .Append('{')
               .Append(endOfLine)
               .Append(indentation)
               .Append('}')
               .Append(endOfLine);

        for (var level = depth - 1; level >= 0; level--)
        {
            builder.Append(' ', (level + 2) * 4).Append('}').Append(endOfLine);
        }

        builder.Append("    }")
               .Append(endOfLine)
               .Append('}')
               .Append(endOfLine);

        return builder.ToString();
    }

    /// <summary>
    /// Creates a document of the input and the diagnostic the fix is registered for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="depth">The number of nested blocks inside the method body</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on its attribute list</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync(AdhocWorkspace workspace, int depth, string endOfLine)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               VersionStamp.Create(),
                                                               $"Depth{depth}",
                                                               $"Depth{depth}",
                                                               LanguageNames.CSharp,
                                                               metadataReferences: HostMetadataReferences.Create()))
                                .AddDocument(documentId, "Test.cs", SourceText.From(CreateSource(depth, endOfLine, false)));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        var attributeList = root.DescendantNodes()
                                .OfType<AttributeListSyntax>()
                                .Single();
        var descriptor = new DiagnosticDescriptor(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, attributeList.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input and returns the registered actions
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The registered actions</returns>
    private static async Task<List<CodeAction>> RegisterAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        return actions;
    }

    /// <summary>
    /// Verifies that the fix is offered for the input and indents the local function at the nesting depth
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <param name="depth">The number of nested blocks inside the method body</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertFixIndentsAtDepthAsync((Document Document, Diagnostic Diagnostic) input, int depth, string endOfLine)
    {
        var actions = await RegisterAsync(input).ConfigureAwait(false);

        Assert.HasCount(1, actions, $"The fix must be offered for a list in {depth} nested blocks.");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to resolve the changed document.");
        var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

        Assert.AreEqual(CreateSource(depth, endOfLine, true), text.ToString());
    }

    /// <summary>
    /// Registers the fix for the input the given number of times and measures the processor time and the wall-clock time
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <param name="repetitions">The number of registrations</param>
    /// <returns>The processor time and the wall-clock time of all registrations</returns>
    private static async Task<(TimeSpan ProcessorTime, TimeSpan Elapsed)> MeasureAsync((Document Document, Diagnostic Diagnostic) input, int repetitions)
    {
        var processorTimeBefore = Environment.CpuUsage.TotalTime;
        var stopwatch = Stopwatch.StartNew();

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            var actions = await RegisterAsync(input).ConfigureAwait(false);

            Assert.HasCount(1, actions);
        }

        stopwatch.Stop();

        return (Environment.CpuUsage.TotalTime - processorTimeBefore, stopwatch.Elapsed);
    }

    /// <summary>
    /// Returns the shorter of two durations
    /// </summary>
    /// <param name="first">First duration</param>
    /// <param name="second">Second duration</param>
    /// <returns>The shorter duration</returns>
    private static TimeSpan Min(TimeSpan first, TimeSpan second)
    {
        return first < second ? first : second;
    }

    #endregion // Methods
}