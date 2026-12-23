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
    /// The largest accepted ratio between the cost of the long chain and the cost of the base chain
    /// </summary>
    private const double MaximumCostRatio = 16;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 9;

    /// <summary>
    /// The number of members in front of the converted method in the base chain
    /// </summary>
    private const int BaseLength = 250;

    /// <summary>
    /// The number of applications of the fix to the long chain in one sample; a sample of the base chain applies it
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as often, so both samples cover about the same number of
    /// followed members
    /// </summary>
    private const int LongRepetitions = 4;

    #endregion // Constants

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
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace, BaseLength, endOfLine).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace, BaseLength * LinearCostVerifier.GrowthFactor, endOfLine).ConfigureAwait(false);

                await AssertFixLeavesTheChainAsync(baseInput, BaseLength, endOfLine).ConfigureAwait(false);
                await AssertFixLeavesTheChainAsync(longInput, BaseLength * LinearCostVerifier.GrowthFactor, endOfLine).ConfigureAwait(false);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Applying the fix at the end of a chain of {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} members under {endingName} line endings must take time in proportion to the length",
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

    #endregion // Methods
}