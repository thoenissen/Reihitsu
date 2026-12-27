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

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Regression tests for the cost of the check that withholds every code fix in a document that holds a tab RH5601 reports, using
/// <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider"/> as the concrete provider under test. Every comment line in
/// front of a member is trivia of one token, so a check that looks up each tab from the start of that trivia costs the square of
/// the number of tabs. The tests parse a document and register the fix for it, with a base number of comment lines that hold
/// tabs and with eight times as many, and compare the time it takes, and the analyzer of RH5601 is measured alike; the comparison is a ratio, never an absolute budget
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class ReportedTabCheckCostTests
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
    /// The number of comment lines in front of the member in the base input
    /// </summary>
    private const int BaseLineCount = 1000;

    /// <summary>
    /// The number of registrations of the large input in one sample
    /// </summary>
    private const int LargeRepetitions = 4;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix is offered below comment lines that hold tabs, and is registered at a cost in proportion to the
    /// number of those tabs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixGrowsLinearlyWithTheTabsInComments()
    {
        await VerifyRegistrationGrowsLinearlyAsync("    //\tx\ty", "    ", 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a tab RH5601 reports below comment lines that hold tabs, and that the check costs time
    /// in proportion to the number of those tabs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task WithholdingTheFixGrowsLinearlyWithTheTabsInComments()
    {
        await VerifyRegistrationGrowsLinearlyAsync("    //\tx\ty", "\t", 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the fix is offered below one long <c>///</c> comment whose lines hold tabs in their text, and is registered at
    /// a cost in proportion to the number of those tabs. All lines of the comment are one trivia
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task RegisteringTheFixGrowsLinearlyWithTheTabsInTheLinesOfOneDocumentationComment()
    {
        await VerifyRegistrationGrowsLinearlyAsync("    ///\tx\ty", "    ", 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a tab RH5601 reports below one long <c>///</c> comment whose lines hold tabs in their
    /// text, and that the check costs time in proportion to the number of those tabs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task WithholdingTheFixGrowsLinearlyWithTheTabsInTheLinesOfOneDocumentationComment()
    {
        await VerifyRegistrationGrowsLinearlyAsync("    ///\tx\ty", "\t", 0).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that the analyzer reports the tab in front of every line of one long <c>///</c> comment at a cost in proportion to
    /// the number of those lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ReportingTheTabsInFrontOfTheLinesOfOneDocumentationCommentGrowsLinearly()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5601UseTabsCorrectlyAnalyzer>(TestContext,
                                                                                                    DocumentationMode.Parse,
                                                                                                    BaseLineCount,
                                                                                                    static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("\t/// x\n", size)}    int _x;\n}}\n",
                                                                                                    static size => size)
                                  .ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a type with a method that holds two statements on one line, and below it a field with the given
    /// number of comment lines in front of it, each of which holds two tabs
    /// </summary>
    /// <param name="lineCount">The number of comment lines</param>
    /// <param name="commentLine">The text of every comment line</param>
    /// <param name="memberIndentation">The whitespace in front of the field</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateSource(int lineCount, string commentLine, string memberIndentation, string endOfLine)
    {
        var builder = new StringBuilder();

        builder.Append("class C")
               .Append(endOfLine)
               .Append('{')
               .Append(endOfLine)
               .Append("    void M(int a, int b)")
               .Append(endOfLine)
               .Append("    {")
               .Append(endOfLine)
               .Append("        a++; b++;")
               .Append(endOfLine)
               .Append("    }")
               .Append(endOfLine)
               .Append(endOfLine);

        for (var lineIndex = 0; lineIndex < lineCount; lineIndex++)
        {
            builder.Append(commentLine).Append(endOfLine);
        }

        builder.Append(memberIndentation)
               .Append("int _x;")
               .Append(endOfLine)
               .Append('}')
               .Append(endOfLine);

        return builder.ToString();
    }

    /// <summary>
    /// Parses the source as a new document, so that no result of an earlier registration can be reused, registers the fix for
    /// the second statement of its method, and returns the registered actions
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="source">The source</param>
    /// <returns>The registered actions</returns>
    private static async Task<List<CodeAction>> RegisterAsync(Project project, string source)
    {
        var document = project.AddDocument("Test.cs", SourceText.From(source));
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var statement = root.DescendantNodes()
                            .OfType<ExpressionStatementSyntax>()
                            .Last();
        var descriptor = new DiagnosticDescriptor(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document,
                                         Diagnostic.Create(descriptor, statement.GetLocation()),
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await new RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider().RegisterCodeFixesAsync(context).ConfigureAwait(false);

        return actions;
    }

    /// <summary>
    /// Verifies the number of actions registered for the base and the large input, and that registering them costs time in
    /// proportion to the number of comment lines, under both line endings
    /// </summary>
    /// <param name="commentLine">The text of every comment line</param>
    /// <param name="memberIndentation">The whitespace in front of the member below the comment lines</param>
    /// <param name="expectedActionCount">The number of actions the provider registers</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyRegistrationGrowsLinearlyAsync(string commentLine, string memberIndentation, int expectedActionCount)
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(),
                                                                      VersionStamp.Create(),
                                                                      "Tabs",
                                                                      "Tabs",
                                                                      LanguageNames.CSharp,
                                                                      metadataReferences: HostMetadataReferences.Create()));
                var baseSource = CreateSource(BaseLineCount, commentLine, memberIndentation, endOfLine);
                var largeSource = CreateSource(BaseLineCount * LinearCostVerifier.GrowthFactor, commentLine, memberIndentation, endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix below {BaseLineCount} and {BaseLineCount * LinearCostVerifier.GrowthFactor} comment lines that hold tabs under {endingName} line endings must take time in proportion to the number of lines",
                                                                  "registration",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, LargeRepetitions, true),
                                                                  async () => Assert.HasCount(expectedActionCount,
                                                                                              await RegisterAsync(project,
                                                                                                                  baseSource).ConfigureAwait(false)),
                                                                  async () => Assert.HasCount(expectedActionCount,
                                                                                              await RegisterAsync(project,
                                                                                                                  largeSource).ConfigureAwait(false)))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Methods
}