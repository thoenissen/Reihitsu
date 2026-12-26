using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for <see cref="ReihitsuFormatter.FormatDocumentationElementInDocumentAsync"/>, which lays out one element of a
/// single-line documentation comment of a document, as the RH8305 and RH8307 code fixes pass it
/// </summary>
[TestClass]
public class ReihitsuFormatterDocumentationElementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example as the RH8307 fix passes it: the remarks element is laid out, and the summary the phase
    /// would also lay out, the <c>///Text</c> line, and the class stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task SpecificationExampleLaysOutTheRemarksAndKeepsTheRestOfTheDocument()
    {
        const string input = """
                             /// <summary>Total</summary>
                             /// <remarks>Sum
                             /// more</remarks>
                             ///Text
                             public class C { int A(int a) => a; }
                             """;

        const string expected = """
                                /// <summary>Total</summary>
                                /// <remarks>
                                /// Sum
                                /// more
                                /// </remarks>
                                ///Text
                                public class C { int A(int a) => a; }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Verifies the spec example as the RH8305 fix passes it: the lines the summary gains start with the spaces in front of
    /// the <c>///</c> of its own line, and the comment's other line keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task SpecificationExampleAddedLinesTakeTheIndentationOfTheStartTagLine()
    {
        const string input = """
                             class C
                             {
                                     /// <summary>Runs</summary>
                                 /// <remarks>Remarks</remarks>
                                 void M()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                        /// <summary>
                                        /// Runs
                                        /// </summary>
                                    /// <remarks>Remarks</remarks>
                                    void M()
                                    {
                                    }
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies that an element on a later line of a comment whose <c>///</c> lines are indented differently takes the
    /// indentation of its own start-tag line for every line it writes, not that of the comment's first line nor that of
    /// its own continuation line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task ElementOnALaterLineTakesTheIndentationOfItsOwnStartTagLine()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs
                                 /// </summary>
                                       /// <remarks>Sum
                                 /// more</remarks>
                                 void M()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs
                                    /// </summary>
                                          /// <remarks>
                                          /// Sum
                                          /// more
                                          /// </remarks>
                                    void M()
                                    {
                                    }
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Verifies that the nested elements of the element are rebuilt in the same run, the content's indentation relative to
    /// the separator kept, as the spec example of the documentation-comment phase shows it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task NestedElementsAreRebuiltInTheSameRun()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>Use it like this:
                                 /// <code>if (x)
                                 ///     M();</code>
                                 /// </remarks>
                                 int A;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    /// Use it like this:
                                    /// <code>
                                    /// if (x)
                                    ///     M();
                                    /// </code>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Verifies that a summary in a comment at the start of a text that begins with a byte order mark is laid out without
    /// repeating the byte order mark on the lines it adds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task ByteOrderMarkInFrontOfTheSeparatorIsNotRepeated()
    {
        const string input = "﻿/// <summary>S</summary>\npublic class C\n{\n}";
        const string expected = "﻿/// <summary>\n/// S\n/// </summary>\npublic class C\n{\n}";

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies that an element already in a canonical shape is left as it is, and the document's text does not change
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task CanonicalElementIsLeftAsItIs()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs
                                 /// </summary>
                                 /// <remarks>Remarks</remarks>
                                 void M(){int a=1;}
                             }
                             """;

        await AssertLaysOut(input, input, root => GetElement(root, "remarks"));
        await AssertLaysOut(input, input, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies that the separator in front of the start tag and the other lines and elements of the comment, which the
    /// phase would normalize, stay as written, as do the other documentation comment of the declaration and the blank line
    /// between the two comments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task EverythingOutsideTheElementStaysAsWritten()
    {
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                                     ///<remarks>Other</remarks>

                                     ///   <summary>Total
                                     /// sum</summary>
                                     ///<param name="v">Value
                                     ///</param>
                                     void M(int v){ }
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        ///<remarks>Other</remarks>

                                        ///   <summary>
                                        ///   Total
                                        /// sum
                                        ///   </summary>
                                        ///<param name="v">Value
                                        ///</param>
                                        void M(int v){ }
                                    }
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies that the element is laid out in a document the formatter refuses as unsupported: the entry point refuses no
    /// input and leaves the unsupported shape outside the element as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    public async Task ElementOfADocumentWithAnUnsupportedShapeIsLaidOut()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>Total
                                 /// sum</summary>
                                 void M()
                                 {
                                     int /* c */ y = 1;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Total
                                    /// sum
                                    /// </summary>
                                    void M()
                                    {
                                        int /* c */ y = 1;
                                    }
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies the spec example of an indented summary: the first content line and the end tag take the indentation of
    /// the start tag, and the second content line keeps its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task SpecificationExampleIndentedSummaryKeepsItsIndentation()
    {
        const string input = """
                             class C
                             {
                                 ///   <summary>Runs
                                 /// now</summary>
                                 ///<remarks>Remarks</remarks>
                                 void M()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    ///   <summary>
                                    ///   Runs
                                    /// now
                                    ///   </summary>
                                    ///<remarks>Remarks</remarks>
                                    void M()
                                    {
                                    }
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies that an inline element is left as it is, as the phase leaves it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task InlineElementIsLeftAsItIs()
    {
        const string input = """
                             class C
                             {
                                 /// <b>Bold
                                 /// text</b>
                                 int A;
                             }
                             """;

        await AssertLaysOut(input, input, root => GetElement(root, "b"));
    }

    /// <summary>
    /// Verifies that an element inside a code element, which stands outside the element that is passed, is left as it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task ElementInsideACodeElementIsLeftAsItIs()
    {
        const string input = """
                             class C
                             {
                                 /// <code>
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </code>
                                 int A;
                             }
                             """;

        await AssertLaysOut(input, input, root => GetElement(root, "Text"));
    }

    /// <summary>
    /// Verifies that the indentation behind the separator is read past a byte order mark in front of the separator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task IndentationIsReadPastAByteOrderMark()
    {
        const string input = "\uFEFF///   <summary>S</summary>\npublic class C\n{\n}";
        const string expected = "\uFEFF///   <summary>\n///   S\n///   </summary>\npublic class C\n{\n}";

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies that an indented summary without content gets an empty line without indentation, as the phase writes it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation()
    {
        const string input = "///   <summary></summary>\npublic class C\n{\n}";
        const string expected = "///   <summary>\n///\n///   </summary>\npublic class C\n{\n}";

        await AssertLaysOut(input, expected, root => GetElement(root, "summary"));
    }

    /// <summary>
    /// Verifies the specification example: elements nested in the laid-out one are separated, while the element itself and
    /// the one behind it stay on the line of the end tag in front of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task SpecificationExampleNestedElementsAreSeparatedAndTheNeighborsAreNot()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs
                                 /// </summary><remarks><para>First
                                 /// line</para><para>Second</para></remarks><example>E</example>
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs
                                    /// </summary><remarks>
                                    /// <para>
                                    /// First
                                    /// line
                                    /// </para>
                                    /// <para>Second</para>
                                    /// </remarks><example>E</example>
                                    void M()
                                    {
                                    }
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Verifies the specification example: an element behind an end tag that the phase would move takes the indentation of
    /// its line as it is written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task SpecificationExampleIndentationIsThatOfTheLineAsWritten()
    {
        const string input = """
                             class C
                             {
                                 ///   <remarks>
                                 ///       First line.
                                 ///       Second line.</remarks><example>Third line.
                                 ///   Fourth line.</example>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    ///   <remarks>
                                    ///       First line.
                                    ///       Second line.</remarks><example>
                                    ///       Third line.
                                    ///   Fourth line.
                                    ///       </example>
                                    int A;
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "example"));
    }

    /// <summary>
    /// Verifies that elements nested in an element behind a deeper indented end tag are separated and take the indentation of
    /// the line as it is written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-032")]
    public async Task NestedElementsBehindADeeperIndentedEndTagTakeTheIndentationOfTheLineAsWritten()
    {
        const string input = """
                             class C
                             {
                                 ///   <remarks>
                                 ///       First line.
                                 ///       Second line.</remarks><example><para>Third line.
                                 ///   Fourth line.</para><para>Fifth line.</para></example>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    ///   <remarks>
                                    ///       First line.
                                    ///       Second line.</remarks><example>
                                    ///       <para>
                                    ///       Third line.
                                    ///   Fourth line.
                                    ///       </para>
                                    ///       <para>Fifth line.</para>
                                    ///       </example>
                                    int A;
                                }
                                """;

        await AssertLaysOut(input, expected, root => GetElement(root, "example"));
    }

    /// <summary>
    /// Verifies that an element with only an invisible character behind its start tag loses the character and keeps its lines, and
    /// that the whitespace behind its end tag and the element below stay as written
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-PIPE-032")]
    public async Task ElementLosesAnInvisibleCharacterBehindItsStartTag(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>¤
                                 /// Only line.¤
                                 /// </remarks>¤
                                 /// <example>¤
                                 /// Other.
                                 /// </example>
                                 void M(){int a=1;}
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// Only line.
                                    /// </remarks>¤
                                    /// <example>¤
                                    /// Other.
                                    /// </example>
                                    void M(){int a=1;}
                                }
                                """;

        await AssertLaysOut(ShowCharacter(input, character), ShowCharacter(expected, character), root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Verifies that an element without content loses an invisible character behind its start tag and keeps its two lines
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-PIPE-032")]
    public async Task ElementWithoutContentLosesAnInvisibleCharacterBehindItsStartTag(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>¤
                                 /// </remarks>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// </remarks>
                                    int _a;
                                }
                                """;

        await AssertLaysOut(ShowCharacter(input, character), ShowCharacter(expected, character), root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Verifies that an element in a canonical shape loses the whitespace at the end of its lines, those of a nested element
    /// included, although it is not rebuilt
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [DataRow("   ", DisplayName = "Three spaces")]
    [Requirement("FMT-PIPE-032")]
    public async Task CanonicalElementLosesTheWhitespaceAtTheEndOfItsLines(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>¤
                                 /// First line.¤
                                 /// ¤
                                 /// <para>¤
                                 /// Second line.¤
                                 /// </para>¤
                                 /// </remarks>¤
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// First line.
                                    ///
                                    /// <para>
                                    /// Second line.
                                    /// </para>
                                    /// </remarks>¤
                                    int _a;
                                }
                                """;

        await AssertLaysOut(ShowCharacter(input, character), ShowCharacter(expected, character), root => GetElement(root, "remarks"));
    }

    /// <summary>
    /// Writes a character for every <c>¤</c>, so an invisible character stays visible in the source of a test
    /// </summary>
    /// <param name="text">Text with markers</param>
    /// <param name="character">The character to write</param>
    /// <returns>The text with the character</returns>
    private static string ShowCharacter(string text, string character)
    {
        return text.Replace("¤", character, StringComparison.Ordinal);
    }

    /// <summary>
    /// Returns the first XML element with the given name in the documentation comments of the root
    /// </summary>
    /// <param name="root">The root of the document</param>
    /// <param name="name">The element's name</param>
    /// <returns>The element</returns>
    private static XmlElementSyntax GetElement(SyntaxNode root, string name)
    {
        return root.DescendantNodes(descendIntoTrivia: true)
                   .OfType<XmlElementSyntax>()
                   .First(element => element.StartTag.Name.LocalName.ValueText == name);
    }

    /// <summary>
    /// Lays out the selected element through <see cref="ReihitsuFormatter.FormatDocumentationElementInDocumentAsync"/>
    /// under LF and CRLF, asserts the document's text, written with the document's line ending, and asserts that laying
    /// out the same element of the result again leaves the document as it is
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="selectElement">Selects the element in the document's root</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private Task AssertLaysOut(string inputWithLf, string expectedWithLf, Func<SyntaxNode, XmlElementSyntax> selectElement)
    {
        return AssertLaysOut(inputWithLf, expectedWithLf, selectElement, _lineEndings);
    }

    /// <summary>
    /// Lays out the selected element through <see cref="ReihitsuFormatter.FormatDocumentationElementInDocumentAsync"/>
    /// under the given line endings, asserts the document's text, written with the document's line ending, and asserts
    /// that laying out the same element of the result again leaves the document as it is
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="selectElement">Selects the element in the document's root</param>
    /// <param name="lineEndings">The line endings to run under</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertLaysOut(string inputWithLf,
                                     string expectedWithLf,
                                     Func<SyntaxNode, XmlElementSyntax> selectElement,
                                     IEnumerable<string> lineEndings)
    {
        foreach (var endOfLine in lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                       .WithParseOptions(new CSharpParseOptions(documentationMode: DocumentationMode.Parse));
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(inputWithLf, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                Assert.IsNotNull(root);

                var result = await ReihitsuFormatter.FormatDocumentationElementInDocumentAsync(document,
                                                                                               selectElement(root),
                                                                                               TestContext.CancellationToken);
                var text = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();
                var expected = NormalizeLineEndings(expectedWithLf, endOfLine);

                Assert.AreEqual(expected, text, $"Document output mismatch under {DescribeLineEnding(endOfLine)} line endings.");

                var resultRoot = await result.GetSyntaxRootAsync(TestContext.CancellationToken);

                Assert.IsNotNull(resultRoot);

                var secondPass = await ReihitsuFormatter.FormatDocumentationElementInDocumentAsync(result,
                                                                                                   selectElement(resultRoot),
                                                                                                   TestContext.CancellationToken);
                var secondPassText = (await secondPass.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(expected, secondPassText, $"Second pass changed the element under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}