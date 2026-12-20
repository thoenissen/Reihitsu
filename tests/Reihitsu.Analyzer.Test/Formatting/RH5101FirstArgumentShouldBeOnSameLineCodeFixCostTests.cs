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

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the cost of applying <see cref="RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider"/> to a long
/// argument list. The fix passes every argument to the formatter as a part that keeps its code, so its cost must grow in
/// proportion to the number of arguments, not with its square. The test applies the fix to a list of a base length and to one
/// eight times as long and compares the time it takes; the comparison is a ratio, never an absolute budget, and each time is
/// the cheapest of several alternating samples, measured both as processor time and as wall-clock time, so a loaded machine
/// slows both lengths alike. Each document is parsed and compiled before it is measured, so parsing does not count. A cost in
/// proportion to the length gives a ratio of about eight, a cost with its square about sixty-four, and the bound lies
/// between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The factor between the length of the long list and the length of the base list
    /// </summary>
    private const int GrowthFactor = 8;

    /// <summary>
    /// The largest accepted ratio between the cost of the long list and the cost of the base list
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The number of rounds that always run; a round takes one sample of each length
    /// </summary>
    private const int MinimumRounds = 3;

    /// <summary>
    /// The largest number of rounds; after <see cref="MinimumRounds"/>, the rounds stop once the time is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of arguments of the base list
    /// </summary>
    private const int BaseLength = 400;

    /// <summary>
    /// The number of applications of the fix to the long list in one sample; a sample of the base list applies the fix
    /// <see cref="GrowthFactor"/> times as often, so both samples cover about the same number of arguments
    /// </summary>
    private const int LongRepetitions = 1;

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
    /// Verifies that the fix of an argument list whose first argument starts the line below the opening parenthesis moves
    /// the arguments behind the parenthesis, keeps the code of each argument, and costs time in proportion to the number of
    /// arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfArguments()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = endOfLine == "\n" ? "LF" : "CRLF";

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseLength, endOfLine).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, BaseLength * GrowthFactor, endOfLine).ConfigureAwait(false);

                Assert.AreEqual(CreateSource(BaseLength, endOfLine, true), await ApplyAsync(baseInput).ConfigureAwait(false));
                Assert.AreEqual(CreateSource(BaseLength * GrowthFactor, endOfLine, true), await ApplyAsync(longInput).ConfigureAwait(false));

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

                    // A sample of the base list applies the fix GrowthFactor times as often as a sample of the long list, so
                    // the ratio of the cost of one application is the ratio of the samples times GrowthFactor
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

                Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"Applying the fix to lists of {BaseLength} and {BaseLength * GrowthFactor} arguments under {endingName} line endings must take time in proportion to the number of arguments: {times}.");
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a call whose arguments, each an addition written without spaces, start on the line below the
    /// opening parenthesis, or, as the fix leaves them, behind it
    /// </summary>
    /// <param name="length">The number of arguments</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedList">Whether the arguments start behind the opening parenthesis, as the fix leaves them</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedList)
    {
        var arguments = string.Join(", ", Enumerable.Repeat("1+2", length));
        var builder = new StringBuilder();

        builder.Append("class C")
               .Append(endOfLine)
               .Append('{')
               .Append(endOfLine)
               .Append("    void N()")
               .Append(endOfLine)
               .Append("    {")
               .Append(endOfLine);

        if (fixedList)
        {
            builder.Append("        M(")
                   .Append(arguments)
                   .Append(");")
                   .Append(endOfLine);
        }
        else
        {
            builder.Append("        M(")
                   .Append(endOfLine)
                   .Append("            ")
                   .Append(arguments)
                   .Append(");")
                   .Append(endOfLine);
        }

        builder.Append("    }")
               .Append(endOfLine)
               .Append(endOfLine)
               .Append("    void M(params int[] values)")
               .Append(endOfLine)
               .Append("    {")
               .Append(endOfLine)
               .Append("    }")
               .Append(endOfLine)
               .Append('}')
               .Append(endOfLine);

        return builder.ToString();
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of arguments</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on its first argument</returns>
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

        await document.GetSemanticModelAsync(CancellationToken.None).ConfigureAwait(false);

        var firstArgument = root.DescendantNodes()
                                .OfType<ArgumentListSyntax>()
                                .Single()
                                .Arguments
                                .First();
        var descriptor = new DiagnosticDescriptor(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, firstArgument.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the argument list.");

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