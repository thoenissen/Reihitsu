using System.Collections.Generic;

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
    #region Properties

    /// <summary>
    /// The name of every inline element FMT-DOC-017 lists
    /// </summary>
    public static IEnumerable<string> InlineElementNames => [
                                                                "a",
                                                                "b",
                                                                "c",
                                                                "em",
                                                                "i",
                                                                "paramref",
                                                                "see",
                                                                "strong",
                                                                "tt",
                                                                "typeparamref",
                                                                "u"
                                                            ];

    #endregion // Properties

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
    /// Verifies the specification example: an inline element at the top level, and with its end tag behind its last
    /// line, is left unchanged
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
                                 /// <em>
                                 /// First line.
                                 /// Second line.</em>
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
    /// Verifies that each name of an inline element keeps an element as written in every half-wrapped shape
    /// </summary>
    /// <param name="name">The name of the element</param>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [DynamicData(nameof(InlineElementNames))]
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

    /// <summary>
    /// Verifies that the name of an inline element in another casing is another name, so the element is laid out in every
    /// half-wrapped shape
    /// </summary>
    /// <param name="name">The name of the element</param>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [DataRow("B")]
    [DataRow("SEE")]
    [DataRow("TypeParamRef")]
    public void InlineElementNameInAnotherCasingIsLaidOut(string name)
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
        const string expected = """
                                class C
                                {
                                    /// <name>
                                    /// First
                                    /// second
                                    /// </name>
                                    /// <name>
                                    /// First
                                    /// second
                                    /// </name>
                                    /// <name>Only</name>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input.Replace("name>", $"{name}>"), expected.Replace("name>", $"{name}>"));
    }

    /// <summary>
    /// Verifies the specification example: tags in another casing are laid out where they span lines, in running text and at
    /// the top level, start their own line behind an element that spans lines, and stay on one line where they are written on
    /// one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    public void TagsInAnotherCasingAreLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// Text <B>bold
                                 /// still bold</B> and <B>short</B>.
                                 /// <para>First line.
                                 /// Second line.</para><SEE cref="C"/>
                                 /// </remarks>
                                 /// <EM>Top
                                 /// level</EM>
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
                                    /// Text <B>
                                    /// bold
                                    /// still bold
                                    /// </B> and <B>short</B>.
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <SEE cref="C"/>
                                    /// </remarks>
                                    /// <EM>
                                    /// Top
                                    /// level
                                    /// </EM>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element in a default XML namespace is no inline element, while an empty default
    /// namespace and a declared prefix that the element does not use change nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("SHARED-DOC-023")]
    public void ElementInADefaultNamespaceIsNoInlineElement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks xmlns="urn:x">
                                 /// Text <b>bold
                                 /// still bold</b>
                                 /// </remarks>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks xmlns="">
                                 /// Text <b>bold
                                 /// still bold</b>
                                 /// </remarks>
                                 int B;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks xmlns:x="urn:x">
                                 /// Text <b>bold
                                 /// still bold</b>
                                 /// </remarks>
                                 int D;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks xmlns="urn:x">
                                    /// Text <b>
                                    /// bold
                                    /// still bold
                                    /// </b>
                                    /// </remarks>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks xmlns="">
                                    /// Text <b>bold
                                    /// still bold</b>
                                    /// </remarks>
                                    int B;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks xmlns:x="urn:x">
                                    /// Text <b>bold
                                    /// still bold</b>
                                    /// </remarks>
                                    int D;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a default namespace declared on an inline element itself counts, on one with an end tag as well as on
    /// one that consists of one tag, while an empty one does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    [Requirement("SHARED-DOC-023")]
    public void NamespaceDeclaredOnTheElementItselfCounts()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <b xmlns="urn:x">Bold
                                 /// text</b>
                                 int A;

                                 /// <b xmlns="">Bold
                                 /// text</b>
                                 int B;

                                 /// <remarks>
                                 /// <para>First line.
                                 /// Second line.</para><see cref="C" xmlns="urn:x"/>
                                 /// </remarks>
                                 int D;

                                 /// <remarks>
                                 /// <para>First line.
                                 /// Second line.</para><see cref="C" xmlns=""/>
                                 /// </remarks>
                                 int E;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <b xmlns="urn:x">
                                    /// Bold
                                    /// text
                                    /// </b>
                                    int A;

                                    /// <b xmlns="">Bold
                                    /// text</b>
                                    int B;

                                    /// <remarks>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <see cref="C" xmlns="urn:x"/>
                                    /// </remarks>
                                    int D;

                                    /// <remarks>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para><see cref="C" xmlns=""/>
                                    /// </remarks>
                                    int E;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that inline and code elements with an empty default namespace inside an element in a namespace are
    /// recognized: the inline element and the sample keep their line breaks, and the code element stays on the line of the
    /// inline element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-018")]
    [Requirement("SHARED-DOC-023")]
    public void EmptyDefaultNamespaceInsideANamespaceRestoresInlineAndCodeElements()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <custom xmlns="urn:x"><b xmlns="">Bold
                                 /// text</b><code xmlns=""><T>a
                                 /// b</T></code></custom>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <custom xmlns="urn:x">
                                    /// <b xmlns="">Bold
                                    /// text</b><code xmlns="">
                                    /// <T>a
                                    /// b</T>
                                    /// </code>
                                    /// </custom>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that elements that consist of one tag in another casing are separated from the elements that span lines
    /// beside them, and not from the one on one line, and that one nested in an element of its name is laid out as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    public void TagsInAnotherCasingCountLikeEveryOtherElement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>Text<SEE cref="C"/><para>x
                                 /// y</para><SEE/><para>z</para></remarks>
                                 int A;

                                 /// <B><B>a
                                 /// b</B></B>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// Text<SEE cref="C"/>
                                    /// <para>
                                    /// x
                                    /// y
                                    /// </para>
                                    /// <SEE/><para>z</para>
                                    /// </remarks>
                                    int A;

                                    /// <B>
                                    /// <B>
                                    /// a
                                    /// b
                                    /// </B>
                                    /// </B>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}