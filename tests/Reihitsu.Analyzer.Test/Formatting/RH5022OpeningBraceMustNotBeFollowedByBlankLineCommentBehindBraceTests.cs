using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for a comment behind the opening brace for <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer"/> and <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5022OpeningBraceMustNotBeFollowedByBlankLineCommentBehindBraceTests : BatchCodeFixTestsBase<RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer, RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Code in which no blank line stands directly below an opening brace that ends its line: code stands behind the comment,
    /// the empty line belongs to a comment's text or to disabled code, or a comment on a line of its own stands in between
    /// </summary>
    private const string NotReportedCode = """
                                           class C
                                           {
                                               void M(int a)
                                               { /* a */ a++;

                                                   a--;
                                               }

                                               void N(int a)
                                               { /* a

                                                    b */
                                                   a++;
                                               }

                                               void O(int a)
                                               { // note
                                                   // own line

                                                   a++;
                                               }

                                               void P(int a)
                                               { /* a
                                                    b */ a++;

                                                   a--;
                                               }

                                               void Q(int a)
                                               { /* a */
                                                   /* b */

                                                   a++;
                                               }

                                               void R(int a)
                                               { // note
                                           #if NEVER

                                           #endif
                                                   a++;
                                               }
                                           }

                                           class D
                                           {
                                               // own line

                                               int _x;
                                           }

                                           class E
                                           { /// a
                                             /// b

                                               int _x;
                                           }

                                           class F
                                           { // note
                                               // own line

                                               #region R

                                               int _x;

                                               #endregion // R
                                           }

                                           class G
                                           { /// a
                                             /// b

                                               #region R

                                               int _x;

                                               #endregion // R
                                           }

                                           class H
                                           {
                                               // own line

                                               #region R

                                               int _x;

                                               #endregion // R
                                           }
                                           """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the reported shape: the blank line below an opening brace with ordinary comments on its line behind it is reported
    /// and deleted by one application of the fix, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// note")]
    [DataRow("//// note")]
    [DataRow("// a /* b")]
    [DataRow("/* a */")]
    [DataRow("/* a */  ", DisplayName = "Whitespace behind the comment")]
    [DataRow("/* // a */")]
    [DataRow("/* a */ // b")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-003")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineBelowOrdinaryCommentBehindBraceIsReportedAndDeleted(string comment)
    {
        await VerifyBlankLineBelowBraceIsReportedAndDeleted(comment);
    }

    /// <summary>
    /// Verifies the reported shape: the blank line below an opening brace with a comment that spans several lines behind it is
    /// reported and deleted by one application of the fix, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* a\n         b */")]
    [DataRow("/* a\n\n         b */")]
    [DataRow("/* a\n         b */ // c")]
    [DataRow("/* a\n         b */ /* c\n\n         d */")]
    [DataRow("/** a\n\n         b */")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-003")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineBelowCommentOverSeveralLinesBehindBraceIsReportedAndDeleted(string comment)
    {
        await VerifyBlankLineBelowBraceIsReportedAndDeleted(comment);
    }

    /// <summary>
    /// Verifies the reported shape: the blank line below an opening brace with a documentation comment on its line, alone or next to
    /// another comment, behind it is reported and deleted by one application of the fix, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// a")]
    [DataRow("/** a */")]
    [DataRow("/** a */ // b")]
    [DataRow("/** a */ /* b */")]
    [DataRow("/* a */ /** b */")]
    [DataRow("/** a */ /// b")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-003")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineBelowDocumentationCommentBehindBraceIsReportedAndDeleted(string comment)
    {
        await VerifyBlankLineBelowBraceIsReportedAndDeleted(comment);
    }

    /// <summary>
    /// Verifies the blank line below a documentation comment behind the brace is reported and deleted also where the parser
    /// reads the comment as an ordinary one
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="documentationMode">Documentation mode the code is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// a", DocumentationMode.None)]
    [DataRow("/// a", DocumentationMode.Parse)]
    [DataRow("/** a */", DocumentationMode.None)]
    [DataRow("/** a */", DocumentationMode.Parse)]
    [DataRow("/** a\n\n     b */", DocumentationMode.None)]
    [DataRow("/** a\n\n     b */", DocumentationMode.Parse)]
    [DataRow("/** a */ // b", DocumentationMode.None)]
    [DataRow("/** a */ // b", DocumentationMode.Parse)]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyDocumentationModeDoesNotChangeTheReportedLine(string comment, DocumentationMode documentationMode)
    {
        var testCode = $$"""
                         class C
                         { {{comment}}
                         {|RH5022:
                         |}    int _x;
                         }

                         class D
                         { {{comment}}
                         {|RH5022:
                         |}    #region R

                             int _x;

                             #endregion // R
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          { {{comment}}
                              int _x;
                          }

                          class D
                          { {{comment}}
                              #region R

                              int _x;

                              #endregion // R
                          }
                          """;

        await Verify(testCode,
                     fixedCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies a blank line that does not stand directly below the brace's line is not reported, in every documentation mode
    /// and under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode the code is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5022-001")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineNotDirectlyBelowTheBraceLineIsNotReported(DocumentationMode documentationMode)
    {
        await Verify(ConvertEndOfLine(NotReportedCode, "\n"),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
        await Verify(ConvertEndOfLine(NotReportedCode, "\r\n"),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies the blank line below a brace with a comment behind it is reported and deleted whatever follows it
    /// </summary>
    /// <param name="content">Lines below the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", DisplayName = "Closing brace")]
    [DataRow("        // own line\n        a++;\n")]
    [DataRow("        // own line\n\n        a++;\n")]
    [DataRow("        /* own */ a++;\n")]
    [DataRow("#if NEVER\n        a++;\n#endif\n")]
    [DataRow("#pragma warning disable CS0168\n        a++;\n")]
    [DataRow("#nullable enable\n        a++;\n")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    public async Task VerifyBlankLineIsReportedAndDeletedWhateverFollows(string content)
    {
        var testCode = $$"""
                         class C
                         {
                             void M(int a)
                             { // note
                         {|RH5022:
                         |}{{content}}    }
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          {
                              void M(int a)
                              { // note
                          {{content}}    }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the blank line between a brace with a comment behind it and a region directive is reported and deleted, whatever
    /// kind of comment stands behind the brace
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// note")]
    [DataRow("/* a\n     b */")]
    [DataRow("/** a */")]
    [DataRow("/** a */ // b")]
    [DataRow("/// a")]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineBetweenCommentBehindBraceAndRegionDirectiveIsReportedAndDeleted(string comment)
    {
        var testCode = $$"""
                         class C
                         { {{comment}}
                         {|RH5022:
                         |}    #region R

                             int _x;

                             #endregion // R
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          { {{comment}}
                              #region R

                              int _x;

                              #endregion // R
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the blank line between a brace and a region or end-region directive is reported and deleted with a comment behind
    /// the brace as without one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    public async Task VerifyBlankLineBetweenBraceAndRegionOrEndRegionDirectiveIsReportedAndDeleted()
    {
        const string testCode = """
                                class D
                                {
                                {|RH5022:
                                |}    #region R

                                    int _x;

                                    #endregion // R
                                }

                                #region S

                                class E
                                { // note
                                {|RH5022:
                                |}    #endregion // S

                                    int _x;
                                }

                                #region T

                                class F
                                {
                                {|RH5022:
                                |}    #endregion // T

                                    int _x;
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     #region R

                                     int _x;

                                     #endregion // R
                                 }

                                 #region S

                                 class E
                                 { // note
                                     #endregion // S

                                     int _x;
                                 }

                                 #region T

                                 class F
                                 {
                                     #endregion // T

                                     int _x;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a run of blank lines below a brace with a comment behind it is reported once and deleted by one application of the
    /// fix, in front of code and in front of a region directive
    /// </summary>
    /// <param name="content">Lines below the run</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    int _x;")]
    [DataRow("    #region R\n\n    #endregion // R")]
    [Requirement("RH5022-003")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-FIX-001")]
    public async Task VerifyRunOfBlankLinesBelowCommentBehindBraceIsDeletedInOneApplication(string content)
    {
        var testCode = $$"""
                         class C
                         { // note
                         {|RH5022:
                         |}

                         {{content}}
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          { // note
                          {{content}}
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a line of spaces below a comment behind the brace is reported and deleted as a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    public async Task VerifyWhitespaceOnlyLineBelowCommentBehindBraceIsReportedAndDeleted()
    {
        const string testCode = """
                                class C
                                { /* a */··
                                {|RH5022:···
                                |}    int _x;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 { /* a */··
                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), "\n");
        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), "\r\n");
    }

    /// <summary>
    /// Verifies the blank line below a comment behind the brace is reported for the braces of a namespace, a type, an enum, an
    /// accessor list, a switch, an initializer, a lambda, and an interpolation, and that one Fix All application deletes them all
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-001")]
    [Requirement("RH5022-004")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineBelowCommentIsReportedWhateverTheBraceOpens()
    {
        const string testCode = """
                                namespace N
                                { // note
                                {|RH5022:
                                |}    enum E
                                    { // note
                                {|RH5022:
                                |}        A
                                    }

                                    class C
                                    { // note
                                {|RH5022:
                                |}        int[] _a = new[]
                                        { // note
                                {|RH5022:
                                |}            1
                                        };

                                        int P
                                        { // note
                                {|RH5022:
                                |}            get;
                                        }

                                        string M(int a)
                                        {
                                            System.Action f = () =>
                                            { // note
                                {|RH5022:
                                |}            };

                                            switch (a)
                                            { // note
                                {|RH5022:
                                |}                case 1:
                                                    break;
                                            }

                                            return $"{ // note
                                {|RH5022:
                                |}                a}";
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 namespace N
                                 { // note
                                     enum E
                                     { // note
                                         A
                                     }

                                     class C
                                     { // note
                                         int[] _a = new[]
                                         { // note
                                             1
                                         };

                                         int P
                                         { // note
                                             get;
                                         }

                                         string M(int a)
                                         {
                                             System.Action f = () =>
                                             { // note
                                             };

                                             switch (a)
                                             { // note
                                                 case 1:
                                                     break;
                                             }

                                             return $"{ // note
                                                 a}";
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a brace with a comment behind it that stands in a string, in a multi-line comment, or in disabled code is not
    /// considered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5022-002")]
    public async Task VerifyBraceWithCommentInStringCommentOrDisabledCodeIsNotConsidered()
    {
        const string testCode = """"
                                class C
                                {
                                    string _s = """
                                        { // note

                                        """;

                                    string _v = @"{ /* a */

                                        ";

                                    /* { // note

                                    */
                                #if NEVER
                                    void M()
                                    { // note

                                    }
                                #endif
                                }
                                """";

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a brace that the parser inserts into incomplete code is not taken for an opening brace, so the blank line below the
    /// declaration or below a comment on a line of its own is not reported while the code is being typed
    /// </summary>
    /// <param name="code">Code whose opening brace is missing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n// note\n\nint x; }")]
    [DataRow("class C // note\n\nint x; }")]
    [DataRow("class C\n/* note */\n\nint x; }")]
    [DataRow("class C\n\n\nint x; }")]
    [DataRow("namespace N\n// note\n\nclass C { }")]
    [Requirement("RH5022-001")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyBlankLineBelowMissingBraceIsNotReported(string code)
    {
        await Verify(code, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(ConvertEndOfLine(code, "\r\n"), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the blank line below an opening brace with a comment behind it is reported and deleted by one application of
    /// the fix, under LF and CRLF
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyBlankLineBelowBraceIsReportedAndDeleted(string comment)
    {
        var testCode = $$"""
                         class C
                         {
                             void M(int a)
                             { {{comment}}
                         {|RH5022:
                         |}        a++;
                             }
                         }
                         """;
        var fixedCode = $$"""
                          class C
                          {
                              void M(int a)
                              { {{comment}}
                                  a++;
                              }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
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
                                    {
                                {|#1:
                                |}        a++;
                                    }

                                    void N(int a)
                                    { /* a
                                         b */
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
                                     {
                                         a++;
                                     }

                                     void N(int a)
                                     { /* a
                                          b */
                                         a++;
                                     }
                                 }
                                 """;

        // Braces with and without a comment behind them in one document
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}