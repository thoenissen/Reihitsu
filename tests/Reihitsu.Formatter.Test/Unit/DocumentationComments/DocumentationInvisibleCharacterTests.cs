using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for a <c>U+FEFF</c> or a <c>U+001A</c> beside the tags of an XML documentation element: the character is
/// content like a letter, while white space as Unicode defines it is none
/// </summary>
[TestClass]
public class DocumentationInvisibleCharacterTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that the character beside a start tag, alone in front of an end tag, and at the end of a content line stays as content:
    /// it takes a line of its own where the element has more content, stands between the tags where it is the only content, and only
    /// the whitespace behind it goes
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-011")]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    public void CharacterBesideATagIsContent(string character)
    {
        const string input = """
                             class C
                             {
                                 /// <remarks>¤
                                 /// Only line.
                                 /// </remarks>
                                 /// <example>One line.
                                 /// ¤</example>
                                 /// <value>¤
                                 /// </value>
                                 /// <returns>First line.¤···
                                 /// Second line.</returns>
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <remarks>
                                    /// ¤
                                    /// Only line.
                                    /// </remarks>
                                    /// <example>
                                    /// One line.
                                    /// ¤
                                    /// </example>
                                    /// <value>¤</value>
                                    /// <returns>
                                    /// First line.¤
                                    /// Second line.
                                    /// </returns>
                                    int _a;
                                }
                                """;

        AssertRuleResult(input.Replace('·', ' ').Replace("¤", character, StringComparison.Ordinal),
                         expected.Replace("¤", character, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that a no-break space at the end of the line of the start tag is no content
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-010")]
    public void NoBreakSpaceBehindTheStartTagIsNoContent()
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

        AssertRuleResult(input.Replace("¤", "\u00A0", StringComparison.Ordinal), expected);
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

    #endregion // Methods
}