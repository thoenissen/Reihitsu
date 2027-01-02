using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6001KeywordsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6001KeywordsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6001KeywordsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6001KeywordsMustBeSpacedCorrectlyAnalyzer, RH6001KeywordsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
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
    [Requirement("RH6001-001")]
    [Requirement("RH6001-003")]
    [Requirement("RH6001-004")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        {|#0:if|}(true)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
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

        await Verify(testData, fixedData, Diagnostics(RH6001KeywordsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that operator-like keywords do not require a separating space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyTypeofDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    System.Type Method()
                                    {
                                        return typeof(object);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that every listed statement keyword glued to its opening parenthesis is reported on the keyword and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-001")]
    [Requirement("RH6001-003")]
    [Requirement("RH6001-004")]
    public async Task VerifyEveryListedStatementKeywordIsDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    int Method(int a, object o, IDisposable d, int[] arr)
                                    {
                                        {|#0:if|}(a > 0)
                                        {
                                        }

                                        {|#1:while|}(a > 0)
                                        {
                                        }

                                        do
                                        {
                                        }
                                        {|#2:while|}(a > 0);

                                        {|#3:for|}(var i = 0; i < a; i++)
                                        {
                                        }

                                        {|#4:foreach|}(var x in arr)
                                        {
                                        }

                                        {|#5:switch|}(a)
                                        {
                                            default:
                                                break;
                                        }

                                        try
                                        {
                                        }
                                        {|#6:catch|}(Exception)
                                        {
                                        }

                                        {|#7:lock|}(o)
                                        {
                                        }

                                        {|#8:using|}(d)
                                        {
                                        }

                                        if (a > 1)
                                        {
                                            {|#9:throw|}(new Exception());
                                        }

                                        {|#10:return|}(a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class TestClass
                                 {
                                     int Method(int a, object o, IDisposable d, int[] arr)
                                     {
                                         if (a > 0)
                                         {
                                         }

                                         while (a > 0)
                                         {
                                         }

                                         do
                                         {
                                         }
                                         while (a > 0);

                                         for (var i = 0; i < a; i++)
                                         {
                                         }

                                         foreach (var x in arr)
                                         {
                                         }

                                         switch (a)
                                         {
                                             default:
                                                 break;
                                         }

                                         try
                                         {
                                         }
                                         catch (Exception)
                                         {
                                         }

                                         lock (o)
                                         {
                                         }

                                         using (d)
                                         {
                                         }

                                         if (a > 1)
                                         {
                                             throw (new Exception());
                                         }

                                         return (a);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6001KeywordsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 11));
    }

    /// <summary>
    /// Verifies that a space missing between a keyword, a comment, and the parenthesis is not reported, while a keyword
    /// directly in front of its parenthesis is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyKeywordGluedToACommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int a)
                                    {
                                        if/* note */(a > 1)
                                        {
                                            {|RH6001:throw|}(new System.Exception());
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a keyword separated from its parenthesis by several spaces or by a line break is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyKeywordSeparatedBySeveralSpacesOrALineBreakIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int a)
                                    {
                                        while  (a > 0)
                                        {
                                        }

                                        if
                                            (a > 1)
                                        {
                                        }

                                        return (a);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the keywords that take their parenthesis like a call are not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyCallLikeKeywordsAreNotChecked()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int a)
                                    {
                                        var n = nameof(a);
                                        var s = sizeof(int);
                                        var c = checked(a + 1);
                                        var u = unchecked(a + 1);
                                        var d = default(int);
                                        object w = new();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>if</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyIfKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        if/// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>if</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyIfKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        if// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>while</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyWhileKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        while/// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>while</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyWhileKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        while// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the <c>while</c> of a <c>do</c> statement directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyDoWhileKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        do
                                        {
                                        }
                                        while/// x
                                        (c);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: the <c>while</c> of a <c>do</c> statement directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDoWhileKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        do
                                        {
                                        }
                                        while// x
                                        (c);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>for</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyForKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        for/// x
                                        (var i = 0; i < 1; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>for</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyForKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        for// x
                                        (var i = 0; i < 1; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>foreach</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyForEachKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        foreach/// x
                                        (var i in items)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>foreach</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyForEachKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        foreach// x
                                        (var i in items)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>fixed</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyFixedKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal unsafe void M(bool c, int[] items)
                                    {
                                        fixed/// x
                                        (int* p = items)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>fixed</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixedKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal unsafe void M(bool c, int[] items)
                                    {
                                        fixed// x
                                        (int* p = items)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that <c>lock</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyLockKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        lock/// x
                                        (items)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>lock</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyLockKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        lock// x
                                        (items)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>switch</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifySwitchKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        switch/// x
                                        (c)
                                        {
                                            default:
                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>switch</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifySwitchKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        switch// x
                                        (c)
                                        {
                                            default:
                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>using</c> directly followed by a documentation comment, which ends the line in front of the
    /// <c>(</c>, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyUsingKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        using/// x
                                        (var d = new System.IO.MemoryStream())
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: <c>using</c> directly followed by a single-line comment is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyUsingKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        using// x
                                        (var d = new System.IO.MemoryStream())
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the keyword is not reported when a block comment is written directly behind it and a documentation comment ends the
    /// line in front of the <c>(</c>; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyKeywordFollowedByBlockCommentAndStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if/* c *//// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: the keyword is not reported when a block comment is written directly behind it and a single-line comment ends the
    /// line in front of the <c>(</c>; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyKeywordFollowedByBlockCommentAndSingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if/* c */// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the keyword is not reported when two block comments are written directly behind it and a documentation comment ends the
    /// line in front of the <c>(</c>; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyKeywordFollowedByTwoBlockCommentsAndStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if/* a *//* b *//// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: the keyword is not reported when two block comments are written directly behind it and a single-line comment ends the
    /// line in front of the <c>(</c>; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyKeywordFollowedByTwoBlockCommentsAndSingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if/* a *//* b */// x
                                        (c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a keyword directly followed by a documentation comment, with a block comment in
    /// front of the <c>(</c> on the next line, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task VerifyKeywordFollowedByStrayDocumentationCommentAndBlockCommentInFrontOfParenthesisIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if/// x
                                        /* c */(c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: a keyword directly followed by a single-line comment, with a block comment in
    /// front of the <c>(</c> on the next line, is not reported; this is the formatter's output for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyKeywordFollowedBySingleLineCommentAndBlockCommentInFrontOfParenthesisIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if// x

                                        /* c */(c)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that <c>fixed</c> glued to its opening parenthesis is reported on the keyword, and the fix inserts one space
    /// behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-001")]
    [Requirement("RH6001-003")]
    [Requirement("RH6001-004")]
    public async Task VerifyFixedKeywordGluedToParenthesisIsDetectedAndFixed()
    {
        const string testData = """
                                internal class C
                                {
                                    internal unsafe void M(int[] items)
                                    {
                                        {|#0:fixed|}(int* p = items)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class C
                                 {
                                     internal unsafe void M(int[] items)
                                     {
                                         fixed (int* p = items)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject),
                     Diagnostics(RH6001KeywordsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the example of the requirement: a <c>when</c> glued to its parenthesis is reported in a <c>case</c> guard, a
    /// <c>catch</c> filter, and a switch-expression arm, and one with a comment behind it is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-001")]
    [Requirement("RH6001-003")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleWhenGluedToItsParenthesisIsReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int M(int i, bool b)
                                    {
                                        switch (i)
                                        {
                                            case 1 {|RH6001:when|}(b):
                                                return 1;
                                            case 2 when/* c */(b):
                                                return 2;
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception) {|RH6001:when|}(b)
                                        {
                                        }

                                        return i switch
                                               {
                                                   int {|RH6001:when|}(b) => 10,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: a <c>when</c> with a space behind it or in front of another token than a
    /// parenthesis is not reported, and neither are the keywords from <c>case</c> to <c>in</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    public async Task SpecExampleSeparatedWhenAndOtherKeywordsAreNotReported()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task<int> M(int i, bool b, object o, int[] xs, Task<int> t)
                                    {
                                        switch (i)
                                        {
                                            case 1 when (b):
                                                return 1;
                                            case 2 when!b:
                                                return 2;
                                            case(3):
                                                return await(t);
                                        }

                                        foreach (var x in(xs))
                                        {
                                            b = o is(1)or(2);
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: one Fix All application inserts one space behind a statement keyword and behind a
    /// <c>when</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6001-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleTheFixInsertsASpaceBehindWhen(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      {|RH6001:if|}(a > 0)
                                      {
                                      }

                                      {|RH6001:return|}(a);
                                  }

                                  int N(int a, bool b)
                                  {
                                      return a switch
                                             {
                                                 1 {|RH6001:when|}(b) => 2,
                                                 _ => 3
                                             };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a)
                                       {
                                           if (a > 0)
                                           {
                                           }

                                           return (a);
                                       }

                                       int N(int a, bool b)
                                       {
                                           return a switch
                                                  {
                                                      1 when (b) => 2,
                                                      _ => 3
                                                  };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>when</c> is reported and fixed for the parenthesis behind it, whatever that parenthesis opens and
    /// whatever stands in front of the keyword
    /// </summary>
    /// <param name="code">The switch-expression arm, with <c>@</c> for the keyword and the gap behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("1 @(b) => 1", DisplayName = "Parenthesized condition")]
    [DataRow("1 @(b, 1) == (true, 1) => 1", DisplayName = "Tuple literal")]
    [DataRow("1 @(b) && o != null => 1", DisplayName = "First operand of a condition")]
    [DataRow("1 @(bool)o => 1", DisplayName = "Cast")]
    [DataRow("(1)@(b) => 1", DisplayName = "No space in front of the keyword")]
    [DataRow("1  @(b) => 1", DisplayName = "Two spaces in front of the keyword")]
    [Requirement("RH6001-001")]
    [Requirement("RH6001-004")]
    public async Task WhenIsReportedInFrontOfEveryParenthesis(string code)
    {
        var source = $"class C {{ int M(object o, bool b) => o switch {{ {code}, _ => 0 }}; }}";

        await Verify(source.Replace("@", "{|RH6001:when|}"), source.Replace("@", "when "));
    }

    /// <summary>
    /// Verifies that a <c>when</c> with whitespace, a line break, or a directive in front of its parenthesis is not reported, and
    /// neither is a method named <c>when</c>
    /// </summary>
    /// <param name="arm">The pattern and the guard of the arm</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("1 when  (b)", DisplayName = "Two spaces")]
    [DataRow("1 when\t(b)", DisplayName = "Tab")]
    [DataRow("1 when\n(b)", DisplayName = "Line break")]
    [DataRow("1 when\n#pragma warning disable CS0168\n(b)", DisplayName = "Directive")]
    [DataRow("1 when b", DisplayName = "Identifier")]
    [DataRow("1 when!(b)", DisplayName = "Prefix operator in front of the parenthesis")]
    [DataRow("1 when when(a)", DisplayName = "Method named when")]
    [Requirement("RH6001-002")]
    public async Task WhenThatIsNotGluedToAParenthesisIsNotReported(string arm)
    {
        var testData = $$"""
                         class C
                         {
                             static bool when(int a) => a > 0;

                             int M(int a, bool b)
                             {
                                 return a switch
                                        {
                                            {{arm}} => 1,
                                            _ => 0
                                        };
                             }
                         }
                         """;

        await Verify(testData);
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
                                        {|#0:if|}(true)
                                        {
                                        }
                                        {|#1:while|}(true)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         if (true)
                                         {
                                         }
                                         while (true)
                                         {
                                         }
                                     }
                                 }
                                 """;

        // The two keyword violations sit on adjacent lines with no blank line between them; each fix only
        // inserts a single space at its own keyword's boundary, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6001KeywordsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}