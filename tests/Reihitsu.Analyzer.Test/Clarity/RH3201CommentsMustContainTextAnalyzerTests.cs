using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3201CommentsMustContainTextAnalyzer"/> and <see cref="RH3201CommentsMustContainTextCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH3201CommentsMustContainTextAnalyzerTests : BatchCodeFixTestsBase<RH3201CommentsMustContainTextAnalyzer, RH3201CommentsMustContainTextCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying empty single-line comment is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("RH3201-005")]
    public async Task EmptySingleLineCommentIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0://|}
                                        var value = 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying single-line comment with only whitespace is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("RH3201-005")]
    public async Task SingleLineCommentWithWhitespaceIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0://   |}
                                        var value = 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty multi-line comment is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("RH3201-005")]
    public async Task EmptyMultiLineCommentIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0:/**/|}
                                        var value = 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying multi-line comment with only whitespace is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("RH3201-005")]
    public async Task MultiLineCommentWithWhitespaceIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0:/*   */|}
                                        var value = 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying valid single-line comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    public async Task ValidSingleLineCommentIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        // This is a valid comment
                                        var value = 1;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying valid multi-line comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    public async Task ValidMultiLineCommentIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        /* This is a valid comment */
                                        var value = 1;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying empty comment after statement is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("RH3201-005")]
    public async Task EmptyCommentAfterStatementIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        var value = 1; {|#0://|}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty multi-line comment with newlines is reported and fixed, and that the fix leaves no empty line behind
    /// the opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task EmptyMultiLineCommentWithNewlinesIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0:/*
                                        */|}
                                        var value = 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty separator lines inside single-line comment blocks are allowed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptySingleLineCommentInsideCommentBlockIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        // Comment 1
                                        //
                                        // Comment 2
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying an empty separator before an ordinary four-slash comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptySingleLineCommentBeforeFourSlashCommentIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        // First
                                        //
                                        //// Second
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying an unterminated multi-line comment at the end of the file is not reported and does not crash the analyzer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-003")]
    public async Task UnterminatedMultiLineCommentAtEndOfFileIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                }
                                /*
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifying an unterminated documentation-style multi-line comment at the end of the file is not reported and does not crash the analyzer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-003")]
    public async Task UnterminatedDocumentationStyleMultiLineCommentAtEndOfFileIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                }
                                /**
                                """;

        await Verify(testCode,
                     test =>
                     {
                         test.CompilerDiagnostics = CompilerDiagnostics.None;
                         test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                     });
    }

    /// <summary>
    /// Verifying an unterminated multi-line comment whose closing slash is missing is not reported and does not crash the analyzer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-003")]
    public async Task UnterminatedSlashStarSlashCommentAtEndOfFileIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                }
                                /*/
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifying a longer unterminated multi-line comment is treated as non-empty and its trailing content is not chopped
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-003")]
    public async Task LongUnterminatedMultiLineCommentWithTrailingContentIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                }
                                /*  hi
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifying the rule whose subject is the text of a comment checks that text and reports a comment without text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-003")]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    public async Task EmptyCommentIsReportedBecauseCommentTextIsTheRuleSubject()
    {
        const string testCode = """
                                class C
                                {
                                    {|#0://|}
                                    int x;
                                }
                                """;

        await Verify(testCode, Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies empty <c>//</c> and <c>/* */</c> comments on their own line and after code are reported over the
    /// whole comment, while a comment with text is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    public async Task EmptyCommentsAreReportedOverTheWholeComment()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201://|}
                                    int _a;
                                    {|RH3201:/* */|}
                                    int _b; {|RH3201://|}
                                    int _c;
                                    // text
                                    int _d;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an empty <c>//</c> line between two <c>//</c> lines and between two <c>////</c> lines is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptyLineInsideBlocksOfSlashCommentsOnMembersIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    //
                                    // Second.
                                    int _a;

                                    //// First.
                                    //
                                    //// Second.
                                    int _b;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an empty <c>//</c> line next to a documentation comment that documents a declaration is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    public async Task EmptyLineNextToADocumentationCommentIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    {|RH3201://|}
                                    /// <summary>Second.</summary>
                                    int _a;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // First.
                                     /// <summary>Second.</summary>
                                     int _a;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix removes a comment that is alone on its line together with the line, and a comment after code
    /// together with the whitespace in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    public async Task FixRemovesTheCommentLineOrTheWhitespaceInFrontOfTheComment()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201://|}
                                    int _a;
                                    {|RH3201:/* */|}
                                    int _b; {|RH3201://|}

                                    int M(int a, int b) => a + {|RH3201:/* */|} b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int _b;

                                     int M(int a, int b) => a + b;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty comment next to a line that holds only a <c>/* */</c> comment is not reported, and neither is an empty
    /// <c>/* */</c> line between two <c>//</c> lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptyCommentsNextToBlockCommentLinesAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    /* First. */
                                    //
                                    // Second.
                                    int _a;

                                    // First.
                                    /* */
                                    // Second.
                                    int _b;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line in front of a member removes the comment
    /// and the space behind it and keeps the indentation of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentInFrontOfAMemberKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201:/**/|} int _a;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix of a whitespace-only block comment that spans several lines behind the opening brace of a type
    /// leaves no empty line behind the brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixOfBlockCommentSpanningSeveralLinesLeavesNoEmptyLine()
    {
        const string testCode = """
                                class C
                                {
                                    /*

                                    */
                                    int _a;
                                }
                                """;

        const string expectedCode = """
                                    class C
                                    {
                                        int _a;
                                    }
                                    """;

        Assert.AreEqual(expectedCode, await ApplyCodeFixAsync(testCode));
    }

    /// <summary>
    /// Verifies an empty comment that alone keeps a keyword and an identifier apart is reported without a code fix,
    /// because removing it would join the two tokens into one identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task CommentBetweenKeywordAndIdentifierIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return{|RH3201:/**/|}a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an empty comment spanning several lines that alone keeps two tokens apart is reported without a code
    /// fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task CommentSpanningSeveralLinesBetweenKeywordAndIdentifierIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int N(int a)
                                    {
                                        return{|RH3201:/*
                                */|}a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies each of two adjacent empty comments that together keep two tokens apart is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task AdjacentCommentsBetweenKeywordAndIdentifierAreReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int O(int a)
                                    {
                                        return{|RH3201:/**/|}{|RH3201:/**/|}a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies Fix All leaves two adjacent empty comments that together keep two tokens apart as written and
    /// reported, and removes the other empty comments of the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task FixAllLeavesAdjacentCommentsBetweenTwoTokensReported()
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH3201://|}
                                    int _b; {|RH3201://|}

                                    int O(int a)
                                    {
                                        return{|RH3201:/**/|}{|RH3201:/**/|}a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int _b;

                                     int O(int a)
                                     {
                                         return{|RH3201:/**/|}{|RH3201:/**/|}a;
                                     }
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
    /// Verifies an empty comment that alone keeps a type keyword and an identifier apart is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task CommentBetweenTypeKeywordAndIdentifierIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int{|RH3201:/**/|}x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an empty comment that alone keeps two operators apart is reported without a code fix, because
    /// removing it would join <c>+</c> and <c>+</c> into <c>++</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task CommentBetweenTwoOperatorsThatWouldMergeIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b) => a+{|RH3201:/**/|}+b;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an empty comment between two tokens that read the same without it is removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task CommentBetweenTokensThatDoNotMergeIsRemoved()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b) => a+{|RH3201:/**/|}b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a, int b) => a+b;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of a comment between a space and an identifier removes the comment alone and keeps the space,
    /// so the keyword and the identifier stay apart
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-007")]
    public async Task FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheWhitespaceInFrontOfIt()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return {|RH3201:/**/|}a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of a comment between a space and an operator removes the comment alone and keeps the space,
    /// so <c>+</c> and <c>+</c> do not join into <c>++</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-007")]
    public async Task FixOfCommentDirectlyInFrontOfAnOperatorKeepsTheWhitespaceInFrontOfIt()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b) => a + {|RH3201:/**/|}+b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a, int b) => a + +b;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of a comment spanning several lines between a space and an identifier removes the comment
    /// alone and keeps the space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-007")]
    public async Task FixOfCommentSpanningSeveralLinesDirectlyInFrontOfAnIdentifierKeepsTheWhitespaceInFrontOfIt()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return {|RH3201:/*
                                */|}a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of a comment between a space and an identifier that a space also follows removes the comment
    /// together with the space in front of it, as when no token follows the comment directly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    [Requirement("RH3201-007")]
    public async Task FixOfCommentWithWhitespaceOnBothSidesRemovesTheWhitespaceInFrontOfIt()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return {|RH3201:/**/|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies Fix All keeps the whitespace in front of a comment directly in front of a token, and removes the
    /// other empty comments of the document with the whitespace in front of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-007")]
    public async Task FixAllKeepsTheWhitespaceInFrontOfACommentDirectlyInFrontOfAToken()
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH3201://|}

                                    int M(int a)
                                    {
                                        return {|RH3201:/**/|}a;
                                    }

                                    int N(int a, int b) => a + {|RH3201:/**/|}+b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     int M(int a)
                                     {
                                         return a;
                                     }

                                     int N(int a, int b) => a + +b;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty <c>//</c> line above a <c>///</c> comment in a method body, which documents nothing, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptyLineAboveTripleSlashCommentInMethodBodyIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        // First.
                                        //
                                        /// Second.
                                        M();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an empty <c>//</c> comment after code between two comment lines is reported and removed, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-005")]
    public async Task TrailingEmptyCommentBetweenCommentLinesIsReportedAndRemoved()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    int _a; {|RH3201://|}
                                    // Second.
                                    int _b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // First.
                                     int _a;
                                     // Second.
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that removing a whitespace-only comment that spans three lines directly behind an opening brace leaves no
    /// empty line behind the brace, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixLeavesNoEmptyLineBehindTheOpeningBraceWhereAMultiLineCommentStood()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH3201:/*

                                        */|}
                                        M();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         M();
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment that touches the code on both sides, where the two tokens read the same
    /// without it, removes the comment alone, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    public async Task FixOfCommentTouchingANumberAndAnOperatorRemovesTheCommentAlone()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return 1{|RH3201:/**/|}+a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return 1+a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of the second of two empty comments at the start of a line, with a space behind it, counts the
    /// first comment as code and removes the second comment together with the space in front of it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    public async Task FixOfSecondCommentWithWhitespaceBehindItCountsTheFirstCommentAsCode()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        /**/ /**/ x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         /**/ x++;
                                     }
                                 }
                                 """;

        await AssertFixOfSecondCommentUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of the second of two empty comments at the start of a line, directly in front of the code,
    /// counts the first comment as code and removes the second comment alone, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-007")]
    public async Task FixOfSecondCommentDirectlyInFrontOfCodeCountsTheFirstCommentAsCode()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        /**/ /**/x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         /**/ x++;
                                     }
                                 }
                                 """;

        await AssertFixOfSecondCommentUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies two adjacent empty comments behind a space and directly in front of an identifier are each removed
    /// alone, so the space in front of the first stays, by the single fixes one after another and by one Fix All
    /// application, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-007")]
    [Requirement("SHARED-FIX-002")]
    public async Task AdjacentCommentsDirectlyInFrontOfAnIdentifierKeepTheWhitespaceInFrontOfThem()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return {|RH3201:/**/|}{|RH3201:/**/|}a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line, directly in front of code, keeps the
    /// indentation of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentDirectlyInFrontOfCodeAtTheStartOfALineKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        {|RH3201:/**/|}x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line, with a space between it and the code,
    /// removes the space with the comment and keeps the indentation of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentFollowedByASpaceAtTheStartOfALineKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        {|RH3201:/* */|} x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment in a document indented with tabs is withheld, because RH5601 reports the
    /// tab
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixOfCommentAtTheStartOfALineIndentedWithTabsIsWithheld()
    {
        const string testCode = "class C\n{\n\tvoid M(int x)\n\t{\n\t\t{|RH3201:/**/|}x++;\n\t}\n}";

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment spanning two lines, which starts an indented line and ends directly in
    /// front of code, removes the comment with its line break, so the code starts in the column the comment started in,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentSpanningTwoLinesDirectlyInFrontOfCodeKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void O(int x)
                                    {
                                        {|RH3201:/*
                                        */|}x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void O(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment spanning two lines, which starts an indented line and ends in front of a
    /// space and code, removes the comment with its line break and the space, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentSpanningTwoLinesFollowedByASpaceAndCodeKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void O(int x)
                                    {
                                        {|RH3201:/*
                                        */|} x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void O(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line in front of a <c>//</c> comment with text
    /// keeps that comment in the column the empty comment started in, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentInFrontOfASingleLineCommentKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void P(int x)
                                    {
                                        {|RH3201:/**/|} // note
                                        x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void P(int x)
                                     {
                                         // note
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line in front of a <c>/* */</c> comment with
    /// text keeps that comment and the code behind it in place, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentInFrontOfABlockCommentKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        {|RH3201:/**/|} /* note */ x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         /* note */ x++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line in front of a <c>///</c> documentation
    /// comment keeps the documentation comment in the column the empty comment started in, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentInFrontOfATripleSlashDocumentationCommentKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201:/**/|} /// <summary>A</summary>
                                    int _a;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>A</summary>
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented line in front of a <c>/** */</c> documentation
    /// comment keeps the documentation comment in the column the empty comment started in, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentInFrontOfADelimitedDocumentationCommentKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201:/**/|} /** <summary>A</summary> */
                                    int _a;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /** <summary>A</summary> */
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment at the start of an indented continuation line keeps the indentation of
    /// that line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentAtTheStartOfAContinuationLineKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return 1
                                            {|RH3201:/**/|}+ a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return 1
                                             + a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of an empty comment in column 0, directly in front of code, leaves the code in column 0, under
    /// LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    public async Task FixOfCommentInColumnZeroLeavesTheCodeInColumnZero()
    {
        const string testCode = "class C\n{\n    void M(int x)\n    {\n{|RH3201:/**/|}x++;\n    }\n}";

        const string fixedCode = "class C\n{\n    void M(int x)\n    {\nx++;\n    }\n}";

        await VerifyCodeFixUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies one Fix All application removes the empty comments at the start of indented lines in front of code,
    /// in front of a space and code, spanning two lines, and in front of a <c>//</c> comment, keeping the indentation of
    /// every line, as the single fixes one after another do, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllKeepsTheIndentationOfEveryLineThatStartsWithAComment()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        {|RH3201:/**/|}x++;
                                    }

                                    void N(int x)
                                    {
                                        {|RH3201:/* */|} x++;
                                    }

                                    void O(int x)
                                    {
                                        {|RH3201:/*
                                        */|}x++;
                                    }

                                    void P(int x)
                                    {
                                        {|RH3201:/**/|} // note
                                        x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         x++;
                                     }

                                     void N(int x)
                                     {
                                         x++;
                                     }

                                     void O(int x)
                                     {
                                         x++;
                                     }

                                     void P(int x)
                                     {
                                         // note
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies two empty comments separated by a space at the start of an indented line, the second directly in front
    /// of code, are removed by one Fix All application as by the single fixes one after another, and the code keeps the
    /// indentation of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTwoCommentsSeparatedByASpaceInFrontOfCodeKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        {|RH3201:/**/|} {|RH3201:/**/|}x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies two adjacent empty comments at the start of an indented line, directly in front of code, are removed by
    /// one Fix All application as by the single fixes one after another, and the code keeps the indentation of the line,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTwoAdjacentCommentsInFrontOfCodeKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void O(int x)
                                    {
                                        {|RH3201:/**/|}{|RH3201:/**/|}x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void O(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies two empty comments separated by a space at the start of an indented line, with a space between the
    /// second and the code, are removed by one Fix All application as by the single fixes one after another, and the
    /// code keeps the indentation of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTwoCommentsWithSpacesBetweenThemAndTheCodeKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        {|RH3201:/**/|} {|RH3201:/**/|} x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty comment spanning two lines at the start of an indented line, followed by a space, a second
    /// empty comment, a space, and code, is removed with the second comment by one Fix All application as by the single
    /// fixes one after another, and the code keeps the indentation of the line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfACommentSpanningTwoLinesAndASecondCommentKeepsTheIndentation()
    {
        const string testCode = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        {|RH3201:/*
                                         */|} {|RH3201:/**/|} x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty comment at the start of an indented line followed by an empty <c>//</c> comment is removed
    /// with that comment and its whole line by one Fix All application, as by the single fixes one after another,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfACommentFollowedByAnEmptySingleLineCommentRemovesTheLine()
    {
        const string testCode = """
                                class C
                                {
                                    void P(int x)
                                    {
                                        {|RH3201:/**/|} {|RH3201://|}
                                        x++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void P(int x)
                                     {
                                         x++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for an empty comment behind code, also behind another comment on
    /// its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineOfTheEmptyCommentDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH3201://|}
                                      a++; /* c */ {|RH3201://|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++;
                                           a++; /* c */
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment of nothing but stars and its delimiters, such as <c>/***/</c>, has the text <c>*</c> and is not reported on a
    /// line of its own, behind code, in front of code, and in front of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task CommentOfNothingButStarsIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    /***/
                                    int _a; /***/

                                    /****/
                                    void M(int a)
                                    {
                                        /***/
                                        a++; /***/

                                        /***/ a--;
                                        a /***/ ++;
                                    }
                                }
                                """;

        await VerifyInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH3201-001: empty <c>///</c> and <c>/** */</c> comments that document nothing are reported on lines of their
    /// own and behind code, while one whose lines hold a <c>*</c> and one that documents a field are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task SpecExampleDocumentationCommentsThatDocumentNothingAreReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|RH3201:///|}
                                        a--;

                                        {|RH3201:///|}
                                        a++;

                                        {|RH3201:/** */|}
                                        a--;
                                        {|RH3201:/** */|} a--;

                                        /**
                                         *
                                         */
                                        a++;
                                    }

                                    /** */
                                    int _a;
                                }
                                """;

        await VerifyInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH3201-002: an empty comment between comment lines, <c>///</c> and <c>/** */</c> ones that document nothing
    /// included, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task SpecExampleEmptyCommentNextToDocumentationCommentsThatDocumentNothingIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        // First.
                                        //
                                        /// Second.
                                        M();

                                        /// First.
                                        //
                                        /// Second.
                                        M();

                                        /** First. */
                                        /* */
                                        // Second.
                                        M();
                                    }
                                }
                                """;

        await VerifyInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH3201-002: an empty line of <c>///</c> or <c>/** */</c> comments that document nothing is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task SpecExampleEmptyLineOfDocumentationCommentsThatDocumentNothingIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        /// First.
                                        ///
                                        /// Second.
                                        M();

                                        // First.
                                        /** */
                                        // Second.
                                        M();

                                        // First.
                                        /* */ /** */
                                        // Second.
                                        M();
                                    }
                                }
                                """;

        await VerifyInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH3201-005: the fix removes empty <c>///</c> and <c>/** */</c> comments that document nothing, and the line break
    /// behind a <c>///</c> comment that follows code stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    public async Task SpecExampleFixRemovesDocumentationCommentsThatDocumentNothing()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|RH3201:///|}
                                        a--;

                                        {|RH3201:///|}
                                        a++;

                                        {|RH3201:/** */|}
                                        a--;
                                    }

                                    /** */
                                    int _a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                         a--;

                                         a++;

                                         a--;
                                     }

                                     /** */
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an empty comment that documents a declaration is not reported, also when it is written behind the member in front
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task EmptyDocumentationOfADeclarationIsNotReported()
    {
        const string testCode = """
                                /// 
                                class C
                                {
                                    ///
                                    int _a; ///
                                    int _b; /** */
                                    int _c;

                                    /**
                                    */
                                    enum E
                                    {
                                        ///
                                        First,
                                        /** */ Second
                                    }
                                }
                                """;

        await VerifyInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that empty comments behind an attribute list, in front of a parameter, and in front of an accessor document nothing and are
    /// removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-005")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task EmptyDocumentationCommentsBehindAnAttributeListAndInListsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    [System.Obsolete]
                                    {|RH3201:/** */|}
                                    void N(int a,
                                           {|RH3201:///|}
                                           int b)
                                    {
                                    }

                                    int P
                                    {
                                        {|RH3201:///|}
                                        get;
                                        set;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     [System.Obsolete]
                                     void N(int a,
                                            int b)
                                     {
                                     }

                                     int P
                                     {
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the first and the last line of a <c>///</c> comment are reported when they are empty, and that the empty line between two
    /// lines with text stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    [Requirement("RH3201-005")]
    public async Task EmptyLinesAtTheEdgesOfATripleSlashCommentAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        {|RH3201:///|}
                                        /// one
                                        ///
                                        /// two
                                        {|RH3201:///|}
                                        a--;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /// one
                                         ///
                                         /// two
                                         a--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that each line of a <c>///</c> comment that holds no text at all is reported and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-004")]
    [Requirement("RH3201-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task EveryLineOfATripleSlashCommentWithoutTextIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        {|RH3201:///|}
                                        {|RH3201:///|}
                                        a--;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         a--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the empty later lines of a <c>///</c> comment behind code are reported, because the line above holds a comment that
    /// follows code, and that the lines with text stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    [Requirement("RH3201-005")]
    public async Task EmptyLaterLinesOfATripleSlashCommentBehindCodeAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// one
                                             {|RH3201:///|}
                                             /// two
                                        a--; /// three
                                             {|RH3201:///|}
                                        a++;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++; /// one
                                              /// two
                                         a--; /// three
                                         a++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that empty comments directly above and below region directives are removed with their line, and the directives stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-005")]
    public async Task EmptyDocumentationCommentsNextToRegionDirectivesAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        #region R
                                        {|RH3201:///|}
                                        a++;
                                        {|RH3201:/** */|}
                                        #endregion // R
                                        a--;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         #region R
                                         a++;
                                         #endregion // R
                                         a--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that two empty comments behind code on one line, and two on neighbouring lines, are all removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task TwoEmptyDocumentationCommentsOnOneLineAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|RH3201:/** */|} {|RH3201:///|}
                                        a--; {|RH3201:/** */|} {|RH3201:/** */|}
                                        a++;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                         a--;
                                         a++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an empty <c>/** */</c> comment between two tokens is removed: with whitespace behind it, between two tokens that it
    /// touches, and directly in front of a token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    [Requirement("RH3201-007")]
    [Requirement("RH3201-008")]
    public async Task EmptyDelimitedDocumentationCommentBetweenTokensIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    int N(int a, int b)
                                    {
                                        a = N(1, {|RH3201:/** */|} 2);
                                        a = a{|RH3201:/** */|} / 2;
                                        a = 1{|RH3201:/** */|}+a;
                                        {|RH3201:/** */|}a++;

                                        return {|RH3201:/** */|}a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int N(int a, int b)
                                     {
                                         a = N(1, 2);
                                         a = a / 2;
                                         a = 1+a;
                                         a++;

                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that no fix is offered for an empty <c>/** */</c> comment that is the only separator of two tokens, whether or not
    /// documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-006")]
    public async Task EmptyDelimitedDocumentationCommentThatKeepsTwoTokensApartWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    int N(int a)
                                    {
                                        int{|RH3201:/** */|}b = a;

                                        return{|RH3201:/** */|}b;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.None);
    }

    /// <summary>
    /// Verifies that an empty comment at the end of the file is reported and removed with its line, with and without a line break behind
    /// it
    /// </summary>
    /// <param name="comment">The comment that ends the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH3201:///|}", DisplayName = "Triple-slash comment")]
    [DataRow("{|RH3201:///|}\n", DisplayName = "Triple-slash comment with a line break behind it")]
    [DataRow("{|RH3201:/** */|}", DisplayName = "Delimited comment")]
    [DataRow("{|RH3201:/** */|}\n", DisplayName = "Delimited comment with a line break behind it")]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-005")]
    public async Task EmptyDocumentationCommentAtTheEndOfTheFileIsReportedAndFixed(string comment)
    {
        await VerifyCodeFixInEveryDocumentationMode($"class C\n{{\n}}\n\n{comment}", "class C\n{\n}\n\n");
    }

    /// <summary>
    /// Verifies the spec example: an empty comment behind a directive in the uncompiled code of a file with an <c>@"</c> there is
    /// reported, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedOnADirectiveLineNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"C:\temp";
                              #pragma warning disable X {|RH3201://|}
                              #endif
                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for an empty comment behind a directive that is text of a string in the build that compiles
    /// the branch, also where a tab, which is not reported there, stands on the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedOnADirectiveLineInsideAStringOfAnotherBuild(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              #pragma→warning disable X {|RH3201://|}
                              #nullable enable {|RH3201://|}
                              ";
                              #endif
                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that the opening of a string withholds the fix in the uncompiled branch only: the fix, also as Fix All, corrects
    /// the directive in compiled code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixAllCorrectsTheCompiledDirectiveAndKeepsTheOneNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"C:\temp";
                              #pragma warning disable X {|RH3201://|}
                              #endif
                                  int _a;
                              #pragma warning disable CS0169 {|RH3201://|}
                                  int _b;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"C:\temp";
                                   #pragma warning disable X {|RH3201://|}
                                   #endif
                                       int _a;
                                   #pragma warning disable CS0169
                                       int _b;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static test =>
                            {
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                            });
    }

    /// <summary>
    /// Verifies the other side: a regular string is no opening, so the directive in the uncompiled branch is corrected as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedOnADirectiveLineOfAnUncompiledBranchNextToARegularString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = "C";
                              #pragma warning disable X {|RH3201://|}
                              #endif
                                  int _a;
                              #pragma warning disable CS0169 {|RH3201://|}
                                  int _b;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = "C";
                                   #pragma warning disable X
                                   #endif
                                       int _a;
                                   #pragma warning disable CS0169
                                       int _b;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies the diagnostic marked in the source and the exact result of its code fix under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup for one diagnostic and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixUnderBothLineEndings(string testCode, string fixedCode)
    {
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that one Fix All application corrects every diagnostic marked in the source and equals the single fixes
    /// applied one after another, under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup for several diagnostics and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAllInOneIterationUnderBothLineEndings(string testCode, string fixedCode)
    {
        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Applies the code fix of the second empty comment in the source alone and asserts its exact result, under LF and
    /// under CRLF
    /// </summary>
    /// <param name="testCode">The source without markup, with LF line endings</param>
    /// <param name="fixedCode">The expected result with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertFixOfSecondCommentUnderBothLineEndings(string testCode, string fixedCode)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            Assert.AreEqual(ConvertEndOfLine(fixedCode, endOfLine),
                            await TryApplyCodeFixAtAsync(ConvertEndOfLine(testCode, endOfLine),
                                                         RH3201CommentsMustContainTextAnalyzer.DiagnosticId,
                                                         static root => root.DescendantTrivia()
                                                                            .Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia))
                                                                            .ElementAt(1)
                                                                            .GetLocation()));
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0://|}
                                        {|#1:/**/|}
                                        var value = 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        // The fix edits the document text rather than the syntax tree, and the two comments occupy consecutive
        // lines, so their removal spans meet
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}