using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that every entry point of <see cref="ReihitsuFormatter"/> removes the whitespace at the end of the directive lines in the
/// code it writes back, and that the node-level entry points leave the directive lines around their target and the whitespace at the
/// end of region lines. In every fixture, <c>·</c> marks a space and <c>→</c> a tab
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeDirectiveLineEndTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The target class, with whitespace behind every directive in it
    /// </summary>
    private const string TargetInput = """
                                       class C
                                       {
                                           #region Fields···

                                           int _a;
                                       #if NEVER···
                                       #error no→
                                           int _n;···
                                       #endif // NEVER···
                                       #pragma warning disable CS0169→
                                           int _b;
                                       #warning a  b···

                                           #endregion // Fields···
                                       }
                                       """;

    /// <summary>
    /// The target class as the node-level entry points write it: the region lines and the disabled text keep their whitespace
    /// </summary>
    private const string TargetExpected = """
                                          class C
                                          {
                                              #region Fields···

                                              int _a;
                                          #if NEVER
                                          #error no
                                              int _n;···
                                          #endif // NEVER
                                          #pragma warning disable CS0169
                                              int _b;
                                          #warning a  b

                                              #endregion // Fields···
                                          }
                                          """;

    /// <summary>
    /// The lines in front of the target class
    /// </summary>
    private const string LinesAboveTarget = "class A\n{\n}\n\n#pragma warning disable CS0169···\n#warning above···\n";

    /// <summary>
    /// The lines behind the target class
    /// </summary>
    private const string LinesBelowTarget = "\n\n#pragma warning restore CS0169···\n#nullable enable // below···\nclass Z\n{\n}";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that formatting a class in its document removes the whitespace behind the directives inside the class, and keeps it
    /// behind the directives above and below the class and at the end of region lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncCleansTheDirectiveLinesInsideTheTargetOnly()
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
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentWithContextAsyncCleansTheDirectiveLinesInsideTheTargetOnly()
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
    /// Verifies that whole-document formatting, the path of the command-line tool, removes the whitespace behind every directive of
    /// the document, the region directives and an <c>#error</c> in a branch the build does not compile included, and the whitespace at
    /// the end of a line of disabled text, which the node-level entry points keep
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-013")]
    public async Task FormatDocumentAsyncCleansEveryDirectiveLine()
    {
        await AssertDocument(TargetInput + "\n\n#pragma warning restore CS0169···\n#nullable enable // below···",
                             TargetExpected.Replace("···", string.Empty, StringComparison.Ordinal)
                             + "\n\n#pragma warning restore CS0169\n#nullable enable // below",
                             document => ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken));
    }

    /// <summary>
    /// Verifies that formatting a detached class removes the whitespace behind the directives inside it and keeps it at the end of
    /// region lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-028")]
    public void FormatNodeCleansTheDirectiveLinesInsideTheTarget()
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
    /// Finds the target class
    /// </summary>
    /// <param name="root">The root</param>
    /// <returns>The class <c>C</c></returns>
    private static ClassDeclarationSyntax FindTarget(SyntaxNode root)
    {
        return root.DescendantNodes()
                   .OfType<ClassDeclarationSyntax>()
                   .Single(type => type.Identifier.Text == "C");
    }

    /// <summary>
    /// Formats the target class of the text as a detached node
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text of the formatted class</returns>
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
            using (var workspace = new AdhocWorkspace())
            {
                var expectedText = NormalizeLineEndings(ShowWhitespace(expected), endOfLine);
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                        .AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(ShowWhitespace(input), endOfLine)));

                for (var pass = 1; pass <= 2; pass++)
                {
                    var result = await format(document);

                    Assert.IsNull(result.Unsupported, "The formatter must not refuse the input.");

                    document = result.Output;

                    var actual = (await document.GetTextAsync(TestContext.CancellationToken)).ToString();

                    Assert.AreEqual(expectedText, actual, $"Mismatch in pass {pass} under {DescribeLineEnding(endOfLine)} line endings.");
                }
            }
        }
    }

    #endregion // Methods
}