using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for the blank line below an opening brace that a directive below it needs, because a <c>///</c> comment behind an
/// ordinary delimited comment ends the brace's line, for <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer"/> and
/// <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests : BatchCodeFixTestsBase<RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer, RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the blank line is reported and no fix is offered when the comments behind the brace make the line necessary and a
    /// directive follows it, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** a */ /* b */ /// c", "#if NEVER\n        a--;\n#endif\n")]
    [DataRow("/** a\n         b */ /* c */ /// d", "#if NEVER\n        a--;\n#endif\n")]
    [DataRow("/** a */ /* b\n         c */ /// d", "#if NEVER\n        a--;\n#endif\n")]
    [DataRow("/** a */ /* b */ /** c */ /// d", "#if NEVER\n        a--;\n#endif\n")]
    [DataRow("/** a */ /* b */ /// c", "#pragma warning disable CS0168\n        a++;\n")]
    [DataRow("/** a */ /* b */ /// c", "#nullable enable\n        a++;\n")]
    [DataRow("/** a */ /* b */ /// c", "        #region R\n\n        a++;\n\n        #endregion // R\n")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyBlankLineThatDirectiveNeedsIsReportedWithoutFix(string comment, string content)
    {
        await VerifyBlankLineIsReportedWithoutFix(comment, content);
    }

    /// <summary>
    /// Verifies the blank line is reported and no fix is offered when the comments behind the brace make the line necessary and a
    /// comment follows it, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** a */ /* b */ /// c", "        // d\n        a++;\n")]
    [DataRow("/** a */ /* b */ /// c", "        /// d\n        a++;\n")]
    [DataRow("/** a */ /* b */ /// c", "        /* d */ a++;\n")]
    [DataRow("/** a */ /* b */ /// c", "        /** d */ a++;\n")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyBlankLineInFrontOfCommentIsReportedWithoutFix(string comment, string content)
    {
        await VerifyBlankLineIsReportedWithoutFix(comment, content);
    }

    /// <summary>
    /// Verifies no fix is offered for a run of blank lines in front of an end-region directive, which is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-003")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyRunOfBlankLinesThatDirectiveNeedsIsReportedOnceWithoutFix()
    {
        const string testCode = """
                                #region S

                                class C
                                { /** a */ /* b */ /// c
                                {|RH5022:
                                |}

                                    #endregion // S

                                    int _x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the blank line is reported and no fix is offered when a comment glued to the closing brace follows it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyBlankLineAboveCommentGluedToClosingBraceIsReportedWithoutFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    { /** a */ /* b */ /// c
                                {|RH5022:
                                |}    /* d */ }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies the documentation mode of a project that writes a documentation file neither changes the reported line nor offers
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixIsWithheldInDocumentationModeDiagnose()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    { /** a */ /* b */ /// c
                                {|RH5022:
                                |}#if NEVER
                                        a--;
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Diagnose);
    }

    /// <summary>
    /// Verifies the fix deletes the blank line in front of a directive when no ordinary delimited comment of the same leading trivia
    /// stands in front of a <c>///</c> comment that ends the brace's line, and the result compiles
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* b */ /// c", DisplayName = "The ordinary comment is the brace's trailing trivia")]
    [DataRow("/* b */ /** c */ /// d", DisplayName = "The ordinary comment is the brace's trailing trivia, in front of two documentation comments")]
    [DataRow("/** a */ /// c", DisplayName = "No ordinary comment")]
    [DataRow("/** a */ /* b */", DisplayName = "No documentation comment at the end")]
    [DataRow("/** a */ /* b */ // c", DisplayName = "An ordinary comment at the end")]
    [DataRow("/** a */ /* b */ /** c */", DisplayName = "A delimited documentation comment at the end")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixDeletesBlankLineThatDirectiveDoesNotNeed(string comment)
    {
        var testCode = $$"""
                         class C
                         {
                             void M(int a)
                             { {{comment}}
                         {|RH5022:
                         |}#if NEVER
                                 a--;
                         #endif
                             }
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          {
                              void M(int a)
                              { {{comment}}
                          #if NEVER
                                  a--;
                          #endif
                              }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the fix deletes the run of blank lines directly in front of code or a closing brace, whatever comments stand behind
    /// the brace
    /// </summary>
    /// <param name="blankLines">Further blank lines of the run</param>
    /// <param name="content">Lines below the run</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "", DisplayName = "Closing brace")]
    [DataRow("\n", "", DisplayName = "Two blank lines and the closing brace")]
    [DataRow("", "        a++;\n", DisplayName = "Code")]
    [DataRow("", "        a++;\n#pragma warning disable CS0168\n", DisplayName = "Code with a directive below it")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixDeletesBlankLinesDirectlyInFrontOfToken(string blankLines, string content)
    {
        var testCode = $$"""
                         class C
                         {
                             void M(int a)
                             { /** a */ /* b */ /// c
                         {|RH5022:
                         |}{{blankLines}}{{content}}    }
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          {
                              void M(int a)
                              { /** a */ /* b */ /// c
                          {{content}}    }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the blank line below an opening brace is reported and no fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyBlankLineIsReportedWithoutFix(string comment, string content)
    {
        var testCode = $$"""
                         class C
                         {
                             void M(int a)
                             { {{comment}}
                         {|RH5022:
                         |}{{content}}    }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                { // note
                                {|#0:
                                |}    int _x;

                                    void M(int a)
                                    { /** a */ /* b */ /// c
                                {|#1:
                                |}#if NEVER
                                        a--;
                                #endif
                                    }

                                    void N(int a)
                                    { /** a */ /* b */ /// c
                                {|#2:
                                |}        a++;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 { // note
                                     int _x;

                                     void M(int a)
                                     { /** a */ /* b */ /// c
                                 {|RH5022:
                                 |}#if NEVER
                                         a--;
                                 #endif
                                     }

                                     void N(int a)
                                     { /** a */ /* b */ /// c
                                         a++;
                                     }
                                 }
                                 """;

        // The fix of the line between the two others is withheld, so its diagnostic stays and is marked in the expected source
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config =>
                                         {
                                             config.FixedState.MarkupHandling = MarkupMode.Allow;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}