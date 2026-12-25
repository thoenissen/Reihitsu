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
using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Rules.Naming;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Regression tests for the cost of the check that withholds every code fix that would change a line on which a comment stands
/// that RH5104 reports. The check looks at every such comment of the document and at every line the fix changes, so a check that
/// looks up each comment or line from the start of the document costs the square of their number. The tests parse a document
/// and register a fix for it, with a base number of lines and with eight times as many, and compare the time it takes; the
/// comparison is a ratio, never an absolute budget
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
    /// The number of lines in the base input
    /// </summary>
    private const int BaseLineCount = 250;

    /// <summary>
    /// The number of registrations of the large input in one sample
    /// </summary>
    private const int LargeRepetitions = 1;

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
                                                   (lineCount, endOfLine) => CreateStatementSource(lineCount, "a++; b++; // both", endOfLine),
                                                   new RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider(),
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes().OfType<ExpressionStatementSyntax>().Last().GetLocation(),
                                                   0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a rename that changes many lines without a comment, between as many lines of code with one, is offered and is
    /// registered at a cost in proportion to the number of those lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task RegisteringARenameGrowsLinearlyWithTheChangedLines()
    {
        await VerifyRegistrationGrowsLinearlyAsync("uses of a renamed local",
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
    /// a comment behind them that do not
    /// </summary>
    /// <param name="lineCount">The number of uses</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateRenameSource(int lineCount, string endOfLine)
    {
        var lines = Enumerable.Range(0, lineCount)
                              .SelectMany(index => new[] { $"        Total += {index};", $"        a += {index}; // {index}" })
                              .Prepend("        var Total = 0;")
                              .Prepend("    {")
                              .Prepend("    void M(int a)")
                              .Prepend("{")
                              .Prepend("class C")
                              .Concat(["    }", "}", string.Empty]);

        return string.Join(endOfLine, lines);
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
        var descriptor = new DiagnosticDescriptor(diagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document,
                                         Diagnostic.Create(descriptor, findLocation(root)),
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
    /// <param name="createSource">Creates the source for a number of lines and a line ending</param>
    /// <param name="codeFixProvider">The provider under test</param>
    /// <param name="diagnosticId">The ID of the diagnostic</param>
    /// <param name="findLocation">Finds the location of the diagnostic</param>
    /// <param name="expectedActionCount">The number of actions the provider registers</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyRegistrationGrowsLinearlyAsync(string lineName,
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
                var project = workspace.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(),
                                                                      VersionStamp.Create(),
                                                                      "Comments",
                                                                      "Comments",
                                                                      LanguageNames.CSharp,
                                                                      metadataReferences: HostMetadataReferences.Create()));
                var baseSource = createSource(BaseLineCount, endOfLine);
                var largeSource = createSource(BaseLineCount * LinearCostVerifier.GrowthFactor, endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix in a document with {BaseLineCount} and {BaseLineCount * LinearCostVerifier.GrowthFactor} {lineName} under {endingName} line endings must take time in proportion to the number of lines",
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