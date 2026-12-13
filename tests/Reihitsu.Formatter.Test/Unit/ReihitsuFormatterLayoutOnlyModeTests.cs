using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests the layout-only mode of the node-level entry point, in which the target's parts keep their own code and the target's
/// own tokens are laid out around the parts as they are kept
/// </summary>
[TestClass]
public class ReihitsuFormatterLayoutOnlyModeTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the FMT-PIPE-035 example of a lambda written under a joined token: the first argument moves nine columns to the
    /// right, the join puts <c>"a"</c> eleven columns to the right, and the lambda written under <c>"a"</c> moves eleven columns
    /// with it, its block and the line inside the block included, while <c>return  1;</c> keeps its spacing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    public async Task LambdaWrittenUnderAJoinedTokenMovesWithThatTokenTogetherWithItsBlock()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 static string Outer(string a, Func<int> b) => a;

                                 static string Inner(string a, Func<int> b) => a;

                                 static string Use()
                                 {
                                     return Outer(
                                         Inner(
                                             "a",
                                             () =>
                                             {
                                                 return  1;
                                             }),
                                         () => 2);
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    static string Outer(string a, Func<int> b) => a;

                                    static string Inner(string a, Func<int> b) => a;

                                    static string Use()
                                    {
                                        return Outer(Inner("a",
                                                           () =>
                                                           {
                                                               return  1;
                                                           }),
                                                     () => 2);
                                    }
                                }
                                """;

        await AssertFormatsArgumentListOfOuterAroundItsArguments(input, expected);
    }

    /// <summary>
    /// Verifies that a later line written one column left of the joined token it hangs from keeps that offset: the join puts
    /// <c>"a"</c> eleven columns to the right, into column 27, and <c>"b"</c>, written one column left of <c>"a"</c>, moves
    /// eleven columns with it into column 26, not nine columns with the argument into column 24
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    public async Task LineWrittenOneColumnLeftOfAJoinedTokenKeepsItsOffsetToThatToken()
    {
        const string input = """
                             class C
                             {
                                 static string Outer(string a, string b) => a + b;

                                 static string Inner(string a, string b) => a + b;

                                 static string Use()
                                 {
                                     return Outer(
                                         Inner(
                                             "a",
                                            "b"),
                                         "c");
                                 }
                             }
                             """;
        const string expected = """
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

        await AssertFormatsArgumentListOfOuterAroundItsArguments(input, expected);
    }

    /// <summary>
    /// Verifies the shape bullet of FMT-PIPE-035 for a parameter list as target and its parameters as parts, when the list is
    /// wrapped only inside a parameter: the join inside the parameter is made, the parameter no longer spans lines, and the
    /// list goes onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    public async Task ParameterListWrappedOnlyInsideAParameterGoesOntoOneLine()
    {
        const string input = """
                             class K
                             {
                                 public const int V = 1;
                             }

                             class C
                             {
                                 void M(int a = K
                                     .V, int b = 0, int c = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    void M(int a = K.V, int b = 0, int c = 0)
                                    {
                                    }
                                }
                                """;

        await AssertFormatsParameterListOfMAroundItsParameters(input, expected);
    }

    /// <summary>
    /// Verifies the shape bullet of FMT-PIPE-035 for a parameter list as target and its parameters as parts, when a parameter
    /// still spans lines once its joins are made: every parameter goes onto its own line, <c>1+2</c> keeps its spacing, the
    /// line break behind <c>+</c> stays, and the line of <c>3</c> moves seven columns to the left with <c>int b</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    public async Task ParameterListWithAParameterThatStillSpansLinesGetsOneParameterPerLine()
    {
        const string input = """
                             class C
                             {
                                 void M(int a, int b = 1+2 +
                                                       3, int c = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a,
                                           int b = 1+2 +
                                                   3,
                                           int c = 0)
                                    {
                                    }
                                }
                                """;

        await AssertFormatsParameterListOfMAroundItsParameters(input, expected);
    }

    /// <summary>
    /// Formats the argument list of the invocation of <c>Outer</c> in the layout-only mode, with its arguments as parts, under
    /// LF and CRLF, and asserts the document's text after one pass, and that a second pass leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsArgumentListOfOuterAroundItsArguments(string inputWithLf, string expectedWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var firstPass = await FormatArgumentListOfOuter(NormalizeLineEndings(inputWithLf, endOfLine));

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass under {DescribeLineEnding(endOfLine)} line endings.");

            var secondPass = await FormatArgumentListOfOuter(firstPass);

            Assert.AreEqual(expected, secondPass, $"The second pass must not change the output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the argument list of the invocation of <c>Outer</c> in the given text in the layout-only mode, with its arguments
    /// as parts
    /// </summary>
    /// <param name="text">Document text</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatArgumentListOfOuter(string text)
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
                             .OfType<InvocationExpressionSyntax>()
                             .Single(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "Outer" })
                             .ArgumentList;
            var parts = target.Arguments.Select(argument => argument.Span).ToList();
            var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, parts, TestContext.CancellationToken);

            return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    /// <summary>
    /// Formats the parameter list of the method <c>M</c> in the layout-only mode, with its parameters as parts, under LF and
    /// CRLF, and asserts the document's text after one pass, and that a second pass leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsParameterListOfMAroundItsParameters(string inputWithLf, string expectedWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var firstPass = await FormatParameterListOfM(NormalizeLineEndings(inputWithLf, endOfLine));

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass under {DescribeLineEnding(endOfLine)} line endings.");

            var secondPass = await FormatParameterListOfM(firstPass);

            Assert.AreEqual(expected, secondPass, $"The second pass must not change the output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the parameter list of the method <c>M</c> in the given text in the layout-only mode, with its parameters as
    /// parts
    /// </summary>
    /// <param name="text">Document text</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatParameterListOfM(string text)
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
                             .OfType<MethodDeclarationSyntax>()
                             .Single(method => method.Identifier.ValueText == "M")
                             .ParameterList;
            var parts = target.Parameters.Select(parameter => parameter.Span).ToList();
            var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, parts, TestContext.CancellationToken);

            return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Methods
}