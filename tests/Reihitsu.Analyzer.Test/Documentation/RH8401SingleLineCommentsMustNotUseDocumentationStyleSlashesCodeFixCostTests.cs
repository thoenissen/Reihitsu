using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for the time <see cref="RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider"/> takes
/// to offer the fix of every diagnostic of a document with many directives, by the measuring policy of
/// <see cref="LinearCostVerifier"/>. Fix All registers the fix once per diagnostic, so a walk over the directives in each
/// registration costs the square of the size. Each run parses a document of its own, so an answer kept for a tree does not
/// hide what the first registration costs, and parsing counts
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixCostTests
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
    private const int MaximumRounds = 5;

    /// <summary>
    /// The number of methods of the base input, each in a region and with one reported remark
    /// </summary>
    private const int BaseCount = 250;

    /// <summary>
    /// The number of methods of each class. Roslyn searches the members of one class for a position, so one class with every
    /// method would add a cost that does not come from the fix
    /// </summary>
    private const int MethodsPerClass = 25;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix of every remark in a document with as many regions as remarks is offered at a cost in proportion to
    /// their number, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task OfferingTheFixOfEveryRemarkGrowsLinearlyWithTheNumberOfRemarksAndDirectives()
    {
        const int largeCount = BaseCount * LinearCostVerifier.GrowthFactor;

        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var endingName = LinearCostVerifier.GetLineEndingName(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("Test", LanguageNames.CSharp);
                var baseSource = CreateSource(BaseCount, endOfLine);
                var largeSource = CreateSource(largeCount, endOfLine);

                await LinearCostVerifier.AssertGrowsLinearlyAsync(TestContext,
                                                                  endingName,
                                                                  $"Registering the fix of each of {BaseCount} and {largeCount} remarks under {endingName} line endings must take time in proportion to their number",
                                                                  "document",
                                                                  new LinearCostLimits(MaximumCostRatio, MaximumRounds, 1, true),
                                                                  () => VerifyEveryFixIsOfferedAsync(project, baseSource, BaseCount),
                                                                  () => VerifyEveryFixIsOfferedAsync(project, largeSource, largeCount))
                                        .ConfigureAwait(false);
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the source of classes with methods that each stand in a region and hold one remark
    /// </summary>
    /// <param name="count">The number of methods</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source</returns>
    private static string CreateSource(int count, string endOfLine)
    {
        var methods = AnalysisCostVerifier.Repeat("#region R\nvoid M()\n{\n/// Remark\nM();\n}\n#endregion\n", MethodsPerClass);

        return AnalysisCostVerifier.Repeat($"class C\n{{\n{methods}}}\n", count / MethodsPerClass).Replace("\n", endOfLine);
    }

    /// <summary>
    /// Registers the fix of every remark in a document of its own, one diagnostic at a time as Fix All does, and verifies that
    /// one code action is offered for each
    /// </summary>
    /// <param name="project">Project that hosts the document</param>
    /// <param name="source">Source</param>
    /// <param name="count">The number of remarks in the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEveryFixIsOfferedAsync(Project project, string source, int count)
    {
        var descriptor = new DiagnosticDescriptor(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Category",
                                                  DiagnosticSeverity.Warning,
                                                  true);
        var codeFixProvider = new RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider();
        var document = project.AddDocument("Test.cs", SourceText.From(source));
        var tree = await document.GetSyntaxTreeAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var actions = new List<CodeAction>();
        var registrationCount = 0;

        for (var position = source.IndexOf("///", StringComparison.Ordinal);
             position >= 0;
             position = source.IndexOf("///", position + 3, StringComparison.Ordinal))
        {
            var context = new CodeFixContext(document,
                                             Diagnostic.Create(descriptor, Location.Create(tree, new TextSpan(position, 3))),
                                             (action, _) => actions.Add(action),
                                             CancellationToken.None);

            await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

            registrationCount++;

            Assert.HasCount(registrationCount, actions, "One code fix must be offered for each remark.");
        }

        Assert.AreEqual(count, registrationCount, "Number of remarks.");
    }

    #endregion // Methods
}