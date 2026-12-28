using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Regression tests for the time a file with many directives in uncompiled code takes whose last disabled text holds the opening of a
/// string that can span lines. The opening stands behind every directive, so a search for it that runs once per directive or per line
/// reads the whole file each time and makes the time grow with the square of their number
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class KeptDirectiveLineCostTests
{
    #region Constants

    /// <summary>
    /// The number of directives, or of pairs of directives, in the base input of an analysis
    /// </summary>
    private const int BaseSize = 1000;

    /// <summary>
    /// The number of pairs of region directives in the base input of the formatter and of the code fix
    /// </summary>
    private const int BaseRegionCount = 200;

    /// <summary>
    /// The number of reported tabs in the base input of the RH5601 fix
    /// </summary>
    private const int BaseTabCount = 250;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The largest accepted growth of the cost and the number of measurements of the formatter and of the code fix
    /// </summary>
    private static readonly LinearCostLimits _limits = new(20, 7, 1, true);

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that leaving the tabs on many kept directive lines unreported takes time in proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-005")]
    public async Task TabsOnManyKeptDirectiveLinesAreSkippedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5601UseTabsCorrectlyAnalyzer>(TestContext,
                                                                                                    DocumentationMode.Parse,
                                                                                                    BaseSize,
                                                                                                    static size => CreateBranch("int _a;\n#pragma\twarning disable X\n",
                                                                                                                                size),
                                                                                                    static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that leaving the whitespace at the end of many kept directive lines unreported takes time in proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5602-005")]
    public async Task WhitespaceAtTheEndOfManyKeptDirectiveLinesIsSkippedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5602CodeMustNotContainTrailingWhitespaceAnalyzer>(TestContext,
                                                                                                                        DocumentationMode.Parse,
                                                                                                                        BaseSize,
                                                                                                                        static size => CreateBranch("int _a;\n#pragma warning disable X  \n",
                                                                                                                                                    size),
                                                                                                                        static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that leaving a lone <c>\r</c> at the end of many kept directive lines uncounted and unreported takes time in proportion
    /// to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-007")]
    public async Task LineBreaksOfManyKeptDirectiveLinesAreSkippedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5604CodeMustNotContainMixedLineEndingsAnalyzer>(TestContext,
                                                                                                                      DocumentationMode.Parse,
                                                                                                                      BaseSize,
                                                                                                                      static size => CreateBranch("int _a;\n#pragma warning disable X\r",
                                                                                                                                                  size),
                                                                                                                      static _ => 0)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that reporting many kept regions without a name on their end takes time in proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7301-006")]
    public async Task ManyKeptRegionsAreReportedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH7301RegionsShouldMatchAnalyzer>(TestContext,
                                                                                                      DocumentationMode.Parse,
                                                                                                      BaseSize,
                                                                                                      static size => CreateBranch("#region A\nint _a;\n#endregion\n",
                                                                                                                                  size),
                                                                                                      static size => size)
                                  .ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the formatter keeps many regions of uncompiled branches in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-044")]
    public async Task FormatterKeepsManyRegionsInLinearTime()
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var baseTree = Parse(BaseRegionCount, endOfLine);
            var largeTree = Parse(BaseRegionCount * LinearCostVerifier.GrowthFactor, endOfLine);

            await AssertGrowsLinearlyAsync("Formatting", endOfLine, () => FormatAsync(baseTree), () => FormatAsync(largeTree)).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Verifies that the RH7004 fix, which moves the statements behind the declaration, keeps the column of many region lines among them
    /// in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheColumnOfManyRegionLinesInLinearTime()
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseRegionCount, endOfLine).ConfigureAwait(false);
                var largeInput = await CreateInputAsync(workspace,
                                                        BaseRegionCount * LinearCostVerifier.GrowthFactor,
                                                        endOfLine).ConfigureAwait(false);

                Assert.AreEqual(CreateMethod(BaseRegionCount, endOfLine, true), await ApplyFixAsync(baseInput).ConfigureAwait(false));

                await AssertGrowsLinearlyAsync("Applying the fix to",
                                               endOfLine,
                                               () => ApplyFixAsync(baseInput),
                                               () => ApplyFixAsync(largeInput)).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Verifies that registering the RH5601 fix for many tabs, each behind an uncompiled branch with a directive that stays as written, takes
    /// time in proportion to their number, as a Fix All registers it for each of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-005")]
    public async Task FixForManyTabsBehindKeptDirectiveLinesIsRegisteredInLinearTime()
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateTabInputAsync(workspace, BaseTabCount, endOfLine).ConfigureAwait(false);
                var largeInput = await CreateTabInputAsync(workspace,
                                                           BaseTabCount * LinearCostVerifier.GrowthFactor,
                                                           endOfLine).ConfigureAwait(false);
                var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix for {BaseTabCount} and {BaseTabCount * LinearCostVerifier.GrowthFactor} tabs under {endingName} line endings must take time in proportion to their number",
                                                                  "run",
                                                                  _limits,
                                                                  () => RegisterTabFixesAsync(baseInput),
                                                                  () => RegisterTabFixesAsync(largeInput))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a class with one uncompiled branch, whose last line holds the opening of a string that can span lines
    /// </summary>
    /// <param name="lines">The lines to repeat in the branch</param>
    /// <param name="count">The number of repetitions</param>
    /// <returns>The source</returns>
    private static string CreateBranch(string lines, int count)
    {
        return $"class C\n{{\n#if NEVER\n{AnalysisCostVerifier.Repeat(lines, count)}string _s = @\"a\";\n#endif\n}}";
    }

    /// <summary>
    /// Parses a class with a region in an uncompiled branch in front of every field, which the formatter would rewrite without the opening
    /// behind them
    /// </summary>
    /// <param name="count">The number of regions</param>
    /// <param name="endOfLine">The line ending</param>
    /// <returns>The tree</returns>
    private static SyntaxTree Parse(int count, string endOfLine)
    {
        var members = AnalysisCostVerifier.Repeat("#if NEVER\n    #region  A\n    #endregion\n#endif\n    int _a;\n", count);

        return CSharpSyntaxTree.ParseText($"class C\n{{\n{members}#if NEVER\n    string _s = @\"a\";\n#endif\n}}".Replace("\n", endOfLine));
    }

    /// <summary>
    /// Formats the tree and verifies that its text stays the same
    /// </summary>
    /// <param name="tree">The tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task FormatAsync(SyntaxTree tree)
    {
        var root = await tree.GetRootAsync().ConfigureAwait(false);

        // The entry point caches nothing across trees, so a tree created from the same root is formatted from the start
        var result = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.Create((CSharpSyntaxNode)root));
        var formattedRoot = await result.Output.GetRootAsync().ConfigureAwait(false);

        Assert.IsNull(result.Unsupported);
        Assert.AreEqual(root.ToFullString(), formattedRoot.ToFullString(), "The formatter must leave the regions as written.");
    }

    /// <summary>
    /// Creates a method whose using declaration is followed by regions in uncompiled branches, or the same method as the fix leaves it,
    /// and behind the method an uncompiled branch with the opening of a string that can span lines
    /// </summary>
    /// <param name="count">The number of regions</param>
    /// <param name="endOfLine">The line ending</param>
    /// <param name="isFixed">Whether the fix has been applied</param>
    /// <returns>The source</returns>
    private static string CreateMethod(int count, string endOfLine, bool isFixed)
    {
        var indentation = isFixed ? "            " : "        ";
        var statements = AnalysisCostVerifier.Repeat($"#if NEVER\n        #region A\n        #endregion\n#endif\n{indentation}s.Flush();\n", count);
        var body = isFixed
                       ? $"        using (var s = new System.IO.MemoryStream())\n        {{\n{statements}        }}\n"
                       : $"        using var s = new System.IO.MemoryStream();\n{statements}";

        return $"class C\n{{\n    void M()\n    {{\n{body}    }}\n\n#if NEVER\n    string _s = @\"a\";\n#endif\n}}".Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document with the method and the diagnostic of its using declaration
    /// </summary>
    /// <param name="workspace">The workspace that holds the document</param>
    /// <param name="count">The number of regions</param>
    /// <param name="endOfLine">The line ending</param>
    /// <returns>The document and the diagnostic</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync(AdhocWorkspace workspace, int count, string endOfLine)
    {
        var project = workspace.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(),
                                                              VersionStamp.Create(),
                                                              "Regions",
                                                              "Regions",
                                                              LanguageNames.CSharp,
                                                              metadataReferences: HostMetadataReferences.Create()));
        var document = project.AddDocument("Test.cs", SourceText.From(CreateMethod(count, endOfLine, false)));
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        await document.GetSemanticModelAsync().ConfigureAwait(false);

        var location = root.DescendantNodes()
                           .OfType<LocalDeclarationStatementSyntax>()
                           .Single()
                           .UsingKeyword
                           .GetLocation();
        var descriptor = new DiagnosticDescriptor(RH7004UsingDeclarationsShouldNotBeUsedAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, location));
    }

    /// <summary>
    /// Applies the only action the RH7004 fix registers for the input
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyFixAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document, input.Diagnostic, (action, _) => actions.Add(action), default);

        await new RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider().RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the input.");

        var operations = await actions[0].GetOperationsAsync(default).ConfigureAwait(false);
        var document = operations.OfType<ApplyChangesOperation>()
                                 .Single()
                                 .ChangedSolution
                                 .GetDocument(input.Document.Id)
                           ?? throw new InvalidOperationException("Failed to resolve the changed document.");

        return (await document.GetTextAsync().ConfigureAwait(false)).ToString();
    }

    /// <summary>
    /// Creates a document with fields that are indented by a tab, each behind an uncompiled branch with a directive, and behind them an
    /// uncompiled branch with the opening of a string that can span lines, and a diagnostic for every tab
    /// </summary>
    /// <param name="workspace">The workspace that holds the document</param>
    /// <param name="count">The number of tabs</param>
    /// <param name="endOfLine">The line ending</param>
    /// <returns>The document and its diagnostics</returns>
    private static async Task<(Document Document, IReadOnlyList<Diagnostic> Diagnostics)> CreateTabInputAsync(AdhocWorkspace workspace,
                                                                                                              int count,
                                                                                                              string endOfLine)
    {
        var members = AnalysisCostVerifier.Repeat("#if NEVER\n#pragma warning disable X\n#endif\n\tint _a;\n", count);
        var source = $"class C\n{{\n{members}#if NEVER\n    string _s = @\"a\";\n#endif\n}}".Replace("\n", endOfLine);
        var document = workspace.AddProject("Tabs", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(source));
        var root = await document.GetSyntaxRootAsync().ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var descriptor = new DiagnosticDescriptor(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var diagnostics = new List<Diagnostic>();

        for (var position = source.IndexOf('\t'); position >= 0; position = source.IndexOf('\t', position + 1))
        {
            diagnostics.Add(Diagnostic.Create(descriptor, Location.Create(root.SyntaxTree, new TextSpan(position, 1))));
        }

        Assert.HasCount(count, diagnostics);

        return (document, diagnostics);
    }

    /// <summary>
    /// Registers the RH5601 fix for every diagnostic of the input, one after another, and verifies that it is offered for each
    /// </summary>
    /// <param name="input">The document and its diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task RegisterTabFixesAsync((Document Document, IReadOnlyList<Diagnostic> Diagnostics) input)
    {
        var codeFixProvider = new RH5601UseTabsCorrectlyCodeFixProvider();
        var actionCount = 0;

        foreach (var diagnostic in input.Diagnostics)
        {
            await codeFixProvider.RegisterCodeFixesAsync(new CodeFixContext(input.Document, diagnostic, (_, _) => actionCount++, default))
                                 .ConfigureAwait(false);
        }

        Assert.AreEqual(input.Diagnostics.Count, actionCount, "The fix must be offered for every tab.");
    }

    /// <summary>
    /// Verifies that an operation takes time in proportion to the number of regions in its input
    /// </summary>
    /// <param name="operation">What the operation does</param>
    /// <param name="endOfLine">The line ending of the inputs</param>
    /// <param name="runOnBase">Runs the operation on the base input</param>
    /// <param name="runOnLarge">Runs the operation on the large input</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertGrowsLinearlyAsync(string operation, string endOfLine, Func<Task> runOnBase, Func<Task> runOnLarge)
    {
        var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

        await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                          endingName,
                                                          $"{operation} {BaseRegionCount} and {BaseRegionCount * LinearCostVerifier.GrowthFactor} regions under {endingName} line endings must take time in proportion to their number",
                                                          "run",
                                                          _limits,
                                                          runOnBase,
                                                          runOnLarge)
                                .ConfigureAwait(false);
    }

    #endregion // Methods
}