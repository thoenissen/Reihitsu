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

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the cost of applying <see cref="RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider"/>
/// to one documentation comment with many elements, by the measuring policy of <see cref="LinearCostVerifier"/>. Each
/// document is parsed and compiled before it is measured, so parsing it does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the long input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of <c>&lt;returns&gt;</c> elements, of <c>&lt;param&gt;</c> elements, and of custom elements in a row in the
    /// base input
    /// </summary>
    private const int BaseLength = 1000;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix sorts a comment with many elements, each with a custom element behind it, and many custom
    /// elements in a row at its end, and costs time in proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfElements()
    {
        const int longLength = BaseLength * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseLength, endOfLine).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, longLength, endOfLine).ConfigureAwait(false);

                Assert.AreEqual(CreateSource(BaseLength, endOfLine, true), await ApplyAsync(baseInput).ConfigureAwait(false));
                Assert.AreEqual(CreateSource(longLength, endOfLine, true), await ApplyAsync(longInput).ConfigureAwait(false));

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Applying the fix to {BaseLength} and {longLength} elements under {endingName} line endings must take time in proportion to their number",
                                                                  "application",
                                                                  MaximumCostRatio,
                                                                  MaximumRounds,
                                                                  1,
                                                                  true,
                                                                  () => ApplyAsync(baseInput),
                                                                  () => ApplyAsync(longInput))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a method whose documentation comment holds many <c>&lt;returns&gt;</c> elements and as many
    /// <c>&lt;param&gt;</c> elements, each with a custom element behind it, and as many custom elements in a row behind the
    /// last of them
    /// </summary>
    /// <param name="length">The number of elements of each kind</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedCode">Whether the <c>&lt;param&gt;</c> elements stand first, as the fix leaves them</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedCode)
    {
        var returns = AnalysisCostVerifier.Repeat("    /// <returns>R</returns>\n    /// <custom>X</custom>\n", length);
        var parameters = AnalysisCostVerifier.Repeat("    /// <param name=\"a\">A</param>\n    /// <custom>Y</custom>\n", length)
                         + AnalysisCostVerifier.Repeat("    /// <custom>Z</custom>\n", length);
        var elements = fixedCode
                           ? parameters + returns
                           : returns + parameters;

        return $"class C\n{{\n{elements}    int M(int a) => a;\n}}\n".Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of elements of each kind</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic</returns>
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

        var location = root.DescendantNodes(descendIntoTrivia: true)
                           .OfType<XmlElementSyntax>()
                           .First(static element => element.StartTag.Name.LocalName.Text == "param")
                           .GetLocation();
        var descriptor = new DiagnosticDescriptor(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, location));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the input.");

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