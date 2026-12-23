using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6003SemicolonsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer, RH6003SemicolonsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                        }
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
    [Requirement("RH6003-001")]
    [Requirement("RH6003-003")]
    [Requirement("RH6003-004")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var value = 0{|#0: |};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var value = 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tab immediately before a semicolon is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-001")]
    [Requirement("RH6003-004")]
    public async Task VerifyTabBeforeSemicolonIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var value = 0{|#0:	|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var value = 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that continuation-line indentation before a semicolon does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-002")]
    public async Task VerifyContinuationLineIndentationDoesNotProduceDiagnostic()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1
                                            ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that continuation-line indentation before a semicolon does not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-002")]
    public async Task VerifyContinuationLineIndentationDoesNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1
                                            ;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that disabled text and a directive boundary before a continuation-line semicolon do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-002")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineSemicolonDoNotProduceDiagnostic()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                #if false
                                        int disabled = 0 ;
                                #endif
                                        ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that disabled text and a directive boundary before a continuation-line semicolon do not produce a diagnostic with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-002")]
    public async Task VerifyDirectiveAndDisabledTextBeforeContinuationLineSemicolonDoNotProduceDiagnosticWithCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                #if false
                                        int disabled = 0 ;
                                #endif
                                        ;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the shared whitespace-span policy reports only same-line runs and rejects continuation indentation
    /// </summary>
    [TestMethod]
    public void VerifySharedWhitespaceSpanPolicyIsLineBounded()
    {
        const string sameLine = "value \t;";
        const string continuation = "#if false\ndisabled ;\n#endif\n    ;";
        var sameLineText = SourceText.From(sameLine);
        var continuationText = SourceText.From(continuation);
        var carriageReturnLineFeedText = SourceText.From(NormalizeToCarriageReturnLineFeed(continuation));

        Assert.AreEqual(TextSpan.FromBounds(5, 7), SameLinePrecedingWhitespaceAnalysis.GetSpan(sameLineText, sameLine.Length - 1));
        Assert.IsNull(SameLinePrecedingWhitespaceAnalysis.GetSpan(continuationText, continuation.LastIndexOf(';')));
        Assert.IsNull(SameLinePrecedingWhitespaceAnalysis.GetSpan(carriageReturnLineFeedText,
                                                                  carriageReturnLineFeedText.ToString().LastIndexOf(';')));
    }

    /// <summary>
    /// Verifies that a comment before a same-line semicolon still reports the diagnostic but withholds the fix,
    /// because deleting the whitespace run would glue the comment to the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-001")]
    [Requirement("RH6003-004")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsNotOfferedForSameLineSemicolonWithPrecedingComment()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1 /* Keep. */{|#0: |};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0: |}", " "),
                                                   RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root =>
                                                   {
                                                       var semicolonToken = root.DescendantTokens()
                                                                                .First(token => token.IsKind(SyntaxKind.SemicolonToken));
                                                       var lastTrailingTrivia = semicolonToken.GetPreviousToken().TrailingTrivia.Last();

                                                       Assert.IsTrue(lastTrailingTrivia.IsKind(SyntaxKind.WhitespaceTrivia),
                                                                     "The preceding token's trailing trivia must end with the whitespace run immediately before the semicolon.");

                                                       return Location.Create(root.SyntaxTree, lastTrailingTrivia.Span);
                                                   });

        Assert.IsEmpty(actions,
                       "The comment sits in the same token gap as the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixIsNotOfferedForSameLineSemicolonWithPrecedingComment"/> with the source
    /// normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-001")]
    [Requirement("RH6003-004")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsNotOfferedForSameLineSemicolonWithPrecedingCommentCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1 /* Keep. */{|#0: |};
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(NormalizeToCarriageReturnLineFeed(testData.Replace("{|#0: |}", " ")),
                                                   RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root =>
                                                   {
                                                       var semicolonToken = root.DescendantTokens()
                                                                                .First(token => token.IsKind(SyntaxKind.SemicolonToken));
                                                       var lastTrailingTrivia = semicolonToken.GetPreviousToken().TrailingTrivia.Last();

                                                       Assert.IsTrue(lastTrailingTrivia.IsKind(SyntaxKind.WhitespaceTrivia),
                                                                     "The preceding token's trailing trivia must end with the whitespace run immediately before the semicolon.");

                                                       return Location.Create(root.SyntaxTree, lastTrailingTrivia.Span);
                                                   });

        Assert.IsEmpty(actions,
                       "The comment sits in the same token gap as the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Verifies that a continuation-line semicolon preceded by a block comment still reports the diagnostic on
    /// the same-line whitespace run between the comment and the semicolon, and that the fix is withheld rather
    /// than offered, because the guard must inspect the gap the whitespace run actually sits in
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixIsNotOfferedForContinuationLineSemicolonWithPrecedingComment()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1
                                            /* keep */{|#0: |};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0: |}", " "),
                                                   RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root =>
                                                   {
                                                       var semicolonToken = root.DescendantTokens()
                                                                                .First(token => token.IsKind(SyntaxKind.SemicolonToken));
                                                       var lastLeadingTrivia = semicolonToken.LeadingTrivia.Last();

                                                       Assert.IsTrue(lastLeadingTrivia.IsKind(SyntaxKind.WhitespaceTrivia),
                                                                     "The semicolon's leading trivia must end with the whitespace run immediately preceding it.");

                                                       return Location.Create(root.SyntaxTree, lastLeadingTrivia.Span);
                                                   });

        Assert.IsEmpty(actions,
                       "The comment sits between the previous token and the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixIsNotOfferedForContinuationLineSemicolonWithPrecedingComment"/> with the
    /// source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixIsNotOfferedForContinuationLineSemicolonWithPrecedingCommentCarriageReturnLineFeed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int value = 1
                                            /* keep */{|#0: |};
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(NormalizeToCarriageReturnLineFeed(testData.Replace("{|#0: |}", " ")),
                                                   RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root =>
                                                   {
                                                       var semicolonToken = root.DescendantTokens()
                                                                                .First(token => token.IsKind(SyntaxKind.SemicolonToken));
                                                       var lastLeadingTrivia = semicolonToken.LeadingTrivia.Last();

                                                       Assert.IsTrue(lastLeadingTrivia.IsKind(SyntaxKind.WhitespaceTrivia),
                                                                     "The semicolon's leading trivia must end with the whitespace run immediately preceding it.");

                                                       return Location.Create(root.SyntaxTree, lastLeadingTrivia.Span);
                                                   });

        Assert.IsEmpty(actions,
                       "The comment sits between the previous token and the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Verifies that <see cref="RemoveWhitespaceRunCodeFixProviderBase"/> withholds its fix when the
    /// reported span is not whitespace-only, so a future analyzer defect degrades to no fix being offered
    /// instead of deleting non-whitespace text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNonWhitespaceSpanWithholdsFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var value = 0;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => root.DescendantTokens().First(token => token.Text == "value").GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that an empty reported span is treated as whitespace-only and still registers a fix, matching
    /// today's unconditional deletion of an empty span
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyEmptySpanStillRegistersFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var value = 0;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root =>
                                                   {
                                                       var token = root.DescendantTokens().First(item => item.Text == "value");

                                                       return Location.Create(root.SyntaxTree, new TextSpan(token.SpanStart, 0));
                                                   });

        Assert.HasCount(1, actions);
    }

    /// <summary>
    /// Verifies that whitespace before the semicolon of a field, of a <c>return</c> statement, and of each clause of a
    /// <c>for</c> header, also an empty one, is reported and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-001")]
    [Requirement("RH6003-003")]
    [Requirement("RH6003-004")]
    public async Task VerifyFieldReturnAndForHeaderSemicolonsAreDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int _a{|#0: |};

                                    void Method(int a)
                                    {
                                        for (int i = 0{|#1: |}; i < a{|#2: |}; i++)
                                        {
                                        }

                                        for (;{|#3: |};)
                                        {
                                        }

                                        return{|#4: |};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int _a;

                                     void Method(int a)
                                     {
                                         for (int i = 0; i < a; i++)
                                         {
                                         }

                                         for (;;)
                                         {
                                         }

                                         return;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that a semicolon that starts its line after a line comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-002")]
    public async Task VerifySemicolonStartingItsLineAfterALineCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int a)
                                    {
                                        Method(a) // note
                                            ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after the semicolon, outside the token gap, does not withhold the fix, which deletes
    /// exactly the reported whitespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-004")]
    [Requirement("SHARED-WS-001")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsOfferedWhenACommentFollowsTheSemicolon()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int a)
                                    {
                                        Method(a){|#0:  |}; // note
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int a)
                                     {
                                         Method(a); // note
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the space after a literal is reported as code, while the <c> ;</c> inside the literal's text is content
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifySpaceAfterLiteralIsReportedButNotInsideLiteralText()
    {
        const string testData = """
                                class C
                                {
                                    string s = "a ;"{|#0: |};
                                }
                                """;

        await Verify(testData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the first example of RH6003-005: the whitespace between the colon of a <c>case</c> label, a pattern label with
    /// <c>when</c>, a <c>default</c> label with a comment, a labeled statement's label, and stacked labels and an empty statement
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-005")]
    public async Task VerifySpaceBetweenALabelsColonAndAnEmptyStatementIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: ;
                                                break;
                                            case int n when n > 9:  ;
                                                break;
                                            default: /* c */ ;
                                                break;
                                        }

                                        L: ;
                                        K: J: ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that one space between a <c>case</c> label's colon and an empty statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-005")]
    public async Task VerifySpaceBehindACaseLabelInFrontOfAnEmptyStatementIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: ; break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that one space between a pattern label's colon, without <c>when</c>, and an empty statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-005")]
    public async Task VerifySpaceBehindAPatternLabelInFrontOfAnEmptyStatementIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case int n: ; break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a tab between a <c>default</c> label's colon and an empty statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-005")]
    public async Task VerifyTabBehindADefaultLabelInFrontOfAnEmptyStatementIsNotReported()
    {
        const string testData = "class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            default:\t; break;\n        }\n    }\n}";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that several spaces between a labeled statement's colon and an empty statement are not reported, under CRLF line
    /// endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-005")]
    public async Task VerifySpacesBehindALabeledStatementsColonInFrontOfAnEmptyStatementAreNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        goto L;
                                        L:   ;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the whitespace on both sides of a comment between a labeled statement's colon and an empty statement is not
    /// reported, also with a <c>/** */</c> comment the semicolon carries behind a switch label
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-005")]
    public async Task VerifyWhitespaceAroundACommentBehindALabelsColonInFrontOfAnEmptyStatementIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 2: /** d */ ; break;
                                        }

                                        goto L;
                                        L: /* c */  ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the second example of RH6003-005: the whitespace in front of the semicolon of a statement that is not empty behind
    /// a label, and in front of an empty statement behind a statement's semicolon and behind a <c>)</c>, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-001")]
    [Requirement("RH6003-005")]
    public async Task VerifySemicolonThatDoesNotEndAnEmptyStatementBehindALabelsColonIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        L: M(x){|RH6003: |};
                                        M(x);{|RH6003: |};
                                        while (x > 0){|RH6003: |};
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the whitespace in front of the semicolon of an invocation behind a labeled statement's label is reported and
    /// fixed, while the space behind the label's colon stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6003-001")]
    [Requirement("RH6003-005")]
    public async Task VerifySemicolonOfAStatementBehindALabelIsReportedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        goto L;
                                        L: M(x){|#0: |};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         goto L;
                                         L: M(x);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int first = 1{|#0: |};
                                        int second = 2{|#1:	|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int first = 1;
                                         int second = 2;
                                     }
                                 }
                                 """;

        // Verifies that Fix All removes multiple same-line whitespace runs in one iteration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}