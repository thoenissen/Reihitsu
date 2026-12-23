using System;
using System.Collections.Generic;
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
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the cost of applying <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/> to a type
/// body with many members, each with a comment line above it. The fix passes every member to the formatter as a part that
/// keeps its code, together with the lines above it, so its cost must grow in proportion to the number of members, not with
/// its square. The test applies the fix to a body of a base length and to one eight times as long and compares the time it
/// takes; the comparison is a ratio, never an absolute budget, and each time is
/// the cheapest of several alternating samples, measured both as processor time and as wall-clock time, so a loaded machine
/// slows both lengths alike. Each document is parsed and compiled before it is measured, so parsing does not count. A cost in
/// proportion to the length gives a ratio of about eight, a cost with its square about sixty-four, and the bound lies
/// between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5404ElementMustNotBeOnSingleLineCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the long body and the cost of the base body
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of members of the base body
    /// </summary>
    private const int BaseLength = 400;

    /// <summary>
    /// The number of applications of the fix to the long body in one sample; a sample of the base body applies the fix
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as often, so both samples cover about the same number of members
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
    /// Verifies that the fix of a type body written behind its opening brace moves every member with the comment line above
    /// it, and costs time in proportion to the number of members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfMembers()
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
                                                                  $"Applying the fix to bodies of {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} members under {endingName} line endings must take time in proportion to the number of members",
                                                                  "application",
                                                                  MaximumCostRatio,
                                                                  MaximumRounds,
                                                                  LongRepetitions,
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
    /// Creates the source of a class whose first member stands behind the opening brace and whose other members each start
    /// a line six columns right of the member column, below a comment line two columns right of the member, or, as the fix
    /// leaves them, with each member in the member column and its comment line two columns right of it
    /// </summary>
    /// <param name="length">The number of members</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedBody">Whether the members stand as the fix leaves them</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedBody)
    {
        var builder = new StringBuilder();

        if (fixedBody)
        {
            builder.Append("class K")
                   .Append(endOfLine)
                   .Append('{')
                   .Append(endOfLine)
                   .Append("    int _a0;")
                   .Append(endOfLine);
        }
        else
        {
            builder.Append("class K { int _a0;")
                   .Append(endOfLine);
        }

        for (var index = 1; index < length; index++)
        {
            var indentation = fixedBody ? "    " : "          ";

            builder.Append(indentation)
                   .Append("  // c")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("int _a")
                   .Append(index)
                   .Append(';');

            if (fixedBody || index < length - 1)
            {
                builder.Append(endOfLine);
            }
        }

        builder.Append(fixedBody ? "}" : " }")
               .Append(endOfLine);

        return builder.ToString();
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of members</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on the name of the class</returns>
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

        var identifier = root.DescendantNodes()
                             .OfType<ClassDeclarationSyntax>()
                             .Single()
                             .Identifier;
        var descriptor = new DiagnosticDescriptor(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, identifier.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH5404ElementMustNotBeOnSingleLineCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the class.");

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