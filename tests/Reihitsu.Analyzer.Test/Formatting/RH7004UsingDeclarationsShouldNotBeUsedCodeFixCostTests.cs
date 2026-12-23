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

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Regression tests for the cost of applying <see cref="RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider"/> to the statements behind a using declaration that hold many strings and comments
/// that span lines. Each line of the moved code is classified by the string or the comment it starts in, so the cost must
/// grow in proportion to the number of strings and comments, not with its square. The test applies the fix to code with a
/// base number of them and to code with eight times as many and compares the time it takes; the comparison is a ratio,
/// never an absolute budget, and each time is the cheapest of several alternating samples, measured both as processor time
/// and as wall-clock time, so a loaded machine slows both lengths alike. Each document is parsed and compiled before it is
/// measured, so parsing does not count. A cost in proportion to the length gives a ratio of about eight, a cost with its
/// square about sixty-four, and the bound lies between them
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests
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
    /// The number of groups of the base input; each group holds a verbatim string, a raw string literal, and a comment
    /// that span lines
    /// </summary>
    private const int BaseLength = 150;

    /// <summary>
    /// The number of applications of the fix to the long input in one sample; a sample of the base input applies the fix
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as often, so both samples cover about the same number of lines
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
    /// Verifies that the fix of a using declaration whose following statements hold many verbatim strings, raw string
    /// literals, and comments that span lines moves the lines that move, keeps the later lines of the verbatim strings and
    /// comments in their columns, and costs time in proportion to the number of strings and comments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfStringsAndComments()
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
                                                                  $"Applying the fix to {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} groups of strings and comments under {endingName} line endings must take time in proportion to their number",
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
    /// Creates the source of a method whose using declaration is followed by groups of a verbatim string, a raw string
    /// literal, and a comment that span lines and by a last call, or, as the fix leaves them, the using statement whose
    /// block holds those groups: the lines that move stand four columns deeper, and the later lines of the verbatim strings
    /// and the comments keep their columns
    /// </summary>
    /// <param name="length">The number of groups</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedCode">Whether the using declaration is a using statement, as the fix leaves it</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedCode)
    {
        var indentation = fixedCode ? "            " : "        ";
        var builder = new StringBuilder();

        builder.Append("class C")
               .Append(endOfLine)
               .Append('{')
               .Append(endOfLine)
               .Append("    void Use(string value)")
               .Append(endOfLine)
               .Append("    {")
               .Append(endOfLine)
               .Append("    }")
               .Append(endOfLine)
               .Append(endOfLine)
               .Append("    void M()")
               .Append(endOfLine)
               .Append("    {")
               .Append(endOfLine);

        if (fixedCode)
        {
            builder.Append("        using (var s = new System.IO.MemoryStream())")
                   .Append(endOfLine)
                   .Append("        {")
                   .Append(endOfLine);
        }
        else
        {
            builder.Append("        using var s = new System.IO.MemoryStream();").Append(endOfLine);
        }

        for (var index = 0; index < length; index++)
        {
            builder.Append(indentation)
                   .Append("Use(@\"a")
                   .Append(endOfLine)
                   .Append("b\");")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("Use(\"\"\"")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("    c")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("    \"\"\");")
                   .Append(endOfLine)
                   .Append(indentation)
                   .Append("/* d")
                   .Append(endOfLine)
                   .Append("   e */")
                   .Append(endOfLine);
        }

        builder.Append(indentation).Append("Use(\"f\");").Append(endOfLine);

        if (fixedCode)
        {
            builder.Append("        }").Append(endOfLine);
        }

        builder.Append("    }")
               .Append(endOfLine)
               .Append('}')
               .Append(endOfLine);

        return builder.ToString();
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of groups of strings and comments</param>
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
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider();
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