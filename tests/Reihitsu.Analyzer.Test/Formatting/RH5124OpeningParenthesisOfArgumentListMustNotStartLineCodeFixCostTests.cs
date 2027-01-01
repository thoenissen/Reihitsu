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
/// Regression tests for the cost of applying <see cref="RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider"/> to a long
/// argument list whose arguments hold comments. The fix is withheld for a comment between the arguments but not for one inside
/// an argument, so its check tells the two apart; the cost of that check and of the layout must grow in proportion to the
/// number of arguments, not with its square. <see cref="LinearCostVerifier"/> states how the cost is measured. Each document
/// is parsed and compiled before it is measured, so parsing does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the long list and the cost of the base list
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of arguments of the base list
    /// </summary>
    private const int BaseLength = 100;

    /// <summary>
    /// The number of applications of the fix to the long list in one sample; a sample of the base list applies the fix
    /// <see cref="LinearCostVerifier.GrowthFactor"/> times as often, so both samples cover about the same number of
    /// arguments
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
    /// Verifies that the fix of a list of lambdas with a comment in each body joins the opening parenthesis to the name, keeps
    /// the code of each argument, and costs time in proportion to the number of arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheFixGrowsLinearlyWithTheNumberOfArguments()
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
                                                                  $"Applying the fix to lists of {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} arguments under {endingName} line endings must take time in proportion to the number of arguments",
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
    /// Creates the source of a call whose arguments are lambdas with a comment in the body, each on lines of its own, and whose
    /// opening parenthesis starts the line below the name, or, as the fix leaves it, stands behind it
    /// </summary>
    /// <param name="length">The number of arguments</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="fixedList">Whether the opening parenthesis stands behind the name, as the fix leaves it</param>
    /// <returns>The source</returns>
    private static string CreateSource(int length, string endOfLine, bool fixedList)
    {
        const string argument = "() =>\n          {\n              // note\n          }";

        var builder = new StringBuilder();

        builder.Append("class C\n{\n    void N()\n    {\n        M")
               .Append(fixedList ? "(" : "\n         (")
               .Append(string.Join(",\n          ", Enumerable.Repeat(argument, length)))
               .Append(");\n")
               .Append("    }\n\n    void M(params System.Action[] values)\n    {\n    }\n}\n");

        return builder.Replace("\n", endOfLine)
                      .ToString();
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="length">The number of arguments</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and the diagnostic on its opening parenthesis</returns>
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

        var openingParenthesis = root.DescendantNodes()
                                     .OfType<ArgumentListSyntax>()
                                     .Single()
                                     .OpenParenToken;
        var descriptor = new DiagnosticDescriptor(RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, openingParenthesis.GetLocation()));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="input">The document and the diagnostic</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyAsync((Document Document, Diagnostic Diagnostic) input)
    {
        var codeFixProvider = new RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider();
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(input.Document,
                                         input.Diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        Assert.HasCount(1, actions, "The fix must be offered for the argument list.");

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