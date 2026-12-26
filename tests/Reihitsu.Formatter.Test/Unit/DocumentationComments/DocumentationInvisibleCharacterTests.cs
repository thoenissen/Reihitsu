using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for a <c>U+FEFF</c> or a <c>U+001A</c> beside the tags of an XML documentation element: at the end of a line
/// the character is no content, so the element gets the layout it has without it. <c>¤</c> stands for the character in the
/// fixtures
/// </summary>
[TestClass]
public class DocumentationInvisibleCharacterTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// The characters the formatter removes at the end of a comment's line although Unicode does not classify them as white space
    /// </summary>
    private static readonly string[] _invisibleCharacters = ["\uFEFF", "\u001A"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the specification example: an invisible character that ends the line of the start tag is no content, so only the
    /// character goes, and one with text behind it on its line is content
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-DOC-016")]
    [Requirement("FMT-CLEAN-012")]
    public void SpecificationExampleOnlyTheCharacterAtTheEndOfTheLineIsNoContent(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs.
                                 /// </summary>
                                 /// <remarks>¤
                                 /// One line.
                                 /// </remarks>
                                 /// <example>¤
                                 ///
                                 /// First line.
                                 /// Second line.
                                 /// </example>
                                 /// <param name="a">¤
                                 /// </param>
                                 /// <param name="b">¤The value.
                                 /// </param>
                                 /// <returns>¤
                                 /// The result.</returns>
                                 int M(int a, int b)
                                 {
                                     return a + b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs.
                                    /// </summary>
                                    /// <remarks>
                                    /// One line.
                                    /// </remarks>
                                    /// <example>
                                    ///
                                    /// First line.
                                    /// Second line.
                                    /// </example>
                                    /// <param name="a">
                                    /// </param>
                                    /// <param name="b">¤The value.</param>
                                    /// <returns>
                                    /// The result.
                                    /// </returns>
                                    int M(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that each element with one content line below its start tag keeps its lines when only an invisible character
    /// stands behind the start tag
    /// </summary>
    /// <param name="startTag">The text between the angle brackets of the start tag</param>
    /// <param name="name">The name of the element</param>
    [TestMethod]
    [DataRow("code", "code")]
    [DataRow("example", "example")]
    [DataRow("para", "para")]
    [DataRow("param name=\"a\"", "param")]
    [DataRow("remarks", "remarks")]
    [DataRow("returns", "returns")]
    [DataRow("typeparam name=\"T\"", "typeparam")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void ElementWithOneContentLineKeepsItsLines(string startTag, string name)
    {
        const string input = """
                             class C
                             {
                                 /// <START>¤
                                 /// The text.
                                 /// </NAME>
                                 void M<T>(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <START>
                                    /// The text.
                                    /// </NAME>
                                    void M<T>(int a)
                                    {
                                    }
                                }
                                """;

        foreach (var character in _invisibleCharacters)
        {
            AssertRuleResult(ShowElement(ShowCharacter(input, character)), ShowElement(expected));
        }

        string ShowElement(string text)
        {
            return text.Replace("START", startTag, StringComparison.Ordinal).Replace("NAME", name, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Verifies that each element without content keeps its two lines when only an invisible character stands behind the start tag
    /// </summary>
    /// <param name="startTag">The text between the angle brackets of the start tag</param>
    /// <param name="name">The name of the element</param>
    [TestMethod]
    [DataRow("code", "code")]
    [DataRow("example", "example")]
    [DataRow("para", "para")]
    [DataRow("param name=\"a\"", "param")]
    [DataRow("remarks", "remarks")]
    [DataRow("returns", "returns")]
    [DataRow("typeparam name=\"T\"", "typeparam")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void ElementWithoutContentKeepsItsTwoLines(string startTag, string name)
    {
        const string input = """
                             class C
                             {
                                 /// <START>¤
                                 /// </NAME>
                                 void M<T>(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <START>
                                    /// </NAME>
                                    void M<T>(int a)
                                    {
                                    }
                                }
                                """;

        foreach (var character in _invisibleCharacters)
        {
            AssertRuleResult(ShowElement(ShowCharacter(input, character)), ShowElement(expected));
        }

        string ShowElement(string text)
        {
            return text.Replace("START", startTag, StringComparison.Ordinal).Replace("NAME", name, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Verifies that a summary with one content line keeps its lines, and that one without content gets the bare line of an empty
    /// summary
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void SummaryIsLaidOutAsWithoutTheCharacter(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <summary>¤
                                 /// Runs.
                                 /// </summary>
                                 int _a;

                                 /// <summary>¤
                                 /// </summary>
                                 int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs.
                                    /// </summary>
                                    int _a;

                                    /// <summary>
                                    ///
                                    /// </summary>
                                    int _b;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that an invisible character with other whitespace beside it, or a no-break space, at the end of the line of the
    /// start tag is no content either
    /// </summary>
    /// <param name="character">The whitespace written for the marker</param>
    [TestMethod]
    [DataRow(" \uFEFF", DisplayName = "Space in front")]
    [DataRow("\uFEFF  ", DisplayName = "Spaces behind")]
    [DataRow("\u001A\t\uFEFF", DisplayName = "Both characters and a tab")]
    [DataRow("\u00A0", DisplayName = "No-break space")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void MixedWhitespaceBehindTheStartTagIsNoContent(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>¤
                                 /// One line.
                                 /// </remarks>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// One line.
                                    /// </remarks>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that a character reference is visible text, so it is content of its element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    public void CharacterReferenceIsContent()
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>&#xFEFF;
                                 /// One line.
                                 /// </remarks>
                                 /// <example>&#xFEFF;
                                 /// </example>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// &#xFEFF;
                                    /// One line.
                                    /// </remarks>
                                    /// <example>&#xFEFF;</example>
                                    int _a;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an invisible character behind other content of its line goes, while that content still stands beside the
    /// start tag
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-011")]
    public void ContentInFrontOfTheCharacterStandsBesideTheStartTag(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>One line.¤
                                 /// </remarks>
                                 /// <example><c>x</c>¤
                                 /// </example>
                                 /// <returns>First line.¤
                                 /// Second line.
                                 /// </returns>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>One line.</remarks>
                                    /// <example><c>x</c></example>
                                    /// <returns>
                                    /// First line.
                                    /// Second line.
                                    /// </returns>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that an invisible character with another XML node or the end tag behind it on its line is content
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void CharacterInFrontOfANodeOrTheEndTagIsContent(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>¤<c>x</c>
                                 /// </remarks>
                                 /// <example>¤</example>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>¤<c>x</c></remarks>
                                    /// <example>¤</example>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that an invisible character in front of an end tag on a later line moves the end tag to a line of its own, and
    /// that the character, then at the end of its line, goes
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-016")]
    public void CharacterInFrontOfAnEndTagOnALaterLineMovesTheEndTag(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// One line.¤</remarks>
                                 /// <example>
                                 /// One line.
                                 /// ¤</example>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// One line.
                                    /// </remarks>
                                    /// <example>
                                    /// One line.
                                    /// </example>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that an element in a canonical shape keeps its lines when an invisible character ends a content line, stands on a
    /// line of its own, or stands behind the end tag
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-CLEAN-012")]
    public void CharacterBelowTheStartTagChangesNoLine(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// One line.¤
                                 /// </remarks>¤
                                 /// <example>
                                 /// ¤
                                 /// One line.
                                 /// ¤
                                 /// </example>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// One line.
                                    /// </remarks>
                                    /// <example>
                                    ///
                                    /// One line.
                                    ///
                                    /// </example>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that an element whose start tag spans lines keeps its lines when only an invisible character stands behind the
    /// start tag
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void StartTagThatSpansLinesKeepsItsContentBelow(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <param
                                 /// name="a">¤
                                 /// The value.
                                 /// </param>
                                 void M<T>(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <param
                                    /// name="a">
                                    /// The value.
                                    /// </param>
                                    void M<T>(int a)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that a nested element keeps its lines, both in an element that is rebuilt and in one that is not
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-DOC-011")]
    public void NestedElementKeepsItsLines(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>Intro.
                                 /// <para>¤
                                 /// The text.
                                 /// </para>
                                 /// </remarks>
                                 /// <example>¤
                                 /// <para>¤
                                 /// The text.
                                 /// </para>
                                 /// </example>
                                 /// <returns>
                                 /// Intro.
                                 /// <para>¤
                                 /// The text.
                                 /// </para>
                                 /// </returns>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// Intro.
                                    /// <para>
                                    /// The text.
                                    /// </para>
                                    /// </remarks>
                                    /// <example>
                                    /// <para>
                                    /// The text.
                                    /// </para>
                                    /// </example>
                                    /// <returns>
                                    /// Intro.
                                    /// <para>
                                    /// The text.
                                    /// </para>
                                    /// </returns>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
    }

    /// <summary>
    /// Verifies that only the end tag of a code element moves when an invisible character stands behind the start tag, and that the
    /// code keeps its indentation
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-016")]
    public void EndTagBehindCodeStartsItsOwnLine(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <code>¤
                                 /// if (x)
                                 ///     M();</code>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <code>
                                    /// if (x)
                                    ///     M();
                                    /// </code>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowCharacter(input, character), ShowCharacter(expected, character));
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

    #endregion // Methods
}