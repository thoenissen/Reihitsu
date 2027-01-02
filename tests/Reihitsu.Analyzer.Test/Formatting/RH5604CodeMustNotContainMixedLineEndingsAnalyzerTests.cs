using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5604CodeMustNotContainMixedLineEndingsAnalyzer"/>
/// </summary>
[TestClass]
public class RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests : BatchCodeFixTestsBase<RH5604CodeMustNotContainMixedLineEndingsAnalyzer, RH5604CodeMustNotContainMixedLineEndingsCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Placeholder for the one line break of a fixture that a test replaces with a foreign terminator
    /// </summary>
    private const string ForeignTerminatorPlaceholder = "¶";

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that mixed line endings are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-004")]
    [Requirement("RH5604-005")]
    public async Task VerifyMixedLineEndingsAreDetectedAndFixed()
    {
        const string testData = "internal class TestClass\r\n{\n    void Method()\r\n    {\r\n    }\r\n}";
        const string fixedData = "internal class TestClass\r\n{\r\n    void Method()\r\n    {\r\n    }\r\n}";

        await Verify(testData,
                     fixedData,
                     Diagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId).WithSpan(2, 1, 3, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that a mixed XML documentation line ending is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    public async Task VerifyMixedLineEndingsInsideXmlDocumentationAreDetectedAndFixed()
    {
        const string testData = "{|#0:/// <summary>\r\n|}"
                                + "/// Documentation.\n"
                                + "/// </summary>\n"
                                + "internal class TestClass\n"
                                + "{\n"
                                + "}";
        const string fixedData = "/// <summary>\n"
                                 + "/// Documentation.\n"
                                 + "/// </summary>\n"
                                 + "internal class TestClass\n"
                                 + "{\n"
                                 + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     fixedData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId).WithSpan(1, 1, 2, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that an LF XML documentation line ending is detected and fixed when CRLF is predominant
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    public async Task VerifyLfInsideXmlDocumentationIsDetectedWhenCrLfIsPredominant()
    {
        const string testData = "{|#0:/// <summary>\n|}"
                                + "/// Documentation.\r\n"
                                + "/// </summary>\r\n"
                                + "internal class TestClass\r\n"
                                + "{\r\n"
                                + "}";
        const string fixedData = "/// <summary>\r\n"
                                 + "/// Documentation.\r\n"
                                 + "/// </summary>\r\n"
                                 + "internal class TestClass\r\n"
                                 + "{\r\n"
                                 + "}";

        await Verify(testData,
                     fixedData,
                     Diagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId).WithSpan(1, 1, 2, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that a lone CR XML documentation line ending is normalized to predominant LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    public async Task VerifyLoneCarriageReturnInsideXmlDocumentationIsNormalizedToLf()
    {
        const string testData = "{|#0:/// <summary>\r|}"
                                + "/// Documentation.\n"
                                + "/// </summary>\n"
                                + "internal class TestClass\n"
                                + "{\n"
                                + "}";
        const string fixedData = "/// <summary>\n"
                                 + "/// Documentation.\n"
                                 + "/// </summary>\n"
                                 + "internal class TestClass\n"
                                 + "{\n"
                                 + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     fixedData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId).WithSpan(1, 1, 2, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that an XML and ordinary line-ending tie uses CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    public async Task VerifyCrLfWinsTieIncludingXmlDocumentationLineEnding()
    {
        const string testData = "{|#0:/// Documentation\n|}"
                                + "internal class TestClass { }\r\n";
        const string fixedData = "/// Documentation\r\n"
                                 + "internal class TestClass { }\r\n";

        await Verify(testData,
                     fixedData,
                     Diagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId).WithSpan(1, 1, 2, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that uniform XML documentation line endings do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-002")]
    public async Task VerifyNoDiagnosticsWhenOnlyXmlDocumentationLineEndingsAreUniform()
    {
        const string testData = "/// <summary>\n"
                                + "/// Documentation.\n"
                                + "/// </summary>\n"
                                + "internal class TestClass { }";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that LF-only files do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-002")]
    public async Task VerifyNoDiagnosticsWhenFileUsesLfOnly()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method()\n"
                                + "    {\n"
                                + "    }\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that CRLF-only files do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-002")]
    public async Task VerifyNoDiagnosticsWhenFileUsesCrLfOnly()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "    void Method()\r\n"
                                + "    {\r\n"
                                + "    }\r\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that CRLF line endings are detected when LF is predominant
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-004")]
    public async Task VerifyCrLfLineEndingsAreDetectedWhenLfIsPredominant()
    {
        const string testData = "{|#0:internal class TestClass\r\n|}"
                                + "{\n"
                                + "{|#1:    void Method()\r\n|}"
                                + "    {\n"
                                + "    }\n"
                                + "}";

        await Verify(testData, Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that LF line endings are detected when CRLF is predominant
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-004")]
    public async Task VerifyLfLineEndingsAreDetectedWhenCrLfIsPredominant()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{|#0:{\n|}"
                                + "    void Method()\r\n"
                                + "    {\r\n"
                                + "    }\r\n"
                                + "}";

        await Verify(testData, Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that CRLF is the predominant line ending on a tie when it is also the line ending encountered first,
    /// so the LF line is reported. <see cref="VerifyCrLfWinsTieWhenLfIsEncounteredFirst"/> separates the CRLF tie
    /// rule from a "first encountered wins" rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    public async Task VerifyCrLfWinsTieWhenItIsEncounteredFirst()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{|#0:{\n|}"
                                + "}";

        await Verify(testData, Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that CRLF is the predominant line ending on a tie even when LF is the line ending encountered first,
    /// so the first line is reported and the fix converts it to CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-004")]
    [Requirement("RH5604-005")]
    public async Task VerifyCrLfWinsTieWhenLfIsEncounteredFirst()
    {
        const string testData = "{|#0:internal class TestClass\n|}"
                                + "{\r\n"
                                + "}";
        const string fixedData = "internal class TestClass\r\n"
                                 + "{\r\n"
                                 + "}";

        await Verify(testData, fixedData, Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that line endings embedded in verbatim strings do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-003")]
    public async Task VerifyLineEndingsInsideVerbatimStringsDoNotProduceDiagnostics()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "    string Value = @\"line1\nline2\";\r\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that line endings embedded in raw strings do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-003")]
    public async Task VerifyLineEndingsInsideRawStringsDoNotProduceDiagnostics()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "    private const string Value = \"\"\"\n"
                                + "line1\n"
                                + "line2\n"
                                + "\"\"\";\r\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that line endings embedded in multi-line comments do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-006")]
    public async Task VerifyLineEndingsInsideMultiLineCommentsDoNotProduceDiagnostics()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "    /* line1\n"
                                + "    line2 */\r\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that documentation-shaped text and line endings in disabled text do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-006")]
    public async Task VerifyLineEndingsInsideDisabledTextDoNotProduceDiagnostics()
    {
        const string testData = "#if false\r\n"
                                + "/// <summary>\n"
                                + "/// Disabled documentation.\n"
                                + "/// </summary>\n"
                                + "internal class DisabledClass { }\n"
                                + "#endif\r\n"
                                + "internal class TestClass\r\n"
                                + "{\r\n"
                                + "    int _value;\r\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a mixed line ending inside a delimited (<c>/** ... */</c>) XML documentation comment is
    /// detected and fixed the same way a single-line (<c>///</c>) one already is, because Roslyn models both
    /// forms' newlines as <see cref="Microsoft.CodeAnalysis.CSharp.SyntaxKind.XmlTextLiteralNewLineToken"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    public async Task VerifyMixedLineEndingsInsideDelimitedXmlDocumentationAreDetectedAndFixed()
    {
        const string testData = "/** <summary>\n"
                                + "{|#0: * Documentation.\r\n|}"
                                + " * </summary> */\n"
                                + "internal class TestClass { }";
        const string fixedData = "/** <summary>\n"
                                 + " * Documentation.\n"
                                 + " * </summary> */\n"
                                 + "internal class TestClass { }";

        await Verify(testData,
                     fixedData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostic(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId).WithSpan(2, 1, 3, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that a line ending inside a multi-line comment stays exempt even when the very same ending is
    /// reported elsewhere in the same, genuinely mixed file — the interior counts, but it is never reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-006")]
    public async Task VerifyLineEndingInsideMultiLineCommentStaysExemptWhenTheSameEndingIsReportedElsewhere()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "{|#0:    internal int Value = 1;\r\n|}"
                                + "    /* line1\r\n"
                                + "    line2 */\n"
                                + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a line ending inside disabled text stays exempt even when the very same ending is
    /// reported elsewhere in the same, genuinely mixed file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-006")]
    public async Task VerifyLineEndingInsideDisabledTextStaysExemptWhenTheSameEndingIsReportedElsewhere()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "{|#0:    internal int Value = 1;\n|}"
                                + "#if false\r\n"
                                + "    internal int Disabled = 1;\n"
                                + "#endif\r\n"
                                + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: five CRLF line breaks inside a block comment outnumber four LF outside it, so the four lines
    /// outside the comment are reported and get CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-002")]
    [Requirement("RH5604-005")]
    [Requirement("RH5604-006")]
    public async Task LineBreaksInsideABlockCommentDecideThePredominantLineEnding()
    {
        const string testData = "{|RH5604:class C\n|}{|RH5604:{\n|}    /* a\r\n       b\r\n       c\r\n       d\r\n       e\r\n{|RH5604:       f */\n|}{|RH5604:    int _a;\n|}}";
        const string fixedData = "class C\r\n{\r\n    /* a\r\n       b\r\n       c\r\n       d\r\n       e\r\n       f */\r\n    int _a;\r\n}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     fixedData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck);

        var actual = await ApplyCodeFixAsync("class C\n{\n    /* a\r\n       b\r\n       c\r\n       d\r\n       e\r\n       f */\n    int _a;\n}");

        Assert.AreEqual(fixedData, actual);
    }

    /// <summary>
    /// Verifies the specification example: one CRLF inside a block comment against four LF outside it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-006")]
    public async Task SingleForeignLineBreakInsideABlockCommentIsNotReported()
    {
        const string testData = "class C\n{\n    /* a\r\n       b */\n    int _a;\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: six CRLF line breaks inside disabled text outnumber five LF outside it, so the five lines outside
    /// the disabled text are reported and get CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-002")]
    [Requirement("RH5604-005")]
    [Requirement("RH5604-006")]
    public async Task LineBreaksInsideDisabledTextDecideThePredominantLineEnding()
    {
        const string testData = "{|RH5604:class C\n|}{|RH5604:{\n|}{|RH5604:    int _a;\n|}{|RH5604:#if NEVER\n|}    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    int _g;\r\n{|RH5604:#endif\n|}}";
        const string fixedData = "class C\r\n{\r\n    int _a;\r\n#if NEVER\r\n    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    int _g;\r\n#endif\r\n}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     fixedData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck);

        var actual = await ApplyCodeFixAsync("class C\n{\n    int _a;\n#if NEVER\n    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    int _g;\r\n#endif\n}");

        Assert.AreEqual(fixedData, actual);
    }

    /// <summary>
    /// Verifies the specification example: the line breaks inside disabled text that holds a verbatim string do not count, so nothing is
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-043")]
    [Requirement("RH5604-006")]
    public async Task LineBreaksInsideDisabledTextWithAVerbatimStringDoNotCount()
    {
        const string testData = "class C\n{\n    int _a;\n#if NEVER\n    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    string _g = @\"g\";\r\n#endif\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix of a line outside a block comment and disabled text leaves a line break inside either of them as it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-006")]
    public async Task FixKeepsTheLineBreaksInsideABlockCommentAndDisabledText()
    {
        const string testData = "class C\n{\r\n    /* a\r\n       b */\n    int _a;\n#if NEVER\n    int _b;\r\n#endif\n    int _c;\n}";
        const string fixedData = "class C\n{\n    /* a\r\n       b */\n    int _a;\n#if NEVER\n    int _b;\r\n#endif\n    int _c;\n}";

        Assert.AreEqual(fixedData, await ApplyCodeFixAsync(testData));
    }

    /// <summary>
    /// Verifies that the line break that ends a directive is counted and reported like any other line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-004")]
    public async Task VerifyLfAtTheEndOfADirectiveIsDetectedWhenCrLfIsPredominant()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "{|#0:#pragma warning disable CS0168\n|}"
                                + "    int _value;\r\n"
                                + "#pragma warning restore CS0168\r\n"
                                + "}";

        await Verify(testData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that line breaks in the text of an interpolated verbatim string literal are neither reported nor counted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-003")]
    public async Task VerifyLineEndingsInsideInterpolatedVerbatimStringsDoNotProduceDiagnostics()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "    string Value = $@\"line1\n{1}\nline3\n\";\r\n"
                                + "}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that one application of the code fix converts every differing line ending of the file — between
    /// tokens and inside documentation comments — to the predominant one, whichever diagnostic it is applied to,
    /// and leaves the line breaks inside a string literal unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-005")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyCodeFixConvertsEveryLineEndingWhicheverDiagnosticItIsAppliedTo()
    {
        const string testData = "internal class TestClass\n"
                                + "{\r\n"
                                + "    int _value;\n"
                                + "    /// <summary>\r\n"
                                + "    /// Gets the value.\n"
                                + "    /// </summary>\n"
                                + "    int Value => _value;\n"
                                + "    string _text = @\"a\r\nb\";\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    int _value;\n"
                                 + "    /// <summary>\n"
                                 + "    /// Gets the value.\n"
                                 + "    /// </summary>\n"
                                 + "    int Value => _value;\n"
                                 + "    string _text = @\"a\r\nb\";\n"
                                 + "}";

        var firstLineStart = testData.IndexOf("{\r\n", StringComparison.Ordinal);
        var secondLineStart = testData.IndexOf("    /// <summary>\r\n", StringComparison.Ordinal);

        foreach (var span in new[] { new TextSpan(firstLineStart, "{\r\n".Length), new TextSpan(secondLineStart, "    /// <summary>\r\n".Length) })
        {
            var actions = await GetCodeFixActionsAsync(testData,
                                                       RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId,
                                                       root => Location.Create(root.SyntaxTree, span));

            Assert.HasCount(1, actions);

            var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
            var changedDocument = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution.Projects.Single().Documents.Single();
            var changedText = (await changedDocument.GetTextAsync(CancellationToken.None)).ToString();

            Assert.AreEqual(fixedData,
                            changedText,
                            $"Applying the fix to the diagnostic at {span} must convert every differing line ending of the file.");
        }
    }

    /// <summary>
    /// Verifies that the code fix rewrites a lone carriage return, a next line (U+0085), a line separator (U+2028), or a
    /// paragraph separator (U+2029) between two tokens to the predominant line ending of an LF or a CRLF file, so the token
    /// behind it starts a line of its own
    /// </summary>
    /// <param name="terminator">The foreign terminator between the two tokens</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r", "\n")]
    [DataRow("\r", "\r\n")]
    [DataRow("\u0085", "\n")]
    [DataRow("\u0085", "\r\n")]
    [DataRow("\u2028", "\n")]
    [DataRow("\u2028", "\r\n")]
    [DataRow("\u2029", "\n")]
    [DataRow("\u2029", "\r\n")]
    public async Task VerifyForeignTerminatorBetweenTokensIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "{|#0:    internal int X;¶|}"
                                + "    internal int Y;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    internal int X;\n"
                                 + "    internal int Y;\n"
                                 + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(ConvertEndOfLine(testData, endOfLine).Replace(ForeignTerminatorPlaceholder, terminator),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix rewrites a lone carriage return or a line separator (U+2028) that ends a directive to the
    /// predominant line ending of an LF or a CRLF file
    /// </summary>
    /// <param name="terminator">The foreign terminator at the end of the directive</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r", "\n")]
    [DataRow("\r", "\r\n")]
    [DataRow("\u2028", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignTerminatorAtTheEndOfADirectiveIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "{|#0:#pragma warning disable CS0168¶|}"
                                + "    internal int X;\n"
                                + "#pragma warning restore CS0168\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "#pragma warning disable CS0168\n"
                                 + "    internal int X;\n"
                                 + "#pragma warning restore CS0168\n"
                                 + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(ConvertEndOfLine(testData, endOfLine).Replace(ForeignTerminatorPlaceholder, terminator),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix rewrites a lone carriage return or a line separator (U+2028) inside a documentation comment
    /// to the predominant line ending of an LF or a CRLF file
    /// </summary>
    /// <param name="terminator">The foreign terminator inside the documentation comment</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r", "\n")]
    [DataRow("\r", "\r\n")]
    [DataRow("\u2028", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignTerminatorInsideADocumentationCommentIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "{|#0:    /// <summary>¶|}"
                                + "    /// Gets the value.\n"
                                + "    /// </summary>\n"
                                + "    internal int X;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    /// <summary>\n"
                                 + "    /// Gets the value.\n"
                                 + "    /// </summary>\n"
                                 + "    internal int X;\n"
                                 + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(ConvertEndOfLine(testData, endOfLine).Replace(ForeignTerminatorPlaceholder, terminator),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix rewrites every differing line ending of a file that holds a shape the formatter refuses as
    /// unsupported — a comment between a variable declaration's own tokens — and keeps the comment, because the fix does not
    /// format the file
    /// </summary>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixConvertsTheLineEndingsOfAFileTheFormatterRefusesAsUnsupported(string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "{|#0:    internal int /* a */ X;¶|}"
                                + "    internal int Y;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    internal int /* a */ X;\n"
                                 + "    internal int Y;\n"
                                 + "}";

        var otherLineEnding = endOfLine == "\n"
                                  ? "\r\n"
                                  : "\n";
        var expectedText = ConvertEndOfLine(fixedData, endOfLine);

        var expectedRoot = await CSharpSyntaxTree.ParseText(expectedText, cancellationToken: CancellationToken.None)
                                                 .GetRootAsync(CancellationToken.None);

        Assert.IsNotNull(ReihitsuFormatter.FindUnsupportedSyntax(expectedRoot),
                         "The fixture must hold a shape the formatter refuses as unsupported.");

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(ConvertEndOfLine(testData, endOfLine).Replace(ForeignTerminatorPlaceholder, otherLineEnding),
                     expectedText,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix rewrites every differing line ending of a file that holds a syntax error, which the
    /// formatter returns unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-005")]
    public async Task VerifyCodeFixConvertsTheLineEndingsOfAFileWithASyntaxError()
    {
        const string testData = "internal class TestClass\r\n"
                                + "{\r\n"
                                + "{|#0:    internal int X{|CS1002:|}\n|}"
                                + "    internal int Y;\r\n"
                                + "}";
        const string fixedData = "internal class TestClass\r\n"
                                 + "{\r\n"
                                 + "    internal int X{|CS1002:|}\r\n"
                                 + "    internal int Y;\r\n"
                                 + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData,
                     fixedData,
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a foreign line break inside a CDATA section of a single-line documentation comment is reported and
    /// rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the CDATA section</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideADocumentationCDataSectionIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    /// <summary>\n"
                                + "{|#0:    /// <![CDATA[a¶|}"
                                + "    /// b]]>\n"
                                + "    /// </summary>\n"
                                + "    internal int X;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    /// <summary>\n"
                                 + "    /// <![CDATA[a\n"
                                 + "    /// b]]>\n"
                                 + "    /// </summary>\n"
                                 + "    internal int X;\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break inside an XML comment of a single-line documentation comment is reported and
    /// rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the XML comment</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideADocumentationXmlCommentIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    /// <summary>\n"
                                + "{|#0:    /// <!-- a¶|}"
                                + "    /// b -->\n"
                                + "    /// </summary>\n"
                                + "    internal int X;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    /// <summary>\n"
                                 + "    /// <!-- a\n"
                                 + "    /// b -->\n"
                                 + "    /// </summary>\n"
                                 + "    internal int X;\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break inside an element tag of a single-line documentation comment, between the element
    /// name and an attribute, is reported and rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the element tag</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideADocumentationElementTagIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    /// <summary>\n"
                                + "{|#0:    /// <para¶|}"
                                + "    /// foo=\"a\">x</para>\n"
                                + "    /// </summary>\n"
                                + "    internal int X;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    /// <summary>\n"
                                 + "    /// <para\n"
                                 + "    /// foo=\"a\">x</para>\n"
                                 + "    /// </summary>\n"
                                 + "    internal int X;\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break inside an attribute value of a single-line documentation comment is reported and
    /// rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the attribute value</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideADocumentationAttributeValueIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    /// <summary>\n"
                                + "{|#0:    /// <para foo=\"a¶|}"
                                + "    /// b\">x</para>\n"
                                + "    /// </summary>\n"
                                + "    internal int X;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    /// <summary>\n"
                                 + "    /// <para foo=\"a\n"
                                 + "    /// b\">x</para>\n"
                                 + "    /// </summary>\n"
                                 + "    internal int X;\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break inside a CDATA section of a delimited (<c>/** ... */</c>) documentation comment is
    /// reported and rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the CDATA section</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideADelimitedDocumentationCDataSectionIsFixedToThePredominantLineEnding(string terminator,
                                                                                                                       string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    /**\n"
                                + "{|#0:     * <summary><![CDATA[a¶|}"
                                + "     * b]]></summary>\n"
                                + "     */\n"
                                + "    internal int X;\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    /**\n"
                                 + "     * <summary><![CDATA[a\n"
                                 + "     * b]]></summary>\n"
                                 + "     */\n"
                                 + "    internal int X;\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break inside an interpolation hole of a regular interpolated string is a line break
    /// between tokens, and is reported and rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the interpolation hole</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideAnInterpolationHoleIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "{|#0:    internal string S = $\"{1 +¶|}"
                                + "        2}\";\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    internal string S = $\"{1 +\n"
                                 + "        2}\";\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break inside an interpolation hole of a raw interpolated string is a line break between
    /// tokens, and is reported and rewritten to the predominant line ending
    /// </summary>
    /// <param name="terminator">The foreign line break inside the interpolation hole</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInsideARawInterpolationHoleIsFixedToThePredominantLineEnding(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    internal string S = $\"\"\"\n"
                                + "{|#0:        {1 +¶|}"
                                + "        2}\n"
                                + "        \"\"\";\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    internal string S = $\"\"\"\n"
                                 + "        {1 +\n"
                                 + "        2}\n"
                                 + "        \"\"\";\n"
                                 + "}";

        await VerifyForeignLineBreakIsFixed(testData, fixedData, terminator, endOfLine);
    }

    /// <summary>
    /// Verifies that a foreign line break in the literal text of a raw interpolated string is neither reported nor counted
    /// </summary>
    /// <param name="terminator">The foreign line break in the literal text</param>
    /// <param name="endOfLine">The line ending of every other line break of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5604-003")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r", "\n")]
    [DataRow("\u2028", "\r\n")]
    public async Task VerifyForeignLineBreakInTheTextOfARawInterpolatedStringDoesNotProduceDiagnostics(string terminator, string endOfLine)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    internal string S = $\"\"\"\n"
                                + "        a¶"
                                + "        {1}\n"
                                + "        \"\"\";\n"
                                + "}";

        await Verify(ConvertEndOfLine(testData, endOfLine).Replace(ForeignTerminatorPlaceholder, terminator));
    }

    /// <summary>
    /// Verifies that a file whose every line break between tokens, at the end of a directive, and inside a documentation
    /// comment is the same single-character terminator other than <c>\n</c> is not reported, because its line endings are
    /// not mixed
    /// </summary>
    /// <param name="terminator">The terminator of every line break of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\r")]
    [DataRow("\u0085")]
    [DataRow("\u2028")]
    [DataRow("\u2029")]
    public async Task VerifyNoDiagnosticsWhenEveryLineBreakIsTheSameForeignTerminator(string terminator)
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "#pragma warning disable CS0169\n"
                                + "    /// <summary>\n"
                                + "    /// Gets the value.\n"
                                + "    /// </summary>\n"
                                + "    private int _x;\n"
                                + "#pragma warning restore CS0169\n"
                                + "}";

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(testData.Replace("\n", terminator), static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck);
    }

    /// <summary>
    /// Verifies that the fix, which only replaces the line break behind the line, is offered for a line of code with a comment
    /// at its end and for the last line of a comment that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnALineWhoseLineBreakTheFixReplacesDoesNotWithholdTheFix()
    {
        const string testData = "class C\r\n"
                                + "{\r\n"
                                + "{|RH5604:    int _a; // c\n|}"
                                + "    int _b; /* d\r\n"
                                + "{|RH5604:            e */\n|}"
                                + "    int _c;\r\n"
                                + "}";
        const string fixedData = "class C\r\n"
                                 + "{\r\n"
                                 + "    int _a; // c\r\n"
                                 + "    int _b; /* d\r\n"
                                 + "            e */\r\n"
                                 + "    int _c;\r\n"
                                 + "}";

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the spec example: the line breaks of the directive lines in the string do not count, although they are the more
    /// frequent ones, so every line break that counts is the same and nothing is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">Line break of the lines that end in <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [Requirement("RH5604-007")]
    [Requirement("FMT-PIPE-007")]
    public async Task LineBreaksOfDirectiveLinesInsideAStringOfAnotherBuildDoNotCount(string endOfLine, string markedEndOfLine)
    {
        const string source = """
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

        await Verify(WriteMarkedEndOfLines(source, endOfLine, markedEndOfLine));
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the line breaks of the directive lines
    /// decide the predominant line ending, and every other line is reported and converted
    /// </summary>
    /// <param name="endOfLine">Line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">Line break of the lines that end in <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-007")]
    [Requirement("FMT-PIPE-007")]
    public async Task LineBreaksOfDirectiveLinesOfAnUncompiledBranchBelowARegularStringCount(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              {|RH5604:class C
                              |}{|RH5604:{
                              |}{|RH5604:#if NEVER
                              |}    string _s = "a";¶
                              #pragma warning disable X¶
                              #pragma warning restore X¶
                              #nullable enable¶
                              #nullable disable¶
                              #region A¶
                              #endregion // A¶
                              {|RH5604:#endif
                              |}{|RH5604:    int _a;
                              |}}
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = "a";
                                   #pragma warning disable X
                                   #pragma warning restore X
                                   #nullable enable
                                   #nullable disable
                                   #region A
                                   #endregion // A
                                   #endif
                                       int _a;
                                   }
                                   """;

        var markedSource = WriteMarkedEndOfLines(source, endOfLine, markedEndOfLine);
        var expected = ConvertEndOfLine(fixedSource, markedEndOfLine);

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(markedSource, expected, static test => test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck);

        Assert.AreEqual(expected, await ApplyCodeFixAsync(RemoveMarkup(markedSource)));
    }

    /// <summary>
    /// Verifies the spec example: only the line of the field is reported, and its fix leaves the line break of the <c>#pragma</c>
    /// line in the string as written
    /// </summary>
    /// <param name="endOfLine">Line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">Line break of the lines that end in <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [Requirement("RH5604-005")]
    [Requirement("RH5604-007")]
    public async Task LineBreakOfADirectiveLineInsideAStringOfAnotherBuildIsNeitherReportedNorConverted(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              #pragma warning disable X¶
                              ";
                              #endif
                              {|RH5604:    int _a;¶
                              |}}
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"
                                   #pragma warning disable X¶
                                   ";
                                   #endif
                                       int _a;
                                   }
                                   """;

        var markedSource = WriteMarkedEndOfLines(source, endOfLine, markedEndOfLine);
        var expected = WriteMarkedEndOfLines(fixedSource, endOfLine, markedEndOfLine);

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(markedSource, expected, static test => test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck);

        Assert.AreEqual(expected, await ApplyCodeFixAsync(RemoveMarkup(markedSource)));
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the line of the <c>#pragma</c> is reported
    /// and converted
    /// </summary>
    /// <param name="endOfLine">Line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">Line break of the lines that end in <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [Requirement("RH5604-001")]
    [Requirement("RH5604-005")]
    [Requirement("RH5604-007")]
    public async Task LineBreakOfADirectiveLineOfAnUncompiledBranchBelowARegularStringIsReportedAndConverted(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = "a";
                              {|RH5604:#pragma warning disable X¶
                              |}#endif
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = "a";
                                   #pragma warning disable X
                                   #endif
                                       int _a;
                                   }
                                   """;

        var markedSource = WriteMarkedEndOfLines(source, endOfLine, markedEndOfLine);
        var expected = ConvertEndOfLine(fixedSource, endOfLine);

        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(markedSource, expected, static test => test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck);

        Assert.AreEqual(expected, await ApplyCodeFixAsync(RemoveMarkup(markedSource)));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the one foreign line break of a fixture is reported on its line and that the code fix rewrites it to
    /// the predominant line ending of the file
    /// </summary>
    /// <param name="testData">The fixture, written with <c>\n</c>, whose foreign line break is the placeholder inside location 0</param>
    /// <param name="fixedData">The expected result, written with <c>\n</c></param>
    /// <param name="terminator">The foreign line break that replaces the placeholder</param>
    /// <param name="endOfLine">The predominant line ending of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyForeignLineBreakIsFixed(string testData, string fixedData, string terminator, string endOfLine)
    {
        // Suppression verification injects directives whose line endings change this document-wide policy fixture.
        await Verify(ConvertEndOfLine(testData, endOfLine).Replace(ForeignTerminatorPlaceholder, terminator),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static config => config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck,
                     Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = "{|#0:/// <summary>\r\n|}"
                                + "/// Documentation.\n"
                                + "/// </summary>\n"
                                + "{|#1:internal class TestClass\r\n|}"
                                + "{\n"
                                + "}";
        const string fixedData = "/// <summary>\n"
                                 + "/// Documentation.\n"
                                 + "/// </summary>\n"
                                 + "internal class TestClass\n"
                                 + "{\n"
                                 + "}";

        // Verifies that XML and ordinary minority line endings are fixed in one Fix All iteration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5604CodeMustNotContainMixedLineEndingsAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}