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
/// Test methods for <see cref="RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer"/> and <see cref="RH5102ArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer, RH5102ArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that valid argument placements produce no diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task VerifyNoDiagnosticsForValidCode()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        // All on one line
                                        Console.WriteLine("test1", "test2", "test3");

                                        // Each on its own line
                                        Console.WriteLine("test1",
                                                          "test2",
                                                          "test3");

                                        // Single argument
                                        Console.WriteLine("test1");

                                        // No arguments
                                        Console.WriteLine();

                                        // Multi-line argument (lambda) is ok
                                        Call("test1",
                                             Nested()
                                                 .Chain(),
                                             "test3");
                                    }

                                    string Call(string a, string b, string c) => a;
                                    string Nested() => "";
                                }

                                internal static class Extensions
                                {
                                    public static string Chain(this string s) => s;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that mixed argument placement is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-002")]
    [Requirement("RH5102-003")]
    public async Task VerifyMixedArgumentPlacementIsDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Console.WriteLine{|#0:("test1", "test2",
                                                          "test3")|};
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          Console.WriteLine("test1",
                                                            "test2",
                                                            "test3");
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that mixed argument placement with multiple groups is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-002")]
    [Requirement("RH5102-003")]
    public async Task VerifyMixedArgumentPlacementWithMultipleGroupsIsDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|#0:("test1", "test2",
                                             "test3", "test4")|};
                                    }

                                    void Call(string a, string b, string c, string d) { }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          Call("test1",
                                               "test2",
                                               "test3",
                                               "test4");
                                      }

                                      void Call(string a, string b, string c, string d) { }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an argument list carrying a comment in the join gap is reported without offering a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyCommentedArgumentListIsReportedWithoutCodeFix()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Console.WriteLine{|#0:("test1", "test2", // note
                                                          "test3")|};
                                    }
                                }
                                """;
        const string codeFixData = """
                                   using System;

                                   internal class TestClass
                                   {
                                       void Method()
                                       {
                                           Console.WriteLine("test1", "test2", // note
                                                             "test3");
                                       }
                                   }
                                   """;

        await Verify(testData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a documentation comment in the join gap is gated like other comments, so the registration guard
    /// and the formatter agree on what counts as a comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyDocumentationCommentedArgumentListIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   using System;

                                   internal class TestClass
                                   {
                                       void Method()
                                       {
                                           Console.WriteLine("test1", "test2",
                                               /// note
                                               "test3");
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that an argument list carrying a comment after its closing parenthesis is reported.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private static int Add(int x, int y, int z) => x + y + z;

                                    private static int Use()
                                    {
                                        return Add{|#0:(1, 2,
                                                   3)|} /* note */ + 4;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an argument list carrying a comment after its closing parenthesis is offered a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y, int z) => x + y + z;

                                       private static int Use()
                                       {
                                           return Add(1, 2,
                                                      3) /* note */ + 4;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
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
                                    private static int Add(int x, int y, int z) => x + y + z;

                                    private static int Use()
                                    {
                                        return Add{|#0:(1, 2,
                                                   3)|} + 4;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the control case: the identical input without the trailing comment is offered a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyWithoutTrailingCommentIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y, int z) => x + y + z;

                                       private static int Use()
                                       {
                                           return Add(1, 2,
                                                      3) + 4;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment after the closing parenthesis is fixed and the comment stays where it was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("RH5102-004")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private static int Add(int x, int y, int z) => x + y + z;

                                    private static int Use()
                                    {
                                        return Add{|#0:(1, 2,
                                                   3)|} /* note */ + 4;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class TestClass
                                  {
                                      private static int Add(int x, int y, int z) => x + y + z;

                                      private static int Use()
                                      {
                                          return Add(1,
                                                     2,
                                                     3) /* note */ + 4;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a comment written before the opening parenthesis still withholds the code fix. The rewrite is
    /// delegated to the shared formatter, which restores the first token's leading trivia only when that token does
    /// not start a line, so this region is not released together with the trailing one.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyCommentBeforeTheOpeningParenthesisWithholdsTheCodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y, int z) => x + y + z;

                                       private static int Use()
                                       {
                                           return Add
                                               /* note */ (1, 2,
                                               3) + 4;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment written directly against the closing parenthesis, without a separating space, is
    /// offered a code fix like the space-separated shape.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyCommentAdjacentToTheClosingParenthesisIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y, int z) => x + y + z;

                                       private static int Use()
                                       {
                                           return Add(1, 2,
                                                      3)/* note */ + 4;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifying that an argument sharing its line with a lambda that spans several lines is reported on the whole
    /// argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-002")]
    public async Task VerifyArgumentSharingLineWithMultiLineLambdaIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|#0:(1, () =>
                                        {
                                        })|};
                                    }

                                    void Call(params object[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a multi-line argument list in which every argument starts its own line is not reported, although
    /// one argument spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task VerifyMultiLineLambdaArgumentOnItsOwnLineIsNotReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(1,
                                             () =>
                                             {
                                             });
                                    }

                                    void Call(params object[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that the fix lays out the argument list under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    public async Task VerifyMixedArgumentPlacementIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|#0:(1, 2,
                                             3)|};
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultData = """
                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          Call(1,
                                               2,
                                               3);
                                      }

                                      void Call(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(resultData),
                     Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an empty conditional directive pair between two arguments does not keep the argument list from
    /// being reported, with and without the symbol defined, and that no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalDirectiveBetweenArgumentsKeepsTheReportAndWithholdsTheFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|RH5102:(1, 2,
                                #if DEBUG
                                #endif
                                             3)|};
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
        await VerifyNoCodeFixIsOffered(testData, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifying that an argument list is reported, and no code fix is offered, for every shape of conditional directive
    /// in a gap between its arguments: the analyzer judges the arguments the analyzed build compiles
    /// </summary>
    /// <param name="directives">The conditional directives, and the arguments they hold, between <c>2,</c> and <c>4</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#if FEATURE\n#endif", DisplayName = "Empty block")]
    [DataRow("#if NEVER\n              3,\n#endif", DisplayName = "Excluded argument")]
    [DataRow("#if !NEVER\n              3,\n#endif", DisplayName = "Active argument")]
    [DataRow("#if NEVER\n              3,\n#else\n              5,\n#endif", DisplayName = "If and else")]
    [DataRow("#if NEVER\n              3,\n#elif !NEVER\n              5,\n#endif", DisplayName = "If and elif")]
    [DataRow("#if false\n              3,\n#endif", DisplayName = "If false")]
    [Requirement("RH5102-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyEveryShapeOfConditionalDirectiveBetweenArgumentsKeepsTheReportAndWithholdsTheFix(string directives)
    {
        var testData = $$"""
                         class C
                         {
                             void N()
                             {
                                 M{|RH5102:(1, 2,
                         {{directives}}
                                   4)|};
                             }

                             int M(params int[] values) => 0;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifying that an argument list whose arguments the analyzed build compiles all start on one line is not
    /// reported, also when a conditional directive in front of its closing parenthesis holds an argument of another
    /// build
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyArgumentsOnOneLineWithAConditionalArgumentInFrontOfTheClosingParenthesisAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1, 2
                                #if NEVER
                                          , 4
                                #endif
                                          );
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that Fix All lays out the argument lists without a conditional directive in their gaps and leaves the
    /// one with such a directive reported and unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyFixAllLaysOutOnlyTheArgumentListsWithoutAConditionalDirective()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, 2,
                                #if FEATURE
                                #endif
                                          3)|};
                                        M{|RH5102:(4, 5,
                                          6)|};
                                        M{|RH5102:(7, 8,
                                          9)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M{|RH5102:(1, 2,
                                 #if FEATURE
                                 #endif
                                           3)|};
                                         M(4,
                                           5,
                                           6);
                                         M(7,
                                           8,
                                           9);
                                     }

                                     int M(params int[] values) => 0;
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
    /// Verifying the specification example: comments outside the parentheses, on lines the fix does not change, do not withhold
    /// the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix()
    {
        const string source = """
                              class C
                              {
                                  void N()
                                  {
                                      M{|RH5102:(1, 2,
                                        3)|};
                                      // note
                                      _ = // note
                                          M{|RH5102:(1, 2,
                                          3)|};
                                  }

                                  int M(params int[] values) => 0;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N()
                                       {
                                           M(1,
                                             2,
                                             3);
                                           // note
                                           _ = // note
                                               M(1,
                                                 2,
                                                 3);
                                       }

                                       int M(params int[] values) => 0;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix is withheld when the argument list it formats holds a lambda whose body declares a local with
    /// a comment between the declaration's own tokens, which the formatter refuses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyNoFixIsOfferedWhenTheArgumentListHoldsADeclarationTheFormatterRefuses()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|RH5102:(1, () =>
                                                         {
                                                             int /* c */ x = 1;
                                                             return x;
                                                         },
                                             3)|};
                                    }

                                    void Call(int a, Func<int> b, int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the fix moves the content and closing lines of a raw string literal argument, whose closing quotes do
    /// not stand in the column of its opening quotes, by the argument's shift instead of aligning them under the opening
    /// quotes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheLinesOfAMisalignedRawStringLiteralArgumentByItsShift(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, """
                                            a
                                            """)|};
                                    }

                                    void M(int a, string s)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           """
                                          a
                                          """);
                                     }

                                     void M(int a, string s)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a raw string literal argument whose lines the argument's shift would move left of the indentation of
    /// the line the argument list starts on is laid out as formatting the document lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutARawStringLiteralArgumentWhoseLinesWouldMoveLeftOfTheListAsTheFormatterDoes(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, """
                                         a
                                         """)|};
                                    }

                                    void M(int a, string s)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           """
                                           a
                                           """);
                                     }

                                     void M(int a, string s)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a raw string literal argument whose lines the argument's shift moves exactly into the indentation of
    /// the line the argument list starts on keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsARawStringLiteralArgumentWhoseLinesMoveIntoTheIndentationOfTheList(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, """
                                           a
                                           """)|};
                                    }

                                    void M(int a, string s)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           """
                                         a
                                         """);
                                     }

                                     void M(int a, string s)
                                     {
                                     }
                                 }
                                 """";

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
                                  private static int Add(int x, int y, int z) => x + y + z;

                                  private static int Inner(int x, int y, int z) => x + y + z;

                                  private static int Use()
                                  {
                                      return Add(Inner(1, 2,
                                                           3),
                                                  5, 6);
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifying the specification example: a conditional directive or a pragma in a gap between the arguments, and a
    /// conditional directive inside an argument, withhold only the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalDirectiveInAGapOrInsideAnArgumentWithholdsOnlyTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, 2,
                                #if DEBUG
                                #endif
                                          3)|};
                                        M{|RH5102:(1, 2,
                                #pragma warning disable CS0168
                                          3)|};
                                        Run{|RH5102:(1, 2,
                                            () =>
                                            {
                                #if DEBUG
                                                System.Console.WriteLine();
                                #endif
                                            })|};
                                    }

                                    int M(params int[] values) => 0;

                                    void Run(int a, int b, System.Action action)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a comment inside an argument, in the body of a lambda, withholds the fix, although it is not between the
    /// arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task CommentInTheBodyOfALambdaArgumentWithholdsTheFix()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(() =>
                                          {
                                              // note
                                              Console.WriteLine();
                                          },
                                          1, 2)|};
                                    }

                                    void M(Action a, int b, int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifying that a conditional directive with alternatives in front of the first argument does not keep the
    /// argument list from being reported, with and without the symbol defined, and that no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalDirectiveWithAlternativesInFrontOfTheFirstArgumentKeepsTheReportAndWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                #if DEBUG
                                          0,
                                #else
                                          1,
                                #endif
                                          2, 3,
                                          4)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
        await VerifyNoCodeFixIsOffered(testData, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifying that the fix of an argument list wrapped only in front of a comma moves the comma behind the argument in
    /// front of it and puts every argument on its own line, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("FMT-BREAK-012")]
    public async Task FixMovesLeadingCommaBehindPreviousArgument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|RH5102:(1
                                             , 2, 3)|};
                                    }

                                    void Call(int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string resultData = """
                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          Call(1,
                                               2,
                                               3);
                                      }

                                      void Call(int a, int b, int c)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, resultData, "\r\n");
    }

    /// <summary>
    /// Verifying that the fix of an argument list wrapped behind its opening parenthesis and in front of a comma joins the
    /// first argument, moves the comma behind it, and puts every argument on its own line, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("FMT-BREAK-012")]
    public async Task FixMovesLeadingCommaOfListWrappedBehindOpeningParenthesis()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|RH5102:(
                                            1
                                            , 2, 3)|};
                                    }

                                    void Call(int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string resultData = """
                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          Call(1,
                                               2,
                                               3);
                                      }

                                      void Call(int a, int b, int c)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, resultData, "\r\n");
    }

    /// <summary>
    /// Verifying that two argument lists wrapped in front of a comma in one document are both fixed, one after the other
    /// and all at once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("FMT-BREAK-012")]
    public async Task FixMovesLeadingCommasOfSeveralArgumentListsInOneDocument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call{|#0:(1
                                             , 2, 3)|};
                                        Call{|#1:(
                                            1
                                            , 2, 3)|};
                                    }

                                    void Call(int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string resultData = """
                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          Call(1,
                                               2,
                                               3);
                                          Call(1,
                                               2,
                                               3);
                                      }

                                      void Call(int a, int b, int c)
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that an argument list laid out with one argument per line and a comma a comment keeps at the start of its
    /// line is not reported, as the formatter leaves it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task VerifyCommentHeldLeadingCommaWithOneArgumentPerLineIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(1,
                                             2 // keep
                                             , 3);
                                    }

                                    void Call(int a, int b, int c)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the input of the conditional directive report: an argument list with a conditional directive whose excluded code holds an argument is reported without a fix, with and without the symbol defined, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyConditionalDirectiveExcludingAnArgumentKeepsTheReportAndWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b, int c, int d)
                                    {
                                        M{|RH5102:(a, b,
                                #if DEBUG
                                          c,
                                #endif
                                          d)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line below the opening parenthesis is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedOnlyBehindOpeningParenthesisIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            1, 2);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on the line of the opening parenthesis and whose closing parenthesis stands on a later line is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedOnlyInFrontOfClosingParenthesisIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1, 2
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line between a line break behind the opening parenthesis and a line break in front of the closing parenthesis is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningAndInFrontOfClosingParenthesisIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            1, 2
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line and whose closing parenthesis a comment holds on a later line is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseClosingParenthesisACommentHoldsOnALaterLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1, 2 // c
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line, kept off the line of the opening parenthesis by a single-line comment, is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseFirstArgumentACommentKeepsOffTheOpeningParenthesisLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M( // c
                                            1, 2);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line below the opening parenthesis, behind a delimited comment in front of the first argument, is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseArgumentsFollowADelimitedCommentBelowTheOpeningParenthesisIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            /* c */ 1, 2);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose only line break lies inside a multi-line comment in front of the first argument is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseFirstArgumentFollowsAMultiLineCommentIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M( /* a
                                            b */ 1, 2);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line, kept off the line of the opening parenthesis by a pragma directive, is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseFirstArgumentADirectiveKeepsOffTheOpeningParenthesisLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                #pragma warning disable CS0168
                                            1, 2);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line between a region directive behind the opening parenthesis and its end directive in front of the closing parenthesis is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWhoseArgumentsARegionEnclosesOnOneLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                #region R
                                            1, 2
                                #endregion // R
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the argument lists of every kind of owner whose arguments all start on one line below the opening parenthesis are not reported: object creation, target-typed object creation, base and this constructor initializers, and a primary constructor base type, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListsWrappedOnlyBehindOpeningParenthesisAreNotReportedForEveryOwner(string endOfLine)
    {
        const string testData = """
                                class B
                                {
                                    public B(int a, int b)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    public C(int a, int b)
                                        : base(
                                            a, b)
                                    {
                                    }

                                    public C(int a)
                                        : this(
                                            a, a)
                                    {
                                    }

                                    void N()
                                    {
                                        _ = new B(
                                            1, 2);
                                        B b = new(
                                            1, 2);
                                    }
                                }

                                class D() : B(
                                    1, 2);
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that argument lists of named and out arguments that all start on one line below the opening parenthesis are not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNamedAndOutArgumentsWrappedOnlyBehindOpeningParenthesisAreNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            a: 1, b: 2);
                                        O(
                                            out var x, out var y);
                                    }

                                    void M(int a, int b)
                                    {
                                    }

                                    void O(out int a, out int b)
                                    {
                                        a = 0;
                                        b = 0;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that argument lists in which every argument starts its own line are not reported, also when the first argument stands below the opening parenthesis, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListsWithEveryArgumentOnItsOwnLineAreNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1,
                                          2);
                                        M(
                                            1,
                                            2);
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of lists that are not reported: arguments that all start on one line, behind a line break after the opening parenthesis, in front of the closing parenthesis, behind a comment or a directive that keeps the first argument off the line of the opening parenthesis, or in front of a comment that holds the closing parenthesis on a later line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task VerifySpecificationExampleOfListsWhoseArgumentsAllStartOnOneLineIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            1, 2);
                                        M(1, 2
                                          );
                                        M( // c
                                            1, 2);
                                        M(
                                #pragma warning disable CS0168
                                            1, 2);
                                        M(1, 2 // c
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of lists that are reported: arguments that start on two lines, or an argument that spans lines next to another argument, also when every argument stands below the opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task VerifySpecificationExampleOfReportedAndCompliantListsIsReportedAsMarked()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, 2,
                                          3)|};
                                        M{|RH5102:(1, () =>
                                        {
                                        })|};
                                        M{|RH5102:(
                                            1, 2,
                                            3)|};
                                        M{|RH5102:(
                                            1, () =>
                                            {
                                            })|};
                                        M(1, 2, 3);
                                        M(1,
                                          2,
                                          3);
                                        M(1,
                                          () =>
                                          {
                                          });
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an argument list whose arguments start on two lines below the opening parenthesis is reported and that the fix, applied to every diagnostic, puts the first argument behind the opening parenthesis and every further argument on its own line, under LF and CRLF line endings, and that formatting the fix result changes nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWithArgumentsOnTwoLinesBelowOpeningParenthesisIsFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                            1, 2,
                                            3)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           2,
                                           3);
                                     }

                                     void M(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list wrapped behind its opening parenthesis whose second argument is a lambda with a block body is reported and fixed to one argument per line, under LF and CRLF line endings, and that formatting the fix result changes nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithASpanningLambdaIsFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                            1, () =>
                                            {
                                            })|};
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           () =>
                                           {
                                           });
                                     }

                                     void M(params object[] values)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list wrapped behind its opening parenthesis is reported when an argument on the shared line is a verbatim string literal that spans lines, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithASpanningVerbatimStringIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                            1, @"a
                                b")|};
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list wrapped behind its opening parenthesis is reported when an argument on the shared line is a raw string literal that spans lines, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithASpanningRawStringIsReported(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                            1, """
                                                a
                                                """)|};
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """";

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list wrapped behind its opening parenthesis is reported when an argument on the shared line is an interpolated string with a line break inside a hole, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithASpanningInterpolatedStringIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        M{|RH5102:(
                                            1, $"{x
                                            }")|};
                                    }

                                    void M(params object[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list wrapped behind its opening parenthesis is reported when an argument on the shared line is a call whose own arguments each start their own line, while that inner list is not reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithASpanningNestedCallIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                            1, P(2,
                                                 3))|};
                                    }

                                    void M(params object[] values)
                                    {
                                    }

                                    int P(int a, int b) => a + b;
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an argument list wrapped behind its opening parenthesis is reported without a code fix when an argument on the shared line spans lines through a multi-line comment inside it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyListWrappedBehindOpeningParenthesisWithACommentSpanningAnArgumentIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(
                                            1, 2 /* a
                                            b */ + 3)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a document lays out the reported list only and leaves the lists whose arguments all start on one line as written, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    [Requirement("RH5102-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixLeavesListsWhoseArgumentsAllStartOnOneLineAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            1, 2);
                                        M{|RH5102:(
                                            1, 2,
                                            3)|};
                                        M(1, 2
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(
                                             1, 2);
                                         M(1,
                                           2,
                                           3);
                                         M(1, 2
                                           );
                                     }

                                     void M(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the with element example of RH5102-001: the argument list of a with element whose arguments share a
    /// line while the list spans lines is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-001")]
    public async Task WithElementArgumentListIsReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    static IEqualityComparer<string> Create(bool ignoreCase) => ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

                                    void M()
                                    {
                                        HashSet<string> a = [with{|RH5102:(4, Create(
                                                                                 true))|}];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix of an argument list whose opening parenthesis stands on the line below the invoked name keeps the
    /// parenthesis on its line: the fix formats the argument list, whose first token keeps its line and column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-PIPE-017")]
    public async Task VerifyFixKeepsOpeningParenthesisBelowTheInvokedName(string endOfLine)
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        Foo
                                        {|RH5102:(1, 2,
                                            3)|};
                                    }

                                    private static void Foo(int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         Foo
                                         (1,
                                          2,
                                          3);
                                     }

                                     private static void Foo(int a, int b, int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which puts every argument on its own line, keeps an anonymous method argument written on one line
    /// as written and aligns the arguments behind it under <c>delegate</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixKeepsAnAnonymousMethodArgumentWrittenOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    object M(System.Func<int> f, int y = 0, int z = 0)
                                    {
                                        return M{|RH5102:(delegate { return 1; },
                                            2, 3)|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     object M(System.Func<int> f, int y = 0, int z = 0)
                                     {
                                         return M(delegate { return 1; },
                                                  2,
                                                  3);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: the fix formats the argument list, and a postfix <c>--</c> below its operand joins it, so the
    /// list becomes one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-053")]
    public async Task VerifyFixJoinsAPostfixOperatorAndPutsTheListOnOneLine()
    {
        const string testData = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        Baz{|RH5102:(1, i
                                            --)|};
                                    }

                                    void Baz(int a, int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         Baz(1, i--);
                                     }

                                     void Baz(int a, int b)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the RH5102-003 shape of a list wrapped only in front of a compound assignment operator inside the first
    /// argument: the fix formats the list as the formatter does, which joins the operator and puts the list on one line,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixPutsListWrappedOnlyInFrontOfAnAssignmentOperatorOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x, int y)
                                    {
                                        M{|RH5102:(x
                                            += 1, y, y)|};
                                    }

                                    int M(int a, int b, int c)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x, int y)
                                     {
                                         M(x += 1, y, y);
                                     }

                                     int M(int a, int b, int c)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5102-003 shape of a list wrapped only in front of the first link of a member access inside the first
    /// argument: the fix formats the list as the formatter does, which joins the member access and puts the list on one line,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixPutsListWrappedOnlyInFrontOfAMemberAccessOnOneLine(string endOfLine)
    {
        const string testData = """
                                class E
                                {
                                    public int B;
                                }

                                class C
                                {
                                    void N(E e, int y)
                                    {
                                        M{|RH5102:(e
                                            .B, y, y)|};
                                    }

                                    int M(int a, int b, int c)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class E
                                 {
                                     public int B;
                                 }

                                 class C
                                 {
                                     void N(E e, int y)
                                     {
                                         M(e.B, y, y);
                                     }

                                     int M(int a, int b, int c)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5102-003 for a closing parenthesis on its own line: the fix puts every argument on its own
    /// line and the closing parenthesis on the line of the last argument, in one pass, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    public async Task FixJoinsTheClosingParenthesisOntoTheLastArgument()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, 2,
                                          3
                                          )|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultData = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(1,
                                            2,
                                            3);
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, resultData, "\r\n");
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a document that holds a reported list nested in a reported list and a second
    /// reported list, each with a closing parenthesis on its own line, joins every closing parenthesis onto its last argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    public async Task FixAllJoinsTheClosingParenthesesOfNestedAndSeparateLists()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(N{|RH5102:(1, 2,
                                            3
                                            )|}, 4, 5)|};
                                        M{|RH5102:(6, 7,
                                          8
                                          )|};
                                    }

                                    int N(params int[] values)
                                    {
                                        return 0;
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string resultData = """
                                  class C
                                  {
                                      void N()
                                      {
                                          M(N(1,
                                              2,
                                              3),
                                            4,
                                            5);
                                          M(6,
                                            7,
                                            8);
                                      }

                                      int N(params int[] values)
                                      {
                                          return 0;
                                      }

                                      void M(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(resultData));
    }

    /// <summary>
    /// Verifies the RH5102-003 example: each argument keeps its spacing, and an argument that spans lines moves onto its own
    /// line as one piece with its second line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheCodeOfEachArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        M{|RH5102:(1+2, 3,
                                          4)|};
                                        M{|RH5102:(a, b +
                                                 a, 3)|};
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int a, int b)
                                     {
                                         M(1+2,
                                           3,
                                           4);
                                         M(a,
                                           b +
                                               a,
                                           3);
                                     }

                                     void M(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5102-003 example: a line break inside an argument that formatting would join is joined, the list is then
    /// judged on one line, and the rest of the argument keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAnArgumentAndPutsTheListOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x, int y)
                                    {
                                        M{|RH5102:(x
                                            += 1+2, y, y)|};
                                    }

                                    void M(int a, int b, int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x, int y)
                                     {
                                         M(x += 1+2, y, y);
                                     }

                                     void M(int a, int b, int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5102-003 example: a lambda whose later lines would start left of the line the argument list starts on is
    /// laid out as the formatter lays it out, its code formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAnArgumentWhoseLaterLinesWouldStartLeftOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Concurrent;

                                class C
                                {
                                    int N(ConcurrentDictionary<string, int> d, string key)
                                    {
                                        return d.GetOrAdd{|RH5102:(key, k =>
                                        {
                                            return  k.Length;
                                        })|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Concurrent;

                                 class C
                                 {
                                     int N(ConcurrentDictionary<string, int> d, string key)
                                     {
                                         return d.GetOrAdd(key,
                                                           k =>
                                                           {
                                                               return k.Length;
                                                           });
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the unbraced body of a loop in a lambda that cannot keep its lines is braced, because the lambda is laid out as
    /// formatting lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-STRUCT-001")]
    public async Task FixBracesTheBodyOfALoopInALambdaThatCannotKeepItsLines(string endOfLine)
    {
        const string testData = """
                                using System.Collections.Concurrent;

                                class C
                                {
                                    int M(ConcurrentDictionary<int, int> d, int key, bool b)
                                    {
                                        return d.GetOrAdd{|RH5102:(key, k =>
                                        {
                                            while (b) b = false;
                                            return k;
                                        })|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Concurrent;

                                 class C
                                 {
                                     int M(ConcurrentDictionary<int, int> d, int key, bool b)
                                     {
                                         return d.GetOrAdd(key,
                                                           k =>
                                                           {
                                                               while (b)
                                                               {
                                                                   b = false;
                                                               }

                                                               return k;
                                                           });
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5102-003 boundary example: an argument whose later line lands exactly in the column of the line the list
    /// starts on keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsAnArgumentWhoseLaterLineLandsInTheColumnOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b, int c)
                                    {
                                        M{|RH5102:(a, b +
                                           c, 3)|};
                                    }

                                    void M(int x, int y, int z)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int a, int b, int c)
                                     {
                                         M(a,
                                           b +
                                         c,
                                           3);
                                     }

                                     void M(int x, int y, int z)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5102-003 boundary example: an argument whose later line would land one column left of
    /// the line the list starts on is laid out as the formatter lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAnArgumentWhoseLaterLineLandsOneColumnLeftOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b, int c)
                                    {
                                        M{|RH5102:(a, b +
                                          c, 3)|};
                                    }

                                    void M(int x, int y, int z)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int a, int b, int c)
                                     {
                                         M(a,
                                           b
                                           + c,
                                           3);
                                     }

                                     void M(int x, int y, int z)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument whose later line would land left of the first column is laid out as the formatter lays it
    /// out, its code formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAnArgumentWhoseLaterLineWouldLandLeftOfColumnZero(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        M{|RH5102:(1, a
                                + b)|};
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int a, int b)
                                     {
                                         M(1,
                                           a
                                           + b);
                                     }

                                     void M(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld when an argument that spans lines has a tab in front of its second line, and that
    /// the diagnostic is still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsWithheldForATabInFrontOfALaterLineOfAnArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        M{|RH5102:(1, a
                                →→→→+ b)|};
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example of a tab in front of a later line of a verbatim string argument: the fix is
    /// offered and the line stays as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabInFrontOfALaterLineOfAVerbatimStringArgumentStaysAsWritten(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int a, string s, int b)
                                  {
                                  }

                                  void M()
                                  {
                                      N{|RH5102:(1, @"x
                              →y",
                                                   3)|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int a, string s, int b)
                                       {
                                       }

                                       void M()
                                       {
                                           N(1,
                                             @"x
                                   →y",
                                             3);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that a content line of a raw string literal argument that holds only whitespace moves with the literal and
    /// counts toward the indentation of the list's line: eleven spaces lose three and start exactly in that column, so the
    /// argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsARawStringLiteralArgumentWhoseWhitespaceOnlyLineMovesIntoTheIndentationOfTheList(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, """
                                            a
                                ···········
                                            b
                                            """)|};
                                    }

                                    void M(int i, string s)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           """
                                          a
                                 ········
                                          b
                                          """);
                                     }

                                     void M(int i, string s)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a raw string literal argument whose content line of ten spaces would start left of the indentation of the
    /// list's line after the shift is laid out as formatting lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutARawStringLiteralArgumentWhoseWhitespaceOnlyLineWouldMoveLeftOfTheListAsTheFormatterDoes(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, """
                                            a
                                ··········
                                            b
                                            """)|};
                                    }

                                    void M(int i, string s)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           """
                                           a
                                 ········
                                           b
                                           """);
                                     }

                                     void M(int i, string s)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that an empty content line of a raw string literal argument does not count toward the indentation of the
    /// list's line, so the argument keeps its code and the line stays empty
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5102-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsARawStringLiteralArgumentWithAnEmptyContentLineThatMovesLeft(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M{|RH5102:(1, """
                                            a

                                            b
                                            """)|};
                                    }

                                    void M(int i, string s)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           """
                                          a

                                          b
                                          """);
                                     }

                                     void M(int i, string s)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: a line break behind an ordering's comma, which the formatter joins, leaves the argument list on
    /// one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-BREAK-063")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnArgumentListOnOneLineWhoseOrderByClauseIsJoined(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        N{|RH5102:(1, from y in xs orderby y,
                                             -y select y)|};
                                    }

                                    void N(int a, object b)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         N(1, from y in xs orderby y, -y select y);
                                     }

                                     void N(int a, object b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts the argument list on one line when an <c>orderby</c> clause in an argument has only orderings on
    /// one line each, also when formatting would break the block of a lambda or an anonymous method in one of them over several
    /// lines: the ordering keeps its line, so it wraps nothing
    /// </summary>
    /// <param name="ordering">Ordering that formatting would break over several lines</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("xs.Count(z => { return true; })", "\n", DisplayName = "Block of a lambda, LF")]
    [DataRow("xs.Count(z => { return true; })", "\r\n", DisplayName = "Block of a lambda, CRLF")]
    [DataRow("xs.Count(delegate(int z) { return true; })", "\n", DisplayName = "Block of an anonymous method, LF")]
    [DataRow("xs.Count(delegate(int z) { return true; })", "\r\n", DisplayName = "Block of an anonymous method, CRLF")]
    public async Task VerifyFixJoinsAnOrderByClauseInAnArgumentWithAOneLineBlockThatFormattingWouldBreak(string ordering, string endOfLine)
    {
        await VerifyFixJoinsOrderByClauseInAnArgument(ordering, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts the argument list on one line when an <c>orderby</c> clause in an argument has only orderings on
    /// one line each, also when formatting would break a conditional expression, a switch expression, or an initializer in one of
    /// them over several lines: the ordering keeps its line, so it wraps nothing
    /// </summary>
    /// <param name="ordering">Ordering that formatting would break over several lines</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("y > 1 ? y > 2 ? 1 : 2 : 3", "\n", DisplayName = "Nested conditional expression, LF")]
    [DataRow("y > 1 ? y > 2 ? 1 : 2 : 3", "\r\n", DisplayName = "Nested conditional expression, CRLF")]
    [DataRow("y switch { 1 => 2, _ => 3 }", "\n", DisplayName = "Switch expression, LF")]
    [DataRow("y switch { 1 => 2, _ => 3 }", "\r\n", DisplayName = "Switch expression, CRLF")]
    [DataRow("new R { A = y }.A", "\n", DisplayName = "Object initializer, LF")]
    [DataRow("new R { A = y }.A", "\r\n", DisplayName = "Object initializer, CRLF")]
    [DataRow("(new R() with { A = y }).A", "\n", DisplayName = "With expression, LF")]
    [DataRow("(new R() with { A = y }).A", "\r\n", DisplayName = "With expression, CRLF")]
    public async Task VerifyFixJoinsAnOrderByClauseInAnArgumentWithAOneLineExpressionThatFormattingWouldBreak(string ordering, string endOfLine)
    {
        await VerifyFixJoinsOrderByClauseInAnArgument(ordering, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: an ordering written over several lines keeps the line break behind the comma of an <c>orderby</c> clause in
    /// an argument, so the argument spans several lines and starts its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnOrderByClauseInAnArgumentWithAnOrderingWrittenOverSeveralLines(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        N{|RH5102:(1, from y in xs orderby xs.Count(z => { return true; }),
                                                    y
                                                    + 1, -y select y)|};
                                    }

                                    void N(int a, object b)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         N(1,
                                           from y in xs orderby xs.Count(z => { return true; }),
                                                  y
                                                  + 1, -y select y);
                                     }

                                     void N(int a, object b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts the arguments of a call inside a tuple on one line, as formatting the document does, in every tuple a Fix
    /// All reaches
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("FMT-BREAK-100")]
    public async Task VerifyArgumentsInsideATupleAreJoined(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int first, int second, bool isActive)
                                    {
                                        var sums = (Sum{|RH5102:(first, second,
                                                        3)|}, 1);
                                        var more = (2, Sum{|RH5102:(first, second,
                                                           4)|});
                                    }

                                    int Sum(int first, int second, int third)
                                    {
                                        return first;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int first, int second, bool isActive)
                                     {
                                         var sums = (Sum(first, second, 3), 1);
                                         var more = (2, Sum(first, second, 4));
                                     }

                                     int Sum(int first, int second, int third)
                                     {
                                         return first;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example of a raw string literal indented with tabs: it moves with its argument, its
    /// indentation is written as spaces, and its value stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleARawStringArgumentIndentedWithTabsIsWrittenWithSpaces(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  void N(int a, string s, int b)
                                  {
                                  }

                                  void M()
                                  {
                                      N{|RH5102:(1, """
                              →→x
                              →→""",
                                                   3)|};
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       void N(int a, string s, int b)
                                       {
                                       }

                                       void M()
                                       {
                                           N(1,
                                             """
                                             x
                                             """,
                                             3);
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an argument is laid out as formatting lays it out where the target's line starts in column 0 and the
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
                              class C { static string F(int a, int b, string c) => c;
                              string _x = F{|RH5102:(1, 2, """
                              →→a
                              →→  b
                              →→""")|}; }
                              """";
        const string fixedSource = """"
                                   class C { static string F(int a, int b, string c) => c;
                                   string _x = F(1,
                                                 2,
                                                 """
                                                 a
                                                   b
                                                 """); }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5102-004: a <c>/** */</c> comment in front of the opening parenthesis withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /** note */ {|RH5102:(1, 2,
                                            3)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the name, in front of an opening parenthesis on the next line, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /// note
                                            {|RH5102:(1, 2,
                                            3)|};
                                    }

                                    int M(params int[] values) => 0;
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
    [Requirement("RH5102-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /** note */ {|RH5102:(1, 2,
                                            3)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH5102-004: inside an interpolated string that spans lines, where RH5104 does not report the comment, a
    /// <c>/** */</c> comment in front of the opening parenthesis withholds the fix where documentation comments are parsed, and keeps it where they are
    /// not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5102-004")]
    public async Task SpecExampleDocumentationCommentInFrontOfTheOpeningParenthesisInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testCode = """"
                                class C
                                {
                                    static int M(params int[] values) => 0;

                                    string N() => $"""
                                        {M /** note */ {|RH5102:(1, 2,
                                            3)|}}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     static int M(params int[] values) => 0;

                                     string N() => $"""
                                         {M /** note */ (1,
                                                         2,
                                                         3)}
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
    [Requirement("RH5102-004")]
    public async Task DocumentationCommentInTheListOrOnItsOwnLineWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M{|RH5102:(1, /** note */ 2,
                                            3)|};
                                        _ = M
                                            /** note */
                                            {|RH5102:(1, 2,
                                            3)|};
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that the fix writes no line break between the clauses of a query in a part it keeps, whether all of them share a line,
    /// as in the second argument, or only some, as in the third
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument(string endOfLine)
    {
        const string source = """
                              using System.Linq;

                              class C
                              {
                                  void M(int[] xs, bool b)
                                  {
                                      N{|RH5102:(1, from x in xs select x,
                                          from x in xs
                                          where x > 0 select x)|};
                                  }

                                  void N(int i, object o, object p)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   class C
                                   {
                                       void M(int[] xs, bool b)
                                       {
                                           N(1,
                                             from x in xs select x,
                                             from x in xs
                                             where x > 0 select x);
                                       }

                                       void N(int i, object o, object p)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the fix puts the argument list on one line when an <c>orderby</c> clause in an argument has the given ordering
    /// </summary>
    /// <param name="ordering">Ordering that formatting would break over several lines</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixJoinsOrderByClauseInAnArgument(string ordering, string endOfLine)
    {
        var testCode = $$"""
                         using System.Linq;

                         class C
                         {
                             void M(int[] xs)
                             {
                                 N{|RH5102:(1, from y in xs orderby y, {{ordering}},
                                             -y select y)|};
                             }

                             void N(int a, object b)
                             {
                             }
                         }

                         struct R
                         {
                             public int A;
                         }
                         """;
        var fixedCode = $$"""
                          using System.Linq;

                          class C
                          {
                              void M(int[] xs)
                              {
                                  N(1, from y in xs orderby y, {{ordering}}, -y select y);
                              }

                              void N(int a, object b)
                              {
                              }
                          }

                          struct R
                          {
                              public int A;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    private static int Add(int x, int y, int z) => x + y + z;

                                    private static int Inner(int x, int y, int z) => x + y + z;

                                    private static int Use()
                                    {
                                        return Add{|#0:(Inner{|#1:(1, 2,
                                                             3)|},
                                                    5, 6)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     private static int Add(int x, int y, int z) => x + y + z;

                                     private static int Inner(int x, int y, int z) => x + y + z;

                                     private static int Use()
                                     {
                                         return Add(Inner(1,
                                                          2,
                                                          3),
                                                    5,
                                                    6);
                                     }
                                 }
                                 """;

        // The inner argument list stands inside the first argument of the outer list, which keeps it as written and
        // leaves it reported; one Fix All application still has to correct both diagnostics, as applying the fixes one
        // after the other does
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}