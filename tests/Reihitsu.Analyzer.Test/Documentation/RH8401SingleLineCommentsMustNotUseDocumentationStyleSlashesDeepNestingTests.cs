using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Regression tests for <see cref="RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider"/> in a document
/// with a deep expression: deciding whether the fix is offered does not exhaust a small stack, wherever a directive stands.
/// Each registration runs in a child process (<see cref="CodeFixRegistrationProcess"/>), so an overflow fails its test alone
/// </summary>
[TestClass]
public class RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesDeepNestingTests
{
    #region Constants

    /// <summary>
    /// The number of operands or calls, each of which nests the ones in front of it one level deeper. The parser reads them
    /// without an error, and one stack frame per level needs several times the stack of the child process
    /// </summary>
    private const int Depth = 10_000;

    /// <summary>
    /// A conditional group that gives the first operand of a string concatenation
    /// </summary>
    private const string ConditionalOperand = "\n#if DEBUG\n\"debug\"\n#else\n\"release\"\n#endif\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix of a remark is offered in front of a deep expression, without a directive and with one at the
    /// deepest level
    /// </summary>
    /// <param name="innermost">The deepest expression, with the directives in front of it</param>
    /// <param name="level">The text of each further level</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("1", " + 1\n", DisplayName = "Operator chain without a directive")]
    [DataRow(ConditionalOperand, "+ \"text\"\n", DisplayName = "Operator chain behind a conditional group")]
    [DataRow("\n#pragma warning disable CS0618\n1", " + 1\n", DisplayName = "Operator chain behind a #pragma")]
    [DataRow("\n#pragma warning disable CS0618\nthis", ".N()\n", DisplayName = "Call chain behind a #pragma")]
    public async Task VerifyFixIsOfferedInADocumentWithADeepExpression(string innermost, string level)
    {
        await VerifyOfferedActionsAsync("/// Remark", innermost, level, 1).ConfigureAwait(false);
    }

    /// <summary>
    /// Verifies that a conditional directive at the deepest level of an expression is found, so that the fix of a comment with
    /// XML is withheld
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-009")]
    public async Task VerifyConditionalDirectiveInADeepExpressionWithholdsTheFixOfACommentWithXml()
    {
        await VerifyOfferedActionsAsync("/// <c>x</c>", ConditionalOperand, "+ \"text\"\n", 0).ConfigureAwait(false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Registers the fix of a comment in front of a statement with a deep expression and verifies that the registration ends
    /// and how many code actions it offers
    /// </summary>
    /// <param name="comment">The comment</param>
    /// <param name="innermost">The deepest expression, with the directives in front of it</param>
    /// <param name="level">The text of each further level</param>
    /// <param name="expectedActionCount">Expected number of code actions</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyOfferedActionsAsync(string comment, string innermost, string level, int expectedActionCount)
    {
        var source = $"class C\n{{\nobject M()\n{{\n{comment}\nvar x = {innermost}{AnalysisCostVerifier.Repeat(level, Depth)};\n\nreturn x;\n}}\n}}\n";
        var diagnosticSpan = new TextSpan(source.IndexOf("///", StringComparison.Ordinal), 3);

        var (exitCode, output, error) = await CodeFixRegistrationProcess.RunAsync<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId,
                                                                                                                                                              source,
                                                                                                                                                              diagnosticSpan,
                                                                                                                                                              TestContext.CancellationToken)
                                                                        .ConfigureAwait(false);

        Assert.AreEqual(0, exitCode, $"Registering the fix must not end its process: {error}");
        Assert.AreEqual($"{expectedActionCount}", output, "Number of code fixes offered.");
    }

    #endregion // Methods
}