using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Tests where <see cref="RH3201CommentsMustContainTextCodeFixProvider"/> withholds the fix of an empty comment that keeps an
/// older documentation comment from documenting a declaration, and where it offers the fix next to such a comment
/// </summary>
[TestClass]
public class RH3201DetachedDocumentationCommentTests : BatchCodeFixTestsBase<RH3201CommentsMustContainTextAnalyzer, RH3201CommentsMustContainTextCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: an empty comment, one of two on a line, one of two on two lines, and one above an
    /// ordinary comment and a comment that starts with <c>/***</c> are reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task EmptyCommentThatDetachesADocumentationCommentIsReportedWithoutACodeFix(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>First.</summary>
                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _a;

                                    /** <summary>First.</summary> */
                                    {|RH3201:/* */|} {|RH3201:/* */|}
                                    /** <summary>Second.</summary> */
                                    int _b;

                                    /// <summary>First.</summary>
                                    //
                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _c;

                                    /// <summary>First.</summary>
                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    // Third.
                                    /*** Fourth. ***/
                                    int _d;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the fix is withheld for every empty comment that detaches a documentation comment on the lines above
    /// the declaration, whatever its form and the whitespace around it, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="lines">Lines of the class body</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// A\n\n{|RH3201://|}\n\n/// B\nint _a;", DisplayName = "Blank lines around the empty comment")]
    [DataRow("/// A\n{|RH3201:/*\n*/|}\n/// B\nint _a;", DisplayName = "Empty comment on two lines")]
    [DataRow("/** A */\n{|RH3201://|}\n/// B\nint _a;", DisplayName = "Delimited comment in front of a triple-slash comment")]
    [DataRow("/// A\n{|RH3201:/**/|}\n/** B */\nint _a;", DisplayName = "Triple-slash comment in front of a delimited comment")]
    [DataRow("/// A\n\n{|RH3201://|}\n/// B\n{|RH3201://|}\n/// C\nint _a;", DisplayName = "Three documentation comments with an empty comment in each gap")]
    [DataRow("/// A\n{|RH3201://|}\n/// B\n[System.Obsolete]\nint _a;", DisplayName = "Declaration that starts with an attribute list")]
    [DataRow("/** A */\n\n{|RH3201:/** */|}\n{|RH3201:/* */|}\n/** B */\nint _a;", DisplayName = "Empty delimited documentation comment in front of an empty block comment")]
    [DataRow("/// A\n{|RH3201://|}\n\n{|RH3201:/**\n*/|}\n\n{|RH3201://|}\n/// B\nint _a;", DisplayName = "Empty delimited documentation comment on two lines")]
    [DataRow("/// A\n///\n{|RH3201:///|}\n\n{|RH3201://|}\n/// B\nint _a;", DisplayName = "Last of two empty lines of the comment in front")]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldForADetachingEmptyCommentAboveTheDeclaration(string lines)
    {
        await VerifyFixIsWithheldInEveryDocumentationMode(lines);
    }

    /// <summary>
    /// Verifies the fix is withheld for every empty comment that detaches a documentation comment on the line of the
    /// declaration, whatever its form and the whitespace around it, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="lines">Lines of the class body</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** A */ {|RH3201:/**/|} /** B */ int _a;", DisplayName = "Comments on the line of the declaration")]
    [DataRow("/** A */{|RH3201:/**/|}{|RH3201:/**/|}/** B */ int _a;", DisplayName = "Adjacent comments on the line of the declaration")]
    [DataRow("/** A */ {|RH3201:/**/|} {|RH3201:/** */|} {|RH3201:/**/|} /** B */ int _a;", DisplayName = "Empty delimited documentation comment on the line of the declaration")]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldForADetachingEmptyCommentOnTheLineOfTheDeclaration(string lines)
    {
        await VerifyFixIsWithheldInEveryDocumentationMode(lines);
    }

    /// <summary>
    /// Verifies the fix is withheld when the detached comment stands behind code on its line, where the parser gives it to the
    /// next declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldWhenTheDetachedCommentStandsBehindCode()
    {
        const string testCode = """
                                class C
                                {
                                    int _a; /** A */
                                    {|RH3201://|}
                                    /// B
                                    int _b;

                                    int _c; /** A */ {|RH3201:/**/|} /** B */ int _d;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse);
    }

    /// <summary>
    /// Verifies the specification example: an empty <c>///</c> or <c>/** */</c> comment that documents nothing is reported without a code
    /// fix as a later line of the comment in front and between two other empty comments
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-COMMENT-003")]
    [Requirement("SHARED-FIX-003")]
    public async Task EmptyDocumentationCommentThatDetachesADocumentationCommentIsReportedWithoutACodeFix(string endOfLine,
                                                                                                          DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>First.</summary>
                                    {|RH3201:///|}

                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _a;

                                    /// <summary>First.</summary>
                                    {|RH3201://|}

                                    {|RH3201:/** */|}

                                    {|RH3201:/* */|}
                                    /// <summary>Second.</summary>
                                    int _b;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example: where the comment in front is empty itself, only the fix that removes it is offered at first, and
    /// the fix of the comment behind it follows once it is gone, with single fixes and with Fix All, in every documentation mode, under LF
    /// and CRLF
    /// </summary>
    /// <param name="emptyComment">The empty comment in front</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("///", DisplayName = "Triple-slash comment")]
    [DataRow("/** */", DisplayName = "Delimited comment")]
    [DataRow("/**\n*/", DisplayName = "Delimited comment on two lines")]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixBehindAnEmptyDetachedCommentIsOfferedOnceThatCommentIsGone(string emptyComment)
    {
        const string declaration = "    /// <summary>Text.</summary>\n    int _a;\n}";

        var source = $"class C\n{{\n    {{|RH3201:{emptyComment}|}}\n    {{|RH3201://|}}\n{declaration}";
        var intermediateSource = $"class C\n{{\n    {{|RH3201://|}}\n{declaration}";
        var fixedSource = $"class C\n{{\n{declaration}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyEachFixAllApplicationWithEndOfLine([source, intermediateSource, fixedSource], endOfLine);

            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.Diagnose, DocumentationMode.None })
            {
                await VerifyOnlyTheFirstFixIsOffered(ConvertEndOfLine(source, endOfLine), documentationMode);
                await VerifyCodeFixInDocumentationMode(source, fixedSource, endOfLine, documentationMode, 2);
            }
        }
    }

    /// <summary>
    /// Verifies that each empty line of a <c>///</c> comment that documents nothing is judged on its own: the first one has no comment in
    /// front of it and is removed, the later one takes its place and is removed next, and the comment that detaches them follows last
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-COMMENT-003")]
    public async Task EmptyLinesOfADetachedCommentAreRemovedOneAfterAnother(string endOfLine)
    {
        const string declaration = "/// <summary>Text.</summary>\nint _a;\n}";

        await VerifyEachFixAllApplicationWithEndOfLine([
                                                           $"class C\n{{\n{{|RH3201:///|}}\n///\n{{|RH3201://|}}\n{declaration}",
                                                           $"class C\n{{\n{{|RH3201:///|}}\n{{|RH3201://|}}\n{declaration}",
                                                           $"class C\n{{\n{{|RH3201://|}}\n{declaration}",
                                                           $"class C\n{{\n{declaration}"
                                                       ],
                                                       endOfLine);
    }

    /// <summary>
    /// Verifies that an empty detached comment behind code, which the parser gives to the next declaration, withholds the fix of the comment
    /// that detaches it until it is gone
    /// </summary>
    /// <param name="emptyComment">The empty comment behind code</param>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("///", "\n")]
    [DataRow("///", "\r\n")]
    [DataRow("/** */", "\n")]
    [DataRow("/** */", "\r\n")]
    [Requirement("RH3201-009")]
    public async Task FixBehindAnEmptyDetachedCommentBehindCodeIsOfferedOnceThatCommentIsGone(string emptyComment, string endOfLine)
    {
        const string declaration = "/// <summary>Text.</summary>\nint _b;\n}";

        await VerifyEachFixAllApplicationWithEndOfLine([
                                                           $"class C\n{{\nint _a; {{|RH3201:{emptyComment}|}}\n{{|RH3201://|}}\n{declaration}",
                                                           $"class C\n{{\nint _a;\n{{|RH3201://|}}\n{declaration}",
                                                           $"class C\n{{\nint _a;\n{declaration}"
                                                       ],
                                                       endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered where a comment with text or a directive also detaches the
    /// documentation comment in front, where the empty comment does not stand between the two, and in front of a statement
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH3201-009")]
    public async Task FixIsOfferedWhereItLeavesTheDocumentationOfTheDeclarationUnchanged(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>First.</summary>

                                    {|RH3201://|}
                                    // Second.
                                    /// <summary>Third.</summary>
                                    int _a;

                                    /// <summary>First.</summary>
                                    {|RH3201://|}
                                #pragma warning disable CS0169
                                    /// <summary>Second.</summary>
                                    int _b;

                                    {|RH3201://|}
                                    /// <summary>First.</summary>
                                    // Second.
                                    /// <summary>Third.</summary>
                                    int _c;

                                    /// <summary>First.</summary>
                                    // Second.
                                    /// <summary>Third.</summary>
                                    {|RH3201://|}
                                    int _d;

                                    void M()
                                    {
                                        /// First.

                                        {|RH3201://|}
                                        /// Second.
                                        M();
                                    }

                                    {|RH3201:///|}
                                    // First.
                                    /// <summary>Second.</summary>
                                    int _e;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>First.</summary>

                                     // Second.
                                     /// <summary>Third.</summary>
                                     int _a;

                                     /// <summary>First.</summary>
                                 #pragma warning disable CS0169
                                     /// <summary>Second.</summary>
                                     int _b;

                                     /// <summary>First.</summary>
                                     // Second.
                                     /// <summary>Third.</summary>
                                     int _c;

                                     /// <summary>First.</summary>
                                     // Second.
                                     /// <summary>Third.</summary>
                                     int _d;

                                     void M()
                                     {
                                         /// First.

                                         /// Second.
                                         M();
                                     }

                                     // First.
                                     /// <summary>Second.</summary>
                                     int _e;
                                 }
                                 """;

        await VerifyCodeFixInDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies a comment that starts with <c>/***</c> counts as a comment with text between two documentation comments and as
    /// no documentation comment in front of the empty one, as a comment of four slashes does, so the fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task FixIsOfferedNextToAnOrdinaryCommentThatLooksLikeDocumentation(string endOfLine, DocumentationMode documentationMode)
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>First.</summary>

                                    {|RH3201://|}
                                    /*** Second. ***/
                                    /// <summary>Third.</summary>
                                    int _a;

                                    /*** First. ***/
                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _b;

                                    //// First.
                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _c;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>First.</summary>

                                     /*** Second. ***/
                                     /// <summary>Third.</summary>
                                     int _a;

                                     /*** First. ***/
                                     /// <summary>Second.</summary>
                                     int _b;

                                     //// First.
                                     /// <summary>Second.</summary>
                                     int _c;
                                 }
                                 """;

        await VerifyCodeFixInDocumentationMode(testCode, fixedCode, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies Fix All leaves the empty comments that detach a documentation comment as written and reported, and removes the
    /// other empty comments of the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllLeavesTheEmptyCommentsThatDetachADocumentationComment()
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH3201://|}

                                    /// <summary>First.</summary>
                                    {|RH3201:/* */|} {|RH3201:/* */|}
                                    /// <summary>Second.</summary>
                                    int _b; {|RH3201://|}
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /// <summary>First.</summary>
                                     {|RH3201:/* */|} {|RH3201:/* */|}
                                     /// <summary>Second.</summary>
                                     int _b;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies Fix All removes the empty first line of a <c>///</c> comment that documents nothing and leaves its empty last line and the
    /// empty comment behind it, which both keep the text between them from documenting the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-009")]
    [Requirement("SHARED-COMMENT-003")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllRemovesOnlyTheEmptyLineInFrontOfTheTextOfADetachedComment()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201:///|}
                                    /// First.
                                    {|RH3201:///|}

                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _a;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /// First.
                                     {|RH3201:///|}

                                     {|RH3201://|}
                                     /// <summary>Second.</summary>
                                     int _a;
                                 }
                                 """;

        await VerifyEachFixAllApplicationWithEndOfLine([testCode, fixedCode], "\n");
        await VerifyEachFixAllApplicationWithEndOfLine([testCode, fixedCode], "\r\n");
        await VerifyNoCodeFixIsOffered(fixedCode, DocumentationMode.Parse);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the code fix is offered for the first diagnostic marked in the source and for none of the others
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOnlyTheFirstFixIsOffered(string source, DocumentationMode documentationMode)
    {
        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> spans);

        var diagnosticSpans = spans[RH3201CommentsMustContainTextAnalyzer.DiagnosticId].OrderBy(span => span.Start)
                                                                                       .ToList();

        for (var index = 0; index < diagnosticSpans.Count; index++)
        {
            var diagnosticSpan = diagnosticSpans[index];
            var actions = await GetCodeFixActionsAsync(plainSource,
                                                       RH3201CommentsMustContainTextAnalyzer.DiagnosticId,
                                                       root => Location.Create(root.SyntaxTree, diagnosticSpan),
                                                       documentationMode);

            Assert.HasCount(index == 0 ? 1 : 0,
                            actions,
                            $"Code fixes offered for the comment at {diagnosticSpan} in documentation mode {documentationMode}.");
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and that the fix removes each of them, one after another and with one Fix
    /// All application unless stated otherwise, with the syntax tree parsed in the given documentation mode
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="fixedSource">Expected result, on which nothing is reported</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="fixAllIterations">Number of Fix All applications</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixInDocumentationMode(string source,
                                                               string fixedSource,
                                                               string endOfLine,
                                                               DocumentationMode documentationMode,
                                                               int fixAllIterations = 1)
    {
        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         test.NumberOfFixAllIterations = fixAllIterations;
                         test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                  projectId,
                                                                                                                  documentationMode));
                     });
    }

    /// <summary>
    /// Verifies the fix is withheld for the empty comments in a class body, in every documentation mode, under LF and
    /// CRLF
    /// </summary>
    /// <param name="lines">Lines of the class body</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixIsWithheldInEveryDocumentationMode(string lines)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var source = ConvertEndOfLine($"class C\n{{\n{lines}\n}}", endOfLine);

            await VerifyNoCodeFixIsOffered(source, DocumentationMode.Parse);
            await VerifyNoCodeFixIsOffered(source, DocumentationMode.None);
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>First.</summary>

                                    {|#0://|}
                                    // Second.
                                    /// <summary>Third.</summary>
                                    int _a;

                                    /// <summary>First.</summary>
                                    // Second.
                                    /// <summary>Third.</summary>
                                    {|#1://|}
                                    int _b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>First.</summary>

                                     // Second.
                                     /// <summary>Third.</summary>
                                     int _a;

                                     /// <summary>First.</summary>
                                     // Second.
                                     /// <summary>Third.</summary>
                                     int _b;
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}