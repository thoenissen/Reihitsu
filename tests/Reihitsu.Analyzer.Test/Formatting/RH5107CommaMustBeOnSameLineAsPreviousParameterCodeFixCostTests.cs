using System;
using System.Collections.Generic;
using System.Collections.Immutable;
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
/// Regression tests for the cost of applying <see cref="RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider"/> to a
/// long parameter list in which every comma starts a line, so every comma is reported. The fix lays out the whole list, so the
/// cost of one fix, and of one Fix All application that corrects every reported comma of the list, must grow in proportion to
/// the number of parameters, not with its square. Each test applies the fix to a list of a base length and to one eight times
/// as long and compares the time it takes; the comparison is a ratio, never an absolute budget, and each time is the cheapest
/// of several alternating samples, measured both as processor time and as wall-clock time, so a loaded machine slows both
/// lengths alike. Each document is parsed and compiled before it is measured, so parsing does not count. A cost in proportion
/// to the length gives a ratio of about eight, a cost with its square about sixty-four, and the bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests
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
    /// The number of parameters of the base list of one fix
    /// </summary>
    private const int FixBaseLength = 400;

    /// <summary>
    /// The number of parameters of the base list of Fix All, which applies to every comma of the list and so is measured on a
    /// shorter list than one fix
    /// </summary>
    private const int FixAllBaseLength = 200;

    /// <summary>
    /// The number of applications to the long list in one sample; a sample of the base list applies the fix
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
    /// Verifies that one fix, applied to the first reported comma of a list in which every comma starts a line, ends every
    /// comma on the line of the parameter in front of it, keeps the code of each parameter, and costs time in proportion to the
    /// number of parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters()
    {
        await VerifyLinearCostAsync("One fix", FixBaseLength, ApplyFixAsync).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that one Fix All application to a list in which every comma starts a line, and every comma is reported, ends
    /// every comma on the line of the parameter in front of it, keeps the code of each parameter, and costs time in proportion
    /// to the number of parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingFixAllGrowsLinearlyWithTheNumberOfParameters()
    {
        await VerifyLinearCostAsync("Fix All", FixAllBaseLength, ApplyFixAllAsync).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a method whose parameters, each with a default value written without spaces, each start a line,
    /// with the comma in front of every parameter but the first at the start of its line, or, as the fix leaves them, with every
    /// comma at the end of the line of the parameter in front of it
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedList">Whether every comma ends the line of the parameter in front of it, as the fix leaves them</param>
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

        builder.Append(fixedList
                           ? string.Join($",{endOfLine}{alignment}", parameters)
                           : string.Join($"{endOfLine}{alignment}, ", parameters));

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
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic of every comma of its parameter list
    /// and the equivalence key of the fix's action
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The input</returns>
    private static async Task<(Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey)> CreateInputAsync(AdhocWorkspace workspace, int length, string endOfLine)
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

        var descriptor = new DiagnosticDescriptor(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var diagnostics = root.DescendantNodes()
                              .OfType<ParameterListSyntax>()
                              .Single()
                              .Parameters
                              .GetSeparators()
                              .Select(separator => Diagnostic.Create(descriptor, separator.GetLocation()))
                              .ToImmutableArray();

        Assert.HasCount(length - 1, diagnostics, "Every comma of the input must be reported.");

        var actions = await RegisterAsync(document, diagnostics[0]).ConfigureAwait(false);

        return (document, diagnostics, actions[0].EquivalenceKey);
    }

    /// <summary>
    /// Registers the fix for one diagnostic and asserts that it registers exactly one action
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <returns>The registered actions</returns>
    private static async Task<List<CodeAction>> RegisterAsync(Document document, Diagnostic diagnostic)
    {
        var codeFixProvider = new RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document,
                                         diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the reported comma.");

        return actions;
    }

    /// <summary>
    /// Registers the fix for the first reported comma of the input, applies its only action, and returns the text of the changed
    /// document
    /// </summary>
    /// <param name="input">The input</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyFixAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey) input)
    {
        var actions = await RegisterAsync(input.Document, input.Diagnostics[0]).ConfigureAwait(false);

        return await GetChangedTextAsync(input, actions[0]).ConfigureAwait(false);
    }

    /// <summary>
    /// Applies the fix's Fix All provider to every reported comma of the input in the scope of the document, and returns the
    /// text of the changed document
    /// </summary>
    /// <param name="input">The input</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyFixAllAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey) input)
    {
        var codeFixProvider = new RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider();
        var fixAllProvider = codeFixProvider.GetFixAllProvider();

        Assert.IsNotNull(fixAllProvider, "The fix must provide Fix All.");

        var context = new FixAllContext(input.Document,
                                        codeFixProvider,
                                        FixAllScope.Document,
                                        input.EquivalenceKey,
                                        [RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId],
                                        new FixedDiagnosticProvider(input.Document, input.Diagnostics),
                                        CancellationToken.None);
        var action = await fixAllProvider.GetFixAsync(context).ConfigureAwait(false);

        Assert.IsNotNull(action, "Fix All must produce an action.");

        return await GetChangedTextAsync(input, action).ConfigureAwait(false);
    }

    /// <summary>
    /// Applies an action and returns the text of the changed document
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="action">The action</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> GetChangedTextAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey) input, CodeAction action)
    {
        var operations = await action.GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to resolve the changed document.");
        var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

        return text.ToString();
    }

    /// <summary>
    /// Applies the application to the input the given number of times and measures the processor time and the wall-clock time
    /// </summary>
    /// <param name="apply">The application</param>
    /// <param name="input">The input</param>
    /// <param name="repetitions">The number of applications</param>
    /// <returns>The processor time and the wall-clock time of all applications</returns>
    private static async Task<(TimeSpan ProcessorTime, TimeSpan Elapsed)> MeasureAsync(Func<(Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey), Task<string>> apply, (Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey) input, int repetitions)
    {
        var processorTimeBefore = Environment.CpuUsage.TotalTime;
        var stopwatch = Stopwatch.StartNew();

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            await apply(input).ConfigureAwait(false);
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

    /// <summary>
    /// Verifies the result of the application on a list of the base length and of the long length, under LF and CRLF line
    /// endings, and that the time it takes grows in proportion to the number of parameters
    /// </summary>
    /// <param name="applicationName">Name of the application, for the messages</param>
    /// <param name="baseLength">The number of parameters of the base list</param>
    /// <param name="apply">The application, which returns the text of the changed document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyLinearCostAsync(string applicationName, int baseLength, Func<(Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey), Task<string>> apply)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = endOfLine == "\n" ? "LF" : "CRLF";

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, baseLength, endOfLine).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, baseLength * GrowthFactor, endOfLine).ConfigureAwait(false);

                Assert.AreEqual(CreateSource(baseLength, endOfLine, true), await apply(baseInput).ConfigureAwait(false), $"{applicationName} must lay out the list of {baseLength} parameters under {endingName} line endings.");
                Assert.AreEqual(CreateSource(baseLength * GrowthFactor, endOfLine, true), await apply(longInput).ConfigureAwait(false), $"{applicationName} must lay out the list of {baseLength * GrowthFactor} parameters under {endingName} line endings.");

                await MeasureAsync(apply, baseInput, LongRepetitions * GrowthFactor).ConfigureAwait(false);

                var baseProcessorTime = TimeSpan.MaxValue;
                var longProcessorTime = TimeSpan.MaxValue;
                var baseElapsed = TimeSpan.MaxValue;
                var longElapsed = TimeSpan.MaxValue;
                var processorTimeRatio = double.MaxValue;
                var elapsedRatio = double.MaxValue;

                for (var round = 1; round <= MaximumRounds; round++)
                {
                    var baseCost = await MeasureAsync(apply, baseInput, LongRepetitions * GrowthFactor).ConfigureAwait(false);
                    var longCost = await MeasureAsync(apply, longInput, LongRepetitions).ConfigureAwait(false);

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

                TestContext.WriteLine($"{applicationName}, {endingName}: {times}");

                Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"{applicationName} on lists of {baseLength} and {baseLength * GrowthFactor} parameters under {endingName} line endings must take time in proportion to the number of parameters: {times}.");
            }
        }
    }

    #endregion // Methods

    #region Types

#pragma warning disable RH2101 // The provider is a focused test adapter owned by this fixture

    /// <summary>
    /// Provides the diagnostics of the input's document to a Fix All application, as the analyzer reports them, without running
    /// the analyzer, so its cost is not measured
    /// </summary>
    private sealed class FixedDiagnosticProvider : FixAllContext.DiagnosticProvider
    {
        #region Fields

        /// <summary>
        /// The document the diagnostics belong to
        /// </summary>
        private readonly Document _document;

        /// <summary>
        /// The diagnostics of the document
        /// </summary>
        private readonly ImmutableArray<Diagnostic> _diagnostics;

        #endregion // Fields

        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="document">The document the diagnostics belong to</param>
        /// <param name="diagnostics">The diagnostics of the document</param>
        public FixedDiagnosticProvider(Document document, ImmutableArray<Diagnostic> diagnostics)
        {
            _document = document;
            _diagnostics = diagnostics;
        }

        #endregion // Constructor

        #region DiagnosticProvider

        /// <inheritdoc/>
        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken)
        {
            return Task.FromResult(document.Id == _document.Id ? _diagnostics.AsEnumerable() : []);
        }

        /// <inheritdoc/>
        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken)
        {
            return Task.FromResult(Enumerable.Empty<Diagnostic>());
        }

        /// <inheritdoc/>
        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken)
        {
            return Task.FromResult(project.Id == _document.Project.Id ? _diagnostics.AsEnumerable() : []);
        }

        #endregion // DiagnosticProvider
    }
#pragma warning restore RH2101

    #endregion // Types
}