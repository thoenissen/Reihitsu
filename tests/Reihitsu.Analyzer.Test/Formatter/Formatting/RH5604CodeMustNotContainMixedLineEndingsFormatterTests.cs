using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter;

using PhaseStabilityCheck = Reihitsu.Formatter.Test.Helpers.PhaseStabilityCheck;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5604CodeMustNotContainMixedLineEndingsAnalyzer"/>
/// </summary>
[TestClass]
public class RH5604CodeMustNotContainMixedLineEndingsFormatterTests : FormatterTestsBase<RH5604CodeMustNotContainMixedLineEndingsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter normalizes mixed line endings to the predominant style
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        var alternativeLineEnding = Environment.NewLine == "\r\n"
                                        ? "\n"
                                        : "\r\n";

        var input = $"internal class Example{Environment.NewLine}{{{alternativeLineEnding}    internal int Value => 42;{Environment.NewLine}}}";
        var fixedData = $"internal class Example{Environment.NewLine}{{{Environment.NewLine}    internal int Value => 42;{Environment.NewLine}}}";

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, 2, 1, 3, 1, MessageFormat));
    }

    /// <summary>
    /// Verifies XML CRLF normalizes to predominant LF and formatter entry points remain stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterNormalizesXmlCrLfToPredominantLfAndIsIdempotent()
    {
        const string input = "/// <summary>\r\n"
                             + "/// Documentation.\n"
                             + "/// </summary>\n"
                             + "internal class Example\n"
                             + "{\n"
                             + "    internal int Value => 42;\n"
                             + "}";
        const string expected = "/// <summary>\n"
                                + "/// Documentation.\n"
                                + "/// </summary>\n"
                                + "internal class Example\n"
                                + "{\n"
                                + "    internal int Value => 42;\n"
                                + "}";

        await VerifyFormatterEntryPointsAndIdempotency(input, expected);
    }

    /// <summary>
    /// Verifies XML LF normalizes to predominant CRLF and formatter entry points remain stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterNormalizesXmlLfToPredominantCrLfAndIsIdempotent()
    {
        const string input = "/// <summary>\n"
                             + "/// Documentation.\r\n"
                             + "/// </summary>\r\n"
                             + "internal class Example\r\n"
                             + "{\r\n"
                             + "    internal int Value => 42;\r\n"
                             + "}";
        const string expected = "/// <summary>\r\n"
                                + "/// Documentation.\r\n"
                                + "/// </summary>\r\n"
                                + "internal class Example\r\n"
                                + "{\r\n"
                                + "    internal int Value => 42;\r\n"
                                + "}";

        await VerifyFormatterEntryPointsAndIdempotency(input, expected);
    }

    /// <summary>
    /// Verifies that a verbatim-string interior keeps its own, non-predominant line ending when the formatter
    /// normalizes a real violation elsewhere in the same, genuinely mixed file, and that the formatter writes the
    /// predominant line ending into a comment interior and a disabled-text interior, which the rule does not report,
    /// under both an LF-predominant and a CRLF-predominant file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-EOL-004")]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-EOL-006")]
    public async Task VerifyOnlyTheLiteralInteriorSurvivesNormalizationInAGenuinelyMixedFile()
    {
        const string lfPredominantInput = "internal class Example\n"
                                          + "{\n"
                                          + "    /* comment\r\n"
                                          + "       line2 */\n"
                                          + "    internal int Value = 1;\r\n"
                                          + "    internal string Raw = @\"line1\r\nline2\";\n"
                                          + "#if false\n"
                                          + "    internal int Disabled = 1;\r\n"
                                          + "#endif\n"
                                          + "}";
        const string lfPredominantExpected = "internal class Example\n"
                                             + "{\n"
                                             + "    /* comment\n"
                                             + "       line2 */\n"
                                             + "    internal int Value = 1;\n"
                                             + "    internal string Raw = @\"line1\r\nline2\";\n"
                                             + "#if false\n"
                                             + "    internal int Disabled = 1;\n"
                                             + "#endif\n"
                                             + "}";
        const string crlfPredominantInput = "internal class Example\r\n"
                                            + "{\r\n"
                                            + "    /* comment\n"
                                            + "       line2 */\r\n"
                                            + "    internal int Value = 1;\n"
                                            + "    internal string Raw = @\"line1\nline2\";\r\n"
                                            + "#if false\r\n"
                                            + "    internal int Disabled = 1;\n"
                                            + "#endif\r\n"
                                            + "}";
        const string crlfPredominantExpected = "internal class Example\r\n"
                                               + "{\r\n"
                                               + "    /* comment\r\n"
                                               + "       line2 */\r\n"
                                               + "    internal int Value = 1;\r\n"
                                               + "    internal string Raw = @\"line1\nline2\";\r\n"
                                               + "#if false\r\n"
                                               + "    internal int Disabled = 1;\r\n"
                                               + "#endif\r\n"
                                               + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(lfPredominantInput,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     ExpectedDiagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, 5, 1, 6, 1, MessageFormat));
        await AssertLiteralInteriorSurvivesNormalization(lfPredominantInput, lfPredominantExpected);

        await Verify(crlfPredominantInput,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     ExpectedDiagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, 5, 1, 6, 1, MessageFormat));
        await AssertLiteralInteriorSurvivesNormalization(crlfPredominantInput, crlfPredominantExpected);
    }

    /// <summary>
    /// Verifies that the formatter and the rule agree on a file in which only the directive lines in a string of another build end
    /// in another line break: nothing is reported, and nothing is changed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-007")]
    [Requirement("FMT-EOL-002")]
    [Requirement("FMT-PIPE-044")]
    public async Task VerifyFormatterKeepsTheLineBreaksOfDirectiveLinesInsideAStringOfAnotherBuild()
    {
        const string testData = """
                                class C
                                {
                                #if NEVER
                                    string _s = @"¶
                                #pragma warning disable X¶
                                #pragma warning restore X¶
                                #nullable enable¶
                                #nullable disable¶
                                #region A¶
                                #endregion // A¶
                                ";
                                #endif
                                    int _a;
                                }
                                """;

        var otherEndOfLine = Environment.NewLine == "\n" ? "\r\n" : "\n";

        await VerifyFormatter(testData.ReplaceLineEndings()
                                      .Replace($"¶{Environment.NewLine}", otherEndOfLine));
    }

    /// <summary>
    /// Formats the given input and asserts that it matches the expected output on both the first and a
    /// second formatting pass
    /// </summary>
    /// <param name="input">Mixed-line-ending input</param>
    /// <param name="expected">Expected normalized output</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertLiteralInteriorSurvivesNormalization(string input, string expected)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(input, cancellationToken: CancellationToken.None);
        var firstTree = ReihitsuFormatter.FormatSyntaxTree(syntaxTree, cancellationToken: CancellationToken.None).Output;
        var firstTreeText = (await firstTree.GetRootAsync(CancellationToken.None)).ToFullString();

        Assert.AreEqual(expected, firstTreeText);

        var secondTree = ReihitsuFormatter.FormatSyntaxTree(firstTree, cancellationToken: CancellationToken.None).Output;

        Assert.AreEqual(firstTreeText, (await secondTree.GetRootAsync(CancellationToken.None)).ToFullString());

        PhaseStabilityCheck.AssertNoPhaseChanges(firstTree);
    }

    /// <summary>
    /// Verifies syntax-tree and detached-node formatting normalize mixed input, and document-scoped formatting remains stable
    /// </summary>
    /// <param name="input">Mixed-line-ending input</param>
    /// <param name="expected">Expected normalized output</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFormatterEntryPointsAndIdempotency(string input, string expected)
    {
        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(input,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     ExpectedDiagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId,
                                        1,
                                        1,
                                        2,
                                        1,
                                        MessageFormat));

        var syntaxTree = CSharpSyntaxTree.ParseText(input, cancellationToken: CancellationToken.None);
        var firstTree = ReihitsuFormatter.FormatSyntaxTree(syntaxTree, cancellationToken: CancellationToken.None).Output;
        var firstTreeText = (await firstTree.GetRootAsync(CancellationToken.None)).ToFullString();

        Assert.AreEqual(expected, firstTreeText);
        await Verify(firstTreeText);

        var secondTree = ReihitsuFormatter.FormatSyntaxTree(firstTree, cancellationToken: CancellationToken.None).Output;

        Assert.AreEqual(firstTreeText, (await secondTree.GetRootAsync(CancellationToken.None)).ToFullString());

        PhaseStabilityCheck.AssertNoPhaseChanges(firstTree);

        var root = await CSharpSyntaxTree.ParseText(input, cancellationToken: CancellationToken.None).GetRootAsync(CancellationToken.None);
        var firstNodeText = ReihitsuFormatter.FormatNode(root, cancellationToken: CancellationToken.None).Output.ToFullString();
        var secondNode = await CSharpSyntaxTree.ParseText(firstNodeText, cancellationToken: CancellationToken.None)
                                               .GetRootAsync(CancellationToken.None);

        Assert.AreEqual(expected, firstNodeText);
        Assert.AreEqual(firstNodeText, ReihitsuFormatter.FormatNode(secondNode, cancellationToken: CancellationToken.None).Output.ToFullString());

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                   .WithParseOptions(CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.Parse));

            // Document-scoped formatting must remain stable after the mixed input has converged.
            var document = project.AddDocument("Test.cs", SourceText.From(expected));
            var documentRoot = await document.GetSyntaxRootAsync(CancellationToken.None);

            Assert.IsNotNull(documentRoot);

            var firstDocument = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                   documentRoot,
                                                                                   cancellationToken: CancellationToken.None)).Output;
            var firstDocumentText = (await firstDocument.GetTextAsync(CancellationToken.None)).ToString();
            var firstDocumentRoot = await firstDocument.GetSyntaxRootAsync(CancellationToken.None);

            Assert.AreEqual(expected, firstDocumentText);
            Assert.IsNotNull(firstDocumentRoot);

            var secondDocument = (await ReihitsuFormatter.FormatNodeInDocumentAsync(firstDocument,
                                                                                    firstDocumentRoot,
                                                                                    cancellationToken: CancellationToken.None)).Output;

            Assert.AreEqual(firstDocumentText, (await secondDocument.GetTextAsync(CancellationToken.None)).ToString());
        }
    }

    #endregion // Tests
}