using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests that the cost of <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer"/>, of
/// <see cref="RH5121ElseMustStartOnItsOwnLineAnalyzer"/>, of <see cref="RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer"/>, of
/// <see cref="RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer"/>, and of registering one of their fixes grows in
/// proportion to the nesting depth of the code and to the number of its labels, not with their square, and that the cost of
/// Fix All of the rules that wrap a body in braces grows in proportion to the number of bodies, as
/// <see cref="LinearCostVerifier"/> measures it. The three rules that wrap a body share one Fix All, which
/// <see cref="RH5405BracesMustNotBeOmittedCodeFixProvider"/> stands for
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class EmbeddedStatementRuleCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the large input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time is
    /// within the bound
    /// </summary>
    private const int MaximumRounds = 7;

    /// <summary>
    /// The number of nested constructs of the base input
    /// </summary>
    private const int BaseSize = 250;

    /// <summary>
    /// The number of runs on the large input in one sample
    /// </summary>
    private const int Repetitions = 20;

    /// <summary>
    /// The number of diagnostics in the base input of a Fix All, which is smaller than <see cref="BaseSize"/> because the
    /// Fix All applies to every one of them
    /// </summary>
    private const int FixAllBaseCount = 75;

    /// <summary>
    /// The largest number of rounds of a Fix All, which is smaller than <see cref="MaximumRounds"/> because one round takes
    /// many seconds when the cost is not linear
    /// </summary>
    private const int FixAllMaximumRounds = 5;

    /// <summary>
    /// The number of runs of a Fix All on the large input in one sample
    /// </summary>
    private const int FixAllRepetitions = 1;

    /// <summary>
    /// The stack size of the thread that parses an input
    /// </summary>
    private const int ParserStackSize = 64 * 1024 * 1024;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that loops nested in each other, each on a line of its own, are analyzed in time proportional to the nesting
    /// depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LoopsNestedBelowEachOtherAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer>(static size => $"{string.Concat(Enumerable.Repeat("while (a)\n", size))}c--;");
    }

    /// <summary>
    /// Verifies that an <c>else if</c> chain whose keywords stand on lines of their own is analyzed in time proportional to its
    /// length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ElseIfChainIsAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5121ElseMustStartOnItsOwnLineAnalyzer>(static size => $"if (a)\n{{\n}}{string.Concat(Enumerable.Repeat("\nelse if (a)\n{\n}", size))}");
    }

    /// <summary>
    /// Verifies that the fix of the innermost of many loops on one line is registered in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheInnermostLoopGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>(static size => $"{string.Concat(Enumerable.Repeat("while (a) ", size))}c--;",
                                                                                                                                                                            static root => root.DescendantNodes()
                                                                                                                                                                                               .OfType<WhileStatementSyntax>()
                                                                                                                                                                                               .Last()
                                                                                                                                                                                               .Statement
                                                                                                                                                                                               .GetLocation());
    }

    /// <summary>
    /// Verifies that the fix of the last <c>else</c> of a chain on one line, whose column the first <c>if</c> gives, is
    /// registered in time proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheLastElseOfAChainOnOneLineGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5121ElseMustStartOnItsOwnLineAnalyzer, RH5121ElseMustStartOnItsOwnLineCodeFixProvider>(static size => $"if (a) {{ c++; }}{string.Concat(Enumerable.Repeat(" else if (a) { c--; }", size))}",
                                                                                                                                            static root => root.DescendantNodes()
                                                                                                                                                               .OfType<ElseClauseSyntax>()
                                                                                                                                                               .Last()
                                                                                                                                                               .ElseKeyword
                                                                                                                                                               .GetLocation());
    }

    /// <summary>
    /// Verifies that the fix of the last <c>else</c> of a chain whose closing braces each start a line is registered in time
    /// proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheLastElseOfAChainOverSeveralLinesGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5121ElseMustStartOnItsOwnLineAnalyzer, RH5121ElseMustStartOnItsOwnLineCodeFixProvider>(static size => $"if (a)\n{{\n}}{string.Concat(Enumerable.Repeat(" else if (a)\n{\n}", size))}",
                                                                                                                                            static root => root.DescendantNodes()
                                                                                                                                                               .OfType<ElseClauseSyntax>()
                                                                                                                                                               .Last()
                                                                                                                                                               .ElseKeyword
                                                                                                                                                               .GetLocation());
    }

    /// <summary>
    /// Verifies that the labels of one section, each on a line of its own, are analyzed in time proportional to their
    /// number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LabelsOfOneSectionAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer>(static size => $"switch (c)\n{{{string.Concat(Enumerable.Range(0, size).Select(static index => $"\ncase {index}:"))}\nbreak;\n}}");
    }

    /// <summary>
    /// Verifies that the labels of many sections, each on a line of its own, are analyzed in time proportional to the
    /// number of sections
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LabelsOfManySectionsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer>(static size => $"switch (c)\n{{{string.Concat(Enumerable.Range(0, size).Select(static index => $"\ncase {index}:\nbreak;"))}\n}}");
    }

    /// <summary>
    /// Verifies that the labels of <c>switch</c> statements nested in each other are analyzed in time proportional to
    /// the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LabelsOfNestedSwitchesAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer>(static size => $"{string.Concat(Enumerable.Repeat("switch (c)\n{\ncase 0:\n", size))}{string.Concat(Enumerable.Repeat("break;\n}\n", size))}");
    }

    /// <summary>
    /// Verifies that the first statements of many sections, each on a line of its own, are analyzed in time
    /// proportional to the number of sections
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FirstStatementsOfManySectionsAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer>(static size => $"switch (c)\n{{{string.Concat(Enumerable.Range(0, size).Select(static index => $"\ncase {index}:\nbreak;"))}\n}}");
    }

    /// <summary>
    /// Verifies that the first statements of <c>switch</c> statements nested in each other are analyzed in time
    /// proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FirstStatementsOfNestedSwitchesAreAnalyzedInLinearTime()
    {
        await AssertAnalysisGrowsLinearlyAsync<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer>(static size => $"{string.Concat(Enumerable.Repeat("switch (c)\n{\ncase 0:\n", size))}{string.Concat(Enumerable.Repeat("break;\n}\n", size))}");
    }

    /// <summary>
    /// Verifies that the fix of the last of many labels on one line, none of which starts its line, is registered in
    /// time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheLastLabelOnOneLineGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer, RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider>(static size => $"switch (c) {{{string.Concat(Enumerable.Range(0, size).Select(static index => $" case {index}:"))} break;\n}}",
                                                                                                                                                                static root => root.DescendantNodes()
                                                                                                                                                                                   .OfType<SwitchLabelSyntax>()
                                                                                                                                                                                   .Last()
                                                                                                                                                                                   .GetLocation());
    }

    /// <summary>
    /// Verifies that the fix of the label of the innermost of many <c>switch</c> statements on one line is registered
    /// in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheInnermostLabelGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer, RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider>(static size => $"{string.Concat(Enumerable.Repeat("switch (c) { case 0: ", size))}{string.Concat(Enumerable.Repeat("break; }\n", size))}",
                                                                                                                                                                static root => root.DescendantNodes()
                                                                                                                                                                                   .OfType<SwitchLabelSyntax>()
                                                                                                                                                                                   .Last()
                                                                                                                                                                                   .GetLocation());
    }

    /// <summary>
    /// Verifies that the fix of the statement behind the last of many labels is registered in time proportional to
    /// their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheStatementBehindManyLabelsGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer, RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider>(static size => $"switch (c)\n{{{string.Concat(Enumerable.Range(0, size).Select(static index => $"\ncase {index}:"))} break;\n}}",
                                                                                                                                                                                              static root => root.DescendantNodes()
                                                                                                                                                                                                                 .OfType<SwitchSectionSyntax>()
                                                                                                                                                                                                                 .Last()
                                                                                                                                                                                                                 .Statements[0]
                                                                                                                                                                                                                 .GetLocation());
    }

    /// <summary>
    /// Verifies that the fix of the first statement in the innermost of many nested <c>switch</c> statements is
    /// registered in time proportional to the nesting depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixOfTheInnermostFirstStatementGrowsLinearly()
    {
        await AssertRegistrationGrowsLinearlyAsync<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer, RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider>(static size => $"{string.Concat(Enumerable.Repeat("switch (c)\n{\ncase 0: ", size))}{string.Concat(Enumerable.Repeat("break;\n}\n", size))}",
                                                                                                                                                                                              static root => root.DescendantNodes()
                                                                                                                                                                                                                 .OfType<SwitchSectionSyntax>()
                                                                                                                                                                                                                 .Last()
                                                                                                                                                                                                                 .Statements[0]
                                                                                                                                                                                                                 .GetLocation());
    }

    /// <summary>
    /// Verifies that Fix All wraps one body in each of many methods in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixAllOfBodiesInManyMethodsGrowsLinearly()
    {
        await AssertFixAllGrowsLinearlyAsync<RH5405BracesMustNotBeOmittedAnalyzer, RH5405BracesMustNotBeOmittedCodeFixProvider, IfStatementSyntax>(CreateMethods,
                                                                                                                                                   static ifStatement => ifStatement.Statement.GetLocation());
    }

    /// <summary>
    /// Verifies that Fix All wraps the bodies of many statements of one method in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixAllOfBodiesInOneMethodGrowsLinearly()
    {
        await AssertFixAllGrowsLinearlyAsync<RH5405BracesMustNotBeOmittedAnalyzer, RH5405BracesMustNotBeOmittedCodeFixProvider, IfStatementSyntax>(CreateMethodWithStatements,
                                                                                                                                                   static ifStatement => ifStatement.Statement.GetLocation());
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a class with the given number of methods, each of which holds one <c>if</c> statement, or the result of Fix All on it
    /// </summary>
    /// <param name="count">The number of methods</param>
    /// <param name="isFixed">Whether Fix All has run</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateMethods(int count, bool isFixed)
    {
        var methods = Enumerable.Range(0, count).Select(index => $"    void M{index}(bool a, int c)\n    {{\n{CreateIfStatement(isFixed)}    }}\n");

        return $"class C\n{{\n{string.Join("\n", methods)}}}\n";
    }

    /// <summary>
    /// Creates a class with one method that holds the given number of <c>if</c> statements, or the result of Fix All on it
    /// </summary>
    /// <param name="count">The number of statements</param>
    /// <param name="isFixed">Whether Fix All has run</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateMethodWithStatements(int count, bool isFixed)
    {
        var statements = Enumerable.Repeat(CreateIfStatement(isFixed), count);

        return $"class C\n{{\n    void M(bool a, int c)\n    {{\n{string.Concat(statements)}    }}\n}}\n";
    }

    /// <summary>
    /// Creates an <c>if</c> statement whose body has no braces, or the result of its fix
    /// </summary>
    /// <param name="isFixed">Whether the body has braces</param>
    /// <returns>The statement, with LF line endings</returns>
    private static string CreateIfStatement(bool isFixed)
    {
        return isFixed
                   ? "        if (a)\n        {\n            c--;\n        }\n"
                   : "        if (a)\n            c--;\n";
    }

    /// <summary>
    /// Applies Fix All to every diagnostic of the input in the scope of the document, and returns the text of the changed
    /// document
    /// </summary>
    /// <typeparam name="TCodeFix">Type of the code fix</typeparam>
    /// <param name="document">Document</param>
    /// <param name="diagnostics">Diagnostics of the document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The text of the changed document</returns>
    private static async Task<string> ApplyFixAllAsync<TCodeFix>(Document document,
                                                                 ImmutableArray<Diagnostic> diagnostics,
                                                                 CancellationToken cancellationToken)
        where TCodeFix : CodeFixProvider, new()
    {
        var codeFixProvider = new TCodeFix();
        var action = await codeFixProvider.GetFixAllProvider().GetFixAsync(new FixAllContext(document,
                                                                                             codeFixProvider,
                                                                                             FixAllScope.Document,
                                                                                             typeof(TCodeFix).Name,
                                                                                             codeFixProvider.FixableDiagnosticIds,
                                                                                             new FixedDiagnosticProvider(document, diagnostics),
                                                                                             cancellationToken));

        Assert.IsNotNull(action, "The Fix All must be offered.");

        var operations = await action.GetOperationsAsync(cancellationToken);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .GetDocument(document.Id);

        Assert.IsNotNull(changedDocument, "The Fix All must keep the document.");

        return (await changedDocument.GetTextAsync(cancellationToken)).ToString();
    }

    /// <summary>
    /// Asserts for each line ending that Fix All corrects every diagnostic of the input and that applying it costs time in
    /// proportion to their number
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <typeparam name="TCodeFix">Type of the code fix</typeparam>
    /// <typeparam name="TNode">Type of the node that holds one diagnostic</typeparam>
    /// <param name="createSource">Creates a source with the given number of diagnostics, or the result of Fix All on it, with LF line endings</param>
    /// <param name="getLocation">Gets the location of the diagnostic of a node</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFixAllGrowsLinearlyAsync<TAnalyzer, TCodeFix, TNode>(Func<int, bool, string> createSource,
                                                                                  Func<TNode, Location> getLocation)
        where TAnalyzer : DiagnosticAnalyzer, new()
        where TCodeFix : CodeFixProvider, new()
        where TNode : SyntaxNode
    {
        const int largeCount = FixAllBaseCount * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("Cost", LanguageNames.CSharp);
                var applyToBase = await PrepareAsync(project, FixAllBaseCount, endOfLine);
                var applyToLarge = await PrepareAsync(project, largeCount, endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Fix All for {FixAllBaseCount} and {largeCount} diagnostics under {endingName} line endings must take time in proportion to their number",
                                                                  "Fix All",
                                                                  new LinearCostLimits(MaximumCostRatio,
                                                                                       FixAllMaximumRounds,
                                                                                       FixAllRepetitions,
                                                                                       true),
                                                                  applyToBase,
                                                                  applyToLarge);
            }
        }

        // Creates a document and its diagnostics, and returns the operation that applies Fix All to it and asserts the result
        async Task<Func<Task>> PrepareAsync(Project project, int count, string endOfLine)
        {
            var document = project.AddDocument("Test.cs", SourceText.From(createSource(count, false).Replace("\n", endOfLine)));
            var expected = createSource(count, true).Replace("\n", endOfLine);
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            Assert.IsNotNull(root, "The document must have a syntax root.");

            var descriptor = new TAnalyzer().SupportedDiagnostics[0];
            var diagnostics = root.DescendantNodes()
                                  .OfType<TNode>()
                                  .Select(node => Diagnostic.Create(descriptor, getLocation(node)))
                                  .ToImmutableArray();

            Assert.HasCount(count, diagnostics, "The input must hold the given number of diagnostics.");

            return async () => Assert.AreEqual(expected, await ApplyFixAllAsync<TCodeFix>(document, diagnostics, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Asserts for each line ending that the analyzer reports nothing on the statement and that the calls the analyzer driver makes
    /// cost time in proportion to the size. Only these calls are measured, because the driver's own time grows with the nesting depth of
    /// each node, and nothing is reported, because a call cannot report once the driver has finished
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <param name="createStatement">Creates a statement with the given number of nested constructs, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertAnalysisGrowsLinearlyAsync<TAnalyzer>(Func<int, string> createStatement)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);
            var baseCalls = await RecordAnalysisAsync<TAnalyzer>(createStatement(BaseSize).Replace("\n", endOfLine));
            var largeCalls = await RecordAnalysisAsync<TAnalyzer>(createStatement(largeSize).Replace("\n", endOfLine));

            await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                              endingName,
                                                              $"Analyzing {BaseSize} and {largeSize} nested constructs under {endingName} line endings must take time in proportion to their number",
                                                              "analysis",
                                                              new LinearCostLimits(MaximumCostRatio, MaximumRounds, Repetitions, true),
                                                              () => ReplayAsync(baseCalls),
                                                              () => ReplayAsync(largeCalls));
        }

        static Task ReplayAsync(SyntaxNodeActionRecorder<TAnalyzer> calls)
        {
            calls.Replay();

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Runs the analyzer on the statement, asserts that it reports nothing, and returns the calls the analyzer driver made
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <param name="statement">The statement</param>
    /// <returns>The recorded calls</returns>
    private async Task<SyntaxNodeActionRecorder<TAnalyzer>> RecordAnalysisAsync<TAnalyzer>(string statement)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var syntaxTree = Parse(statement);
        var compilation = CSharpCompilation.Create("Cost", [syntaxTree]);
        var recorder = new SyntaxNodeActionRecorder<TAnalyzer>();
        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    ImmutableArray.Create<DiagnosticAnalyzer>(recorder),
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));
        var diagnostics = await compilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(syntaxTree),
                                                                                             null,
                                                                                             TestContext.CancellationToken);

        Assert.IsEmpty(diagnostics, "A construct on a line of its own must not be reported.");
        Assert.AreNotEqual(0, recorder.CallCount, "The analyzer must be called for the file.");

        return recorder;
    }

    /// <summary>
    /// Asserts for each line ending that the fix is offered for one diagnostic and that registering it costs time in proportion to the size
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <typeparam name="TCodeFix">Type of the code fix</typeparam>
    /// <param name="createStatement">Creates a statement with the given number of nested constructs, with LF line endings</param>
    /// <param name="getLocation">Gets the location of the diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertRegistrationGrowsLinearlyAsync<TAnalyzer, TCodeFix>(Func<int, string> createStatement,
                                                                                 Func<SyntaxNode, Location> getLocation)
        where TAnalyzer : DiagnosticAnalyzer, new()
        where TCodeFix : CodeFixProvider, new()
    {
        const int largeSize = BaseSize * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("Cost", LanguageNames.CSharp);
                var baseInput = await CreateInputAsync<TAnalyzer>(project, createStatement(BaseSize).Replace("\n", endOfLine), getLocation);
                var largeInput = await CreateInputAsync<TAnalyzer>(project, createStatement(largeSize).Replace("\n", endOfLine), getLocation);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering one fix among {BaseSize} and {largeSize} nested constructs under {endingName} line endings must take time in proportion to their number",
                                                                  "registration",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, Repetitions, true),
                                                                  () => RegisterAsync<TCodeFix>(baseInput.Document, baseInput.Diagnostic),
                                                                  () => RegisterAsync<TCodeFix>(largeInput.Document, largeInput.Diagnostic));
            }
        }
    }

    /// <summary>
    /// Creates a document that holds the statement, and the diagnostic the fix is registered for
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="statement">The statement</param>
    /// <param name="getLocation">Gets the location of the diagnostic</param>
    /// <returns>The document and the diagnostic</returns>
    private async Task<(Document Document, Diagnostic Diagnostic)> CreateInputAsync<TAnalyzer>(Project project,
                                                                                               string statement,
                                                                                               Func<SyntaxNode, Location> getLocation)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var syntaxTree = Parse(statement);
        var document = project.AddDocument("Test.cs", await syntaxTree.GetRootAsync(TestContext.CancellationToken));
        var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

        Assert.IsNotNull(root, "The document must have a syntax root.");

        // The text is created once, so a registration does not pay for it
        await document.GetTextAsync(TestContext.CancellationToken);

        return (document, Diagnostic.Create(new TAnalyzer().SupportedDiagnostics[0], getLocation(root)));
    }

    /// <summary>
    /// Parses a class that holds the statement on a thread with a large stack, since Roslyn's parser recurses once per nesting level, and
    /// asserts that it parses without a syntax error
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <returns>The syntax tree</returns>
    private SyntaxTree Parse(string statement)
    {
        var text = $"class C {{ void M(bool a, int c)\n{{\n{statement}\n}} }}";
        SyntaxTree syntaxTree = null;

        var parser = new Thread(() => syntaxTree = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken),
                                ParserStackSize);

        parser.Start();
        parser.Join();

        Assert.IsNotNull(syntaxTree, "The input must be parsed.");
        Assert.IsEmpty(syntaxTree.GetDiagnostics(TestContext.CancellationToken), "The input must parse without a syntax error.");

        return syntaxTree;
    }

    /// <summary>
    /// Registers the fix of a diagnostic and asserts that it is offered
    /// </summary>
    /// <typeparam name="TCodeFix">Type of the code fix</typeparam>
    /// <param name="document">Document</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task RegisterAsync<TCodeFix>(Document document, Diagnostic diagnostic)
        where TCodeFix : CodeFixProvider, new()
    {
        var actions = new List<CodeAction>();

        await new TCodeFix().RegisterCodeFixesAsync(new CodeFixContext(document,
                                                                       diagnostic,
                                                                       (action, _) => actions.Add(action),
                                                                       TestContext.CancellationToken));

        Assert.HasCount(1, actions, "The fix must be offered.");
    }

    #endregion // Methods
}