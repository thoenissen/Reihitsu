using System;
using System.Collections.Generic;
using System.Linq;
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
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the cost of applying <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider"/> to an array
/// with many rows. The fix collects the parts of every row and lays out the array through the formatter, so its cost must grow in
/// proportion to the number of rows. The test compares the time for a base length with the time for a length
/// <see cref="LinearCostVerifier.GrowthFactor"/> times as large, as a ratio measured as <see cref="LinearCostVerifier"/> states
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the long array and the cost of the base array
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of rows of the base array
    /// </summary>
    private const int BaseLength = 100;

    /// <summary>
    /// The number of applications of the fix to the long array in one sample; a sample of the base array applies the fix
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as often, so both samples cover about the same number of
    /// rows
    /// </summary>
    private const int LongRepetitions = 1;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix of an array whose rows each span two lines puts the braces of every row on lines of their own,
    /// keeps the code of each element, and costs time in proportion to the number of rows
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfRows()
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseLength, endOfLine).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, BaseLength * LinearCostVerifier.GrowthFactor, endOfLine).ConfigureAwait(false);

                Assert.AreEqual(CreateSource(BaseLength, endOfLine, true), await ApplyAsync(baseInput).ConfigureAwait(false));
                Assert.AreEqual(CreateSource(BaseLength * LinearCostVerifier.GrowthFactor, endOfLine, true),
                                await ApplyAsync(longInput).ConfigureAwait(false));

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Applying the fix to arrays of {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} rows under {endingName} line endings must take time in proportion to the number of rows",
                                                                  "application",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, LongRepetitions, true),
                                                                  () => ApplyAsync(baseInput),
                                                                  () => ApplyAsync(longInput))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a field whose array has rows of two elements on two lines, with the braces of each row next to its
    /// elements or, as the fix leaves them, on lines of their own
    /// </summary>
    /// <param name="length">The number of rows</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedArray">Whether every brace stands on a line of its own, as the fix leaves them</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedArray)
    {
        var alignment = new string(' ', "    int[,] F = ".Length);
        var rows = Enumerable.Range(0, length)
                             .Select(index => fixedArray
                                                  ? $"{alignment}    {{\n{alignment}        {index}+1,\n{alignment}        2\n{alignment}    }}"
                                                  : $"{alignment}    {{ {index}+1,\n{alignment}      2 }}");

        return $"class C\n{{\n    int[,] F = {{\n{string.Join(",\n", rows)}\n{alignment}}};\n}}\n".Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of rows</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on the opening brace of its first row</returns>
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

        var openBraceToken = root.DescendantNodes()
                                 .OfType<InitializerExpressionSyntax>()
                                 .Skip(1)
                                 .First()
                                 .OpenBraceToken;
        var descriptor = new DiagnosticDescriptor(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, openBraceToken.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the array.");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to resolve the changed document.");
        var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

        return text.ToString();
    }

    #endregion // Methods
}