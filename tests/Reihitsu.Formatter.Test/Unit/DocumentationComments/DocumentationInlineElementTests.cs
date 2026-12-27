using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for inline XML documentation elements, whose line breaks the formatter keeps, and for the elements
/// around, beside, and inside them
/// </summary>
[TestClass]
public class DocumentationInlineElementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the element around inline elements is rebuilt, and the inline elements keep
    /// their line breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-017")]
    public void InlineElementsInARebuiltElementKeepTheirLineBreaks()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>Text <b>bold
                                 /// still bold</b> and <see cref="C">the
                                 /// type</see>.
                                 /// <c>a
                                 /// </c>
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
                                    /// Text <b>bold
                                    /// still bold</b> and <see cref="C">the
                                    /// type</see>.
                                    /// <c>a
                                    /// </c>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an inline element at the top level, in another casing, and with its end tag
    /// behind its last line is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    public void InlineElementsAtTheTopLevelKeepTheirLineBreaks()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <b>Bold
                                 /// text</b>
                                 /// <EM>
                                 /// First line.
                                 /// Second line.</EM>
                                 int A;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: elements that are not inline elements are laid out in running text, inside an
    /// inline element, with a prefix, and at the top level
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-019")]
    public void OtherElementsAreLaidOutWhereverTheyStand()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <note>First line.
                                 /// Second line.</note>
                                 /// <i>Text <para>First line.
                                 /// Second line.</para></i>
                                 /// <x:b xmlns:x="urn:x">First line.
                                 /// Second line.</x:b>
                                 /// </remarks>
                                 /// <seealso cref="C">The
                                 /// type</seealso>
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
                                    /// <note>
                                    /// First line.
                                    /// Second line.
                                    /// </note>
                                    /// <i>Text <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para></i>
                                    /// <x:b xmlns:x="urn:x">
                                    /// First line.
                                    /// Second line.
                                    /// </x:b>
                                    /// </remarks>
                                    /// <seealso cref="C">
                                    /// The
                                    /// type
                                    /// </seealso>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that each name of an inline element, compared without regard to casing, keeps an element as written in
    /// every half-wrapped shape
    /// </summary>
    /// <param name="name">The name of the element</param>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [DataRow("a")]
    [DataRow("b")]
    [DataRow("c")]
    [DataRow("em")]
    [DataRow("i")]
    [DataRow("paramref")]
    [DataRow("see")]
    [DataRow("strong")]
    [DataRow("tt")]
    [DataRow("typeparamref")]
    [DataRow("u")]
    [DataRow("SEE")]
    [DataRow("TypeParamRef")]
    public void EveryInlineElementNameKeepsItsLineBreaks(string name)
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <name>First
                                 /// second</name>
                                 /// <name>
                                 /// First
                                 /// second</name>
                                 /// <name>Only
                                 /// </name>
                                 int A;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input.Replace("name>", $"{name}>"));
    }

    /// <summary>
    /// Verifies that a nested element that is joined onto one line inside an inline element leaves the tags of the inline
    /// element where they stand
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-017")]
    public void ElementInsideAnInlineElementIsJudgedOnItsOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks><i><note>A
                                 /// </note></i></remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <i><note>A</note></i>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the end tag of an inline element that stands on a line of its own stays there when the element
    /// around it is rebuilt
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    public void EndTagOfAnInlineElementOnItsOwnLineIsAContentLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks><b>Bold
                                 /// </b></remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <b>Bold
                                    /// </b>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the separators of the lines of an inline element are normalized while its line breaks stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-005")]
    [Requirement("FMT-DOC-017")]
    public void SeparatorsInsideAnInlineElementAreNormalized()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ///<b>Bold
                                 ///text</b>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <b>Bold
                                    /// text</b>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}