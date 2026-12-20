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

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Regression tests for the cost of a fix that gives a member lines of its own, on a member at the end of a long chain of
/// members, each starting on the last line of the one in front of it, using
/// <see cref="RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider"/> as the fix under test. The fix finds the line
/// where the member's chain starts by following the chain back member by member, so its cost must grow in proportion to the
/// length of the chain, not with its square. The chain starts on the header of a type written on one line, so the fix
/// follows it back to its first member and separates nothing. The test applies the fix for a chain of a base length and for
/// one eight times as long and compares the time it takes; the comparison is a ratio, never an absolute budget, and each
/// time is the cheapest of several alternating samples, measured both as processor time and as wall-clock time, so a loaded
/// machine slows both lengths alike. A cost in proportion to the length gives a ratio of about eight, a cost with its square
/// about sixty-four, and the bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class ChainedMemberFixCostTests
{
    #region Constants

    /// <summary>
    /// The factor between the length of the long chain and the length of the base chain
    /// </summary>
    private const int GrowthFactor = 8;

    /// <summary>
    /// The largest accepted ratio between the cost of the long chain and the cost of the base chain
    /// </summary>
    private const double MaximumCostRatio = 16;

    /// <summary>
    /// The number of rounds that always run; a round takes one sample of each length
    /// </summary>
    private const int MinimumRounds = 3;

    /// <summary>
    /// The largest number of rounds; after <see cref="MinimumRounds"/>, the rounds stop once the time is within the bound
    /// </summary>
    private const int MaximumRounds = 9;

    /// <summary>
    /// The number of members in front of the converted method in the base chain
    /// </summary>
    private const int BaseLength = 250;

    /// <summary>
    /// The number of applications of the fix to the long chain in one sample; a sample of the base chain applies it
    /// <see cref="GrowthFactor"/> times as often, so both samples cover about the same number of followed members
    /// </summary>
    private const int LongRepetitions = 4;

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
    /// Verifies that the fix for a method at the end of a long chain that starts on the header of a type written on one line
    /// leaves the members where they are, lays out the method from its column, and takes time in proportion to the length of
    /// the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheLengthOfTheChain()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = endOfLine == "\n" ? "LF" : "CRLF";

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseLength, endOfLine).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, BaseLength * GrowthFactor, endOfLine).ConfigureAwait(false);

                await AssertFixLeavesTheChainAsync(baseInput, BaseLength, endOfLine).ConfigureAwait(false);
                await AssertFixLeavesTheChainAsync(longInput, BaseLength * GrowthFactor, endOfLine).ConfigureAwait(false);
                await MeasureAsync(baseInput, LongRepetitions * GrowthFactor).ConfigureAwait(false);

                var baseProcessorTime = TimeSpan.MaxValue;
                var longProcessorTime = TimeSpan.MaxValue;
                var baseElapsed = TimeSpan.MaxValue;
                var longElapsed = TimeSpan.MaxValue;
                var processorTimeRatio = double.MaxValue;
                var elapsedRatio = double.MaxValue;

                for (var round = 1; round <= MaximumRounds; round++)
                {
                    var baseCost = await MeasureAsync(baseInput, LongRepetitions * GrowthFactor).ConfigureAwait(false);
                    var longCost = await MeasureAsync(longInput, LongRepetitions).ConfigureAwait(false);

                    baseProcessorTime = Min(baseProcessorTime, baseCost.ProcessorTime);
                    longProcessorTime = Min(longProcessorTime, longCost.ProcessorTime);
                    baseElapsed = Min(baseElapsed, baseCost.Elapsed);
                    longElapsed = Min(longElapsed, longCost.Elapsed);

                    // A sample of the base chain applies the fix GrowthFactor times as often as a sample of the long chain, so the
                    // ratio of the cost of one application is the ratio of the samples times GrowthFactor
                    processorTimeRatio = (double)longProcessorTime.Ticks * GrowthFactor / Math.Max(1, baseProcessorTime.Ticks);
                    elapsedRatio = (double)longElapsed.Ticks * GrowthFactor / Math.Max(1, baseElapsed.Ticks);

                    if (round >= MinimumRounds
                        && Math.Min(processorTimeRatio, elapsedRatio) <= MaximumCostRatio)
                    {
                        break;
                    }
                }

                var times = $"processor time {baseProcessorTime.TotalMilliseconds:F1} ms and {longProcessorTime.TotalMilliseconds:F1} ms (ratio per application {processorTimeRatio:F1}), wall-clock time {baseElapsed.TotalMilliseconds:F1} ms and {longElapsed.TotalMilliseconds:F1} ms (ratio per application {elapsedRatio:F1})";

                TestContext.WriteLine($"{endingName}: {times}");

                Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"Applying the fix at the end of a chain of {BaseLength} and {BaseLength * GrowthFactor} members under {endingName} line endings must take time in proportion to the length: {times}.");
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a type written on one line whose body holds the given number of expression-bodied properties,
    /// each starting on the last line of the one in front of it, followed on the last line by an expression-bodied method
    /// </summary>
    /// <param name="length">The number of properties in front of the method</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedMethod">Whether the method has the block body the fix gives it</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedMethod)
    {
        var builder = new StringBuilder();

        builder.Append("class C { int M0");

        for (var index = 1; index < length; index++)
        {
            builder.Append(endOfLine)
                   .Append("    => ")
                   .Append(index - 1)
                   .Append("; int M")
                   .Append(index);
        }

        var lastLine = $"    => {length - 1}; ";

        builder.Append(endOfLine).Append(lastLine);

        if (fixedMethod)
        {
            var indentation = new string(' ', lastLine.Length);

            builder.Append("int Q()")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append('{')
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("    return 0;")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("} }");
        }
        else
        {
            builder.Append("int Q() => 0; }");
        }

        return builder.ToString();
    }

    /// <summary>
    /// Creates a document of the input and the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of properties in front of the method</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on the method's expression body</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync(AdhocWorkspace workspace, int length, string endOfLine)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               VersionStamp.Create(),
                                                               $"Length{length}",
                                                               $"Length{length}",
                                                               LanguageNames.CSharp,
                                                               metadataReferences: HostMetadataReferences.Create()))
                                .AddDocument(documentId, "Test.cs", SourceText.From(CreateSource(length, endOfLine, false)));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        var expressionBody = root.DescendantNodes()
                                 .OfType<MethodDeclarationSyntax>()
                                 .Single()
                                 .ExpressionBody;
        var descriptor = new DiagnosticDescriptor(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, expressionBody.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the method at the end of the chain.");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to resolve the changed document.");
        var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

        return text.ToString();
    }

    /// <summary>
    /// Verifies that the fix leaves the members of the chain where they are and lays out the method from its column
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <param name="length">The number of properties in front of the method</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertFixLeavesTheChainAsync((Document Document, Diagnostic Diagnostic) input, int length, string endOfLine)
    {
        Assert.AreEqual(CreateSource(length, endOfLine, true), await ApplyAsync(input).ConfigureAwait(false));
    }

    /// <summary>
    /// Applies the fix to the input the given number of times and measures the processor time and the wall-clock time
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <param name="repetitions">The number of applications</param>
    /// <returns>The processor time and the wall-clock time of all applications</returns>
    private static async Task<(TimeSpan ProcessorTime, TimeSpan Elapsed)> MeasureAsync((Document Document, Diagnostic Diagnostic) input, int repetitions)
    {
        var processorTimeBefore = Environment.CpuUsage.TotalTime;
        var stopwatch = Stopwatch.StartNew();

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            await ApplyAsync(input).ConfigureAwait(false);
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