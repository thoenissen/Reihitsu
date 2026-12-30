using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5101FirstArgumentShouldBeOnSameLineAnalyzer"/> and <see cref="RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests : BatchCodeFixTestsBase<RH5101FirstArgumentShouldBeOnSameLineAnalyzer, RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that valid argument placements produce no diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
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

                                        // First arg on same line, rest on subsequent lines
                                        Console.WriteLine("test1",
                                                          "test2",
                                                          "test3");

                                        // Single argument
                                        Console.WriteLine("test1");

                                        // No arguments
                                        Console.WriteLine();

                                        // Constructor call
                                        var obj = new System.Text.StringBuilder("initial",
                                                                                16);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that first argument on a new line is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("RH5101-002")]
    [Requirement("RH5101-003")]
    public async Task VerifyFirstArgumentOnNewLineIsDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Console.WriteLine(
                                            {|#0:"test1"|},
                                            "test2");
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
                                                            "test2");
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that first argument on a new line in a constructor call is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("RH5101-002")]
    [Requirement("RH5101-003")]
    public async Task VerifyFirstArgumentOnNewLineInConstructorCallIsDetectedAndFixed()
    {
        const string testData = """
                                using System;
                                using System.Text;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var sb = new StringBuilder(
                                            {|#0:"initial"|},
                                            16);
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;
                                  using System.Text;

                                  internal class TestClass
                                  {
                                      void Method()
                                      {
                                          var sb = new StringBuilder("initial",
                                                                     16);
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an argument list carrying a comment in the join gap is not flagged, because the formatter
    /// refuses to collapse the first argument across that comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyCommentedArgumentListIsNotFlagged()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Console.WriteLine( // note
                                            "test1",
                                            "test2");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that no code fix action is registered for an argument list carrying a comment in the join gap,
    /// so the code fix does not offer a no-op action.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCommentedArgumentListIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   using System;

                                   internal class TestClass
                                   {
                                       void Method()
                                       {
                                           Console.WriteLine( // note
                                               "test1",
                                               "test2");
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that an argument list carrying a preprocessor directive in the join gap is not flagged, because the
    /// formatter refuses to collapse the first argument across that directive.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyDirectiveInArgumentGapIsNotFlagged()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Console.WriteLine(
                                #if FEATURE
                                #endif
                                            "test1",
                                            "test2");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a documentation comment in the join gap is gated like other comments, so the gate and the
    /// formatter agree on what counts as a comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyDocumentationCommentedArgumentListIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   using System;

                                   internal class TestClass
                                   {
                                       void Method()
                                       {
                                           Console.WriteLine(
                                               /// note
                                               "test1",
                                               "test2");
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that an argument list which carries a comment after the closing parenthesis is reported.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private static int Add(int x, int y) => x + y;

                                    private static int Use()
                                    {
                                        return Add(
                                            {|#0:1|},
                                            2) /* note */ + 3;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an argument list which carries a comment after the closing parenthesis is offered a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y) => x + y;

                                       private static int Use()
                                       {
                                           return Add(
                                               1,
                                               2) /* note */ + 3;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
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
                                    private static int Add(int x, int y) => x + y;

                                    private static int Use()
                                    {
                                        return Add(
                                            {|#0:1|},
                                            2) + 3;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the control case: the identical input without the trailing comment is offered a code fix.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyWithoutTrailingCommentIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y) => x + y;

                                       private static int Use()
                                       {
                                           return Add(
                                               1,
                                               2) + 3;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
                                                               .First()
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment after the closing parenthesis is fixed and the comment stays where it was written.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-003")]
    [Requirement("RH5101-004")]
    public async Task VerifyTrailingCommentAfterClosingParenthesisIsFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private static int Add(int x, int y) => x + y;

                                    private static int Use()
                                    {
                                        return Add(
                                            {|#0:1|},
                                            2) /* note */ + 3;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class TestClass
                                  {
                                      private static int Add(int x, int y) => x + y;

                                      private static int Use()
                                      {
                                          return Add(1,
                                                     2) /* note */ + 3;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a comment written before the opening parenthesis still withholds the code fix. The rewrite is
    /// delegated to the shared formatter, which restores the first token's leading trivia only when that token does
    /// not start a line, so this region is not released together with the trailing one.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyCommentBeforeTheOpeningParenthesisWithholdsTheCodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y) => x + y;

                                       private static int Use()
                                       {
                                           return Add
                                               /* note */ (
                                               1,
                                               2) + 3;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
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
    [Requirement("RH5101-004")]
    public async Task VerifyCommentAdjacentToTheClosingParenthesisIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static int Add(int x, int y) => x + y;

                                       private static int Use()
                                       {
                                           return Add(
                                               1,
                                               2)/* note */ + 3;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
                                                               .First()
                                                               .GetLocation());

        Assert.IsNotEmpty(actions);
    }

    /// <summary>
    /// Verifying that a first argument below the opening parenthesis of an implicit object creation is reported on
    /// the first argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("RH5101-002")]
    public async Task VerifyFirstArgumentOnNewLineInImplicitObjectCreationIsReported()
    {
        const string testData = """
                                using System.Text;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        StringBuilder sb = new(
                                            {|#0:"initial"|});
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a first argument below the opening parenthesis of a constructor initializer is reported on the
    /// first argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("RH5101-002")]
    public async Task VerifyFirstArgumentOnNewLineInConstructorInitializerIsReported()
    {
        const string testData = """
                                internal class BaseClass
                                {
                                    public BaseClass(params int[] values)
                                    {
                                    }
                                }

                                internal class TestClass : BaseClass
                                {
                                    public TestClass()
                                        : base(
                                            {|#0:1|})
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a first argument below the opening parenthesis of a primary constructor's base type is reported
    /// on the first argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    [Requirement("RH5101-002")]
    public async Task VerifyFirstArgumentOnNewLineInPrimaryConstructorBaseTypeIsReported()
    {
        const string testData = """
                                internal class BaseClass
                                {
                                    public BaseClass(params int[] values)
                                    {
                                    }
                                }

                                internal class TestClass(int a) : BaseClass(
                                    {|#0:a|})
                                {
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix lays out the argument list under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-003")]
    public async Task VerifyFirstArgumentOnNewLineIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                            {|#0:1|},
                                            2);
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
                                               2);
                                      }

                                      void Call(params int[] values)
                                      {
                                      }
                                  }
                                  """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(resultData),
                     Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a comment on a line of its own in front of the first argument keeps the list from being
    /// reported, because the gap in front of the first argument holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyCommentOnOwnLineBeforeFirstArgumentIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                            // first
                                            1,
                                            2);
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a block comment ending in front of the first argument on its line keeps the list from being
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyBlockCommentEndingBeforeFirstArgumentIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                            /* first */ 1,
                                            2);
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that disabled text in front of the first argument keeps the list from being reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyDisabledTextBeforeFirstArgumentIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                #if false
                                            0,
                                #endif
                                            1,
                                            2);
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a comment behind an argument inside the list is reported and withholds the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyCommentInsideArgumentListWithholdsTheCodeFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                            {|#0:1|}, // first
                                            2);
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:", string.Empty).Replace("|}", string.Empty),
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a preprocessor directive between two arguments is reported and withholds the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyDirectiveInsideArgumentListWithholdsTheCodeFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                            {|#0:1|},
                                #if DEBUG
                                #endif
                                            2);
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:", string.Empty).Replace("|}", string.Empty),
                                                   RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ArgumentListSyntax>()
                                                               .First()
                                                               .Arguments
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a comment inside an argument, in the body of a lambda, withholds the fix, although it is not between the
    /// arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task CommentInTheBodyOfALambdaArgumentWithholdsTheFix()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:() =>
                                            {
                                                // note
                                                Console.WriteLine();
                                            }|},
                                            1,
                                            2);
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
    /// Verifying the specification example: comments outside the parentheses, on lines the fix does not change, do not withhold
    /// the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix()
    {
        const string source = """
                              class C
                              {
                                  void N()
                                  {
                                      M(
                                          {|RH5101:1|},
                                          2);
                                      // note
                                      _ = // note
                                          M(
                                          {|RH5101:1|},
                                          2);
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
                                             2);
                                           // note
                                           _ = // note
                                               M(1,
                                                 2);
                                       }

                                       int M(params int[] values) => 0;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix that moves a raw string literal onto the line of the opening parenthesis lays out its content
    /// and closing quotes as formatting the document lays them out
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixLaysOutAMovedRawStringLiteralAsTheFormatterDoes()
    {
        const string testCode = """"
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:"""
                                            a
                                            """|},
                                            2);
                                    }

                                    void M(string s, int a)
                                    {
                                    }
                                }
                                """";

        await VerifyCodeFixMatchesFormatter(testCode);
        await VerifyCodeFixMatchesFormatter(NormalizeToCarriageReturnLineFeed(testCode));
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
                                  private static string Outer(string a, string b) => a + b;

                                  private static string Inner(string a, string b) => a + b;

                                  private static string Use()
                                  {
                                      return Outer(
                                          Inner(
                                              "a",
                                              "b"),
                                          "c");
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifying that the fix of an argument list wrapped behind its opening parenthesis and in front of a comma joins the
    /// first argument, moves the comma behind it, and puts every argument on its own line, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-003")]
    [Requirement("FMT-BREAK-012")]
    public async Task FixMovesLeadingCommaOfListWrappedBehindOpeningParenthesis()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(
                                            {|RH5101:1|}
                                            , 2, 3);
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
    /// Verifies the with element example of RH5101-001: a first argument of a with element below its opening
    /// parenthesis is reported and joined, and a with element on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-001")]
    public async Task WithElementFirstArgumentBelowParenthesisIsReportedAndJoined()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        List<int> a = [with(
                                            {|RH5101:4|}), 1];
                                        List<int> b = [with(4), 1];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M()
                                     {
                                         List<int> a = [with(4), 1];
                                         List<int> b = [with(4), 1];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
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
                                        (
                                            {|RH5101:1|}, 2);
                                    }

                                    private static void Foo(int a, int b)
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
                                         (1, 2);
                                     }

                                     private static void Foo(int a, int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the argument list, joins the wrapped list of a conditional element access in the first
    /// argument, as it joins the list of an element access there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-014")]
    public async Task VerifyFixJoinsConditionalElementAccessListInTheFirstArgument(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int[,] c)
                                    {
                                        N(
                                            {|RH5101:c?[1,
                                               2] ?? 0|}, 3);
                                    }

                                    void N(int a, int b)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int[,] c)
                                     {
                                         N(c?[1, 2] ?? 0, 3);
                                     }

                                     void N(int a, int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps an anonymous method argument written on one line as written, so the argument list it joins
    /// onto the opening parenthesis stays on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixKeepsAnAnonymousMethodArgumentWrittenOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    object M(System.Func<int> f, int y = 0)
                                    {
                                        return M(
                                            {|RH5101:delegate { return 1; }|}, 2);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     object M(System.Func<int> f, int y = 0)
                                     {
                                         return M(delegate { return 1; }, 2);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5101-003 for a closing parenthesis on its own line: the fix joins the first argument and puts
    /// the closing parenthesis on the line of the last argument, in one pass, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-003")]
    public async Task FixJoinsTheClosingParenthesisOntoTheLastArgument()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:1|}, 2
                                            );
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
                                          M(1, 2);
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
    /// Verifies that the fix, which formats the argument list, leaves the list on one line when its only other line break split
    /// a member access inside the first argument
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-061")]
    public async Task VerifyFixLeavesTheListOnOneLineWhenTheFirstArgumentSplitAMemberAccess(string endOfLine)
    {
        const string testCode = """
                                class E
                                {
                                    public int B;
                                }

                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a;
                                    }

                                    void N(E e, int y)
                                    {
                                        M(
                                            {|RH5101:e.
                                            B|}, y);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class E
                                 {
                                     public int B;
                                 }

                                 class C
                                 {
                                     int M(int a, int b)
                                     {
                                         return a;
                                     }

                                     void N(E e, int y)
                                     {
                                         M(e.B, y);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example for RH5101: the fix moves the argument onto the line of the opening parenthesis and
    /// keeps the spacing inside it, where formatting the document would also write <c>1 + 2</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("RH5101-003")]
    public async Task FixKeepsTheSpacingInsideAnArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:1+2|},
                                            3);
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1+2,
                                           3);
                                     }

                                     void M(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example for RH5101: an argument that spans lines and a lambda with a block body each move
    /// as one piece with their first token, keeping their later lines relative to it and the code of the lambda body
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5101-003")]
    public async Task FixMovesAnArgumentThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N(int a, int b, int c)
                                    {
                                        M(
                                            {|RH5101:a+b
                                                + c|},
                                            3);
                                        Q(
                                            {|RH5101:x =>
                                            {
                                                int  y = x;
                                                return y;
                                            }|},
                                            3);
                                    }

                                    void M(int x, int y)
                                    {
                                    }

                                    void Q(Func<int, int> f, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void N(int a, int b, int c)
                                     {
                                         M(a+b
                                               + c,
                                           3);
                                         Q(x =>
                                           {
                                               int  y = x;
                                               return y;
                                           },
                                           3);
                                     }

                                     void M(int x, int y)
                                     {
                                     }

                                     void Q(Func<int, int> f, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-013 example for RH5101: a line inside a verbatim string that spans lines keeps its column when
    /// the argument moves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5101-003")]
    public async Task FixKeepsTheColumnOfALineInsideAVerbatimStringArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:@"a
                                b"|},
                                            2);
                                    }

                                    void M(string s, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(@"a
                                 b",
                                           2);
                                     }

                                     void M(string s, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5101-003 example: a line break that formatting would join inside an argument is joined, the list is
    /// then laid out on one line, and the other argument keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAnArgumentAndKeepsTheRestOfItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        F(
                                            {|RH5101:out
                                            var v|}, 1+2);
                                    }

                                    void F(out int a, int b)
                                    {
                                        a = 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         F(out var v, 1+2);
                                     }

                                     void F(out int a, int b)
                                     {
                                         a = 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5101-003 example: a lambda whose block body is written on one line keeps its line, so the argument list
    /// is judged on it and stays on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheListOnOneLineWhenEveryArgumentIsWrittenOnOneLine(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        Q(
                                            {|RH5101:x => { return x; }|}, 1);
                                    }

                                    void Q(Func<int, int> f, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void N()
                                     {
                                         Q(x => { return x; }, 1);
                                     }

                                     void Q(Func<int, int> f, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5101-003 example of a nested argument list that is reported as well: the line breaks formatting would
    /// join inside the argument are joined, so one application of the fix to the outer list corrects both lists, and fixing
    /// every diagnostic gives the same result
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixOfTheOuterListJoinsANestedReportedListInsideItsArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:P(
                                                {|RH5101:1|}, 2)|}, 3);
                                    }

                                    int P(int a, int b)
                                    {
                                        return a;
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedByOuterData = """
                                        class C
                                        {
                                            void N()
                                            {
                                                M(P(1, 2), 3);
                                            }

                                            int P(int a, int b)
                                            {
                                                return a;
                                            }

                                            void M(int x, int y)
                                            {
                                            }
                                        }
                                        """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(P(1, 2), 3);
                                     }

                                     int P(int a, int b)
                                     {
                                         return a;
                                     }

                                     void M(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId,
                                                        root => root.DescendantNodes()
                                                                    .OfType<ArgumentListSyntax>()
                                                                    .First()
                                                                    .Arguments[0]
                                                                    .GetLocation());

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the first FMT-PIPE-035 example through the RH5101 fix: the first argument keeps its spacing, the second moves
    /// as one piece with its continuation line, and the line break inside the third is joined
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5101-003")]
    public async Task FixKeepsTheCodeOfEveryArgumentAndJoinsOnlyTheLineBreakFormattingWouldJoin(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b, int c, int x)
                                    {
                                        M(
                                            {|RH5101:1+2|},
                                            a+b
                                                + c,
                                            x
                                            += 1);
                                    }

                                    void M(int p, int q, int r)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int a, int b, int c, int x)
                                     {
                                         M(1+2,
                                           a+b
                                               + c,
                                           x += 1);
                                     }

                                     void M(int p, int q, int r)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the lines of a raw string literal move with the argument that holds it, here to the right, closing
    /// quotes included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheLinesOfARawStringArgumentToTheRightWithItsFirstLine(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        LongMethodName(
                                            {|RH5101:"""
                                            a
                                              b
                                            """|},
                                            2);
                                    }

                                    void LongMethodName(string s, int i)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         LongMethodName("""
                                                        a
                                                          b
                                                        """,
                                                        2);
                                     }

                                     void LongMethodName(string s, int i)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the lines of a raw string literal move to the left with the argument that holds it, and that a content
    /// line holding only whitespace loses as much of it as the shift removes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheLinesOfARawStringArgumentToTheLeftAndShortensAWhitespaceOnlyLine(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:"""
                                            a
                                ········
                                            b
                                            """|},
                                            2);
                                    }

                                    void M(string s, int i)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N()
                                     {
                                         M("""
                                           a
                                 ······
                                           b
                                           """,
                                           2);
                                     }

                                     void M(string s, int i)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that a line holding only whitespace inside an argument that moves, outside any literal, is written empty while
    /// the argument keeps its other lines and its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixWritesAWhitespaceLineInsideAMovedArgumentEmpty(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        Q(
                                            {|RH5101:x =>
                                            {
                                                int  y = x;
                                ········
                                                return y;
                                            }|},
                                            3);
                                    }

                                    void Q(Func<int, int> f, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void N()
                                     {
                                         Q(x =>
                                           {
                                               int  y = x;

                                               return y;
                                           },
                                           3);
                                     }

                                     void Q(Func<int, int> f, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld when an argument that spans lines has a tab in the whitespace in front of its first
    /// line, and that the diagnostic is still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsWithheldForATabInFrontOfTheFirstLineOfAnArgumentThatSpansLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int a, int b, int c)
                                    {
                                        M(
                                →   {|RH5101:a+b
                                                + c|},
                                            3);
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine));
    }

    /// <summary>
    /// Verifies that arguments holding the same tokens with different spacing each keep their own spacing, so an argument is
    /// never mapped back by its text
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfArgumentsWithTheSameTokensButDifferentSpacing(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(
                                            {|RH5101:1+2|}, 1 + 2, 1+2);
                                    }

                                    void M(int x, int y, int z)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1+2, 1 + 2, 1+2);
                                     }

                                     void M(int x, int y, int z)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix completes for a list of two thousand arguments and for an argument that nests two hundred
    /// invocations, and keeps the code of every argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixCompletesForALongListAndADeeplyNestedArgument()
    {
        var arguments = string.Join(", ", Enumerable.Repeat("1+2", 2000));
        var firstArgument = "{|RH5101:1+2|}";
        var otherArguments = string.Join(", ", Enumerable.Repeat("1+2", 1999));
        var nested = $"{string.Concat(Enumerable.Repeat("P(", 200))}1+2{new string(')', 200)}";
        var testData = $$"""
                         class C
                         {
                             void N()
                             {
                                 M(
                                     {{firstArgument}}, {{otherArguments}});
                                 Q(
                                     {|RH5101:{{nested}}|}, 2);
                             }

                             void M(params int[] values)
                             {
                             }

                             void Q(int a, int b)
                             {
                             }

                             int P(int a)
                             {
                                 return a;
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              void N()
                              {
                                  M({{arguments}});
                                  Q({{nested}}, 2);
                              }

                              void M(params int[] values)
                              {
                              }

                              void Q(int a, int b)
                              {
                              }

                              int P(int a)
                              {
                                  return a;
                              }
                          }
                          """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, "\n");
    }

    /// <summary>
    /// Verifies the RH5101-003 example of an operator line: <c>+"x"</c>, written four columns right of <c>"b"</c>, moves eleven
    /// columns with <c>"b"</c> and <c>"a"</c>, which the join moves, not nine with the argument, and keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAnOperatorLineWithTheJoinedTokenItHangsFromAndKeepsItsOffset(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static string Outer(string a, string b) => a + b;

                                    static string Inner(string a, string b) => a + b;

                                    static string Use()
                                    {
                                        return Outer(
                                            {|RH5101:Inner(
                                                {|RH5101:"a"|},
                                                "b"
                                                    +"x")|},
                                            "c");
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static string Outer(string a, string b) => a + b;

                                     static string Inner(string a, string b) => a + b;

                                     static string Use()
                                     {
                                         return Outer(Inner("a",
                                                            "b"
                                                                +"x"),
                                                      "c");
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5101-003 example of a line written in another column than the token it hangs from: <c>"b"</c>, written
    /// one column right of <c>"a"</c>, moves eleven columns with <c>"a"</c>, which the join moves, and stays one column right
    /// of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsALineWrittenOneColumnRightOfTheJoinedTokenOneColumnRightOfIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static string Outer(string a, string b) => a + b;

                                    static string Inner(string a, string b) => a + b;

                                    static string Use()
                                    {
                                        return Outer(
                                            {|RH5101:Inner(
                                                {|RH5101:"a"|},
                                                 "b")|},
                                            "c");
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static string Outer(string a, string b) => a + b;

                                     static string Inner(string a, string b) => a + b;

                                     static string Use()
                                     {
                                         return Outer(Inner("a",
                                                             "b"),
                                                      "c");
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line written one column left of the token it hangs from keeps that offset: <c>"b"</c>, written one
    /// column left of <c>"a"</c>, moves eleven columns with <c>"a"</c>, which the join moves, into column 26, not nine columns
    /// with the argument into column 24
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsALineWrittenOneColumnLeftOfTheJoinedTokenOneColumnLeftOfIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static string Outer(string a, string b) => a + b;

                                    static string Inner(string a, string b) => a + b;

                                    static string Use()
                                    {
                                        return Outer(
                                            {|RH5101:Inner(
                                                {|RH5101:"a"|},
                                               "b")|},
                                            "c");
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static string Outer(string a, string b) => a + b;

                                     static string Inner(string a, string b) => a + b;

                                     static string Use()
                                     {
                                         return Outer(Inner("a",
                                                           "b"),
                                                      "c");
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line breaks behind the question mark and the colon of a conditional expression in an argument are kept
    /// where they are written, although the line-break phase moves them in front of those tokens, and that the argument moves
    /// as one piece, so the list is wrapped
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(bool a)
                                    {
                                        M(
                                            {|RH5101:a ?
                                                1 :
                                                2|},
                                            3);
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(bool a)
                                     {
                                         M(a ?
                                               1 :
                                               2,
                                           3);
                                     }

                                     void M(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line break behind the question mark of a conditional expression in an argument, whose colon already
    /// starts its line, is kept where it is written, although the line-break phase moves it in front of the question mark
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreakBehindTheQuestionMarkOfAConditionalArgumentWhoseColonStartsItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(bool a)
                                    {
                                        M(
                                            {|RH5101:a ?
                                                1
                                                : 2|},
                                            3);
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(bool a)
                                     {
                                         M(a ?
                                               1
                                               : 2,
                                           3);
                                     }

                                     void M(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that every later line of a raw interpolated string argument, the line that starts in a hole and the closing
    /// quotes included, moves by the ten columns its opening quotes move
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesTheLinesOfARawInterpolatedStringArgumentByItsShift(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void N(int x)
                                    {
                                        Q.M(
                                  {|RH5101:$"""
                                    a{
                                      x}b
                                    """|},
                                  2);
                                    }
                                }

                                static class Q
                                {
                                    public static void M(string s, int i)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         Q.M($"""
                                               a{
                                                 x}b
                                               """,
                                             2);
                                     }
                                 }

                                 static class Q
                                 {
                                     public static void M(string s, int i)
                                     {
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts at a hole of a verbatim interpolated string argument keeps its column when the argument
    /// moves ten columns to the right
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfAHoleLineOfAVerbatimInterpolatedStringArgumentThatMovesRight(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        Q.M(
                                  {|RH5101:$@"a{
                                      x}b"|},
                                  2);
                                    }
                                }

                                static class Q
                                {
                                    public static void M(string s, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         Q.M($@"a{
                                       x}b",
                                             2);
                                     }
                                 }

                                 static class Q
                                 {
                                     public static void M(string s, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts at a hole of a verbatim interpolated string argument keeps its column when the argument
    /// moves two columns to the left, and does not count as a line left of the list's line, so the argument keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfAHoleLineOfAVerbatimInterpolatedStringArgumentThatMovesLeft(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        M(
                                            {|RH5101:$@"a{
                                      x}b"|},
                                            2);
                                    }

                                    void M(string s, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         M($@"a{
                                       x}b",
                                           2);
                                     }

                                     void M(string s, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line in column 0 that starts at a hole of a non-verbatim interpolated string argument keeps its column
    /// when the argument moves ten columns to the right
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfAHoleLineOfAnInterpolatedStringArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        Q.M(
                                  {|RH5101:$"a{
                                x}b"|},
                                  2);
                                    }
                                }

                                static class Q
                                {
                                    public static void M(string s, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         Q.M($"a{
                                 x}b",
                                             2);
                                     }
                                 }

                                 static class Q
                                 {
                                     public static void M(string s, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing quote of a verbatim interpolated string argument, written in column 0, keeps its column when
    /// the argument moves ten columns to the right
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheColumnOfTheClosingQuoteOfAVerbatimInterpolatedStringArgument(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        Q.M(
                                  {|RH5101:$@"a{x}
                                "|},
                                  2);
                                    }
                                }

                                static class Q
                                {
                                    public static void M(string s, int i)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         Q.M($@"a{x}
                                 ",
                                             2);
                                     }
                                 }

                                 static class Q
                                 {
                                     public static void M(string s, int i)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change document's example: the fix, which lays out the argument list, joins the line break behind a
    /// parameter's attribute list inside the lambda it keeps as a part and leaves the list on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("RH5101-003")]
    public async Task VerifyFixLeavesTheListOnOneLineWhenTheFirstArgumentIsALambdaWithAJoinedParameterAttribute(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    void M(Func<int, int> f, int b)
                                    {
                                    }

                                    void N(int y)
                                    {
                                        M(
                                            {|RH5101:([A]
                                            int a) => a|}, y);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute
                                 {
                                 }

                                 class C
                                 {
                                     void M(Func<int, int> f, int b)
                                     {
                                     }

                                     void N(int y)
                                     {
                                         M(([A] int a) => a, y);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line in a hole of a non-raw interpolated string that stands in a hole of a raw string literal argument
    /// moves with the raw string, by the ten columns its opening quotes move
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5101-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesALineInAHoleOfAnInterpolatedStringNestedInARawStringArgumentWithTheRawString(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    static string F(string s) => s;
                                    void N(int y)
                                    {
                                        Q.M(
                                  $$"""
                                    a{{F($"x{
                                  y}z")}}b
                                    """,
                                  2);
                                    }
                                }

                                static class Q
                                {
                                    public static void M(string s, int i)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     static string F(string s) => s;
                                     void N(int y)
                                     {
                                         Q.M($$"""
                                               a{{F($"x{
                                             y}z")}}b
                                               """,
                                             2);
                                     }
                                 }

                                 static class Q
                                 {
                                     public static void M(string s, int i)
                                     {
                                     }
                                 }
                                 """";

        var source = ConvertEndOfLine(testData, endOfLine);
        var expected = ConvertEndOfLine(fixedData, endOfLine);

        // "$$" is the caret marker of the test markup, so the source carries no markup and the location is given as a span
        await Verify(source,
                     expected,
                     static test =>
                            {
                                test.TestState.MarkupHandling = MarkupMode.None;
                                test.FixedState.MarkupHandling = MarkupMode.None;
                            },
                     Diagnostic(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId).WithSpan(7, 3, 10, 8).WithMessage(MessageFormat));

        Assert.AreEqual(expected, await ApplyCodeFixAsync(source));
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
                              class C { static string F(string a, int b) => a;
                              string _x = F(
                                                  {|RH5101:"""
                              →→a
                              →→  b
                              →→"""|}, 1); }
                              """";
        const string fixedSource = """"
                                   class C { static string F(string a, int b) => a;
                                   string _x = F("""
                                                 a
                                                   b
                                                 """,
                                                 1); }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5101-004: a <c>/** */</c> comment in front of the opening parenthesis withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /** note */ (
                                            {|RH5101:1|},
                                            2);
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
    [Requirement("RH5101-004")]
    public async Task SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /// note
                                            (
                                            {|RH5101:1|},
                                            2);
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
    [Requirement("RH5101-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /** note */ (
                                            {|RH5101:1|},
                                            2);
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH5101-004: inside an interpolated string that spans lines, where RH5104 does not report the comment, a
    /// <c>/** */</c> comment in front of the opening parenthesis withholds the fix where documentation comments are parsed, and keeps it where they are
    /// not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task SpecExampleDocumentationCommentInFrontOfTheOpeningParenthesisInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testCode = """"
                                class C
                                {
                                    static int M(params int[] values) => 0;

                                    string N() => $"""
                                        {M /** note */ (
                                            {|RH5101:1|},
                                            2)}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     static int M(params int[] values) => 0;

                                     string N() => $"""
                                         {M /** note */ (1,
                                                         2)}
                                         """;
                                 }
                                 """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix lays the list out where documentation comments are not parsed: a <c>///</c> comment on the line in front of the opening
    /// parenthesis belongs to the token in front of it there, as a <c>//</c> comment does, and the fix does not change its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisKeepsTheFixWithoutDocumentationParsing()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M /// note
                                            (
                                            {|RH5101:1|},
                                            2);
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void N()
                                     {
                                         _ = M /// note
                                             (1,
                                              2);
                                     }

                                     int M(params int[] values) => 0;
                                 }
                                 """;

        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment inside the list, and one on a line of its own in front of the opening parenthesis, withholds the fix in
    /// every documentation mode, as a <c>/* */</c> comment does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task DocumentationCommentInTheListOrOnItsOwnLineWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                        _ = M(
                                            {|RH5101:1|}, /** note */
                                            2);
                                        _ = M
                                            /** note */
                                            (
                                            {|RH5101:1|},
                                            2);
                                    }

                                    int M(params int[] values) => 0;
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that the fix writes no line break between the clauses of a query in a part it keeps, while the
    /// <c>into</c> of a query continuation joins the clause in front of it there as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-105")]
    public async Task VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument(string endOfLine)
    {
        const string source = """
                              using System.Linq;

                              class C
                              {
                                  void M(int[] xs, bool b)
                                  {
                                      N(
                                          {|RH5101:from x in xs
                                          group x by x % 2
                                          into y select y|}, 1);
                                      N(
                                          {|RH5101:from x in xs where x > 0 select x|}, 1);
                                  }

                                  void N(object o, int i)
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
                                           N(from x in xs
                                             group x by x % 2 into y select y,
                                             1);
                                           N(from x in xs where x > 0 select x, 1);
                                       }

                                       void N(object o, int i)
                                       {
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    private static string Outer(string a, string b) => a + b;

                                    private static string Inner(string a, string b) => a + b;

                                    private static string Use()
                                    {
                                        return Outer(
                                            {|#0:Inner(
                                                {|#1:"a"|},
                                                "b")|},
                                            "c");
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     private static string Outer(string a, string b) => a + b;

                                     private static string Inner(string a, string b) => a + b;

                                     private static string Use()
                                     {
                                         return Outer(Inner("a",
                                                            "b"),
                                                      "c");
                                     }
                                 }
                                 """;

        // The inner argument list stands inside the first argument of the outer list, so the two fixes change
        // overlapping code; one Fix All application still has to correct both diagnostics, as applying the fixes one
        // after the other does
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}