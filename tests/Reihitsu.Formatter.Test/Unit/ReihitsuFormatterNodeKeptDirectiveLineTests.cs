using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that the node-level entry points of <see cref="ReihitsuFormatter"/> keep the lines of inactive directives in their target
/// where the disabled text holds the opening of a string that can span lines. In every fixture, <c>·</c> marks a space and <c>→</c>
/// a tab
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeKeptDirectiveLineTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The target class; the whitespace behind the <c>#endif</c> goes for every opening
    /// </summary>
    private const string Target = """
                                  class C
                                  {
                                      int _a;
                                  #if NEVER
                                      ⟨inside⟩
                                  →#pragma→warning disable X···
                                      #region→A···
                                      #endregion···
                                  #endif···
                                  }
                                  """;

    /// <summary>
    /// The formatted target class where its inactive directive lines stay as written
    /// </summary>
    private const string KeptTarget = """
                                      class C
                                      {
                                          int _a;
                                      #if NEVER
                                          ⟨inside⟩
                                      →#pragma→warning disable X···
                                          #region→A···
                                          #endregion···
                                      #endif
                                      }
                                      """;

    /// <summary>
    /// The formatted target class where its inactive directive lines are formatted; no node-level entry point changes the text of a region
    /// </summary>
    private const string FormattedTarget = """
                                           class C
                                           {
                                               int _a;
                                           #if NEVER
                                               ⟨inside⟩
                                               #pragma    warning disable X
                                               #region    A···
                                               #endregion···
                                           #endif
                                           }
                                           """;

    /// <summary>
    /// The class in front of the target or behind it
    /// </summary>
    private const string OtherClass = "class D\n{\n#if OTHER\n    ⟨outside⟩\n#endif\n}";

    /// <summary>
    /// A field with the opening of a string that can span lines
    /// </summary>
    private const string Opening = "string _s = @\"C:\\temp\";";

    /// <summary>
    /// A field without such an opening
    /// </summary>
    private const string RegularString = "string _s = \"C\";";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that formatting a class in its document, also with the compilation unit as its context, keeps the lines of the
    /// inactive directives in the class wherever in the document the opening of a string stands: in front of the class, inside it,
    /// or behind it
    /// </summary>
    /// <param name="inFront">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    /// <param name="behind">The disabled text behind the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(Opening, RegularString, RegularString)]
    [DataRow(RegularString, Opening, RegularString)]
    [DataRow(RegularString, RegularString, Opening)]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-PIPE-044")]
    public async Task OpeningAnywhereInTheDocumentKeepsTheDirectiveLinesOfTheTarget(string inFront, string inside, string behind)
    {
        await AssertDocument(inFront,
                             inside,
                             behind,
                             KeptTarget,
                             (document, _, target) => ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                  target,
                                                                                                  cancellationToken: TestContext.CancellationToken));
        await AssertDocument(inFront,
                             inside,
                             behind,
                             KeptTarget,
                             (document, root, target) => ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                                target,
                                                                                                                root,
                                                                                                                cancellationToken: TestContext.CancellationToken));
    }

    /// <summary>
    /// Verifies the other side: without an opening in the document, the tabs and the whitespace at the end of the inactive
    /// directive lines are handled as those of an active directive, and the whitespace at the end of a region line stays
    /// </summary>
    /// <param name="inFront">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    /// <param name="behind">The disabled text behind the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(RegularString, RegularString, RegularString)]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-PIPE-044")]
    public async Task DirectiveLinesOfTheTargetAreFormattedWithoutAnOpeningInTheDocument(string inFront, string inside, string behind)
    {
        await AssertDocument(inFront,
                             inside,
                             behind,
                             FormattedTarget,
                             (document, _, target) => ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                  target,
                                                                                                  cancellationToken: TestContext.CancellationToken));
        await AssertDocument(inFront,
                             inside,
                             behind,
                             FormattedTarget,
                             (document, root, target) => ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                                target,
                                                                                                                root,
                                                                                                                cancellationToken: TestContext.CancellationToken));
    }

    /// <summary>
    /// Verifies that formatting a detached class looks for the opening in that class: an opening in it keeps its inactive directive
    /// lines
    /// </summary>
    /// <param name="outside">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    [TestMethod]
    [DataRow(RegularString, Opening)]
    [Requirement("FMT-PIPE-044")]
    public void OpeningInADetachedTargetKeepsItsDirectiveLines(string outside, string inside)
    {
        AssertDetached(outside, inside, KeptTarget);
    }

    /// <summary>
    /// Verifies the other side: an opening in the code around a detached class, which <c>FormatNode</c> does not read, keeps no
    /// directive line of the class
    /// </summary>
    /// <param name="outside">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    [TestMethod]
    [DataRow(Opening, RegularString)]
    [Requirement("FMT-PIPE-012")]
    [Requirement("FMT-PIPE-044")]
    public void OpeningOutsideADetachedTargetKeepsNoDirectiveLine(string outside, string inside)
    {
        AssertDetached(outside, inside, FormattedTarget);
    }

    /// <summary>
    /// Verifies that the line break of an inactive directive line in the class stays where the opening stands in front of the
    /// class, and that the line break of the active directive in the class is rewritten
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-EOL-002")]
    [Requirement("FMT-PIPE-044")]
    public async Task LineBreakOfADirectiveLineOfTheTargetStaysWithAnOpeningInFrontOfTheTarget()
    {
        const string front = "class D\n{\n#if OTHER\n    string _s = @\"a\";\n#endif\n}\n\nclass C\n{\n    int _a;\n#if NEVER";
        const string behind = "#pragma warning disable X\r\n    int _b;\n#endif\n}";

        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                    .AddDocument("Test.cs", SourceText.From($"{front}\r\n{behind}"));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                           FindTarget(root),
                                                                           cancellationToken: TestContext.CancellationToken);
            var actual = await result.Output.GetTextAsync(TestContext.CancellationToken);

            Assert.AreEqual($"{front}\n{behind}".Replace("\r", "\\r", StringComparison.Ordinal),
                            actual.ToString().Replace("\r", "\\r", StringComparison.Ordinal));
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
    /// Builds the source of a document with a class in front of the target and one behind it
    /// </summary>
    /// <param name="target">The target class</param>
    /// <param name="inFront">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    /// <param name="behind">The disabled text behind the target</param>
    /// <param name="endOfLine">The line ending</param>
    /// <returns>The source</returns>
    private static string CreateSource(string target, string inFront, string inside, string behind, string endOfLine)
    {
        var source = string.Join("\n\n",
                                 OtherClass.Replace("⟨outside⟩", inFront, StringComparison.Ordinal),
                                 target.Replace("⟨inside⟩", inside, StringComparison.Ordinal),
                                 OtherClass.Replace("class D", "class E", StringComparison.Ordinal)
                                           .Replace("⟨outside⟩", behind, StringComparison.Ordinal));

        return NormalizeLineEndings(ShowWhitespace(source), endOfLine);
    }

    /// <summary>
    /// Formats the target class in its document twice under every line ending and verifies the text after each pass
    /// </summary>
    /// <param name="inFront">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    /// <param name="behind">The disabled text behind the target</param>
    /// <param name="expectedTarget">The expected target class</param>
    /// <param name="format">Formats the target of the document through the entry point under test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertDocument(string inFront,
                                      string inside,
                                      string behind,
                                      string expectedTarget,
                                      Func<Document, SyntaxNode, SyntaxNode, Task<FormattingResult<Document>>> format)
    {
        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var expected = CreateSource(expectedTarget, inFront, inside, behind, endOfLine);
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                        .AddDocument("Test.cs", SourceText.From(CreateSource(Target, inFront, inside, behind, endOfLine)));

                for (var pass = 1; pass <= 2; pass++)
                {
                    var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                    var result = await format(document, root, FindTarget(root));

                    Assert.IsNull(result.Unsupported, "The formatter must not refuse the target.");

                    document = result.Output;

                    var actual = (await document.GetTextAsync(TestContext.CancellationToken)).ToString();

                    Assert.AreEqual(expected, actual, $"Mismatch in pass {pass} under {DescribeLineEnding(endOfLine)} line endings.");
                }
            }
        }
    }

    /// <summary>
    /// Formats the target class as a detached node under every line ending and verifies its text
    /// </summary>
    /// <param name="outside">The disabled text in front of the target</param>
    /// <param name="inside">The disabled text in the target</param>
    /// <param name="expectedTarget">The expected target class</param>
    private void AssertDetached(string outside, string inside, string expectedTarget)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(CreateSource(Target, outside, inside, RegularString, endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var expected = FindTarget(CSharpSyntaxTree.ParseText(CreateSource(expectedTarget, outside, inside, RegularString, endOfLine),
                                                                 cancellationToken: TestContext.CancellationToken)
                                                      .GetRoot(TestContext.CancellationToken));
            var result = ReihitsuFormatter.FormatNode(FindTarget(tree.GetRoot(TestContext.CancellationToken)),
                                                      cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported, "The formatter must not refuse the target.");
            Assert.AreEqual(expected.ToString(), result.Output.ToString(), $"Mismatch under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    #endregion // Methods
}