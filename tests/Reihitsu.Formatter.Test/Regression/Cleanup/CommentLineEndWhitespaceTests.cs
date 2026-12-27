using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Cleanup;

/// <summary>
/// Tests for the whitespace at the end of a line of a comment, for every kind of comment and every place a line of it can end. In every
/// fixture, <c>·</c> marks a space and <c>→</c> a tab, so the whitespace at the end of a line is visible in the test source
/// </summary>
[TestClass]
public class CommentLineEndWhitespaceTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// Name under which the pipeline observer reports the cleanup phase
    /// </summary>
    private const string CleanupPhaseName = "CleanupPhase";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the spec example: every kind of comment loses the whitespace at the end of each of its lines, a whitespace-only line
    /// of a block comment becomes an empty line, a <c>///</c> line without content becomes a bare <c>///</c>, and the whitespace in
    /// front of a closing <c>*/</c> stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-DOC-006")]
    public void WhitespaceAtTheEndOfEveryLineOfEveryKindOfCommentIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 // one···
                                 int _a; // two···

                                 /* three···
                             ···
                                    four   */
                                 int _b;

                                 /// <summary>
                                 /// Five···
                                 ///·
                                 /// <code>
                                 /// M();···
                                 /// </code>
                                 /// </summary>
                                 int _c;

                                 /**
                                  * <summary>Six</summary>···
                                  */
                                 int _d;

                                 /// <summary>Seven···
                                 int _e;

                                 void M()
                                 {
                                     /// eight···
                                     M();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // one
                                    int _a; // two

                                    /* three

                                       four   */
                                    int _b;

                                    /// <summary>
                                    /// Five
                                    ///
                                    /// <code>
                                    /// M();
                                    /// </code>
                                    /// </summary>
                                    int _c;

                                    /**
                                     * <summary>Six</summary>
                                     */
                                    int _d;

                                    /// <summary>Seven
                                    int _e;

                                    void M()
                                    {
                                        /// eight
                                        M();
                                    }
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that the lines of a documentation comment lose the whitespace at their end also where the compiler reads documentation
    /// comments as ordinary ones
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceIsRemovedWhereDocumentationCommentsAreReadAsOrdinaryOnes()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// One···
                                 ///·
                                 /// Two   three···
                                 /// </summary>
                                 int _a;

                                 /**
                                  * <summary>Four</summary>···
                                  */
                                 int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// One
                                    ///
                                    /// Two   three
                                    /// </summary>
                                    int _a;

                                    /**
                                     * <summary>Four</summary>
                                     */
                                    int _b;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected), CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies the spec example: a run of spaces inside a line of a comment and inside a literal stays, and so do the spaces at the
    /// end of a line inside a literal, while the spaces at the end of a line of a comment are removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceInsideALineOfACommentStaysAndWhitespaceAtItsEndIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 // a   b···
                                 /* c   d···
                                    e   f */
                                 string s = "g   h";
                                 string t = @"i   j···
                             k";
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // a   b
                                    /* c   d
                                       e   f */
                                    string s = "g   h";
                                    string t = @"i   j···
                                k";
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a <c>///</c> line is removed wherever in the XML the line ends: behind a start tag,
    /// inside a start tag, inside an attribute value, inside a CDATA section, inside an XML comment, inside the type arguments of a
    /// reference, and inside and behind an end tag
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceIsRemovedWhereverInTheXmlADocumentationLineEnds()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>···
                                 /// See <see cref="C"···
                                 /// /> and <c a="x···
                                 /// y">z</c>···
                                 /// <![CDATA[ q···
                                 /// r ]]>···
                                 /// <!-- n···
                                 /// o -->···
                                 /// <see cref="G{T,···
                                 /// U}"/>···
                                 /// </summary···
                                 /// >···
                                 int _a;
                             }

                             class G<T, U>;
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// See <see cref="C"
                                    /// /> and <c a="x
                                    /// y">z</c>
                                    /// <![CDATA[ q
                                    /// r ]]>
                                    /// <!-- n
                                    /// o -->
                                    /// <see cref="G{T,
                                    /// U}"/>
                                    /// </summary
                                    /// >
                                    int _a;
                                }

                                class G<T, U>;
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that every line of a delimited documentation comment loses the whitespace at its end, the first line, a
    /// whitespace-only line, and the line of its closing <c>*/</c> included
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceAtTheEndOfEveryLineOfADelimitedDocumentationCommentIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 /**···
                                  * <summary>···
                             ···
                                  * One   two···
                                  * </summary>···
                                  */···
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /**
                                     * <summary>

                                     * One   two
                                     * </summary>
                                     */
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that a block comment above a member, behind code, and between two tokens loses the whitespace at the end of each of its
    /// lines, tabs included, and keeps the whitespace in front of its closing <c>*/</c>, also where the <c>*/</c> stands on a line of
    /// its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceAtTheEndOfABlockCommentsLinesIsRemovedWhereverTheCommentStands()
    {
        const string input = """
                             class C
                             {
                                 /*···
                             →
                                  * one→·
                                  ···*/
                                 int _a; /* two···
                                            three··· */

                                 void M()
                                 {
                                     M(1, /* four···
                                           five */
                                       2);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /*

                                     * one
                                     ···*/
                                    int _a; /* two
                                               three··· */

                                    void M()
                                    {
                                        M(1, /* four
                                              five */
                                          2);
                                    }
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that a comment without text and one that starts with four slashes lose the whitespace at the end of their line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceBehindTheSlashesOfACommentWithoutTextIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 //···
                                 int _a;

                                 int _b; //→

                                 ////···
                                 int _c;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    //
                                    int _a;

                                    int _b; //

                                    ////
                                    int _c;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that every character Unicode defines as white space is removed at the end of a line of every kind of comment, directly
    /// behind a word and behind a space
    /// </summary>
    /// <param name="whitespace">The code point of the whitespace character</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [DataRow(0x0009, DisplayName = "Tab")]
    [DataRow(0x000B, DisplayName = "Vertical tab")]
    [DataRow(0x000C, DisplayName = "Form feed")]
    [DataRow(0x00A0, DisplayName = "No-break space")]
    [DataRow(0x3000, DisplayName = "Ideographic space")]
    public void EveryWhitespaceCharacterAtTheEndOfACommentLineIsRemoved(int whitespace)
    {
        const string template = "class C\n{\n    // one¤\n    int _a; // two¤\n\n    /* three¤\n       four */\n    int _b;\n\n    /// <summary>\n    /// five¤\n    /// </summary>¤\n    int _c;\n\n    /** <summary>six¤\n     * </summary> */\n    int _d;\n}";
        var expected = template.Replace("¤", string.Empty, StringComparison.Ordinal);

        AssertRuleResult(template.Replace("¤", $"{(char)whitespace}", StringComparison.Ordinal), expected);
        AssertRuleResult(template.Replace("¤", $" {(char)whitespace}", StringComparison.Ordinal), expected);
    }

    /// <summary>
    /// Verifies the spec example's prose: a <c>U+FEFF</c> or a <c>U+001A</c> is text of a comment like a letter, so it stays at the end
    /// of a line of every kind of comment with the whitespace in front of it, also alone on its line, while the whitespace behind it
    /// goes. Behind a closing <c>*/</c> the character is no part of the comment and is removed
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-CLEAN-012")]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    public void InvisibleCharacterAtTheEndOfACommentLineStays(string character)
    {
        const string input = "class C\n{\n    // one   ¤\n    int _a; // two¤   \n\n    /* three¤\n¤\n       four */\n    int _b; /* c */¤\n\n    /// <summary>\n    /// five¤\n    /// </summary>\n    int _c;\n\n    /** <summary>six¤\n     * </summary> */\n    int _d;\n}\n\n// end¤\n";
        const string expected = "class C\n{\n    // one   ¤\n    int _a; // two¤\n\n    /* three¤\n¤\n       four */\n    int _b; /* c */\n\n    /// <summary>\n    /// five¤\n    /// </summary>\n    int _c;\n\n    /** <summary>six¤\n     * </summary> */\n    int _d;\n}\n\n// end¤";

        AssertRuleResult(input.Replace("¤", character, StringComparison.Ordinal), expected.Replace("¤", character, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the spec example's prose: a file that ends with a <c>//</c> comment and whitespace ends with the comment's last
    /// character that is not whitespace, with and without a line break behind the whitespace
    /// </summary>
    /// <param name="whitespace">The whitespace behind the comment</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-012")]
    [DataRow("   ", DisplayName = "Three spaces")]
    [DataRow("\t", DisplayName = "Tab")]
    [DataRow("\u00A0", DisplayName = "No-break space")]
    public void WhitespaceAtTheEndOfACommentThatEndsTheFileIsRemoved(string whitespace)
    {
        const string expected = "class C\n{\n    int _a;\n}\n\n// end";

        AssertRuleResult($"{expected}{whitespace}", expected);
        AssertRuleResult($"{expected}{whitespace}\n", expected);
    }

    /// <summary>
    /// Verifies that a block comment that ends the file loses the whitespace at the end of its lines and behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceInABlockCommentThatEndsTheFileIsRemoved()
    {
        const string input = "class C\n{\n    int _a;\n}\n\n/* one···\n   two */···\n";
        const string expected = "class C\n{\n    int _a;\n}\n\n/* one\n   two */";

        AssertRuleResult(ShowWhitespace(input), expected);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that documents nothing, behind code and in front of a closing brace, loses the whitespace at
    /// the end of its lines and keeps its text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-DOC-003")]
    public void WhitespaceInADocumentationCommentThatDocumentsNothingIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     M();

                                     ///···
                                     /// <summary>three</summary>···
                                 }

                                 int _a; /// one···
                                 /// two···
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        M();

                                        ///
                                        /// <summary>three</summary>
                                    }

                                    int _a; /// one
                                    /// two
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that a summary the formatter lays out again is written without whitespace at the end of any line, that of its start tag
    /// and of an element nested in it included, and keeps the whitespace inside its lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-DOC-011")]
    public void LinesOfARebuiltDocumentationElementEndWithoutWhitespace()
    {
        const string input = """
                             class C
                             {
                                 /// <summary···
                                 /// xml:lang="en">Gets  <c>the···
                                 /// value</c>.···
                                 ///··
                                 /// Second   paragraph.</summary>···
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary
                                    /// xml:lang="en">
                                    /// Gets  <c>the
                                    /// value</c>.
                                    ///
                                    /// Second   paragraph.
                                    /// </summary>
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the spec example: a summary without content gets a bare <c>///</c> between its tags, with and without a space between
    /// them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    public void SummaryWithoutContentGetsABareExteriorLine()
    {
        const string input = """
                             class C
                             {
                                 /// <summary></summary>
                                 int A;

                                 /// <summary> </summary>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    ///
                                    /// </summary>
                                    int A;

                                    /// <summary>
                                    ///
                                    /// </summary>
                                    int B;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that the cleanup phase alone removes the whitespace at the end of a line of a <c>//</c> comment, of a block comment, and
    /// of disabled text: every phase in front of it keeps the whitespace, and its output holds none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-CLEAN-013")]
    public void EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace()
    {
        const string input = "class C\n{\n    // one···\n    int _a; /* two→\n               three */\n#if NEVER\n    int _b;···\n#endif\n}";
        string[] keptLines = ["    // one···", "/* two→", "    int _b;···"];

        foreach (var endOfLine in _lineEndings)
        {
            var phases = ObservedPipeline.Run(NormalizeLineEndings(ShowWhitespace(input), endOfLine), endOfLine);

            Assert.AreEqual(CleanupPhaseName, phases[^1].Name, "The cleanup phase must be the last phase.");

            foreach (var line in keptLines.Select(ShowWhitespace))
            {
                foreach (var phase in phases.SkipLast(1))
                {
                    Assert.Contains($"{line}{endOfLine}", phase.Output.ToFullString(), $"{phase.Name} must keep the whitespace.");
                }

                Assert.Contains($"{line.TrimEnd()}{endOfLine}", phases[^1].Output.ToFullString(), "The cleanup phase must remove the whitespace.");
            }
        }
    }

    /// <summary>
    /// Writes every <c>·</c> of the text as a space and every <c>→</c> as a tab
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with whitespace</returns>
    private static string ShowWhitespace(string text)
    {
        return text.Replace('·', ' ')
                   .Replace('→', '\t');
    }

    #endregion // Methods
}