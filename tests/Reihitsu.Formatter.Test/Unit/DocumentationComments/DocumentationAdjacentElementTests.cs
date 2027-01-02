using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for an XML documentation element that starts directly behind another one: which elements start a
/// line of their own, which stay together, and the indentation of the new line
/// </summary>
[TestClass]
public class DocumentationAdjacentElementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a list item behind the end tag of another one starts its own line when both span
    /// lines, and a term and its description on one line each stay together
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    [Requirement("FMT-DOC-020")]
    public void ListItemBehindAnEndTagStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <list type="bullet">
                                 ///   <item>
                                 ///     First.
                                 ///     Second.</item><item>Third.
                                 ///     Fourth.</item>
                                 ///   <item><term>Name</term><description>Text.</description></item>
                                 /// </list>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <list type="bullet">
                                    ///   <item>
                                    ///     First.
                                    ///     Second.
                                    ///   </item>
                                    ///   <item>
                                    ///   Third.
                                    ///     Fourth.
                                    ///   </item>
                                    ///   <item><term>Name</term><description>Text.</description></item>
                                    /// </list>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a top-level element starts its own line when only the one in front of it spans
    /// lines, also when that one is a summary that spans lines only once it is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-020")]
    public void TopLevelElementBehindOneThatSpansLinesStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Runs.
                                 /// </summary><param name="a">The value.</param>
                                 /// <param name="b">First line.
                                 /// Second line.</param> <returns>The result.</returns>
                                 int M(int a, int b)
                                 {
                                     return a + b;
                                 }

                                 /// <summary>Total</summary><remarks>Remarks</remarks><example>Example</example>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs.
                                    /// </summary>
                                    /// <param name="a">The value.</param>
                                    /// <param name="b">
                                    /// First line.
                                    /// Second line.
                                    /// </param>
                                    /// <returns>The result.</returns>
                                    int M(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    /// <summary>
                                    /// Total
                                    /// </summary>
                                    /// <remarks>Remarks</remarks><example>Example</example>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element that spans lines behind one that does not starts its own line, also
    /// when only its start tag spans lines, and the elements on one line each stay together
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-020")]
    public void OnlyTheElementThatSpansLinesIsSeparatedFromItsNeighbors()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <list type="table">
                                 ///   <item><term>Name</term><description>First line.
                                 ///   Second line.</description></item>
                                 /// </list>
                                 /// <remarks>
                                 /// <para>One</para><para>Two</para><note
                                 /// type="tip">Three</note><para>Four</para><para>Five</para>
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
                                    /// <list type="table">
                                    ///   <item>
                                    ///   <term>Name</term>
                                    ///   <description>
                                    ///   First line.
                                    ///   Second line.
                                    ///   </description>
                                    ///   </item>
                                    /// </list>
                                    /// <remarks>
                                    /// <para>One</para><para>Two</para>
                                    /// <note
                                    /// type="tip">Three</note>
                                    /// <para>Four</para><para>Five</para>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element that is collapsed onto one line, in front or behind, stays beside its
    /// neighbor, and an element behind one in block form starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-020")]
    public void ElementCollapsedOntoOneLineStaysBesideItsNeighbor()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <term>Name
                                 /// </term><description>Text.</description>
                                 /// <term>Name</term><description>Text.
                                 /// </description>
                                 /// <term>
                                 /// Name
                                 /// </term><description>Text.</description>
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
                                    /// <term>Name</term><description>Text.</description>
                                    /// <term>Name</term><description>Text.</description>
                                    /// <term>
                                    /// Name
                                    /// </term>
                                    /// <description>Text.</description>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element that consists of one tag counts like every other one, in front and
    /// behind
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-020")]
    public void ElementThatConsistsOfOneTagCountsLikeEveryOther()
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
                                 /// Second line.
                                 /// </para><br/>
                                 /// <hr/><para>
                                 /// First line.
                                 /// Second line.
                                 /// </para>
                                 /// <include file="a.xml"
                                 /// path="b"/><para>Text.</para>
                                 /// <hr/><para>Text.</para><br/>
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
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <br/>
                                    /// <hr/>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <include file="a.xml"
                                    /// path="b"/>
                                    /// <para>Text.</para>
                                    /// <hr/><para>Text.</para><br/>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element behind an inline element stays on its line, whichever of the two spans
    /// lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    public void ElementBehindAnInlineElementStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <b>Note</b><para>First line.
                                 /// Second line.</para>
                                 /// <b>Bold
                                 /// text</b><para>Third line.</para>
                                 /// <see cref="C"/><para>First line.
                                 /// Second line.</para>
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
                                    /// <b>Note</b><para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <b>Bold
                                    /// text</b><para>Third line.</para>
                                    /// <see cref="C"/><para>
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
    /// Verifies the specification example: two elements nested in an inline element are separated, and the tags of the inline
    /// element stay where they are
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    public void ElementsNestedInAnInlineElementAreSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <i><para>First line.
                                 /// Second line.</para><para>Third line.</para></i>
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
                                    /// <i><para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <para>Third line.</para></i>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a moved element takes the indentation of the line on which the element in front of
    /// it begins, not of the line on which that element ends
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    [Requirement("FMT-DOC-020")]
    public void MovedElementIsIndentedAsTheStartTagInFrontOfIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <list type="bullet">
                                 ///   <item>
                                 ///     First line.
                                 ///     </item><item>
                                 ///     Second line.
                                 ///   </item>
                                 /// </list>
                                 /// <remarks>
                                 ///   <note
                                 ///       type="tip">Text.</note><para>Text.</para>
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
                                    /// <list type="bullet">
                                    ///   <item>
                                    ///     First line.
                                    ///     </item>
                                    ///   <item>
                                    ///     Second line.
                                    ///   </item>
                                    /// </list>
                                    /// <remarks>
                                    ///   <note
                                    ///       type="tip">Text.</note>
                                    ///   <para>Text.</para>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: text or an XML comment between two elements keeps them on one line, an inline
    /// element stays behind another element, and elements inside a code element stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-018")]
    [Requirement("FMT-DOC-020")]
    public void TextCommentInlineElementAndCodeKeepTheElementOnItsLine()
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
                                 /// Second line.
                                 /// </para> and <para>Third line.</para>
                                 /// <para>
                                 /// First line.
                                 /// Second line.
                                 /// </para><!-- c --><para>Third line.</para>
                                 /// <para>
                                 /// First line.
                                 /// Second line.
                                 /// </para><c>x</c>
                                 /// <code>
                                 /// <Text>
                                 /// Hello
                                 /// </Text><Text>World</Text>
                                 /// </code>
                                 /// </remarks>
                                 int A;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a character reference that stands for white space, a CDATA section, and a processing instruction between
    /// two elements keep the second one on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-020")]
    public void CharacterReferenceCDataSectionAndProcessingInstructionKeepTheElementOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <para>
                                 /// First line.
                                 /// Second line.
                                 /// </para>&#32;<para>Third line.</para>
                                 /// <para>
                                 /// First line.
                                 /// Second line.
                                 /// </para><![CDATA[x]]><para>Third line.</para>
                                 /// <para>
                                 /// First line.
                                 /// Second line.
                                 /// </para><?x y?><para>Third line.</para>
                                 /// </remarks>
                                 int A;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a summary written on one line behind another element starts its own line in the same run in which it
    /// gets its three lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-020")]
    public void SummaryThatGetsItsThreeLinesStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>Text.</remarks><summary>Total</summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>Text.</remarks>
                                    /// <summary>
                                    /// Total
                                    /// </summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that of three indented elements on one line, of which only the middle one spans lines, the second and the
    /// third start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    [Requirement("FMT-DOC-020")]
    public void ElementsInFrontOfAndBehindTheOneThatSpansLinesAreSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <list type="bullet">
                                 ///   <item>One.</item><item>Two.
                                 ///     Three.</item><item>Four.</item>
                                 /// </list>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <list type="bullet">
                                    ///   <item>One.</item>
                                    ///   <item>
                                    ///   Two.
                                    ///     Three.
                                    ///   </item>
                                    ///   <item>Four.</item>
                                    /// </list>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that text behind a moved element stays on the line on which that element ends, behind an element that
    /// consists of one tag and behind an end tag that moves
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-020")]
    public void TextBehindAMovedElementStaysBehindIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <para>
                                 /// First line.
                                 /// Second line.
                                 /// </para><br/>More text.
                                 /// <para>Third line.</para><para>First line.
                                 /// Second line.</para> and more.
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// <br/>More text.
                                    /// <para>Third line.</para>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para> and more.
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element behind one whose start tag stands behind text takes the indentation of that line, for which
    /// the text does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    [Requirement("FMT-DOC-020")]
    public void TextInFrontOfThePrecedingStartTagIsNoIndentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 ///   Text <para>First line.
                                 ///       Second line.</para><para>Third line.</para>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    ///   Text <para>
                                    ///   First line.
                                    ///       Second line.
                                    ///   </para>
                                    ///   <para>Third line.</para>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element behind a code element and one behind an element whose name is that of an inline element with
    /// a prefix start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-018")]
    [Requirement("FMT-DOC-020")]
    public void CodeElementAndPrefixedElementCountLikeEveryOther()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <code>
                                 /// M();
                                 /// N();
                                 /// </code><para>Text.</para>
                                 /// <x:b xmlns:x="urn:x">First line.
                                 /// Second line.</x:b><para>Text.</para>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <code>
                                    /// M();
                                    /// N();
                                    /// </code>
                                    /// <para>Text.</para>
                                    /// <x:b xmlns:x="urn:x">
                                    /// First line.
                                    /// Second line.
                                    /// </x:b>
                                    /// <para>Text.</para>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that all spaces and tabs between the two elements are removed when the second one starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-020")]
    public void SpacesAndTabsInFrontOfTheMovedElementAreRemoved()
    {
        // Arrange
        const string input = "class C\n{\n    /// <remarks>\n    /// <para>\n    /// First line.\n    /// Second line.\n    /// </para> \t  <para>Third line.</para>\n    /// </remarks>\n    int A;\n}";
        const string expected = "class C\n{\n    /// <remarks>\n    /// <para>\n    /// First line.\n    /// Second line.\n    /// </para>\n    /// <para>Third line.</para>\n    /// </remarks>\n    int A;\n}";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line of a moved element does not repeat the byte order mark in front of the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-020")]
    public void NewLineDoesNotRepeatAByteOrderMark()
    {
        // Arrange
        const string input = "\uFEFF/// <summary>S</summary><remarks>R</remarks>\nclass C\n{\n    int A;\n}";
        const string expected = "\uFEFF/// <summary>\n/// S\n/// </summary>\n/// <remarks>R</remarks>\nclass C\n{\n    int A;\n}";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the elements of a documentation comment that moves from behind code are separated in the same run,
    /// without the code on the new line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-DOC-020")]
    public void ElementsOfACommentMovedFromBehindCodeAreSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int B; /// <remarks>Text.</remarks><summary>Total</summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int B;

                                    /// <remarks>Text.</remarks>
                                    /// <summary>
                                    /// Total
                                    /// </summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no element moves in a comment with an element without an end tag, in a delimited comment, and in a
    /// comment behind code that documents nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-012")]
    [Requirement("FMT-DOC-013")]
    [Requirement("FMT-DOC-020")]
    public void ElementsOfCommentsLeftAsWrittenStayOnTheirLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// First line.
                                 /// Second line.
                                 /// </remarks><example>Text.</example><param name="x">
                                 int A;

                                 /**
                                  * <remarks>
                                  * First line.
                                  * Second line.
                                  * </remarks><example>Text.</example>
                                  */
                                 int B;

                                 int D; /// <remarks>
                                        /// First line.
                                        /// Second line.
                                        /// </remarks><example>Text.</example>
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: an element stays behind a one-line summary in another casing, and one that spans
    /// lines starts its own line behind an inline tag in another casing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    public void ElementBehindATagInAnotherCasingIsSeparatedLikeEveryOther()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <Summary>Total</Summary><remarks>Remarks</remarks>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <B>Note</B><para>First line.
                                 /// Second line.</para>
                                 /// </remarks>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <Summary>Total</Summary><remarks>Remarks</remarks>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks>
                                    /// <B>Note</B>
                                    /// <para>
                                    /// First line.
                                    /// Second line.
                                    /// </para>
                                    /// </remarks>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}