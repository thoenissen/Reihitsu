using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer"/> and <see cref="RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer, RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        int first,
                                        int second,
                                        int third)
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
    [Requirement("RH5109-001")]
    [Requirement("RH5109-002")]
    [Requirement("RH5109-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second,
                                                 int third)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the continuation lines are aligned under the relocated first parameter when the original first
    /// parameter started on a line below the opening parenthesis rather than next to it.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-003")]
    public async Task VerifyContinuationLinesAlignUnderRelocatedFirstParameter()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}
                                        int first, int second,
                                        int third)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second,
                                                 int third)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a multi-line parameter list whose parameters all start on the same line is detected, because
    /// the formatter splits exactly that shape onto separate lines.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifyMultiLineParameterListWithSharedStartLineIsDetected()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, System.Func<int,
                                                                              int> second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single parameter whose type spans multiple lines is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifyMultiLineSingleParameterIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(System.Func<int,
                                                            int> only)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix lays out only the parameter list and leaves the surrounding member body untouched, so the
    /// fix diff does not inherit unrelated whole-member reformatting.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-003")]
    public async Task VerifyFixDoesNotReformatMemberBody()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third)
                                    {
                                System.Console.WriteLine();
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second,
                                                 int third)
                                     {
                                 System.Console.WriteLine();
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix is not offered when the parameter list contains a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyFixIsNotOfferedWhenParameterListContainsComment()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int a, int b, /* note */
                                                int c)
                                    {
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a documentation comment inside the parameter list keeps the fix from being offered: laying out the
    /// list would move the comment, which lies in a gap between two parameters.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyDocumentationCommentedParameterListIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method(int first, int second,
                                                   /// <summary>Third parameter.</summary>
                                                   int third)
                                       {
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ParameterListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a documentation comment on the member itself does not block the fix. It sits in the leading
    /// trivia of the return type, outside the parameter list, so laying out the list does not touch it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyDocumentedMemberStillGetsTheCodeFixAndKeepsItsComment()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       /// <summary>Does something.</summary>
                                       void Method(int first, int second,
                                                   int third)
                                       {
                                       }
                                   }
                                   """;

        var fixedCode = await ApplyCodeFixAsync(codeFixData);

        Assert.Contains("/// <summary>Does something.</summary>", fixedCode);
        Assert.AreNotEqual(codeFixData, fixedCode);
    }

    /// <summary>
    /// Verifying that a parameter list carrying a comment after its closing parenthesis is reported.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third) /* note */
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a parameter list carrying a comment after its closing parenthesis is offered a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method(int first, int second,
                                                   int third) /* note */
                                       {
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifying the control case: the identical input without the trailing comment is reported.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyWithoutTrailingCommentIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the control case: the identical input without the trailing comment is offered a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyWithoutTrailingCommentIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method(int first, int second,
                                                   int third)
                                       {
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment after the closing parenthesis is fixed and the comment stays where it was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-003")]
    [Requirement("RH5109-004")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third) /* note */
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class TestClass
                                  {
                                      void Method(int first,
                                                  int second,
                                                  int third) /* note */
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a comment between the line break in front of the opening parenthesis and the parenthesis withholds
    /// the code fix: the formatter keeps the leading trivia of a parenthesis that starts a line only when it can rewrite it.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyCommentBeforeTheOpeningParenthesisWithholdsTheCodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method
                                           /* note */ (int first, int second,
                                                       int third)
                                       {
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment written directly against the closing parenthesis, without a separating space, is
    /// offered a code fix like the space-separated shape.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyCommentAdjacentToTheClosingParenthesisIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method(int first, int second,
                                                   int third)/* note */
                                       {
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<MethodDeclarationSyntax>()
                                                               .Single()
                                                               .ParameterList
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifies that a primary constructor's parameter list with parameters sharing a line is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifyPrimaryConstructorParameterListIsDetected()
    {
        const string testData = """
                                internal class TestClass{|#0:(|}int first, int second,
                                                         int third)
                                {
                                    public int Sum => first + second + third;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a parenthesized lambda's parameter list with parameters sharing a line is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifyParenthesizedLambdaParameterListIsDetected()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Func<int, int, int, int> sum = {|#0:(|}int first, int second,
                                                                        int third) => first + second + third;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that one diagnostic is reported per parameter list, however many parameters share a line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-002")]
    [Requirement("RH5109-003")]
    public async Task VerifyOneDiagnosticIsReportedForSeveralSharedLines()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third, int fourth)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second,
                                                 int third,
                                                 int fourth)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix puts every parameter on its own line under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-003")]
    public async Task VerifyIssueIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|#0:(|}int first, int second,
                                                int third)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second,
                                                 int third)
                                     {
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an empty conditional directive pair between two parameters does not keep the parameter list from
    /// being reported, with and without the symbol defined, and that no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalDirectiveBetweenParametersKeepsTheReportAndWithholdsTheFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method{|RH5109:(|}int first, int second,
                                #if DEBUG
                                #endif
                                                int third)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
        await VerifyNoCodeFixIsOffered(testData, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that a parameter list is reported, and no code fix is offered, for every shape of conditional directive
    /// in a gap between its parameters: the analyzer judges the parameters the analyzed build compiles
    /// </summary>
    /// <param name="directives">The conditional directives, and the parameters they hold, between <c>int b,</c> and <c>int d</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#if FEATURE\n#endif", DisplayName = "Empty block")]
    [DataRow("#if NEVER\n           int c,\n#endif", DisplayName = "Excluded parameter")]
    [DataRow("#if !NEVER\n           int c,\n#endif", DisplayName = "Active parameter")]
    [DataRow("#if NEVER\n           int c,\n#else\n           int e,\n#endif", DisplayName = "If and else")]
    [DataRow("#if NEVER\n           int c,\n#elif !NEVER\n           int e,\n#endif", DisplayName = "If and elif")]
    [DataRow("#if false\n           int c,\n#endif", DisplayName = "If false")]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyEveryShapeOfConditionalDirectiveBetweenParametersKeepsTheReportAndWithholdsTheFix(string directives)
    {
        var testData = $$"""
                         class C
                         {
                             void M{|RH5109:(|}int a, int b,
                         {{directives}}
                                    int d)
                             {
                             }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters the analyzed build compiles all start on one line is not
    /// reported, also when a conditional directive in front of its closing parenthesis holds a parameter of another
    /// build
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyParametersOnOneLineWithAConditionalParameterInFrontOfTheClosingParenthesisAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, int b
                                #if NEVER
                                           , int c
                                #endif
                                           )
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that Fix All lays out the parameter lists without a conditional directive in their gaps and leaves the
    /// one with such a directive reported and unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyFixAllLaysOutOnlyTheParameterListsWithoutAConditionalDirective()
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b,
                                #if FEATURE
                                #endif
                                           int c)
                                    {
                                    }

                                    void N{|RH5109:(|}int a, int b,
                                           int c)
                                    {
                                    }

                                    void O{|RH5109:(|}int a, int b,
                                           int c)
                                    {
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M{|RH5109:(|}int a, int b,
                                 #if FEATURE
                                 #endif
                                            int c)
                                     {
                                     }

                                     void N(int a,
                                            int b,
                                            int c)
                                     {
                                     }

                                     void O(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the list and one on the line of the token in front of the opening
    /// parenthesis, on lines the fix does not change, do not withhold the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix()
    {
        const string source = """
                              class C
                              {
                                  void M{|RH5109:(|}int a, int b,
                                         int c)
                                      // note
                                  {
                                  }

                                  void N /* note */
                                      {|RH5109:(|}int a, int b,
                                                   int c)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a,
                                              int b,
                                              int c)
                                           // note
                                       {
                                       }

                                       void N /* note */
                                           (int a,
                                            int b,
                                            int c)
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment inside a parameter's type withholds the code fix, while the diagnostic stays: the parameter list
    /// the fix formats holds the type, which the formatter refuses (FMT-UNSUP-024), unlike a comment in front of the opening
    /// parenthesis, which the list does not hold
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentInsideAParameterTypeWithholdsTheCodeFix(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method{|#0:(|}List<int /* note */> first, int second,
                                                int third)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(ConvertEndOfLine(testData.Replace("{|#0:", string.Empty).Replace("|}", string.Empty), endOfLine),
                                                   RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ParameterListSyntax>()
                                                               .First()
                                                               .OpenParenToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a parameter list written on one line is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task VerifySingleLineParameterListIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first, int second, int third)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a conditional directive or a pragma in a gap between the parameters, and a
    /// conditional directive inside a default value, withhold only the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalDirectiveInAGapOrInsideAParameterWithholdsOnlyTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b,
                                #if DEBUG
                                #endif
                                           int c)
                                    {
                                    }

                                    void N{|RH5109:(|}int a, int b,
                                #pragma warning disable CS0168
                                           int c)
                                    {
                                    }

                                    void O{|RH5109:(|}int a, int b,
                                           int c = 1
                                #if DEBUG
                                               + 1
                                #endif
                                               + 2)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters all start on one line below the opening parenthesis is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedOnlyBehindOpeningParenthesisIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(
                                        int a, int b)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters all start on the line of the opening parenthesis and whose closing parenthesis stands on a later line is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedOnlyInFrontOfClosingParenthesisIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b
                                          )
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters all start on one line and whose closing parenthesis a comment holds on a later line is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseClosingParenthesisACommentHoldsOnALaterLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void Q(int a, int b // c
                                          )
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters all start on one line, kept off the line of the opening parenthesis by a comment, is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseFirstParameterACommentKeepsOffTheOpeningParenthesisLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void O( // c
                                        int a, int b)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters all start on one line, kept off the line of the opening parenthesis by a directive, is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseFirstParameterADirectiveKeepsOffTheOpeningParenthesisLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void P(
                                #pragma warning disable CS0168
                                        int a, int b)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the parameter lists of every kind of owner whose parameters all start on one line below the opening parenthesis are not reported: constructor, local function, operator, delegate, record primary constructor, parenthesized lambda, and anonymous method, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListsWrappedOnlyBehindOpeningParenthesisAreNotReportedForEveryOwner(string endOfLine)
    {
        const string testData = """
                                using System;

                                record R(
                                    int A, int B);

                                delegate void D(
                                    int a, int b);

                                class C
                                {
                                    C(
                                        int a, int b)
                                    {
                                    }

                                    public static C operator +(
                                        C a, C b) => a;

                                    void M()
                                    {
                                        void L(
                                            int a, int b)
                                        {
                                        }

                                        Func<int, int, int> f = (
                                                                    int a, int b) => a + b;
                                        Func<int, int, int> g = delegate(
                                                                    int a, int b)
                                                                {
                                                                    return a + b;
                                                                };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter list wrapped behind its opening parenthesis is reported when a parameter on the shared line spans several lines, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithASpanningParameterIsReported(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void N{|RH5109:(|}
                                        int a, Dictionary<int,
                                                          int> b)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a list whose parameters start on two lines below the opening parenthesis is reported and that the fix, applied to every diagnostic, puts the first parameter behind the opening parenthesis and every further parameter on its own line, under LF and CRLF line endings, and that formatting the fix result changes nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    [Requirement("RH5109-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWithParametersOnTwoLinesBelowOpeningParenthesisIsFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b,
                                           int c)
                                    {
                                    }

                                    void N{|RH5109:(|}
                                        int a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b,
                                            int c)
                                     {
                                     }

                                     void N(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the input of the conditional directive report: a list with a conditional directive whose excluded code holds a parameter is reported without a fix, with and without the symbol defined, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyConditionalDirectiveExcludingAParameterKeepsTheReportAndWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b,
                                #if DEBUG
                                           int c,
                                #endif
                                           int d)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies the union example of RH5109-001: a multi-line case-type list whose case types share a line is reported,
    /// and one case type per line is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-001")]
    public async Task UnionCaseTypeListWithCaseTypesSharingALineIsReported()
    {
        const string testCode = """
                                union U{|RH5109:(|}int, string,
                                        long);

                                union V(int,
                                        string,
                                        long);
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the example of RH5109-003 for a list wrapped only inside a parameter: the fix joins the line break inside
    /// the parameter and puts the list on one line, which is the layout the formatter gives the document, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixPutsListsWrappedOnlyInsideAParameterOnOneLine(string endOfLine)
    {
        const string testData = """
                                class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    void P{|RH5109:(|}int a = K
                                        .V, int b = 0, int c = 0)
                                    {
                                    }

                                    void Q{|RH5109:(|}int a
                                        = 1, int b = 0, int c = 0)
                                    {
                                    }

                                    void R{|RH5109:(|}int
                                        a, int b, int c)
                                    {
                                    }

                                    void S{|RH5109:(|}int a =
                                        1, int b = 0, int c = 0)
                                    {
                                    }

                                    void T{|RH5109:(|}string a = nameof(K
                                        ), int b = 0, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     public const int V = 1;
                                 }

                                 class C
                                 {
                                     void P(int a = K.V, int b = 0, int c = 0)
                                     {
                                     }

                                     void Q(int a = 1, int b = 0, int c = 0)
                                     {
                                     }

                                     void R(int a, int b, int c)
                                     {
                                     }

                                     void S(int a = 1, int b = 0, int c = 0)
                                     {
                                     }

                                     void T(string a = nameof(K), int b = 0, int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), Format(RemoveMarkup(ConvertEndOfLine(testData, endOfLine))));
        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the example of RH5109-003 for a wrapped type argument list in a parameter's type and for a parameter's
    /// attribute list on the line above the parameter: the fix joins both and puts each list on one line, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    public async Task FixJoinsAWrappedTypeArgumentListAndAnAttributeListAndPutsTheListOnOneLine(string endOfLine)
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class AAttribute : Attribute
                                {
                                }

                                class C
                                {
                                    void M{|RH5109:(|}int a, Dictionary<int,
                                           int> b)
                                    {
                                    }

                                    void N{|RH5109:(|}[A]
                                        int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;

                                 class AAttribute : Attribute
                                 {
                                 }

                                 class C
                                 {
                                     void M(int a, Dictionary<int, int> b)
                                     {
                                     }

                                     void N([A] int a, int b, int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5109-003 for further joins inside a parameter: a modifier, an array rank, a <c>?</c>, a
    /// qualified name, the argument list of <c>nameof</c>, a prefix operator, and two attribute lists are joined, each list goes
    /// onto one line, and the parameter keeps both of its attribute lists, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    public async Task FixMakesFurtherJoinsInsideAParameterAndKeepsBothAttributeLists(string endOfLine)
    {
        const string testData = """
                                using System;

                                class AAttribute : Attribute
                                {
                                }

                                class BAttribute : Attribute
                                {
                                }

                                class K
                                {
                                }

                                class C
                                {
                                    void Ref{|RH5109:(|}ref
                                        int a, int b, int c)
                                    {
                                    }

                                    void Arr{|RH5109:(|}int
                                        [] a, int b, int c)
                                    {
                                    }

                                    void Nul{|RH5109:(|}int
                                        ? a, int b, int c)
                                    {
                                    }

                                    void Qual{|RH5109:(|}System
                                        .Int32 a, int b, int c)
                                    {
                                    }

                                    void NameofOpen{|RH5109:(|}string a = nameof(
                                        K), int b = 0, int c = 0)
                                    {
                                    }

                                    void Neg{|RH5109:(|}int a = -
                                        1, int b = 0, int c = 0)
                                    {
                                    }

                                    void TwoAttr{|RH5109:(|}[A]
                                        [B] int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class AAttribute : Attribute
                                 {
                                 }

                                 class BAttribute : Attribute
                                 {
                                 }

                                 class K
                                 {
                                 }

                                 class C
                                 {
                                     void Ref(ref int a, int b, int c)
                                     {
                                     }

                                     void Arr(int[] a, int b, int c)
                                     {
                                     }

                                     void Nul(int? a, int b, int c)
                                     {
                                     }

                                     void Qual(System.Int32 a, int b, int c)
                                     {
                                     }

                                     void NameofOpen(string a = nameof(K), int b = 0, int c = 0)
                                     {
                                     }

                                     void Neg(int a = -1, int b = 0, int c = 0)
                                     {
                                     }

                                     void TwoAttr([A] [B] int a, int b, int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins a line break behind the modifiers <c>this</c>, <c>params</c>, and <c>scoped</c>, behind
    /// the alias qualifier <c>global::</c>, and behind a cast in a default value, and puts each list on one line, as the
    /// formatter lays out the document, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    public async Task FixJoinsALineBreakBehindAModifierAnAliasQualifierOrACastAndPutsTheListOnOneLine(string endOfLine)
    {
        const string testData = """
                                static class C
                                {
                                    static void This{|RH5109:(|}this
                                        int a, int b, int c)
                                    {
                                    }

                                    static void Params{|RH5109:(|}int b, int c, params
                                        int[] a)
                                    {
                                    }

                                    static void Scoped{|RH5109:(|}scoped
                                        ref int a, int b, int c)
                                    {
                                    }

                                    static void Glob{|RH5109:(|}global::
                                        System.Int32 a, int b, int c)
                                    {
                                    }

                                    static void Cast{|RH5109:(|}long a = (long)
                                        1, int b = 0, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 static class C
                                 {
                                     static void This(this int a, int b, int c)
                                     {
                                     }

                                     static void Params(int b, int c, params int[] a)
                                     {
                                     }

                                     static void Scoped(scoped ref int a, int b, int c)
                                     {
                                     }

                                     static void Glob(global::System.Int32 a, int b, int c)
                                     {
                                     }

                                     static void Cast(long a = (long)1, int b = 0, int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), Format(RemoveMarkup(ConvertEndOfLine(testData, endOfLine))));
    }

    /// <summary>
    /// Verifies that the fix puts the case-type list of a union that is wrapped only inside a case type on one line, and
    /// puts every case type of a list whose case types start on different lines on its own line, as the formatter lays out
    /// the document, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    public async Task FixLaysOutTheCaseTypeListOfAUnion(string endOfLine)
    {
        const string testData = """
                                union U{|RH5109:(|}System
                                    .String, int, long);

                                union V{|RH5109:(|}int, string,
                                        long);
                                """;
        const string fixedData = """
                                 union U(System.String, int, long);

                                 union V(int,
                                         string,
                                         long);
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), Format(RemoveMarkup(ConvertEndOfLine(testData, endOfLine))));
    }

    /// <summary>
    /// Verifies the example of RH5109-003 for a blank line behind the comma of a parameter: the fix keeps it, as the
    /// formatter keeps it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsABlankLineBehindTheCommaOfAParameter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b,

                                           int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b,

                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), Format(RemoveMarkup(ConvertEndOfLine(testData, endOfLine))));
    }

    /// <summary>
    /// Verifies that a blank line in a gap inside a parameter that the fix joins is removed with the join, and the list goes
    /// onto one line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixRemovesABlankLineInAGapItJoinsInsideAParameter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a

                                        = 1, int b = 0, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a = 1, int b = 0, int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5109-003 for parameters that keep their code: <c>1+2</c> keeps its spacing, and in
    /// <c>N</c> and <c>O</c> the line of <c>2</c> moves seven columns to the left with <c>int b</c>, in <c>O</c> exactly into
    /// the column of <c>void</c>, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheCodeOfEachParameterAndMovesAParameterThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b = 1+2,
                                           int c = 0)
                                    {
                                    }

                                    void N{|RH5109:(|}int a, int b = 1 +
                                                          2, int c = 0)
                                    {
                                    }

                                    void O{|RH5109:(|}int a, int b = 1 +
                                           2, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b = 1+2,
                                            int c = 0)
                                     {
                                     }

                                     void N(int a,
                                            int b = 1 +
                                                    2,
                                            int c = 0)
                                     {
                                     }

                                     void O(int a,
                                            int b = 1 +
                                     2,
                                            int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the boundary example of RH5109-003: with <c>2</c> in column 4, moving it seven columns to the left would put
    /// it left of <c>void</c>, so the parameter is laid out as the formatter lays it out with the list, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAParameterWhoseLaterLineWouldStartLeftOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b = 1 +
                                    2, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b = 1
                                                    + 2,
                                            int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the boundary of RH5109-003 next to the example <c>O</c>: with <c>2</c> in column 10,
    /// moving it seven columns to the left would put it one column left of <c>void</c>, so the parameter is laid out as the
    /// formatter lays it out with the list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAParameterWhoseLaterLineWouldStartOneColumnLeftOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b = 1 +
                                          2, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b = 1
                                                    + 2,
                                            int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a raw string literal default value whose lines the parameter's shift would move left of the line the
    /// list starts on is laid out as the formatter lays it out with the list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutARawStringLiteralDefaultValueWhoseLinesWouldMoveLeftOfTheListsLine(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void D{|RH5109:(|}int a, string b = """
                                        x
                                        """, int c = 0)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void D(int a,
                                            string b = """
                                                       x
                                                       """,
                                            int c = 0)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the content line and the closing quotes of a raw string literal default value move seven columns to
    /// the left with their parameter, which keeps the literal's value, when they stay right of the line the list starts on,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheLinesOfARawStringLiteralDefaultValueWithItsParameter(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void D{|RH5109:(|}int a, string b = """
                                                    x
                                                    """, int c = 0)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void D(int a,
                                            string b = """
                                              x
                                              """,
                                            int c = 0)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the later line of a verbatim string default value keeps its column, because moving it would change
    /// the string, while its parameter moves, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfTheLaterLineOfAVerbatimStringDefaultValue(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void Verb{|RH5109:(|}int a, string b = @"x
                                        y", int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void Verb(int a,
                                               string b = @"x
                                         y",
                                               int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a later line of a parameter that hangs from a token a join moves keeps its offset to that token: the
    /// join behind <c>int b</c> moves <c>1</c> five columns to the right, and <c>+ 2</c>, written two columns left of
    /// <c>1</c>, stays two columns left of it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheOffsetOfALineThatHangsFromAJoinedToken(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void Hang{|RH5109:(|}int a, int b
                                               = 1
                                               + 2, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void Hang(int a,
                                               int b = 1
                                                     + 2,
                                               int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a parameter that spans lines and moves to the right, behind the opening parenthesis, takes its later
    /// line with it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAParameterThatSpansLinesToTheRightAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void Right{|RH5109:(|}
                                        int a = 1 +
                                            2, int b = 0, int c = 0)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void Right(int a = 1 +
                                                    2,
                                                int b = 0,
                                                int c = 0)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class TestClass
                              {
                                  void Method(int first, int second,
                                              int third)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that the fix is withheld when a parameter that spans lines has a tab in front of its later line, and that
    /// the diagnostic is still reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsWithheldForATabInFrontOfALaterLineOfAParameter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b = 1 +
                                →→→→→→2, int c = 0)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
    }

    /// <summary>
    /// Verifies that a declaration the formatter refuses, outside the parameter list, does not withhold the fix, because the
    /// formatter formats only the parameter list, and that the refused declaration stays as written, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, int b,
                                           int c)
                                    {
                                        int /* c */ x = 1;
                                        System.Console.WriteLine(x);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b,
                                            int c)
                                     {
                                         int /* c */ x = 1;
                                         System.Console.WriteLine(x);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment or a directive in a gap inside a parameter that the fix would join keeps the list reported
    /// and withholds the fix
    /// </summary>
    /// <param name="parameter">The first parameter, which spans lines with the comment or the directive in a gap the fix would join</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int /* c */\n        a = 1", DisplayName = "Delimited comment on the joined line")]
    [DataRow("int\n        /* c */\n        a = 1", DisplayName = "Delimited comment on a line of its own")]
    [DataRow("int /** c */\n        a = 1", DisplayName = "Documentation-style delimited comment")]
    [DataRow("int a = // c\n        1", DisplayName = "End-of-line comment")]
    [DataRow("int a =\n#pragma warning disable CS0168\n        1", DisplayName = "Pragma")]
    [DataRow("int a =\n#if false\n        2 +\n#endif\n        1", DisplayName = "Disabled text")]
    [Requirement("RH5109-004")]
    public async Task VerifyCommentOrDirectiveInAGapTheFixWouldJoinInsideAParameterWithholdsTheFix(string parameter)
    {
        var testData = $$"""
                         class C
                         {
                             void M{|RH5109:(|}{{parameter}}, int b = 0, int c = 0)
                             {
                             }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of every kind of declaration — a record, a delegate, a primary
    /// constructor, a constructor with an initializer, an expression-bodied method, a generic method with a constraint, and
    /// an operator — and leaves the tokens behind the closing parenthesis where they are, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    public async Task FixLaysOutTheParameterListOfEveryKindOfDeclaration(string endOfLine)
    {
        const string testData = """
                                record R{|RH5109:(|}int A, int B,
                                         int C);

                                delegate void D{|RH5109:(|}int a, int b,
                                                int c);

                                class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                class P{|RH5109:(|}int a, int b,
                                        int c)
                                {
                                    public int Sum => a + b + c;
                                }

                                class C : B
                                {
                                    public C{|RH5109:(|}int a, int b,
                                             int c) : base(a)
                                    {
                                    }

                                    int E{|RH5109:(|}int a, int b,
                                          int c) => a;

                                    void G<T>{|RH5109:(|}T a, T b,
                                              T c) where T : class
                                    {
                                    }

                                    public static C operator +{|RH5109:(|}C a, C
                                                                   b) => a;
                                }
                                """;
        const string fixedData = """
                                 record R(int A,
                                          int B,
                                          int C);

                                 delegate void D(int a,
                                                 int b,
                                                 int c);

                                 class B
                                 {
                                     public B(int a)
                                     {
                                     }
                                 }

                                 class P(int a,
                                         int b,
                                         int c)
                                 {
                                     public int Sum => a + b + c;
                                 }

                                 class C : B
                                 {
                                     public C(int a,
                                              int b,
                                              int c) : base(a)
                                     {
                                     }

                                     int E(int a,
                                           int b,
                                           int c) => a;

                                     void G<T>(T a,
                                               T b,
                                               T c) where T : class
                                     {
                                     }

                                     public static C operator +(C a, C b) => a;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of a local function, of a lambda as a variable initializer and as an
    /// argument, and of an anonymous method, and leaves the tokens behind the closing parenthesis where they are, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5109-003")]
    public async Task FixLaysOutTheParameterListOfALocalFunctionALambdaAndAnAnonymousMethod(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void Use(Func<int, int, int, int> f)
                                    {
                                    }

                                    void M()
                                    {
                                        void L{|RH5109:(|}int a, int b,
                                               int c)
                                        {
                                        }

                                        Func<int, int, int, int> f = {|RH5109:(|}int a, int b,
                                                                      int c) => a;
                                        Func<int, int, int, int> g = delegate{|RH5109:(|}int a, int b,
                                                                              int c)
                                                                     {
                                                                         return a;
                                                                     };
                                        Use({|RH5109:(|}int a, int b,
                                             int c) => a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void Use(Func<int, int, int, int> f)
                                     {
                                     }

                                     void M()
                                     {
                                         void L(int a,
                                                int b,
                                                int c)
                                         {
                                         }

                                         Func<int, int, int, int> f = (int a,
                                                                       int b,
                                                                       int c) => a;
                                         Func<int, int, int, int> g = delegate(int a,
                                                                               int b,
                                                                               int c)
                                                                      {
                                                                          return a;
                                                                      };
                                         Use((int a,
                                              int b,
                                              int c) => a);
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application lays out a method's parameter list and the parameter list of a lambda on the
    /// line that the method's fix moves, as the single fixes applied one after another in document order do: the lambda's
    /// parameters align under its opening parenthesis where the first fix left it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5109-003")]
    public async Task FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int F(Func<int, int, int, int> f) => 0;

                                    int M{|RH5109:(|}int a, int b,
                                          int c, int d) => F({|RH5109:(|}int x, int y,
                                                              int z) => x);
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int F(Func<int, int, int, int> f) => 0;

                                     int M(int a,
                                           int b,
                                           int c,
                                           int d) => F((int x,
                                                        int y,
                                                        int z) => x);
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a parameter list whose opening parenthesis starts a line, of a method and of a lambda, keeps the
    /// parenthesis on its line and in its column: the fix lays out the parameter list, whose first token keeps its line and
    /// column, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-017")]
    public async Task FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M
                                        {|RH5109:(|}int a, int b,
                                         int c)
                                    {
                                        Func<int, int, int, int> h =
                                            {|RH5109:(|}int x, int y,
                                             int z) => x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M
                                         (int a,
                                          int b,
                                          int c)
                                     {
                                         Func<int, int, int, int> h =
                                             (int x,
                                              int y,
                                              int z) => x;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a parameter is laid out as formatting lays it out where the target's line starts in column 0 and the
    /// lines of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              class C {
                              void F{|RH5109:(|}int a, int b,
                                            string c = """
                              →→a
                              →→  b
                              →→""") { } }
                              """";
        const string fixedSource = """"
                                   class C {
                                   void F(int a,
                                          int b,
                                          string c = """
                                                     a
                                                       b
                                                     """) { } }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: the fix joins a wrapped tuple type inside a parameter, so the parameter list it lays out stands on one
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5109-003")]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-063")]
    public async Task VerifyFixJoinsATupleTypeInAParameter(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M{|RH5109:(|}
                                        int a, (int A,
                                                int B) p)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int A, int B) p)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5109-004: a <c>/** */</c> comment in front of the opening parenthesis withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M /** note */ {|RH5109:(|}int a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the name, in front of an opening parenthesis on the next line, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M /// note
                                        {|RH5109:(|}int a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between the token in front of the opening parenthesis and the parenthesis withholds the fix in every
    /// documentation mode, as a <c>/* */</c> comment does, because the fix would change the line that the comment shares with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void M /** note */ {|RH5109:(|}int a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH5109-004: inside an interpolated string that spans lines, where RH5104 does not report the comment, a
    /// <c>/** */</c> comment in front of the opening parenthesis withholds the fix where documentation comments are parsed, and keeps it where they are
    /// not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task SpecExampleDocumentationCommentInFrontOfTheOpeningParenthesisInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N() => $"""
                                        {F(() =>
                                        {
                                            int L /** note */ {|RH5109:(|}int a, int b,
                                                int c) => a;

                                            return L(1, 2, 3);
                                        })}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N() => $"""
                                         {F(() =>
                                         {
                                             int L /** note */ (int a,
                                                                int b,
                                                                int c) => a;

                                             return L(1, 2, 3);
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment inside the list, and one on a line of its own in front of the opening parenthesis, withholds the fix in
    /// every documentation mode, as a <c>/* */</c> comment does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5109-004")]
    public async Task DocumentationCommentInTheListOrOnItsOwnLineWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void M{|RH5109:(|}int a, /** note */ int b,
                                        int c)
                                    {
                                    }

                                    void N
                                        /** note */
                                        {|RH5109:(|}int a, int b,
                                        int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void MethodA{|#0:(|}int first, int second,
                                                int third)
                                    {
                                    }

                                    void MethodB{|#1:(|}int first, int second,
                                                int third)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     void MethodA(int first,
                                                  int second,
                                                  int third)
                                     {
                                     }

                                     void MethodB(int first,
                                                  int second,
                                                  int third)
                                     {
                                     }
                                 }
                                 """;

        // Two parameter lists separated by a complete method body, so neither fix moves the other list; a list on a line
        // that an earlier fix moves is covered by FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}