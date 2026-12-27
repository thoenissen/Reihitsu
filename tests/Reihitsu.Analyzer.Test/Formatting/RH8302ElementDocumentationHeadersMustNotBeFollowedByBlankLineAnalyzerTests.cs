using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer"/> and <see cref="RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzerTests : BatchCodeFixTestsBase<RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer, RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a multi-line documentation comment directly attached to its declaration is clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyNoDiagnosticsForCleanMultiLineDocumentation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /** <summary>
                                     * Summary.
                                     * </summary> */
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a dangling multi-line documentation comment followed by an LF does not produce a
    /// zero-length diagnostic at the end of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDanglingMultiLineDocumentationWithLfDoesNotProduceDiagnostic()
    {
        const string testData = "/** <summary>Dangling.</summary> */\n";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a dangling multi-line documentation comment followed by a CRLF does not produce a
    /// zero-length diagnostic at the end of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDanglingMultiLineDocumentationWithCrlfDoesNotProduceDiagnostic()
    {
        const string testData = "/** <summary>Dangling.</summary> */\r\n";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-003")]
    [Requirement("RH8302-004")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                {|#0:
                                |}    void Method()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Summary.
                                     /// </summary>
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a blank line after a multi-line documentation comment is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-003")]
    [Requirement("RH8302-004")]
    public async Task VerifyMultiLineDocumentationIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /** <summary>
                                     * Summary.
                                     * </summary> */
                                {|#0:
                                |}    void Method()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /** <summary>
                                      * Summary.
                                      * </summary> */
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that one code-fix action removes a complete run of blank lines after documentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    public async Task VerifyMultipleBlankLinesAreRemovedByOneCodeFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /** <summary>Summary.</summary> */


                                    void Method()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /** <summary>Summary.</summary> */
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(testData);

        Assert.AreEqual(fixedData, actual);
        await Verify(actual);
    }

    /// <summary>
    /// Verifies that raw-string content does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyRawStringContentDoesNotProduceDiagnostics()
    {
        const string testData = """"
                                internal class TestClass
                                {
                                    private const string Value = """
                                                                 /// <summary>
                                                                 /// Summary.
                                                                 /// </summary>
                                                                 
                                                                 body
                                                                 """;
                                }
                                """";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an ordinary four-slash comment followed by a blank line does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyFourSlashCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    //// Ordinary comment.

                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the blank line after a four-slash fenced-out code block is not flagged as following a
    /// documentation header, so its legitimate separator before a real documentation block survives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyBlankLineAfterFourSlashBlockDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                {
                                    ////int old;
                                    ////int older;

                                    /// <summary>
                                    /// Does X.
                                    /// </summary>
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that documentation-like text in multi-line comments does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyMultiLineCommentsDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /*
                                    /// Not documentation

                                    comment text
                                    */
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that documentation-like text in disabled regions does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyDisabledTextDoesNotProduceDiagnostics()
    {
        const string testData = """
                                #if false
                                /// Not documentation

                                internal class DisabledClass
                                {
                                }
                                #endif
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that documentation lines are ignored when documentation mode is disabled
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// Summary.

                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a blank line after a documentation comment is reported whatever follows it: the declaration,
    /// an ordinary comment, another documentation comment, or a preprocessor directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-003")]
    public async Task VerifyBlankLinesAfterDocumentationCommentsAreReportedWhateverFollows()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// First
                                    /// </summary>
                                {|#0:
                                |}    int A;

                                    /** <summary>Second</summary> */
                                {|#1:
                                |}    int B;

                                    /// <summary>
                                    /// Third
                                    /// </summary>
                                {|#2:
                                |}    // Ordinary comment
                                    int C1;

                                    /// <remarks>Remarks</remarks>
                                {|#3:
                                |}    /// <summary>Fourth</summary>
                                    int D;

                                    /// <summary>Fifth</summary>
                                {|#4:
                                |}#if !NEVER
                                    int E;
                                #endif
                                }
                                """;

        await Verify(testData, Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that a documentation comment followed directly by its next line, a delimited documentation comment
    /// whose line continues after it, a four-slash comment, and a block comment are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyOtherCommentsAndPositionsDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// First
                                    /// </summary>
                                    int A;

                                    /** <summary>Second</summary> */ // Note

                                    int B;

                                    ////

                                    int C1;

                                    /*
                                    /// Not documentation
                                    */

                                    int D;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a run of several blank lines is reported as one diagnostic covering every line of the run
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-003")]
    public async Task VerifyRunOfBlankLinesIsReportedAsOneDiagnostic()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// First
                                    /// </summary>
                                {|#0:

                                |}    int A;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the white space on a blank line belongs to the reported run and is removed with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-003")]
    [Requirement("RH8302-004")]
    public async Task VerifyWhitespaceOnBlankLineIsPartOfTheReportedRun()
    {
        var testData = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                                   /// <summary>First</summary>
                                               {|#0:····
                                               |}    int A;
                                               }
                                               """);
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>First</summary>
                                     int A;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix removes the reported runs after both documentation comment forms and changes nothing else
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    public async Task VerifyFixRemovesTheBlankLines()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// First
                                    /// </summary>
                                {|#0:

                                |}    int A;

                                    /** <summary>Second</summary> */
                                {|#1:
                                |}    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>
                                     /// First
                                     /// </summary>
                                     int A;

                                     /** <summary>Second</summary> */
                                     int B;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix removes a run of blank lines in a CRLF document and keeps the CRLF line endings of the
    /// remaining lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    public async Task VerifyFixRemovesTheBlankLinesWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// First
                                    /// </summary>


                                    int A;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>
                                     /// First
                                     /// </summary>
                                     int A;
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies the specification example: the blank line after a documentation comment written behind code is
    /// reported, and the fix removes it while the comment stays behind the code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-004")]
    public async Task VerifySpecificationExampleBlankLineAfterCommentWrittenBehindCodeIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>D</summary>
                                {|RH8302:
                                |}    int D;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>D</summary>
                                     int D;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a run of two blank lines after a multi-line documentation comment written behind code is reported
    /// as one diagnostic and removed by one fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-003")]
    [Requirement("RH8302-004")]
    public async Task VerifyRunAfterMultiLineCommentWrittenBehindCodeIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>
                                    /// D
                                    /// </summary>
                                {|RH8302:

                                |}    int D;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>
                                     /// D
                                     /// </summary>
                                     int D;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of a blank line after a documentation comment written behind code keeps the line endings
    /// of a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-004")]
    public async Task VerifyFixAfterCommentWrittenBehindCodeWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>D</summary>
                                {|RH8302:
                                |}    int D;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>D</summary>
                                     int D;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example: the blank line between a documentation comment and an active region or
    /// end-region directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifySpecificationExampleBlankLineBeforeRegionDirectiveDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    int A;

                                    /// <summary>Sixth</summary>

                                    #region R

                                    int F;

                                    /// <summary>Seventh</summary>

                                    #endregion // R

                                    int G;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the blank line between a documentation comment and a region directive is not reported in a CRLF
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyBlankLineBeforeRegionDirectiveDoesNotProduceDiagnosticsWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int A;

                                    /// <summary>
                                    /// Sixth
                                    /// </summary>

                                    #region R

                                    int F;

                                    #endregion // R
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a run of two blank lines between a documentation comment and a region directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyRunOfBlankLinesBeforeRegionDirectiveDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    int A;

                                    /// <summary>Sixth</summary>


                                    #region R

                                    int F;

                                    /// <summary>Seventh</summary>


                                    #endregion // R
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the blank line between a delimited documentation comment and a region directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task VerifyBlankLineBetweenDelimitedCommentAndRegionDirectiveDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    int A;

                                    /** <summary>Sixth</summary> */

                                    #region R

                                    int F;

                                    #endregion // R
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the blank line between a documentation comment and a preprocessor directive other than a region
    /// directive is still reported, next to the region directive whose blank line is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-002")]
    public async Task VerifyBlankLineBeforeOtherDirectiveIsReportedNextToRegionDirective()
    {
        const string testData = """
                                class C
                                {
                                    int A;

                                    /// <summary>Sixth</summary>

                                    #region R

                                    /// <summary>Seventh</summary>
                                {|RH8302:
                                |}#if !NEVER
                                    int F;
                                #endif

                                    #endregion // R
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the blank line between a documentation comment behind an opening brace and a region directive is not reported,
    /// while the one in front of code is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-002")]
    public async Task VerifyBlankLineBetweenCommentBehindBraceAndRegionDirectiveDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                { /** a */

                                    #region R

                                    int _x;

                                    #endregion // R
                                }

                                class D
                                { /** a */
                                {|RH8302:
                                |}    int _x;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a blank line below a comment of either form that documents nothing is not reported behind a using
    /// directive, a statement, and a field whose comment an ordinary comment detaches
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    public async Task SpecExampleBlankLineBelowACommentThatDocumentsNothingIsNotReported()
    {
        const string testData = """
                                using System.Text; /// text

                                using Microsoft.Win32;

                                class C
                                {
                                    int _a; /// detached

                                    // note
                                    /// <summary>B</summary>
                                    int _b;

                                    void M(int a)
                                    {
                                        a++; /// one

                                        a--; /** two */

                                        return;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of RH8302-002: the blank lines below comments on lines of their own that document nothing are not reported, one
    /// that an ordinary comment detaches from the documentation of a field included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-002")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task SpecExampleBlankLinesBelowCommentsThatDocumentNothingAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        /** x */

                                        a--;

                                        /// y

                                        a++;
                                    }

                                    [Obsolete]

                                    /** z */

                                    void N()
                                    {
                                    }

                                    int _a;

                                    /// detached

                                    // note
                                    /// <summary>B</summary>
                                    int _b;
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies that next to comments that document nothing, inside a parameter list and in front of a closing brace, only the blank line below
    /// the documentation of a field is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8302-001")]
    [Requirement("RH8302-002")]
    public async Task OnlyTheBlankLineBelowTheDocumentationOfAFieldIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void N(int a,

                                          /** v */

                                          int b)
                                    {
                                        a++;

                                        /// first

                                        /// second

                                    }

                                    /** documents _b */
                                {|RH8302:
                                |}    int _b;
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>First.</summary>
                                {|#0:

                                |}    void First()
                                    {
                                    }

                                    /** <summary>Second.</summary> */
                                {|#1:

                                |}    void Second()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>First.</summary>
                                     void First()
                                     {
                                     }

                                     /** <summary>Second.</summary> */
                                     void Second()
                                     {
                                     }
                                 }
                                 """;

        // Verifies that Fix All removes complete blank-line runs after both documentation-comment forms in one iteration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}