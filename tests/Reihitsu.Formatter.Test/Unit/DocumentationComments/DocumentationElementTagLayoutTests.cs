using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for the lines on which the tags of an XML documentation element stand: an end tag behind the last
/// content line, start tags that span lines, and the empty lines a rebuilt element loses
/// </summary>
[TestClass]
public class DocumentationElementTagLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a summary is measured from the line on which its start tag ends, so content
    /// and end tag beside the end of a start tag that spans lines are moved off that line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    public void SummaryBehindAStartTagThatSpansLinesGetsItsThreeLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary
                                 /// xml:lang="en"
                                 /// >Gets the value.</summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary
                                    /// xml:lang="en"
                                    /// >
                                    /// Gets the value.
                                    /// </summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a summary without content whose start tag spans lines gets three lines, as it does behind a start
    /// tag on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    public void EmptySummaryBehindAStartTagThatSpansLinesGetsItsThreeLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary
                                 /// xml:lang="en"></summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary
                                    /// xml:lang="en">
                                    /// 
                                    /// </summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: content beside the end of a start tag that spans lines is laid out as behind a
    /// start tag on one line, and content and end tag that both stand there stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    public void ContentBesideTheEndOfAStartTagThatSpansLinesIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs.
                                 /// </summary>
                                 /// <param
                                 /// name="a">First line.
                                 /// Second line.
                                 /// </param>
                                 /// <param
                                 /// name="b">Only line.
                                 /// </param>
                                 /// <param
                                 /// name="c">Only line.</param>
                                 void M(int a, int b, int c)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs.
                                    /// </summary>
                                    /// <param
                                    /// name="a">
                                    /// First line.
                                    /// Second line.
                                    /// </param>
                                    /// <param
                                    /// name="b">Only line.</param>
                                    /// <param
                                    /// name="c">Only line.</param>
                                    void M(int a, int b, int c)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a summary and another element whose content and end tag have lines of their own below a start tag
    /// that spans lines are left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-010")]
    public void BlockFormBelowAStartTagThatSpansLinesIsLeftAlone()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary
                                 /// xml:lang="en">
                                 /// Gets the value.
                                 /// </summary>
                                 /// <note
                                 /// type="tip">
                                 /// Only line.
                                 /// </note>
                                 int A;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an element whose tags have lines of their own is left unchanged when its first and last content
    /// lines are empty and when its end tag is indented differently from its start tag
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-010")]
    public void ElementWithTagsOnTheirOwnLinesIsLeftAloneWhateverItsEdges()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 ///
                                 /// Only line.
                                 ///
                                 /// </remarks>
                                 /// <example>
                                 /// First line.
                                 /// Second line.
                                 ///   </example>
                                 int A;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: an element whose end tag moves loses its empty first line, and one whose end
    /// tag already has a line of its own keeps it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-016")]
    public void EmptyFirstLineGoesOnlyWhenTheElementIsRebuilt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 ///
                                 /// First line.
                                 /// Second line.</remarks>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 ///
                                 /// First line.
                                 /// Second line.
                                 /// </remarks>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    /// First line.
                                    /// Second line.
                                    /// </remarks>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    ///
                                    /// First line.
                                    /// Second line.
                                    /// </remarks>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element whose end tag moves loses every empty line in front of its first content line and keeps
    /// the one between two content lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    public void EveryEmptyFirstLineGoesAndAnInteriorOneStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 ///
                                 ///
                                 /// First line.
                                 ///
                                 /// Second line.</remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// First line.
                                    ///
                                    /// Second line.
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a code element of which a tag moves loses the empty lines at the edges of its
    /// sample, and one whose tags already have lines of their own keeps them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-018")]
    public void EmptyLinesAtTheEdgeOfACodeSampleGoOnlyWhenTheElementIsRebuilt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <code>
                                 ///
                                 /// if (x)
                                 ///     M();</code>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <code>if (x)
                                 ///     M();
                                 ///
                                 /// </code>
                                 int B;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <code>
                                 ///
                                 /// if (x)
                                 ///     M();
                                 ///
                                 /// </code>
                                 int D;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <code>
                                    /// if (x)
                                    ///     M();
                                    /// </code>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <code>
                                    /// if (x)
                                    ///     M();
                                    /// </code>
                                    int B;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <code>
                                    ///
                                    /// if (x)
                                    ///     M();
                                    ///
                                    /// </code>
                                    int D;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: text in front of the start tag and behind the end tag of a rebuilt element
    /// stays on the line of that tag
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    public void TextBesideTheTagsStaysOnTheLineOfItsTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// See <note>First line.
                                 /// Second line.</note> and more.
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
                                    /// See <note>
                                    /// First line.
                                    /// Second line.
                                    /// </note> and more.
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the end tag behind the last content line of a top-level and of a nested
    /// element moves onto a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    public void EndTagBehindTheLastOfSeveralContentLinesStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// First line.
                                 /// Second line.</summary>
                                 /// <remarks>
                                 /// <para>
                                 /// First line.
                                 /// Second line.</para>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// First line.
                                    /// Second line.
                                    /// </summary>
                                    /// <remarks>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element with one content line below its start tag gets its end tag moved,
    /// and one with its content line beside the start tag is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-016")]
    public void OneContentLineBelowTheStartTagKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// Only line.</remarks>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>Only line.
                                 /// </remarks>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    /// Only line.
                                    /// </remarks>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>Only line.</remarks>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a nested element and an inline element that end on the line of the end tag are
    /// the last content of the element around them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    [Requirement("FMT-DOC-017")]
    public void NodeThatEndsBesideTheEndTagIsTheLastContent()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <para>
                                 /// First line.
                                 /// Second line.</para></remarks>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// Text <b>bold
                                 /// still bold</b></remarks>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// </remarks>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    /// Text <b>bold
                                    /// still bold</b>
                                    /// </remarks>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the line on which the start tag ends decides whether the end tag stands behind
    /// the last content line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-016")]
    public void EndTagBehindContentOfAStartTagThatSpansLinesMoves()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs.
                                 /// </summary>
                                 /// <param
                                 /// name="x">First line.
                                 /// Second line.</param>
                                 /// <param
                                 /// name="y">Only line.</param>
                                 void M(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs.
                                    /// </summary>
                                    /// <param
                                    /// name="x">
                                    /// First line.
                                    /// Second line.
                                    /// </param>
                                    /// <param
                                    /// name="y">Only line.</param>
                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the end tag behind a CDATA section that spans lines moves, and that the text of the section and its
    /// indentation stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    public void CDataSectionIsTheLastContentOfACodeElement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <code>
                                 /// <![CDATA[
                                 /// if (x)
                                 ///     M();
                                 /// ]]></code>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <code>
                                    /// <![CDATA[
                                    /// if (x)
                                    ///     M();
                                    /// ]]>
                                    /// </code>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an XML comment, a processing instruction, and an empty element that span lines count with the line
    /// on which they end
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    public void OtherNodesThatSpanLinesAreTheLastContent()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// Text <!-- a
                                 /// b --></remarks>
                                 /// <returns>
                                 /// <?pi a
                                 /// b?></returns>
                                 /// <value>
                                 /// See <see
                                 /// cref="C"/></value>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// Text <!-- a
                                    /// b -->
                                    /// </remarks>
                                    /// <returns>
                                    /// <?pi a
                                    /// b?>
                                    /// </returns>
                                    /// <value>
                                    /// See <see
                                    /// cref="C"/>
                                    /// </value>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every end tag behind the last content of the items of a list moves, whether the last content of the
    /// item is an element on one line or one that is laid out itself
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-016")]
    public void SeveralEndTagsBehindOneContentLineEachStartTheirOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <list type="bullet">
                                 /// <item><description>First line.
                                 /// Second line.</description></item>
                                 /// <item><term>A</term>
                                 /// <description>B</description></item>
                                 /// </list>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <list type="bullet">
                                    /// <item>
                                    /// <description>
                                    /// First line.
                                    /// Second line.
                                    /// </description>
                                    /// </item>
                                    /// <item>
                                    /// <term>A</term>
                                    /// <description>B</description>
                                    /// </item>
                                    /// </list>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element whose start tag stands behind the end tag of another one starts its own line, while both
    /// are laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    [Requirement("FMT-DOC-020")]
    public void ElementThatStartsBehindAMovedEndTagStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// First line.
                                 /// Second line.</remarks><param name="x">A
                                 /// B</param>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// First line.
                                    /// Second line.
                                    /// </remarks>
                                    /// <param name="x">
                                    /// A
                                    /// B
                                    /// </param>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end tag behind the last content line and white space moves, because white space is no content
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    public void WhiteSpaceBetweenTheLastContentAndTheEndTagIsNoContent()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// First line.
                                 /// Second line.  </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// First line.
                                    /// Second line.
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that three slashes directly behind a start tag, which are text and not the start of a documentation line, are
    /// kept in every form a rebuilt element takes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    public void SlashesBehindTheStartTagAreContent()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>/// Total</summary>
                                 /// <remarks>/// First line.
                                 /// Second line.
                                 /// </remarks>
                                 /// <example>///Only line.
                                 /// </example>
                                 /// <note
                                 /// type="tip">/// First line.
                                 /// Second line.</note>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// /// Total
                                    /// </summary>
                                    /// <remarks>
                                    /// /// First line.
                                    /// Second line.
                                    /// </remarks>
                                    /// <example>///Only line.</example>
                                    /// <note
                                    /// type="tip">
                                    /// /// First line.
                                    /// Second line.
                                    /// </note>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that three slashes directly behind a start tag are kept in a comment that starts in the first column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    public void SlashesBehindTheStartTagOfACommentWithoutIndentationAreContent()
    {
        // Arrange
        const string input = """
                             /// <remarks>/// First line.
                             /// Second line.
                             /// </remarks>
                             class C
                             {
                                 int A;
                             }
                             """;
        const string expected = """
                                /// <remarks>
                                /// /// First line.
                                /// Second line.
                                /// </remarks>
                                class C
                                {
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}