using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer"/> and <see cref="RH8303ElementDocumentationHeaderMustBePrecededByBlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzerTests : BatchCodeFixTestsBase<RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer, RH8303ElementDocumentationHeaderMustBePrecededByBlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }

                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    {|#0:///|} <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void First()
                                     {
                                     }
                                 
                                     /// <summary>
                                     /// Summary.
                                     /// </summary>
                                     void Second()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that documentation at the beginning of a scope does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAtStartOfScopeDoesNotProduceDiagnostics()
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
    /// Verifies that an ordinary four-slash comment after code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFourSlashCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    //// Ordinary comment.
                                    void Second()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header immediately following an ordinary comment does not produce diagnostics,
    /// because the formatter never inserts a blank line between two adjacent comment blocks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-003")]
    public async Task VerifyDocumentationHeaderAfterOrdinaryCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }

                                    // Note about the method.
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header immediately following a preprocessor directive does not produce
    /// diagnostics, matching the directive-adjacent exemption RH5020 applies
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-003")]
    public async Task VerifyDocumentationHeaderAfterDirectiveDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                #if DEBUG
                                    void First()
                                    {
                                    }
                                #endif
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header immediately following an ordinary block comment does not produce
    /// diagnostics, because the formatter treats the block comment as the first comment of the trivia block and never
    /// inserts a blank line between it and the following header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-003")]
    public async Task VerifyDocumentationHeaderAfterBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }

                                    /* legacy note */
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header following a string literal whose trailing line only looks like a
    /// preprocessor directive is still flagged and fixed, because the formatter inserts the blank line there — the
    /// exemption must read the preceding construct from trivia, not from line text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyDocumentationHeaderAfterStringContentResemblingDirectiveProducesDiagnostic()
    {
        const string testData = """"
                                public class C
                                {
                                    private const string X = @"line1
                                #endif";
                                    {|#0:///|} <summary>
                                    /// Summary.
                                    /// </summary>
                                    public void M()
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 public class C
                                 {
                                     private const string X = @"line1
                                 #endif";

                                     /// <summary>
                                     /// Summary.
                                     /// </summary>
                                     public void M()
                                     {
                                     }
                                 }
                                 """";

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the inserted blank line matches the document's detected CRLF end-of-line sequence instead of
    /// <see cref="System.Environment.NewLine"/>, so the fix does not introduce mixed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-005")]
    public async Task VerifyInsertedBlankLineUsesDetectedCarriageReturnLineFeedEndOfLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                }
                                """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.DoesNotContain("\n", fixedSource.Replace("\r\n", string.Empty));
    }

    /// <summary>
    /// Verifies that documentation-like text in multi-line comments does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyMultiLineCommentsDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /*
                                    comment text
                                    /// Not documentation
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
    public async Task VerifyDisabledTextDoesNotProduceDiagnostics()
    {
        const string testData = """
                                #if false
                                internal class FirstClass
                                {
                                }
                                /// Not documentation
                                internal class SecondClass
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
    [Requirement("RH8303-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    /// Summary.
                                    void Second()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that delimited XML documentation headers are detected and fixed without an RH5020 overlap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyDelimitedDocumentationHeaderIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    {|#0:/**|} <summary>Second.</summary> */
                                    void Second()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void First()
                                     {
                                     }

                                     /** <summary>Second.</summary> */
                                     void Second()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that mixed consecutive documentation forms produce one diagnostic for the block boundary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-003")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyMixedDocumentationFormsProduceOneDiagnostic()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    {|#0:///|} <summary>First part.</summary>
                                    /** <remarks>Continuation.</remarks> */
                                    void Second()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void First()
                                     {
                                     }

                                     /// <summary>First part.</summary>
                                     /** <remarks>Continuation.</remarks> */
                                     void Second()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation header directly after an opening brace with a trailing block comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterOpeningBraceWithTrailingBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { /* a */
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header directly after an opening brace with a trailing block comment does not produce diagnostics under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterOpeningBraceWithTrailingBlockCommentDoesNotProduceDiagnosticsWithCarriageReturnLineFeed()
    {
        const string testData = """
                                public class C
                                { /* a */
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a documentation header directly after an opening brace with a trailing line comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterOpeningBraceWithTrailingLineCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { // a
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header directly after an opening brace with a multi-line trailing block comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterOpeningBraceWithMultiLineTrailingBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { /* a
                                    b */
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header after an opening brace with a multi-line trailing block comment does not produce diagnostics under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterOpeningBraceWithMultiLineTrailingBlockCommentDoesNotProduceDiagnosticsWithCarriageReturnLineFeed()
    {
        const string testData = """
                                public class C
                                { /* a
                                    b */
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a documentation header on a nested block-bodied scope after an opening brace with a trailing block comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterNamespaceOpeningBraceWithTrailingBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                namespace N
                                { /* a */
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public class C
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delimited documentation header directly after an opening brace with a trailing block comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDelimitedDocumentationAfterOpeningBraceWithTrailingBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { /* a */
                                    /** <summary>Doc.</summary> */
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delimited documentation header directly after an opening brace with a trailing line comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDelimitedDocumentationAfterOpeningBraceWithTrailingLineCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { // a
                                    /** <summary>Doc.</summary> */
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delimited documentation header after an opening brace with a multi-line trailing block comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDelimitedDocumentationAfterOpeningBraceWithMultiLineTrailingBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { /* a
                                    b */
                                    /** <summary>Doc.</summary> */
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delimited documentation header after an opening brace with a multi-line trailing block comment does not produce diagnostics under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDelimitedDocumentationAfterOpeningBraceWithMultiLineTrailingBlockCommentDoesNotProduceDiagnosticsWithCarriageReturnLineFeed()
    {
        const string testData = """
                                public class C
                                { /* a
                                    b */
                                    /** <summary>Doc.</summary> */
                                    public int P { get; set; }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the continuation lines of a documentation header that starts behind an opening brace do not produce
    /// diagnostics, so the documentation is not split by an inserted blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationStartingBehindOpeningBraceDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header on an enum member after an opening brace with a trailing block comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterEnumOpeningBraceWithTrailingBlockCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public enum E
                                { /* a */
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    A,
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header after an opening brace whose trailing line comment also ends with a brace does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyDocumentationAfterOpeningBraceWithTrailingCommentEndingInBraceDoesNotProduceDiagnostics()
    {
        const string testData = """
                                public class C
                                { // {
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation header after a member whose trailing comment ends with a brace is flagged and fixed,
    /// because only an opening brace token, not text that looks like one, opens a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyDocumentationAfterMemberWithTrailingCommentEndingInBraceProducesDiagnostic()
    {
        const string testData = """
                                public class C
                                {
                                    public int A; // {
                                    {|#0:///|} <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public int A; // {

                                     /// <summary>
                                     /// Doc.
                                     /// </summary>
                                     public int P { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a delimited documentation header after a member whose trailing comment ends with a brace is flagged and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyDelimitedDocumentationAfterMemberWithTrailingCommentEndingInBraceProducesDiagnostic()
    {
        const string testData = """
                                public class C
                                {
                                    public int A; // {
                                    {|#0:/**|} <summary>Doc.</summary> */
                                    public int P { get; set; }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public int A; // {

                                     /** <summary>Doc.</summary> */
                                     public int P { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation header after a closing brace whose trailing comment ends with an opening brace is flagged and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyDocumentationAfterClosingBraceWithTrailingCommentEndingInBraceProducesDiagnostic()
    {
        const string testData = """
                                public class C
                                {
                                    public void M()
                                    {
                                    } // {
                                    {|#0:///|} <summary>
                                    /// Doc.
                                    /// </summary>
                                    public int P { get; set; }
                                }
                                """;
        const string fixedData = """
                                 public class C
                                 {
                                     public void M()
                                     {
                                     } // {

                                     /// <summary>
                                     /// Doc.
                                     /// </summary>
                                     public int P { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in front of a statement of a switch section documents nothing and is not reported, directly behind the switch
    /// label and behind another statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task CommentBehindASwitchLabelIsNotReported()
    {
        const string testCode = """
                                public class C
                                {
                                    public void M(int v)
                                    {
                                        switch (v)
                                        {
                                            case 1:
                                                /// <summary>Doc.</summary>
                                                v++;
                                                /** second */
                                                break;
                                        }
                                    }
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies that documentation comments directly below a line that is not blank are reported on their opening,
    /// below a using directive, a member, a member with a comment behind it, and an enum member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    public async Task VerifyDocumentationCommentsBelowNonBlankLinesAreReported()
    {
        const string testData = """
                                using System;
                                {|#0:///|} <summary>
                                /// Type
                                /// </summary>
                                class C
                                {
                                    /// <summary>First</summary>
                                    int A;
                                    {|#1:///|} <summary>Second</summary>
                                    int B;
                                    int D; // Note
                                    {|#2:/**|} <summary>Third</summary> */
                                    int E;

                                    enum Kind
                                    {
                                        First,
                                        {|#3:///|} <summary>Second</summary>
                                        Second,
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that the first documentation comment of a block, also after a comment behind the opening brace, and a
    /// documentation comment on the first line of the file are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    public async Task VerifyFirstDocumentationCommentOfBlockOrFileDoesNotProduceDiagnostics()
    {
        const string testData = """
                                /// <summary>Type</summary>
                                class C
                                {
                                    /// <summary>First</summary>
                                    int A;
                                }

                                namespace N
                                { // Note
                                    /** <summary>Type</summary> */
                                    class D
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation comment directly after an ordinary comment, a block comment, a region
    /// directive, or another documentation comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-003")]
    public async Task VerifyDocumentationCommentAfterCommentOrDirectiveDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    int A;
                                    // Ordinary comment
                                    /// <summary>First</summary>
                                    int B;
                                    /* Block comment */
                                    /// <summary>Second</summary>
                                    int D;
                                #region Values
                                    /// <summary>Third</summary>
                                    int E;
                                #endregion
                                    /** <summary>Fourth</summary> */
                                    int F;

                                    /** <summary>Fifth</summary> */
                                    /// <remarks>Remarks</remarks>
                                    int G;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix inserts one empty line above the reported line of both documentation comment forms
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-005")]
    public async Task VerifyFixInsertsOneEmptyLineAboveTheComment()
    {
        const string testData = """
                                class C
                                {
                                    int A;
                                    {|#0:///|} <summary>
                                    /// First
                                    /// </summary>
                                    int B;
                                    int D; // Note
                                    {|#1:/**|} <summary>Second</summary> */
                                    int E;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>
                                     /// First
                                     /// </summary>
                                     int B;
                                     int D; // Note

                                     /** <summary>Second</summary> */
                                     int E;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix inserts a CRLF line break without indentation above a delimited documentation comment in
    /// a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-005")]
    public async Task VerifyFixInsertsEmptyLineAboveDelimitedCommentWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int A;
                                    /** <summary>Second</summary> */
                                    int E;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /** <summary>Second</summary> */
                                     int E;
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies the specification example: a multi-line documentation comment written behind code is reported on its
    /// first slashes only, and the fix moves it onto a line of its own below one empty line, in one pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-006")]
    public async Task VerifySpecificationExampleCommentWrittenBehindCodeIsMovedOntoItsOwnLine()
    {
        const string testData = """
                                class C
                                {
                                    int A; {|RH8303:///|} <summary>
                                    /// B</summary>
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>
                                     /// B</summary>
                                     int B;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static test =>
                            {
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies that a single-line documentation comment written behind code is reported on its slashes and moved onto
    /// a line of its own below one empty line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-004")]
    [Requirement("RH8303-006")]
    public async Task VerifySingleLineCommentWrittenBehindCodeIsMovedOntoItsOwnLine()
    {
        const string testData = """
                                class C
                                {
                                    int A; {|RH8303:///|} <summary>B</summary>
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>B</summary>
                                     int B;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static test =>
                            {
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies the specification example: a documentation comment written behind an opening brace is the first
    /// documentation comment of its block and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-002")]
    public async Task VerifySpecificationExampleCommentWrittenBehindOpeningBraceDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                { /// <summary>A</summary>
                                    int A;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a documentation comment written behind the closing brace of a method is reported and moved onto a
    /// line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-006")]
    public async Task VerifyCommentWrittenBehindClosingBraceIsMovedOntoItsOwnLine()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                    } {|RH8303:///|} <summary>B</summary>
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }

                                     /// <summary>B</summary>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix removes every white-space character between the code and the moved comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-006")]
    public async Task VerifyFixRemovesWhiteSpaceBetweenCodeAndMovedComment()
    {
        var testData = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                                   int A;····{|RH8303:///|} <summary>B</summary>
                                                   int B;
                                               }
                                               """);
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>B</summary>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the moved comment is indented with the white space in front of the declaration's first token, also
    /// when the declaration starts with an attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-006")]
    public async Task VerifyMovedCommentTakesTheColumnOfTheAttributeList()
    {
        const string testData = """
                                class C
                                {
                                    int A; {|RH8303:///|} <summary>B</summary>
                                    [System.Obsolete]
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>B</summary>
                                     [System.Obsolete]
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the moved comment is indented with the white space in front of the declaration, not with that in
    /// front of the code it was written behind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-006")]
    public async Task VerifyMovedCommentTakesTheIndentationOfTheDeclaration()
    {
        const string testData = """
                                namespace N
                                {
                                    class C
                                    {
                                        int A; {|RH8303:///|} <summary>
                                        /// B
                                        /// </summary>
                                            int B;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C
                                     {
                                         int A;

                                             /// <summary>
                                         /// B
                                         /// </summary>
                                             int B;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of a comment written behind code inside a namespace writes the two indentation levels of
    /// the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-006")]
    public async Task VerifyCommentWrittenBehindCodeInNamespaceIsMovedOntoItsOwnLine()
    {
        const string testData = """
                                namespace N
                                {
                                    class C
                                    {
                                        int A; {|RH8303:///|} <summary>B</summary>
                                        int B;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C
                                     {
                                         int A;

                                         /// <summary>B</summary>
                                         int B;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of a comment written behind code writes every line break in the line ending of a CRLF
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-006")]
    public async Task VerifyCommentWrittenBehindCodeIsMovedWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int A; {|RH8303:///|} <summary>
                                    /// B</summary>
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>
                                     /// B</summary>
                                     int B;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that Fix All moves two comments written behind code and inserts the empty line above a comment that
    /// starts its own line, in one document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-005")]
    [Requirement("RH8303-006")]
    public async Task VerifyFixAllMovesCommentsWrittenBehindCodeNextToCommentOnItsOwnLine()
    {
        const string testData = """
                                class C
                                {
                                    int A; {|RH8303:///|} <summary>B</summary>
                                    int B;
                                    {|RH8303:///|} <summary>D</summary>
                                    int D; {|RH8303:///|} <summary>
                                    /// E
                                    /// </summary>
                                    int E;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A;

                                     /// <summary>B</summary>
                                     int B;

                                     /// <summary>D</summary>
                                     int D;

                                     /// <summary>
                                     /// E
                                     /// </summary>
                                     int E;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that documentation that is the first content of a record's parameter list and of a
    /// type parameter list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task FirstParameterAndFirstTypeParameterDocumentationIsNotReported()
    {
        const string testData = """
                                public record R(
                                    /// <summary>first</summary>
                                    int A,
                                    int B);

                                class C
                                {
                                    void M<
                                        /// <summary>first</summary>
                                        T>()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies under CRLF line endings that documentation that is the first content of a record's
    /// parameter list and of a type parameter list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task FirstParameterAndFirstTypeParameterDocumentationIsNotReportedWithCarriageReturnLineFeed()
    {
        const string testData = """
                                public record R(
                                    /// <summary>first</summary>
                                    int A,
                                    int B);

                                class C
                                {
                                    void M<
                                        /// <summary>first</summary>
                                        T>()
                                    {
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that documentation syntax that is the first content behind the <c>&lt;</c> of a
    /// type argument list, the opening parenthesis of an argument list, and the opening bracket of a collection expression
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task FirstDocumentationBehindTypeArgumentArgumentOrCollectionOpenerIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    List<
                                        /// <summary>x</summary>
                                        int> M(int a)
                                    {
                                        M(
                                            /// <summary>x</summary>
                                            a);
                                        int[] b = [
                                            /// <summary>x</summary>
                                            1,
                                        ];
                                        return null;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that documentation behind the comma of an enum member is reported, and that the fix inserts the blank line above it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-002")]
    public async Task DocumentationBehindTheCommaOfAnEnumMemberIsReportedAndFixed()
    {
        const string testCode = """
                                enum E
                                {
                                    First,
                                    {|RH8303:///|} <summary>Second</summary>
                                    Second
                                }
                                """;
        const string fixedCode = """
                                 enum E
                                 {
                                     First,

                                     /// <summary>Second</summary>
                                     Second
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that comments on type parameters document nothing and are not reported, behind the <c>&lt;</c> as behind a comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-002")]
    public async Task CommentsInATypeParameterListAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M<
                                        /// <summary>first</summary>
                                        T,
                                        /// <summary>second</summary>
                                        U>()
                                    {
                                    }
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies that documentation that is the first content behind an opening parenthesis is not reported when a comment
    /// follows the parenthesis on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task FirstParameterDocumentationBelowTrailingCommentOfOpeningParenthesisIsNotReported()
    {
        const string testData = """
                                public record R( // note
                                    /// <summary>first</summary>
                                    int A,
                                    int B);
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment that is the first content behind an opening parenthesis is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task FirstParameterDelimitedDocumentationIsNotReported()
    {
        const string testData = """
                                public record R(
                                    /** <summary>first</summary> */
                                    int A,
                                    int B);
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>///</c> comments behind code that document nothing are not reported behind a using directive, a
    /// statement, an argument's comma, an accessor, and a field whose comment an ordinary comment detaches
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    public async Task SpecExampleCommentsBehindCodeThatDocumentNothingAreNotReported()
    {
        const string testData = """
                                using System.Linq; /// linq
                                using System.Text;

                                class C
                                {
                                    int _a; /// detached

                                    // note
                                    /// <summary>B</summary>
                                    int _b;

                                    int P
                                    {
                                        get; /// getter
                                        set;
                                    }

                                    int M(int a, int b)
                                    {
                                        a++; /// one
                                        a = M(a, /// two
                                              b);

                                        return a;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: the line of the declaration begins inside a comment, behind a tab, so the moved
    /// documentation comment starts behind one space, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8303-006")]
    [Requirement("SHARED-FIX-016")]
    public async Task SpecExampleTheMovedCommentCopiesATabInsideACommentAsASpace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _x; {|RH8303:///|} <summary>S</summary>
                                  /* a
                              →*/ int _y;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _x;

                                    /// <summary>S</summary>
                                       /* a
                                   →*/ int _y;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH8303-001: comments on lines of their own that document nothing are not reported next to one that documents a
    /// field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task SpecExampleCommentsOnTheirOwnLineThatDocumentNothingAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /// <c>x</c>
                                        a--;
                                        /** y */
                                        a++;
                                        /** z */ a--;
                                    }

                                    [Obsolete]
                                    /** w */
                                    void N()
                                    {
                                    }

                                    int _a;
                                    {|RH8303:/**|} documents _b */
                                    int _b;
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies the example of RH8303-002: documentation behind the comma of an enum member is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-002")]
    public async Task SpecExampleDocumentationBehindTheCommaOfAnEnumMemberIsReported()
    {
        const string testCode = """
                                enum E
                                {
                                    First,
                                    {|RH8303:///|} <summary>Second</summary>
                                    Second
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies the example of RH8303-002: comments on a parameter, a type parameter, an argument, a type argument, and a collection element
    /// document nothing and are not reported, behind the opening token as behind a comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-002")]
    public async Task SpecExampleCommentsInListsAreNotReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                public record R(
                                    /// <summary>first</summary>
                                    int A,
                                    /// <summary>second</summary>
                                    int B);

                                class C
                                {
                                    List<
                                        /// <summary>x</summary>
                                        int> M<
                                        /// <summary>x</summary>
                                        T>(int a)
                                    {
                                        M<int>(
                                            /// <summary>x</summary>
                                            a);
                                        int[] b = [
                                            /// <summary>x</summary>
                                            1,
                                        ];
                                        return null;
                                    }
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies the example of SHARED-DIAG-010: the documentation of a declaration below text the parser skips is reported although the formatter
    /// leaves it without a blank line, an ordinary comment there is not reported, and the fix inserts the empty line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8303-001")]
    [Requirement("RH8303-005")]
    public async Task SpecExampleDocumentationBelowSkippedTextIsReported(string endOfLine)
    {
        const string testCode = """
                                using System;
                                #pragma foo
                                )
                                // c
                                class C;
                                #pragma foo
                                )
                                {|RH8303:///|} <summary>
                                /// D
                                /// </summary>
                                class D;
                                """;
        const string fixedCode = """
                                 using System;
                                 #pragma foo
                                 )
                                 // c
                                 class C;
                                 #pragma foo
                                 )

                                 /// <summary>
                                 /// D
                                 /// </summary>
                                 class D;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                    {
                                    }
                                    {|#0:///|} <summary>
                                    /// Second.
                                    /// </summary>
                                    void Second()
                                    {
                                    }
                                    {|#1:///|} <summary>
                                    /// Third.
                                    /// </summary>
                                    void Third()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void First()
                                     {
                                     }

                                     /// <summary>
                                     /// Second.
                                     /// </summary>
                                     void Second()
                                     {
                                     }

                                     /// <summary>
                                     /// Third.
                                     /// </summary>
                                     void Third()
                                     {
                                     }
                                 }
                                 """;

        // Two undocumented-to-documented boundaries sit on adjacent members in the same document; each fix
        // only inserts a blank line at its own member's boundary, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}