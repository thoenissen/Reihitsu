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
/// Regression tests for the cost of applying <see cref="RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider"/>,
/// <see cref="RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider"/>, and
/// <see cref="RH5108ParameterListMustFollowDeclarationCodeFixProvider"/> to a long parameter list. Each fix lays out the whole
/// list, so its cost must grow in proportion to the number of parameters, not with its square. Each test applies the fix to a
/// list of a base length and to one eight times as long and compares the time it takes; the comparison is a ratio, never an
/// absolute budget, and each time is the cheapest of several alternating samples, measured both as processor time and as
/// wall-clock time, so a loaded machine slows both lengths alike. Each document is parsed and compiled before it is measured,
/// so parsing does not count. A cost in proportion to the length gives a ratio of about eight, a cost with its square about
/// sixty-four, and the bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class ParameterListLayoutCodeFixCostTests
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
    /// Verifies that the RH5108 fix of a parameter list whose parameters each start a line below the opening parenthesis puts
    /// the first parameter behind the parenthesis, aligns the others under it, and costs time in proportion to the number of
    /// parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5108FixGrowsLinearlyWithTheNumberOfParameters()
    {
        await VerifyLinearCostAsync(new RH5108ParameterListMustFollowDeclarationCodeFixProvider(),
                                    RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId,
                                    CreateFirstParameterBelowSource,
                                    parameterList => parameterList.Parameters[0].GetFirstToken());
    }

    /// <summary>
    /// Verifies that the RH5105 fix of a parameter list whose opening parenthesis starts the line below the method name moves
    /// the parenthesis behind the name, aligns the parameters under the first one, and costs time in proportion to the number
    /// of parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5105FixGrowsLinearlyWithTheNumberOfParameters()
    {
        await VerifyLinearCostAsync(new RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider(),
                                    RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId,
                                    CreateOpeningParenthesisBelowSource,
                                    parameterList => parameterList.OpenParenToken);
    }

    /// <summary>
    /// Verifies that the RH5106 fix of a parameter list whose closing parenthesis starts the line below the last parameter
    /// joins the parenthesis to it, aligns the parameters under the first one, and costs time in proportion to the number of
    /// parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5106FixGrowsLinearlyWithTheNumberOfParameters()
    {
        await VerifyLinearCostAsync(new RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider(),
                                    RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId,
                                    CreateClosingParenthesisBelowSource,
                                    parameterList => parameterList.CloseParenToken);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the parameters of the list, each with a default value written without spaces
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <returns>The parameters</returns>
    private static List<string> CreateParameters(int length)
    {
        return Enumerable.Range(0, length)
                         .Select(index => $"int p{index} = 1+2")
                         .ToList();
    }

    /// <summary>
    /// Wraps the parameter list in a class with one method
    /// </summary>
    /// <param name="methodHead">The method head up to and including the end of its parameter list</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateClass(string methodHead, string endOfLine)
    {
        return new StringBuilder().Append("class C")
                                  .Append(endOfLine)
                                  .Append('{')
                                  .Append(endOfLine)
                                  .Append(methodHead)
                                  .Append(endOfLine)
                                  .Append("    {")
                                  .Append(endOfLine)
                                  .Append("    }")
                                  .Append(endOfLine)
                                  .Append('}')
                                  .Append(endOfLine)
                                  .ToString();
    }

    /// <summary>
    /// Creates the source of a method whose parameters each start a line below the opening parenthesis
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateFirstParameterBelowSource(int length, string endOfLine)
    {
        var indentation = new string(' ', 8);

        return CreateClass($"    void M({endOfLine}{indentation}{string.Join($",{endOfLine}{indentation}", CreateParameters(length))})", endOfLine);
    }

    /// <summary>
    /// Creates the source of a method whose opening parenthesis starts the line below its name and whose further parameters
    /// each start a line of their own
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateOpeningParenthesisBelowSource(int length, string endOfLine)
    {
        var indentation = new string(' ', 8);

        return CreateClass($"    void M{endOfLine}{indentation}({string.Join($",{endOfLine}{indentation}", CreateParameters(length))})", endOfLine);
    }

    /// <summary>
    /// Creates the source of a method whose further parameters each start a line of their own and whose closing parenthesis
    /// starts the line below the last parameter
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateClosingParenthesisBelowSource(int length, string endOfLine)
    {
        var indentation = new string(' ', 8);

        return CreateClass($"    void M({string.Join($",{endOfLine}{indentation}", CreateParameters(length))}{endOfLine}{indentation})", endOfLine);
    }

    /// <summary>
    /// Creates the source the fix leaves: the first parameter behind the opening parenthesis, and every further parameter at
    /// the start of its own line, aligned one column right of the parenthesis
    /// </summary>
    /// <param name="length">The number of parameters</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateFixedSource(int length, string endOfLine)
    {
        var alignment = new string(' ', "    void M(".Length);

        return CreateClass($"    void M({string.Join($",{endOfLine}{alignment}", CreateParameters(length))})", endOfLine);
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">The source of the input</param>
    /// <param name="diagnosticId">The diagnostic the fix is applied for</param>
    /// <param name="selectReportedToken">Selects the token the diagnostic is located on</param>
    /// <returns>The document and the diagnostic</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync(AdhocWorkspace workspace, string source, string diagnosticId, Func<ParameterListSyntax, SyntaxToken> selectReportedToken)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               VersionStamp.Create(),
                                                               $"Length{source.Length}",
                                                               $"Length{source.Length}",
                                                               LanguageNames.CSharp,
                                                               metadataReferences: HostMetadataReferences.Create()))
                                .AddDocument(documentId, "Test.cs", SourceText.From(source));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        await document.GetSemanticModelAsync(CancellationToken.None).ConfigureAwait(false);

        var reportedToken = selectReportedToken(root.DescendantNodes()
                                                    .OfType<ParameterListSyntax>()
                                                    .Single());
        var descriptor = new DiagnosticDescriptor(diagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, reportedToken.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="codeFixProvider">The code fix provider</param>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync(CodeFixProvider codeFixProvider, (Document Document, Diagnostic Diagnostic) input)
    {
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
    /// <param name="codeFixProvider">The code fix provider</param>
    /// <param name="input">The document and the diagnostic</param>
    /// <param name="repetitions">The number of applications</param>
    /// <returns>The processor time and the wall-clock time of all applications</returns>
    private static async Task<(TimeSpan ProcessorTime, TimeSpan Elapsed)> MeasureAsync(CodeFixProvider codeFixProvider, (Document Document, Diagnostic Diagnostic) input, int repetitions)
    {
        var processorTimeBefore = Environment.CpuUsage.TotalTime;
        var stopwatch = Stopwatch.StartNew();

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            await ApplyAsync(codeFixProvider, input).ConfigureAwait(false);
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
    /// Verifies, under LF and CRLF line endings, that the fix returns the laid-out list for both lengths and that applying it
    /// to the long list costs no more than <see cref="MaximumCostRatio"/> times as much per application as to the base list
    /// </summary>
    /// <param name="codeFixProvider">The code fix provider</param>
    /// <param name="diagnosticId">The diagnostic the fix is applied for</param>
    /// <param name="createInputSource">Creates the source of the input for a length and a line ending</param>
    /// <param name="selectReportedToken">Selects the token the diagnostic is located on</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyLinearCostAsync(CodeFixProvider codeFixProvider, string diagnosticId, Func<int, string, string> createInputSource, Func<ParameterListSyntax, SyntaxToken> selectReportedToken)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = endOfLine == "\n" ? "LF" : "CRLF";

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, createInputSource(BaseLength, endOfLine), diagnosticId, selectReportedToken).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, createInputSource(BaseLength * GrowthFactor, endOfLine), diagnosticId, selectReportedToken).ConfigureAwait(false);

                Assert.AreEqual(CreateFixedSource(BaseLength, endOfLine), await ApplyAsync(codeFixProvider, baseInput).ConfigureAwait(false));
                Assert.AreEqual(CreateFixedSource(BaseLength * GrowthFactor, endOfLine), await ApplyAsync(codeFixProvider, longInput).ConfigureAwait(false));

                await MeasureAsync(codeFixProvider, baseInput, LongRepetitions * GrowthFactor).ConfigureAwait(false);

                var baseProcessorTime = TimeSpan.MaxValue;
                var longProcessorTime = TimeSpan.MaxValue;
                var baseElapsed = TimeSpan.MaxValue;
                var longElapsed = TimeSpan.MaxValue;
                var processorTimeRatio = double.MaxValue;
                var elapsedRatio = double.MaxValue;

                for (var round = 1; round <= MaximumRounds; round++)
                {
                    var baseCost = await MeasureAsync(codeFixProvider, baseInput, LongRepetitions * GrowthFactor).ConfigureAwait(false);
                    var longCost = await MeasureAsync(codeFixProvider, longInput, LongRepetitions).ConfigureAwait(false);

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

                TestContext.WriteLine($"{diagnosticId} {endingName}: {times}");

                Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"Applying the {diagnosticId} fix to lists of {BaseLength} and {BaseLength * GrowthFactor} parameters under {endingName} line endings must take time in proportion to the number of parameters: {times}.");
            }
        }
    }

    #endregion // Methods
}