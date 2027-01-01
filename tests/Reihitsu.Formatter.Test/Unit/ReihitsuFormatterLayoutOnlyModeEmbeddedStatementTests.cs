using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests the layout-only mode of the node-level entry point for a loop, <c>using</c>, <c>lock</c>, or <c>fixed</c>
/// statement whose embedded statement the caller passes as a part, which adds no braces
/// </summary>
[TestClass]
public class ReihitsuFormatterLayoutOnlyModeEmbeddedStatementTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that the body of a <c>while</c> that is a part and cannot keep its lines is laid out on its own line without
    /// braces, while the header keeps its code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("FMT-BREAK-073")]
    public async Task BodyThatIsAPartGetsNoBracesWhenItIsLaidOut()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, int c)
                                 {
                                     while ( a ) N(c,
                                         c+1);
                                 }

                                 void N(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        while ( a )
                                            N(c,
                                              c + 1);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;

        await AssertFormats<WhileStatementSyntax>(input, expected, true);
    }

    /// <summary>
    /// Verifies that neither a switch section nor the body of an <c>if</c> inside a laid-out body gets braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("FMT-SWITCH-001")]
    [Requirement("FMT-STRUCT-001")]
    public async Task SectionAndBodyInsideABodyThatIsAPartGetNoBraces()
    {
        const string input = """
                             class C
                             {
                                 void M(int c, int[] xs)
                                 {
                                     foreach (var x in xs) switch (x)
                                     {
                                         case 1:
                                             if (c > 0)
                                                 c--;
                                             c++;
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int c, int[] xs)
                                    {
                                        foreach (var x in xs)
                                            switch (x)
                                            {
                                                case 1:
                                                    if (c > 0)
                                                        c--;
                                                    c++;
                                                    break;
                                            }
                                    }
                                }
                                """;

        await AssertFormats<ForEachStatementSyntax>(input, expected, true);
    }

    /// <summary>
    /// Verifies that the body of a <c>do</c> that keeps its code starts its own line without braces, as does the <c>while</c>
    /// behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public async Task BodyThatIsAPartAndKeepsItsCodeGetsNoBraces()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int c, int[] xs)
                                 {
                                     do N(c,c+1); while ( a );
                                 }

                                 void N(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        do
                                            N(c,c+1);
                                        while ( a );
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;

        await AssertFormats<DoStatementSyntax>(input, expected, true);
    }

    /// <summary>
    /// Verifies that the body of a <c>do</c> that is a part and has a later line one level right of the <c>do</c> is laid out
    /// without braces, although the line would not land left of the <c>do</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("RH5120-009")]
    public async Task BodyThatIsAPartWithALineWrittenFromTheDoIsLaidOut()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int c)
                                 {
                                     do N(c,
                                         c+1); while ( a );
                                 }

                                 void N(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do
                                            N(c,
                                              c + 1);
                                        while ( a );
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;

        await AssertFormats<DoStatementSyntax>(input, expected, true);
    }

    /// <summary>
    /// Verifies the other side: a later line of the body in the column of its first argument moves with the body, which keeps
    /// its code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("RH5120-009")]
    public async Task BodyThatIsAPartWithALineWrittenFromItselfKeepsItsCode()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int c)
                                 {
                                     do N(c,
                                          c+1); while ( a );
                                 }

                                 void N(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do
                                            N(c,
                                              c+1);
                                        while ( a );
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;

        await AssertFormats<DoStatementSyntax>(input, expected, true);
    }

    /// <summary>
    /// Verifies that no part of a <c>do</c> gets braces, also in a condition that cannot keep its lines: the unbraced <c>if</c>
    /// and the expression-bodied local function in it stay as they are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("FMT-STRUCT-004")]
    public async Task LocalFunctionInTheConditionOfADoKeepsItsExpressionBody()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(bool a, bool b, int c, int[] xs)
                                 {
                                     do c--; while (c > F(() =>
                                     {
                                         int G() => 1;
                                         if (a) return 1;
                                         return G();
                                     }));
                                 }

                                 static int F(Func<int> f) => f();
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        do
                                            c--;
                                        while (c > F(() =>
                                                     {
                                                         int G() => 1;

                                                         if (a) return 1;

                                                         return G();
                                                     }));
                                    }

                                    static int F(Func<int> f) => f();
                                }
                                """;

        await AssertFormats<DoStatementSyntax>(input, expected, true);
    }

    /// <summary>
    /// Verifies the other side of the condition: when only the header is a part, the body gets its braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-045")]
    [Requirement("FMT-STRUCT-001")]
    public async Task BodyThatIsNoPartGetsBraces()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int c, int[] xs)
                                 {
                                     while ( a ) N(c,
                                         c+1);
                                 }

                                 void N(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while ( a )
                                        {
                                            N(c,
                                              c + 1);
                                        }
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;

        await AssertFormats<WhileStatementSyntax>(input, expected, false);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Formats the only statement of the given type in the layout-only mode, with its header and, for a <c>do</c>, the code
    /// from its <c>while</c> on as parts, under LF and CRLF, and asserts the document's text after one pass, and that a second
    /// pass leaves it unchanged
    /// </summary>
    /// <typeparam name="TOwner">Type of the target</typeparam>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="passesBody">Whether the embedded statement of the target is a part as well</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormats<TOwner>(string inputWithLf, string expectedWithLf, bool passesBody)
        where TOwner : StatementSyntax
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var firstPass = await Format<TOwner>(NormalizeLineEndings(inputWithLf, endOfLine), passesBody);

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass under {DescribeLineEnding(endOfLine)} line endings.");

            var secondPass = await Format<TOwner>(firstPass, passesBody);

            Assert.AreEqual(expected, secondPass, $"The second pass must not change the output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the only statement of the given type in the given text in the layout-only mode
    /// </summary>
    /// <typeparam name="TOwner">Type of the target</typeparam>
    /// <param name="text">Document text</param>
    /// <param name="passesBody">Whether the embedded statement of the target is a part as well</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> Format<TOwner>(string text, bool passesBody)
        where TOwner : StatementSyntax
    {
        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(text));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            if (root == null)
            {
                Assert.Fail("Expected a syntax root.");
            }

            var target = root.DescendantNodes()
                             .OfType<TOwner>()
                             .Single();
            var body = target.ChildNodes()
                             .OfType<StatementSyntax>()
                             .Single();
            var parts = new List<TextSpan>
                        {
                            TextSpan.FromBounds(target.SpanStart, body.GetFirstToken().GetPreviousToken().Span.End)
                        };

            if (passesBody)
            {
                parts.Add(body.Span);
            }

            if (target is DoStatementSyntax doStatement)
            {
                parts.Add(TextSpan.FromBounds(doStatement.WhileKeyword.SpanStart, doStatement.Span.End));
            }

            var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, parts, cancellationToken: TestContext.CancellationToken);

            return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Methods
}