using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Regression tests for the time <see cref="RH3201CommentsMustContainTextCodeFixProvider"/> takes to decide whether it offers the fix of
/// one empty comment above a directive, along the number of comments and directives in the document and along the depth of an expression
/// in it. The host registers the fix once per diagnostic, so a check that costs more than one pass over the document makes the fixes of a
/// long document unusable. The comparison is a ratio, never an absolute budget. Each run parses its document, so parsing counts
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH3201CommentsMustContainTextCodeFixCostTests
{
    #region Constants

    /// <summary>
    /// The largest accepted ratio between the cost of the large input and the cost of the base input
    /// </summary>
    private const double MaximumCostRatio = 20;

    /// <summary>
    /// The largest number of rounds; after <see cref="LinearCostVerifier.MinimumRounds"/>, the rounds stop once the time is within the
    /// bound
    /// </summary>
    private const int MaximumRounds = 9;

    /// <summary>
    /// The number of comments above a directive, or of operands, in the base input
    /// </summary>
    private const int BaseCount = 500;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix of the last of many empty comments that each keep a directive valid is withheld at a cost in proportion to
    /// their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    public async Task WithholdingTheFixGrowsLinearlyWithTheCommentsAboveDirectives()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => CreateSource("a++;\n\n/* b */ /// c\n//\n#pragma warning disable CS0618\n",
                                                                               size,
                                                                               string.Empty),
                                                   0);
    }

    /// <summary>
    /// Verifies that the fix of the last of many empty comments above a directive that is valid without them is offered at a cost in
    /// proportion to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    public async Task OfferingTheFixGrowsLinearlyWithTheCommentsAboveDirectives()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => CreateSource("a++;\n//\n#pragma warning disable CS0618\n", size, string.Empty),
                                                   1);
    }

    /// <summary>
    /// Verifies that the fix of an empty comment that keeps a directive valid is withheld next to a deep expression, at a cost in
    /// proportion to its depth and without exhausting the stack
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    public async Task WithholdingTheFixGrowsLinearlyWithTheDepthOfAnExpression()
    {
        await VerifyRegistrationGrowsLinearlyAsync(static size => CreateSource("+ 1\n",
                                                                               size,
                                                                               ";\n\n/* b */ /// c\n//\n#pragma warning disable CS0618\n",
                                                                               "a = 1\n"),
                                                   0);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of a method whose block repeats the given lines
    /// </summary>
    /// <param name="lines">Lines to repeat</param>
    /// <param name="count">Number of repetitions</param>
    /// <param name="linesBehind">Lines behind the repeated ones</param>
    /// <param name="linesInFront">Lines in front of the repeated ones</param>
    /// <returns>The source</returns>
    private static string CreateSource(string lines, int count, string linesBehind, string linesInFront = "")
    {
        return $"class C\n{{\nvoid M(int a)\n{{\n{linesInFront}{AnalysisCostVerifier.Repeat(lines, count)}{linesBehind}a--;\n}}\n}}";
    }

    /// <summary>
    /// Registers the fix of the last <c>//</c> line in a document of its own
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="source">Source</param>
    /// <param name="descriptor">Descriptor of the diagnostic</param>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>The number of code actions offered</returns>
    private static async Task<int> RegisterAsync(Project project, string source, DiagnosticDescriptor descriptor, string endOfLine)
    {
        var document = project.AddDocument("Test.cs", SourceText.From(source));
        var tree = await document.GetSyntaxTreeAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var commentStart = source.LastIndexOf($"{endOfLine}//{endOfLine}", StringComparison.Ordinal) + endOfLine.Length;
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document,
                                         Diagnostic.Create(descriptor, Location.Create(tree, new TextSpan(commentStart, 2))),
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await new RH3201CommentsMustContainTextCodeFixProvider().RegisterCodeFixesAsync(context).ConfigureAwait(false);

        return actions.Count;
    }

    /// <summary>
    /// Verifies the number of code actions offered for the last <c>//</c> line of the source, and that registering them takes time in
    /// proportion to the size of the source, under LF and CRLF
    /// </summary>
    /// <param name="createSource">Creates the source of the given size</param>
    /// <param name="expectedActionCount">Expected number of code actions</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyRegistrationGrowsLinearlyAsync(Func<int, string> createSource, int expectedActionCount)
    {
        var descriptor = new DiagnosticDescriptor(RH3201CommentsMustContainTextAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);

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
                var baseSource = createSource(BaseCount).Replace("\n", endOfLine);
                var largeSource = createSource(BaseCount * LinearCostVerifier.GrowthFactor).Replace("\n", endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix in a document of size {BaseCount} and {BaseCount * LinearCostVerifier.GrowthFactor} under {endingName} line endings must take time in proportion to the size",
                                                                  "registration",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                                  () => VerifyActionCountAsync(baseSource),
                                                                  () => VerifyActionCountAsync(largeSource))
                                        .ConfigureAwait(false);

                async Task VerifyActionCountAsync(string source)
                {
                    Assert.AreEqual(expectedActionCount,
                                    await RegisterAsync(project, source, descriptor, endOfLine).ConfigureAwait(false),
                                    "Number of code fixes offered.");
                }
            }
        }
    }

    #endregion // Methods
}