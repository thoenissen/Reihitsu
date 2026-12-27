using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for the ends of the lines of comments and of disabled text in the code a node-level entry point formats, compared with
/// whole-document formatting. In every fixture, <c>·</c> marks a space, so the whitespace at the end of a line is visible in the test
/// source
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeCommentLineEndTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The target class, with whitespace at the end of the lines of its comments and of its disabled text
    /// </summary>
    private const string TargetInput = """
                                       class C
                                       {
                                           // one···
                                           int _a; // two···

                                           /* three···
                                              four··· */
                                           int _b;
                                       #if NEVER
                                           int _c;···
                                       #endif

                                           /// <summary>
                                           /// Five···
                                           ///···
                                           /// Six
                                           /// </summary>
                                           int _d;
                                       }
                                       """;

    /// <summary>
    /// The target class as the node-level entry points write it: the comments are cleaned and the disabled text is kept
    /// </summary>
    private const string TargetExpected = """
                                          class C
                                          {
                                              // one
                                              int _a; // two

                                              /* three
                                                 four··· */
                                              int _b;
                                          #if NEVER
                                              int _c;···
                                          #endif

                                              /// <summary>
                                              /// Five
                                              ///
                                              /// Six
                                              /// </summary>
                                              int _d;
                                          }
                                          """;

    /// <summary>
    /// The lines in front of the target class, whose comments are above the target
    /// </summary>
    private const string LinesAboveTarget = "class A\n{\n    // above···\n    int _a;\n}\n\n// zero···\n#if NEVER\nint _z;···\n#endif\n\n";

    /// <summary>
    /// The lines behind the target class
    /// </summary>
    private const string LinesBelowTarget = "\n\n// below···\nclass Z\n{\n    int _z; // z···\n}";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that formatting a class in its document cleans the comments inside the class, keeps its disabled text, and keeps the
    /// comments and the disabled text above and below the class as they stand
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-043")]
    public async Task FormatNodeInDocumentAsyncCleansTheCommentsInsideTheTargetOnly()
    {
        await AssertDocument(LinesAboveTarget + TargetInput + LinesBelowTarget,
                             LinesAboveTarget + TargetExpected + LinesBelowTarget,
                             async document =>
                             {
                                 var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                                 return await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                          FindTarget(root),
                                                                                          cancellationToken: TestContext.CancellationToken);
                             });
    }

    /// <summary>
    /// Verifies the same boundary for a class formatted in its document with the compilation unit as its context
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-043")]
    public async Task FormatNodeInDocumentWithContextAsyncCleansTheCommentsInsideTheTargetOnly()
    {
        await AssertDocument(LinesAboveTarget + TargetInput + LinesBelowTarget,
                             LinesAboveTarget + TargetExpected + LinesBelowTarget,
                             async document =>
                             {
                                 var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                                 return await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                     FindTarget(root),
                                                                                                     root,
                                                                                                     cancellationToken: TestContext.CancellationToken);
                             });
    }

    /// <summary>
    /// Verifies that whole-document formatting cleans the comments above, inside, and below the class and the disabled text of the
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-CLEAN-013")]
    public async Task FormatDocumentAsyncCleansEveryCommentAndTheDisabledText()
    {
        await AssertDocument(LinesAboveTarget + TargetInput + LinesBelowTarget,
                             (LinesAboveTarget + TargetExpected + LinesBelowTarget).Replace("···\n", "\n", StringComparison.Ordinal),
                             document => ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken));
    }

    /// <summary>
    /// Verifies that formatting a detached class cleans the comments inside it and keeps its disabled text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-043")]
    public void FormatNodeCleansTheCommentsInsideTheTarget()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(ShowWhitespace(TargetExpected), endOfLine);
            var firstPass = FormatDetached(NormalizeLineEndings(ShowWhitespace(TargetInput), endOfLine));

            Assert.AreEqual(expected, firstPass, $"First pass mismatch under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.AreEqual(expected, FormatDetached(firstPass), $"Second pass mismatch under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that a line break inside a block comment of the target is written in the line ending of the document, while one inside its
    /// disabled text and one inside a comment outside the target stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-PIPE-043")]
    public async Task LineBreaksInsideACommentOfTheTargetAreWrittenInTheDetectedLineEnding()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var otherEndOfLine = endOfLine == "\n" ? "\r\n" : "\n";
            const string input = "/* a¤   b */\nclass A;\n\nclass C { int _a;\n\n    /* c¤       d */\n    int _b;\n#if NEVER\n    int _d;¤#endif\n}\n";
            const string expected = "/* a¤   b */\nclass A;\n\nclass C\n{\n    int _a;\n\n    /* c\n       d */\n    int _b;\n#if NEVER\n    int _d;¤#endif\n}\n";

            await AssertExactDocument(NormalizeLineEndings(input, endOfLine).Replace("¤", otherEndOfLine, StringComparison.Ordinal),
                                      NormalizeLineEndings(expected, endOfLine).Replace("¤", otherEndOfLine, StringComparison.Ordinal),
                                      FormatTarget);
        }
    }

    /// <summary>
    /// Verifies that the line breaks inside disabled text decide the line ending that a node-level entry point writes, although the entry
    /// point keeps that text as written, and that they do not where the text holds a verbatim string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    [Requirement("FMT-PIPE-043")]
    public async Task LineBreaksInsideDisabledTextOutsideTheTargetDecideTheLineEndingOfTheTarget()
    {
        const string template = "class C { int _a; }\n#if NEVER\nint a;\r\nint b;\r\nint c;\r\nLAST\r\n#endif\n";
        const string expected = "class C¶{¶    int _a;¶}¶#if NEVER\nint a;\r\nint b;\r\nint c;\r\nLAST\r\n#endif\n";

        await AssertExactDocument(template.Replace("LAST", "int d;", StringComparison.Ordinal),
                                  expected.Replace("¶", "\r\n", StringComparison.Ordinal).Replace("LAST", "int d;", StringComparison.Ordinal),
                                  FormatTarget);
        await AssertExactDocument(template.Replace("LAST", "string d = @\"\";", StringComparison.Ordinal),
                                  expected.Replace("¶", "\n", StringComparison.Ordinal)
                                          .Replace("LAST", "string d = @\"\";", StringComparison.Ordinal),
                                  FormatTarget);
    }

    /// <summary>
    /// Writes every <c>·</c> of the text as a space and every <c>→</c> as a tab
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with whitespace</returns>
    private static string ShowWhitespace(string text)
    {
        return text.Replace('·', ' ')
                   .Replace('→', '\t');
    }

    /// <summary>
    /// Finds the target class <c>C</c>
    /// </summary>
    /// <param name="root">The syntax root</param>
    /// <returns>The class</returns>
    private static ClassDeclarationSyntax FindTarget(SyntaxNode root)
    {
        return root.DescendantNodesAndSelf().OfType<ClassDeclarationSyntax>().Single(type => type.Identifier.ValueText == "C");
    }

    /// <summary>
    /// Makes line breaks visible, so an assertion message shows which one differs
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with its line breaks escaped</returns>
    private static string Escape(string text)
    {
        return text.Replace("\r", "\\r").Replace("\n", "\\n");
    }

    /// <summary>
    /// Formats the target class in its document
    /// </summary>
    /// <param name="document">The document</param>
    /// <returns>The result</returns>
    private async Task<FormattingResult<Document>> FormatTarget(Document document)
    {
        var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

        return await ReihitsuFormatter.FormatNodeInDocumentAsync(document, FindTarget(root), cancellationToken: TestContext.CancellationToken);
    }

    /// <summary>
    /// Formats the target class detached from its document
    /// </summary>
    /// <param name="text">The text of the class</param>
    /// <returns>The formatted text</returns>
    private string FormatDetached(string text)
    {
        var tree = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken);
        var result = ReihitsuFormatter.FormatNode(FindTarget(tree.GetRoot(TestContext.CancellationToken)),
                                                  cancellationToken: TestContext.CancellationToken);

        Assert.IsNull(result.Unsupported, "The formatter must not refuse the target.");

        return result.Output.ToFullString();
    }

    /// <summary>
    /// Formats a document twice under every line ending and verifies its text after each pass
    /// </summary>
    /// <param name="input">The document source with LF line endings and whitespace markers</param>
    /// <param name="expected">The expected text with LF line endings and whitespace markers</param>
    /// <param name="format">Formats the document through the entry point under test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertDocument(string input, string expected, Func<Document, Task<FormattingResult<Document>>> format)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await AssertExactDocument(NormalizeLineEndings(ShowWhitespace(input), endOfLine),
                                      NormalizeLineEndings(ShowWhitespace(expected), endOfLine),
                                      format);
        }
    }

    /// <summary>
    /// Formats a document twice and verifies its exact text, line endings included, after each pass
    /// </summary>
    /// <param name="input">The document text</param>
    /// <param name="expected">The expected text</param>
    /// <param name="format">Formats the document through the entry point under test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertExactDocument(string input, string expected, Func<Document, Task<FormattingResult<Document>>> format)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));

            for (var pass = 1; pass <= 2; pass++)
            {
                var result = await format(document);

                Assert.IsNull(result.Unsupported, "The formatter must not refuse the input.");

                document = result.Output;

                var actual = (await document.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(Escape(expected), Escape(actual), $"Mismatch in pass {pass}.");
            }
        }
    }

    #endregion // Methods
}