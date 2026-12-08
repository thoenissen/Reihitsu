using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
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

        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(resultData), Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat));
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
    /// Verifying that a comment on the line of the token in front of the opening parenthesis does not withhold the
    /// code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5101-004")]
    public async Task VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private static int Add(int x, int y) => x + y;

                                    private static int Use()
                                    {
                                        return Add /* note */ (
                                            {|#0:1|},
                                            2);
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

        Assert.IsNotEmpty(actions);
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
    /// Verifies that the fix, which formats the argument list, aligns the block of the anonymous method it joins onto the opening parenthesis under <c>delegate</c>, in the column of the argument behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-INDENT-031")]
    public async Task VerifyFixAlignsTheBlockOfAnAnonymousMethodArgumentUnderDelegate(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    object M(System.Func<int> f, int y = 0)
                                    {
                                        return M(
                                            {|RH5101:delegate { return 1; }|}, 2);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     object M(System.Func<int> f, int y = 0)
                                     {
                                         return M(delegate
                                                  {
                                                      return 1;
                                                  },
                                                  2);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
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
    /// Verifies the change document's example: the fix, which formats the argument list, leaves it on one line when the first
    /// argument is a lambda whose only line break stood behind a parameter's attribute list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-062")]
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

        // The outer diagnostic's fix reformats the whole outer argument list, whose span fully contains the inner
        // argument list rewritten by the inner diagnostic's fix, so the batch fixer discards the overlapping inner
        // change while the outer rewrite already carries the correctly formatted nested call
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5101FirstArgumentShouldBeOnSameLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}