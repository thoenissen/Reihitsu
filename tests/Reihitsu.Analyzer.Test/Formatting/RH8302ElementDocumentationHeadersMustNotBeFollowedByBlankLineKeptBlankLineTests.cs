using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for the blank line below a documentation comment that a directive below it needs, because a <c>///</c> comment
/// behind an ordinary delimited comment ends the line above, for <see cref="RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer"/> and
/// <see cref="RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineKeptBlankLineTests : BatchCodeFixTestsBase<RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer, RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Document with a run whose fix is withheld, an ordinary run, and a run directly in front of a declaration
    /// </summary>
    private const string MixedRunsSource = """
                                           class C
                                           {
                                               /* b */ /// c
                                               /// d
                                           {|#0:
                                           |}#pragma warning disable CS0169
                                               int _x;

                                               /// <summary>Second</summary>
                                           {|#1:
                                           |}    int _y;

                                               /* b */ /// c
                                               /// d
                                           {|#2:
                                           |}    int _z;
                                           }
                                           """;

    /// <summary>
    /// Result of the fix for <see cref="MixedRunsSource"/>, in which the first run stays and is still reported
    /// </summary>
    private const string MixedRunsFixedSource = """
                                                class C
                                                {
                                                    /* b */ /// c
                                                    /// d
                                                {|RH8302:
                                                |}#pragma warning disable CS0169
                                                    int _x;

                                                    /// <summary>Second</summary>
                                                    int _y;

                                                    /* b */ /// c
                                                    /// d
                                                    int _z;
                                                }
                                                """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the marked diagnostics and the result of the fix, single and as Fix All in one iteration, where the expected result
    /// still marks the diagnostic whose fix is withheld
    /// </summary>
    /// <param name="source">Source with markup for every expected diagnostic</param>
    /// <param name="fixedSource">Expected result with markup for the remaining diagnostic</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="expected">Expected diagnostics of the numbered markup, or none when the source names the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixWithRemainingDiagnostic(string source,
                                                               string fixedSource,
                                                               string endOfLine,
                                                               params DiagnosticResult[] expected)
    {
        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static config =>
                            {
                                config.FixedState.MarkupHandling = MarkupMode.Allow;
                                config.NumberOfFixAllIterations = 1;
                            },
                     expected);
    }

    /// <summary>
    /// Verifies no fix is offered when the given lines follow the blank line, under LF and CRLF
    /// </summary>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixIsWithheldAbove(string content)
    {
        var testCode = $$"""
                         class C
                         {
                             int _a;

                             /* b */ /// c
                             /// d
                         {|RH8302:
                         |}{{content}}}
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the blank line is reported and no fix is offered when an ordinary delimited comment stands in front of the
    /// <c>///</c> comment and a directive follows the line, which would not compile without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyBlankLineThatPragmaNeedsIsReportedWithoutFix()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* b */ /// c
                                    /// d
                                {|RH8302:
                                |}#pragma warning disable CS0169
                                    int _x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive below the blank line withholds the fix, and both lines are
    /// still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifySpecificationExampleKeptBlankLinesAreReportedWithoutFix()
    {
        const string testCode = """
                                class C
                                {
                                    /* n */ /// a
                                    /// b
                                {|RH8302:
                                |}    // Ordinary comment
                                    int A;

                                    /* n */ /// c
                                    /// d
                                {|RH8302:
                                |}#pragma warning disable CS0169
                                    int _b;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the specification example: the fix removes the blank line in front of the declaration itself, below a line break
    /// between the two comments, and below a delimited documentation comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifySpecificationExampleBlankLinesNoDirectiveNeedsAreRemoved()
    {
        const string testCode = """
                                class C
                                {
                                    /* n */ /// a
                                    /// b
                                {|RH8302:
                                |}    int A;

                                    /* n */
                                    /// c
                                    /// d
                                {|RH8302:
                                |}#pragma warning disable CS0169
                                    int _b;

                                    /* n */ /** e */
                                {|RH8302:
                                |}#pragma warning disable CS0649
                                    int _c;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* n */ /// a
                                     /// b
                                     int A;

                                     /* n */
                                     /// c
                                     /// d
                                 #pragma warning disable CS0169
                                     int _b;

                                     /* n */ /** e */
                                 #pragma warning disable CS0649
                                     int _c;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies no fix is offered when a directive follows the blank line
    /// </summary>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    #pragma warning disable CS0169\n    int _x;\n", DisplayName = "Indented pragma")]
    [DataRow("#nullable enable\n    int _x;\n", DisplayName = "Nullable")]
    [DataRow("#line 5\n    int _x;\n", DisplayName = "Line")]
    [DataRow("#warning x\n    int _x;\n", DisplayName = "Warning")]
    [DataRow("#if !NEVER\n    int _x;\n#endif\n", DisplayName = "Active conditional group")]
    [DataRow("#if NEVER\n    int _x;\n#endif\n    int _y;\n", DisplayName = "Conditional group with disabled text")]
    [DataRow("#if NEVER\n    #region R\n    int _x;\n    #endregion\n#endif\n    int _y;\n", DisplayName = "Conditional group with a region in its disabled text")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixIsWithheldAboveDirective(string content)
    {
        await VerifyFixIsWithheldAbove(content);
    }

    /// <summary>
    /// Verifies no fix is offered when a comment follows the blank line, whether or not a directive stands below the comment
    /// </summary>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    /// e\n#pragma warning disable CS0169\n    int _x;\n", DisplayName = "Documentation line and pragma")]
    [DataRow("    /// e\n    int _x;\n", DisplayName = "Documentation line")]
    [DataRow("    // e\n    int _x;\n", DisplayName = "Line comment")]
    [DataRow("    // e\n#pragma warning disable CS0169\n    int _x;\n", DisplayName = "Line comment and pragma")]
    [DataRow("    /* e */\n    int _x;\n", DisplayName = "Delimited comment on its own line")]
    [DataRow("    /* e */ int _x;\n", DisplayName = "Delimited comment in front of the declaration")]
    [DataRow("    /** e */\n    int _x;\n", DisplayName = "Delimited documentation comment on its own line")]
    [DataRow("    /** e */ int _x;\n", DisplayName = "Delimited documentation comment in front of the declaration")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixIsWithheldAboveComment(string content)
    {
        await VerifyFixIsWithheldAbove(content);
    }

    /// <summary>
    /// Verifies no fix is offered when the comments and the blank line stand in a conditional branch and the directive that ends the
    /// branch follows
    /// </summary>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#else\n    int _y;\n#endif\n", DisplayName = "Else")]
    [DataRow("#endif\n", DisplayName = "Endif")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixIsWithheldAboveDirectiveThatEndsBranch(string content)
    {
        var testCode = $$"""
                         class C
                         {
                         #if !NEVER
                             /* b */ /// c
                             /// d
                         {|RH8302:
                         |}{{content}}    int _x;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies no fix is offered in front of a directive for each arrangement in which an ordinary delimited comment stands in the
    /// same leading trivia in front of the <c>///</c> comment, with no line break of its own between them
    /// </summary>
    /// <param name="comment">Text behind the field in front of the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n\n    /* b *//// c\n    /// d", DisplayName = "No space between the comments")]
    [DataRow("\n\n    /* a\n       b */ /// c\n    /// d", DisplayName = "Ordinary comment that spans lines")]
    [DataRow("\n\n    /* a */ /* b */ /// c\n    /// d", DisplayName = "Two ordinary comments")]
    [DataRow("\n\n    /** a */ /* b */ /// c\n    /// d", DisplayName = "Delimited documentation comment in front")]
    [DataRow("\n\n    /* a */ /** b */ /// c\n    /// d", DisplayName = "Delimited documentation comment between")]
    [DataRow("\n\n    /* a */ /** b\n     */ /// c\n    /// d", DisplayName = "Delimited documentation comment that spans lines between")]
    [DataRow("\n\n    /// a\n    /* b */ /// c\n    /// d", DisplayName = "Documentation line above")]
    [DataRow(" /** a */ /* b */ /// c\n    /// d", DisplayName = "Comments behind code, in the leading trivia of the next token")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixIsWithheldBelowOrdinaryDelimitedComment(string comment)
    {
        var testCode = $$"""
                         class C
                         {
                             int _a;{{comment}}
                         {|RH8302:
                         |}#pragma warning disable CS0169
                             int _x;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the fix removes the blank line in front of a directive when no ordinary delimited comment of the same leading trivia
    /// reaches the comment that ends the line above, and the result compiles
    /// </summary>
    /// <param name="comment">Text behind the field in front of the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* b */ /// c\n    /// d", DisplayName = "Ordinary comment in the trailing trivia of the semicolon")]
    [DataRow("\n\n    /* b */\n    /// c\n    /// d", DisplayName = "Line break between the comments")]
    [DataRow("\n\n    // b\n    /// c", DisplayName = "Line comment above")]
    [DataRow("\n\n    /// c", DisplayName = "No ordinary comment")]
    [DataRow("\n\n    /* b */ /** c */", DisplayName = "Delimited documentation comment at the end")]
    [DataRow("\n\n    /* b */ /** c\n     */", DisplayName = "Delimited documentation comment that spans lines at the end")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixRemovesBlankLineThatDirectiveDoesNotNeed(string comment)
    {
        var testCode = $$"""
                         class C
                         {
                             int _a;{{comment}}
                         {|RH8302:
                         |}#pragma warning disable CS0169
                             int _x;
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          {
                              int _a;{{comment}}
                          #pragma warning disable CS0169
                              int _x;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the fix removes the whole run of blank lines directly in front of the declaration, also below an ordinary delimited
    /// comment and a <c>///</c> comment
    /// </summary>
    /// <param name="blankLines">Further blank lines of the run</param>
    /// <param name="content">Lines below the run</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "    int _x;\n", DisplayName = "Field")]
    [DataRow("\n", "    int _x;\n", DisplayName = "Two blank lines and a field")]
    [DataRow("", "    [System.Obsolete]\n    int _x;\n", DisplayName = "Attribute list")]
    [DataRow("", "    int _x;\n#pragma warning disable CS0169\n", DisplayName = "Field with a directive below it")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixRemovesRunDirectlyInFrontOfDeclaration(string blankLines, string content)
    {
        var testCode = $$"""
                         class C
                         {
                             int _a;

                             /* b */ /// c
                             /// d
                         {|RH8302:
                         {{blankLines}}|}{{content}}}
                         """;
        var fixedCode = $$"""
                          class C
                          {
                              int _a;

                              /* b */ /// c
                              /// d
                          {{content}}}
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a run of blank lines in front of a directive is reported once and no fix is offered, also when a blank line holds spaces
    /// </summary>
    /// <param name="blankLines">The run of blank lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n\n", DisplayName = "Two blank lines")]
    [DataRow("    \n", DisplayName = "Blank line that holds spaces")]
    [DataRow("\n    \n", DisplayName = "Blank line that holds spaces last")]
    [DataRow("    \n\n", DisplayName = "Blank line that holds spaces first")]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    [Requirement("RH8302-003")]
    public async Task VerifyRunThatDirectiveNeedsIsReportedOnceWithoutFix(string blankLines)
    {
        var testCode = $$"""
                         class C
                         {
                             int _a;

                             /* b */ /// c
                             /// d
                         {|RH8302:{{blankLines}}|}#pragma warning disable CS0169
                             int _x;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies no fix is offered when the comments start the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixIsWithheldAtStartOfFile()
    {
        const string testCode = """
                                /* b */ /// c
                                /// d
                                {|RH8302:
                                |}#pragma warning disable CS0169
                                class C
                                {
                                    int _x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the fix removes the second of two runs while the first, which stays, keeps the directive below the second valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixRemovesSecondRunWhenFirstRunStays()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* b */ /// c
                                    /// d
                                {|RH8302:
                                |}    /// e
                                {|RH8302:
                                |}#pragma warning disable CS0169
                                    int _x;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /* b */ /// c
                                     /// d
                                 {|RH8302:
                                 |}    /// e
                                 #pragma warning disable CS0169
                                     int _x;
                                 }
                                 """;

        await VerifyFixWithRemainingDiagnostic(testCode, fixedCode, "\n");
        await VerifyFixWithRemainingDiagnostic(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies Fix All keeps the line endings of a CRLF document, in which it leaves the run whose fix is withheld and removes the
    /// two others
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixAllLeavesKeptRunWithCarriageReturnLineFeed()
    {
        await VerifyFixWithRemainingDiagnostic(MixedRunsSource,
                                               MixedRunsFixedSource,
                                               "\r\n",
                                               Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId,
                                                           MessageFormat,
                                                           3));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        // The fix of the first run is withheld, so its diagnostic stays and is marked in the expected source
        return new FixAllScenario(MixedRunsSource,
                                  MixedRunsFixedSource,
                                  Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config =>
                                         {
                                             config.FixedState.MarkupHandling = MarkupMode.Allow;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}