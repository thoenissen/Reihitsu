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

    /// <summary>
    /// Verifies that the lines of an element behind a joined element whose start tag spans lines, with text in between,
    /// take the indentation of the later line of that start tag, because the end tag moves to that line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void ElementBehindTextAndAJoinedElementWhoseStartTagSpansLinesTakesTheLaidOutIndentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <note
                                 ///      type="tip">Only.
                                 /// </note> and <note>First.
                                 /// Second.</note>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <note
                                    ///      type="tip">Only.</note> and <note>
                                    ///      First.
                                    /// Second.
                                    ///      </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an inline element between a joined element whose start tag spans lines and the element behind it
    /// changes nothing: the later line of that start tag gives the indentation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void ElementBehindAnInlineElementAndAJoinedElementWhoseStartTagSpansLinesTakesTheLaidOutIndentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <note
                                 ///      type="tip">Only.
                                 /// </note><c>text</c><note>First.
                                 /// Second.</note>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <note
                                    ///      type="tip">Only.</note><c>text</c><note>
                                    ///      First.
                                    /// Second.
                                    ///      </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element separated from an element of one tag, which stands behind a joined element whose start
    /// tag spans lines, has its start tag, its first line, and its end tag in the same column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    [Requirement("FMT-DOC-020")]
    public void ElementSeparatedFromAOneTagElementBehindAJoinedStartTagThatSpansLinesIsIndentedAsItsStartTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <note
                                 ///      type="tip">Only.
                                 /// </note> text<br/><para>First.
                                 /// Second.</para>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <note
                                    ///      type="tip">Only.</note> text<br/>
                                    ///      <para>
                                    ///      First.
                                    /// Second.
                                    ///      </para>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the lines of an element behind a rebuilt element whose end tag spans lines take the indentation of
    /// the later line of that end tag, on which the element begins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void ElementBehindARebuiltElementWhoseEndTagSpansLinesTakesTheIndentationOfTheLaterLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <note>First.
                                 /// Second.</note
                                 ///      > and <note>Third.
                                 /// Fourth.</note>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <note>
                                    /// First.
                                    /// Second.
                                    /// </note
                                    ///      > and <note>
                                    ///      Third.
                                    /// Fourth.
                                    ///      </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the boundary: behind a joined element whose tags are on one line each, the line of its
    /// start tag gives the indentation, not the line on which its end tag was written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void ElementBehindAJoinedElementWithTagsOnOneLineTakesTheIndentationOfItsStartTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 ///   <note>Only.
                                 ///       </note> and <note>First.
                                 ///   Second.</note>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    ///   <note>Only.</note> and <note>
                                    ///   First.
                                    ///   Second.
                                    ///   </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the boundary: behind a rebuilt element whose start tag spans lines and whose end tag
    /// moves to a line of its own, that end tag gives the indentation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    public void ElementBehindARebuiltElementWhoseStartTagSpansLinesTakesTheIndentationOfTheMovedEndTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 ///   <note
                                 ///        type="tip">First.
                                 ///   Second.</note> and <note>Third.
                                 ///   Fourth.</note>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    ///   <note
                                    ///        type="tip">
                                    ///   First.
                                    ///   Second.
                                    ///   </note> and <note>
                                    ///   Third.
                                    ///   Fourth.
                                    ///   </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the boundary: an element directly behind a joined element whose start tag spans lines
    /// is separated from it and takes the indentation of the line on which that start tag begins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-019")]
    [Requirement("FMT-DOC-020")]
    public void ElementSeparatedFromAJoinedElementWhoseStartTagSpansLinesIsIndentedAsThatStartTag()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <remarks>
                                 /// <note
                                 ///      type="tip">Only.
                                 /// </note><note>First.
                                 /// Second.</note>
                                 /// </remarks>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// <note
                                    ///      type="tip">Only.</note>
                                    /// <note>
                                    /// First.
                                    /// Second.
                                    /// </note>
                                    /// </remarks>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that one run settles a chain of elements in which every element begins on the last line of a joined
    /// element whose start tag spans lines, so that the chain is laid out one element after the other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-004")]
    public void LongChainOfJoinedElementsWhoseStartTagsSpanLinesIsSettledInOneRun()
    {
        // Arrange
        const int followingElementCount = 16;
        const string followingInput = """
                                       and <note
                                          ///      type="tip">Only.
                                          /// </note>
                                      """;
        const string followingExpected = """
                                          and <note
                                             ///      type="tip">Only.</note>
                                         """;
        var input = $$"""
                      class C
                      {
                          /// <remarks>
                          /// <note
                          ///      type="tip">Only.
                          /// </note>{{string.Concat(Enumerable.Repeat(followingInput, followingElementCount))}}
                          /// </remarks>
                          int A;
                      }
                      """;
        var expected = $$"""
                         class C
                         {
                             /// <remarks>
                             /// <note
                             ///      type="tip">Only.</note>{{string.Concat(Enumerable.Repeat(followingExpected, followingElementCount))}}
                             /// </remarks>
                             int A;
                         }
                         """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}