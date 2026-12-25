using System;
using System.Collections.Generic;
using System.Collections.Immutable;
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
using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Rules.Naming;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Regression tests for the cost of the check that withholds every code fix that would change a line on which a comment stands
/// that RH5104 reports. The check looks at every such comment of the document and at every line the fix changes, so a check that
/// looks up each comment or line from the start of the document costs the square of their number. The tests parse a document
/// and register a fix for it, or apply a Fix All to it, with a base number of lines and with eight times as many, and compare
/// the time it takes; the comparison is a ratio, never an absolute budget. The test of a rename bounds its registration as a
/// whole and does not show such a lookup, because the rename costs far more than the check; the test of a Fix All bounds the
/// check over many changed lines
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class CommentOnChangedLineCheckCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the large input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 16;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time
    /// is within the bound
    /// </summary>
    private const int MaximumRounds = 9;

    /// <summary>
    /// The number of lines with a comment in the base input of a fix that changes one line. It is large, because one registration
    /// takes only milliseconds, which hide the cost of looking up a line from the start of a short document
    /// </summary>
    private const int BaseLineCount = 1000;

    /// <summary>
    /// The number of uses in the base input of a rename, which is smaller than <see cref="BaseLineCount"/> because a rename binds
    /// the whole document: with more uses, a garbage collection falls into every sample of one size and into none of the other.
    /// With this number, the rename costs far more than the check, so its test bounds the registration as a whole
    /// </summary>
    private const int RenameBaseCount = 100;

    /// <summary>
    /// The number of registrations of the large input in one sample
    /// </summary>
    private const int LargeRepetitions = 1;

    /// <summary>
    /// The number of diagnostics in the base input of a Fix All, which is smaller than <see cref="BaseLineCount"/> because the
    /// Fix All applies to every one of them
    /// </summary>
    private const int FixAllBaseCount = 200;

    /// <summary>
    /// The number of reported fields in one class, and of uses of the renamed local in one block. It is the same for both sizes,
    /// because the fix and the rename themselves walk the siblings of each node they change: with all of them under one parent,
    /// that walk costs the square of their number, with or without a comment, and hides the growth of the check
    /// </summary>
    private const int GroupSize = 25;

    /// <summary>
    /// The largest number of rounds of a Fix All, which is smaller than <see cref="MaximumRounds"/> because one round takes
    /// seconds when the cost is not linear
    /// </summary>
    private const int FixAllMaximumRounds = 5;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix is offered below lines of code with a comment that it does not change, and is registered at a cost in
    /// proportion to the number of those lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task RegisteringTheFixGrowsLinearlyWithTheCommentsBehindCode()
    {
        await VerifyRegistrationGrowsLinearlyAsync("comments behind code",
                                                   BaseLineCount,
                                                   (lineCount, endOfLine) => CreateStatementSource(lineCount, "a++; b++;", endOfLine),
                                                   new RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider(),
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes().OfType<ExpressionStatementSyntax>().Last().GetLocation(),
                                                   1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a comment on its line below lines of code with a comment, and that the check costs time
    /// in proportion to the number of those lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task WithholdingTheFixGrowsLinearlyWithTheCommentsBehindCode()
    {
        await VerifyRegistrationGrowsLinearlyAsync("comments behind code",
                                                   BaseLineCount,
                                                   (lineCount, endOfLine) => CreateStatementSource(lineCount, "a++; b++; // both", endOfLine),
                                                   new RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider(),
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes().OfType<ExpressionStatementSyntax>().Last().GetLocation(),
                                                   0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a rename that changes many lines without a comment, between as many lines of code with one, is offered and is
    /// registered at a cost in proportion to the number of those lines. The bound is on the registration as a whole, such as on a
    /// rename applied once per use. It does not show a check that looks up each line from the start of the document; the test of
    /// a Fix All bounds the check over many changed lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task RegisteringARenameGrowsLinearlyWithTheChangedLines()
    {
        await VerifyRegistrationGrowsLinearlyAsync("uses of a renamed local",
                                                   RenameBaseCount,
                                                   CreateRenameSource,
                                                   new RH4115LocalVariableCasingCodeFixProvider(),
                                                   RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<VariableDeclaratorSyntax>()
                                                               .Single()
                                                               .Identifier
                                                               .GetLocation(),
                                                   1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a Fix All that corrects its diagnostics together corrects every one of them in a document with comments
    /// behind code on lines it does not change, one below each changed line, and that it costs time in proportion to the number
    /// of diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange()
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = AddProject(workspace);
                var baseInput = await CreateAttributeListInputAsync(project, FixAllBaseCount, endOfLine).ConfigureAwait(false);
                var largeInput = await CreateAttributeListInputAsync(project,
                                                                     FixAllBaseCount * LinearCostVerifier.GrowthFactor,
                                                                     endOfLine).ConfigureAwait(false);
                var baseResult = CreateAttributeListSource(FixAllBaseCount, true, endOfLine);
                var largeResult = CreateAttributeListSource(FixAllBaseCount * LinearCostVerifier.GrowthFactor, true, endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Fix All for {FixAllBaseCount} and {FixAllBaseCount * LinearCostVerifier.GrowthFactor} attribute lists beside as many comments behind code under {endingName} line endings must take time in proportion to the number of lists",
                                                                  "Fix All",
                                                                  new LinearCostLimits(MaximumCostRatio, FixAllMaximumRounds, LargeRepetitions, true),
                                                                  async () => Assert.AreEqual(baseResult,
                                                                                              await ApplyFixAllAsync(baseInput).ConfigureAwait(false)),
                                                                  async () => Assert.AreEqual(largeResult,
                                                                                              await ApplyFixAllAsync(largeInput).ConfigureAwait(false)))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a method with the given number of statements, each with a comment behind it, and a last line that
    /// holds two statements
    /// </summary>
    /// <param name="lineCount">The number of statements with a comment</param>
    /// <param name="lastLine">The last line of the method</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateStatementSource(int lineCount, string lastLine, string endOfLine)
    {
        var lines = Enumerable.Range(0, lineCount)
                              .Select(index => $"        a += {index}; // {index}")
                              .Prepend("    {")
                              .Prepend("    void M(int a, int b)")
                              .Prepend("{")
                              .Prepend("class C")
                              .Concat([$"        {lastLine}", "    }", "}", string.Empty]);

        return string.Join(endOfLine, lines);
    }

    /// <summary>
    /// Creates the source of a method with a local variable, the given number of statements that use it, and as many statements with
    /// a comment behind them that do not, in blocks of <see cref="GroupSize"/> uses
    /// </summary>
    /// <param name="lineCount">The number of uses</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateRenameSource(int lineCount, string endOfLine)
    {
        var lines = Enumerable.Range(0, lineCount)
                              .Chunk(GroupSize)
                              .SelectMany(indices => indices.SelectMany(index => new[]
                                                                                 {
                                                                                     $"            Total += {index};",
                                                                                     $"            a += {index}; // {index}"
                                                                                 })
                                                            .Prepend("        {")
                                                            .Append("        }"))
                              .Prepend("        var Total = 0;")
                              .Prepend("    {")
                              .Prepend("    void M(int a)")
                              .Prepend("{")
                              .Prepend("class C")
                              .Concat(["    }", "}", string.Empty]);

        return string.Join(endOfLine, lines);
    }

    /// <summary>
    /// Creates the source of a class with a field with a comment behind it, and below it the given number of fields with two
    /// attributes and a comment each, in classes of <see cref="GroupSize"/> fields
    /// </summary>
    /// <param name="count">The number of fields with two attributes</param>
    /// <param name="isSplit">Whether each attribute stands in a list of its own instead of both in one list</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateAttributeListSource(int count, bool isSplit, string endOfLine)
    {
        string[] attributeLines = isSplit ? ["    [Obsolete]", "    [ThreadStatic]"] : ["    [Obsolete, ThreadStatic]"];
        var lines = Enumerable.Range(0, count)
                              .Chunk(GroupSize)
                              .SelectMany((indices,
                                           classIndex) => indices.SelectMany(index => attributeLines.Append($"    static int _field{index}; // {index}"))
                                                                 .Prepend("{")
                                                                 .Prepend($"class C{classIndex}")
                                                                 .Prepend(string.Empty)
                                                                 .Append("}"))
                              .Prepend("}")
                              .Prepend("    int _count; // number of items")
                              .Prepend("{")
                              .Prepend("class C")
                              .Prepend(string.Empty)
                              .Prepend("using System;")
                              .Append(string.Empty);

        return string.Join(endOfLine, lines);
    }

    /// <summary>
    /// Creates a document with the given number of fields with two attributes in one list, parses it, and creates the diagnostic
    /// of every list
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="count">The number of lists</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The document and its diagnostics</returns>
    private static async Task<(Document Document, ImmutableArray<Diagnostic> Diagnostics)> CreateAttributeListInputAsync(Project project,
                                                                                                                         int count,
                                                                                                                         string endOfLine)
    {
        var document = project.AddDocument("Test.cs", SourceText.From(CreateAttributeListSource(count, false, endOfLine)));
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var descriptor = CreateDescriptor(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId);
        var diagnostics = root.DescendantNodes()
                              .OfType<AttributeListSyntax>()
                              .Select(attributeList => Diagnostic.Create(descriptor, attributeList.GetLocation()))
                              .ToImmutableArray();

        Assert.HasCount(count, diagnostics, "Every attribute list of the input must be reported.");

        return (document, diagnostics);
    }

    /// <summary>
    /// Applies Fix All to every attribute list of the input in the scope of the document, and returns the text of the changed
    /// document
    /// </summary>
    /// <param name="input">The document and its diagnostics</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyFixAllAsync((Document Document, ImmutableArray<Diagnostic> Diagnostics) input)
    {
        var codeFixProvider = new RH5518FieldAttributeListsMustFollowShapeRulesCodeFixProvider();
        var context = new FixAllContext(input.Document,
                                        codeFixProvider,
                                        FixAllScope.Document,
                                        codeFixProvider.GetType().Name,
                                        codeFixProvider.FixableDiagnosticIds,
                                        new FixedDiagnosticProvider(input.Document, input.Diagnostics),
                                        CancellationToken.None);
        var action = await codeFixProvider.GetFixAllProvider().GetFixAsync(context).ConfigureAwait(false)
                         ?? throw new InvalidOperationException("Fix All must produce an action.");
        var operations = await action.GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(input.Document.Id)
                                  ?? throw new InvalidOperationException("Failed to get the changed document.");

        return (await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false)).ToString();
    }

    /// <summary>
    /// Adds an empty project to the workspace
    /// </summary>
    /// <param name="workspace">Workspace that hosts the project</param>
    /// <returns>The project</returns>
    private static Project AddProject(AdhocWorkspace workspace)
    {
        return workspace.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(),
                                                       VersionStamp.Create(),
                                                       "Comments",
                                                       "Comments",
                                                       LanguageNames.CSharp,
                                                       metadataReferences: HostMetadataReferences.Create()));
    }

    /// <summary>
    /// Creates a descriptor for diagnostics a test reports itself
    /// </summary>
    /// <param name="diagnosticId">The ID of the diagnostic</param>
    /// <returns>The descriptor</returns>
    private static DiagnosticDescriptor CreateDescriptor(string diagnosticId)
    {
        return new DiagnosticDescriptor(diagnosticId,
                                        "Title",
                                        "Message",
                                        "Category",
                                        DiagnosticSeverity.Warning,
                                        true);
    }

    /// <summary>
    /// Parses the source as a new document, so that no result of an earlier registration can be reused, registers the fix, and
    /// returns the registered actions
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="source">The source</param>
    /// <param name="codeFixProvider">The provider under test</param>
    /// <param name="diagnosticId">The ID of the diagnostic</param>
    /// <param name="findLocation">Finds the location of the diagnostic</param>
    /// <returns>The registered actions</returns>
    private static async Task<List<CodeAction>> RegisterAsync(Project project,
                                                              string source,
                                                              CodeFixProvider codeFixProvider,
                                                              string diagnosticId,
                                                              Func<SyntaxNode, Location> findLocation)
    {
        var document = project.AddDocument("Test.cs", SourceText.From(source));
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document,
                                         Diagnostic.Create(CreateDescriptor(diagnosticId), findLocation(root)),
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        return actions;
    }

    /// <summary>
    /// Verifies the number of actions registered for the base and the large input, and that registering them costs time in
    /// proportion to the number of lines, under both line endings
    /// </summary>
    /// <param name="lineName">What the lines hold, for the message</param>
    /// <param name="baseCount">The number of lines in the base input</param>
    /// <param name="createSource">Creates the source for a number of lines and a line ending</param>
    /// <param name="codeFixProvider">The provider under test</param>
    /// <param name="diagnosticId">The ID of the diagnostic</param>
    /// <param name="findLocation">Finds the location of the diagnostic</param>
    /// <param name="expectedActionCount">The number of actions the provider registers</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyRegistrationGrowsLinearlyAsync(string lineName,
                                                            int baseCount,
                                                            Func<int, string, string> createSource,
                                                            CodeFixProvider codeFixProvider,
                                                            string diagnosticId,
                                                            Func<SyntaxNode, Location> findLocation,
                                                            int expectedActionCount)
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = AddProject(workspace);
                var baseSource = createSource(baseCount, endOfLine);
                var largeSource = createSource(baseCount * LinearCostVerifier.GrowthFactor, endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix in a document with {baseCount} and {baseCount * LinearCostVerifier.GrowthFactor} {lineName} under {endingName} line endings must take time in proportion to the number of lines",
                                                                  "registration",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, LargeRepetitions, true),
                                                                  async () => await RegisterAndCountAsync(baseSource).ConfigureAwait(false),
                                                                  async () => await RegisterAndCountAsync(largeSource).ConfigureAwait(false))
                                        .ConfigureAwait(false);

                async Task RegisterAndCountAsync(string source)
                {
                    Assert.HasCount(expectedActionCount,
                                    await RegisterAsync(project, source, codeFixProvider, diagnosticId, findLocation).ConfigureAwait(false));
                }
            }
        }
    }

    #endregion // Methods
}