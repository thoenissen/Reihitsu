using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;
using LargeStackThread = Reihitsu.Formatter.Test.Helpers.LargeStackThread;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the cost of applying <see cref="RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider"/> to a
/// documentation comment with many reported elements, next to each other and nested in each other, by the measuring policy of
/// <see cref="LinearCostVerifier"/>. Each document is parsed and compiled before it is measured, so parsing it does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the large input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of elements next to each other in the base input of one fix
    /// </summary>
    private const int FixBaseLength = 500;

    /// <summary>
    /// The nesting depth of the base input. The parser recurses once per level, and the large input needs more stack than a
    /// test thread has on every platform, so <see cref="LargeStackThread"/> parses the inputs. No step behind that parses a
    /// document again
    /// </summary>
    private const int FixBaseDepth = 500;

    /// <summary>
    /// The number of applications of one fix to the large input in one sample, so that a sample takes milliseconds
    /// </summary>
    private const int FixRepetitions = 20;

    /// <summary>
    /// The number and the nesting depth of the elements in the base input of Fix All, which applies to every element and so is
    /// measured on a smaller input than one fix
    /// </summary>
    private const int FixAllBaseCount = 100;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix of the first of many elements corrects that element alone and costs time in proportion to the
    /// number of elements
    /// </summary>
    /// <param name="isNested">Whether the elements are nested in each other instead of standing next to each other</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false, DisplayName = "Next to each other")]
    [DataRow(true, DisplayName = "Nested")]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfElements(bool isNested)
    {
        await VerifyLinearCostAsync("One fix",
                                    isNested ? FixBaseDepth : FixBaseLength,
                                    FixRepetitions,
                                    isNested,
                                    static _ => 1,
                                    ApplyFixAsync).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects every one of many elements and costs time in proportion to their number
    /// </summary>
    /// <param name="isNested">Whether the elements are nested in each other instead of standing next to each other</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false, DisplayName = "Next to each other")]
    [DataRow(true, DisplayName = "Nested")]
    public async Task ApplyingFixAllGrowsLinearlyWithTheNumberOfElements(bool isNested)
    {
        await VerifyLinearCostAsync("Fix All", FixAllBaseCount, 1, isNested, static count => count, ApplyFixAllAsync).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a field whose documentation comment holds many elements, the first of them in lower case and the
    /// others in another casing
    /// </summary>
    /// <param name="count">The number of elements</param>
    /// <param name="fixedCount">The number of elements in lower case</param>
    /// <param name="isNested">Whether the elements are nested in each other instead of standing next to each other</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateSource(int count, int fixedCount, bool isNested, string endOfLine)
    {
        var reportedCount = count - fixedCount;
        var comment = isNested
                          ? $"/// {AnalysisCostVerifier.Repeat("<para>", fixedCount)}{AnalysisCostVerifier.Repeat("<Para>", reportedCount)}x{AnalysisCostVerifier.Repeat("</Para>", reportedCount)}{AnalysisCostVerifier.Repeat("</para>", fixedCount)}\n"
                          : $"{AnalysisCostVerifier.Repeat("/// <para>x</para>\n", fixedCount)}{AnalysisCostVerifier.Repeat("/// <Para>x</Para>\n", reportedCount)}";

        return $"class C\n{{\n{comment}int A;\n}}\n".Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic of every element of its documentation
    /// comment and the equivalence key of the fix's action
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">Source</param>
    /// <param name="count">The number of elements in the source</param>
    /// <returns>The input</returns>
    private static async Task<(Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey)> CreateInputAsync(AdhocWorkspace workspace,
                                                                                                                                   string source,
                                                                                                                                   int count)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               VersionStamp.Create(),
                                                               "Test",
                                                               "Test",
                                                               LanguageNames.CSharp,
                                                               metadataReferences: HostMetadataReferences.Create()))
                                .AddDocument(documentId, "Test.cs", SourceText.From(source));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");

        // The document parses on the thread that asks for its root first and keeps the tree
        var root = LargeStackThread.Run(() => document.GetSyntaxRootAsync(CancellationToken.None).GetAwaiter().GetResult())
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        await document.GetSemanticModelAsync(CancellationToken.None).ConfigureAwait(false);

        var descriptor = new DiagnosticDescriptor(RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var diagnostics = root.DescendantNodes(descendIntoTrivia: true)
                              .OfType<XmlElementSyntax>()
                              .Select(element => Diagnostic.Create(descriptor, element.StartTag.Name.GetLocation()))
                              .ToImmutableArray();

        Assert.HasCount(count, diagnostics, "Every element of the input must be reported.");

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
        var codeFixProvider = new RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document,
                                         diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the reported element.");

        return actions;
    }

    /// <summary>
    /// Registers the fix for the first reported element of the input, applies its only action, and returns the text of the changed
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
    /// Applies the fix's Fix All provider to every reported element of the input in the scope of the document, and returns the
    /// text of the changed document
    /// </summary>
    /// <param name="input">The input</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyFixAllAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey) input)
    {
        var codeFixProvider = new RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider();
        var fixAllProvider = codeFixProvider.GetFixAllProvider();

        Assert.IsNotNull(fixAllProvider, "The fix must provide Fix All.");

        var context = new FixAllContext(input.Document,
                                        codeFixProvider,
                                        FixAllScope.Document,
                                        input.EquivalenceKey,
                                        [RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.DiagnosticId],
                                        new FixedDiagnosticProvider(input.Document, input.Diagnostics),
                                        CancellationToken.None);
        var action = await fixAllProvider.GetFixAsync(context).ConfigureAwait(false);

        Assert.IsNotNull(action, "Fix All must produce an action.");

        return await GetChangedTextAsync(input, action).ConfigureAwait(false);
    }

    /// <summary>
    /// Applies an action and returns the text of the changed document, without the cleanup a host runs behind the action: the
    /// cleanup parses the changed document on a thread pool thread, whose stack no test can choose
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="action">The action</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> GetChangedTextAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey) input,
                                                          CodeAction action)
    {
        var changedSolution = await GetChangedSolutionAsync(action,
                                                            new Progress<CodeAnalysisProgress>(),
                                                            CancellationToken.None).ConfigureAwait(false);
        var changedDocument = changedSolution.GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to resolve the changed document.");
        var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

        return text.ToString();
    }

    /// <summary>
    /// Gets the solution an action changes as the action itself computes it
    /// </summary>
    /// <param name="action">The action</param>
    /// <param name="progress">Progress of the action</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The changed solution</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "GetChangedSolutionAsync")]
    private static extern Task<Solution> GetChangedSolutionAsync(CodeAction action,
                                                                 IProgress<CodeAnalysisProgress> progress,
                                                                 CancellationToken cancellationToken);

    /// <summary>
    /// Verifies the result of the application on the base input and on the large one, under LF and CRLF line endings, and that
    /// the time it takes grows in proportion to the number of elements
    /// </summary>
    /// <param name="applicationName">Name of the application, for the messages</param>
    /// <param name="baseCount">The number of elements of the base input</param>
    /// <param name="largeRepetitions">The number of applications to the large input in one sample</param>
    /// <param name="isNested">Whether the elements are nested in each other instead of standing next to each other</param>
    /// <param name="getFixedCount">Gets the number of elements the application corrects of the given number</param>
    /// <param name="apply">The application, which returns the text of the changed document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyLinearCostAsync(string applicationName,
                                             int baseCount,
                                             int largeRepetitions,
                                             bool isNested,
                                             Func<int, int> getFixedCount,
                                             Func<(Document Document, ImmutableArray<Diagnostic> Diagnostics, string EquivalenceKey), Task<string>> apply)
    {
        var largeCount = baseCount * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, CreateSource(baseCount, 0, isNested, endOfLine), baseCount).ConfigureAwait(false);
                var largeInput = await CreateInputAsync(workspace,
                                                        CreateSource(largeCount, 0, isNested, endOfLine),
                                                        largeCount).ConfigureAwait(false);

                Assert.AreEqual(CreateSource(baseCount, getFixedCount(baseCount), isNested, endOfLine),
                                await apply(baseInput).ConfigureAwait(false),
                                $"{applicationName} must correct the input of {baseCount} elements under {endingName} line endings.");
                Assert.AreEqual(CreateSource(largeCount, getFixedCount(largeCount), isNested, endOfLine),
                                await apply(largeInput).ConfigureAwait(false),
                                $"{applicationName} must correct the input of {largeCount} elements under {endingName} line endings.");

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  $"{applicationName}, {endingName}",
                                                                  $"{applicationName} on {baseCount} and {largeCount} elements under {endingName} line endings must take time in proportion to the number of elements",
                                                                  "application",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, largeRepetitions, true),
                                                                  () => apply(baseInput),
                                                                  () => apply(largeInput))
                                        .ConfigureAwait(false);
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