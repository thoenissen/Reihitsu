using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer"/> and <see cref="RH5031RegionDirectivesShouldBePrecededByABlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzerTests : BatchCodeFixTestsBase<RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer, RH5031RegionDirectivesShouldBePrecededByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that region directives preceded by blank lines do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifyNoDiagnosticsWhenDirectivesArePrecededByBlankLines()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Helpers

                                    private int _b;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region directive directly after the opening brace does not require a blank line before it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifyNoDiagnosticsWhenRegionHugsOpeningBrace()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Helpers
                                    private int _b;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a missing blank line before a region directive is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("RH5031-002")]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-REGION-001")]
    [Requirement("SHARED-REGION-002")]
    public async Task VerifyMissingBlankLineBeforeRegionIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _a;
                                    {|#0:#region Helpers|}

                                    private int _b;

                                    #endregion
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private int _a;

                                     #region Helpers

                                     private int _b;

                                     #endregion
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a missing blank line before an end-region directive is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("RH5031-002")]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-REGION-001")]
    [Requirement("SHARED-REGION-002")]
    public async Task VerifyMissingBlankLineBeforeEndRegionIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Helpers

                                    private int _b;
                                    {|#0:#endregion|}
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     #region Helpers

                                     private int _b;

                                     #endregion
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that region directives inside disabled code do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-007")]
    public async Task VerifyDisabledCodeRegionDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                #if false
                                    private int _a;
                                    #region Helpers
                                    private int _b;
                                    #endregion
                                #endif
                                    private int _c;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that active regions adjacent to formattable literal and comment lines are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-REGION-002")]
    public async Task VerifyFormattableLiteralAndCommentAdjacencyIsDetected()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private string _text = "value";
                                    {|#0:#region Text|}

                                    #endregion

                                    /* comment */
                                    {|#1:#region Comment|}

                                    #endregion
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private string _text = "value";

                                     #region Text

                                     #endregion

                                     /* comment */

                                     #region Comment

                                     #endregion
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a syntax tree without region directives remains analyzer-clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDirectiveTreeDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private string _value = "#region is literal content";
                                    /* #endregion is comment content */
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a region or endregion directive is reported on its whole text when the line above is code or a comment,
    /// and not when it follows the opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("RH5031-002")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-REGION-001")]
    public async Task VerifyRegionDirectiveWithoutBlankLineAboveIsReportedOnItsText()
    {
        const string testCode = """
                                class C
                                {
                                    #region Fields
                                    private int _x;
                                    {|RH5031:#endregion // Fields|}
                                    int _a;
                                    // header
                                    {|RH5031:#region R|}

                                    int _b;

                                    #endregion // R
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a comment behind the opening brace keeps the brace exemption, while a comment on a line of its own and code behind
    /// the brace do not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyCommentBehindBraceKeepsExemptionAndCommentOnItsOwnLineDoesNot()
    {
        const string testCode = """
                                class C
                                { // note
                                    #region R

                                    int _x;

                                    #endregion // R
                                }

                                class D
                                { /* a
                                     b */
                                    #region R

                                    int _x;

                                    #endregion // R
                                }

                                class E
                                { // note
                                    // own line
                                    {|RH5031:#region R|}

                                    int _x;

                                    #endregion // R
                                }

                                class F
                                { /* a */ int _x;
                                    {|RH5031:#region R|}

                                    int _y;

                                    #endregion // R
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies region directives inside a skipped branch are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-007")]
    public async Task VerifyDirectivesInSkippedBranchAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int _x;
                                #if NEVER
                                    int _y;
                                    #region D
                                    int _z;
                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a region or end-region directive directly below an opening brace is not reported behind any kind of comment on the
    /// brace's line, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// note")]
    [DataRow("/* a */ // b")]
    [DataRow("/* a\n     b */")]
    [DataRow("/// a")]
    [DataRow("/** a */")]
    [DataRow("/** a\n     b */")]
    [DataRow("/** a */ // b")]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyDirectiveDirectlyBelowBraceWithCommentIsNotReported(string comment)
    {
        var testCode = $$"""
                         class C
                         { {{comment}}
                             #region R

                             int _x;

                             #endregion // R
                         }

                         #region S

                         class D
                         { {{comment}}
                             #endregion // S

                             int _x;
                         }
                         """;

        await Verify(ConvertEndOfLine(testCode, "\n"));
        await Verify(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies a <c>///</c> comment behind the brace keeps the exemption and a second <c>///</c> line below it removes it, whether
    /// or not the parser reads both lines as one documentation comment
    /// </summary>
    /// <param name="documentationMode">Documentation mode the code is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifySecondDocumentationLineBelowBraceRemovesExemptionInEveryDocumentationMode(DocumentationMode documentationMode)
    {
        const string testCode = """
                                class E
                                { /// a
                                    #region R

                                    int _x;

                                    #endregion // R
                                }

                                class F
                                { /// a
                                  /// b
                                    {|RH5031:#region R|}

                                    int _x;

                                    #endregion // R
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies the fix inserts the empty line where code stands behind the comment on the brace's line, also when the comment spans
    /// lines, and leaves the directive directly below a brace with a comment as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5031-001")]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyFixInsertsEmptyLineOnlyWhereCodeStandsBehindCommentOnBraceLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                { // note
                                    #region R

                                    int _x;

                                    #endregion // R
                                }

                                class D
                                { /* a */ int _x;
                                    {|RH5031:#region R|}

                                    int _y;

                                    #endregion // R
                                }

                                class E
                                { /* a
                                     b */ int _x;
                                    {|RH5031:#region R|}

                                    int _y;

                                    #endregion // R
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 { // note
                                     #region R

                                     int _x;

                                     #endregion // R
                                 }

                                 class D
                                 { /* a */ int _x;

                                     #region R

                                     int _y;

                                     #endregion // R
                                 }

                                 class E
                                 { /* a
                                      b */ int _x;

                                     #region R

                                     int _y;

                                     #endregion // R
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts one empty line directly above each reported directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-REGION-002")]
    public async Task VerifyFixInsertsEmptyLineAboveDirective()
    {
        const string testCode = """
                                class C
                                { // note
                                    // own line
                                    {|RH5031:#region R|}
                                    int _x;
                                    {|RH5031:#endregion // R|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 { // note
                                     // own line

                                     #region R
                                     int _x;

                                     #endregion // R
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix inserts the empty line between a comment directly above the directive and the directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-REGION-002")]
    public async Task VerifyFixKeepsCommentAboveDirectiveInPlace()
    {
        const string testCode = """
                                class C
                                {
                                    #region Fields
                                    private int _x;
                                    {|RH5031:#endregion // Fields|}
                                    int _a;
                                    // header
                                    {|RH5031:#region R|}

                                    int _b;

                                    #endregion // R
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     #region Fields
                                     private int _x;

                                     #endregion // Fields
                                     int _a;
                                     // header

                                     #region R

                                     int _b;

                                     #endregion // R
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the inserted empty line uses the document's CRLF line ending and carries no indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-003")]
    [Requirement("SHARED-REGION-002")]
    public async Task VerifyFixInsertsCarriageReturnLineFeedEmptyLineAboveDirective()
    {
        const string testCode = "class C\n{\n    int _a;\n    #region R\n\n    int _b;\n\n    #endregion\n}\n";
        const string fixedCode = "class C\n{\n    int _a;\n\n    #region R\n\n    int _b;\n\n    #endregion\n}\n";

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testCode));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedCode), actual);
    }

    /// <summary>
    /// Verifies that a region directive below an active <c>#if</c> directive directly after the opening brace is reported
    /// and fixed, because only the line directly above the directive counts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifyRegionBelowActiveIfDirectiveAfterBraceIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                #if !DEBUG
                                    {|#0:#region Helpers|}

                                    private int _b;

                                    #endregion

                                #endif
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                 #if !DEBUG

                                     #region Helpers

                                     private int _b;

                                     #endregion

                                 #endif
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region directive below a header comment at the start of a file is reported and fixed, because only
    /// a directive on the first line is exempt
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifyRegionBelowHeaderCommentAtFileStartIsDetectedAndFixed()
    {
        const string testData = """
                                // header
                                {|#0:#region Helpers|}

                                internal class TestClass
                                {
                                }

                                #endregion
                                """;
        const string fixedData = """
                                 // header

                                 #region Helpers

                                 internal class TestClass
                                 {
                                 }

                                 #endregion
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region directive on the first line of a file is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifyRegionOnFirstLineOfFileIsNotReported()
    {
        const string testData = """
                                #region Helpers

                                internal class TestClass
                                {
                                }

                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region directive below a comment is reported and fixed also when an earlier region directive stands
    /// in the same gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifySecondRegionBelowCommentInSameGapIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _a;

                                    #region Outer

                                    // c
                                    {|#0:#region Inner|}

                                    private int _b;

                                    #endregion

                                    #endregion
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private int _a;

                                     #region Outer

                                     // c

                                     #region Inner

                                     private int _b;

                                     #endregion

                                     #endregion
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an end-region directive below a <c>#pragma</c> directive is reported and fixed also when an earlier
    /// end-region directive stands in the same gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5031-001")]
    [Requirement("SHARED-BLANK-005")]
    public async Task VerifySecondEndRegionBelowPragmaInSameGapIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Outer

                                    #region Inner

                                    private int _b;

                                    #endregion

                                    #pragma warning disable CS0168
                                    {|#0:#endregion|}
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     #region Outer

                                     #region Inner

                                     private int _b;

                                     #endregion

                                     #pragma warning disable CS0168

                                     #endregion
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private string _ordinary = "value";
                                    {|#0:#region Ordinary|}

                                    #endregion

                                    private System.ReadOnlySpan<byte> Utf8 => "value"u8;
                                    {|#1:#region Utf8|}

                                    #endregion

                                    private string _interpolated = $"{1}";
                                    {|#2:#region Interpolated|}

                                    #endregion

                                    /** <summary>Documentation.</summary> */
                                    {|#3:#region Documentation|}

                                    #endregion

                                #if false
                                    disabled text
                                #endif
                                    {|#4:#region DisabledText|}

                                    #endregion
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private string _ordinary = "value";

                                     #region Ordinary

                                     #endregion

                                     private System.ReadOnlySpan<byte> Utf8 => "value"u8;

                                     #region Utf8

                                     #endregion

                                     private string _interpolated = $"{1}";

                                     #region Interpolated

                                     #endregion

                                     /** <summary>Documentation.</summary> */

                                     #region Documentation

                                     #endregion

                                 #if false
                                     disabled text
                                 #endif

                                     #region DisabledText

                                     #endregion
                                 }
                                 """;

        // Verifies literal variants, delimited documentation, and disabled-text boundaries do not suppress active regions
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 5),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}