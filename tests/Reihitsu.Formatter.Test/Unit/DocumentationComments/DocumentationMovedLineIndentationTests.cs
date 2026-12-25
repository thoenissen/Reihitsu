using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for the indentation behind the <c>///</c> separator of the lines that a rebuilt XML documentation
/// element gains
/// </summary>
[TestClass]
public class DocumentationMovedLineIndentationTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the end tag and a first content line that moves take the indentation of the
    /// start tag, and the other content lines keep theirs
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-011")]
    [Requirement("FMT-DOC-019")]
    public void MovedLinesOfListItemsTakeTheIndentationOfTheirStartTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 /// <list type="bullet">
                                 ///     <item>
                                 ///         First line.
                                 ///         Second line.</item>
                                 ///     <item>First line.
                                 ///     Second line.</item>
                                 ///     <item>First line.
                                 ///     Second line.
                                 ///     </item>
                                 /// </list>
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
                                    /// <list type="bullet">
                                    ///     <item>
                                    ///         First line.
                                    ///         Second line.
                                    ///     </item>
                                    ///     <item>
                                    ///     First line.
                                    ///     Second line.
                                    ///     </item>
                                    ///     <item>
                                    ///     First line.
                                    ///     Second line.
                                    ///     </item>
                                    /// </list>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: two start tags on one line, text in front of the start tag, and a start tag
    /// that spans lines all give the indentation of the line on which the start tag begins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-019")]
    public void IndentationIsThatOfTheLineOnWhichTheStartTagBegins()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 ///   <item><description>First line.
                                 ///   Second line.</description></item>
                                 ///   See <note>First line.
                                 ///   Second line.</note>
                                 ///   <note
                                 ///      type="tip">First line.
                                 ///   Second line.</note>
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
                                    ///   <item>
                                    ///   <description>
                                    ///   First line.
                                    ///   Second line.
                                    ///   </description>
                                    ///   </item>
                                    ///   See <note>
                                    ///   First line.
                                    ///   Second line.
                                    ///   </note>
                                    ///   <note
                                    ///      type="tip">
                                    ///   First line.
                                    ///   Second line.
                                    ///   </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an indented summary keeps its indentation on the lines it gains, and an end
    /// tag that is indented differently stays in an element that is not rebuilt
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-DOC-019")]
    public void IndentedSummaryIsRebuiltWithItsIndentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ///   <summary>Gets the value.</summary>
                                 ///   <remarks>
                                 ///   First line.
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    ///   <summary>
                                    ///   Gets the value.
                                    ///   </summary>
                                    ///   <remarks>
                                    ///   First line.
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that white space between the start tag and the content beside it does not count as indentation of the
    /// moved line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void WhiteSpaceBehindTheStartTagIsNotIndentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ///   <note>    First line.
                                 ///   Second line.</note>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    ///   <note>
                                    ///   First line.
                                    ///   Second line.
                                    ///   </note>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indented summary without content gets the same empty line as one that is not indented, because no
    /// content moves, and that its end tag is indented
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-019")]
    public void EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ///   <summary></summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    ///   <summary>
                                    /// 
                                    ///   </summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the boundary: an indented element that is joined onto one line takes no indentation in
    /// front of its end tag
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-019")]
    public void IndentedElementIsJoinedBehindItsStartTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ///   <note>Only line.
                                 ///   </note>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    ///   <note>Only line.</note>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a tab directly behind the exterior is the separator and not indentation, and that a tab behind the
    /// separating space is indentation that the moved lines take
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-005")]
    [Requirement("FMT-DOC-019")]
    public void TabCountsAsIndentationOnlyBehindTheSeparator()
    {
        // Arrange
        const string input = "class C\n{\n    ///\t<note>\n    ///\tFirst.\n    ///\tSecond.</note>\n    /// \t<note>First.\n    /// \tSecond.</note>\n    int A;\n}";
        const string expected = "class C\n{\n    /// <note>\n    /// First.\n    /// Second.\n    /// </note>\n    /// \t<note>\n    /// \tFirst.\n    /// \tSecond.\n    /// \t</note>\n    int A;\n}";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the lines of an element whose start tag stands on a line that an end tag moves to
    /// take the indentation which that line has once it is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void LineThatAnEndTagMovesToIsReadAsItIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks>
                                 ///   <note>
                                 ///       First line.
                                 ///       Second line.</note> and <note>First line.
                                 ///       Second line.</note>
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
                                    ///   <note>
                                    ///       First line.
                                    ///       Second line.
                                    ///   </note> and <note>
                                    ///   First line.
                                    ///       Second line.
                                    ///   </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}