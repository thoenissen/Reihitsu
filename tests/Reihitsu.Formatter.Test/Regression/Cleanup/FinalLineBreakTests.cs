using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Cleanup;

/// <summary>
/// Tests for the final line break of a file that ends in a preprocessor directive or a comment. The compiler reads the line break
/// behind a directive and behind a <c>///</c> comment as part of that construct; the file ends without a line break all the same
/// </summary>
[TestClass]
public class FinalLineBreakTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A class and a blank line, in front of what ends the file
    /// </summary>
    private const string ClassInFront = "class C\n{\n    int x;\n}\n\n";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// What follows the last content of a file: nothing, a line break, blank lines, and a whitespace-only line without and with a
    /// line break behind it
    /// </summary>
    private static readonly string[] _tails = [string.Empty, "\n", "\n\n\n", "\n   ", "\n   \n"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that a file that ends in an <c>#endif</c> or an <c>#endregion</c> ends with the last character of the directive's line,
    /// whatever the group or the region holds, behind a class and in a file without code
    /// </summary>
    /// <param name="directive">The lines that end the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("#if NEVER\n#endif", DisplayName = "End of an empty group")]
    [DataRow("#if !NEVER\n#endif", DisplayName = "End of an active group")]
    [DataRow("#if NEVER\nint ignored;\n#endif", DisplayName = "End of disabled text")]
    [DataRow("#if NEVER\n#if A\nint ignored;\n#endif\n#endif", DisplayName = "End of a nested group")]
    [DataRow("#if NEVER\nint ignored;\n#else\n#endif", DisplayName = "End behind an else")]
    [DataRow("#if NEVER\nint ignored;\n#endif // c", DisplayName = "End with a comment")]
    [DataRow("#region R\n\n#endregion // R", DisplayName = "End of a region")]
    [DataRow("#region\n\n#endregion x", DisplayName = "End of a region without a description")]
    public void FileThatEndsInTheEndOfAGroupOrARegionEndsWithTheDirectivesLine(string directive)
    {
        AssertFileEndsWith(directive);
    }

    /// <summary>
    /// Verifies that a file that ends in a <c>#pragma</c> ends with the last character of the directive's line, for every place the compiler
    /// keeps the end of the line in, behind a class and in a file without code
    /// </summary>
    /// <param name="directive">The lines that end the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("#pragma warning restore CS1591", DisplayName = "Pragma warning with a code")]
    [DataRow("#pragma warning restore CS1591 // end", DisplayName = "Pragma warning with a comment")]
    [DataRow("#pragma warning restore CS1,", DisplayName = "Pragma warning that ends in a comma")]
    [DataRow("#pragma warning restore", DisplayName = "Pragma warning without a code")]
    [DataRow("#pragma", DisplayName = "Pragma without content")]
    [DataRow("#pragma checksum \"a.cs\" \"{406EA660-64CF-4C82-B6F0-42D48172A799}\" \"ab\"", DisplayName = "Pragma checksum")]
    [DataRow("#pragma foo bar", DisplayName = "Skipped text")]
    [DataRow("#pragma foo \"a", DisplayName = "String that is not closed")]
    [DataRow("# pragma warning restore CS1591", DisplayName = "Space behind the number sign")]
    public void FileThatEndsInAPragmaEndsWithTheDirectivesLine(string directive)
    {
        AssertFileEndsWith(directive);
    }

    /// <summary>
    /// Verifies that a file that ends in a <c>#nullable</c>, a <c>#line</c>, or a <c>#warning</c> ends with the last character of the
    /// directive's line, behind a class and in a file without code
    /// </summary>
    /// <param name="directive">The lines that end the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("#nullable restore", DisplayName = "Nullable")]
    [DataRow("#nullable disable warnings", DisplayName = "Nullable with a target")]
    [DataRow("#line default", DisplayName = "Line default")]
    [DataRow("#line hidden", DisplayName = "Line hidden")]
    [DataRow("#line 5 \"a.cs\"", DisplayName = "Line with a file")]
    [DataRow("#line (1, 1) - (2, 2) 3 \"a.cs\"", DisplayName = "Line span")]
    [DataRow("#warning", DisplayName = "Warning without a message")]
    [DataRow("#warning Text  x", DisplayName = "Warning with a message")]
    public void FileThatEndsInANullableLineOrWarningDirectiveEndsWithTheDirectivesLine(string directive)
    {
        AssertFileEndsWith(directive);
    }

    /// <summary>
    /// Verifies that a file that holds nothing but directives ends with the last one's line, for the directives that only stand in
    /// front of code, and that the line breaks between two directives stay
    /// </summary>
    /// <param name="directives">The directives</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("#define X", DisplayName = "Define")]
    [DataRow("#undef X", DisplayName = "Undef")]
    [DataRow("#pragma warning disable CS1591", DisplayName = "Specification example of a whitespace-only last line")]
    [DataRow("#nullable enable\n\n#pragma warning restore CS1591", DisplayName = "Specification example of two directives")]
    [DataRow("#nullable enable\n#nullable disable\n#pragma warning restore CS1591", DisplayName = "Three directives")]
    public void FileOfDirectivesOnlyEndsWithTheLastDirectivesLine(string directives)
    {
        AssertEndsWith(string.Empty, directives);
    }

    /// <summary>
    /// Verifies that the line break in front of the directive or the <c>///</c> comment that ends the file stays, whatever stands in
    /// front of it
    /// </summary>
    /// <param name="front">The text in front of the last line, its line break included</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("class C\n{\n    int x;\n}\n\n// c\n", DisplayName = "Line comment")]
    [DataRow("class C\n{\n    int x;\n}\n\n/* c */\n", DisplayName = "Block comment")]
    [DataRow("class C\n{\n    int x;\n}\n\n#nullable restore\n", DisplayName = "Directive")]
    [DataRow("class C\n{\n    int x;\n}\n\n#if NEVER\nint ignored;\n#endif\n", DisplayName = "Disabled text")]
    [DataRow("class C\n{\n    int x;\n}\n\n/// c\n", DisplayName = "Documentation comment")]
    [DataRow("using System;\n\n", DisplayName = "Using directive")]
    [DataRow("System.Console.WriteLine(1);\n\n", DisplayName = "Top-level statement")]
    [DataRow("\uFEFF", DisplayName = "Byte order mark")]
    public void LineBreakInFrontOfTheLastLineStays(string front)
    {
        foreach (var lastLine in new[] { "#pragma warning restore CS1591", "/// x" })
        {
            AssertEndsWith(front, lastLine);
        }
    }

    /// <summary>
    /// Verifies that a file that ends in a <c>///</c> comment without XML ends with the comment's last character and that the line breaks
    /// between the lines of the comment stay, behind a class and in a file without code
    /// </summary>
    /// <param name="comment">The comment that ends the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("/// x", DisplayName = "Text")]
    [DataRow("/// x\n/// y", DisplayName = "Two lines")]
    [DataRow("/// x\n///", DisplayName = "Last line without content")]
    [DataRow("///", DisplayName = "No content")]
    public void FileThatEndsInTextOfADocumentationCommentEndsWithTheComment(string comment)
    {
        AssertFileEndsWith(comment);
    }

    /// <summary>
    /// Verifies that a file that ends in a <c>///</c> comment whose XML is closed ends with the comment's last character and that the line
    /// breaks between the lines of the comment stay, behind a class and in a file without code
    /// </summary>
    /// <param name="comment">The comment that ends the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("/// <summary>\n/// a\n/// </summary>", DisplayName = "Summary")]
    [DataRow("/// <inheritdoc/>", DisplayName = "Empty element")]
    [DataRow("/// <see cref=\"C\"/>", DisplayName = "Reference")]
    [DataRow("/// &amp;", DisplayName = "Entity")]
    [DataRow("/// <![CDATA[ x ]]>", DisplayName = "CDATA section")]
    [DataRow("/// <!-- x -->", DisplayName = "XML comment")]
    [DataRow("/// <?pi x?>", DisplayName = "Processing instruction")]
    public void FileThatEndsInClosedXmlOfADocumentationCommentEndsWithTheComment(string comment)
    {
        AssertFileEndsWith(comment);
    }

    /// <summary>
    /// Verifies that a file that ends in a <c>///</c> comment whose last element is not closed ends with the comment's last character, behind a
    /// class and in a file without code: the compiler reads the last line break as part of a tag, an attribute, or a reference there, and
    /// whitespace behind the content of the last line stays, whichever part of the comment holds it
    /// </summary>
    /// <param name="comment">The comment that ends the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("/// <summary", DisplayName = "Unclosed start tag")]
    [DataRow("/// <summary>", DisplayName = "Unclosed element")]
    [DataRow("/// <a b=", DisplayName = "Attribute without a value")]
    [DataRow("/// <a b=\"x", DisplayName = "Unclosed attribute value")]
    [DataRow("/// <see cref=\"C", DisplayName = "Unclosed reference")]
    [DataRow("/// <see cref=\"A{", DisplayName = "Unclosed generic reference")]
    [DataRow("/// <paramref name=\"x", DisplayName = "Unclosed parameter name")]
    [DataRow("/// </a", DisplayName = "Unclosed end tag")]
    [DataRow("/// <", DisplayName = "Angle bracket")]
    public void FileThatEndsInAnUnclosedElementOfADocumentationCommentEndsWithTheComment(string comment)
    {
        AssertFileEndsWith(comment);
    }

    /// <summary>
    /// Verifies that a file that ends in a <c>///</c> comment with an entity, a CDATA section, an XML comment, or a processing instruction that
    /// is not closed ends with the comment's last character, behind a class and in a file without code: the compiler reads the last line break
    /// as part of that piece of XML there
    /// </summary>
    /// <param name="comment">The comment that ends the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("/// &amp", DisplayName = "Unclosed entity")]
    [DataRow("/// <![CDATA[ x", DisplayName = "Unclosed CDATA section")]
    [DataRow("/// <!-- x", DisplayName = "Unclosed XML comment")]
    [DataRow("/// <?pi x", DisplayName = "Unclosed processing instruction")]
    public void FileThatEndsInOtherUnclosedXmlOfADocumentationCommentEndsWithTheComment(string comment)
    {
        AssertFileEndsWith(comment);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a documentation comment that ends the file is removed together with what follows
    /// it, inside text, a tag, an attribute value, and an XML comment alike
    /// </summary>
    /// <param name="comment">The comment that ends the file, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-CLEAN-012")]
    [DataRow("/// x", DisplayName = "Text")]
    [DataRow("/// <summary", DisplayName = "Tag")]
    [DataRow("/// <a b=\"x", DisplayName = "Attribute value")]
    [DataRow("/// <!-- x", DisplayName = "XML comment")]
    public void WhitespaceAtTheEndOfADocumentationCommentThatEndsTheFileIsRemoved(string comment)
    {
        foreach (var tail in _tails)
        {
            AssertRuleResult($"{ClassInFront}{comment}   {tail}", $"{ClassInFront}{comment}");
            AssertRuleResult($"{comment}   {tail}", comment);
        }
    }

    /// <summary>
    /// Verifies that a last line that holds nothing but <c>///</c> and whitespace loses the whitespace and the line break behind it,
    /// also for a single space, although a comment at the end of a file documents nothing
    /// </summary>
    /// <param name="comment">The comment that ends the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("///   ", DisplayName = "Three spaces")]
    [DataRow("/// x\n///   ", DisplayName = "Three spaces behind a line with content")]
    [DataRow("/// ", DisplayName = "One space")]
    public void WhitespaceOnALastDocumentationLineWithoutContentIsRemoved(string comment)
    {
        foreach (var tail in _tails)
        {
            AssertRuleResult($"{ClassInFront}{comment}{tail}", $"{ClassInFront}{comment.TrimEnd()}");
        }
    }

    /// <summary>
    /// Verifies that only the last of a directive and a comment at the end of a file loses its line break, and that a comment that
    /// already ended the file without a line break still does
    /// </summary>
    /// <param name="end">The lines that end the file</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-006")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("/// x\n#pragma warning restore CS1591", DisplayName = "Directive behind a documentation comment")]
    [DataRow("#pragma warning restore CS1591\n/// x", DisplayName = "Documentation comment behind a directive")]
    [DataRow("/** y */ /// x", DisplayName = "Documentation comment behind a delimited one on its line")]
    [DataRow("//// x", DisplayName = "Comment with four slashes")]
    [DataRow("/** x */", DisplayName = "Delimited documentation comment")]
    [DataRow("/** x\n * y */", DisplayName = "Delimited documentation comment on two lines")]
    [DataRow("/// x\n// y", DisplayName = "Line comment behind a documentation comment")]
    [DataRow("/// x\n/** y */", DisplayName = "Delimited documentation comment behind a documentation comment")]
    public void FileThatEndsInSeveralDirectivesAndCommentsEndsWithTheLastOne(string end)
    {
        AssertEndsWith(ClassInFront, end);
    }

    /// <summary>
    /// Verifies that a line separator, which the compiler reads as a line break, is removed behind a directive and a <c>///</c>
    /// comment that end the file
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-PIPE-004")]
    public void UnicodeLineSeparatorAtTheEndOfTheFileIsRemoved()
    {
        AssertRuleResult($"{ClassInFront}#pragma warning restore CS1591\u2028", $"{ClassInFront}#pragma warning restore CS1591");
        AssertRuleResult($"{ClassInFront}/// x\u2028", $"{ClassInFront}/// x");
    }

    /// <summary>
    /// Verifies that a file with a syntax error, such as an active <c>#error</c> or a missing <c>#endif</c>, is returned unchanged, the
    /// line breaks at its end included
    /// </summary>
    /// <param name="input">The input</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    [DataRow("class C\n{\n    int x;\n}\n\n#error Text\n\n", DisplayName = "Error")]
    [DataRow("class C\n{\n    int x;\n}\n#if NEVER\nint ignored;\n", DisplayName = "Missing end of a group")]
    public void FileWithASyntaxErrorKeepsItsFinalLineBreaks(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken);

            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(text,
                            result.Output.GetText(TestContext.CancellationToken).ToString(),
                            $"The file must stay unchanged under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that formatting a class in its document, as a code fix does, keeps the final line break of the file behind the
    /// directive or the <c>///</c> comment that follows the class
    /// </summary>
    /// <param name="lastLine">The line that ends the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-010")]
    [DataRow("#pragma warning restore CS1591", DisplayName = "Directive")]
    [DataRow("/// x", DisplayName = "Documentation comment")]
    public async Task FormattingAClassInItsDocumentKeepsTheFinalLineBreakOfTheFile(string lastLine)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings($"class C\n{{\nint x;\n}}\n\n{lastLine}\n", endOfLine);
            var expected = NormalizeLineEndings($"{ClassInFront}{lastLine}\n", endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

                var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, cancellationToken: TestContext.CancellationToken);
                var resultWithContext = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                     target,
                                                                                                     root,
                                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(expected, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                Assert.AreEqual(expected, (await resultWithContext.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
            }
        }
    }

    /// <summary>
    /// Verifies that the formatter ends a file with its last content, whatever tail of line breaks and whitespace-only lines follows
    /// it, and changes nothing else
    /// </summary>
    /// <param name="front">The formatted text in front of the last content</param>
    /// <param name="end">The formatted lines that end the file</param>
    private static void AssertEndsWith(string front, string end)
    {
        foreach (var tail in _tails)
        {
            AssertRuleResult($"{front}{end}{tail}", $"{front}{end}");
        }
    }

    /// <summary>
    /// Asserts that the formatter ends a file with its last content, behind a class and in a file without code
    /// </summary>
    /// <param name="end">The formatted lines that end the file</param>
    private static void AssertFileEndsWith(string end)
    {
        AssertEndsWith(ClassInFront, end);
        AssertEndsWith(string.Empty, end);
    }

    #endregion // Methods
}