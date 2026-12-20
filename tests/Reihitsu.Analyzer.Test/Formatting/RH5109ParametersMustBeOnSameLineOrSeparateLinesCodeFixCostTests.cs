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
/// Regression tests for the cost of applying <see cref="RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider"/> to a
/// long parameter list. The fix lays out the list through the formatter, so its cost must grow in proportion to the number of
/// parameters, not with its square. The test applies the fix to a list of a base length and to one
/// eight times as long and compares the time it takes; the comparison is a ratio, never an absolute budget, and each time is
/// the cheapest of several alternating samples, measured both as processor time and as wall-clock time, so a loaded machine
/// slows both lengths alike. Each document is parsed and compiled before it is measured, so parsing does not count. A cost in
/// proportion to the length gives a ratio of about eight, a cost with its square about sixty-four, and the bound lies
/// between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests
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
    /// The number of parameters of the base list
    /// </summary>
    private const int BaseLength = 400;

    /// <summary>
    /// The number of applications of the fix to the long list in one sample; a sample of the base list applies the fix
    /// <see cref="GrowthFactor"/> times as often, so both samples cover about the same number of parameters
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
    /// Verifies that the fix of a parameter list whose last parameter starts the line below the others puts every parameter
    /// on its own line, keeps the code of each parameter, and costs time in proportion to the number of parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters()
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

                Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"Applying the fix to lists of {BaseLength} and {BaseLength * GrowthFactor} parameters under {endingName} line endings must take time in proportion to the number of parameters: {times}.");
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a method whose parameters, each with a default value written without spaces, share the line of the
    /// opening parenthesis apart from the last one, which starts the next line, or, as the fix leaves them, each start a line of
    /// their own
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedList">Whether every parameter starts a line of its own, as the fix leaves them</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedList)
    {
        var parameters = Enumerable.Range(0, length)
                                   .Select(index => $"int p{index} = 1+2")
                                   .ToList();
        var alignment = new string(' ', "    void M(".Length);
        var builder = new StringBuilder();

        builder.Append("class C")
               .Append(endOfLine)
               .Append('{')
               .Append(endOfLine)
               .Append("    void M(");

        if (fixedList)
        {
            builder.Append(string.Join($",{endOfLine}{alignment}", parameters));
        }
        else
        {
            builder.Append(string.Join(", ", parameters.Take(length - 1)))
                   .Append(',')
                   .Append(endOfLine)
                   .Append(alignment)
                   .Append(parameters[length - 1]);
        }

        builder.Append(')')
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
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on the opening parenthesis of its parameter list</returns>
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

        var openParenToken = root.DescendantNodes()
                                 .OfType<ParameterListSyntax>()
                                 .Single()
                                 .OpenParenToken;
        var descriptor = new DiagnosticDescriptor(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, openParenToken.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the parameter list.");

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