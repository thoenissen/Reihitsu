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
/// Regression tests for the cost of applying <see cref="RH5126FirstAttributeArgumentShouldBeOnSameLineCodeFixProvider"/> and
/// <see cref="RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider"/> to a long attribute argument list whose
/// arguments hold comments. The fixes are withheld for a comment between the arguments but not for one inside an argument, so
/// their check tells the two apart; the cost of that check and of the layout must grow in proportion to the number of
/// arguments, not with its square. <see cref="LinearCostVerifier"/> states how the cost is measured. Each document is parsed
/// and compiled before it is measured, so parsing does not count
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class AttributeArgumentListLayoutCodeFixCostTests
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
    /// The number of pairs of arguments of the base list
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
    /// Verifies that the RH5126 fix of a list of arrays with a comment in each moves the first argument to the opening
    /// parenthesis, keeps the code of each argument, and costs time in proportion to the number of arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5126FixGrowsLinearlyWithTheNumberOfArguments()
    {
        await VerifyLinearCostAsync(new RH5126FirstAttributeArgumentShouldBeOnSameLineCodeFixProvider(),
                                    RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                    CreateFirstArgumentBelowSource,
                                    argumentList => argumentList.Arguments[0].GetLocation());
    }

    /// <summary>
    /// Verifies that the RH5127 fix of a list of arrays with a comment in each puts every argument on a line of its
    /// own, keeps the code of each argument, and costs time in proportion to the number of arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ApplyingTheRH5127FixGrowsLinearlyWithTheNumberOfArguments()
    {
        await VerifyLinearCostAsync(new RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider(),
                                    RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                    CreateSharedLineSource,
                                    argumentList => argumentList.GetLocation());
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a class with an attribute
    /// </summary>
    /// <param name="list">The text between the parentheses of the attribute</param>
    /// <returns>The source</returns>
    private static string CreateSource(string list)
    {
        return new StringBuilder().Append("class C\n{\n    [A(")
                                  .Append(list)
                                  .Append(")]\n    void M()\n    {\n    }\n}\n\nclass A(params object[] values) : System.Attribute;\n")
                                  .ToString();
    }

    /// <summary>
    /// Creates the text of an array with a comment line above its only element
    /// </summary>
    /// <param name="column">The column in which the array and its braces start</param>
    /// <returns>The text of the argument</returns>
    private static string CreateArrayArgument(int column)
    {
        var indentation = new string(' ', column);

        return $"new[]\n{indentation}{{\n{indentation}    // note\n{indentation}    1\n{indentation}}}";
    }

    /// <summary>
    /// Creates a source with pairs of a number and an array in an attribute, one argument per line, with the first one below the
    /// opening parenthesis
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateFirstArgumentBelowSource(int length)
    {
        return CreateSource("\n       " + CreateFixedList(length));
    }

    /// <summary>
    /// Creates a source with pairs of a number and an array in an attribute, with one pair per line
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateSharedLineSource(int length)
    {
        return CreateSource(string.Join(",\n       ", Enumerable.Repeat($"1, {CreateArrayArgument(10)}", length)));
    }

    /// <summary>
    /// Creates the source both fixes give
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The source</returns>
    private static string CreateFixedSource(int length)
    {
        return CreateSource(CreateFixedList(length));
    }

    /// <summary>
    /// Creates the text of a list of pairs of a number and an array, with one argument per line
    /// </summary>
    /// <param name="length">The number of pairs</param>
    /// <returns>The text between the parentheses</returns>
    private static string CreateFixedList(int length)
    {
        return string.Join(",\n       ", Enumerable.Repeat($"1,\n       {CreateArrayArgument(7)}", length));
    }

    /// <summary>
    /// Writes every line break of a source as the given line ending
    /// </summary>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string ToEndOfLine(string source, string endOfLine)
    {
        return source.Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document of the input, parses and compiles it, and creates the diagnostic the fix is applied for
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">Source with LF line endings</param>
    /// <param name="endOfLine">Line ending</param>
    /// <param name="diagnosticId">ID of the reported diagnostic</param>
    /// <param name="getLocation">Gets the location of the diagnostic from the argument list of the first attribute</param>
    /// <returns>The document and the diagnostic</returns>
    private static async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync(AdhocWorkspace workspace,
                                                                                           string source,
                                                                                           string endOfLine,
                                                                                           string diagnosticId,
                                                                                           Func<AttributeArgumentListSyntax, Location> getLocation)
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
                                .AddDocument(documentId, "Test.cs", SourceText.From(ToEndOfLine(source, endOfLine)));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");

        Assert.IsFalse(root.ContainsDiagnostics, "The input must parse without a syntax error.");

        await document.GetSemanticModelAsync(CancellationToken.None).ConfigureAwait(false);

        var argumentList = root.DescendantNodes()
                               .OfType<AttributeArgumentListSyntax>()
                               .First();
        var descriptor = new DiagnosticDescriptor(diagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

        return (document, Diagnostic.Create(descriptor, getLocation(argumentList)));
    }

    /// <summary>
    /// Registers the fix for the input, applies its only action, and returns the text of the changed document
    /// </summary>
    /// <param name="codeFixProvider">Code fix provider under test</param>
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

    /// <summary>
    /// Verifies the result of a fix on a short and a long list and that its cost grows in proportion to the number of arguments
    /// </summary>
    /// <param name="codeFixProvider">Code fix provider under test</param>
    /// <param name="diagnosticId">ID of the reported diagnostic</param>
    /// <param name="createInputSource">Creates the source with the given number of pairs of arguments</param>
    /// <param name="getLocation">Gets the location of the diagnostic from the argument list of the attribute</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyLinearCostAsync(CodeFixProvider codeFixProvider,
                                             string diagnosticId,
                                             Func<int, string> createInputSource,
                                             Func<AttributeArgumentListSyntax, Location> getLocation)
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var baseInput = await CreateInputAsync(workspace,
                                                       createInputSource(BaseLength),
                                                       endOfLine,
                                                       diagnosticId,
                                                       getLocation).ConfigureAwait(false);
                var longInput = await CreateInputAsync(workspace,
                                                       createInputSource(BaseLength * LinearCostVerifier.GrowthFactor),
                                                       endOfLine,
                                                       diagnosticId,
                                                       getLocation).ConfigureAwait(false);

                Assert.AreEqual(ToEndOfLine(CreateFixedSource(BaseLength), endOfLine),
                                await ApplyAsync(codeFixProvider, baseInput).ConfigureAwait(false));
                Assert.AreEqual(ToEndOfLine(CreateFixedSource(BaseLength * LinearCostVerifier.GrowthFactor), endOfLine),
                                await ApplyAsync(codeFixProvider, longInput).ConfigureAwait(false));

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  $"{diagnosticId} {endingName}",
                                                                  $"Applying the {diagnosticId} fix to lists of {BaseLength} and {BaseLength * LinearCostVerifier.GrowthFactor} arguments under {endingName} line endings must take time in proportion to the number of arguments",
                                                                  "application",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, LongRepetitions, true),
                                                                  () => ApplyAsync(codeFixProvider, baseInput),
                                                                  () => ApplyAsync(codeFixProvider, longInput))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Methods
}