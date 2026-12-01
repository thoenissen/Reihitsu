using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that the node-level entry points remove the semicolon behind the closing brace of a type declaration they are given
/// as target, as whole-document formatting removes it (FMT-STRUCT-016, FMT-STRUCT-031)
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeClosingBraceSemicolonTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a nested class given as target loses the semicolon on a line of its own behind its closing brace, through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync"/> and through <see cref="ReihitsuFormatter.FormatNode"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task NestedClassTargetLosesItsSemicolon()
    {
        const string expectedDocument = "class O\n{\n    class I\n    {\n        int _x;\n    }\n}";

        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n    ;\n}", expectedDocument);
        await AssertFormatsNode("class O\n{\n    class I\n    {\n        int _x;\n    }\n    ;\n}", "    class I\n    {\n        int _x;\n    }");
    }

    /// <summary>
    /// Verifies that a nested class given as target loses the semicolon on its brace's line, through both node-level entry
    /// points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task NestedClassTargetLosesTheSemicolonOnItsBraceLine()
    {
        const string expectedDocument = "class O\n{\n    class I\n    {\n        int _x;\n    }\n}";

        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    };\n}", expectedDocument);
        await AssertFormatsNode("class O\n{\n    class I\n    {\n        int _x;\n    };\n}", "    class I\n    {\n        int _x;\n    }");
    }

    /// <summary>
    /// Verifies that a line comment behind the closing brace of a nested class given as target stays behind the brace when the
    /// semicolon on the next line goes, through both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task LineCommentBehindTheBraceOfATargetStaysWhenTheSemicolonGoes()
    {
        const string input = "class O\n{\n    class I\n    {\n        int _x;\n    } // c\n    ;\n}";

        await AssertFormatsTarget(input, "class O\n{\n    class I\n    {\n        int _x;\n    } // c\n}");
        await AssertFormatsNode(input, "    class I\n    {\n        int _x;\n    } // c");
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between the closing brace of a nested class given as target and its
    /// semicolon stays, with the blank line above it and in the brace's column, as whole-document formatting gives it, and that
    /// the node <see cref="ReihitsuFormatter.FormatNode"/> returns still holds the comment, which the target held
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task OwnLineCommentBetweenTheBraceOfATargetAndItsSemicolonStaysWhenTheSemicolonGoes()
    {
        const string input = "class O\n{\n    class I\n    {\n        int _x;\n    }\n    // c\n    ;\n}";

        await AssertFormatsTarget(input, "class O\n{\n    class I\n    {\n        int _x;\n    }\n\n    // c\n}");

        foreach (var endOfLine in _lineEndings)
        {
            var root = await CreateDocument(NormalizeLineEndings(input, endOfLine)).GetSyntaxRootAsync(TestContext.CancellationToken);
            var formattedNode = ReihitsuFormatter.FormatNode(SelectInnerClass(root), cancellationToken: TestContext.CancellationToken).Output.ToFullString();

            Assert.AreEqual(1, CountOccurrences(formattedNode, "// c"), $"The node FormatNode returns must keep the comment the target held under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{formattedNode}");
            Assert.AreEqual(1, CountOccurrences(formattedNode, ";"), $"Only the field's semicolon may remain in the node FormatNode returns under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{formattedNode}");
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Selects the class <c>I</c> nested in the document's class
    /// </summary>
    /// <param name="root">The document's root</param>
    /// <returns>The nested class</returns>
    private static SyntaxNode SelectInnerClass(SyntaxNode root)
    {
        return root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single(declaration => declaration.Identifier.Text == "I");
    }

    /// <summary>
    /// Counts the occurrences of a text in another text
    /// </summary>
    /// <param name="text">The text to search</param>
    /// <param name="value">The text to count</param>
    /// <returns>The number of occurrences</returns>
    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = text.IndexOf(value, StringComparison.Ordinal);

        while (index >= 0)
        {
            count++;
            index = text.IndexOf(value, index + value.Length, StringComparison.Ordinal);
        }

        return count;
    }

    /// <summary>
    /// Creates a document with the given text in a new workspace
    /// </summary>
    /// <param name="text">Document text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(string text)
    {
        var workspace = new AdhocWorkspace();
        var project = workspace.AddProject("TestProject", LanguageNames.CSharp);

        return project.AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Formats the nested class <c>I</c> under LF and CRLF line endings through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync"/>, asserting the document's text after one pass and that a
    /// second pass leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedDocumentWithLf">Expected document with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsTarget(string inputWithLf, string expectedDocumentWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var description = $"under {DescribeLineEnding(endOfLine)} line endings";
            var expected = NormalizeLineEndings(expectedDocumentWithLf, endOfLine);
            var firstPass = await FormatInDocument(NormalizeLineEndings(inputWithLf, endOfLine));

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass of FormatNodeInDocumentAsync {description}.");

            var secondPass = await FormatInDocument(firstPass);

            Assert.AreEqual(expected, secondPass, $"The second pass of FormatNodeInDocumentAsync must not change the output {description}.");
        }
    }

    /// <summary>
    /// Formats the nested class <c>I</c> under LF and CRLF line endings through <see cref="ReihitsuFormatter.FormatNode"/> on the
    /// attached target, asserting the node's text
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedNodeWithLf">Expected text of the node, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsNode(string inputWithLf, string expectedNodeWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var root = await CreateDocument(NormalizeLineEndings(inputWithLf, endOfLine)).GetSyntaxRootAsync(TestContext.CancellationToken);
            var formattedNode = ReihitsuFormatter.FormatNode(SelectInnerClass(root), cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings(expectedNodeWithLf, endOfLine), formattedNode.ToFullString(), $"Unexpected result of FormatNode on the attached target under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the nested class <c>I</c> of the given text through <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync"/>
    /// </summary>
    /// <param name="text">Document text</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatInDocument(string text)
    {
        var document = CreateDocument(text);
        var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
        var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, SelectInnerClass(root), TestContext.CancellationToken)).Output;

        return (await result.GetTextAsync(TestContext.CancellationToken)).ToString();
    }

    #endregion // Methods
}